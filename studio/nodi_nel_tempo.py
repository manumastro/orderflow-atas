#!/usr/bin/env python3
"""I nodi di gamma nel tempo, misurati per la lettura "a mappe" (2 dicembre 2026).

Il codice misura, l'agente legge (studio/la-metodologia-agentica.md, regola 1). Prende i nodi al minuto dal
server della pagina X-Ray (/api/nodi: le stesse colonne dei pallini dell'indicatore "Nodi di gamma") e, per
ogni fonte, stampa per una seduta di cassa:

- il king (lo strike con la GEX netta piu' grande in valore assoluto) a ogni passo, e ogni suo spostamento;
- la mappa a ogni passo: i nodi sopra e sotto il prezzo, con il segno, la forza in % del king e quanto sono
  cresciuti negli ultimi 10 minuti;
- chi e' cresciuto e chi si e' spento di piu' nella seduta.

Le parole sono quelle di Skylit (docs/research/fonti-skylit/): king, nodo positivo (frena), nodo negativo
(amplifica). E' una descrizione di dove sta la gamma: nessun nodo e' provato come livello.

  python studio/nodi_nel_tempo.py --radice ES --giorno 2026-12-01
  python studio/nodi_nel_tempo.py --radice NQ --giorno 2026-12-01 --passo 30 --json fuori.json
  python studio/nodi_nel_tempo.py --radice ES --passo 10 --ultime 4      # adesso: le ultime quattro mappe di oggi
"""
import argparse
import json
import sys
import urllib.request
from datetime import datetime, time, timedelta
from zoneinfo import ZoneInfo

NY = ZoneInfo("America/New_York")
ROMA = ZoneInfo("Europe/Rome")
SERVER = "http://127.0.0.1:8790"


def scarica(radice: str, giorni: int, massimo: int, ampiezza: float) -> dict:
    url = f"{SERVER}/api/nodi?radice={radice}&giorni={giorni}&massimo={massimo}&ampiezza={ampiezza}"
    with urllib.request.urlopen(url, timeout=120) as r:
        return json.load(r)


def ultima_entro(colonne, ts):
    """L'ultima colonna con istante <= ts (le colonne sono in ordine di tempo)."""
    lo, hi = 0, len(colonne)
    while lo < hi:
        mid = (lo + hi) // 2
        if colonne[mid][0] <= ts:
            lo = mid + 1
        else:
            hi = mid
    return colonne[lo - 1] if lo else None


def king(col):
    return max(col[2], key=lambda n: abs(n[1]))


def fmt(v: float) -> str:
    a = abs(v)
    return f"{v:+,.0f}" if a >= 100 else f"{v:+,.1f}" if a >= 1 else f"{v:+.3f}"


def misura(fonte: dict, giorno: str, passo: int, tutta: bool) -> dict | None:
    g = datetime.strptime(giorno, "%Y-%m-%d").date()
    # la cassa nel fuso del suo mercato, convertita per data (gli orari non sono mai UTC fissi)
    apre = datetime.combine(g, time(9, 30), NY)
    chiude = datetime.combine(g, time(16, 0), NY)
    if tutta:
        apre, chiude = datetime.combine(g, time(0, 0), NY), datetime.combine(g, time(23, 59), NY)
    a, c = int(apre.timestamp() * 1000), int(chiude.timestamp() * 1000)
    colonne = [x for x in fonte["colonne"] if a <= x[0] <= c]
    if not colonne:
        return None

    # gli spostamenti del king: conta solo se il nuovo resta king almeno 3 colonne di fila
    spostamenti, attuale, candidato, conta = [], None, None, 0
    for col in colonne:
        k = king(col)
        if attuale is None:
            attuale = k[0]
            spostamenti.append({"ts": col[0], "da": None, "a": k[0], "valore": k[1], "prezzo": col[1]})
            continue
        if k[0] == attuale:
            candidato, conta = None, 0
            continue
        if k[0] == candidato:
            conta += 1
        else:
            candidato, conta, primo = k[0], 1, col
        if conta >= 3:
            spostamenti.append({"ts": primo[0], "da": attuale, "a": k[0], "valore": king(primo)[1], "prezzo": primo[1]})
            attuale, candidato, conta = k[0], None, 0

    # la mappa a ogni passo
    passi, t = [], apre
    while t <= chiude:
        ts = int(t.timestamp() * 1000)
        col = ultima_entro(colonne, ts)
        if col and ts - col[0] <= 10 * 60_000:
            prima = ultima_entro(colonne, ts - 10 * 60_000)
            prima_v = {n[0]: n[1] for n in prima[2]} if prima else {}
            k = king(col)
            nodi = []
            for strike, v in sorted(col[2], key=lambda n: -n[0]):
                p = prima_v.get(strike)
                nodi.append({
                    "strike": strike, "valore": v, "pct_king": round(100 * abs(v) / abs(k[1])),
                    "var10": None if p in (None, 0) else round(100 * (abs(v) - abs(p)) / abs(p)),
                    "lato": "sopra" if strike > col[1] else "sotto",
                })
            passi.append({"ts": col[0], "prezzo": col[1], "king": k[0], "king_valore": k[1], "nodi": nodi})
        t += timedelta(minutes=passo)

    # chi e' cresciuto e chi si e' spento, dalla prima all'ultima colonna
    primo_v = {n[0]: n[1] for n in colonne[0][2]}
    ultimo_v = {n[0]: n[1] for n in colonne[-1][2]}
    variazioni = sorted(
        ({"strike": s, "inizio": primo_v.get(s, 0.0), "fine": ultimo_v.get(s, 0.0)} for s in set(primo_v) | set(ultimo_v)),
        key=lambda x: -abs(x["fine"] - x["inizio"]))[:8]

    return {
        "id": fonte["id"], "unita": fonte["unita"], "prezzi": fonte["prezzi"], "colonne": len(colonne),
        "prima": colonne[0][0], "ultima": colonne[-1][0],
        "prezzo_inizio": colonne[0][1], "prezzo_fine": colonne[-1][1],
        "spostamenti_del_king": spostamenti, "passi": passi, "variazioni": variazioni,
    }


