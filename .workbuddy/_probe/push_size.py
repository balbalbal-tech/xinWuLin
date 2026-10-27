# -*- coding: utf-8 -*-
"""Measure push size for 70327390 vs 1961fd43 + inspect remotes. Read-only."""
import subprocess
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
OUT = ROOT / ".workbuddy" / "_probe" / "push_size.txt"
HEAD = "70327390dc5e4071ee8296ab98157fa1f230eeb2"
PREV = "1961fd433e99ada95a0215d9f5e63dc72e88d398"

def git(args):
    r = subprocess.run(["git", "-C", str(ROOT)] + args, capture_output=True)
    return r.stdout.decode("utf-8", errors="replace")

def main():
    out = []
    def p(s=""):
        out.append(str(s))

    p("== remotes ==")
    p(git(["remote", "-v"]).strip() or "(none)")
    p("branch remote: %s" % git(["config", "branch.main.remote"]).strip())
    p("branch merge : %s" % git(["config", "branch.main.merge"]).strip())
    p("")

    revs = git(["rev-list", "--objects", HEAD, "^" + PREV]).splitlines()
    pairs = []
    for line in revs:
        line = line.strip()
        if not line:
            continue
        parts = line.split(" ", 1)
        sha = parts[0]
        path = parts[1] if len(parts) > 1 else ""
        pairs.append((sha, path))
    p("new objects in range: %d" % len(pairs))

    inp = ("\n".join(sha for sha, _ in pairs) + "\n").encode()
    r = subprocess.run(["git", "-C", str(ROOT), "cat-file",
                        "--batch-check=%(objectname) %(objecttype) %(objectsize)"],
                       input=inp, capture_output=True)
    sizes = {}
    for line in r.stdout.decode().splitlines():
        parts = line.split()
        if len(parts) == 3:
            sizes[parts[0]] = (parts[1], int(parts[2]))

    total = 0
    counts = {}
    big = []
    for sha, path in pairs:
        t, s = sizes.get(sha, ("?", 0))
        counts[t] = counts.get(t, 0) + 1
        total += s
        if s > 2 * 1024 * 1024:
            big.append((s, sha, path))

    p("")
    p("== totals ==")
    p("object types: %s" % counts)
    p("raw total: %.1f MB" % (total / 1024 / 1024))
    p("(note: push sends deltified pack; raw is an upper bound)")
    p("")
    p("== files > 2MB among new blobs (top 40) ==")
    big.sort(reverse=True)
    for s, sha, path in big[:40]:
        p("  %8.2f MB  %s  %s" % (s / 1024 / 1024, sha[:12], path))

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
