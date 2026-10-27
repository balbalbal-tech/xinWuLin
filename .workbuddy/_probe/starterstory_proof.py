# -*- coding: utf-8 -*-
"""Confirm: Resources files are required-baseline LF blobs; disk is their CRLF form. Read-only."""
import json
import subprocess
from pathlib import Path

ROOT = Path(r"D:\xinWuLin")
MAN = Path(r"D:\temp-fix\CUMULATIVE_MANIFEST.json")
OUT = ROOT / ".workbuddy" / "_probe" / "starterstory_proof.txt"

def main():
    out = []
    def p(s=""):
        out.append(str(s))

    man = json.loads(MAN.read_text(encoding="utf-8"))
    req = {e["path"]: e for e in man.get("requiredBaselineFiles", [])}
    rel_dir = "server-business/Online/StarterStory/Resources"
    names = [
        "first-slice-source-contract.json", "manifest.json",
        "original/script/lib/globalfunctions.lua", "original/script/system_switch_config.lua",
        "original/script/task/global_task/gtask_data.lua", "original/script/task/global_task/gtask_head.lua",
        "original/script/task/global_task/npc_talk.lua",
        "original/settings/gtask/gtask_condition.txt", "original/settings/gtask/gtask_dialog.txt",
        "original/settings/gtask/gtask_main.txt", "original/settings/gtask/gtask_prize.txt",
        "original/settings/item/weapon.txt",
    ]
    in_req = 0
    for n in names:
        path = rel_dir + "/" + n
        e = req.get(path)
        if e:
            in_req += 1
            alts = e.get("windowsCheckoutAlternates", [])
            alt = alts[0] if alts else None
            p("%s" % path)
            p("   required-baseline: YES  bytes=%s sha=%s" % (e["bytes"], e["sha256"][:16]))
            if alt:
                p("   registered CRLF alternates: state=%s checkout bytes=%s" % (alt["state"], alt["checkout"]["bytes"]))
        else:
            p("%s" % path)
            p("   required-baseline: NO")
    p("")
    p("in required list: %d / %d" % (in_req, len(names)))
    p("")

    # HEAD blob (LF) length for the two pin files
    for n, code_expected in (("manifest.json", 3878), ("first-slice-source-contract.json", 13324)):
        r = subprocess.run(["git", "-C", str(ROOT), "cat-file", "blob", "HEAD:%s/%s" % (rel_dir, n)],
                           capture_output=True)
        blob = r.stdout
        disk = (ROOT / rel_dir / n).read_bytes()
        p("%s:" % n)
        p("   HEAD blob (LF canonical): %d bytes  == code expected %d : %s" % (len(blob), code_expected, len(blob) == code_expected))
        p("   disk (CRLF checkout):     %d bytes  (blob CRLF-ized: %d)" % (len(disk), len(blob.replace(b"\n", b"\r\n"))))
        p("   disk == blob.replace(LF->CRLF): %s" % (disk == blob.replace(b"\n", b"\r\n")))

    OUT.write_text("\n".join(out), encoding="utf-8")
    print("written", OUT)

if __name__ == "__main__":
    main()
