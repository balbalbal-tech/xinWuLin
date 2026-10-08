# Ordinary task journal candidate (2026-10-08)

## Playable slice

The original main HUD task button now opens the original `LegacyQuestListForm` in the production ordinary/adventure client. NEW F6 toggles this journal. E and clicking a nearby NPC retain the existing conversation entry. The journal asks the selected authenticated character's existing `StarterStoryOp.StateRequest` for live data and shows all currently exposed original 261–282 task states, with accepted tasks first and completed history last. Selection is local to a character/generation and is discarded on retirement.

The original status-text collider navigates to that task's contact NPC only when the current authenticated world publishes that NPC and it has an implemented interaction. Movement uses the normal owned `AdventureMovementOp.Move` path, checked by server navigation. Completed tasks have no navigation target. No automatic talk, accept, finish, reward, teleport, map change, or inferred Shaolin location occurs. An incomplete objective's contact is explicitly labelled **交付人物**; it is not a fabricated monster/gathering target.

## Sources and NEW differences

- Client behavior: `balbalbal-tech/jian2Code` commit `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `QuestListForm.cs`, retrieved with connected GitHub read. Original `ResetQuestInfo` supplies name/status/description/reward fields; `OnSelectItem` resets detail scroll; `OnClick_questStatus` calls `Hero.Instance.GoToQuester`. Original `OnOpen` sets `IsCloseAndCantMove`. Saved exact Git-blob-verified source bytes (CRLF restored from connected source text and verified against blob SHA-1): `source/QuestListForm.cs.txt`.
- Retained prefab: existing `client/assets/ui/source/LegacyQuestListForm.json`, original `Assets/Resources/QuestListForm.prefab`; original status collider exports both text and button components.
- Gameplay authority remains existing GS-backed `StarterStoryService.Project` and source catalog pinned to GS `5988037fa7f800370581c30c23d3b12a37655a9c`. No worlddb gameplay relationship is consumed.
- NEW finite host protocol and local journal ordering/completed history/F6 shortcut differ from original Unity quest categories/watch/recommendation storage. These are explicit temporary reconstruction choices, not claims about original GS or Unity category data.
- Existing authenticated GS dialogue is displayed in the description area. No unprovided original QuestDesc, reward amount, abandonment cost, recommendation rule, or automatic tracking persistence is invented. Reward area says rewards are determined by server completion receipt. Abandon/recommend controls remain hidden.
- Source `GoToQuester` itself is not reimplemented in full. This bounded restoration navigates only to the current world's verified task contact using the already accepted movement policy.

## Ownership and safety

Journal reads share the existing exact request ID/opcode/epoch/selected actor/generation/movement-session/revision checks. Reopening NPC dialogue first retires journal ownership. A late journal result cannot own the newer request. Stale row callbacks cannot navigate after selection/rebuild/close; controller additionally requires exact identity of its current published state and current world revision. Journal opening/navigation waits for a short crafting RPC to settle without cancelling, rewriting or retrying its pending object. Once its response arrives, an active acknowledged server-side crafting timer does not block read-only journal access and remains owned by crafting. No new mutation protocol or server reward logic is introduced.

All original gated boundaries stay unchanged: 283, GS204, 302 and Route4 are not enabled. Shaolin metadata is known to exist but full verified render closure is not materialized in this candidate. No original GS binary, stopped NPC16/Lua4 branch, remote write, Library write or user-computer write is used.

## Validation

- `client/QA/TaskJournalAcceptance.tscn`: original prefab/HUD, accepted-first/all-rows, status collider navigation intent, completed history, repeated publication, stale callbacks, close/logout/cross-owner/empty log; presentation fixture, not a real server.
- `client/QA/TaskJournalOwnershipChecks.cs`: explicit pending craft read/start/cancel rejection and acknowledged server timer eligibility fixture. It is not a live transport test.
- Existing fresh `tests/StarterStoryHost` suite now also applies the exact production journal projection to real TCP accepted/completed state and verifies repeated read does not change durable bytes or revision. Existing duplicate reward, write-failure retry, ownership and restart tests remain.
- Final results and resource-limited attempts are recorded in `TASK_JOURNAL_VALIDATION.json`; do not infer graphical verification from a headless pass.
