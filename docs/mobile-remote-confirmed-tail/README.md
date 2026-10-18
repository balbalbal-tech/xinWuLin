# Preserve confirmed remote hit tails across197 cancellation

## Evidence and boundary

Original `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` `SpellExhibitionMgr.SpellStop` calls the caster stage-stop hook, ends exclusive casting, applies remote real pose/smooth abort and returns to normal stand. `PlayerController.OnCastingSpellStageStop` only calls the empty UnitController hook. This path does not stop already-created target hit effects or the sound instances created by `HealthComponent.OnNetDamage` (nonzero damage: skill sound catalog and target `$hit` SfxMgr instance).

Current remote35/36 visual consumer instead sends cancelled197 through `CancelCast`, whose production renderer lifecycle stops every active cast record, including confirmed hit sound/effect. Normal197 already uses `RetireChant`. The minimal proposed correction uses that same exact-cast chant retirement for both terminal kinds. It never creates a hit from cancellation, and actor/scope invalidation still stops all owned resources. The original exact root/creation/serial/instance validation and packet-pose update remain unchanged.

## Test scope

The focused fixture extracts the real production Stop case at build time, links both production visual lifecycle classes and their production dispatcher, and doubles only engine/resource leaves. Baseline is expected to demonstrate the old truncation for both supported display IDs. Fixed checks cover no-hit cancellation, a previously confirmed hit, normal completion, a later explicit cast, engine-finished pruning, exact target exit and scope invalidation. No local timing inference or generic hurt animation is added.

## Actual local validation

- Baseline first build:0 warnings/errors. Actual extracted old Stop branch plus production lifecycle reproduced cancellation truncation for both35/36; baseline8 checks passed naturally.
- Fixed first build:0 warnings/errors. Actual fixed branch plus the same production lifecycle passed44 checks naturally, including confirmed tails surviving cancellation, no-hit cancellation creating nothing, normal terminal behavior, next-action isolation, engine-finished pruning, target exit and full invalidation.
- Godot C# first build:0 warnings/errors, natural exit0,1:33.50. No source or fixture repair was needed during validation.
- All7 candidate leaves and904 locked C#/project/generator inputs were unchanged. Both generated-consumer source and extracted-branch hashes were captured separately for baseline and fixed.

The fixture executes the production197 Stop case and three production visual lifecycle/dispatcher classes. Godot scene/audio/mesh/resource leaves are doubles; this verifies stop/retirement calls, not original pixel/audio output. Root/creation/network ingress gates were unchanged and were not substituted by this fixture. This batch adds no Host battle or GUI acceptance claim. Publication remains paused.
