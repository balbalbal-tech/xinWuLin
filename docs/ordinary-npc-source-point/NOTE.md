# Bounded ordinary NPC actual source-point initialization

## Concrete error corrected

The prior Host passed script-scale values (first NPC 1447,2800; other NPCs business mirror ScriptX/Y) to a numeric constructor named nativeX/nativeY. That constructor divided by 512/1024 and initialized root +74 and its private world snapshot to 100, including the map8 NPC. Thus its consumed native sample and private occupancy described a small unrelated coordinate and mislabeled world. Mobile wire positions came from original metric template positions and were unaffected.

This batch changes ONLY the existing explicit BoundedPortalLifetime deployment. All three canonical NPCs use a named CreateProjected path taking the real Host typed world, actual navigation and source-verified metric template. Registry validates exact world/nav/definition ownership. The already published finite source-point policy classifies that metric point against actual WOR before construction; unsupported points are rejected. No anchor, scale or floor rule is changed.

The projected native point initializes the actual held NPC root's cells/remainders and private owned occupancy. Root +74 and WalkWorldSnapshot.Map contain the actual allocated WorldIndex; +7c and snapshot.Region contain actual RegionArrayIndex. SourceGsMapId is separately available through the actual typedWorld definition. WalkWorldSnapshot.Map is misleadingly named but consumers FiniteWalkStep, FiniteHeartbeatOuterTail and FiniteOrdinaryDeath compare it directly against SourceLocation.Map (raw +74); it is not World+0C map ID. The root context retains its actual fresh inactive command state; no artificial native movement context is synthesized.

Current source samples come from this actual stationary root's Location. Every source-sample read checks the retained typed world is live and reclassifies its immutable stationary metric template against the same actual owner. Diagnostic snapshots expose actual root Location/Context, private world observation, consumed sample, and root identity.

## Provenance and explicit limits

Original mobile worlddb templates independently checked:
- 24849 / 1116: metric (74.41600036621094,79.4822998046875), NEW native (46310,89623).
- 24848 / 1166: metric (77.2667007446289,83.0531997680664), NEW native (46595,88909).
- 45132 / 1797: metric (14.93239974975586,10.260000228881836), NEW native (45760,101803).

Map8 continuous Y is approximately 101803.99993515015, so floor is 101803. These are selected cross-version NEW policy projections, NOT recovered original GS per-NPC placement equivalences. Template identity alone and being within WOR do not prove such equivalence. The source policy retains map25 CreateNpc anchor and map8 portal115-arrival anchor; fresh spawn/business map8 anchor is never substituted.

Numeric runtime construction and non-Bounded Host profiles retain their legacy NEW fixture domain and behavior for compatibility. In particular old walk-demo source samples still use a script business mirror; they are not native coordinates and are not qualified for typed-WOR consumers. This batch does not silently reinterpret their arguments or claim that profile fixed.

No native intrusive Region NPC attachment is added. Private occupancy is only this runtime's owned stationary overlay, not original terrain or global occupancy. The existing per-map RegionIndex=0 sampler remains an explicitly NEW all-map qualification placeholder. No packet recipient filter, AOI difference transaction, spawn/despawn producer, or client wire position changes are included.

## Validation

Driver 84033: Debug 0/0, initial full actual TCP pass 390 checks plus 33 CLI assertions. Final driver 6094: Debug 0 warnings/0 errors, 389 actual TCP checks plus 33 CLI assertions, exit 0. Counts include timing-dependent repeated idle-refusal assertions, not a fixed test-case total. Final tests add exact projected coordinates, actual native root/WorldSlot/RegionArrayIndex/private occupancy/sample agreement, old numeric constructor compatibility, foreign world rejection and unsupported metric rejection. Same final DLL driver 40416: pending-disconnect 71, durable-before-commit 64, durable-before-publish 72, all exit 0. Mobile wire positions and normal two-player equipment roundtrip still pass. Heavy slot released after 40416.
