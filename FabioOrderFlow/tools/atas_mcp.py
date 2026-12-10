"""Client minimo del server MCP di ATAS X ("AI Connect"), per gli script.

Claude Code usa il server direttamente (gli strumenti `mcp__atas__*`, configurati in `.mcp.json`);
questo client serve agli script che devono chiamarlo da soli: le prove, i controlli dopo il deploy.
La mappa, le regole e i limiti: `docs/04-manuale-tecnico/atas-e-bridge/l-mcp-di-atas.md`.

    python FabioOrderFlow/tools/atas_mcp.py strumenti
    python FabioOrderFlow/tools/atas_mcp.py chiama workspace_get_overview
    python FabioOrderFlow/tools/atas_mcp.py chiama chart_get_bars '{"moduleId": "...", "count": 3, "format": "table"}'

Il token sta nella variabile d'ambiente ATAS_MCP_TOKEN, mai nel repo: lo da' ATAS, menu
"Connect AI agent". Gli strumenti che mandano ordini o toccano le connessioni non si chiamano da qui
(`VIETATI`): le stesse regole dei permessi in `.claude/settings.json`.
"""
from __future__ import annotations

import argparse
import json
import os
import sys
import urllib.request

URL = os.environ.get("ATAS_MCP_URL", "http://127.0.0.1:4823/mcp")
PROTOCOLLO = "2025-06-18"

# Gli strumenti che mandano ordini, copiano operazioni, scollegano i dati o chiudono ATAS. Lo scope
# del repository e' fino alla validazione: nessun ordine (CLAUDE.md, le tre decisioni).
VIETATI = {
    "orders_place", "orders_place_oco", "orders_modify", "orders_cancel", "positions_close",
    "following_start", "following_set_group", "following_set_follower",
    "trading_set_lock", "trading_set_account", "trading_set_account_sync",
    "replay_enter", "replay_start", "replay_play",
    "connectors_connect", "connectors_disconnect", "connectors_create_settings",
    "connectors_update_settings", "connectors_remove_settings",
    "connectors_set_auto_connect_enabled", "connectors_set_market_data_enabled",
    "platform_exit", "hotkeys_set", "hotkeys_reset", "dom_add_column", "commissions_set",
}


class Errore(RuntimeError):
    pass


def _token_utente_windows() -> str:
    """La variabile utente di Windows, per le shell aperte prima che fosse impostata."""
    try:
        import winreg
        with winreg.OpenKey(winreg.HKEY_CURRENT_USER, "Environment") as k:
            return str(winreg.QueryValueEx(k, "ATAS_MCP_TOKEN")[0])
    except (ImportError, OSError):
        return ""


