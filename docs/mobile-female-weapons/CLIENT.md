# Female Body2 original three-weapon presentation

This original presentation layer is now combined with the independent female three-weapon equipment profile documented in `docs/mobile-female-equipment/CLIENT.md`. Its true inventory supplies the player-accessible loadout. The node probe separately assigns presentation records solely to test original nodes; those assignments do not grant items or produce a saved inventory result. The presentation layer itself does not enable combat, cross-map travel or another capability.

## Exact original mappings

| Mobile item | Original GS identity | Class | Model / hand | Body2 Stand / Walk2 / Run3 |
| --- | --- | --- | --- | --- |
| 1012 玉韵琴 | 0/10/64 | 11 | 4233 `wea_piano_3`, left `$zuoshou` | 21100 `qin_stand2_w1`; 21102/21103 `qin_walk_w1` |
| 1014 短笛 | 0/12/10013 | 13 | 4217 `wea_flute_2`, right `$youshou` | 21300 `d_stand2_w1`; 21302 `d_walk_w1`; 21303 `b_walk_w1` |
| 1004 白羽（灵枝） | 0/13/1 | 14 | 3012 `wea_shan_2`, right `$youshou` | 21400 `b_stand2_w1`; 21402 `d_move_w1`; 21403 `d_walk_w1` |

These are nine literal `auto_basic_actions` rows, not a naming convention. The corresponding male Stand/Walk/Run rows are null. The actor binding rejects these three entries unless its original model is Body2. Display support does not waive the source sect/career requirements or define a new equipment policy.

Seven original Unity legacy clips retain 873 tracks, original tangents, 30 Hz Hermite/handedness conversion and actual final key extents. Two bounded bundles fit the existing 128 KiB compressed / 512 KiB decoded reader limits. The two already supported female `d_*` curves have exactly the same decoded data as the existing bundle. No generic 1-second tail or new run animation is introduced. The actor keeps the existing hand attachment, previous-model cleanup, duplicate-projection cache, and active animation ownership code.

Only exact `ItemProp.TypeId` in original visible slot10 selects these bindings. The existing inventory validators and BasicAttack equipped-weapon gate are not changed. No male six-item inventory, existing supply ordinal or fake NPC contact is added.

## Actual limited validation

- Static original-file SHA/Git blob checks and deterministic exporter `--check` passed: seven clips / 873 tracks; all original target names uniquely reachable on female10212.
- Fifteen existing official model/bin/texture files are the presentation prerequisites, separate from the new payload. The combined inventory/NPC/icon chain materialized23 original files in total, each source-pinned; a source file being available does not establish NPC/full-scene visual acceptance.
- Actual Godot C# build: 0 warnings / 0 errors, natural exit0. `res://QA/FemaleWeaponPresentationProbe.tscn` then passed55 actual node checks, natural exit0, with unchanged production presentation/curve bytes.
- Those55 checks cover the real femaleBody2 four meshes, three exact slot10 bindings, left/right source sockets and transforms, nine literal action rows, every curve's current-actor binding, clip tail/loop behavior, repeated-projection instance/phase reuse, switching/unequip, active animation ownership and actor retirement. The probe does not execute grants or network inventory operations.
- The combined independent network tests separately passed real TCP72 and synthetic production-consumer67. Their first TCP85-admission failure and narrow repair are recorded in the equipment CLIENT document; they are unrelated to the unchanged original model/animation bindings.
- No full map25 rendering, NPC visual interaction or user GUI/visual acceptance was performed.

Original source commits and exact rows/files are recorded in `SOURCE_PINS.json` and the two locomotion manifests. The original model resources already exist in the official asset tree and are not duplicated into this payload.
