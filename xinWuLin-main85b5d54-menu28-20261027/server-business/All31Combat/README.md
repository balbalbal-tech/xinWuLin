# NEW all31 source-gated per-map combat core

Isolated server component; **not installed in any Host or engine profile**. Assembly `All31Combat`, namespace `XinWuLin.All31Combat`. Old map1 core, 1202/1203 stores, UI and accepted profiles are untouched. Original APK/GS/Lua are not executed.

## Exact source and admission

Dependency: frozen `new-world-all31-combat-registry-20261026`, manifest `3a18f9e39b91ae3348e1fc7e163daf8a0cf3053b10c524d8b2ebeb1aa6ee7224`; registry file SHA `a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990`.

`CombatMapRegistry.ForMap(source,mapId)` only permits the fixed 31 map IDs. It retains the full original `MonsterRow` identity: map/type/runtime namespace, spawn/entity/prototype/model, XYZ/heading, source flags/conditions, original binary row SHA and canonical-decoded SHA for both spawn and prototype. These hash domains are not interchangeable. Original model identity remains unchanged if presentation uses a 无赖 mesh.

| Classification | Entity count |
|---|---:|
| Source Monster rows | 6097 |
| Source join-combat true | 6096 |
| NEW fixed-kill candidates: join true AND undead false | 6088 |
| Source entities retained read-only, no fixed HP authority | 9 |
| Candidates with respawn true | 6077 |
| Candidates with respawn false, never auto-respawn | 11 |

The one non-joining entity is also one of the nine undead entities; do not subtract it twice. Source NPC 748, Portal 78 and NEW travel guides 31 are excluded. There are 11 maps with zero source Monsters and **12 maps with zero combat candidates** (map67 additionally contains only a non-joining undead entity). Maps168/170 have no source NPC/Monster/Portal and remain explicitly NEW point-road maps, not restored native navigation.

This is one retained source row to one stationary NEW combat target, **not the original GS dynamic spawn population**. Original AI, scripts, condition scheduling and count/quantity semantics are not reconstructed here. See the source registry package for the complete evidence and source exclusions.

## Per-map API and snapshot fences

- Create a `CombatMapRegistry` per map, then `WorldCombatCore.CreateFresh(...)` with that registry and a trusted Host roster of its candidates. `RuntimeMonsterObservation` includes the entire exact source identity plus initial generation1/alive=true. Mismatch rejects before Genesis.
- A `CombatSnapshot` explicitly records MapId, RuntimeMapId, MapEpoch, character, policy, full registry SHA, map-subset SHA, unique instance, revision and immutable target array. The subset SHA covers policy/map plus **all** source Monster identities on that map, including the read-only exclusions. Target array contains candidates only. Empty arrays are valid on zero-candidate maps.
- `BindAuthenticatedOwner` returns an opaque in-process reference. Null, foreign, retired handles fail. Bind after genuine authentication only. World movement comes from trusted `UpdateOwner`; strictly increasing world command revision is required. `RefreshOwnerPose` accepts same-command interpolated server poses without incrementing revision.
- Client `AttackIntent` consists only of RequestSequence, MapId, MapEpoch, WorldRevision, EntityId, Generation, TargetRevision. No client HP, damage, position, role, death or trust flag. Map, epoch, world revision and target life are exact fences. Entity ID alone is never sufficient.
- Dispose/retire the active map core on travel/disconnect; the Host must not continue dispatching to an inactive map instance. A new connection must obtain a new owner handle. This library is not an authentication or connection multiplexer.
- `IServerHitGeometry` remains a mandatory trusted adapter over actual map collision/navigation. It receives server-derived map/epoch and owner-target XZ. There is no permissive production implementation. Native versus explicitly NEW point-road geometry is a Host policy decision, never fabricated here.

## Explicit NEW temporary rules

Policy `NEW-all31-source-gated-fixed-combat-v1`: stationary targets, HP100, basic damage25, 750ms owner-per-map cooldown, inclusive XZ range1.5. Source `respawn=true` targets resurrect once at >=30000 committed logical milliseconds after death; false targets never auto-respawn. No source immortal/noncombat flag is overwritten. No AI, retaliation, skill/mana, armor, original HP/damage, original drop or experience claim.

