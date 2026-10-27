# NEW combined combat / quest aggregate

This fresh-only store is a server component, not an installed endpoint or proof of Godot/Windows play. It does not edit, import or migrate any original, ordinary, Blade, configured-world or frozen1201 save.

One append-only CAS aggregate owns:
- Current character/world position/inventory and the actual frozen1201 model snapshot, including its existing70XP contribution.
- The full source-bound210-monster combat snapshot and latest committed mutation/logical timestamp.
- Quest1202 activation, all unique server death consumptions and bounded three-kill progress.
- An immutable one-time1202 submission receipt contributing200XP. `TotalExperience` is read-only derived from the two committed authorities, never another writable XP field.70+200=270 after successful submission.

`Quest1201View(lease)` adapts the same aggregate to the existing1201 authority interface. No second save is created. Storage unit fixtures use checked model proposals; independent authority/Host/engine evidence must separately establish page/capability and real mouse interaction.

## Source and NEW differences

`config/quest1202-source-and-new-policy.json` retains the complete original1202 row and its canonical JSON SHA. Source prerequisite1201, publisher/verifier13420, KillNPC prototype1087×3, Exp200, and absence of extra reward items/scripts are verified by `audit_source.py`. The chance0→fixed reward, zero-sentinel/bitmask interpretation,4096-key structural inventory bound, unique per-life kills and30-second submission capability are explicitly NEW choices, not recovered GS probability/bag/server semantics. Cancellation/repeat and source cancelCost10 are not implemented.

The exact frozen registry separates binary serialized spawn-row hashes from canonical decoded JSON row hashes. Same-number Portal201/prototype1087 is never a monster. The store independently validates fixed core damage/range/cooldown, source identity, life generation/revision, zero-HP death and exact due respawn set. It does not replace Host authentication, source-NPC capabilities, actual navigation geometry or attacker alive checks.

## Transaction contract

Host lock order is session gate → combat core → aggregate. All calls are synchronous under that owner; do not run an independently scheduled core Tick with reverse lock order. A journal passes only server-generated proposals and current trusted fences, not client HP/kill/validated booleans. Rejection leaves bytes unchanged. Any ambiguous write faults the store, stops success acknowledgement and requires dispose/reopen/read; never automatically retry damage or reward.

`CommitCombat` publishes HP, death consumption and quest progress together. A death is credited only after actual1202 acceptance and actual1201 completion; pre-accept deaths cannot become retroactive. Unique transaction/death IDs prevent duplication. `CommitResume` atomically changes trusted world epoch/revision and combat epoch without healing, resetting generations or advancing logical time. The latest complete mutation and timestamp are persisted for core Restore; offline time is not credited. New Genesis cannot overwrite recovered combat.

Submission is `PrepareQuest1202Submit` → server-held opaque authorization → `SubmitQuest1202`. The Host maps its random one-use wire capability to that object. Object identity, owner lease,30-second monotonic expiry, exact aggregate/world/source contact, Ready/count3 and inventory bound are checked again. Close/Cancel retires authorization; new issue/rebind/world or combat commit retires the old one. Completed state and200XP receipt publish in the same CAS; recovery returns either Ready/70 or Completed/270, never a split state. Future uncredited kills do not remove Completed or change its reward.

## Persistence and limits

Profile,1201 policy,1202 source row, evaluated combat policy and registry hashes are pinned in the marker. Immutable snapshot + contiguous commit publication uses the already reviewed durability helper. Linux uses file and directory fsync; Windows is restricted to local fixed NTFS and process-crash semantics only. Windows native execution and physical power-loss tests remain NOT_RUN. Trusted parent directories are required; this is not a new ACL/security guarantee.

Maximum4096 committed aggregates includes world movement, combat, resume and quests. Exhaustion rejects writes, no pruning/reset/migration. Maximum24MiB aggregate. Pending/orphan bytes are retained but never promoted on recovery. Tokens, owner leases and authorization objects are not serialized or included in delivery.

## Build and test

Production root recommendation: `server-business/WorldCombatQuestAggregate`, with sibling `Quest1201` and `NewWorldCombatCore` (restorev2). Project properties `Quest1201StoreProjectPath` and `CombatCoreProjectPath` may explicitly point to the exact pinned dependencies. Development fallback paths refer to this isolated workspace only.

Run `python audit_source.py`. Build `tests/AggregateTests.csproj` offline with the local NuGet.Config. Execute its DLL with three arguments: exact1201 policy JSON, exact monster registry JSON, and a new isolated test fixture directory. Test fixtures/saves/build outputs are deliberately excluded from the delivery manifest.
