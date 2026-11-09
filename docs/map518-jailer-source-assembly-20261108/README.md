# Original jailer socket and legacy playback: isolated assembly

Depends on `bac55d433f268a243330f1b2549f9496f0e98b96`; no duplicate model binaries are added. This is an opt-in isolated actor adapter, not a map/NPC registration or prison eligibility implementation. Map 518 remains disabled and visual acceptance remains unverified.

## Original evidence

The unchanged mobile decompilation in `balbalbal-tech/jian2Code`, commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `CreatureController.cs`, blob `69ecdd898da7ca27065cd2ab31b180933487e3d6`, records:

- `LoadComplete` collects original prefab game objects and calls `LoadCreatureWeapon`.
- The right model falls back to `CharPrototype.weaponRModelId` when its live field is zero. The previously pinned jailer prototype's default is 3063. This test uses the default resource only, not a live-server override.
- `LoadWeaponR` finds **$youshou**, instantiates the resource under that object, and resets local position to zero and local rotation to identity. It does not choose a right-hand bone by name or reset child mesh orientation.
- The original exported prefab contains exactly that source transform, PathID **8112709852833498569**, under Bip001. Its original local transform and animation channels are preserved. This is intentionally not the anatomically named right-hand joint.

The separate `jianxia2` port comments out portions of this routine. It was checked but is not presented as a functioning original attachment implementation. The retained source above is the exact `jian2Code` blob, independently hash verified.

Original bundle `Animation` metadata selects stand with automatic playback; both legacy clips have wrap mode 2. The prior conversion preserved these as metadata but Godot defaulted to non-looping. This adapter explicitly sets LOOP_LINEAR and `AnimationPlayer.autoplay` from the verified source metadata.

## Adapter and verification scope

`tests/Map518JailerSkin/assemble.gd` imports the existing converted resources, maps the exact original glTF node through `GLTFState.get_scene_node`, parents the static weapon there, and enables source loop/autoplay. It retains the original weapon child-mesh transform and leaves all map/world positioning untouched.

Run `check_assembly_source.py` for exact source blob and socket/playback evidence. Run the existing bounded `run_engine.sh <absolute resources> res://assembly_probe.gd` for real headless Godot. The probe checks autoplay on tree entry, all 117 tracks per clip, source duration wrap, actual attached weapon movement, exact socket parent/world transform, and the static original weapon mesh. It does not use a substitute skeleton, guess an attachment offset, access a display, or run the full client.

## Recorded result

Source verification and the actual Godot probe both passed in one 0.5-second bounded run (exit 0, no guard trigger; peak group RSS 129,868 KiB). All **16 engine checks** passed. Both clips have loop mode 1; after advancing one additional full duration they return to their expected half-time phase. The weapon actually moves with the original animated socket. No engine error or resource-leak warning was emitted.

This verifies isolated original default-resource assembly only. It does not prove live server overrides, pixel appearance, world NPC interactions, prison admission, or integration into the full Main scene.
