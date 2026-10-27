# -*- coding: utf-8 -*-
"""Final verification + full lists export. Read-only."""
import json
import subprocess
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
PROBE = ROOT / ".workbuddy" / "_probe"

def git(args):
    r = subprocess.run(["git", "-C", str(ROOT)] + args, capture_output=True)
    return r.stdout.decode("utf-8", errors="replace").strip(), r.returncode

def main():
    out = []
    def p(s=""):
        out.append(s)

    p("== verification samples ==")
    files = [
        "README.md",
        "client/Business/BusinessMain.cs",
        "server-business/ModernLua/data/player-growth/growth.module.lua",
        "server-business/Online/CityTour/Resources/original/settings/gtask/gtask_dialog.txt",
        "client/assets/characters/npc_10076.gltf",
        "client/assets/characters/npc_10076.bin",
    ]
    for f in files:
        full = ROOT / f
        if not full.is_file():
            p("[%s] MISSING" % f)
            continue
        d = full.read_bytes()
        eol_out, rc = git(["ls-files", "--eol", "--", f])
        ig_out, _ = git(["check-ignore", "-v", "--", f])
        p("[%s]" % f)
        p("  bytes=%d crlf=%d lf=%d  NUL=%s" % (
            len(d), d.count(b"\r\n"), d.count(b"\n") - d.count(b"\r\n"), b"\0" in d))
        p("  ls-files --eol: %s" % (eol_out or "(not tracked/no output rc=%d)" % rc))
        p("  check-ignore: %s" % (ig_out or "(not ignored)"))
        p("  head32: %s" % d[:32].hex())
        p("")

    # full lists
    txt = (PROBE / "preflight.txt").read_text(encoding="utf-8-sig")
    pre = json.loads("\n".join(l for l in txt.splitlines() if not l.startswith("EXITCODE=")))
    conflicts = {c["path"] for c in pre["conflicts"]}
    man = json.loads(Path(r"D:\temp\CUMULATIVE_MANIFEST.json").read_text(encoding="utf-8"))

    new_files = []
    update_files = []
    for e in man["files"]:
        rel = e["path"]
        if rel in conflicts:
            continue
        if (ROOT / rel).is_file():
            continue  # already-final
        new_files.append(rel)
    for c in pre["conflicts"]:
        if c["reason"] == "unknown local value":
            update_files.append(c["path"])

    (PROBE / "planned_new_files.txt").write_text("\n".join(new_files), encoding="utf-8")
    (PROBE / "planned_update_or_conflict.txt").write_text("\n".join(update_files), encoding="utf-8")

    p("new files list: %d -> planned_new_files.txt" % len(new_files))
    p("update/conflict list: %d -> planned_update_or_conflict.txt" % len(update_files))

    PROBE.joinpath("final_verify.txt").write_text("\n".join(out), encoding="utf-8")
    print("done")

if __name__ == "__main__":
    main()
