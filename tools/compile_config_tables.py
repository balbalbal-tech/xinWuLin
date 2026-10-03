#!/usr/bin/env python3
"""Bounded CSV authoring over pinned Unity exports; never writes source exports.

The complete CSV identity sets are authoritative for the exposed columns. All
unexposed fields remain byte-for-byte source values (including unknown semantics).
Only the standard library is needed; no Unity, GS or Lua code is executed.
"""
from __future__ import annotations

import argparse
import copy
import csv
from dataclasses import dataclass
import hashlib
import io
import json
import math
from pathlib import Path
import re
import shutil
import tempfile

ROOT = Path(__file__).resolve().parents[1]
SOURCE_COMMIT = "10997606fbcb870f23762487239e6a5fa9f7db72"
FILES = tuple("unity_" + n + ".json" for n in (
    "bootstrap_text", "item_icons", "items", "monsters", "npcs", "quests",
    "roles", "script_literals", "skills"))
SCHEMA_VERSION = 1
MAX_FILE_BYTES = 16 * 1024 * 1024


class ConfigError(ValueError):
    """Invalid or stale authoring input. No output has been published."""


def digest(data):
    return hashlib.sha256(data).hexdigest()


def encoded(value):
    return (json.dumps(value, ensure_ascii=False, indent=2, allow_nan=False) + "\n").encode("utf-8")


def read_bytes(path):
    if path.is_symlink() or not path.is_file() or path.stat().st_size > MAX_FILE_BYTES:
        raise ConfigError(f"not a bounded regular file: {path}")
    return path.read_bytes()


def read_json(data):
    def pairs(entries):
        result = {}
        for key, value in entries:
            if key in result:
                raise ConfigError(f"duplicate JSON key: {key}")
            result[key] = value
        return result
    def invalid(value):
        raise ConfigError(f"non-finite JSON number: {value}")
    return json.loads(data, object_pairs_hook=pairs, parse_constant=invalid)


@dataclass(frozen=True)
class Field:
    kind: str
    minimum: float = 0
    maximum: float = 2_147_483_647
    editable: bool = True

    def parse(self, raw, label):
        if not isinstance(raw, str):
            raise ConfigError(f"{label}: missing or extra CSV cell")
        if self.kind in ("text", "nullable"):
            if self.kind == "nullable" and raw == "\\N":
                return None
            if not raw or len(raw) > self.maximum or any(ord(c) < 32 and c not in "\n\t" for c in raw):
                raise ConfigError(f"{label}: empty, overlong or control-containing text")
            return raw
        if self.kind == "uint":
            if not re.fullmatch(r"0|[1-9][0-9]*", raw):
                raise ConfigError(f"{label}: expected canonical unsigned integer")
            value = int(raw)
        elif self.kind == "float":
            if not re.fullmatch(r"-?(?:0|[1-9][0-9]*)(?:\.[0-9]+)?(?:[eE][+-]?[0-9]+)?", raw):
                raise ConfigError(f"{label}: expected finite decimal number")
            value = float(raw)
            if not math.isfinite(value):
                raise ConfigError(f"{label}: non-finite number")
        else:
            raise ConfigError(f"unknown field type: {self.kind}")
        if not self.minimum <= value <= self.maximum:
            raise ConfigError(f"{label}: outside [{self.minimum}, {self.maximum}]")
        return value


ID = Field("uint", 1, 4_294_967_295, False)
REF = Field("uint", 1, 4_294_967_295)
NAME = Field("text", maximum=256)
DESC = Field("nullable", maximum=8192)
LEVEL = Field("uint", 0, 999)
POS = Field("float", -1_000_000, 1_000_000)


@dataclass
class Table:
    name: str
    key: str
    fields: dict
    rows: dict
    # record ID -> field -> [(filename, path tuple)]. Paths never come from CSV.
    bindings: dict


def at(value, path):
    for key in path:
        value = value[key]
    return value


def put(value, path, replacement):
    for key in path[:-1]:
        value = value[key]
    value[path[-1]] = replacement


