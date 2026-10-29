# Preserve original constant animation transforms

The standing wolf could appear sideways because glTF scene generation used Godot's default `remove_immutable_tracks=true`. Original 小土狼 (prototype1185/model4060/monster_10021) idle includes an essential constant Bip001 rotation. The importer removed that rotation but retained its position track; actual idle playback then changed the node rotation to identity.

The fix explicitly calls `GenerateScene(state, 30, false, false)`. It preserves original constant TRS channels. No model-specific corrective angle, asset alteration, synthetic animation, map/spawn whitelist or gameplay rule is added.

## Evidence

* Original Unity prefab `monster_10021.prefab`, `stand_513.anim` and `die_265.anim` were read from the original source repository, not executed. The prefab root is identity; the skeleton's original idle root rotation is nonidentity.
* Before the fix, actual imported idle had26 tracks and no Bip001 rotation track. Native playback changed that node to identity. Original glTF skin deformation versus actual native bone/skin/mesh matrices differed by up to0.325142 world units at idle.
* Corrected complete Client build: zero warnings/errors. Client SHA256 `a5514767f3b3ff3b182db2cefc417c079f411d423fb6bb95c4137c815f42657d`, MVID `02588595-ada3-4fb6-8ff6-3b5af40eda93`. Shared SHA256 `369b52f06c154dd1c97051c07b9e99fa3728cd1fdf77283a74fba344966cf64b`.
* Corrected headless smoke: PASS6.484 seconds, build/engine/source-parity exit0. Five phases capture fresh idle0/idle0.5/death end/revive advance/explicit idle reset. Original101 tracks and constant root rotation are retained.
* For414 vertices, original glTF deformation transformed by the actual Actor/body global matrix agrees with native bone-global-pose×bind-pose weighted deformation under the actual mesh global matrix. Maximum errors: idle0 `4.8778e-6`, death end `4.3435e-6`, idle reset `4.8778e-6` (limit `5e-5`). Vertex order independently matches within `1.5e-8`.

Loaded Client/Shared PE identity, four copied DLLs before/after, source input pins and strict engine diagnostics were checked. All owned processes terminated and locks released. Prior bad-pose evidence remains separate.

This is native headless matrix/deformation evidence, not a captured Godot framebuffer, Windows run or full gameplay/AI test. No display permission was bypassed. Existing standard server/client launch entry points remain unchanged by this fix.
