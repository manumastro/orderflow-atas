"""Check all numbered documentation chapters and canonical migration redirects.

Imported ATAS reference, historical reports, raw sources and study-specific filenames
keep their existing layout. audit-repo.py --strict checks their local Markdown links.
"""
from pathlib import Path
import json
import re
import subprocess
import sys
from urllib.parse import unquote

ROOT = Path(__file__).resolve().parent.parent
DOCS = ROOT / "docs"
LINK = re.compile(r"\[[^\]\n]+\]\(([^)\s]+)\)")


def links(path):
    body = re.sub(r"```.*?```", "", path.read_text(encoding="utf-8-sig"), flags=re.S)
    for value in LINK.findall(body):
        if re.match(r"(?:[a-zA-Z][a-zA-Z0-9+.-]*:|#)", value):
            continue
        yield (path.parent / unquote(value.split("#", 1)[0])).resolve()


def main():
    errors = []
    warnings = []
    chapters = sorted(p for p in DOCS.iterdir() if p.is_dir() and re.match(r"^\d\d-", p.name))
    root_index = DOCS / "indice-docs.md"
    pages = [root_index, ROOT / "PLAN.md", ROOT / "AGENTS.md", ROOT / "CLAUDE.md"]
    indexes = {}
    folders = [folder for chapter in chapters for folder in [chapter, *sorted(p for p in chapter.rglob("*") if p.is_dir())]]
    for folder in folders:
        candidates = sorted(folder.glob("indice-*.md"))
        if len(candidates) != 1:
            errors.append(f"{folder.relative_to(ROOT)}: expected exactly one index")
        else:
            indexes[folder] = candidates[0]
        pages.extend(sorted(folder.glob("*.md")))
    if not folders:
        errors.append("no numbered chapters")
    for folder, index in indexes.items():
        targets = set(links(index))
        for page in folder.glob("*.md"):
            if page != index and page.resolve() not in targets:
                errors.append(f"{index.relative_to(ROOT)}: missing {page.name}")
        for child in folder.iterdir():
            if child.is_dir() and child in indexes and indexes[child].resolve() not in targets:
                errors.append(f"{index.relative_to(ROOT)}: missing child {indexes[child].name}")
    root_targets = set(links(root_index)) if root_index.exists() else set()
    for chapter in chapters:
        if chapter in indexes and indexes[chapter].resolve() not in root_targets:
            errors.append(f"root index missing {indexes[chapter].name}")
    names = set()
    for page in pages:
        if not page.is_file():
            errors.append(f"missing {page}")
            continue
        if page.name.lower() in names:
            errors.append(f"duplicate name {page.name}")
        names.add(page.name.lower())
        if page.is_relative_to(DOCS):
            lines = page.read_text(encoding="utf-8-sig").splitlines()
            if len(lines) < 3 or not lines[0].startswith("# ") or not lines[2].startswith("> [AGENTS.md]("):
                errors.append(f"{page.relative_to(ROOT)}: title/breadcrumb missing")
            if len(lines) > 300:
                warnings.append(f"{page.relative_to(ROOT)}: long document ({len(lines)} lines); preserve cited contracts/history")
        for target in links(page):
            if not target.is_relative_to(ROOT) or not target.exists():
                errors.append(f"{page.relative_to(ROOT)}: unresolved {target}")
    manifest = json.loads((ROOT / "scripts/docs-migrations.json").read_text(encoding="utf-8"))
    moves = {**manifest["previous"], **manifest["moves"]}
    if len(set(moves.values())) != len(moves):
        errors.append("duplicate canonical destination in manifest")
    numbered = set(p.resolve() for p in pages if p.is_relative_to(DOCS))
    for old, new in moves.items():
        source, target = ROOT / old, ROOT / new
        if not source.is_file() or not target.is_file() or target.resolve() not in numbered:
            errors.append(f"invalid migration {old} -> {new}")
        elif target.resolve() not in set(links(source)):
            errors.append(f"missing canonical redirect {old} -> {new}")
        elif len(source.read_text(encoding="utf-8-sig").splitlines()) > 20:
            errors.append(f"migration redirect is a duplicated document: {old}")
    result = subprocess.run([sys.executable, "-I", str(ROOT / "scripts/sync-agent-instructions.py"), "--check"])
    if result.returncode:
        errors.append("agent instructions out of sync")
    for warning in warnings:
        print("WARNING:", warning)
    for error in errors:
        print("ERROR:", error)
    print(f"{len(pages)} pages, {len(folders)} chapter folders, {len(moves)} redirects, {len(errors)} errors, {len(warnings)} length warnings")
    return int(bool(errors))


if __name__ == "__main__":
    sys.exit(main())
