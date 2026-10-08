#!/usr/bin/env python3
"""Offline exact-byte source audit and independent finite binary32 vectors; no GS/Lua execution."""
from pathlib import Path
import argparse
import hashlib
import json
import math
import re
import struct

ROOT = Path(__file__).resolve().parents[1]
COMMIT = "5988037fa7f800370581c30c23d3b12a37655a9c"
SOURCES = {
    "teacher.lua": ("bb9a06191ce2131ccdeaadbd0004fd435ca76f04", "38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3"),
    "skill_tree.lua": ("f29dd8887093ed360db3112f39abd7e5b8ec1c94", "e00f08664e7e00b68f30326e767edbf6db5038b469599fc05ca36317847db361"),
    "faction_head.lua": ("41aaa67efcbdd2a1e4daff4051a553be533edc31", "5bedf6886a05fcad40f1014592d71fddad72dc245baa7060774d6361f3c66b41"),
    "skills.txt": ("965d2b04a914b5aa486dfa7ddb920beb4487b56d", "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5"),
}
checks = 0

def check(value, message):
    global checks
    checks += 1
    if not value:
        raise AssertionError(message)

def original(name):
    data = (ROOT / "source" / name).read_bytes()
    blob, sha = SOURCES[name]
    check(hashlib.sha256(data).hexdigest() == sha, name + " SHA256")
    check(hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest() == blob, name + " Git blob")
    return data.decode("gb18030")

def no_comments(source):
    return re.sub(r"--[^\r\n]*", "", source)

def extract():
    teacher = original("teacher.lua")
    skills = original("skills.txt").splitlines()
    headers = skills[0].split("\t")
    rows = {}
    for line in skills[1:]:
        cells = line.split("\t")
        if not cells[0].isdigit():
            continue
        skill_id = int(cells[0])
        check(skill_id not in rows, "unique source skills row")
        rows[skill_id] = dict(zip(headers, cells))
    entries = []
    for match in re.finditer(r"\[(\d+)\]\s*=\s*\{\s*levelless\s*=\s*\{([^}]*)\}\s*,(.*?)\n\s*\}", no_comments(teacher), re.S):
        skill_id = int(match[1]); less = list(map(int, re.findall(r"-?\d+", match[2]))); points = []
        for point in re.finditer(r"\[(\d+)\]\s*=\s*\{([^}]+)\}", match[3]):
            check(int(point[1]) == len(points) + 1, "keypoint source order")
            values = list(map(int, re.findall(r"-?\d+", point[2])))
            check(len(values) == 4, "four fields")
            points.append(values)
        check(len(points) == less[0] and len(less) == 3 + less[1] * 2, "source counts")
        check(all(a[0] < b[0] for a, b in zip(points, points[1:])), "strict source abscissas")
        check(less[2] in (0, 1), "source relationship")
        row = rows[skill_id]
        check(int(row["Faction"]) == 1 and int(row["Route"]) == 4, "GS definition teacher route")
        entries.append({"skillId": skill_id, "name": row["Name"], "configuredMaxLevel": int(row["MaxLevel"]),
            "teacherMaxLevel": points[-1][0], "relationship": less[2],
            "prerequisites": [{"skillId": less[i], "effectiveLevel": less[i+1]} for i in range(3, len(less), 2)],
            "keypoints": [{"skillLevel": r[0], "playerLevel": r[1], "experience": r[2], "displayedReputation": r[3]} for r in points]})
    check([row["skillId"] for row in entries] == list(range(33, 45)), "full pinned teacher domain")
    conflicts = [row for row in entries if row["configuredMaxLevel"] != row["teacherMaxLevel"]]
    check([(r["skillId"], r["configuredMaxLevel"], r["teacherMaxLevel"]) for r in conflicts] == [(44, 1, 5)], "preserve source44 disagreement")
    check("if GetPlayerFaction() == 1 and GetPlayerRoute() == 4 then" in teacher, "teacher entrance route gate")
    helper = no_comments(original("skill_tree.lua"))
    check("if (HaveLearnedSkill(id)==1)" in helper, "owned shortcut")
    check("if (GetReputation()" not in helper, "reputation condition inactive")
    check("if not skillLevel then" in helper, "nil guard is not zero guard")
    check("floor(needExp + (skillLevel - 1) * skillLevel * SKILLS[id][2][3] / 2)" in helper, "finite XP formula")
    canlearn = helper.split("function canlearnskill(id)", 1)[1].split("function learnskill(id)", 1)[0]
    tokens = ["GetLevel()", "GetExp()", "Calfroskill(id)", "GetCash()"]
    check([canlearn.index(t) for t in tokens] == sorted(canlearn.index(t) for t in tokens), "failure gate order")
    check("GetCash() >= (needExp / 2)" in helper and "Pay(floor(needExp/2))" in helper, "cash predicate vs debit distinction")
    yeslearn = helper.split("function yeslearn()", 1)[1]
    tokens = ["ModifyExp(-needExp)", "Pay(floor(needExp/2))", "LearnSkill(id)", "LevelUpSkill(id)", "afterlearnskill(id)"]
    check([yeslearn.index(t) for t in tokens] == sorted(yeslearn.index(t) for t in tokens), "source mutation order only; no atomicity claim")
    faction = no_comments(original("faction_head.lua"))
    check("function learn_skill(route_seq)" in faction and "if GetPlayerRoute() ~= route_seq then" in faction and "AllowLearnSkill()" in faction, "teacher route opening helper")
    return {"schema": "DETACHED-GS-Shaolin-teacher-quotes-v1", "sourceCommit": COMMIT,
        "teacherFaction": 1, "teacherRoute": 4, "skills": entries}

