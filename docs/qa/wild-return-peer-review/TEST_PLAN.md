# Independent return-home review and tests (pending implementation)

No duplicate Host/engine build. Test the server owner's actual new pure source rather than a parallel invented model. Published normal-entry Host4c98 remains the reference; death-release files remain frozen.

Required pure-route cases:
- Exact finite source home and native path only; blocked/null/path>64/cumulative>48/nonfinite/out-of-native path fails closed without snap.
- At200ms speed2, each returned step <=0.4m; no catch-up after a long pause and no cross-corner wall cutting. Final step must reach exact/native-tolerance home with Moving=false, not chase contact1.2m.
- Absolute30s deadline from Begin, not renewed by progress/Observe/replan. Failure produces one terminal outcome; subsequent ticks cannot recreate return implicitly.
- Generation, entity, connection/map/epoch/instance/playerLife change retires old intent and cannot move a new life. Returning-player proximity does not silently retarget it.
- Completion/failure suppression lasts2s from actual terminal clock, not initial leash retirement; exact boundary and nonrenewal tests. Ordinary auto acquire still requires home6/LOS and empty retaliation table.

Required Session/source assertions:
- Entry auto-origin and independent ReturnEligible: only source1183/4058 from actual current session proximity acquire qualifies; same-target Committed positive manual damage clears ReturnEligible without resetting existing NextAt/NextChaseAt/Route.
- Return only on explicit player-home distance>12, not generic nav failure/dead/oldgen/foreignowner. Manual origin never enters return. Rejected/zero damage doesn't seize or reset return.
- Returning entity is not in damage retaliation table; positive hit cancels return before original manual admission; single tick pose updates contain each entity at most once.
- Shared original authenticated journal/root and per-step geometry/lease validation remain. No second store writer, health/reward/schema/marker/source-spawn change.
- Death/travel/connection reset clears transient state. Reconnect must not infer automatic origin from persisted displaced pose, teleport to home or heal.

Fairness rationale: source acquisition<=6m versus return trigger>12m provides spatial separation; after real terminal2s, a static outside12 player cannot immediately re-trigger acquire. A player who deliberately reenters6m starts a new valid cycle. No extra invented leave/reenter latch required.

Current target source facts and native/client bounds come from retained files, not original GS execution. Existing client replay accepts2m/s, segment<=.400001, queued<=.5s/32points and current health gen/revision; return must fit those bounds without a new client authority.
