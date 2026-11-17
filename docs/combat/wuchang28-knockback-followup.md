# Wuchang 28 target knockback follow-up (2026-11-17)

## Verified source and current runtime

- `WuchangRootFactor` pins GS skill 28 / level 1's `damage_knockback,...,1,...` row, but its own parser comment explicitly excludes knockback dispatch and target mutation. The recovered row does not identify units, direction, timing, or target movement semantics.
- `BusinessServer.CommitAndPublishBladeRootImpact` commits the durable impact receipt, then applies the target health update and publishes hurt/observer messages. It currently has no target-pose receipt or displacement commit.
- Map 8's projected NPC runtime has a real navigation movement path behind `TryQueueRootEnemyChase`, guarded by target creation identity and runtime revision. Movement publication only goes to peers that negotiated the enemy-chase capability, and the root-enemy engagement/return-home scheduler may own or cancel that path.
- Map 8 NPC poses are runtime source-point projections. The persistent combat receipt stores impact and chase evidence, while the configured target is reconstructed from its spawn template; there is no durable current NPC pose or knockback operation journal.

## Safe foundation added

`MobileWuchangKnockbackProposal` introduces a pure proposal gate with an explicitly temporary `NEW` rule: a nonlethal primary Wuchang 28 impact pushes target UID 28732 0.5 m directly away from the caster. It rejects other map/target/skill/ordinal combinations, uncommitted, cancelled, lethal, zero-damage, moving, stale-generation/session/revision, non-finite, out-of-map, and blocked-segment proposals. A proposal can only be consumed against its exact captured target pose. It does not mutate runtime state or claim durable replay protection.

The pure proposal harness covers 24 assertions. The complete BusinessHost project compiles with the new policy included. These checks validate the proposal gate only; they do not validate an actual Host/TCP knockback or client movement.

## Remaining integration boundary

Do not call the chase queue as a knockback substitute yet. A production move needs a durable operation/pose journal coordinated with the impact receipt, a single-use server movement commit that shares map/navigation and target-generation proofs, and lifecycle arbitration with the existing chase/return-home scheduler. Otherwise a saved hit could be missing its move after a crash, or a movement could outlive its impact receipt. This foundation intentionally leaves the feature inactive until those contracts exist; it does not change the default gameplay or existing safety gates.
