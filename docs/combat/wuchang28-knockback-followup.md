# Wuchang 28 target knockback follow-up (2026-11-17)

## Verified source and current runtime

- `WuchangRootFactor` pins GS skill 28 / level 1's `damage_knockback,...,1,...` row, but its own parser comment explicitly excludes knockback dispatch and target mutation. The recovered row does not identify units, direction, timing, or target movement semantics.
- `BusinessServer.CommitAndPublishBladeRootImpact` commits each durable impact receipt before it applies the target health update and publishes hurt/observer messages. The explicit Wuchang profile now records a separate operation against the actual final 28→1910 receipt pair.
- Map 8's projected NPC runtime has a real navigation movement path behind `TryQueueRootEnemyChase`, guarded by target creation identity and runtime revision. The explicit profile arbitrates this queue against the root-enemy chase/return-home scheduler, persists the expected queue token and destination, and only marks completion after the queue is idle at that exact endpoint.
- The operation journal binds the cast, hit receipts, target UID/map/session epoch/creation/revision, and captured caster/target positions. A crash before a terminal state changes the operation to `abandoned` during cold recovery; it never replays movement. Existing target health, identity, revision, navigation, and profile checks remain in force.

## Explicit NEW runtime profile

`MobileWuchangKnockbackProfileContract` adds a fresh-world-only, explicit-startup profile at world schema 65. It remains off by default and is mutually exclusive with the existing combat profiles. Its clearly temporary `NEW` rule moves map 8 target 28732 by 0.5 m directly away from the caster, after a positive, nonlethal skill-28 primary hit and a positive, nonlethal child-skill-1910 hit in the same committed cast. The recovered GS row only confirms `damage_knockback` with `Z=1`; it does not confirm the distance, direction, eligibility, timing, or dispatch used by this temporary rule.

The current-source `MobileWuchangKnockbackHostTcp` fixture passed **157 checks** on 2026-11-17. It started a real BusinessHost and TCP client, exercised map transfer and the actual 28→1910 receipt path, observed two completed target movements (plus further surviving hits), rejected a lethal final hit, and checked duplicate/stale receipts, target respawn, four source-configured 540-frame respawns, save/reopen, and no cold replay. It also checks that old profile combinations remain rejected. The fixture proves the server queue moved the NPC to the persisted endpoint; it does not run Godot's animation or establish in-game visual acceptance.

## Remaining differences and boundary

This is an isolated, opt-in NEW gameplay profile, not proof of original GS knockback semantics and not a default-user feature. It reuses the existing NPC navigation queue with durable single-use operation state; an interrupted nonterminal operation is abandoned rather than resumed. The Host/TCP result does not prove Godot animation timing, rendered displacement, or user game acceptance. Keep the default disabled until the user performs that in-game acceptance and original movement semantics are independently established.
