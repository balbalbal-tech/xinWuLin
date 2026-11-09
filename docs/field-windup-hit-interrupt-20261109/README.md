# Explicit NEW hit-interrupt windup experiment

## Player value and opt-in

A player can time a real damaging ordinary attack during a monster's pending windup to prevent that one impact. The following successfully installed windup is protected from hit interruption once, so repeated ordinary hits cannot permanently suppress every attack. Protection is not invulnerability: the monster still takes damage, and lethal damage still retires its windup.

This is an adjustable NEW rule, not recovered GS injured-state behavior. Existing evidence for Injured=2, hit notifications, and original queue actions does not prove this rule or any immunity duration. No native701, native Table5, chase/return algorithm or ordinary default profile is enabled by this change.

Use the existing explicitly enabled V4 field and map-owned PlayerHealthConfiguration path with a separate enabled copy of config/new-configured-world/player-health.new.v2.json. Set damageTiming to exactly `NEW-source-policy-windup-hit-interrupt-protect-next`. The published default JSON is unchanged. Existing instant timing and old windup timing remain unchanged. The existing FieldProactive launcher and the actual server BindBundle both reject this new timing; this batch does not support combining those options and does not relax its check. No user save or launch configuration was modified by these tests.

The real configuration path is Parse → NewMapScopedPlayerHealthAuthority constructor (also used by AdoptTransfer) → EnableWindupImpact(options) → controller. The actual session already uses WindupImpactEnabled to choose start/impact scheduling. This is not an uncalled helper.

## Exact semantics

- Only this controller's actual Core attack returning Committed with positive damage, a surviving same-generation/same-identity target, and matching before/after HP loss can interrupt. AIHit notifications and externally fabricated AttackOutcome values are not accepted.
- The post-commit clock is read only when the new option is enabled. At or after Due, the attack cannot rewind an already-due impact. Before Due, the exact pending intent must match monster generation and current player life and be unprotected.
- Cancellation removes that intent, without refunding LastStrike cooldown or changing HP/awarding rewards. The returned Core result remains the original committed result even if later clock/life observation retires AI.
- An interruption reserves protection for the next successfully installed exact windup, not a failed permit attempt. The reservation is consumed only after dictionary Add succeeds. The protected intent itself may still expire, lose contact, die or retire normally; it never refunds protection or creates an extra strike.
- Unused protection is cleared with aggro on target loss/expiry, death, new monster generation and controller retirement. Transfer constructs a new controller and authority, preserves the selected rule but does not migrate old intents or target protection. Existing pending intent/owner checks remain the impact authority.

## Validation stages (not one aggregate run)

1. Baseline identity/closure: 86 cached dependencies verified by SHA256; 114 actual ConfiguredWorld/bridge source files compiled. 489 types and 6877 signatures checked against leakage of cached ConfiguredWorld types. 5.03s, no errors/warnings.
2. Initial implementation compiled but fixture execution failed before Core scenarios because its navigation callback concatenated a map object instead of ResourceName. The PathTooLongException and guard record are retained. Only the fixture callback was corrected.
3. navigation-fixed: 30 real config/Core/persistent MapJournal/controller/health checks passed. Covered old/new/invalid configuration, actual positive damage, pending cancellation, protected next impact, cooldown rejection, duplicate impact, lethal retirement and Due equality. This version already contained the post-commit retired-result return; it did not yet have the outer interruptOnHit short-circuit.
4. remaining: 294 checks passed with separate additional journal roots. Covered post-commit clock rollback and life callback failure; repeat requests; unsuccessful permit attempts retaining protection; protected intent timeout without refund; persisted death/respawn generation; actual BeginTransfer/AdoptTransfer and every one of 254 new target slots having no migrated protection. This stage used the same production logic as stage3.
5. Final isolation: after adding the outer interruptOnHit short-circuit, final production source closure compiled with 489 types/6887 signatures, zero warnings/errors. 379 checks passed: old instant/old windup perform no new post-commit clock read, unused protection retires on lost aggro, and new-mode clock/life failures preserve committed damage while all slots stay Retired and LastHit stays -1. The final production change relative to stages3/4 was solely the outer option guard: for new-mode cases interruptOnHit is true, so their condition, clock call, cancellation and health effects are unchanged. Old-mode additional clock behavior was explicitly corrected and retested, not represented as passing earlier.

Tests directly compile the actual ConfiguredWorld source closure, use real canonical registry/native navigation/Core/store/health authority, and inject only test clock and authenticated owner providers. The life-exception case replaces the configured life callback via reflection solely to inject failure; production methods and persistence are not stubbed. Private-state reads inspect reservation/retirement, not bypass admission. Actual journals and failure logs remain locally retained and are not published as user saves.

Successful zero damage is not reachable in this fixed25 V4 Core domain. It is therefore excluded by domain evidence plus the explicit Damage>0/exact HP-loss condition, not claimed as a synthetic successful Core test. The separate source-aligned ordinary miss path was not relabeled as this V4 mode.

This is actual source-closure/component integration, NOT a complete Host process build, TCP test or Main/Godot input/rendering acceptance. In particular the pre-existing startup animation cue may still play after server interruption; this batch does not invent a new network cancellation cue or claim visual synchronization. User-facing skill animation polish is separate.

6. Final server combination boundary: after adding an explicit HitInterruptEnabled rejection in NewFieldProactiveConfiguration.BindBundle, final source closure compiled again and three no-journal actual Bind cases passed: old windup allowed, instant/new hit-interrupt rejected. This last change only narrows the unsupported proactive combination; it does not alter prior non-proactive runtime cases.

## Resources and reproduction

All executions used the original runtime.lock and unchanged 120s/1024MiB group/768MiB process guard plus original >=2415919104-byte free-space preflight. Initial 4MiB estimate was exceeded when real journal snapshots added ~2MiB; execution stopped and coordinator explicitly reassigned cumulative12MiB. No old journal/log was deleted. The final monitored cumulative amount was 11501518 bytes, including conservative overhead; final combination run5.02s, group546224KiB/process391524KiB. No bounded failure occurred.

prepare.py verifies 86 existing assemblies without copying them and generates exact Compile links and source-pins.json. Private=false references avoid redundant DLL copies, following the already validated Map518ConfiguredHostClosure standard. No full Client retry or guard change is involved. The runner's baseline, remaining and final modes each use distinct fresh fixture-owned subdirectories; do not rerun a mode over its existing journal. Run under the original guard and budget_run.py, only after available-space/budget coordination. Record each new run separately rather than overwrite old evidence.