def mappe(giorno: str | None = None, passo: int = 15) -> dict:
    """Per il collettore dello studio (studio/raccogli.py): le mappe di ES e NQ della seduta, in un dizionario.

    Prima dell'apertura la cassa non ha colonne: allora si prende tutta la giornata di New York, e lo si dice.
    """
    giorno = giorno or datetime.now(NY).strftime("%Y-%m-%d")
    out = {"giorno": giorno, "passo_minuti": passo, "come_si_legge": ".claude/commands/mappe.md",
           "nota": "king = lo strike con la GEX netta piu' grande in valore assoluto; pct_king = forza in % del king; "
                   "var10 = crescita in 10 minuti; nessun nodo e' provato come livello"}
    for radice in ("ES", "NQ"):
        dati = scarica(radice, 5, 14, 2.0)
        base = base_es_spx(dati["fonti"]) if radice == "ES" else None
        fonti, finestra = [], "cassa"
        for tutta in (False, True):
            fonti = [m for f in dati["fonti"] if (m := misura(f, giorno, passo, tutta)) is not None]
            if fonti:
                finestra = "tutta la giornata di New York (la cassa non ha ancora colonne)" if tutta else "cassa"
                break
        for m in fonti:
            m["passi"] = m["passi"][-8:]  # le ultime due ore: il resto e' negli spostamenti del king
        out[radice] = {"finestra": finestra, "base_es_meno_spx": None if base is None else round(base, 2),
                       "in_es": "strike SPX + base_es_meno_spx = prezzo di ES" if radice == "ES" else None, "fonti": fonti}
    return out


def ora(ts: int) -> str:
    d = datetime.fromtimestamp(ts / 1000, NY)
    return f"{d:%H:%M} NY ({d.astimezone(ROMA):%H:%M} it)"


