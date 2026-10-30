# Normal Generic Kill same-root boundaries — read-only review

No production change. Read default-quest-integration frozen Store/GenericCore; server reports same inherited implementation in normal-manual-ledger stage. Do not infer that old schema11 three-kill quest1202 evidence proves a new Generic task.

## Existing durable API
`AttachGeneric` creates/restores exactly one Core per connection, then `ReconcileGenericDeaths`. `ReconcileGenericCommittedDeaths(owner, expected)` is the public explicit replay endpoint. It invalidates any prepared Generic capability and requires current lease/root/map-owner. `GenericSession.TryRead(object)` deliberately returns false: no network DTO or fake event can be offered as durable death evidence.

`LatestSequence` is current whole StoreRevision when deployment includes Kill. Accept's `AcceptedDeathFloor` must equal exact BEFORE-root revision. Every death must have `RecordedAtStoreRevision > floor`, correct killer, source target identity, and historical map instance/generation. So pre-accept deaths cannot count, including prior ordinary1202 prefixes.

MapJournal persists ConsumedDeath even when legacy1202 `Credited=false`; Generic replay must not depend on that legacy flag. `RootDeathHistory` reads the exact death root and predecessor, authenticates content addressing, damage mutation, zero crossing, owner, instance, source row and monotone attack timing. It sorts by recorded root. Both DeathId and ServerSequence must be unique. Generic state globally rejects repeated DeathId; new generation has distinct deathId and can count if task remains active. Replaying same historical event after reconnect must not count twice.

## Blocking incompatibility
`RootDeathHistory.cs` rejects `m.RuntimeHit is not null`, requires source/static target range, and calls `ValidateReceiptShape(m,false)`. Normal ordinary moving-target lethal hits always carry RuntimeHit. Merely invoking existing replay fails on genuine normal deaths. Full history is reconstructed before floor filtering, so even an unrelated pre-accept ordinary death triggers this mismatch.

Potential narrow fix, NOT implemented here: branch only validated ordinary physical profile, use existing `ValidateOrdinaryHitHistory(directory,before,after)` to bind RuntimeHit exactly to predecessor owner position/target generation/revision/pose partition; also retain ordinary receipt/core runtime-policy validation. Preserve common source/zero-crossing/durable-chain checks. Keep legacy static branch unchanged. Never remove all RuntimeHit/range checks or substitute current pose for historical pose.

## Scope/lifecycle
`RootDeath` explicitly allows historical death map/epoch different from current world, unlike ordinary `Death`; durable provenance remains mandatory. This is necessary for cross-map or reconnect catch-up, not permission to credit any old prefix. Generic `World` must be actual living current owner. Dead-first reconnect Attach is deferred; death journal remains committed while dead; legitimate revive+ACK permits RootResume and missed-death reconciliation. Same-connection map transitions retain Core and only replace current backend/view. Never force Alive=true or recreate Core per map.

`ReconcileGenericDeaths` chooses first active matching Kill quest for each globally unconsumed DeathId. It is not multi-quest fan-out. Preserve this bounded semantics or explicitly specify any later change; do not claim one death advances all matching tasks.

OutcomeUnknown must fault/retire and recover from authoritative root, not retry an assumed uncommitted callback. A committed combat death and subsequent Generic progress are two serial roots; crash between them is repaired from durable history. Exact-root capability CAS means combat invalidates old prepared interaction.

## Minimum evidence before implementation claims
1. Legitimate source1204 Career2 completion then source1205 eligibility (no fake70 or career rewrite). Confirm actual source constraints/target identities separately.
2. Pre-accept ordinary kill remains uncredited after new Accept; same unchanged old prefix cannot satisfy new task.
3. Actual normal RuntimeHit lethal crossing yields one new RootDeath and only Generic partition changes; stale pose/foreign owner/generation/instance rejected.
4. Repeat explicit replay, duplicate callback, cold reopen and reconnect preserve one credit. Missed replay after committed death is caught up exactly once.
5. Map1→other→map1 accepted task retains instance/floor. Historical death from prior epoch may catch up only with exact durable provenance; foreign event cannot.
6. Dead replay deferred and legitimate revive catches missed credit, preserving real HP/life. No test clock or HP grants in live acceptance.
7. New generation may add new credit; same generation repeated death cannot. Existing1202 legacy credit remains independent and no double XP reward.
8. Publish fresh-schema/source deployment only; no old profile relabel/migration. Test failures and source eligibility restrictions remain explicit.
