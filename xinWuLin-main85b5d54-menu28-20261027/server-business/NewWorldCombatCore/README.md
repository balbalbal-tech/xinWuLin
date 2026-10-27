# NEW map 1 / monster 1087 combat core: explicit restore revision

This package implements a runnable isolated server-side core, not an installed combat endpoint. No frozen quest1201 files, ordinary/Blade save, original APK/GS/Lua, Git branch or engine process is modified. There is no XP or quest-progress writer here.

## Exact identity and hash domains

`VerifiedMonsterRegistry.Load` accepts only the pinned `config/monster1087-registry.v1.json` bytes (SHA256 `9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073`). It contains exactly210 original creature_spawn monsters, prototype1087, map1. The runtime roster supplied by the trusted Host must match every registered identity, coordinate, alive flag and initial generation1.

- `BinarySpawnRowSha256`: SHA256 of the original serialized binary creature_spawn row slice. This equals the runtime population `Entity.SourceRecordSha256`. It is **not** a combined/projected-entity hash.
- `CanonicalDecodedSpawnSha256`: SHA256 of canonical decoded sourceFields JSON from the source preparation packet. It is a different domain and cannot replace the binary row hash.
- A staticobject_spawn Portal201 on map3 also uses prototype1087. It is not registered and cannot be attacked or credited. NPC IDs, display mesh, model4000 or the temporary 无赖 model are never sufficient identity.

Original source pins remain worlddb53a80b38…c4bb7 and jian2Code28a9d045…c4f6d8. No original combat formula or AI is inferred from charForce1087/aiScript448.

## Explicit temporary NEW rules

Policy: `NEW-world-map1-monster1087-fixed-combat-v1`.

-100 maximum HP,25 damage per accepted basic attack,750ms cooldown.
-1.5 world-unit XZ range, inclusive; the required server geometry adapter must additionally admit the full segment using actual navigation authority. There is no default permissive geometry adapter in production code.
-30,000ms respawn after actual committed death, only for source `Respawn=true`. New generation and target revision are committed atomically.
-No AI, retaliation, attack animation, skill, weapon, mana, hit chance, armor, loot, level-up or original balance claim. This is an explicitly NEW no-cost basic test attack; a later richer rule must have a new version.
-4096 mutation budget, including damage and respawn; exhaustion refuses writes. Genesis is revision0. No pruning, migration or unlimited-save claim.
-`CreateFresh` remains new-instance-only. `RestoreCommitted` reads only an authenticated Host-owned `ICombatJournalRecovery`, validates its complete current committed mutation, and publishes an explicit Resume CAS before exposing the restored core. It never overwrites a reopened store with Genesis.

## Authority API

1. The Host obtains source roster data from its verified population/catalog and calls `CreateFresh` with a truly authenticated stable character ID, map epoch, journal and geometry adapters. Genesis itself requires journal acknowledgement. This is a server API, not deserializable client input.
2. Only after authentication call `BindAuthenticatedOwner`. The opaque handle is checked by object reference. Null, foreign-instance and retired handles are rejected. Rebinding the same character retires the old handle without resetting the committed attack cooldown.
3. After server movement validation, call `UpdateOwner` with strictly increasing authoritative world revision, accepted position and alive state. An attack packet may not set those values.
4. `AttackIntent` contains only request sequence, map epoch, world revision, target entity, target generation and target revision. No client HP/damage/death/trusted fields exist.
5. The core computes damage from its own state, range, clock and source identity. Geometry receives only the server-derived segment. Callback exceptions reject without HP mutation. Reentrant damage/owner changes from callbacks are rejected.
6. It builds an immutable `CombatMutation`: exact before checkpoint/revision, immutable whole after snapshot, source target, damage, killer/death ID, server-observed monotonic milliseconds and canonical mutation hash. The journal must perform a serialized atomic durable CAS, validating all fences again. Arrays are immutable; the journal cannot mutate the proposed snapshot in place.
7. Only a `Committed` acknowledgement with exact mutation hash and after checkpoint changes core HP or returns a death receipt. Rejection leaves HP/checkpoint unchanged. Exception, unknown outcome or mismatched acknowledgement latches the core faulted; no further mutation or death provenance is allowed. The caller must recover the authoritative journal, not blindly retry.

The journal interface is a **trusted server adapter contract**, not proof of real filesystem durability. The package tests use an in-memory CAS journal. A lying adapter can claim persistence; this core cannot authenticate storage it does not own. Actual aggregate/store integration and process-crash tests must establish that boundary before claiming durable combat.

## Death receipts and quests

