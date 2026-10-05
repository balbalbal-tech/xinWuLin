#!/usr/bin/env python3
"""Read-only source/byte checks for documentation. Does not load native code."""
import argparse
import csv
import hashlib
import io
import json
from pathlib import Path
import struct


def require(ok, message):
    if not ok:
        raise ValueError(message)


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--elf", type=Path, required=True)
    p.add_argument("--source-root", type=Path, required=True)
    args = p.parse_args()
    here = Path(__file__).resolve().parent
    witness = json.loads((here / "binary-evidence.json").read_text())
    original = args.elf.read_bytes()
    require(len(original) == witness["elfBytes"], "ELF byte count")
    require(hashlib.sha256(original).hexdigest() == witness["elfSha256"], "ELF identity")
    by_name = {}
    for r in witness["ranges"]:
        data = bytes.fromhex(r["hex"])
        require(len(data) == int(r["endExclusive"], 16) - int(r["address"], 16), "range length")
        require(hashlib.sha256(data).hexdigest() == r["sha256"], "witness hash")
        off = int(r["fileOffset"], 16)
        require(original[off:off + len(data)] == data, "original bytes: " + r["label"])
        by_name[r["label"]] = data
    sources = json.loads((here / "source-manifest.json").read_text())
    text = {}
    for r in sources["files"]:
        data = (args.source_root / r["path"]).read_bytes()
        require(len(data) == r["bytes"], "source length")
        require(hashlib.sha256(data).hexdigest() == r["sha256"], "source sha256")
        git_blob = hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
        require(git_blob == r["gitBlob"], "source git blob")
        text[r["path"]] = data.decode("gbk")
    skills = {r["ID"]: r for r in csv.DictReader(io.StringIO(text["settings/skill/skills.txt"]), delimiter="\t")}
    missiles = {r["ID"]: r for r in csv.DictReader(io.StringIO(text["settings/skill/missles.txt"]), delimiter="\t")}
    for skill, missile in (("1", "74"), ("3", "71"), ("701", "199")):
        require(skills[skill]["Series"] == "7", "ordinary Series binding")
        require(skills[skill]["MissleID"] == missile, "ordinary missile binding")
        require(skills[skill]["DamageType"] == "0", "selected damage type")
        require(missiles[missile]["Type"] == "0", "selected missile type")
    require(len(by_name["g_SeriesArrib initial data"]) == 49 and by_name["g_SeriesArrib initial data"][0] == 100, "initial series table")
    require(0x1387714 + struct.unpack("<i", by_name["action8 jump slot"])[0] == 0x5AE673, "command8 jump slot")
    require(by_name["OnDeath name"] == b"OnDeath\0", "script callback name")
    for variant in ("PVE", "PVP"):
        require(by_name[f"destiny minimum {variant} key"] == f"gblvarDestinyAdjustPermillMin_{variant}\0".encode(), "minimum key")
        require(by_name[f"destiny maximum {variant} key"] == f"gblvarDestinyAdjustPermillMax_{variant}\0".encode(), "maximum key")
    print(json.dumps({"kind": "documentation byte/source/binding verification", "passed": True,
                      "sourceFiles": len(sources["files"]), "elfWitnessRanges": len(witness["ranges"]),
                      "elfWitnessBytes": sum(len(bytes.fromhex(r["hex"])) for r in witness["ranges"]),
                      "selectedSkillMissileBindings": 3, "originalGsExecuted": False,
                      "runtimeCombatImplemented": False, "completeOrdinaryHpGoldenVectors": False,
                      "completeDeathLifecycle": False, "legalTargetProfileProven": False}, indent=2))


if __name__ == "__main__":
    main()