def tables_from(documents):
    """One explicit, bounded schema. Identity and foreign-key columns stay visible."""
    tables = []
    def table(name, key, fields):
        t = Table(name, key, fields, {}, {})
        tables.append(t)
        return t
    def add(t, file, base, row, mapping):
        identity = row[t.key]
        if identity in t.rows and t.rows[identity] != row:
            raise ConfigError(f"{t.name}: inconsistent duplicate source ID {identity}")
        if identity in t.rows and t.name != "npcs":
            raise ConfigError(f"{t.name}: duplicate source ID {identity}")
        t.rows[identity] = row
        bindings = t.bindings.setdefault(identity, {})
        for field, paths in mapping.items():
            bindings.setdefault(field, []).extend((file, base + path) for path in paths)

    npc = table("npcs", "charTypeId", {
        "charTypeId": ID, "modelId": ID, "name": NAME,
        "interactiveBestDist": Field("float", .01, 32), "modelScale": Field("float", .01, 8)})
    spawn = table("spawns", "spawnId", {
        "spawnId": ID, "kind": Field("text", maximum=16, editable=False),
        "entry": ID, "map_id": ID, "x": POS, "y": Field("float", -1_000_000, 1_000_000, False),
        "z": POS, "o": Field("float", 0, 360)})
    for i, row in enumerate(documents["unity_npcs.json"]["npcs"]):
        p = row["prototype"]
        add(npc, "unity_npcs.json", ("npcs", i), {
            "charTypeId": p["charTypeId"], "modelId": p["modelId"], "name": row["name"],
            "interactiveBestDist": p["interactiveBestDist"], "modelScale": p["modelScale"]}, {
                "name": [("name",), ("nameText", "stringCN")],
                "interactiveBestDist": [("prototype", "interactiveBestDist")],
                "modelScale": [("prototype", "modelScale")]})
        s = row["spawn"]
        add(spawn, "unity_npcs.json", ("npcs", i, "spawn"),
            {key: "npc" if key == "kind" else s[key] for key in spawn.fields},
            {key: [(key,)] for key in ("x", "z", "o")})
    for i, row in enumerate(documents["unity_monsters.json"]["monsters"]):
        for j, s in enumerate(row["spawns"]):
            add(spawn, "unity_monsters.json", ("monsters", i, "spawns", j),
                {key: "monster" if key == "kind" else s[key] for key in spawn.fields},
                {key: [(key,)] for key in ("x", "z", "o")})

    quest = table("quests", "questTypeID", {
        "questTypeID": ID, "name": NAME, "questPublisher": REF, "questVerifier": REF,
        "questReqMinLv": LEVEL, "questReqMaxLv": LEVEL,
        "conditionType": ID, "conditionTargetId": ID,
        "conditionNum": Field("uint", 1, 1_000_000, False), "rewardExp": Field("uint", 0, 2_147_483_647)})
    for i, row in enumerate(documents["unity_quests.json"]["quests"]):
        n = row["native"]
        if len(n["questConditions"]) != 1 or len(n["questRewardCheques"]) != 1:
            raise ConfigError("quest schema changed; multiple conditions/rewards require review")
        c, r = n["questConditions"][0], n["questRewardCheques"][0]
        if len(c["conditionIds"]) != 1 or r["chequeType"] != 1 or r["isExtra"] or r["chance"] != 0:
            raise ConfigError("quest schema changed; unsupported target/reward")
        add(quest, "unity_quests.json", ("quests", i), {
            "questTypeID": n["questTypeID"], "name": row["name"],
            "questPublisher": n["questPublisher"]["objID"], "questVerifier": n["questVerifier"]["objID"],
            "questReqMinLv": n["questReqMinLv"], "questReqMaxLv": n["questReqMaxLv"],
            "conditionType": c["conditionType"], "conditionTargetId": c["conditionIds"][0],
            "conditionNum": c["conditionNum"], "rewardExp": r["chequeValue"]}, {
                "name": [("name",), ("texts", "QUEST_NAME", "stringCN")],
                "questPublisher": [("native", "questPublisher", "objID")],
                "questVerifier": [("native", "questVerifier", "objID")],
                "questReqMinLv": [("native", "questReqMinLv")],
                "questReqMaxLv": [("native", "questReqMaxLv")],
                "rewardExp": [("native", "questRewardCheques", 0, "chequeValue")]})

    item = table("items", "itemTypeID", {
        "itemTypeID": ID, "name": NAME, "itemReqLevel": LEVEL, "itemStack": Field("uint", 0, 1_000_000)})
    for i, row in enumerate(documents["unity_items.json"]["items"]):
        n = row["native"]
        add(item, "unity_items.json", ("items", i), {
            "itemTypeID": n["itemTypeID"], "name": row["name"],
            "itemReqLevel": n["itemReqLevel"], "itemStack": n["itemStack"]}, {
                "name": [("name",), ("nameText", "stringCN")],
                "itemReqLevel": [("native", "itemReqLevel")], "itemStack": [("native", "itemStack")]})

    skill = table("skills", "spellID", {"spellID": ID, "name": NAME, "description": DESC})
    levels = table("skill_levels_reference", "spellLevelID", {
        "spellLevelID": ID, "spellID": ID,
        "spellCDTime": Field("uint", editable=False),
        "spellCostMP": Field("uint", editable=False),
        "spellCastDistMin": Field("float", -1_000_000, 1_000_000, False),
        "spellCastDistMax": Field("float", -1_000_000, 1_000_000, False)})
    for i, row in enumerate(documents["unity_skills.json"]["skills"]):
        add(skill, "unity_skills.json", ("skills", i), {
            "spellID": row["native"]["spellID"], "name": row["name"],
            "description": row["descriptionText"]["stringCN"]}, {
                "name": [("name",), ("nameText", "stringCN")],
                "description": [("descriptionText", "stringCN")]})
        for j, level in enumerate(row["levels"]):
            add(levels, "unity_skills.json", ("skills", i, "levels", j),
                {key: level[key] for key in levels.fields}, {})
    return tables