class AtasMcp:
    """Una sessione MCP con ATAS. Gli id di moduli e indicatori valgono solo finche' ATAS resta aperto."""

    def __init__(self, url: str = URL, token: str | None = None, nome: str = "orderflow-atas"):
        self.url = url
        self.token = token or os.environ.get("ATAS_MCP_TOKEN", "") or _token_utente_windows()
        if not self.token:
            raise Errore("manca ATAS_MCP_TOKEN: il token lo da' ATAS, menu 'Connect AI agent'")
        self.sessione: str | None = None
        self.nome = nome
        self._id = 0
        self.istruzioni = ""
        self._apri()

    def _post(self, corpo: dict) -> dict | None:
        intestazioni = {
            "Authorization": "Bearer " + self.token,
            "Content-Type": "application/json",
            "Accept": "application/json, text/event-stream",
            "MCP-Protocol-Version": PROTOCOLLO,
        }
        if self.sessione:
            intestazioni["Mcp-Session-Id"] = self.sessione
        richiesta = urllib.request.Request(self.url, data=json.dumps(corpo).encode(), headers=intestazioni, method="POST")
        try:
            with urllib.request.urlopen(richiesta, timeout=180) as risposta:
                self.sessione = risposta.headers.get("Mcp-Session-Id") or self.sessione
                testo = risposta.read().decode("utf-8")
        except OSError as e:
            raise Errore(f"il server MCP di ATAS non risponde su {self.url}: {e}") from e
        righe = [r[5:] for r in testo.splitlines() if r.startswith("data:")]
        if righe:
            return json.loads(righe[-1])
        return json.loads(testo) if testo.strip() else None

    def _richiesta(self, metodo: str, parametri: dict | None = None) -> dict:
        self._id += 1
        r = self._post({"jsonrpc": "2.0", "id": self._id, "method": metodo, "params": parametri or {}})
        if r is None or "error" in r:
            raise Errore(f"{metodo}: {r and r.get('error')}")
        return r["result"]

    def _apri(self) -> None:
        r = self._richiesta("initialize", {
            "protocolVersion": PROTOCOLLO, "capabilities": {},
            "clientInfo": {"name": self.nome, "version": "1"},
        })
        self.versione = r.get("serverInfo", {}).get("version")
        self.istruzioni = r.get("instructions", "")
        self._post({"jsonrpc": "2.0", "method": "notifications/initialized"})

    def strumenti(self) -> list[dict]:
        return self._richiesta("tools/list")["tools"]

    def risorsa(self, uri: str) -> str:
        return self._richiesta("resources/read", {"uri": uri})["contents"][0]["text"]

    def chiama(self, nome: str, argomenti: dict | None = None, *, immagine: str | None = None):
        """Chiama uno strumento e restituisce il JSON del testo. Un errore di ATAS (per esempio
        `data_source_not_allowed`) diventa `Errore` con il suo messaggio. Con `immagine`, la prima
        immagine della risposta (module_screenshot) si salva in quel file."""
        if nome in VIETATI:
            raise Errore(f"{nome} e' vietato in questo repository: vedi docs/04-manuale-tecnico/atas-e-bridge/l-mcp-di-atas.md")
        r = self._richiesta("tools/call", {"name": nome, "arguments": argomenti or {}})
        testo = ""
        for parte in r.get("content", []):
            if parte.get("type") == "image" and immagine:
                import base64
                with open(immagine, "wb") as f:
                    f.write(base64.b64decode(parte["data"]))
            elif parte.get("type") == "text" and not testo:
                testo = parte["text"]
        try:
            dato = json.loads(testo)
        except ValueError:
            dato = testo
        if isinstance(dato, dict) and isinstance(dato.get("error"), dict):
            e = dato["error"]
            raise Errore(f"{nome}: {e.get('code')}: {e.get('message')}")
        return dato


def main() -> int:
    p = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    sub = p.add_subparsers(dest="cosa", required=True)
    sub.add_parser("strumenti", help="elenca gli strumenti che ATAS concede adesso")
    sub.add_parser("istruzioni", help="stampa le istruzioni del server")
    c = sub.add_parser("chiama", help="chiama uno strumento")
    c.add_argument("nome")
    c.add_argument("argomenti", nargs="?", default="{}")
    c.add_argument("--immagine", help="salva qui lo screenshot (module_screenshot)")
    a = p.parse_args()
    try:
        m = AtasMcp()
        if a.cosa == "strumenti":
            for s in m.strumenti():
                ann = s.get("annotations", {})
                segno = ("L" if ann.get("readOnlyHint") else "S") + ("!" if s["name"] in VIETATI else " ")
                print(f"{segno} {s['name']:34s} {s.get('description', '').splitlines()[0][:110]}")
            print(f"\nATAS {m.versione}. L = solo lettura, S = scrive, ! = vietato qui")
        elif a.cosa == "istruzioni":
            print(m.istruzioni)
        else:
            print(json.dumps(m.chiama(a.nome, json.loads(a.argomenti), immagine=a.immagine), ensure_ascii=False, indent=1))
    except Errore as e:
        print(f"ERRORE: {e}", file=sys.stderr)
        return 2
    return 0


if __name__ == "__main__":
    sys.exit(main())
