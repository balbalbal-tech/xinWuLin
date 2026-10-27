# Next persistence lane: required boundaries

This is an implementation contract, not a supplied disk store. `ICombatJournal` and `ICombatJournalRecovery` remain trusted server interfaces. Existing 1202/1203 persistence is not rewritten by this package.

## Partition and ownership

Persist the current complete `CombatMutation` for each `(authenticated characterId, MapId)` (or an explicitly versioned equivalent world-owner partition), plus active-map/world/connection fences in one aggregate. Keys and immutable map subset come from `CombatMapRegistry`, not from a client filename or supplied snapshot. A map's runtime namespace is1000000+MapId. Reject duplicate map keys, unknown maps, wrong owner and source hash/subset mismatches during recovery.

A missing map key can accept Genesis once. An existing key can never accept Genesis, including a dead/zero-target map. A new map session restores through Resume with a strictly newer map epoch. Do not reset existing health by using a different instance ID. Travel should retire the outgoing session and atomically establish the current map/world fence; old sessions must not retain write eligibility. The 31 retained map snapshots are not 31 concurrently authenticated player sessions.

## CAS and transition validation

Under the same authenticated Host/store gate, require:

1. Current trusted connection/character/world/map equals the selected map session; current world revision/pose must be the authoritative pose last delivered to the core immediately before the operation. No packet can supply trusted world context. Because movement interpolation may keep the same command revision, do not substitute revision-only equality for full pose/current-session validation.
2. Proposal before checkpoint/global revision equals the actual current map snapshot. Instance, character, policy, full registry SHA, map-subset SHA, map ID/runtime ID and entire exact target identity/order cannot change.
3. Proposal after checkpoint equals `NewCombatPolicy.Hash(After)`; proposal hash equals hash with MutationSha256 empty. IDs must obey the core's bounded lowercase-hex shape. Perform semantic validation **in addition** to hashes.
4. Genesis is all candidates at HP100/gen1/revision1, global revision0, epoch>0, last attack-1 and observed time0. Empty candidate maps are valid Genesis, not missing data. The store must independently check source membership, flags and maximum per-map count.
5. Damage increments global revision once; exactly the selected living target loses25HP and increments target revision once. LastAcceptedAttack and ObservedAt are server logical time, nondecreasing and satisfying750ms cooldown; target generation unchanged. Bind damage to the current exact source map/role/entity, owner alive, required range and authoritative geometry under the current gate. Dead transition adds the deterministic instance/entity/generation death key once; nonlethal mutation has no killer or death key. All other targets unchanged.
6. Respawn increments global revision once, keeps last accepted attack unchanged, and includes exactly the due source-respawn-true dead targets at current server logical time (>=30000ms since committed DiedAt). Each becomes HP100, generation+1, target revision+1, no DiedAt. Source false must never change to a later generation. No target or damage/killer/death metadata on the batch mutation. A no-op is not a Respawn write.
7. Resume increments global revision once and updates only MapEpoch to the actual strictly greater authenticated epoch; every target, instance and last accepted attack remains unchanged. ObservedAt equals the last committed logical floor. Resume must be durable before an owner receives writable authority.
8. A known rejection publishes neither combat nor derived quest/death state. An uncertain disk result returns OutcomeUnknown; never retry a death or emit a successful response until recovery establishes the actual persisted record. Commit acknowledgement must exactly echo mutation hash and after checkpoint.

## Logical clocks and death ledger

Each saved map has its own last committed ObservedAt. Restore uses that floor plus a fresh trusted monotonic elapsed clock; do not compare persisted process-relative timestamps with a fresh zero clock or add wall-clock/client offsets. Offline elapsed time intentionally earns no combat progress. The tested source-false nonrespawn policy survives this clock recovery.

Persist any downstream kill-credit consumption in the **same aggregate transaction** as the lethal Damage snapshot, unique by map-instance/entity/generation. Runtime `DeathReceipt` proves only issuing-core provenance, not durable consumption. Restoring dead HP never emits a historical receipt or creates a second quest event. Do not create an independent XP file. The core itself neither credits kills nor awards experience.

## Explicit limits

4096 mutations per map instance; at exhaustion reject rather than silently trimming history, resetting epoch/instance/HP or rolling a fresh save. This is a bounded NEW test policy, not unlimited MMO persistence. Raw source Monster6097 is not a claim of6097 killable entities or original GS dynamic spawn completeness; admitted HP targets are6088 across19 maps, and12 maps legitimately have empty HP arrays. All source rows remain available for ordinary read-only presentation.

Future integration acceptance must separately exercise real filesystem recovery/fault points, concurrent world/connection invalidation, complete31-map health pagination up to30pages, map return with damaged/dead/generation2 targets, source-false nonrespawn and old1202/1203 mode compatibility. Current component tests do not substitute for that acceptance.