def source_snapshot(baseline):
    data = {name: read_bytes(baseline / name) for name in FILES}
    documents = {name: read_json(raw) for name, raw in data.items()}
    for name, doc in documents.items():
        if doc.get("formatVersion") != 1 or doc.get("provenance", {}).get("sourceCommit") != SOURCE_COMMIT:
            raise ConfigError(f"unrecognized Unity baseline: {name}")
        if "configurationProvenance" in doc:
            raise ConfigError(f"a compiled directory cannot be used as a raw baseline: {name}")
    lock = {"schemaVersion": SCHEMA_VERSION, "sourceCommit": SOURCE_COMMIT,
            "files": {name: digest(raw) for name, raw in data.items()},
            "authorities": {
                "Unity": "Original immutable exported values and original IDs",
                "GS": "Static reference only; no GS-to-Unity field mappings established in this stage",
                "NEW": "Explicit user-authored changes; never original Unity or recovered GS values"}}
    return data, documents, lock


def csv_bytes(table):
    out = io.StringIO(newline="")
    writer = csv.DictWriter(out, fieldnames=[*table.fields, "origin", "reason"], lineterminator="\n")
    writer.writeheader()
    for identity, row in sorted(table.rows.items()):
        writer.writerow({**{key: "\\N" if value is None else value for key, value in row.items()},
                         "origin": "Unity", "reason": ""})
    return out.getvalue().encode("utf-8")


def publish_new_directory(target, contents, protected):
    """Validate first, stage privately, rename once. Never replace any directory."""
    target = target.resolve()
    for path in protected:
        path = path.resolve()
        if target == path or target.is_relative_to(path) or path.is_relative_to(target):
            raise ConfigError(f"output overlaps protected input directory: {path}")
    if target.exists():
        raise ConfigError(f"destination exists; choose a new directory: {target}")
    target.parent.mkdir(parents=True, exist_ok=True)
    stage = Path(tempfile.mkdtemp(prefix=".config-stage-", dir=target.parent))
    try:
        for name, data in contents.items():
            (stage / name).write_bytes(data)
        # All target paths are generated filenames; the caller cannot inject paths.
        if target.exists():
            raise ConfigError(f"destination appeared while compiling: {target}")
        stage.rename(target)
    finally:
        if stage.exists():
            shutil.rmtree(stage)


def initialize(baseline, config):
    _, docs, lock = source_snapshot(baseline)
    contents = {t.name + ".csv": csv_bytes(t) for t in tables_from(docs)}
    contents["sources.lock.json"] = encoded(lock)
    publish_new_directory(config, contents, [baseline])


