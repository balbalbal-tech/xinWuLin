#!/usr/bin/env python3
"""Narrow provenance checks: CHECKOUT UNITY_SKILLS_JSON ORIGINAL_EVIDENCE_DIR."""
import csv
import hashlib
import io
import json
import re
import subprocess
import sys
from pathlib import Path
import yaml

root, unity_file, evidence = map(Path, sys.argv[1:4])
checks = 0
def check(value, name):
    global checks
    assert value, name
    checks += 1
    print("PASS WUYING_SOURCE_STATIC", name)
def blob(b):
    return hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest()
unity = json.loads(unity_file.read_text())
check(unity["provenance"]["sourceCommit"] == "10997606fbcb870f23762487239e6a5fa9f7db72", "fixed_Unity_commit")
row = next(s for s in unity["skills"] if s["native"]["spellID"] == 11076)
check(row["name"] == "无影脚" and row["native"]["spellFlags"]["isAttack"] and row["study"], "actual_player_Study_root_not_child")
level = row["levels"][0]
check(level["spellStageTime"] == [0, 0, 566, 133] and level["spellLevelID"] == 11076, "original_four_stage_table")
effects = [e for e in row["effects"] if e["spellEffectType"] == 2]
check([e["spellLevelEffectID"] for e in effects] == [189, 201, 202] and
      [e["spellDelayEffective"] for e in effects] == [0, 300, 600] and
      all(e["spellStageTrigger"] == 2 for e in effects), "source_triple_damage_delays_not_erased")
cast = row["casts"][0]
check(cast["animIdChant"] == "skill_sl_3013" and cast["animIdGo"] is None and cast["goTime"] == 700,
      "source_action_separate_AutoCast700")
check(cast["soundGo"] == "wyjA|0;wyjA|0;wyjA|0;wyjA|0" and cast["spellSoundCatalog"] == "wyjB",
      "source_channel_and_positive_damage_catalog")
check(cast["sfxReady"] is None and cast["spellHurtSfx"] is None and cast["sfxMissile"] is None,
      "Ready_Hit_Missile_are_originally_empty")
check(cast["sfxGo"] == "sfx_sl_skr3013_2sf|false|target;sfx_sl_skr3013_1sf|false|target",
      "source_Go_two_target_bindings")
lua = (root / "server-business/Online/CombatSkills/Resources/wuying/42.lua").read_bytes()
check(blob(lua) == "7543e22c84e0bfffdc02dc86effe5abb3c07f76a" and
      hashlib.sha256(lua).hexdigest() == "1178b6cf12b87a1f9ded607b7c6a65bf6af8a3b230e44d410c1aff7bb97e33d4",
      "original_GBK_bytes_not_fetch_UTF8_transcode")
text = lua.decode("gbk")
check(re.search(r'"skill_burst_time",\{\{1,12\}', text) and
      re.search(r'"skill_nextskill_wait_time",\{\{1,6\}', text) and
      re.search(r'"skill_missle_num",\{\{1,3\}', text), "Lua_L1_Burst12_NextWait6_Missiles3")
check("damage_factor_x={{1,30}" in text and "probability_factor_b={{1,20}" in text and
      "probability_factor_x={{1,100}" in text and
      not re.search(r'magic\s*=\s*"state_', text), "Lua_X30_PB20_PX100_no_state")
native = root / "server-business/Online/CombatSkills/Resources/native/skills.txt"
if not native.exists():
    # An additive overlay has no copy of untouched native resources.
    native = evidence / "skills.original.txt"
table = list(csv.DictReader(io.StringIO(native.read_bytes().decode("gb18030")), delimiter="\t"))
gs = next(r for r in table if r["ID"] == "42")
check({k: gs[k] for k in ["DamageType", "Series", "UseAR", "WeaponLimit", "FormerSkillID"]} ==
      dict(DamageType="1", Series="7", UseAR="1", WeaponLimit="1", FormerSkillID="38951"), "exact_GS_type_series_weapon_former")
check(gs["DefaultAttrib1"] == "cost_gas_point" and gs["DefaultValue1"] == "3" and
      gs["NextSkillID"] == "188" and gs["NextSkillWaitTime"] == "12" and
      gs["MissleID"] == "55" and gs["MissleWaitTime"] == "5" and gs["BurstTime"] == "18",
      "table_Gas3_Next12_not_Lua6_no_invented_units")
anim = (evidence / "skill_sl_3013_m1.anim").read_bytes()
check(blob(anim) == "0bee34c5acedd1b33e2aae0829ffea9aea08008a", "original_animation_blob")
profile = root / "client/SkillVisual/Wuying/Source/wuying-m1.json"
subprocess.run([sys.executable, str(root / "tools/export_wuying_visual.py"),
                str(evidence / "skill_sl_3013_m1.anim"), str(profile), "--check"], check=True)
check(True, "deterministic_export_matches_all_original_keys_and_tangents")
d = json.loads(profile.read_text())
check(d["OriginalDamageDelayMilliseconds"] == [0, 300, 600] and not d["OriginalGameplayRestored"] and
      not d["RuntimeStageOverrideVerified"], "NEW_one_primary_explicit_not_original_three")
for name, sha, digest in [
    ("wyjA.ogg", "404df550212349e3c57f8fbc758bb7579eda975a", "601a09b55e892baa3fb4296170c4bca9f1829b3e49702e1362a4d7c6fbaa2f75"),
    ("wyjB.ogg", "6ed0a249f436c9f3c429680ee4b4548f5eda13b2", "b101ef7cef2b916295576fe2ecf15dbe0f675762285bf4612d65d1c0ffe94d53"),
]:
    audio = (root / "client/SkillVisual/Wuying/Source" / name).read_bytes()
    check(blob(audio) == sha and hashlib.sha256(audio).hexdigest() == digest and audio[:4] == b"OggS",
          "exact_original_" + name)
for name, sha in [("sfx_sl_skr3013_1sf.prefab", "3d6d69e5abbfe0c9649df7cb1c63d9c5f12e87a6"),
                  ("sfx_sl_skr3013_2sf.prefab", "cf4d9fa3beccfa853dc49eef04bab02f5bfc566d")]:
    b = (evidence / name).read_bytes()
    check(blob(b) == sha, "exact_original_" + name)
    objs = [yaml.safe_load(body) for _, _, body in re.findall(
        r"--- !u!(\d+) &(\d+)\n(.*?)(?=--- !u!|\Z)", b.decode(), re.S)]
    systems = [v["ParticleSystem"] for v in objs if "ParticleSystem" in v]
    shapes = [p["ShapeModule"] for p in systems if p["ShapeModule"]["enabled"]]
    check(len(shapes) == 2 and all(s["type"] == 19 and s["m_Sprite"]["fileID"] == 0 for s in shapes),
          name + "_two_Shape19_null_Sprite")
    if "2sf" in name:
        renderers = [v["ParticleSystemRenderer"] for v in objs if "ParticleSystemRenderer" in v]
        check(sum(r["m_Mesh"].get("guid") == "0000000deadbeef15deadf00d0000000" for r in renderers) == 2,
              "two_original_yun_meshes_are_unresolved_not_substituted")
check(d["GoStatus"] == "unresolved_shape19_null_sprite_and_missing_mesh_no_substitute",
      "explicit_Go_gap_not_wrong_effect_or_attack_button_only")
print("WUYING_STATIC_PASS", checks)
