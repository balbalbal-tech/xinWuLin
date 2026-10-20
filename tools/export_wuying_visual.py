#!/usr/bin/env python3
"""Export the pinned original Wuying male clip without reduction or resampling.

Requires PyYAML. The original three effective delays are evidence, never callbacks
that produce local damage. Usage: SOURCE.anim OUTPUT.json [--check].
"""
import argparse
import hashlib
import json
import re
from pathlib import Path
import yaml

p = argparse.ArgumentParser()
p.add_argument("source", type=Path)
p.add_argument("output", type=Path)
p.add_argument("--check", action="store_true")
a = p.parse_args()
b = a.source.read_bytes()
oid = hashlib.sha1(b"blob " + str(len(b)).encode() + b"\0" + b).hexdigest()
assert oid == "0bee34c5acedd1b33e2aae0829ffea9aea08008a", "wrong_original_anim"
s = re.sub(r"^%.*\n", "", b.decode(), flags=re.M)
s = re.sub(r"^--- !u!74 &7400000\n", "", s, flags=re.M)
c = yaml.safe_load(s)["AnimationClip"]
assert c["m_Name"] == "skill_sl_3013_m1"
tracks = []
for field, kind, axes in [
    ("m_PositionCurves", "Position", "xyz"),
    ("m_RotationCurves", "Rotation", "xyzw"),
    ("m_ScaleCurves", "Scale", "xyz"),
]:
    for row in c[field]:
        curve = row["curve"]
        keys = []
        for k in curve["m_Curve"]:
            vec = lambda field: [k[field][x] for x in axes]
            keys.append([k["time"], vec("value"), vec("inSlope"), vec("outSlope"),
                         k["weightedMode"], vec("inWeight"), vec("outWeight"), k["tangentMode"]])
        tracks.append(dict(Path=row["path"], Kind=kind, PreInfinity=curve["m_PreInfinity"],
                           PostInfinity=curve["m_PostInfinity"], RotationOrder=curve["m_RotationOrder"], Keys=keys))
assert len(tracks) == 123 and len({t["Path"] for t in tracks}) == 41
assert sum(len(t["Keys"]) for t in tracks) == 1027
assert max(k[0] for t in tracks for k in t["Keys"]) == .70000005
settings = c["m_AnimationClipSettings"]
assert settings["m_StopTime"] == 1 and settings["m_LoopTime"] == 0 and c["m_Events"] == []
d = dict(
    Version=1, UnitySpellId=11076, GsRootId=42, AppearanceId=1011, Gender="male", UnitySizeId=1,
    Clip=c["m_Name"], ModelPath="res://assets/characters/player_unity_1011.gltf", SkeletonName="skeleton_m1",
    ClipKeyExtent=.70000005, SerializedClipStopTime=1, PlaybackDurationSeconds=1,
    AnimationRatePolicy="NEW 1x source sampling through .70000005s, hold to serialized1s. A matching actual197 may retire earlier. No local hit callback.",
    DefaultStageDurationsMs=[0, 0, 566, 133], DefaultNominalCastOffsetMs=0, DefaultNominalEndMs=699,
    AutoCastGoTimeMsSeparate=700, OriginalDamageEffectIds=[189, 201, 202],
    OriginalDamageDelayMilliseconds=[0, 300, 600], RuntimeStageOverrideVerified=False,
    OriginalGameplayRestored=False, ExecutionBoundary="NEW one confirmed primary only; original triple damage, 188/189/190/191 and missile55 are not dispatched.",
    ChannelSoundKey="wyjA", DamageSoundKey="wyjB",
    OriginalReady=None, OriginalHit=None,
    OriginalGo="sfx_sl_skr3013_2sf|false|target;sfx_sl_skr3013_1sf|false|target",
    GoStatus="unresolved_shape19_null_sprite_and_missing_mesh_no_substitute",
    CoordinateMapping="Unity position [x,y,z] -> Godot [x,y,-z]; quaternion [x,y,z,w] -> normalize([-x,-y,z,w]); scale unchanged.",
    OriginalSampleRate=c["m_SampleRate"], OriginalWrapMode=c["m_WrapMode"],
    OriginalClipSettings=settings, OriginalEvents=c["m_Events"], Tracks=tracks)
out = (json.dumps(d, ensure_ascii=False, separators=(",", ":"), allow_nan=False) + "\n").encode()
if a.check:
    assert a.output.read_bytes() == out, "derived_profile_drift"
else:
    a.output.parent.mkdir(parents=True, exist_ok=True)
    a.output.write_bytes(out)
print(json.dumps(dict(originalGitBlob=oid, originalSha256=hashlib.sha256(b).hexdigest(),
                      derivedSha256=hashlib.sha256(out).hexdigest(), bytes=len(out), tracks=123, keys=1027, check=a.check)))