def read_table(config, table):
    raw = read_bytes(config / (table.name + ".csv"))
    reader = csv.DictReader(io.StringIO(raw.decode("utf-8-sig").replace("\r\n", "\n"), newline=""), strict=True)
    expected = [*table.fields, "origin", "reason"]
    if reader.fieldnames != expected:
        raise ConfigError(f"{table.name}: header must be exactly {expected}")
    result = {}
    for row_number, row in enumerate(reader, 2):
        label = f"{table.name}:{row_number}"
        if None in row or any(value is None for value in row.values()):
            raise ConfigError(f"{label}: missing or extra CSV cell")
        values = {key: field.parse(row[key], f"{label}.{key}") for key, field in table.fields.items()}
        identity = values[table.key]
        if identity in result:
            raise ConfigError(f"{label}: duplicate ID {identity}")
        if identity not in table.rows:
            raise ConfigError(f"{label}: unknown original ID {identity}; additions are not supported")
        original = table.rows[identity]
        differences = [key for key in table.fields if values[key] != original[key]]
        for key in differences:
            if not table.fields[key].editable:
                raise ConfigError(f"{label}.{key}: immutable identity/reference or unsupported semantics")
        if row["origin"] not in ("Unity", "NEW"):
            raise ConfigError(f"{label}: origin must be Unity or NEW; GS mappings are not established")
        if differences and (row["origin"] != "NEW" or not row["reason"].strip()):
            raise ConfigError(f"{label}: edited fields require origin=NEW and a reason")
        if not differences and (row["origin"] != "Unity" or row["reason"]):
            raise ConfigError(f"{label}: unchanged row must use origin=Unity with blank reason")
        if len(row["reason"]) > 512 or any(ord(c) < 32 for c in row["reason"]):
            raise ConfigError(f"{label}: invalid reason")
        result[identity] = {"values": values, "differences": differences, "reason": row["reason"]}
    if set(result) != set(table.rows):
        raise ConfigError(f"{table.name}: missing original IDs {sorted(set(table.rows) - set(result))}")
    return result


def validate_references(values, documents):
    rows = lambda name: {key: row["values"] for key, row in values[name].items()}
    npcs, spawns, quests, items, skills = (rows(n) for n in ("npcs", "spawns", "quests", "items", "skills"))
    maps = {r["map"]["Id"]: r["scene"] for r in documents["unity_npcs.json"]["maps"]}
    monsters = {r["prototype"]["charTypeId"] for r in documents["unity_monsters.json"]["monsters"]}
    for identity, s in spawns.items():
        if s["map_id"] not in maps or s["entry"] not in (npcs if s["kind"] == "npc" else monsters):
            raise ConfigError(f"spawns:{identity}: missing map or prototype reference")
        scene = maps[s["map_id"]]
        for axis in ("x", "z"):
            if not scene["world_min_" + axis] <= s[axis] <= scene["world_max_" + axis]:
                raise ConfigError(f"spawns:{identity}.{axis}: outside native scene bounds")
    for identity, q in quests.items():
        for field in ("questPublisher", "questVerifier"):
            if q[field] not in spawns or spawns[q[field]]["kind"] != "npc":
                raise ConfigError(f"quests:{identity}.{field}: unresolved NPC spawn reference")
        if q["questReqMaxLv"] and q["questReqMaxLv"] < q["questReqMinLv"]:
            raise ConfigError(f"quests:{identity}: maximum level below minimum")
        if q["conditionType"] in (1, 2) and q["conditionTargetId"] not in (npcs if q["conditionType"] == 1 else monsters):
            raise ConfigError(f"quests:{identity}: unresolved condition prototype")
        # Other condition IDs have unknown domains and are preserved, never reinterpreted.
    for row in rows("skill_levels_reference").values():
        if row["spellID"] not in skills:
            raise ConfigError("skill level references missing original spell")
    for role in documents["unity_roles.json"]["roles"]:
        for stack in role["initialInventory"]:
            identity = stack["itemTypeID"]
            if identity not in items:
                raise ConfigError("role initial inventory references missing original item")
            # Source items 34901/34925 have itemStack=0 despite initial inventory.
            # Those roles are not enabled. Preserve that evidence, never normalize
            # unknown zero semantics; newly authored stack limits must be usable.
            if "itemStack" in values["items"][identity]["differences"] and not 1 <= stack["count"] <= items[identity]["itemStack"]:
                raise ConfigError("edited itemStack is smaller than original role initial inventory")


