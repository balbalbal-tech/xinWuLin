# Original common blade-trail geometry: bounded standalone module

This batch adds an opt-in geometry/material/lifecycle component and its tests. It does not attach a weapon to AdventureView or enable GS24/25/27 visuals. Those game actions continue to use their existing capability diagnostics.

## Source and implementation

The fixed authorities are jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8 and jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72. SOURCE_PROVENANCE.json gives exact paths, Git blobs and SHA256 digests for XWeaponTrail, Spline, SplineControlPoint, VertexPool, effect lifetime/parser code, the prefab, material, shader, texture and metadata.

The standalone module preserves the source's15 history controls,30 strip bands,90 vertices and348 indices; strict elapsed >1/60 sampling; at most one new sample per caller tick; fixed initial width; source14-segment distance behavior; double-coefficient Catmull interpolation and float output; source UV rows; and the initial-history normal quirk. The26-frame independent scalar float32 oracle is a transcription of the original formulas, not a Unity execution capture.

Callers provide verified, fully transformed Unity-world blade endpoints. The mesh renderer reflects Z and flips texture V. It keeps a world-space identity display root, even under a transformed parent. No guessed weapon, socket or hand position is supplied by this module.

The original dg_03_0.png is64×64 RGBA,5860 bytes, Git blob5bae013c92a89c9b9a4becec778e084fcd9ff876 and SHA2567ab8441d97513e36d1d503225131448483c5ccf7648955cb699a62cdea18ae53. The original shader uses SrcAlpha/OneMinusSrcAlpha, no lighting, no culling and no depth write. Unused serialized material properties do not override that shader. The Godot mip selection is an explicitly NEW isotropic derivative approximation; Unity mip bytes, transparent-edge import processing and rendered-pixel equivalence are unverified.

The owner token/finiteness/capacity checks are NEW integration safety boundaries. New Begin retires prior geometry; stale Begin/Advance/Stop/Retire cannot disturb a newer owner. The original1.5-second root duration is enforced using caller-supplied presentation delta, optionally shortened by a separately verified descriptor. Zero fade remains active; negative fade retires. Native nodes/resources are released on retirement/exit, and callbacks after QueueFree/free fail closed. This is not a wall-clock timing guarantee.

## Actual verification

A fresh producer using .NET8.0.425 and Godot4.6.3 mono completed:

- Pure build and2496 ordered pure assertions, exit0.
- Full Client build,0 warnings/0 errors.
- Standalone headless native fixture,45 ordered assertions, exit0.
- Natural process release and final kernel ECHILD at2026-10-11T01:44:57.433163Z, with no hard diagnostics.

The native fixture checks the exact90/348 mesh, world transform, original PNG dimensions/mips/material policy, curve stepping, bounded history, new/stale owners, original root lifetime, fade boundary, queued/freed callbacks and cleanup. Its endpoints are synthetic. It does not test a real actor/weapon model, gamecast receipt, map105, original animation, rendered pixels or audio.

VALIDATION.json records exact result/producer hashes, MVID, compiler artifact identities and all ordered assertions. The eight code/resource/test inputs in this batch are byte-identical to the tested producer. Other existing Client sources and the unexecuted three-blade Live fixture were compiled in that producer but are not included here and are not assigned new runtime results by this batch.

An earlier Client build failed CS0104 because the new QA used unqualified Environment. Its preceding pure run was successful, but no native run started. The final QA fixes only that reference to System.Environment; the successful producer above is a fresh execution.

## Reproduce within the repository

Use the repository's supported .NET8 and Godot4.6.3 mono setup and approved build configuration. Run `dotnet build tests/CombatTestBladeTrail/CombatTestBladeTrail.csproj --configfile tests/CombatTestFeedbackNuGet.Config`, then `dotnet run --project tests/CombatTestBladeTrail/CombatTestBladeTrail.csproj --no-build`. The published 112-byte configuration is byte-identical (SHA256 7d59a339f0f6022f0710d690fe52e2a0f868519847651f6c10f6c9ff1bd7213a) to the producer’s temporary tests/NuGet.Config. Expected output is2496 lines beginning `PASS BLADE ` followed by a passed JSON summary. The project links the production geometry file and copies source-golden.json; it does not substitute a protocol stub or require a Host.

After building client/Jianxia2.Client.csproj, run Godot with `--headless --audio-driver Dummy --path client res://QA/SourceBladeTrailProbe.tscn`. Optionally set JIANXIA_BLADE_TRAIL_QA_OUTPUT to a writable result directory. Expected output is45 `PASS BLADE_NATIVE ` lines and a passed JSON summary with empty cleanupErrors and the actually loaded producer identity. Require clean exit and reject hard engine/compiler/leak diagnostics; counts alone are insufficient.

## Remaining game integration gap

GS item[0,3,2219] maps through the original GS display type 单刀7a to wea_bla_019.mesh/mtl. No verified independent bridge currently identifies the corresponding exported Unity equipped model. Do not substitute the unrelated legacy wea_knife_5 demo. A future game hook must establish the real equipped mesh/hand attachment/animated endpoints, actor and equipment generations, map/view/session ownership and fresh server-event admission before this strip is visible in normal play.
