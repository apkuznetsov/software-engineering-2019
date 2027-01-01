#!/usr/bin/env python3
"""Repository checks.

A few measurements of the legacy tree are counted instead of forbidden outright, because they
were inherited from a graduation project and improve one step at a time; the allowance per stage
is recorded below. Any check that would report nothing because it inspected nothing is a failure,
so every scanner prints how many inputs it actually read.
"""
import argparse, hashlib, os, re, subprocess, sys, tempfile

COMMENTED_RE = re.compile(r"^\s*//[^/!].*[;{=]\s*$")
# Opaque payloads are not comparable by content hash for our purpose; images are, because
# duplicate artwork is exactly what this check is looking for.
SKIP_EXT = {".mdf", ".ldf", ".wmv", ".pdf", ".tplg"}
TEXT_EXT = (".cs", ".csproj", ".resx", ".props", ".slnx", ".md")
# How strict the counts are. Each level is reached by finishing the work it describes; the numbers
# are the measured state of the tree inherited from the original project.
LIMITS = {
    "baseline": dict(nonascii=18, dupes=7, commented=41),   # as inherited
    "paths": dict(nonascii=0, dupes=7, commented=41),       # non-ascii file names converted
    "assets": dict(nonascii=0, dupes=0, commented=41),      # duplicate artwork removed
    "strict": dict(nonascii=0, dupes=0, commented=5),       # commented-out code removed
}


def tracked_files():
    out = subprocess.run(["git", "-c", "core.quotePath=false", "ls-files", "-z"],
                         capture_output=True, check=True).stdout
    return [p.decode("utf-8", "surrogateescape") for p in out.split(b"\0") if p]


def read(path):
    with open(path, "rb") as fh:
        raw = fh.read()
    if b"\0" in raw[:4096]:
        return None
    for enc in ("utf-8-sig", "utf-8", "cp1251"):
        try:
            return raw.decode(enc)
        except UnicodeDecodeError:
            continue
    return None


def commented_lines(text):
    hits = []
    for n, line in enumerate(text.splitlines(), 1):
        if COMMENTED_RE.match(line):
            hits.append(n)
    return hits


def selftest():
    """Detectors are proven to fire on a sample before their count is trusted."""
    sample = "class C\n{\n    // var x = Compute();\n    // a plain note\n    int M()\n    {\n        return 1;\n    }\n}\n"
    with tempfile.TemporaryDirectory() as work:
        path = os.path.join(work, "sample.cs")
        with open(path, "w", encoding="utf-8") as fh:
            fh.write(sample)
        found = commented_lines(read(path))
        if found != [3]:
            print(f"FATAL selftest: commented-code detector found {found}, expected [3]")
            return 1
        copy = os.path.join(work, "copy.cs")
        with open(copy, "w", encoding="utf-8") as fh:
            fh.write(sample)
        hashes = {hashlib.md5(open(p, "rb").read()).hexdigest() for p in (path, copy)}
        if len(hashes) != 1:
            print("FATAL selftest: the duplicate scanner cannot see two identical files")
            return 1
        not_utf8 = os.path.join(work, "legacy.cs")
        open(not_utf8, "wb").write("class Д\ntemplate\n".encode("cp1251"))
        try:
            open(not_utf8, "rb").read().decode("utf-8-sig")
            print("FATAL selftest: the encoding scanner missed a non-UTF-8 file")
            return 1
        except UnicodeDecodeError:
            pass
    print("selftest: detectors fire on their samples")
    return 0


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("--stage", default="baseline")
    ap.add_argument("--selftest", action="store_true")
    ap.add_argument("--list-commented", action="store_true")
    args = ap.parse_args()

    if args.selftest:
        return selftest()

    key = args.stage.lower()
    if key not in LIMITS:
        print(f"FATAL: unknown stage {args.stage}; the levels are: " + ", ".join(LIMITS))
        return 2
    limits = LIMITS[key]

    files = tracked_files()
    if len(files) < 100:
        print(f"FATAL: only {len(files)} tracked files, the scan has no signal")
        return 1

    # a file is only comparable while it exists; a tracked path without content means a broken index
    present = [p for p in files if os.path.isfile(p)]
    fails = []

    nonascii = [p for p in files if any(ord(c) > 127 for c in p)]
    if len(nonascii) > limits["nonascii"]:
        fails.append(f"non-ascii paths {len(nonascii)} > {limits['nonascii']}")

    by_hash = {}
    for p in present:
        if os.path.splitext(p)[1].lower() in SKIP_EXT or os.path.getsize(p) <= 512:
            continue
        by_hash.setdefault(hashlib.md5(open(p, "rb").read()).hexdigest(), []).append(p)
    dupes = [group for group in by_hash.values() if len(group) > 1]
    if len(dupes) > limits["dupes"]:
        fails.append(f"duplicate groups {len(dupes)} > {limits['dupes']}: " +
                     "; ".join(" == ".join(group[:2]) for group in dupes[:3]))

    sources = [p for p in present if p.endswith(".cs") and not p.endswith(".Designer.cs")]
    if len(sources) < 50:
        print(f"FATAL: scanned only {len(sources)} handwritten sources, expected the domain code")
        return 1
    commented, hits = 0, []
    for p in sources:
        text = read(p)
        if text is None:
            continue
        for n in commented_lines(text):
            commented += 1
            hits.append(f"{p}:{n}")
    if args.list_commented:
        print("\n".join(hits))
    if commented > limits["commented"]:
        fails.append(f"commented-out code {commented} > {limits['commented']}")

    enc_hits = []
    for p in present:
        if not p.endswith(TEXT_EXT):
            continue
        try:
            open(p, "rb").read().decode("utf-8-sig")
        except UnicodeDecodeError:
            enc_hits.append(p)
    if enc_hits:
        fails.append("files not encoded as UTF-8: " + ", ".join(enc_hits[:4]))

    print(f"stage={args.stage} files={len(files)} plain_cs={len(sources)} "
          f"nonascii={len(nonascii)} dupes={len(dupes)} commented={commented}")
    for fail in fails:
        print("FAIL", fail)
    return 1 if fails else 0


if __name__ == "__main__":
    sys.exit(main())
