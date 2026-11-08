# Original 518 camera projection and complete client reference audit

Depends on `cbe25c86f2bc43cbd23acbaecb205075e8ad2ebf`. Map 518 remains disabled. This adds a verified serialized-camera presentation prerequisite, not a guessed direction mapping, gameplay admission or visual acceptance.

## Direction producer investigation

The complete pinned `jian2Code` source archive contains 2,022 C# files (7,138,864 bytes). Every file is checked against its original Git blob, size and complete-tree membership, rather than relying on GitHub's incomplete search index. The archive itself remains external; its pin and the compact complete C# tree are retained. `audit_direction_archive.py` reads bytes only and does not execute original code or extract archive paths.

The audit records CreatureSpawn references and direct `.o` member references with file/blob/line evidence. CreatureSpawn consumers found here serve auto-pathing, task lookup and map markers. The direct `.o` references found are obstacle packet decoding and obstacle rotation. **Obstacle.o is not CreatureSpawn.o**, and its rule is not adopted for the jailer. This lexical audit cannot rule out reflection, indirect access or external server code. The authoritative spawn-o-to-direction producer remains unestablished.

## Serialized camera resource

The existing source-verified 518 rendering manifest records the original camera object hash and original orthographic half-height **3.5**. Its existing map.json already converts that to a full height of **7**. `prepare_camera.py` validates the map.json hash and preserves the original camera position, rotation matrix and near/far planes; it does not double the size again.

The actual headless Godot probe imports the original static scene and assembled jailer into a dedicated 1280×720 SubViewport with rendering updates disabled. It constructs Camera3D from the recorded source transform with Z-reflection, uses orthographic KEEP_HEIGHT size 7, and verifies the source spawn lies in front of the camera, within clipping planes and the frame. It compares Godot projection with an independent orthographic formula and verifies projection/unprojection roundtrip. The scene's 1,731 render instances and two character meshes remain present, and stand playback continues.

This is **geometry/projection validation, not a rendered image**. The source NPC heading remains unapplied. Runtime camera-follow, zoom/settings policy, scene animation, occlusion, texture appearance, transparent sorting and whole-character pixel visibility are not established by the serialized-camera test. No denied display configuration is touched.

## Reproduction

Under the original exclusive runtime lock and unchanged guard: run the archive auditor with `--archive <pinned original tar.gz> --output <report.json>`; run `prepare_camera.py`; then set JAILER_SCENE_GLTF to the existing original scene glTF and run `run_engine.sh <absolute jailer resources> res://camera_probe.gd`. Generated actor and viewport nodes are cleaned up at completion. No original source archive or model binaries are duplicated in this commit.

## Recorded result

All 2,022 source blobs verified; the audit recorded 32 CreatureSpawn references and two direct `.o` references (both obstacle-specific). The real Godot projection probe passed **14 checks**. The original spawn projects to approximately **(364.261, 457.951)** in the 1280×720 logical viewport, at depth 40, with the source full orthographic height 7. The combined guarded run completed in **1.0 second**, exit 0, peak group RSS 168,956 KiB, with no guard trigger, engine error or resource-leak warning. These results do not resolve spawn heading or accept rendered pixels.
