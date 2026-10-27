# -*- coding: utf-8 -*-
"""Generate the commit-scope summary (modified + new), with exclusions. Read-only."""
import subprocess
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
OUT = ROOT / ".workbuddy" / "_probe" / "apply_commit_scope.txt"

def git(args):
    r = subprocess.run(["git", "-C", str(ROOT)] + args, capture_output=True)
    return r.stdout.decode("utf-8", errors="replace")

def main():
    out = []
    def p(s=""):
        out.append(str(s))

    status = git(["status", "--porcelain", "-uall"]).splitlines()
    modified = []
    new = []
    other = []
    for line in status:
        if len(line) < 4:
            continue
        code, path = line[:2], line[3:]
        # git quotes non-ascii paths; leave as-is but note
        if code == " M" or code == "M " or code == "MM":
            modified.append(path)
        elif code == "??":
            if path.startswith(".workbuddy/") or path.startswith(".cumulative-source-backup-"):
                continue
            new.append(path)
        else:
            other.append(line)

    p("== summary ==")
    p("modified: %d" % len(modified))
    p("new (excluding .workbuddy and backup): %d" % len(new))
    if other:
        p("other statuses: %d" % len(other))
        for o in other[:40]:
            p("  %s" % o)
    p("")
    p("== new files by top-level dir ==")
    c1 = Counter(x.split("/")[0] for x in new)
    for k, v in c1.most_common():
        p("  %5d  %s" % (v, k))
    p("")
    p("== new files by second-level dir (top 40) ==")
    c2 = Counter("/".join(x.split("/")[:2]) for x in new)
    for k, v in c2.most_common(40):
        p("  %5d  %s" % (v, k))
    p("")
    p("== excluded (not for commit) ==")
    p("  .cumulative-source-backup-20261008T052652Z-00e75475/  (installer transaction backup)")
    p("  .workbuddy/                                            (tool/probe data)")
    p("  *.log x40                                              (already gitignored)")
    p("")
    p("== modified files (68) ==")
    for m in modified:
        p("  %s" % m)
    p("")
    p("== new files (full list) ==")
    for n in new:
        p("  %s" % n)

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT, "| modified=%d new=%d" % (len(modified), len(new)))

if __name__ == "__main__":
    main()
