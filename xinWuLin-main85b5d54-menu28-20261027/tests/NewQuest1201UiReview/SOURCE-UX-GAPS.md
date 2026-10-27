# Source-backed task UX acceptance and remaining gaps

## Current acceptance observations

- Original Chinese QUEST_NAME 1201 is 不平静的江湖. The UI uses that exact text. QUEST_DESC / stringCN is absent and explicitly marked missing rather than borrowing dialogue. QUEST_TRACE_BAR is preserved verbatim; its F4/equipment instructions are marked original text not implemented current controls. Evidence: new-world-quest1201-ui-20261026/evidence/quest1201-source-texts.json, worlddb SHA 53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7.
- Literal PlayerName and NpcName placeholders are retained, passed literally to the original rich-text adapter. No fake speaker/player substitutions or invented QUEST_DESC are introduced.
- NPC source function labels remain [只读]; their buttons request source preview, not gameplay execution. The disabled execution row remains disabled even when quest1201 inspection is enabled. Only exact quest:1201:publisher and quest:1201:verifier keys are shown as NEW1201 inspection entries. Inspection is explicitly not proof of eligibility or completion.
- Fresh launcher -Quest1201 defaults to map25 because the existing world launcher default is preserved. Use -Quest1201 -StartMap 1 on the server to start directly in the source map containing 玄慈; use the same -Quest1201 on the client. StartMap is a fresh-save seed, not a teleport/reset for an existing save. The default map25 can reach map1 via the NEW guide network, but this is a separate route from the explicit map1 quest runtime QA.
- Explicit fresh map1 entry is (61.86667251586914, -40.533334732055664). The original native path to 玄慈 contact is 89.78998489080234 metres. Contact (-21.931482315063477, -28.20892333984375) is 1.450000039 metres from the actual source NPC, under the NEW 1.5 metre execution range. Pure contact evidence is in new-world-quest1201-contact-qa-20261026/contact-plan.json. Actual bounded TCP run tcp-103912 starts map1, rejects entry-distance inspection, moves normally to contact, accepts and completes the source condition and fixed 70XP. This is raw TCP proof, not mouse/engine or Windows proof. Root's engine QA independently uses --configured-world-start-map 1.

## Prioritized next UX gaps, not implemented in this review

1. Server-backed quest list/watch state. Original QuestStorage.GetAllQuestLog, GetAllQuestWatchStatus and GetNpcRelationQuests distinguish NeedAccept / Doing / Finished and hidden trackers. Current source index merely lists publisher/verifier references. It must never show all 608 source-linked quests as available. Add a new typed server projection for supported NEW quests before displaying availability badges or categories.
2. Persistent current-task tracking outside an NPC conversation. Current 1201 TaskForm is reached only through a source NPC menu, and no general quest-journal entry point exists in the new world controller. A future source UI restoration should show confirmed persisted phase, next source NPC identity, and supported navigation without synthesizing eligibility for unsupported quests.
3. NPC task markers. Source QuestStorage watch status is server-fed and filters flags; a publisher link alone cannot justify an available/completed marker. Original get_task/finish_task success animations must not be mistaken for head markers. Restore exact marker consumer/assets only after source confirmation.
4. Click-to-approach NPC. Current click requests require manual walking into range; execution is stricter at 1.5m than readonly at 2m. A future explicit approach flow can reuse source navigation and must recheck current map/epoch/NPC identity after arrival, cancel on M/Escape/travel, and never auto-Accept or auto-confirm dialogue.
5. Unsupported condition visibility. Only 1201 executes. Other source tasks/functions can retain useful source detail, but visible unsupported reasons should distinguish unimplemented condition types, unknown source target, absent art/map, and missing text. A source catalog count is not a runtime task-completion count.
6. Bounded save capacity display. The current optional mode documents 4096 append-only commits shared with world position writes. A future safe status indicator can expose remaining budget and read-only fault state; it must not silently prune, migrate or reset saves.

## Source anchors

- jian2Code revision 28a9d045635b830e32b03ef55364de13c1c4f6d8.
- population-task-acceptance-matrix-20261026/evidence/quest-storage-source.json, Git blob e1058ad5284095747980ef5785423612db5bf356: GetNpcRelationQuests, GetNPCWatchQuests, IsCareQuestStatus and packet-fed state.
- new-world-quest1201-ui-20261026/evidence/TaskForm.cs: SetTextAndPosition reads QuestName / QuestTraceBar / QuestDesc; SetBtnActive uses quest state, not raw source publisher membership.
- new-world-npc-dialogue-ui-20261026/evidence/NpcMainWindow.cs and NpcFunctionTools.cs: original menu presentation/function source; no execution claim for the NEW readonly adapter.

No production expansion is made by this inventory. Current wording patches are narrow, all source/protocol authority checks unchanged. Windows and root engine acceptance remain separate.
