#!/usr/bin/env python3
"""Read-only finite byte/row closure check; no GS/Lua execution or compilation."""
import hashlib
import json
from pathlib import Path
import sys

root = Path(sys.argv[1]).resolve() if len(sys.argv) > 1 else Path(__file__).resolve().parents[2]
resources = root / "server-business/Online/StarterStory/Resources"
raw_manifest = (resources / "manifest.json").read_bytes()
raw_contract = (resources / "first-slice-source-contract.json").read_bytes()
assert hashlib.sha256(raw_manifest).hexdigest() == "bfb37d6cad40025f5217d1a05db81146a331ce5117211d34ed3cf51ebab7deaf"
assert hashlib.sha256(raw_contract).hexdigest() == "a75fd44be6a86cf01f2ff8c41b9fa851c09b335d0d8d40411f11ae534dc19eec"
manifest = json.loads(raw_manifest)
contract = json.loads(raw_contract)
assert manifest["sourceCommit"] == contract["sourceCommit"] == "5988037fa7f800370581c30c23d3b12a37655a9c"
assert manifest["originalExecuted"] is False
sources = {}
for entry in manifest["files"]:
    data = (resources / "original" / entry["path"]).read_bytes()
    assert len(data) == entry["bytes"]
    assert hashlib.sha256(data).hexdigest() == entry["sha256"]
    assert hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest() == entry["gitBlob"]
    if entry["path"].endswith(".txt"):
        sources[entry["path"]] = data.decode("gbk").replace("\r\n", "\n").split("\n")
assert len(manifest["files"]) == 10
rows = 0
for prop, path in (
    ("tasks", "settings/gtask/gtask_main.txt"),
    ("conditions", "settings/gtask/gtask_condition.txt"),
    ("actionsAndRewards", "settings/gtask/gtask_prize.txt"),
    ("dialogs", "settings/gtask/gtask_dialog.txt"),
):
    for row in contract[prop]:
        assert sources[path][row["line"] - 1].split("\t") == row["cells"]
        rows += 1
for row in contract["weapon"]["rows"]:
    assert sources["settings/item/weapon.txt"][row["line"] - 1].split("\t") == row["cells"]
    rows += 1
assert [int(row["cells"][1]) for row in contract["tasks"]] == [261, 262, 263]
assert [row["cells"][7:9] for row in contract["tasks"]] == [["241", "243&964"], ["241", "243&244"], ["241&657", "243&245&657"]]
assert all(row["cells"][9:13] == ["3;50", "3;50", "-1", "-1"] for row in contract["tasks"])
weapon = contract["weapon"]["rows"][0]["cells"]
assert weapon[:5] == ["侠少护腕", "0", "0", "10015", "35"] and weapon[14] == "1"
assert all(row["cells"][23] == "" for row in contract["dialogs"])
print(json.dumps({"passed": True, "rawOriginals": 10, "exactRows": rows, "sourceCommit": manifest["sourceCommit"],
                  "originalExecuted": False, "csharpBuildInvokedByVerifier": False}, ensure_ascii=False))
