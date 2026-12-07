#!/usr/bin/env python3
"""Aggiunge una tab ES Options a una COPIA del workspace ATAS X. Nessun ordine, nessun deploy.
Default: anteprima senza scritture. --scrivi richiede un nome di output nuovo e ATAS chiuso.
Il contratto e gli indici finestra/tab si scelgono dal workspace salvato, mai da ID di rollover fissi.
"""
from __future__ import annotations

import argparse
import copy
import json
import os
import sys
from pathlib import Path

from workspace_a_tab import CARTELLA, atas_aperto, disegni, nuovo_logger, senza_profilo_fisso, tab, timeframe
from workspace_finestra_es import XRAY, pannello, serializzato

TITOLO = "ES OPTIONS"
OVERLAY = ("OptionsExposureHeatmap", "KeyLevels", "ExpectedMoveBands", "OptionsSurfaceProfile")
SOTTO = ("OptionsVolumeDelta", "HedgePressure", "OptionsImpliedVolatility")


def chart_di(t: dict) -> dict | None:
    try:
        item = t["Layout"]["Parameter"]["Item1"]
        return item["Parameter"] if item.get("Type") == "chart" else None
    except (KeyError, TypeError):
        return None


def inventario(w: dict) -> list[tuple[int, int, str, object, object]]:
    return [
        (wi, ti, t.get("Title", ""), c.get("ContractId"),
         c.get("TimeFrame", {}).get("PeriodParameters", {}).get("VisualName"))
        for wi, window in enumerate(w["Windows"])
        for ti, t in enumerate(window["Tabs"])
        if (c := chart_di(t)) is not None
    ]


def costruisci(w: dict, finestra: int, modello: int, contratto: int, *, sostituisci: bool = False) -> dict:
    """Funzione pura: conserva tutte le finestre, non modifica w, non crea bridge duplicati."""
    if finestra < 0 or modello < 0 or contratto <= 0:
        raise ValueError("Indici non negativi e ContractId positivo richiesti")
    nuovo = copy.deepcopy(w)
    try:
        tabs = nuovo["Windows"][finestra]["Tabs"]
        modello_tab = tabs[modello]
    except (IndexError, KeyError, TypeError) as e:
        raise ValueError("Finestra/tab modello inesistente") from e
    c = chart_di(modello_tab)
    if c is None or c.get("ContractId") != contratto:
        raise ValueError("Il modello deve essere un chart del ContractId ES scelto")
    if modello_tab.get("Title") == TITOLO:
        raise ValueError("Scegliere un chart ES originale, non la tab generata")
    esistenti = [i for i, t in enumerate(tabs) if t.get("Title") == TITOLO]
    if len(esistenti) > 1 or (esistenti and not sostituisci):
        raise ValueError("Tab ES OPTIONS già presente; usare --sostituisci su una copia solo se voluto")
    c = copy.deepcopy(c)
    timeframe(c, "timeFrame", {
        "$type": "OFT.Controls.Chart.MinuteTimeFrame, OFT.Controls",
        "TimeFrame": "m1", "CustomTimeFrame": 1, "Label": "@value",
        "DefaultDaysToLoad": 5, "VisualName": "M1",
    }, 5)
    disegni(c, set())
    senza_profilo_fisso(c)
    nuovo_logger(c)
    # Riusa le impostazioni salvate degli X-Ray nel workspace per lo stesso contratto,
    # non serializza account/credenziali aggiuntivi. Default per tipi già rilevati nel repo.
    salvati = {}
    for t in tabs:
        ch = chart_di(t)
        if ch is None or ch.get("ContractId") != contratto:
            continue
        for p in ch.get("Template", {}).get("Panels", []):
            for raw in p.get("SerializedIndicators", []):
                ind = json.loads(raw)
                full = ind.get("Type", "")
                if full.startswith("GexHeatmap.") and ", GexHeatmap," in full:
                    salvati.setdefault(full.split(",")[0].split(".")[-1], raw)

    def indicator(name: str) -> str:
        return salvati.get(name, serializzato(XRAY.format(name)))

    principale = pannello(XRAY.format(OVERLAY[0]))
    principale.update({"IsNew": False, "Height": 360,
                       "SerializedIndicators": [indicator(n) for n in OVERLAY]})
    sotto = []
    for n in SOTTO:
        p = pannello(XRAY.format(n))
        p.update({"Height": 80, "SerializedIndicators": [indicator(n)]})
        sotto.append(p)
    c["Template"]["Panels"] = [principale, *sotto]
    t = tab(TITOLO, modello_tab, c)
    if esistenti:
        tabs[esistenti[0]] = t
    else:
        tabs.append(t)
    return nuovo


def nome_workspace(nome: str) -> Path:
    if not nome or nome in (".", "..") or any(x in nome for x in ("/", "\\", ":")):
        raise ValueError("Nome workspace senza percorso richiesto")
    return CARTELLA / (nome + ".aws")


def main(argv: list[str] | None = None) -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--da", default="Fabio workspace")
    ap.add_argument("--nome", default="Fabio ES Options")
    ap.add_argument("--finestra", type=int)
    ap.add_argument("--tab", type=int)
    ap.add_argument("--contratto-es", type=int, help="ContractId del contratto ES attuale, verificato in ATAS")
    ap.add_argument("--mostra", action="store_true", help="inventario del file, senza scritture")
    ap.add_argument("--scrivi", action="store_true", help="crea un nuovo file .aws, mai sovrascrive")
    ap.add_argument("--sostituisci", action="store_true", help="sostituisce ES OPTIONS nella copia")
    a = ap.parse_args(argv)
    try:
        origine = nome_workspace(a.da)
        w = json.loads(origine.read_text(encoding="utf-8-sig"))
        if a.mostra:
            for wi, ti, titolo, cid, tf in inventario(w):
                print(f"{wi}:{ti} {titolo} | ContractId={cid} | {tf}")
            return 0
        if None in (a.finestra, a.tab, a.contratto_es):
            ap.error("--finestra, --tab e --contratto-es sono obbligatori; prima usare --mostra")
        nuovo = costruisci(w, a.finestra, a.tab, a.contratto_es, sostituisci=a.sostituisci)
        destinazione = nome_workspace(a.nome)
        if origine.resolve() == destinazione.resolve() or destinazione.exists():
            raise ValueError("Destinazione deve essere nuova e diversa dall'origine")
        print(f"Origine: {origine}\nOutput: {destinazione}\nTab: {TITOLO}, M1, ContractId={a.contratto_es}")
        print("Overlay:", ", ".join(OVERLAY), "| Pannelli:", ", ".join(SOTTO))
        if not a.scrivi:
            print("Anteprima: nessun file scritto.")
            return 0
        if os.name != "nt" or atas_aperto():
            raise ValueError("Scrittura consentita solo su Windows con ATAS X chiuso")
        # x = creazione esclusiva; non sovrascrive nemmeno se appare tra controllo e apertura.
        payload = json.dumps(nuovo, indent=2, ensure_ascii=False).replace("\n", "\r\n").encode("utf-8")
        with destinazione.open("xb") as f:
            f.write(payload)
        print("Copia creata. Aprirla manualmente da Workspace > Apri e verificare la resa.")
        return 0
    except (OSError, ValueError, KeyError, TypeError) as e:
        print(f"ERRORE: {e}", file=sys.stderr)
        return 2


if __name__ == "__main__":
    sys.exit(main())
