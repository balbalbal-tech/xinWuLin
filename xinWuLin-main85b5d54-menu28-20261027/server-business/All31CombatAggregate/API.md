# All31 fresh aggregate interface (candidate, not Host wired)

Project `store/All31CombatAggregate.csproj`, assembly `All31CombatAggregate`, namespace `XinWuLin.All31Combat.Persistence`. Coexists with old1202 and1203 assemblies; no import/migration or edits to those stores.

`FreshCombatQuestStore.Create/Open(directory, pinned1201Policy, ... All31Registry ...)` uses the same reviewed Linux durability backend, fresh profile `NEW-all31-content-addressed-combat-quest1201-1203-fresh-v1`, schema4. It persists the existing1201 model/inventory,1202 progress/reward and1203 guide/reward in ONE aggregate with all map partitions. No second XP setter or XP file.

## Entry and authenticated ownership

1. `Read()` → immutable `CombatQuestSnapshot`: Position,ConnectionGeneration,Maps and current active Combat; existing quest ledgers and read-only TotalExperience.
2. `BindAuthenticatedOwner(characterId)` → opaque `AggregateLease`. Rebinding retires prior lease/journal/quest capabilities.
3. After authentication/reconnection, choose a server connection generation strictly greater than saved ConnectionGeneration. For subsequent travel on that lease, retain the same connection generation.
4. Build server-owned `Func<TrustedCombatContext>` returning character,connection generation,full QuestWorldPosition(XYZ/map/epoch/world revision),alive. Entry's epoch and world revision must both strictly exceed current aggregate values. Callback never reads untrusted packet coordinates.
5. `PrepareMapEntry(lease, expected, context, geometry)` returns opaque `MapJournal : ICombatJournalRecovery`. It does not write, initialize, heal or retire the outgoing partition yet.
6. If `expected.Maps` lacks the target map, call pinned All31 core `CreateFresh` with its verified source roster and this journal. Otherwise call `RestoreCommitted` with this journal. Never choose CreateFresh because the map is dead or its candidate list is empty.
7. The first journal Commit validates Genesis/Resume and commits target partition, active world,connection fence,latest receipt and quest ledger in ONE CAS. Only after durable acknowledgment is the new core usable; old journal is retired. Failure leaves old or new complete aggregate, never half-travel.
8. Bind core's owner and supply exact accepted world pose before attack. All Host calls including Core.Tick/Attack/RefreshOwnerPose,world updates and trusted callbacks MUST share one serialized Host gate, ordered Host→Core→Store. No independent Tick loop or inverse locking.

## Movement/attacks

`UpdateWorld(lease, expected, position)` performs same-map/same-epoch CAS only. Equal command revision with a changed pose is permitted for authoritative interpolation; whole pose is still compared. Use matching core RefreshOwnerPose or UpdateOwner. `MapJournal.Commit` independently checks exact current context/alive/connection/map,hashes,before CAS,source identities/order,range,authoritative geometry,damage/cooldown,zero crossing,source-gated exact due-set respawn and immutable Resume. Geometry callbacks are rechecked for context/CAS changes before publication.

A stale map journal cannot write even after returning to that map. Resume requires strictly newer epoch and unchanged instance,HP,generation,logical floor. Every map's last full CombatMutation is persisted, including empty maps.9 source read-only entities never appear in HP arrays; their identity/flags remain bound through the full registry and per-map source subset hash.11 source Respawn=false targets cannot advance generation.

## Clock policy and budgets

Explicit NEW conservative pause: each map uses its last COMMITTED ObservedAt as logical floor plus fresh monotonic elapsed on restoration. Inactive/offline time earns zero progress; uncommitted elapsed before leaving may also be lost. No wall-clock catch-up or implicit heals. This is not a claim about original GS time semantics.

31 map partitions,4096 core mutations per map,131072 aggregate commits (including movement/quests),24MiB per aggregate,512MiB total append-only save directory. Reject budget exhaustion; no pruning/reset/rolling identities. Full source identities are validated, not omitted for space. Each full latest map mutation is an immutable content-addressed `map-<SHA>.json` payload; the small aggregate manifest contains all map hashes,world/connection/inventory/quest/death/reward state. One immutable manifest plus one atomic commit publication controls visibility. Movement reuses unchanged map payloads; payloads written before a failed commit are unreferenced orphans, never independently authoritative. LastCombatMutation and active Combat are derived from the committed active map hash, not separate persisted mutable state. Recovery verifies every referenced payload byte hash and full source/life semantics.

Map1/prototype1087 deaths can advance active1202 only after real1201 completion/acceptance. Other-map deaths are uniquely consumed in the same aggregate but do not credit1202.1201→70,1202→200 and1203→650 remain existing NEW fixed rewards; total is derived920. No XP awarded on combat death itself.

## Failure/recovery

I/O uncertainty latches store; MapJournal returns OutcomeUnknown, core emits no success/death receipt. Reopen validates marker/source policy,commit chain,latest complete aggregate,all31 source partitions,source flags,instance/epoch uniqueness,complete transaction/death ledgers and quest receipts. A recovered dead target does not emit a historical kill event. Retired network capabilities cannot survive reopening.

Windows execution and engine integration are NOT_RUN. The next Host must independently exercise31-map pagination/travel/real contact and old profile coexistence.
