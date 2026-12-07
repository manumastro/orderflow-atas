"""Check the first migration scope (new chapters, PLAN and shared instructions).
Legacy research and imported ATAS API are not yet subject to the chapter format.
"""
from pathlib import Path
import re
import subprocess
import sys
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parent.parent
DOCS = ROOT / "docs"
LINK = re.compile(r"\[[^\]\n]+\]\(([^)\s]+)\)")


def links(path):
    body = re.sub(r"```.*?```", "", path.read_text(encoding="utf-8"), flags=re.S)
    for value in LINK.findall(body):
        if re.match(r"(?:[a-zA-Z][a-zA-Z0-9+.-]*:|#)", value):
            continue
        yield (path.parent / unquote(value.split("#", 1)[0])).resolve()


def main():
    errors = []
    warnings = []
    folders = sorted(p for p in DOCS.iterdir() if p.is_dir() and re.match(r"^\d\d-", p.name))
    root_index = DOCS / "indice-docs.md"
    pages = [root_index, ROOT / "PLAN.md", ROOT / "AGENTS.md", ROOT / "CLAUDE.md"]
    expected = {}
    for folder in folders:
        indexes = list(folder.glob("indice-*.md"))
        if len(indexes) != 1:
            errors.append(f"{folder.name}: expected exactly one index")
            continue
        expected[folder] = indexes[0]
        pages.extend(sorted(folder.glob("*.md")))
        targets = set(links(indexes[0]))
        for page in folder.glob("*.md"):
            if page != indexes[0] and page.resolve() not in targets:
                errors.append(f"{indexes[0].name}: missing {page.name}")
    if not folders:
        errors.append("no numbered chapters")
    root_targets = set(links(root_index)) if root_index.exists() else set()
    for index in expected.values():
        if index.resolve() not in root_targets:
            errors.append(f"root index missing {index.name}")
    names = set()
    for page in pages:
        if not page.is_file():
            errors.append(f"missing {page}")
            continue
        if page.name.lower() in names:
            errors.append(f"duplicate name {page.name}")
        names.add(page.name.lower())
        if page.is_relative_to(DOCS):
            lines = page.read_text(encoding="utf-8").splitlines()
            if len(lines) < 3 or not lines[0].startswith("# ") or not lines[2].startswith("> [AGENTS.md]("):
                errors.append(f"{page.name}: title/breadcrumb missing")
            if len(lines) > 300:
                warnings.append(f"{page.name}: consider splitting ({len(lines)} lines)")
        for target in links(page):
            if not target.is_relative_to(ROOT) or not target.exists():
                errors.append(f"{page.name}: unresolved {target}")
    result = subprocess.run([sys.executable, "-I", str(ROOT / "scripts/sync-agent-instructions.py"), "--check"])
    if result.returncode:
        errors.append("agent instructions out of sync")
    for warning in warnings:
        print("WARNING:", warning)
    for error in errors:
        print("ERROR:", error)
    print(f"{len(pages)} pages, {len(errors)} errors, {len(warnings)} warnings (migration scope only)")
    return int(bool(errors))


if __name__ == "__main__":
    sys.exit(main())
