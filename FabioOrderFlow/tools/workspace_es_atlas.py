#!/usr/bin/env python3
"""Aggiunge una tab ES Options M1 con sole palline a una COPIA del workspace ATAS X.
Riusa un solo indicatore già salvato, verificato sul PC come modalità sole palline. Nessun default inventato.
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

TITOLO = "ES OPTIONS"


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


def indicatori_salvati(c: dict):
    """Tipi e configurazioni realmente presenti; non espone Settings nell'inventario."""
    for pannello in c.get("Template", {}).get("Panels", []):
        for raw in pannello.get("SerializedIndicators", []):
            ind = json.loads(raw)
            if ind.get("Type"):
                yield pannello, ind["Type"], raw


def pannello_palline(w: dict, contratto: int, indicatore: str, fonte: tuple[int, int] | None = None) -> dict:
    """Esige la selezione del tipo completo già verificato in modalità sole palline.
    Non prova a indovinare il tipo o le proprietà di una DLL installata soltanto sul PC.
    """
    if not indicatore or indicatore.split(",")[0].split(".")[-1] == "DataBridge":
        raise ValueError("Selezionare il tipo completo dell'indicatore delle palline, non il DataBridge")
    if fonte is not None and (fonte[0] < 0 or fonte[1] < 0):
        raise ValueError("Indici fonte non negativi")
    candidati = []
    for wi, window in enumerate(w["Windows"]):
        for ti, t in enumerate(window["Tabs"]):
            if fonte is not None and fonte != (wi, ti):
                continue
            c = chart_di(t)
            if c is None or c.get("ContractId") != contratto:
                continue
            for pannello, tipo, raw in indicatori_salvati(c):
                if tipo == indicatore:
                    candidati.append((pannello, raw))
    if not candidati:
        raise ValueError("Indicatore delle palline non trovato sul contratto ES scelto: verificarlo e salvarlo in ATAS")
    if len(candidati) > 1 and len({raw for _, raw in candidati}) != 1:
        raise ValueError("Configurazioni diverse: scegliere la tab fonte verificata")
    pannello, raw = candidati[0]
    p = copy.deepcopy(pannello)
    p.update({"IsNew": False, "Collapsed": False, "SerializedIndicators": [raw]})
    return p


def costruisci(w: dict, finestra: int, modello: int, contratto: int, *,
                indicatore: str, fonte: tuple[int, int] | None = None, sostituisci: bool = False) -> dict:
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
    # Un solo indicatore sul pannello principale, con Settings originali.
    # Il chart con il bridge e le altre tab restano intatti.
    c["Template"]["Panels"] = [pannello_palline(w, contratto, indicatore, fonte)]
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
    ap.add_argument("--indicatore", help="Type completo dell'indicatore già verificato in modalità sole palline")
    ap.add_argument("--fonte-finestra", type=int, help="finestra della configurazione verificata")
    ap.add_argument("--fonte-tab", type=int, help="tab della configurazione verificata")
    ap.add_argument("--mostra", action="store_true", help="inventario del file e tipi degli indicatori, senza scritture")
    ap.add_argument("--scrivi", action="store_true", help="crea un nuovo file .aws, mai sovrascrive")
    ap.add_argument("--sostituisci", action="store_true", help="sostituisce ES OPTIONS nella copia")
    a = ap.parse_args(argv)
    try:
        origine = nome_workspace(a.da)
        w = json.loads(origine.read_text(encoding="utf-8-sig"))
        if a.mostra:
            for wi, ti, titolo, cid, tf in inventario(w):
                print(f"{wi}:{ti} {titolo} | ContractId={cid} | {tf}")
                c = chart_di(w["Windows"][wi]["Tabs"][ti])
                for _, tipo, _ in indicatori_salvati(c):
                    print(f"    {tipo}")
            return 0
        if None in (a.finestra, a.tab, a.contratto_es) or not a.indicatore:
            ap.error("--finestra, --tab, --contratto-es e --indicatore sono obbligatori; prima usare --mostra")
        if (a.fonte_finestra is None) != (a.fonte_tab is None):
            ap.error("--fonte-finestra e --fonte-tab vanno passati insieme")
        fonte = None if a.fonte_finestra is None else (a.fonte_finestra, a.fonte_tab)
        nuovo = costruisci(w, a.finestra, a.tab, a.contratto_es, indicatore=a.indicatore,
                          fonte=fonte, sostituisci=a.sostituisci)
        destinazione = nome_workspace(a.nome)
        if origine.resolve() == destinazione.resolve() or destinazione.exists():
            raise ValueError("Destinazione deve essere nuova e diversa dall'origine")
        print(f"Origine: {origine}\nOutput: {destinazione}\nTab: {TITOLO}, M1, ContractId={a.contratto_es}")
        print("Unico indicatore:", a.indicatore, "| Nessun pannello aggiuntivo")
        if not a.scrivi:
            print("Anteprima: nessun file scritto.")
            return 0
        if os.name != "nt" or atas_aperto():
            raise ValueError("Scrittura consentita solo su Windows con ATAS X chiuso")
        # x = creazione esclusiva; non sovrascrive nemmeno se appare tra controllo e apertura.
        if "Name" in nuovo:
            nuovo["Name"] = a.nome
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
