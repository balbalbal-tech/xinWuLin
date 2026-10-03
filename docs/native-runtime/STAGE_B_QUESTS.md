# Historical rebuilt quest dialogue and reward fixture

## Authority correction — 2026-10-03

**Status: `REBUILT_PENDING_GS_AUDIT`.** This checkpoint implements a new server-side state machine guided by **client display data** exported from `worlddb.bin`. It does not establish recovery of the original GS quest system. The user's current requirement is “不要依赖worlddb.bin”; that restriction also covers its derived JSON/CSV as server authority. This document is a historical implementation/test record, not approval to continue or deploy that dependency.

GS configuration, scripts and verified reachable host code must establish the actual quest entry, task variables, event transitions, acceptance/delivery conditions, rewards and persistence. None of those equivalences has been demonstrated for these three client IDs. Matching an ID, NPC name or quest name across versions is insufficient. See [dependency inventory](WORLDDB_DEPENDENCY_AUDIT.md).

The correction changes documentation only. It does not delete saved state, change rewards or claim that a replacement GS implementation exists. `QuestState` has not gained an audit-status field in this correction; its existing field names and the old `unity-source` mode label must not be read as proof of GS provenance.

Stage A was backed up as `23dc3215faa74e2fb9390c1d20f2fe6da19b8139` before this historical slice. No original GS binary or Lua was executed.

## Historical fixture behavior and explicit gaps

| Client quest ID | Client display identity and condition | Rebuilt fixture behavior |
|---|---|---|
|1201 不平静的江湖|Publisher spawn13154 少林方丈玄慈; verifier spawn13420 少林俗家首座玄悲; TalkNPC prototype1002×1; Exp cheque70|Accept near the client-listed publisher, show client dialogue, finish with a NEW one-use server token near prototype1002, then claim at the client-listed verifier|
|1202 血战天阴教|Publisher/verifier13420; prerequisite1201; kill prototype1087×3; Exp cheque200|May accept after1201; explicit `native_combat_host_unavailable`; no fabricated kills, no client-supplied counts, no reward while blocked|
|1203 大破辽援|Publisher13420, verifier13548; prerequisite1202; condition8,target2×1; Exp cheque650|Client condition and reward metadata remain visible; acceptance and completion blocked by `native_condition_8_unresolved`|

`Assets/Scripts/Assembly-CSharp/Character/CreatureController.cs:262–325` contains a **commented-out, unported** `ExecuteQuest` fragment. Within that inert fragment, `DialogueForm.StartQuestDialogue` would invoke `SendQuestDialogueFinished` from its completion callback. This is evidence of client presentation intent, not a running GS entry or proof of server completion semantics. The fixture follows that intent by advancing only after dialogue completion and adds a short-lived single-use token bound to player session, quest and NPC. Both the state-machine interpretation and transport token are reconstruction choices.

Client dialogue group1201100 contains four introduction lines; group1201200 contains the completion line. All client dialogue IDs, group IDs and Chinese text including original color codes/placeholders are transmitted unchanged. Presentation may resolve NpcName/PlayerName but must not invent new quest conditions.

Career1 follows the client `PlayerCareer` enum and worlddb role1011.genreId. The client quest career field2 is interpreted by borrowing the client item career-bit convention (`Character/Item.cs:IsPassUseLimit`, `Core/Utils.cs:BIT_ISSET`): bit1 permits career1. This is a fixture interpretation for the enabled role, not a verified GS quest-career check. The missing general QuestLog implementation and the GS mapping remain unresolved.

## Rewards and atomicity

These three client records have empty reward script IDs and no reward items. The fixture awards their displayed Exp cheque values. These values are not independently verified GS rewards, and no GS reward script is interpreted. Any nonempty unsupported reward/requirement script or unsupported cheque form fails closed. Quest1201 grants exactly70 to the separate durable `NativeExperience` balance. It neither runs the demo `Level×30` curve nor generates gold/items. The original player-level threshold semantics remain unresolved; the preserved `levelInfo.Exp` table alone is not treated as a proven host-level-up algorithm.

The claimed marker and cheque balance are written together in the existing atomic save. On filesystem write failure the in-memory balance and quest state roll back. Permissions are applied to the temporary save before atomic replacement, so a chmod failure cannot occur after the commit. A temporary periodic-save failure leaves the native TCP host running, logs an explicit storage warning, and retries later; commands still report failed durability instead of acknowledging an unsaved reward. A failed claim can be retried with a fresh request ID after storage is repaired. Integer overflow is checked before any mutation. Repeated claims, replayed requests, relogin and restart cannot award the same quest twice.

The unsent dialogue token is ephemeral. Logout/relogin or another NPC interaction invalidates it. A client must reopen the client dialogue before attempting completion again; accepted/progress/claimed quest state remains durable. Tokens expire after120seconds and successful completion consumes them. Completing a talk does not itself claim the reward.

## Protocol additions

- `QuestRequest.NpcId`, `DialogueToken`; `QuestId="1201"` etc.; actions `accept`, `talk`, `claim`
- `QuestState.NativeQuestId`, publisher/verifier IDs and names, `Status`, `BlockedReason`, `CanAccept`, `CanClaim`, `Conditions`
- `NativeQuestConditionState.Type`, `TargetIds`, `Required`, `Progress`, `Supported`
- `NpcDialogue.Quests`, `Lines`, `TalkQuestId`, `DialogueToken`
- `NativeDialogueLine.Id`, `GroupId`, `Text`

Quest records retain structural value equality (including native condition target arrays), so existing restart/archive comparisons still validate actual values instead of comparing list identities. Native TCP round-trip tests also check the equal-hash contract.

The usual reconstruction opcodes are unchanged. No client kill-count or arbitrary quest-progress API exists. Native condition2 remains unsupported by the Stage B-only fixture even though its target/count metadata is decoded. Stage C later added server-applied killing impacts for this fixture; see its separate record. Neither stage establishes GS task-variable or kill-event equivalence. This Stage B checkpoint supplies no client-progress bypass.

## Historical verification (before the authority correction)

- Native TCP suite: **5/5 scenarios,738 assertions passed**
- Coverage includes all Stage A population/role/item checks, source dialogue groups and exact text, quest prerequisites, wrong publisher/verifier/target/range, forged/cross-player/relogin/consumed tokens, click-without-completion, duplicate request and duplicate claim, client-record Exp70, no demo XP/level/gold/loot, blocked1202/1203, restart persistence, actual filesystem failure rollback and checked-long overflow rollback
- The filesystem-failure case creates a directory at the temporary save path; it never injects a gameplay result
- The overflow case modifies only the saved cheque balance while the server is stopped, after completing the fixture talk through real TCP; it does not fake a quest or kill response
- Existing demo fast suite: **29/29 scenarios,2,409 assertions passed**. `tests/ProtocolServerTests` assertions remain unchanged. Its fast suite is rerun after the new shared fields and atomic-save adjustment; the slow real-clock timeout scenario is separately excluded by the existing `--skip-timeouts` switch
- No client native quest presentation or combat visual acceptance is claimed by these server tests

Historical reproduction commands only; no suite was rerun for this documentation correction, and no new worlddb-driven work is authorized by these commands.

```
dotnet run --project tests/NativeRuntime -- "$PWD"
dotnet run --project tests/ProtocolServerTests -- --skip-timeouts
```