def base_es_spx(fonti: list) -> float | None:
    """La differenza ES - SPX: la mediana sugli ultimi 15 minuti in cui ci sono tutti e due i prezzi."""
    per_id = {f["id"]: f["colonne"] for f in fonti}
    es, spx = per_id.get("ES") or [], per_id.get("SPXW") or per_id.get("SPX tutte") or []
    diff = []
    for col in reversed(es):
        s = ultima_entro(spx, col[0] + 30_000)
        if s and abs(col[0] - s[0]) <= 90_000:
            diff.append(col[1] - s[1])
        if len(diff) >= 15:
            break
    if not diff:
        return None
    diff.sort()
    return diff[len(diff) // 2]


def stampa(m: dict, soglia: int, ultime: int = 0, base: float | None = None) -> None:
    es = (lambda k: f"[ES {k + base:,.0f}]") if base is not None and m["prezzi"] == "SPX" else (lambda k: "")
    print(f"\n=== {m['id']}  (prezzi in {m['prezzi']}; unita': {m['unita']})")
    print(f"    {m['colonne']} colonne, da {ora(m['prima'])} a {ora(m['ultima'])}; "
          f"prezzo {m['prezzo_inizio']:,.2f} -> {m['prezzo_fine']:,.2f}")
    print("  IL KING E I SUOI SPOSTAMENTI (il nuovo deve restare king 3 colonne di fila)")
    for s in m["spostamenti_del_king"]:
        da = "inizio" if s["da"] is None else f"da {s['da']:g}"
        print(f"    {ora(s['ts'])}  {da} -> {s['a']:g}{es(s['a'])}  ({fmt(s['valore'])})  prezzo {s['prezzo']:,.2f}")
    print(f"  LA MAPPA A OGNI PASSO (nodi da almeno il {soglia}% del king; fra parentesi la crescita in 10 minuti)")
    for p in (m["passi"][-ultime:] if ultime else m["passi"]):
        print(f"    {ora(p['ts'])}  prezzo {p['prezzo']:,.2f}{es(p['prezzo'])}  king {p['king']:g}{es(p['king'])} ({fmt(p['king_valore'])})")
        for lato in ("sopra", "sotto"):
            nodi = [n for n in p["nodi"] if n["lato"] == lato and n["pct_king"] >= soglia]
            testo = "  ".join(
                f"{n['strike']:g}{es(n['strike'])}{'+' if n['valore'] > 0 else '-'}{n['pct_king']}%"
                + ("" if n["var10"] is None or abs(n["var10"]) < 10 else f"({n['var10']:+d}%)")
                for n in nodi)
            print(f"      {lato}: {testo or 'nessun nodo sopra la soglia'}")
    print("  CHI E' CAMBIATO DI PIU' NELLA SEDUTA (valore all'inizio -> alla fine)")
    for v in m["variazioni"]:
        print(f"    {v['strike']:g}: {fmt(v['inizio'])} -> {fmt(v['fine'])}")


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__, formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("--radice", choices=["ES", "NQ"], required=True)
    ap.add_argument("--giorno", default=datetime.now(NY).strftime("%Y-%m-%d"),
                    help="la data della seduta a New York, AAAA-MM-GG (predefinita: oggi)")
    ap.add_argument("--ultime", type=int, default=0, help="stampa solo le ultime N mappe (0 = tutte)")
    ap.add_argument("--passo", type=int, default=15, help="minuti fra una mappa e l'altra")
    ap.add_argument("--fonti", default="", help="le fonti da stampare, separate da virgola (vuoto = tutte)")
    ap.add_argument("--massimo", type=int, default=14, help="quanti nodi per colonna chiedere al server")
    ap.add_argument("--ampiezza", type=float, default=2.0, help="per cento dal prezzo (solo X-Ray)")
    ap.add_argument("--soglia", type=int, default=20, help="si stampano i nodi da questa %% del king in su")
    ap.add_argument("--giorni", type=int, default=5, help="quante giornate chiedere al server")
    ap.add_argument("--tutta", action="store_true", help="tutta la giornata di New York, non solo la cassa")
    ap.add_argument("--json", default="", help="scrive anche le misure in questo file")
    a = ap.parse_args()
    try:
        dati = scarica(a.radice, a.giorni, a.massimo, a.ampiezza)
    except OSError as e:
        print(f"server della pagina X-Ray non raggiungibile su {SERVER}: {e}", file=sys.stderr)
        return 2
    volute = {x.strip() for x in a.fonti.split(",") if x.strip()}
    misure = []
    base = base_es_spx(dati["fonti"]) if a.radice == "ES" else None
    if a.radice == "ES":
        print("base ES - SPX: " + ("non misurabile (manca uno dei due prezzi negli stessi minuti)" if base is None
                                   else f"{base:+.2f} (mediana degli ultimi minuti comuni): strike SPX + base = prezzo di ES, fra parentesi quadre"))
    for f in dati["fonti"]:
        if volute and f["id"] not in volute:
            continue
        m = misura(f, a.giorno, a.passo, a.tutta)
        if m is None:
            print(f"\n=== {f['id']}: nessuna colonna nella seduta del {a.giorno}")
            continue
        misure.append(m)
        stampa(m, a.soglia, a.ultime, base)
    if a.json:
        with open(a.json, "w", encoding="utf-8") as fh:
            json.dump({"radice": a.radice, "giorno": a.giorno, "fonti": misure}, fh, ensure_ascii=False, indent=1)
    return 0


if __name__ == "__main__":
    sys.exit(main())
