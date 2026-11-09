# Source-bound jailer in the actual isolated 518 static scene

Depends on `64faa95894de4bf725d7d44368d2a18057b2dc22`. This slice combines existing original scene and jailer resources without duplicating their binary payloads. It is a **position-only isolated preview**, not formal map admission, production NPC registration or visual acceptance.

`prepare_binding.py` verifies the previously decoded complete worlddb source-report hash, joins map 518 spawn 46875 to prototype 4379, then matches body 4138, right weapon 3063, no left weapon and model scale 1 to the converted resources. It also verifies the existing scene glTF and every texture against their recorded hashes. The resulting explicit `scene-binding.json` retains both source XYZ and reflected engine XYZ, original heading field, and disabled gameplay flags.

The preview imports the actual 1,731-instance static scene using Godot GLTFDocument, loads the previously verified original socket/loop/autoplay actor, and places it at `(25.419200897216797, 0, -35.49769973754883)`. The source Y=0 is preserved; no navigation/ground snap is silently substituted. It checks the two actual character meshes, source model scale, weapon socket relationship, stand playback, exact position, inclusion in actual scenery XZ bounds, and complete scene cleanup.

## Explicit unresolved orientation boundary

The original source field `o=180` is retained as metadata but **not applied**. The client `Locatable.GetNetDirection` returns a received Vector3, and `UnitController` consumes that direction. This task has not established the authoritative producer mapping worlddb `o` into that vector. Consequently the preview retains the prefab's rest orientation and does not claim the NPC faces the original world direction. `direction-source.json` identifies the verified original client evidence; finding a number named `o` is not treated as enough to infer angle units or axis conventions.

## Running

Under the unchanged shared-lock/exclusive-window guard, run `python3 tests/Map518JailerSkin/prepare_binding.py`, then set `JAILER_SCENE_GLTF` to the absolute path of `tests/Map518EngineResources/resources/tianlao518.gltf` and run `tests/Map518JailerSkin/run_engine.sh <absolute jailer resources> res://scene_probe.gd`.

This probe does not enable scene Animator playback, collision, movement, combat, interactions, dynamic menus, respawn, entry/release rules or map availability. The background is the previously verified static scene variant; only the original jailer stand/relax adapter plays. No display/socket configuration is changed and no full Client is built.

## Recorded result

The source binding and actual headless Godot preview passed in **0.75 seconds**, exit 0, with **14 engine checks** and no guard trigger. Peak group RSS was 178,680 KiB. The scene contained all 1,731 original static render instances plus the original body and weapon; stand played in-scene and all nodes were released afterward. No engine error or resource-leak warning was emitted. This is not a screenshot or a full-world gameplay test.
