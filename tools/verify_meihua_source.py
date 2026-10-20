#!/usr/bin/env python3
"""Independent exact-source checks. No game execution.

Usage: verify_meihua_source.py EVIDENCE_DIR FROZEN_CHECKOUT OVERLAY
The first two directories are read-only inputs, not copied account fixtures.
"""
import csv
import hashlib
import json
import re
import sys
from pathlib import Path
import yaml

evidence, frozen, overlay = map(Path, sys.argv[1:])
checks = []
def check(value, label):
    assert value, label
    checks.append(label)
def digest(data): return hashlib.sha256(data).hexdigest()
def blob(data): return hashlib.sha1(b"blob " + str(len(data)).encode() + b"\0" + data).hexdigest()
def unity(path):
    text = re.sub(r"^%.*\n", "", path.read_text(), flags=re.M)
    text = re.sub(r"^--- !u!(\d+) &(\d+)", r"---\nclassId: \1\nfileId: \2", text, flags=re.M)
    return list(yaml.safe_load_all(text))
def vec(d): return [d[k] for k in ("x", "y", "z", "w") if k in d]
original = [
    ("skill_sl_3004_m1.anim", 463828, "f2f898501776b428604f2858e2769f6dcf8ad3c7"),
    ("sfx_sl_skr3003_hit.prefab", 272635, "ee3833d116ec9116c3a6e18b75d4c18f062e5277"),
    ("wtq.ogg", 8072, "b96a31b1668edf34ff6f243315ef852ea2bc9363"),
    ("2377.lua", 1018, "7b3fce788a8e41f9b328d450ebf81838a3bc6f2e")]
for name, size, git in original:
    data = (evidence / name).read_bytes()
    check(len(data) == size and blob(data) == git, "original_git_blob_" + name)
skill = json.loads((evidence / "unity11063-source.json").read_text())
check(skill["native"]["spellID"] == 11063 and skill["name"] == "梅花" and
      skill["native"]["spellLimitWeapons"] == 2 and skill["native"]["spellLimitCareers"] == 8,
      "Unity_root_weapon_career_identity")
check(skill["levels"][0]["spellStageTime"] == [0, 133, 566, 0] and
      skill["levels"][0]["spellCostMP"] == 0, "display_stage_and_MP0_not_GS_MP1")
damage, recovery = skill["effects"]
check(damage["spellLevelEffectID"] == 150 and damage["spellStageTrigger"] == 2 and
      damage["spellDelayEffective"] == 0 and damage["spellEffectType"] == 2 and
      damage["spellEffectFlags"]["isOnlyCreature"] and damage["spellSelectArgs"] == [1.5, 120.0, 0.0, 0.0],
      "one_NPC_only_source_damage_effect_original_sector")
check(recovery["spellLevelEffectID"] == 678 and recovery["spellEffectType"] == 9 and
      recovery["spellEffectArgs"] == "0,0", "distinct_Recovery678_not_second_damage")
cast = skill["casts"][0]
check(cast["animIdChant"] == "skill_sl_3004" and cast["animIdGo"] is None and
      cast["sfxReady"] is None and cast["sfxGo"] is None and cast["soundGo"] is None and
      cast["spellHurtSfx"] == "sfx_sl_skr3003_hit|1" and cast["spellSoundCatalog"] == "wtq",
      "exact_action_empty_Ready_Go_channel_and_original_Hit_audio")
rows = {int(r["ID"]): r for r in csv.DictReader(
    (frozen / "server-business/Online/CombatSkills/Resources/native/skills.txt").read_bytes().decode("gbk").splitlines(),
    delimiter="\t") if r["ID"].isdigit()}
r = rows[2374]
check([r[k] for k in ["Type", "Series", "UseAR", "WeaponLimit", "NextSkillID", "NextSkillWaitTime",
    "MissleID", "MissleWaitTime", "MissleNum", "BurstTime", "BurstSpeed"]] ==
    ["1", "0", "1", "1", "2377", "3", "604", "12", "2", "18", "150"],
    "GS2374_exact_root_table_no_wait_to_ms_inference")
check(rows[2377]["Type"] == "2" and rows[2377]["UseAR"] == "0", "GS2377_independent_non_hit_child")

