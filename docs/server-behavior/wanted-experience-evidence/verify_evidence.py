#!/usr/bin/env python3
"""Verify finite static bytes and conditional arithmetic vectors; never execute GS."""
import argparse
import hashlib
import json
import math
from pathlib import Path
import struct


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path)
    args = parser.parse_args()
    root = Path(__file__).resolve().parent
    manifest = json.loads((root / "evidence-manifest.json").read_text())
    original = args.elf.read_bytes() if args.elf else None
    if original is not None:
        assert len(original) == manifest["original"]["bytes"]
        assert hashlib.sha256(original).hexdigest() == manifest["original"]["sha256"]
        assert original[:6] == b"\x7fELF\x02\x01"
        phoff = struct.unpack_from("<Q", original, 32)[0]
        phsize, phnum = struct.unpack_from("<HH", original, 54)
        segments = []
        for i in range(phnum):
            kind, flags, off, va, pa, size, memsize, align = struct.unpack_from(
                "<IIQQQQQQ", original, phoff + i * phsize)
            if kind == 1:
                segments.append((va, size, off))

        def file_offset(va):
            for base, size, off in segments:
                if base <= va < base + size:
                    return off + va - base
            raise AssertionError(hex(va))

    for item in manifest["artifactFiles"]:
        data = (root / item["path"]).read_bytes()
        assert len(data) == item["bytes"], item["path"]
        assert hashlib.sha256(data).hexdigest() == item["sha256"], item["path"]

    for item in manifest["ranges"]:
        data = (root / item["rawFile"]).read_bytes()
        assert len(data) == item["bytes"], item["name"]
        assert hashlib.sha256(data).hexdigest() == item["sha256"], item["name"]
        if original is not None:
            off = int(item["fileOffset"], 0)
            assert off == file_offset(int(item["startVA"], 0))
            assert data == original[off:off + item["bytes"]], item["name"]
    for item in manifest["registration"] + manifest["constants"]:
        if original is not None:
            off = int(item["fileOffset"], 0)
            assert off == file_offset(int(item.get("pairVA", item.get("va")), 0))
            data = bytes.fromhex(item["hex"])
            assert original[off:off + len(data)] == data, item["name"]

    callback = (root / "source-player_level_up.lua").read_bytes()
    assert hashlib.sha1(b"blob " + str(len(callback)).encode() + b"\0" + callback).hexdigest() == "2af7147dd2bd61f193923cc1f525b8bb2e26f76f"

    catalog = (root / "uplevel.txt").read_bytes()
    src = manifest["configuration"]
    assert len(catalog) == src["bytes"]
    assert hashlib.sha256(catalog).hexdigest() == src["sha256"]
    assert hashlib.sha1(b"blob " + str(len(catalog)).encode() + b"\0" + catalog).hexdigest() == src["gitBlob"]
    rows = [line.split("\t") for line in catalog.decode("gbk").splitlines()]
    assert len(rows) == 101
    assert all(int(row[0]) == i for i, row in enumerate(rows[1:], 1))
    assert all(len(row) == 4 and row[2] == "" for row in rows[1:])
    threshold = {int(r[0]): int(r[1]) for r in rows[1:]}
    potential = {int(r[0]): int(r[3]) for r in rows[1:]}
    assert threshold[1] == 0 and threshold[2] == 10 and threshold[100] == 2_000_000_000

    # This transparent arithmetic model checks the published conditional vectors.
    # It is neither an emulator nor a test of original-GS runtime behavior.
    vectors = json.loads((root / "golden-vectors.json").read_text())["vectors"]
    steps = 0
    no_write_steps = 0
    actor_exp_write_checks = 0
    for vector in vectors:
        state = dict(vector["initial"])
        assert isinstance(state["exp"], int) and 0 <= state["exp"] <= 2_000_000_000
        gates = {"globalLevelCap": 0, "predicate5": False, "predicate6": False}
        gates.update(vector.get("awardGates", {}))
        for step in vector["steps"]:
            actual = {"dispatch": None}
            if step["action"] == "ModifyExp":
                assert math.isfinite(step["award"]) and step["award"] > 0
                delta = math.trunc(min(step["award"], 2_000_000_000))
                allowed = (gates["globalLevelCap"] == 0 or state["level"] < gates["globalLevelCap"])
                allowed = allowed and not gates["predicate5"] and not gates["predicate6"]
                actual["actorExpWritten"] = allowed
                actor_exp_write_checks += 1
                if allowed:
                    before_clamp = state["exp"] + delta
                    assert 0 <= before_clamp <= 4_000_000_000 < 2**63
                    state["exp"] = min(before_clamp, abs(threshold[100]))
                else:
                    no_write_steps += 1
                actual["returnExp"] = state["exp"]
            elif step["action"] == "LevelUp":
                ok = not state["forbid"] and state["level"] <= 98
                ok = ok and state["exp"] >= threshold[state["level"] + 1]
                actual["nativeSuccess"] = ok
                if ok:
                    target = state["level"] + 1
                    state["level"] = target
                    state["exp"] -= threshold[target]
                    state["exp"] = min(state["exp"], abs(threshold[100]))
                    state["potential"] += potential[target]
                    actual["dispatch"] = target
            elif step["action"] == "ForbitLevelUp":
                state["forbid"] = math.trunc(step["value"]) != 0
            else:
                raise AssertionError(step["action"])
            actual.update(state)
            assert actual == step["expected"], (vector["name"], actual, step["expected"])
            steps += 1
    print(json.dumps({"success": True, "finiteRanges": len(manifest["ranges"]),
                      "registrationPairs": len(manifest["registration"]),
                      "configurationRows": len(rows) - 1, "staticVectors": len(vectors),
                      "staticVectorSteps": steps, "actorExpWriteChecks": actor_exp_write_checks,
                      "earlyReturnNoWriteSteps": no_write_steps, "originalExecuted": False,
                      "originalBytesChecked": original is not None}))


if __name__ == "__main__":
    main()
