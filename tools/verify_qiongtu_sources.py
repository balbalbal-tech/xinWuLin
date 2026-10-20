#!/usr/bin/env python3
"""Verify a source-only Qiongtu handoff. Does not run original binaries."""
import hashlib
import json
import sys
from pathlib import Path

root = Path(sys.argv[1]).resolve()
manifest = json.loads((root / "evidence/SOURCE_PINS.json").read_text())
for pin in manifest["originalFiles"]:
    path = root / pin["file"]
    data = path.read_bytes()
    assert len(data) == pin["bytes"], pin["file"]
    assert hashlib.sha256(data).hexdigest() == pin["sha256"], pin["file"]
    assert hashlib.sha1(f"blob {len(data)}\0".encode() + data).hexdigest() == pin["gitBlob"], pin["file"]
assert (root / "evidence/source/穷途棍法.lua").read_bytes() == (
    root / "overlay/server-business/Online/CombatSkills/Resources/qiongtu/2336.lua"
).read_bytes()
profile = root / "overlay/client/SkillVisual/Qiongtu/Source/qiongtu-m1.json"
assert hashlib.sha256(profile.read_bytes()).hexdigest() == "047c65c5a688946f2ff5db79e72b3088e43813fc760828d3c73dfff3f4fc063c"
p = json.loads(profile.read_text())
assert p["GsRootId"] == 2336 and p["UnitySpellId"] == 11802
assert p["DefaultStageDurationsMs"] == [0, 166, 166, 266]
assert len(p["Tracks"]) == 126
assert len({t["Path"] for t in p["Tracks"]}) == 42
assert sum(len(t["Keys"]) for t in p["Tracks"]) == 973
assert len([t for t in p["Tracks"] if t["Path"] == "\u3000\ue813\ue811"]) == 3
assert max(k[0] for t in p["Tracks"] for k in t["Keys"]) == .8333334
row = json.loads((root / "evidence/source/unity-11802-row.json").read_text())
assert row["native"]["spellID"] == 11802
assert row["study"][0]["Id"] == 1597 and row["initialSkill"]
cast = row["casts"][0]
assert cast["soundGo"] is None and cast["spellSoundCatalog"] == "qsgf"
assert cast["spellHurtSfx"] == "sfx_gb_skr2004_sf|0"
assert row["effects"][0]["spellSelectArgs"][:2] == [2.5, 90.0]
assert row["effects"][0]["spellSelectMode"] == 2
gs = json.loads((root / "evidence/QIONGTU_GS_ROW.json").read_text())
assert gs["ID"] == "2336" and gs["WeaponLimit"] == "32" and gs["ValidObject"] == "128"
assert gs["MissleID"] == "69" and gs["MissleWaitTime"] == "16" and gs["SubSkill1ID"] == "2340"
print("PASS QIONGTU_SOURCE pins, exact derived profile, Study, sound/hurt fields and explicit missile/child gaps")