def f32(value):
    return struct.unpack("<f", struct.pack("<f", value))[0]

def linear(points, x, column):
    x = f32(x)
    for lo, hi in zip(points, points[1:]):
        x0, x1, y0, y1 = map(f32, (lo["skillLevel"], hi["skillLevel"], lo[column], hi[column]))
        if x == x0: return y0
        if x == x1: return y1
        if x0 < x < x1:
            return f32(f32(f32(x - x0) * f32(f32(y1 - y0) / f32(x1 - x0))) + y0)
    return None

def vectors(catalog):
    result = []
    for row in catalog["skills"]:
        if row["configuredMaxLevel"] != row["teacherMaxLevel"]: continue
        points = row["keypoints"]
        check(linear(points, 0, "playerLevel") is None, "native below range does not clamp")
        check(linear(points, row["teacherMaxLevel"] + 1, "playerLevel") is None, "native above range does not extrapolate")
        for current in range(row["teacherMaxLevel"]):
            level = linear(points, current + 1, "playerLevel")
            reputation = linear(points, current + 1, "displayedReputation")
            check(level == int(level), "finite player level exact integer")
            cost = points[0]["experience"] + (current - 1) * current * points[1]["experience"] // 2
            double_cost = math.floor(float(points[0]["experience"]) + (current - 1.) * current * points[1]["experience"] / 2.)
            check(cost == double_cost and cost % 2 == 0, "finite XP exact and cash even")
            result.append({"skillId": row["skillId"], "currentEffectiveLevel": current,
                "requiredPlayerLevel": int(level), "experienceCost": cost, "cashDebit": cost // 2,
                "displayedReputation": math.floor(reputation)})
    check(len(result) == 87, "all admitted vectors")
    return {"method": "independent finite source plus retained native binary32 reconstruction; not GS execution", "vectors": result}

def witness():
    index = json.loads((ROOT / "evidence/artifact-hashes.json").read_text())
    for path in (ROOT / "evidence").iterdir():
        if path.name == "artifact-hashes.json": continue
        key = "disassembly/" + path.name if path.suffix in (".bin", ".asm") else path.name
        check(hashlib.sha256(path.read_bytes()).hexdigest() == index[key], "retained witness " + path.name)
    metadata = json.loads((ROOT / "evidence/binary-evidence.json").read_text())
    for row in metadata["ranges"]:
        path = ROOT / "evidence" / (row["name"] + ".bin")
        if not path.exists(): continue
        data = path.read_bytes()
        check(data == bytes.fromhex(row["hex"]) and len(data) == row["bytes"], "binary ranges internally exact")
    data = (ROOT / "evidence/linear_value_complete.bin").read_bytes()
    for opcode in ("f30f5cc1", "f30f5ccb", "f30f5ed9", "f30f5cc3", "f30f59c1", "f30f58c2"):
        check(bytes.fromhex(opcode) in data, "native scalar float arithmetic witness")
    check(bytes.fromhex("ba0100000089c64889cfe81dee68ff") in (ROOT / "evidence/get_skill_level_wrapper_complete.bin").read_bytes(), "effective getter true flag")

def encoded(value):
    return (json.dumps(value, ensure_ascii=False, indent=2) + "\n").encode()

if __name__ == "__main__":
    parser = argparse.ArgumentParser(); parser.add_argument("--write", action="store_true"); args = parser.parse_args()
    catalog = extract(); finite = vectors(catalog); witness()
    for name, value in (("teacher-catalog.json", catalog), ("teacher-vectors.json", finite)):
        path = ROOT / "source" / name
        if args.write: path.write_bytes(encoded(value))
        check(path.read_bytes() == encoded(value), "source-derived " + name)
    print(json.dumps({"status": "PASS", "sourceAndWitnessChecks": checks, "sourceBlobs": 4,
        "teacherRows": 12, "admittedQuoteRows": 11, "finiteVectors": 87,
        "maximumConflict": {"skillId": 44, "configured": 1, "teacher": 5},
        "freshFullElfVerification": False, "originalGsExecuted": False}))