The cooldown is **per persisted map core**, not a global cross-map cooldown. A future Host choosing a global cooldown must persist it separately in the same aggregate or introduce a versioned policy; do not imply this core already enforces one.

Mutation budget is 4096 per map instance, including Resume/Damage/Respawn; exhausted maps refuse mutation and must not be silently reset. Logical time is bounded to 315360000000ms. Largest map36 has930 candidates and a source-supported30-page health budget at32 rows/page. Registry budgets are caps, not a health-wire implementation. No health protocol, endpoint or AI is supplied.

## Required trusted persistence contract

`ICombatJournal.Commit(CombatMutation)` must implement actual durable compare-and-swap of full snapshot and any downstream death consumption ledger in one transaction. Validate current owner/map/session, exact before checkpoint/revision/instance and immutable source subset, mutation hash/after checkpoint, correct pure damage/respawn/resume transition, authoritative server time and world/geometry scope under one serialized Host/store boundary. **An interface acknowledgement alone is not proof of disk durability.**

Use a separate map key `(authenticated character, mapId)` or an equivalent explicit world-owner partition; never replace the current map's saved state with another map's Genesis. A multi-player shared-world design would require additional ownership/concurrency rules; this core preserves the existing single-authenticated-owner model and does not claim shared MMO mobs.

`CreateFresh` is only for an absent map snapshot. Reopening must call `RestoreCommitted(registry,character,newEpoch,recoveredJournal,geometry,clock)` which obtains the complete last committed mutation from `ICombatJournalRecovery.ReadCurrent()`. Caller-supplied client snapshots are forbidden. The core validates full source/flags/order, both registry fences, HP/history/death/time/receipt shape, then commits a Resume CAS before exposure.

**NEW tightening versus old core:** restore requires `newEpoch > saved MapEpoch`, not equality. Re-entry/authentication must produce a real new epoch. Resume changes only epoch and global revision; it preserves map, instance, targets, cooldown and source identity. Logical time resumes at the last committed ObservedAt plus a fresh server monotonic elapsed clock. Offline time gives no progress, no early respawn, no timer reset. Dead/gen2 source life from disk overrides any fresh presentation roster; the Host must project it to clients rather than resetting life.

Only exact Committed hash/checkpoint acknowledgement advances core state or returns `DeathReceipt`. Rejected CAS leaves HP unchanged. Unknown, exception or mismatched acknowledgement faults the core; do not blindly retry, recover the journal. Receipt constructor is inaccessible to clients and `OwnsDeath` uses reference identity. It is a provenance check, **not durable consumption**; restoring never re-creates old receipt objects. A downstream quest consumer must atomically consume the instance/entity/generation death key with quest progress. No XP writer exists here.

## Build and evidence

```
dotnet build tests/Tests.csproj --configfile NuGet.Config -m:1 --disable-build-servers -p:UseSharedCompilation=false
dotnet tests/bin/Debug/net8.0/Tests.dll ../new-world-all31-combat-registry-20261026/config/registry.v1.json
```

Production layout supports `server-business/All31Combat/core/All31Combat.csproj` plus `server-business/All31MonsterRegistry/src/All31Registry.csproj`, or set `All31RegistryProjectPath` explicitly. They are distinct assemblies from the old combat core.

Evidence includes31-map creation/recovery, zero candidates, all9 read-only source rows, all11 false-respawn rows before/after recovery, exact source flags/hashes, wrong map/epoch/owner, death once, cooldown, geometry rejection/exception/reentrancy, rehashed invalid snapshots, fabricated false respawn, Resume errors and lethal uncertain-commit no-receipt. Separate-process serialized fixture restore verifies process-clock restart but is **not a real production disk journal or crash-safety test**. Production Host, actual collision geometry, disk aggregate, health replication and engine remain NOT_RUN for this package.

Final own results: **109 cases / 715 assertions PASS**, zero warnings/errors; production-layout rebuild repeats715. Separate-process restore7 checks and old/new-assembly coexistence3 checks PASS. Independent reviewer reports **40 cases / 293 assertions PASS** plus complete original WorldDB6097-row source/hash reconciliation; copied result JSON is under `evidence/independent-*`, executable review lives in `new-world-all31-combat-independent-review-20261026`. The review's first zero-candidate-map count fixture was corrected from11 to12; no production change was needed. None of these controlled-journal tests claim disk/Host/engine acceptance.