def compile_tables(baseline, config):
    data, documents, lock = source_snapshot(baseline)
    if read_json(read_bytes(config / "sources.lock.json")) != lock:
        raise ConfigError("source hash/provenance changed; review and rebase separately, never refresh over edits")
    tables = tables_from(documents)
    values = {t.name: read_table(config, t) for t in tables}
    validate_references(values, documents)
    # Canonical values make row order/BOM/CRLF immaterial to compiled bytes.
    canonical = {t.name: {str(i): values[t.name][i] for i in sorted(values[t.name])} for t in tables}
    config_hash = digest(encoded({"source": lock, "tables": canonical}))
    effective = copy.deepcopy(documents)
    changes = []
    for table in tables:
        for identity, row in sorted(values[table.name].items()):
            for field in row["differences"]:
                original, replacement = table.rows[identity][field], row["values"][field]
                targets = table.bindings[identity][field]
                for filename, path in targets:
                    if at(effective[filename], path) != original:
                        raise ConfigError(f"inconsistent source alias: {table.name}:{identity}.{field}")
                    put(effective[filename], path, replacement)
                changes.append({"table": table.name, "id": identity, "field": field,
                    "origin": "NEW", "reason": row["reason"], "original": original, "effective": replacement,
                    "targets": [{"file": filename, "path": list(path)} for filename, path in targets]})
    mode = "NEW-over-Unity" if changes else "Unity-unmodified"
    if changes:
        for name, doc in effective.items():
            doc["configurationProvenance"] = {
                "schemaVersion": SCHEMA_VERSION, "valueAuthority": mode,
                "baselineSha256": lock["files"][name], "configSha256": config_hash,
                "manifest": "config-manifest.json",
                "notice": "provenance describes original extraction; NEW edits are listed in the manifest"}
        output = {name: encoded(doc) for name, doc in effective.items()}
    else:
        output = dict(data)  # An unchanged roundtrip preserves even original JSON bytes.
    manifest = {"schemaVersion": SCHEMA_VERSION, "configSha256": config_hash, "valueAuthority": mode,
        "baseline": lock, "counts": {t.name: len(t.rows) for t in tables},
        "limitations": ["No new IDs or recovered GS numeric mappings",
            "Unknown quest conditions, combat formulas, skill effects and learning costs remain blocked",
            "Skill edits and monster spawns are data-only until their runtime hosts are implemented",
            "Restart required; no hot reload or automatic save migration"],
        "changes": changes, "outputs": {name: digest(raw) for name, raw in output.items()}}
    output["config-manifest.json"] = encoded(manifest)
    return output, manifest


def main(argv=None):
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("command", choices=("init", "check", "compile"))
    parser.add_argument("--baseline", type=Path, default=ROOT / "server/data")
    parser.add_argument("--config", type=Path, default=ROOT / "server/config")
    parser.add_argument("--output", type=Path)
    args = parser.parse_args(argv)
    try:
        if args.command == "init":
            if args.output:
                raise ConfigError("init uses --config, not --output")
            initialize(args.baseline, args.config)
            print(f"Initialized original-value tables in {args.config}")
        else:
            if (args.command == "compile") != (args.output is not None):
                raise ConfigError("compile requires --output; check must not write an output")
            output, report = compile_tables(args.baseline, args.config)
            if args.output:
                publish_new_directory(args.output, output, [args.baseline, args.config])
            print(json.dumps({key: report[key] for key in ("valueAuthority", "configSha256", "counts")}, ensure_ascii=False))
            print(f"Validated {len(report['changes'])} explicit NEW field edits")
        return 0
    except (ConfigError, OSError, ValueError, KeyError, TypeError, csv.Error) as error:
        print(f"CONFIG ERROR: {error}")
        return 2


if __name__ == "__main__":
    raise SystemExit(main())