profile = json.loads((overlay / "client/SkillVisual/Meihua/Source/meihua-m1.json").read_text())
clip = unity(evidence / "skill_sl_3004_m1.anim")[0]["AnimationClip"]
tracks = []
for field, kind in [("m_PositionCurves", "Position"), ("m_RotationCurves", "Rotation"), ("m_ScaleCurves", "Scale")]:
    for row in clip[field]:
        c = row["curve"]
        tracks.append(dict(Path=row["path"], Kind=kind, PreInfinity=c["m_PreInfinity"],
            PostInfinity=c["m_PostInfinity"], RotationOrder=c["m_RotationOrder"],
            Keys=[[k["time"], vec(k["value"]), vec(k["inSlope"]), vec(k["outSlope"]),
                   k["weightedMode"], vec(k["inWeight"]), vec(k["outWeight"]), k["tangentMode"]]
                  for k in c["m_Curve"]]))
check(profile["Tracks"] == tracks and len(tracks) == 123 and
      sum(len(t["Keys"]) for t in tracks) == 969, "every_original_meihua_track_key_tangent_weight_preserved")
check(max(k[0] for t in tracks for k in t["Keys"]) == .70000005 and
      clip["m_AnimationClipSettings"]["m_StopTime"] == 1 and clip["m_Events"] == [],
      "key_tail700ms_serialized_stop1s_no_hit_events")

# Reused renderer is legitimate only because the original named prefab is the
# same exact asset. Compare authored fields against the already-shipped profile.
hit = json.loads((frozen / "client/SkillVisual/Source/luohan-unity.json").read_text())
check(hit["Effect"] == cast["spellHurtSfx"].split("|")[0], "reuse_exact_asset_not_another_skill_lookalike")
docs = unity(evidence / "sfx_sl_skr3003_hit.prefab")
particles = {str(d["fileId"]): d["ParticleSystem"] for d in docs if d["classId"] == 198}
transforms = {d["Transform"]["m_GameObject"]["fileID"]: d["Transform"] for d in docs if d["classId"] == 4}
renderers = {d["ParticleSystemRenderer"]["m_GameObject"]["fileID"]: d["ParticleSystemRenderer"]
             for d in docs if d["classId"] == 199}
for layer in hit["Particles"]:
    p = particles[layer["Id"]]; r = renderers[p["m_GameObject"]["fileID"]]; t = transforms[p["m_GameObject"]["fileID"]]
    check(layer["Position"] == vec(t["m_LocalPosition"]) and layer["Rotation"] == vec(t["m_LocalRotation"]) and
          layer["Scale"] == vec(t["m_LocalScale"]), "reused_original_transform_" + layer["Id"])
    check(layer["MaterialSlots"] == r["m_Materials"] and layer["MeshReference"] == r["m_Mesh"] and
          layer["Capacity"] == p["InitialModule"]["maxNumParticles"] and
          layer["Delay"] == p["startDelay"]["scalar"] and layer["Lifetime"] == p["InitialModule"]["startLifetime"]["scalar"],
          "reused_original_material_mesh_and_timeline_" + layer["Id"])
    if layer["Capacity"]:
        for name, module, field in [("Size", "SizeModule", "curve"),
                                    ("RotationVelocity", "RotationModule", "curve"),
                                    ("Frame", "UVModule", "frameOverTime")]:
            c = p[module][field]
            check(layer[name]["Multiplier"] == c["scalar"] and layer[name]["Keys"] ==
                  [[k[x] for x in ("time", "value", "inSlope", "outSlope", "weightedMode", "inWeight", "outWeight")]
                   for k in c["maxCurve"]["m_Curve"]], "reused_all_curve_keys_" + layer["Id"] + "_" + name)
check(len(particles) == 5 and sum(x["Capacity"] for x in hit["Particles"]) == 8,
      "four_original_two_particle_mesh_bursts_and_zero_capacity_emitter")
check((frozen / "client/assets/audio/wtq.ogg").read_bytes() == (evidence / "wtq.ogg").read_bytes(),
      "reuse_exact_original_wtq_bytes")
print(json.dumps(dict(success=True, checks=len(checks), assertions=checks, engineExecuted=False,
    originalGSExecuted=False, completeOriginalSkill=False), ensure_ascii=False, indent=2))
