"""AGENTS.md is canonical. Synchronize only the repository copy, never parent workspaces."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parent.parent
source = ROOT / "AGENTS.md"
target = ROOT / "CLAUDE.md"


def main():
    body = source.read_bytes()
    if "--check" in sys.argv:
        if not target.is_file() or target.read_bytes() != body:
            print("ERROR: CLAUDE.md differs from AGENTS.md; run scripts/sync-agent-instructions.py")
            return 1
    else:
        target.write_bytes(body)
        print("written", target)
    return 0


if __name__ == "__main__":
    sys.exit(main())
