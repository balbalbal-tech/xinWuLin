# NEW rabbit Luohan impact placement, 2026-10-08

## Why a new renderer adaptation is needed

The actual native Godot r2 gameplay recording showed the white impact near the
player's feet, about 70 pixels right of the selected rabbit. The production
binding was correct: borrowed actor910001, monster10025, exact `$hit/0`, local
position `(0,0.0076,-0.0255)`, with raw placement. That is an actual visual failure;
the valid damage receipts and valid socket binding did not establish suitable
visible placement. See `validation/live-rabbit-native-r2/visual-bindings.json`
and `final-video-frames/frame-05.png` there. The r2 video is diagnostic evidence,
not corrected delivery footage.

Preferred source `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`,
`HealthComponent.OnNetDamage`, resolves the defender's `$hit` child, sets that
socket's world rotation to identity, calls `SfxMgr.PlaySfx`, and sets the effect's
world rotation to identity. `SfxMgr` delegates instantiation to
`AddressableManager`, whose normal path uses `NGUITools.AddChild`. The source does
not negate authored emitter translations. Those files are retained in the
separate audit input `analysis-inputs/jian2code-effects-20261008/source/` next to
the candidate, with hashes in its `manifest.json`.

The effect asset remains pinned to
`jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`,
`Assets/AssetUse/Effect/sfx_sl_skr3003_hit.prefab`, blob
`ee3833d116ec9116c3a6e18b75d4c18f062e5277` and SHA256
`a37acff4a49c5cec4e4521146f54fe6c1f5a1448117aa7098132250061cd5041`.
Its first two visible emitters are authored at `(0.7100001,0.37,0.050000012)`;
the current source conversion reflects Z. Their original source mesh AABB is
centered at the origin. The zero-capacity root emitter is not rendered.

The actual runtime chain is `AdventureView` → `ActiveSkillVisualAdapter` →
`LuohanUnityVisuals` → `LuohanMeshImpact`, not a UI `SourcePrefabView` or an
`EffectDemo` path. `ActorView` places the loaded rabbit under its `Facing` and
`SourceProjectionPose` (-60° X). The borrowed actor's source/global scales are
one. `SourceModelLoader` loads the verified original glTF/buffer/texture closure;
the `$hit` parent is at the actor origin, and child0 retains the source local
translation. Socket selection, not the caster's attack animation or position,
therefore determines the impact anchor. The player approached from +0.65 X in
r2; the effect's own +0.7100001 X explained its appearance near that player.

These two pinned repositories and source-reading do not prove original Unity
runtime equivalence. The correction below is explicitly NEW presentation.

## Narrow contract

`new-monster10025-hit-anchor-v1` applies one fixed effect-root translation:

`(-0.7100001, -0.37, +0.050000012)`.

The separate configuration is byte-pinned at SHA256
`00d86530951069cabb349e61b1ed44baf6e798975519f32d627591cab829b0d6`;
`ForRabbit()` verifies that hash before parsing its identity and fixed values.

This negates the first original emitter position after Z reflection. At creation,
the original world-identity reset makes the unit-scale root world aligned. Thus
socket transform × (root translation + first emitter position) equals the real
socket world position. This remains true when the actor later turns or moves,
without per-frame recentering. Cameras change projection only, not the chain.

Later authored emitter offsets are deliberately retained, relative to the first:

- Third burst: `(0.0229999,0.234,0.249999972)`
- Fourth burst: `(-0.2890001,0.046,-0.121999988)`

This is not a promise that every burst's origin is identically centered on the
small rabbit. The effect preserves its original multi-burst movement and size.
Only its common root is moved; there is no per-burst translation, camera-facing
quad, substitute sprite, scale change, shader change or timing change.

The original rabbit's terminal death animation also moves its skinned body away
from the feet/root socket. `$hit/0` is under the model root, alongside the animated
`Bip001` hierarchy, and is not an animated bone in hurt/death. The new effect
therefore remains attached to the genuine rabbit socket after death; it does not
track a calculated corpse-mesh centroid. The rendered dead-pose cases expose
this retained difference. Do not describe those images as proof that every
visible star center follows the corpse's body pixels.

