# Quest 1201 UI lifecycle and launch delivery review

## Verified change

TaskForm capability history and DialogueForm delivery history were bounded at 256 entries but survived a client reconnect. Their errors instructed the user to reconnect, which could not recover the same persistent UI objects. The two models and views now expose ResetSession. The host integrator calls it only after a successfully validated new authenticated JoinResult, after invalidating old pending requests. The coordinator request sequence remains monotonic; ordinary close, redraw, timeout and failed requests do not clear replay history.

778 independent pure-model checks cover full history exhaustion, ordinary close retaining rejection, new-session reset, stale unsolicited responses, old request mismatch, and repeat clicks. The original TaskForm 60 checks and DialogueForm 89 checks are rerun against the changed model source. These are pure C# checks, not an actual Godot/Windows UI run.

27 static checks cover request correlation, scope invalidation, late readonly responses, cancellation tombstones, persisted receipt pairing, authenticated reset wiring, and launcher arguments. The coordinator itself is reviewed source, not executed by these tests. Root owns actual engine acceptance.

## Existing launcher opt-in

The existing scripts/Start-ConfiguredWorld.ps1 retains its default 31-map readonly profile and the NativeOnly 29-map option. Existing BAT/menu26 entry is unchanged. Add -Quest1201 explicitly to both server and client invocations to select the isolated NEW-worlddb-quest1201-execution-v1 mode and pinned policy. It defaults to runtime/new-world-quest1201-fresh-v1-save and quest1201.access-token. Combining -Quest1201 with -NativeOnly is rejected before file access. No old save is imported, deleted, migrated or reset. An explicitly supplied invalid/old save path is refused by the backend.

Examples from repository root in Windows PowerShell:

```powershell
powershell -File .\scripts\Start-ConfiguredWorld.ps1 -Target Server -Quest1201
powershell -File .\scripts\Start-ConfiguredWorld.ps1 -Target Client -Quest1201
```

This is opt-in delivery only, not a claim that root engine acceptance has passed. Windows PowerShell execution is NOT_RUN. Windows storage accepts only local fixed NTFS under its process-crash contract; power-loss durability is not claimed. The source UI is retained, the explicit NEW condition-confirmation control remains NEW, and original missing QUEST_DESC and old F4 instructions are not fabricated or reinterpreted. Other source quests and source functions remain readonly.

## Review boundary

Current server pairs snapshots with the latest persisted receipt and keeps the delivery cancellation tombstone after an invalid Ack. Current coordinator checks request, target, source, connection and quest fences; wrong or late responses do not reopen canceled panels. CommitOutcomeUnknown never turns into an automatic retry or a local reward. Actual mouse input and restart proof are delivered by the root QA lane, separately.

## Temporary persistence capacity

Quest mode uses an append-only save with MaximumCommitCount = 4096. World position saves consume the same budget as quest commits. Exhaustion denies further writes; there is no automatic pruning, rollover or migration. This is a bounded temporary test profile, not an unlimited normal character save. Only quest 1201 source condition and reward execution are enabled; all other tasks remain readonly.

The C# regression projects support both this review overlay and published repository paths. check_delivery.py is a workspace reconstruction check; its recorded hashes are the portable review result. It needs the named integration overlay directories and is not advertised as a standalone repository test.
