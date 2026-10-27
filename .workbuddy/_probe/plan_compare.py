# -*- coding: utf-8 -*-
"""Compare PLAN.json new files vs git untracked. Read-only."""
import json
import subprocess
from pathlib import Path
from collections import Counter

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"
BACKUP = ROOT / ".cumulative-source-backup-20261008T052652Z-00e75475"
OUT = PROBE / "plan_compare.txt"

def main():
    out = []
    def p(s=""):
        out.append(s)

    plan = json.loads((BACKUP / "PLAN.json").read_text(encoding="utf-8"))
    p("plan total: %d" % len(plan))
    disp = Counter(it["disposition"] for it in plan)
    p("disposition counts:")
    for k, v in disp.most_common():
        p("  %-40s %d" % (k, v))

    new_files = [it["path"] for it in plan if not it["before"]["exists"]]
    updated = [it["path"] for it in plan if it["before"]["exists"]]
    p("")
    p("new (before missing): %d" % len(new_files))
    p("updated (before exists): %d" % len(updated))

    r = subprocess.run(["git", "-C", str(ROOT), "ls-files", "--others", "--exclude-standard"],
                       capture_output=True)
    unt = set(r.stdout.decode("utf-8", errors="replace").splitlines())
    unt = {u for u in unt if not u.startswith(".workbuddy/") and not u.startswith(".cumulative-source-backup-")}
    p("untracked project files now: %d" % len(unt))

    new_set = set(new_files)
    missing = sorted(new_set - unt)
    extra = sorted(unt - new_set)
    p("")
    p("new files NOT present in untracked: %d" % len(missing))
    for m in missing:
        p("  MISSING-UNTRACKED: %s" % m)
    p("")
    p("untracked entries not in new list: %d (first 60)" % len(extra))
    for e in extra[:60]:
        p("  EXTRA: %s" % e)

    # check ignore status of the missing ones
    if missing:
        r2 = subprocess.run(["git", "-C", str(ROOT), "check-ignore", "-v", "--stdin"],
                            input="\n".join(missing).encode(), capture_output=True)
        p("")
        p("check-ignore results for missing:")
        p(r2.stdout.decode("utf-8", errors="replace"))
        p("(exit=%d)" % r2.returncode)

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