Admission and lifetime checks require the exact monster10025 model and resolved
socket reference; source local socket position; unit source/global scales;
`$hit` at the actor origin; orthonormal positive-determinant parent basis with
projected Up `(0,0.5,-0.8660254)`. This admits source-yaw headings and original
hurt/death, but rejects edited socket/parent, altered source projection, scaling,
shear, reflection or unrelated models. A rejected initialization exposes the
adapter's `source_effect_failed` reason; a lifetime violation retires the visual
with its `PlacementDiagnostic` reason rather than silently drawing elsewhere.

The older monster10001 body-anchor configuration and its parent-body delta remain
unchanged and cannot admit this rabbit. Raw mode remains available to low-level
tests. The adventure view chooses the separately named rabbit configuration only
for its borrowed admitted rabbit. No damage, range, loot, EXP, gas, cast timing,
stage177/178 visual binding or actor ownership changes are part of this fix.

## Required verification

`client/SkillVisual/QA/RabbitImpactPlacementAcceptance.tscn` is a synthetic
component fixture using real imported actors and the real effect renderer. It
checks all three burst phases at four headings in top and oblique cameras, both
hurt and original terminal death pose, records actual world/screen transforms,
and can save 48 actual viewport images. It separately verifies live turn/move/
death following and fails closed after scale, projection, socket or parent edits.
Those component cases do not prove server gameplay or native Unity parity.

The real authenticated native gameplay acceptance must also be rebuilt and
rerun from its genuine fixture, capturing fresh viewport video. r2 timing and
gameplay evidence remain historical; only a fresh decoded corrected run can
close the visible-placement gate. Build/runtime/raster results are reported in
their generated validation reports, never inferred from this source document.

## Focused renderer result

`validation/rabbit-impact-placement-component-r2/` completed with exit0: the
constrained client build produced zero warnings/errors; the actual renderer
passed346 assertions and saved48 actual viewport PNGs. First paired mesh origins
were within `1.4901161e-8` world units of the sampled socket in all16 heading/
camera/life cases. The largest later-burst displacement remained `0.34319815`,
matching the authored geometry. All268 recorded C# / scene / configuration
bindings stayed unchanged during the run.

Final client DLL SHA256 for this focused gate:
`fc4f789a3b6ad0b6c85e4d4a27cfa0e738022fbd212113bd847ab3e64c545658`.

Component-r1 is retained as a superseded diagnostic: its runtime assertions and
images passed, but a deferred LINQ enumeration evaluated report screen/distance
fields after subsequent mutation tests. Component-r2 immediately materializes
those fields at sample time. This was a QA-report repair, not a production
placement change.

The same DLL then passed genuine authenticated native gameplay-r3 with98 checks,
including four observed first-pair mesh samples at the real rabbit socket. Its
fresh final video has237 native frames over7.9 seconds, SHA256
`286687598f95662c33c6417e661f5befd8bc9eba3b08ccc676da29185f90a0ae`.
Decoded `validation/live-rabbit-native-r3/final-video-frames/impact-04.png` shows
the star at the actual rabbit instead of the former player-feet displacement;
`frame-05.png` shows the retained later leftward burst.

The existing broad Luohan / monster10001 practice renderer regression then
completed with exit0 on that unchanged DLL:
`validation/rabbit-impact-full-regression-r1/` records630 renderer/component
assertions,68 parser checks, real X11 rendering and7 viewport PNGs. It includes
the older model10001 fixed-translation admission/retirement and raw-mode tests;
the legacy raw preview screenshots deliberately continue to show raw transforms.
Its268 source/config bindings and before/after DLL hashes match the focused run.

These gates verify this bounded Godot reconstruction and NEW rabbit placement.
They do not establish original Unity execution, native parity, original GS
execution, missing child177/178 VFX, or completion of any original active skill.
