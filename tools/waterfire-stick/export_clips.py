#!/usr/bin/env python3
"""Export three pinned original Unity male stick clips as literal curves; never execute Unity.

Uses PyYAML's safe reader. Godot's existing EquippedLocomotionClips performs the
same handedness conversion and 30 Hz Hermite sampling as the existing Run clips.
Run with --check to compare without writing any output.
"""
from pathlib import Path
import argparse
import gzip
import hashlib
import json
import math
import re
import yaml

PINS = {'gun_move_m1': ('b99f2b146e07ac64aba801b1a98294c313644b5d', '44bc19f0710d0421c7214da29c96d15aa4525525a2db8a5dfa0453c67a37d5e9', 0.9333334), 'gun_stand2_m1': ('6133e3f0dd699b0b6ee8a610e124ebb5dbf09363', 'e47e63551edb91b6e67c97615dde9a3b619ac2131cca8f76e6bb881d3127dae0', 2.8000002), 'gun_walk_m1': ('6338c0139936594aec4de0ff6e60df5af68f54f7', 'f0de7881f250989f7b03a7212306979c40328023cb293f7546c59f18d05a2487', 0.6333334)}

def export(root):
    clips, sources = [], []
    for name, (blob, sha, expected_duration) in PINS.items():
        path = root / "client/LocomotionSource/Original" / (name + ".anim")
        raw = path.read_bytes()
        assert hashlib.sha1(b"blob " + str(len(raw)).encode() + b"\0" + raw).hexdigest() == blob
        assert hashlib.sha256(raw).hexdigest() == sha
        text = re.sub(r"^%.*\n", "", raw.decode("utf-8"), flags=re.M)
        text = re.sub(r"^--- !u!74 &7400000", "---", text, flags=re.M)
        source = yaml.safe_load(text)["AnimationClip"]
        assert (source["m_Name"], source["m_Legacy"], source["m_WrapMode"], source["m_SampleRate"]) == (name, 1, 2, 30)
        tracks = []
        for field, kind, dimensions in [("m_RotationCurves", "rotation", "xyzw"), ("m_PositionCurves", "position", "xyz"), ("m_ScaleCurves", "scale", "xyz")]:
            for curve in source[field]:
                keys = []
                for key in curve["curve"]["m_Curve"]:
                    values = [[float(key[prop][axis]) for axis in dimensions] for prop in ["value", "inSlope", "outSlope"]]
                    time = float(key["time"])
                    assert math.isfinite(time) and all(math.isfinite(v) for group in values for v in group)
                    keys.append([time, *values])
                assert 1 <= len(keys) <= 128 and keys[0][0] == 0
                assert all(a[0] < b[0] for a, b in zip(keys, keys[1:]))
                tracks.append({"path": curve["path"], "kind": kind, "keys": keys})
        expected_tracks = 123 if name == "gun_walk_m1" else 129
        assert len(tracks) == expected_tracks and len({(t["path"], t["kind"]) for t in tracks}) == expected_tracks
        duration = max(key[0] for track in tracks for key in track["keys"])
        assert abs(duration - expected_duration) < 1e-9
        # No generic StopTime=1 tail: the authored legacy curve extent loops.
        clips.append({"name": name, "duration": duration, "rate": 30, "tracks": tracks})
        sources.append({"name": name, "repository": "balbalbal-tech/jianxia2", "commit": "10997606fbcb870f23762487239e6a5fa9f7db72", "path": "Assets/Resources/" + name + ".anim", "gitBlob": blob, "sha256": sha, "bytes": len(raw), "tracks": len(tracks), "duration": duration, "sampleRate": 30})
    raw_json = json.dumps({"version": 1, "clips": clips}, ensure_ascii=False, separators=(",", ":"), allow_nan=False).encode()
    compressed = gzip.compress(raw_json, compresslevel=9, mtime=0)
    assert len(compressed) <= 128 * 1024 and len(raw_json) <= 512 * 1024
    manifest = {"version": 1, "sources": sources, "bundle": {"path": "client/LocomotionSource/stick-clips.json.gz", "sha256": hashlib.sha256(compressed).hexdigest(), "bytes": len(compressed), "decodedSha256": hashlib.sha256(raw_json).hexdigest(), "decodedBytes": len(raw_json)}}
    return compressed, (json.dumps(manifest, ensure_ascii=False, indent=2) + "\n").encode()

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    bundle, manifest = export(args.root)
    outputs = [("stick-clips.json.gz", bundle), ("stick-manifest.json", manifest)]
    for name, data in outputs:
        path = args.root / "client/LocomotionSource" / name
        if args.check:
            assert path.read_bytes() == data, "export drift: " + name
        else:
            path.write_bytes(data)
    print(json.dumps({"passed": True, "originalClips": 3, "literalTracks": 381, "bundleSha256": hashlib.sha256(bundle).hexdigest(), "checkOnly": args.check}))
