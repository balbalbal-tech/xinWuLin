# Ordinary runtime poses — NEW fresh schema 11

This is an evaluated temporary gameplay rule, not a claim that original GS dynamic AI was reconstructed. The source `MonsterRow`, source coordinates, flags and both source-hash domains remain byte/identity immutable. Field/prototype runtime profiles do not use this partition or API.

## Save and lifetime

`CreateOrdinaryPlayerLife` / `OpenOrdinaryPlayerLife` now select only `NEW-all31-ordinary-player-life-pose-fresh-v2`, schema 11. Schema 10 saves are not migrated or imported; create a fresh character. Existing separate static/Field profiles remain explicit, separate APIs.

The existing committed aggregate contains `ordinaryPoses`: active `InstanceId`, `MapId`, `MapEpoch`, monotonically increasing per-epoch `PoseRevision`, and ordered sparse entity overrides. An override includes entity ID, generation, XYZ, heading and moving. An omitted entity resolves to the immutable source spawn and idle for its *current* health generation. The partition is null only before a first map entry (and on non-ordinary profiles).

Pose-only commits update the same StoreRevision/AggregateSha256 chain. They reuse the immutable health map payload and its content hash: no 930-target health map serialization/write on each chase tick, and no independently published pose sidecar. Quest, inventory, player life, level, world position and combat checkpoint are unchanged. The normal store publication fault latch and cold recovery apply.

Map entry/reconnect creates a new epoch and resets all runtime coordinates to source/idle, preserving HP, generation, combat instance and logical cooldown. This intentionally does **not** resume offline movement. Respawn removes old-generation overrides and increments pose revision. Monster death keeps the death coordinate but projects idle; player death projects every ordinary target idle and prevents pose updates. Player revive requires the existing new-entry transition, so it cannot reactivate old movement.

## Authority and geometry

The authenticated Host calls `CommitOrdinaryPoses(lease, journal, expectedRoot, expectedPoseRevision, updates)`. The store requires its current owner lease and active bound map journal, live player, current target generation, root CAS, pose CAS and source identity. It rejects duplicate/foreign/dead targets, nonfinite coordinates, XZ distance >12 from source, a single XZ step >0.75, vertical step >4, or vertical displacement >16 from source. A batch is bounded to 16 rows; at most 960 overrides are accepted (all current maps have <=930 candidates, so no 64-enemy whitelist is introduced).

`IServerOrdinaryMovementGeometry.AdmitsOrdinaryStep` is mandatory for changed rows. It is deliberately separate from attack geometry because the movement segment originates at the monster, not the player. There is no permissive production fallback. The aggregate rechecks context/CAS after this external call.

Ordinary `WorldCombatCore` detects its bound schema11 journal. `AttackAtRuntimePose` is required; the expected pose revision is not optional. Both Core and Store capture the current pose from the same root and independently apply range/geometry fences. The Store recaptures after attack geometry and requires the exact owner-world revision/position. A move committed between validation and damage causes rejection, not a hit against stale spawn coordinates. Normal attacks without the required pose revision are rejected. Field retains its existing independent provider contract.

## Validation

The new `tests/OrdinaryMonsterPoseStoreSmoke` exercises largest-map small-root writes, exact source immutability, stale/foreign/bounds failures, live-coordinate range and hit geometry, an interleaved move during hit validation, cold recovery, entry reset, generation/respawn, dead-player freeze, 65 moved source candidates, Field separation, pre/post-publication faults and rehashed invalid pose histories. The schema11-adjusted life smoke preserves the original death/revive/history cases.

Fresh run logs/results are kept by the recovery task; historical PASS evidence is not a substitute for these tests. These are model/store tests with explicit test geometry, not native-navigation or real-client acceptance.
