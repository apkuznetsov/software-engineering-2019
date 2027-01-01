#!/usr/bin/env python3
"""Check that every path a document points at exists in the repository.

Written for the notes under docs/ and for the readme: a document that links to a file nobody
can open is worse than a document that says nothing.

    python3 scripts/check-doc-links.py [path ...]
"""
import os
import re
import subprocess
import sys

LINK = re.compile(r"\[[^\]]*\]\(([^)\s]+)(?:\s+\"[^\"]*\")?\)")
SKIP_PREFIX = ("http://", "https://", "mailto:", "#")


def tracked_files():
    out = subprocess.run(["git", "-c", "core.quotePath=false", "ls-files", "-z"],
                         capture_output=True, check=True).stdout
    return [p.decode("utf-8", "surrogateescape") for p in out.split(b"\0") if p]


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("-")]
    documents = args or [p for p in tracked_files() if p.endswith(".md")]
    files = set(tracked_files())
    directories = set()
    for path in files:
        parts = path.split("/")
        for i in range(1, len(parts)):
            directories.add("/".join(parts[:i]))

    broken = []
    checked = 0
    for document in documents:
        base = os.path.dirname(document)
        try:
            text = open(document, encoding="utf-8-sig").read()
        except (OSError, UnicodeDecodeError):
            print(f"FATAL: cannot read {document}")
            return 1
        for lineno, line in enumerate(text.splitlines(), 1):
            for target in LINK.findall(line):
                if target.startswith(SKIP_PREFIX):
                    continue
                checked += 1
                path = os.path.normpath(os.path.join(base, target.split("#")[0])) if base else target.split("#")[0]
                if path and path not in files and path not in directories:
                    broken.append(f"{document}:{lineno} -> {target}")

    print(f"links checked: {checked} in {len(documents)} document(s)")
    for miss in broken:
        print("BROKEN", miss)
    return 1 if broken else 0


if __name__ == "__main__":
    sys.exit(main())
