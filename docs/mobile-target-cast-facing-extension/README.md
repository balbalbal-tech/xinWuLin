# Remaining known-target cast directions

This extends the already verified35/36/46 direction helper to the four currently implemented known-live-NPC requests:38→11072,39→11073,41→11075, and innate unarmed1→11001.

## Source and exact scope

Fixed `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` enum `SpellTargetType` defines2 as `Enemy`. The original worlddb rows for all four display IDs have target type2.11072/11073 also permit null targets;11075/11001 do not. `AutoState.UpdateCombat` lines497–548 has a separate null-target branch, while `CastNextSpell4AutoCombat` lines1011–1035 passes the selected target to `HeroController.CastSpell`. That shared Hero sender performs target-self facing before original187 as recorded in the first direction batch.

The current finite APIs require a known, current, alive practice NPC. This patch affects only those implemented target requests. It does not claim to restore the original optional-null or ground-selection modes. The older `PlayerController.ChangeDirectionForCommonAttack` path separately sends51; it is not substituted for this project's explicit single-request Basic adapter.

## Change

- Roots38/39/41 now use the shared helper already called by the existing learned-skill sender and Host admission. Their root195 receives the accepted cast-local vector.
- Basic's separate sender computes the same target-self planar vector before advancing its serial. Its separate Host accepts only the same legal direction, after its existing authoritative unarmed, target, range, speed and position checks.
- All accepted direction vectors remain **NEW cast-local compatibility**. No metric facing, movement, source origin/cell, missile allocation, damage, RNG, cooldown, Gas/MP or source frame is changed. No51 is added.
-38/39/41 remain their existing real188→root195 receipt-only presentation; no193/194 is synthesized. Basic keeps its existing0/667/400 stages and may receive source176 before195. Its male1011/no-weapon and single-pending gates remain intact.

The seven roots share one helper, not a parallel aiming framework. Unknown skill IDs remain outside its declared domain.

## Finite checks

Prepared consumer extends the prior three-root test rather than adding a per-skill TCP matrix. It retains the original helper, actual187 and stage receiver checks, then exercises the four added target requests through production Networking over loopback framing. It also checks that holding an actual equipment weapon still blocks Basic and a closed server41 window remains closed.

Actual first-pass results: production Networking/helper consumer build0 warnings/errors and75 checks, Host build0 warnings/errors, Godot C# build0 warnings/errors. All four processes ended naturally with exit0. No source or fixture edits were needed during execution; the6 candidate leaves and full recorded project/source closure matched before and after. Incoming stages and admitted state in this consumer are synthetic; it does not claim a Host battle or GUI rendering.
