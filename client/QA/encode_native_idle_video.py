#!/usr/bin/env python3
"""Encode actual viewport samples with captured timing; no interpolation claim.

Input must be one run_native_world_qa.sh output. Travel between NPCs is cut.
No generated or composited imagery is used. The JSON sidecar records frame times.
"""
import argparse
import json
import pathlib
import subprocess

p = argparse.ArgumentParser()
p.add_argument("run", type=pathlib.Path)
a = p.parse_args()
root = a.run.resolve()
record = json.loads((root / "native-frame-timestamps.json").read_text())
frames = record["frames"]
if len(frames) < 2:
    raise SystemExit("No actual viewport sequence to encode")
lines = []
for i, frame in enumerate(frames):
    name = frame["file"]
    if pathlib.Path(name).name != name or not name.startswith("frame-") or not name.endswith(".png"):
        raise SystemExit("Invalid frame path")
    f = root / "native-idle-frames" / name
    if not f.is_file():
        raise SystemExit(f"Missing frame: {name}")
    # Paths are only relative generated basenames; never shell interpolation.
    lines.append(f"file 'native-idle-frames/{name}'")
    dt = .125
    if i + 1 < len(frames) and frames[i + 1]["npcId"] == frame["npcId"]:
        dt = frames[i + 1]["elapsedSeconds"] - frame["elapsedSeconds"]
        if not 0 < dt < 10:
            raise SystemExit("Invalid observed frame time")
    lines.append(f"duration {dt:.6f}")
lines.append(f"file 'native-idle-frames/{frames[-1]['file']}'")
playlist = root / "native-idle-concat.txt"
playlist.write_text("\n".join(lines) + "\n")
output = root / "native-npc-idle-automated-test.mp4"
subprocess.run(["ffmpeg", "-nostdin", "-y", "-f", "concat", "-safe", "1", "-i", str(playlist),
                "-an", "-fps_mode", "vfr", "-c:v", "libx264", "-preset", "medium", "-crf", "24",
                "-pix_fmt", "yuv420p", "-movflags", "+faststart", str(output)], check=True)
if output.stat().st_size > 19_000_000:
    raise SystemExit("Video exceeds 19MB delivery budget; keep original and encode smaller copy")
print(json.dumps({"output": str(output), "bytes": output.stat().st_size,
                  "actualRenderedSamples": len(frames), "timing": "observed sample timestamps; travel cuts",
                  "automatedTest": True, "productionBenchmark": False}, ensure_ascii=False))
