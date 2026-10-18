#!/usr/bin/env python3
"""Export the pinned original Unity female weapon clips as literal curves; never execute Unity.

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

ALL_PINS = {'b_stand2_w1': ('894bbbb4887a356292d01334006ab9081dc87af7', '4743102112ac9a685d6a20f1cdd04e12e131ffc1f0f3b0e34f33e75c71afc60e', 2.6000001, 123), 'b_walk_w1': ('bc51475e78dcba7f3bace1830b2edc376ba34859', '559af5951b2c5d2fb1b238402a7269a8ab70a8c3c4e6eb9aad94c55311d36189', 0.6333334, 123), 'd_move_w1': ('09d2a436f85f48d5db6d49e757ba680e05495417', 'c5293f58de38634e8f0671bd46ecfa27f6a028fcffb5ae6893a6fb1c9c2b52e4', 0.9333334, 123), 'd_stand2_w1': ('ac202431ccc6bf144cf9793ad4940f7fcd28fe7e', '99d1653f585a61ff0b81f2a9d3b01635f914cc3b14ba0765e7b768aa25d60af7', 2.6000001, 123), 'd_walk_w1': ('7dd7fe188161cfafd127db001adccb946bb4a5b7', '60b771d0c64ffca75e6217c200de53370cd0388d3d4a70f272401920120646ea', 0.6333334, 123), 'qin_stand2_w1': ('e07a80bc4cd0dd8f9d04021f8bcd84c3116ddfa0', '5293e77de808e65fb38d2da84d5bf63caba4affab72e65475ee00d4f2316d4ff', 1.2666668, 129), 'qin_walk_w1': ('3567d9b88af159d18d6a6a8957740d568549264f', 'dc0cefb7926fbc2b606db697c1d4f6a25a028965a9c93344ee4597798facf730', 0.6333334, 129)}
BUNDLES = {"female-qin": ("qin_stand2_w1", "qin_walk_w1"), "female-flute-branch": ("d_stand2_w1", "d_walk_w1", "b_stand2_w1", "b_walk_w1", "d_move_w1")}

def export(root, bundle_name, names):
    clips, sources = [], []
    for name in names:
        blob, sha, expected_duration, expected_tracks = ALL_PINS[name]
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
        assert len(tracks) == expected_tracks and len({(t["path"], t["kind"]) for t in tracks}) == expected_tracks
        duration = max(key[0] for track in tracks for key in track["keys"])
        assert abs(duration - expected_duration) < 1e-9
        # No generic StopTime=1 tail: the authored legacy curve extent loops.
        clips.append({"name": name, "duration": duration, "rate": 30, "tracks": tracks})
        sources.append({"name": name, "repository": "balbalbal-tech/jianxia2", "commit": "10997606fbcb870f23762487239e6a5fa9f7db72", "path": "Assets/Resources/" + name + ".anim", "gitBlob": blob, "sha256": sha, "bytes": len(raw), "tracks": len(tracks), "duration": duration, "sampleRate": 30})
    raw_json = json.dumps({"version": 1, "clips": clips}, ensure_ascii=False, separators=(",", ":"), allow_nan=False).encode()
    compressed = gzip.compress(raw_json, compresslevel=9, mtime=0)
    assert len(compressed) <= 128 * 1024 and len(raw_json) <= 512 * 1024
    manifest = {"version": 1, "sources": sources, "bundle": {"path": "client/LocomotionSource/" + bundle_name + "-clips.json.gz", "sha256": hashlib.sha256(compressed).hexdigest(), "bytes": len(compressed), "decodedSha256": hashlib.sha256(raw_json).hexdigest(), "decodedBytes": len(raw_json)}}
    return compressed, (json.dumps(manifest, ensure_ascii=False, indent=2) + "\n").encode()

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[2])
    parser.add_argument("--check", action="store_true")
    args = parser.parse_args()
    outputs = []
    for bundle_name, names in BUNDLES.items():
        bundle, manifest = export(args.root, bundle_name, names)
        outputs.extend([(bundle_name+"-clips.json.gz", bundle), (bundle_name+"-manifest.json", manifest)])
    for name, data in outputs:
        path = args.root / "client/LocomotionSource" / name
        if args.check:
            assert path.read_bytes() == data, "export drift: " + name
        else:
            path.write_bytes(data)
    print(json.dumps({"passed": True, "originalClips": len(ALL_PINS), "literalTracks": sum(v[3] for v in ALL_PINS.values()), "bundles": len(BUNDLES), "checkOnly": args.check}))
