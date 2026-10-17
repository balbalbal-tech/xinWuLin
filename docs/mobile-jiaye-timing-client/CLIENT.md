# Jiaye36 receipt-only original mobile stages

## Source and negotiated contract

Fixed original mobile11070 has `spellStageTime=[0,166,300,0]`, Chant action `skill_sl_3010`, and empty soundGo/animIdGo. Exact original table/code pins are in `docs/mobile-jiaye-timing/SOURCE_PINS.json`; source durations are supplied by `MobileJiayeTiming`. Original `SpellExhibitionMgr` separates Chant, Channel and Cast. The current source-backed Jiaye animation (`skill_sl_3010_m1`) and impact/audio renderer already exist.

NEW default-false `CombatJiayeTiming` / `CombatJiayeTimingAccepted` requires Practice and Second. It does not require LuohanTiming, Fuhu or FuhuTiming. Constructor, Auth/Resume negotiation, exact `--mobile-combat-jiaye-timing true|false`, and both launcher argument consumers are connected. A local request cannot replace either the child or Second parent acceptance. Existing fixed menu profiles retain their published capabilities.

193/194 ingress chooses the capability of the active pending root:35 uses LuohanTiming,36 uses JiayeTiming,46 uses FuhuTiming. The new root requires actual188 with nonzero serial/instance, current caster/target creation/scope,11070/L1, original13 fields, Sub0/Flags0/Speed1, exact duration and sequence. Wrong identities, repeated188 and repeated/out-of-order stages are rejected before event emission. Unnegotiated36 retains the existing195-only adapter.

## Actual presentation and cancellation

- Actual193/AnimationTime0 starts the existing Jiaye action. It has no castbar; Channel166 does not invent one.
- Actual194/166 is silent because original soundGo is empty.
- Actual195/300 does not restart the action because original animIdGo is empty. No local166ms timer synthesizes195 or releases a pending cast.
- Actual176 continues to own damage and positive-damage `jyt` impact/audio. Existing NEW300/600ms server damage remains unchanged;166ms presentation does not grant a hit.

The NEW cancellation adapter observes Saved authoritative empty PendingCastId while the current root has received no176, including after195 and before the first300ms impact. It emits one ChantCancelled and retires the exact Jiaye action through its existing CancelCast consumer. Even zero-damage176 counts as an actual impact, so normal completion is not cancelled. Repeated terminal snapshots cannot produce another cancel. Scope/caster-death retirement clears held state, and replacement target creation cannot inherit old stages. Original197 scheduling is not implemented.

AdventureView shares the existing current-caster/current-target receipt ownership checks.193 chooses Jiaye PlayChant;194/195 only consume the held stage identity; cancellation selects Jiaye rather than the Luohan renderer. No new images, proxy damage clock, sound reassignment or source-animation change is included.35/46 timing and38/39/41 remain unchanged.

## Validation scope

The focused executable compiles production Networking receivers. Incoming stage/hurt/state packets and admitted world setup are synthetic fixture inputs; outgoing187 uses actual loopback framing. It covers child/parent capability admission, no Luohan/Fuhu timing dependency, exact order/identity, duplicate188, zero-duration no bar, local166ms elapsed with no authority, zero-damage176 normal completion,195-before-first176 cancellation, legacy195 and target replacement retirement.

The separate Host author's TCP fixture is the evidence for real300/600ms battle events. PowerShell checks exercise actual production config/argument functions and strict JSON booleans; they do not launch game processes. Godot C# compilation verifies production UI routing but is not visual or audio playback acceptance. Pre-integration actual PowerShell functions:26 checks, natural exit0. The two production script input hashes are recorded in the log. Integrated results follow below.

## Integrated validation,2026-10-17

- Actual production Networking receiver: first build0 warnings/0 errors, natural exit0 (4.12s), followed by38 checks natural exit0. Synthetic admitted-owner/stage inputs are distinguished from actual outbound187 loopback framing.
- Actual merged production PowerShell functions:26 checks natural exit0. Practice+Second prerequisites, strict config booleans, exact arguments and both process arrays were checked.
- Separate Host author's real TCP: first77 checks natural exit0. Actual193/194 immediately,166ms195 with no early hurt,300ms70 damage and600ms70 damage, real47 movement cancellation after195 before first damage, and cold legacy195-only were exercised. Neither Host nor client production needed repair.
- Godot production C# build: first0 warnings/0 errors, natural exit0 (1:29.91). Actual AdventureView193 routing, silent194/non-restarting195 and exact Jiaye cancellation compile. No rendered image or audio playback is claimed.

All13 integrated client candidate leaves stayed byte-identical throughout validation, including the38-check fixture. All steps passed on their first attempt without production/test repair. The final receipt records13 actual source hashes, four log hashes and natural exit codes; the separate Host77 log remains its author's evidence.