A receipt is issued only on a committed HP-positive→zero transition. It carries instance GUID, exact source target identity, generation, killer, combat revision, mutation hash and checkpoint. Its constructor is non-public. `OwnsDeath` additionally verifies the exact object retained by this live issuing core; a matching string, serialized DTO, foreign core or disposed/faulted core cannot authenticate it.

`OwnsDeath` is an in-process provenance test, **not a consume operation**. It can return true more than once for the same valid object. A future1202 adapter must persist death-consumption ID and active-task progress in the same aggregate transaction, using the core's unique instance/entity/generation death key, and must deny replay across reconnect/restart. It must check actual1201 completion and active1202 acceptance. Kills do not grant XP; later submission at NPC13420 is a separate once-only200XP transaction. Nothing in this package turns1203 PlayExplorer2 into map2 or a kill event.

## Tests and limitations

133 focused executable tests currently cover exact registry/roster admission, swapped hash domains, null/foreign/retired handles, source role collisions, map/world/life revisions, range boundary, geometry denial/exception/reentrancy, cooldown/reconnect, genuine four-hit zero crossing, single death per life, respawn, stale life rejection, CAS rejection/unknown outcomes and immutable snapshots.

The initial run had two **test fixture** failures (wrong world revision after accepted owner movement; fixture read after Dispose), retained in `evidence/tests-initial-fixture-failures.json`. Production logic was not weakened to pass them.

Actual Host endpoint, production native geometry, production disk journal, quest1202, Windows, GPU and Godot combat acceptance are NOT_RUN here. Separate-process fixture serialization/restore is tested, but is not a filesystem crash-durability claim. Source documentation of old ordinary/Blade combat was consulted for ownership/save-pending patterns, but no GS task/character IDs or original formulas were transplanted.

```sh
dotnet build tests/WorldCombatCore.Tests.csproj --configfile NuGet.Config -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet build-artifacts/bin/WorldCombatCore.Tests/Debug/net8.0/WorldCombatCore.Tests.dll .
python verify.py
```


## Restore and monotonic-clock contract

This revision preserves the frozen18-file v1 package and its manifest SHA083336330dfb9d50686a84dc1d593399b15e6768dcf22e6b4f324af988be6a0f. The changed implementation lives only in this separate restore package.

`RestoreCommitted` does not accept a caller-provided snapshot or serialized owner/death capability. It asks the journal recovery interface for its verified current full CombatMutation. The Host owns that interface and must hold its authenticated aggregate lease. The core checks exact policy, instance/character, map/runtime map, all210 sorted source identities, hash domains, target HP/generation/revision/death-time history shape, mutation/after checkpoint hashes, logical times and mutation kind. Self-consistent hashes alone are not evidence of authority; the trusted journal must already have verified its complete persisted chain.

After validation, it writes a **Resume** CAS: same instance, character, HP, target generations/revisions, death times and attack time; only global combat revision increases and map epoch changes to the trusted current epoch (never backwards). The Host journal must atomically update its corresponding accepted world position/new epoch in that same aggregate commit. It cannot first update the world epoch and leave combat behind. An intervening commit makes the before-checkpoint CAS fail; no core or handle is exposed after rejection/unknown outcome.

The logical time floor is the last committed mutation's `ObservedAtMilliseconds`. A fresh process's monotonic elapsed time is added to that floor. **No offline wall-clock progress is credited**, and previously uncommitted idle time is conservatively lost. This may delay a respawn after restart; it cannot grant an early respawn or reset a remaining cooldown to ready. Dead targets remain dead until their remaining committed logical interval expires. The explicit maximum logical clock is315,360,000,000ms (ten365-day years); this is a NEW bound, not original timing.

A fresh population load may claim Generation1/Alive=true. It is only a source-identity presentation input, never replacement life authority on restore. The saved combat snapshot's HP/generation wins. The Host/client must reconcile actual life state from the scoped combat health snapshot before allowing attacks or presenting respawn. A disposed core's old DeathReceipt cannot authenticate in the new core, even when its durable death ID is retained for deduplication.

`UpdateOwner` still requires a higher accepted movement-command revision. New `RefreshOwnerPose` permits only the exact already-established revision, for multiple authoritative interpolation positions within that command. It is exclusively a serialized Host callback, not a network RPC. Null/foreign handles, wrong scope, nonexistent/older/newer command revision or invalid coordinates are rejected.

The test suite includes actual distinct child processes writing and reading a fake-journal fixture, checking preserved dead HP/instance, no initial respawn, full remaining wait, and exactly one next-generation respawn. The fixture is not the production aggregate store; integration/crash acceptance remains separate.
