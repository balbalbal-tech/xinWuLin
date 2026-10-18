# Single Wander: opt-in proved movement buffering

This is a NEW, server-only extension of the existing `EnableSourceMovementBuffer` / `--mobile-source-movement-buffer true` mode. Its default remains false. There is no new client capability, wire layout, second writer or payload queue.

## Supported scope

The existing source-loop map25 walk-demo profile stays admitted. The added profile requires `GodotEquipmentCrossMapAdmission`, initial map25 or8, `EnableSourceLoop`, `EnableCombatPractice`, and `EnableCombatWander`. Existing Practice dependencies still require ManualLevelUp, Starter261, bounded portal transfer, both original navigation inputs and growth/story sources. Density, Field, DensityWander, FieldWander, Chase and DensityChase are explicitly rejected when this added profile is buffered. Only ordinary UID28732 is eligible for the added source lane. Existing Wander negotiation/current selection/known creation/instance/sender checks run before enqueue.

Starting in map25 can use the existing real movement/portal path to map8. This changes neither the server-wide source clock nor the global drain owner. The same global accepted main/normal outer observations serve all connections; no connection or portal initializes another toggle. Initial map8 allowance retains the existing saved-role admission rules; it does not teleport or modify a saved role.

## Provenance and publication

`New_OrdinarySuccessfulCommand` is produced by the actual successful command callback. Its original callback snapshot is distinct from the subsequent synchronized public snapshot. Canonical `SourceDispatch` is created only when frame, root lifetime, metric lifetime, host creation, UID and command kind match the publication. The sender verifies this exact creation/UID/current accepted frame/opcode correspondence again. An opcode alone cannot enter the held lane.

Only matching, proved single-Wander notifications use the existing source-envelope enqueue. Natural arrival217, a same-frame command2 followed by arrival217, and the existing NEW Chase stop have no matching proof and keep the immediate path. The sender also explicitly routes a Chase-owned root to the immediate path. Chase queues use the same actual command dispatcher, so callback proof by itself does not identify an autonomous-Wander scheduling origin; the initial profile therefore rejects Chase rather than assigning it unproved semantics.

Packet bytes continue to describe the existing public post-sync snapshot. No timing or original callback position is copied into the mobile packet. All unproved/control/atomic skill packets retain the existing immediate-prefix barrier: previously accepted source packets cannot be overtaken. The shared64-frame/1MiB reservation includes in-flight work, and the existing single writer and failure-close/no-replay behavior are unchanged.

## Time and source boundary

Wander retains the current accepted-frame stamp gate (`frame - stamp >36`), per-creation state and NEW per-target random streams. No fixture or production path changes seed, RNG consumption, position, occupancy, target queue or accepted-frame count. SourceLoop still observes actual UTC wall time and process CPU time through the existing .NET adapter, whose resolution differs from the original libc clock. The recovered gate accepts one core frame at a time; neither fixed wall-clock multiplication nor catch-up batches are introduced.

The main-tail opportunity follows the existing normal core completion path; the outer opportunity is still only the normal accepted SourceLoop return. Rejection, cancellation or exceptions do not manufacture a drain. Source-produced command dispatch and recovered drain decisions are not a claim that the current NEW autonomous-Wander scheduler, private occupancy, or all original GS AI/network behavior has been restored.

## Bounded validation

Validated locally: Host/Networking builds both completed with0 warnings/0 errors (first2:07.94; incremental0:14.14). The final real TCP run completed50 checks with natural exit0. The focused real TCP entry is `tests/MobileWanderSourceBuffer`: fresh default-buffer-off and buffer-on runs, each with SourceLoop, a real map25→8 portal, one naturally scheduled UID28732 movement215 and natural arrival217, exact current creation/revision/position, source-lane counts, global clock continuity, unchanged native3/4 and cancellation join. It does not manually poll the core, force an NPC command, modify a seed or advance a fake wall clock. CLI checks preserve the old walk-demo admission and reject the new out-of-scope combinations.

Previously tested source-order/provenance fixtures are prerequisites, not rerun results for this batch. No combat, remote-combat combination, full NPC matrix, GUI, arbitrary socket-failure matrix or complete original-network equivalence is claimed here.

### Actual observations and retained first failure

The successful run used one original natural route in each mode. Both received215 then217 exactly once for28732; earlier same-frame217 count was0. Both ended at the same actual source point `(36.160004,51.74)`, accepted frame455, without modifying the clock, seed, queue or NPC resources. The enabled run recorded global main455 / normal outer455 / toggle1, source-admitted1 / source-written1, released-at-opportunity1 / released-by-barrier0, and peak reserved frames2. The unproved arrival217 stayed immediate. This live route did not leave a held prefix for its later barrier to release; the earlier pure-order barrier coverage remains separate evidence. There was no late-peer or remote-combat live matrix in this batch.

The first build passed, but its TCP run exited134 before sending the first player47 in buffer-off mode. The fixture requested one direct portal segment and did not explicitly wait for56/57 readiness. The first log did not distinguish those two API refusal gates. The fixture alone was corrected to await actual `CanClick`/writer readiness, use the original navigation planner's clear segments, and observe real native3/4 FIFO between segments. The next fresh run passed. The5 production leaves did not change during validation; the first log/save and both input locks are retained. An earlier pre-build fixture adjustment also permits a legitimate unproved same-frame217 prefix; none occurred in this actual run.
