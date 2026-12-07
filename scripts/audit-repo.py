"""Inventario e link del materiale tracciato. Nessuna lettura di cache, dati locali o credenziali."""
from __future__ import annotations

import argparse
from collections import Counter
from pathlib import Path
import re
import subprocess
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parents[1]
LINK = re.compile(r"\[[^\]\n]+\]\(([^)\s]+)\)")
PATH = re.compile(r"(?:docs/research|docs/0[0-5]-[^/\s]+|quant/metodo|quant/studi|studio/rapporti|FabioOrderFlow/tools|\.claude/rules)/[\w./-]+\.(?:md|py|json|cs|tsx?)\b")
TEXT = {".md", ".py", ".cs", ".ts", ".tsx", ".sh", ".bat", ".json", ".yml", ".yaml", ".csproj"}
SKIP = ("docs/atas/",)
# Local configuration may contain secrets; never read it for this inventory.
SENSITIVE = {".claude/settings.local.json", ".mcp.json"}


def main() -> int:
    ap = argparse.ArgumentParser(description=__doc__)
    ap.add_argument("--strict", action="store_true", help="fallisce se esistono link irrisolti")
    args = ap.parse_args()
    raw = subprocess.check_output(["git", "-C", str(ROOT), "ls-files", "-z"])
    files = sorted({p for p in raw.decode("utf-8").split("\0") if p})
    scope = set(files)
    print("File tracciati:", len(files))
    for k, v in sorted(Counter(p.split("/")[0] for p in files).items()):
        print(f"  {v:5} {k}")
    md = 0
    broken = []
    refs = Counter()
    for name in files:
        p = ROOT / name
        if name.startswith(SKIP) or name in SENSITIVE or p.suffix.lower() not in TEXT or not p.is_file():
            continue
        if p.stat().st_size > 2_000_000:
            continue
        try:
            body = p.read_text(encoding="utf-8-sig")
        except UnicodeError:
            continue
        refs.update(x for x in PATH.findall(body) if x in scope)
        if p.suffix != ".md":
            continue
        md += 1
        body = re.sub(r"```.*?```", "", body, flags=re.S)
        for value in LINK.findall(body):
            if re.match(r"(?:[a-zA-Z][a-zA-Z0-9+.-]*:|#)", value):
                continue
            target = (p.parent / unquote(value.split("#", 1)[0])).resolve()
            if not target.is_relative_to(ROOT) or not target.exists():
                broken.append((name, value))
    print(f"Markdown analizzati: {md}; link locali irrisolti: {len(broken)}")
    for p, link in broken:
        print(f"  LINK {p}: {link}")
    print("Riferimenti letterali a path tracciati (primi 20):")
    for p, n in refs.most_common(20):
        print(f"  {n:4} {p}")
    return int(args.strict and bool(broken))


if __name__ == "__main__":
    raise SystemExit(main())
