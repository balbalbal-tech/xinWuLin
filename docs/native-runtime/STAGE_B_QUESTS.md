# Native quest dialogue and reward checkpoint

Stage A was backed up as `23dc3215faa74e2fb9390c1d20f2fe6da19b8139` before these changes. This slice adds the three exported original quests to the strict native TCP host; no original GS binary or Lua was executed.

## Recovered behavior and explicit gaps

| Quest | Original identity and condition | Runtime behavior |
|---|---|---|
|1201 不平静的江湖|Publisher spawn13154 少林方丈玄慈; verifier spawn13420 少林俗家首座玄悲; TalkNPC prototype1002×1; Exp cheque70|Accept near original publisher, show original dialogue, finish with one-use server token near prototype1002, then claim at original verifier|
|1202 血战天阴教|Publisher/verifier13420; prerequisite1201; kill prototype1087×3; Exp cheque200|May accept after1201; explicit `native_combat_host_unavailable`; no fabricated kills, no client-supplied counts, no reward while blocked|
|1203 大破辽援|Publisher13420, verifier13548; prerequisite1202; condition8,target2×1; Exp cheque650|Original condition and reward metadata remain visible; acceptance and completion blocked by `native_condition_8_unresolved`|

The original source shows TalkNPC dialogue completion in `Assets/Scripts/Assembly-CSharp/Character/CreatureController.cs:269–322`: `DialogueForm.StartQuestDialogue` calls `SendQuestDialogueFinished` only from its completion callback. The port therefore does **not** advance a quest on the initial NPC click. The authoritative reconstruction adds a short-lived single-use token bound to player session, quest and original NPC to validate that callback. This is a new transport guard, not a recovered legacy token protocol.

Original group1201100 contains four introduction lines; group1201200 contains the completion line. All source dialogue IDs, group IDs and Chinese text including original color codes/placeholders are transmitted unchanged. Presentation may resolve NpcName/PlayerName but must not invent new quest conditions.

Career1 follows the source `PlayerCareer` enum and role1011.genreId. The quest career field2 is interpreted using the source career-bit convention (`Character/Item.cs:IsPassUseLimit`, `Core/Utils.cs:BIT_ISSET`): bit1 permits career1. This is the narrow integration used for the only enabled role; the absent general QuestLog implementation is not claimed recovered.

## Rewards and atomicity

These three original records have empty reward script IDs and no reward items. The implemented award is the exact deterministic source Exp cheque, not an interpreted Lua reward script. Any nonempty unsupported reward/requirement script or unsupported cheque form fails closed. Quest1201 grants exactly70 to the separate durable `NativeExperience` balance. It neither runs the demo `Level×30` curve nor generates gold/items. The original player-level threshold semantics remain unresolved; the preserved `levelInfo.Exp` table alone is not treated as a proven host-level-up algorithm.

The claimed marker and cheque balance are written together in the existing atomic save. On filesystem write failure the in-memory balance and quest state roll back. Permissions are applied to the temporary save before atomic replacement, so a chmod failure cannot occur after the commit. A temporary periodic-save failure leaves the native TCP host running, logs an explicit storage warning, and retries later; commands still report failed durability instead of acknowledging an unsaved reward. A failed claim can be retried with a fresh request ID after storage is repaired. Integer overflow is checked before any mutation. Repeated claims, replayed requests, relogin and restart cannot award the same quest twice.

The unsent dialogue token is ephemeral. Logout/relogin or another NPC interaction invalidates it. A client must reopen the original dialogue before attempting completion again; accepted/progress/claimed quest state remains durable. Tokens expire after120seconds and successful completion consumes them. Completing a talk does not itself claim the reward.

## Protocol additions

- `QuestRequest.NpcId`, `DialogueToken`; `QuestId="1201"` etc.; actions `accept`, `talk`, `claim`
- `QuestState.NativeQuestId`, publisher/verifier IDs and names, `Status`, `BlockedReason`, `CanAccept`, `CanClaim`, `Conditions`
- `NativeQuestConditionState.Type`, `TargetIds`, `Required`, `Progress`, `Supported`
- `NpcDialogue.Quests`, `Lines`, `TalkQuestId`, `DialogueToken`
- `NativeDialogueLine.Id`, `GroupId`, `Text`

Quest records retain structural value equality (including native condition target arrays), so existing restart/archive comparisons still validate actual values instead of comparing list identities. Native TCP round-trip tests also check the equal-hash contract.

The usual reconstruction opcodes are unchanged. No client kill-count or arbitrary quest-progress API exists. Native condition2 remains unsupported by this host even though its target/count metadata is decoded. A later authoritative combat integration must identify actual dead monster prototype1087 and perform server-side progress, with independent validation; this checkpoint deliberately supplies no bypass.

## Fresh verification

- Native TCP suite: **5/5 scenarios,738 assertions passed**
- Coverage includes all Stage A population/role/item checks, source dialogue groups and exact text, quest prerequisites, wrong publisher/verifier/target/range, forged/cross-player/relogin/consumed tokens, click-without-completion, duplicate request and duplicate claim, original Exp70, no demo XP/level/gold/loot, blocked1202/1203, restart persistence, actual filesystem failure rollback and checked-long overflow rollback
- The filesystem-failure case creates a directory at the temporary save path; it never injects a gameplay result
- The overflow case modifies only the saved cheque balance while the server is stopped, after completing the original talk through real TCP; it does not fake a quest or kill response
- Existing demo fast suite: **29/29 scenarios,2,409 assertions passed**. `tests/ProtocolServerTests` assertions remain unchanged. Its fast suite is rerun after the new shared fields and atomic-save adjustment; the slow real-clock timeout scenario is separately excluded by the existing `--skip-timeouts` switch
- No client native quest presentation or combat visual acceptance is claimed by these server tests

```
dotnet run --project tests/NativeRuntime -- "$PWD"
dotnet run --project tests/ProtocolServerTests -- --skip-timeouts
```
