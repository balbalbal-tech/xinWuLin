#!/usr/bin/env python3
"""Documentation verification only. Never loads/executes the original GS ELF."""
import argparse
import hashlib
import json
import math
from pathlib import Path
import struct

HERE = Path(__file__).resolve().parent


def sha256(data):
    return hashlib.sha256(data).hexdigest()


def require(condition, message):
    if not condition:
        raise ValueError(message)


def i32(value):
    require(-(1 << 31) <= value < (1 << 31), "outside documented nonoverflow domain")
    return value


def trunc100(value):
    i32(value)
    return (abs(value) // 100) * (-1 if value < 0 else 1)


def trunc_float(value):
    require(math.isfinite(value), "nonfinite conversion")
    return i32(math.trunc(value))


def f32(value):
    return struct.unpack("<f", struct.pack("<f", value))[0]


def hit(v):
    den = f32(f32(v["A"]) * max(f32(v["D"]), f32(1)))
    require(den > 0, "invalid denominator")
    q = trunc_float(float(f32(v["H"])) * 100.0 / float(den))
    # Keep the original 100-minus intermediates inside the asserted valid domain.
    dodge = i32(i32(100 - i32(q * v["B"])) + v["reduce"])
    result = i32(i32(100 - dodge) + v["bonus"])
    return min(max(result, v["minRate"]), v["maxRate"])


def attack(v):
    low, high = v["low"], v["high"]
    total = i32(low + high)
    if total <= 0:
        return 0
    mode = v["mode"]
    if mode == 1:
        return low
    if mode == 2:
        return high
    midpoint = (abs(total) // 2) * (-1 if total < 0 else 1)
    if mode == 3:
        return midpoint
    require(mode == 0 and high >= low, "only the documented ordered mode0 range")
    value = low
    if high != low:
        require(v["cRandDraw"] >= 0, "rand draw must be nonnegative")
        value = i32(low + v["cRandDraw"] % i32(high - low))
    require(v["override"] in ("none", "max", "midpoint"), "unknown branch")
    return high if v["override"] == "max" else midpoint if v["override"] == "midpoint" else value


def factor(v):
    s = 0
    for k in "ABCDE":
        s = i32(s + trunc100(v["factors"][k] * v["stats"][k]))
    f = v["factors"]
    value = float(trunc100(f["X"] * v["attack"]))
    value += (1.0 + float(f["Y"]) * float(v["level"]) / 100.0) * float(s)
    value += float(trunc100(f["F"] * v["weapon"]))
    value = float(f["Z"]) + value
    return trunc_float(value)


def probability(v):
    n = i32(trunc100(v["PA"] * v["attack"]) + i32(v["PB"] * v["effectiveLevelDifference"]))
    n = i32(n + trunc100(v["PC"] * v["level"]))
    return max(i32(trunc100(n * v["PD"]) + v["PX"]), 0)


def cap(v):
    require(v["adjustment"] == "absent_or_identity", "unknown adjustment")
    return min(v["damage"], v["M"]) if v["M"] > 0 else v["damage"]


def rng(v):
    seed, outcomes = v["seed"], []
    for p in v["probabilities"]:
        seed = (seed * 3877 + 29573) & 0xFFFFFFFF
        outcomes.append({"seed": seed, "draw": seed % 100, "pass": seed % 100 < p})
    return outcomes


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--elf", type=Path)
    parser.add_argument("--source-root", type=Path)
    args = parser.parse_args()
    cases = json.loads((HERE / "static-vectors.json").read_text())
    counts = {}
    for name, model in (("hit", hit), ("attack", attack), ("factor", factor),
                        ("probability", probability), ("cap", cap), ("rng", rng)):
        for v in cases[name]:
            require(model(v) == v["expected"], f"{name}/{v['id']} mismatch")
        counts[name] = len(cases[name])
    # The explicit attack input, rather than computed damage, distinguishes PA.
    require(cases["probability"][0]["computedDamageNotInput"] != cases["probability"][0]["attack"], "PA regression collapsed")
    provenance = json.loads((HERE / "source-manifest.json").read_text())
    source_count = 0
    if args.source_root is not None:
        for item in provenance["files"]:
            data = (args.source_root / item["path"]).read_bytes()
            git_hash = hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
            require(len(data) == item["bytes"] and sha256(data) == item["sha256"] and git_hash == item["gitBlob"], "source hash mismatch: " + item["path"])
            source_count += 1
    evidence = json.loads((HERE / "binary-evidence.json").read_text())
    image = None
    if args.elf is not None:
        image = args.elf.read_bytes()
        require(len(image) == evidence["elfBytes"] and sha256(image) == evidence["elfSha256"], "ELF identity mismatch")
    checked = 0
    for item in evidence["ranges"]:
        data = bytes.fromhex(item["hex"])
        require(len(data) == int(item["endExclusive"], 16) - int(item["address"], 16), "range size")
        require(sha256(data) == item["sha256"], "embedded witness hash")
        if image is not None:
            off = int(item["fileOffset"], 16)
            require(image[off:off + len(data)] == data, "ELF witness mismatch: " + item["label"])
            checked += 1
    by_name = {r["label"]: bytes.fromhex(r["hex"]) for r in evidence["ranges"]}
    require(struct.unpack("<Q", by_name["KSkill virtual slot +0x10"])[0] == 0x6B13E4, "UseAR getter binding")
    require(struct.unpack("<d", by_name["double 100"])[0] == 100.0, "double constant")
    require(struct.unpack("<f", by_name["float 1"])[0] == 1.0, "float constant")
    require(0x13879A4 + struct.unpack("<i", by_name["ordinary magic index10 jump slot"])[0] == 0x5C6B1D, "ordinary magic10 branch")
    print(json.dumps({
        "kind": "static documentation arithmetic and byte verification",
        "passed": True,
        "vectorCounts": counts,
        "vectors": sum(counts.values()),
        "sourceFilesMatched": source_count,
        "embeddedWitnessesChecked": len(evidence["ranges"]),
        "originalElfRangesMatched": checked,
        "sourceAndElfVerified": args.elf is not None and args.source_root is not None,
        "nativeGsExecution": False,
        "runtimeCombatImplementation": False,
        "ordinaryHpClosure": False,
        "independentReview": "read-only finite arithmetic/entry binding review; no GS execution and no complete group0 review"
    }, indent=2))


if __name__ == "__main__":
    main()
