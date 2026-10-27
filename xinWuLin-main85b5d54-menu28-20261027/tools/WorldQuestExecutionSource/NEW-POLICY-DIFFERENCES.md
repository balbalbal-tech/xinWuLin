# Only quest 1201: explicit NEW compatibility rules

These choices are authorized temporary reconstruction behavior for a **separate pure test model**, not recovered original-server semantics. The exact source row and policy bytes are pinned; this is not a generic TalkNPC interpreter.

| Source fact or current contract | Scoped NEW decision |
|---|---|
| Current cbfb `NewConfiguredWorldSavedCharacter` stores name, position and an inventory dictionary; no level, career, XP or quest journal. | Explicit isolated test seed: 新侠客, level 1, career enum 1, sect 0, XP 0, empty inventory. No actual old save is read or upgraded. Future execution requires a **fresh quest-enabled save/profile/schema**. |
| Career enum 1 is shaolinsujia; 2 is shaolinchanzong. Quest 1201 requires numeric 2. Related source rows suggest, but do not prove, a bit mask. | For 1201 only, use `1 << careerEnum`; career 1 matches mask 2. Never treat numeric 2 as proven enum-equality or apply this rule to all quests. |
| Min level 1, max level 0. | Enforce min 1 and interpret max 0 as no upper limit for this exact candidate. Do not substitute missing player stats with defaults in a live request. |
| Question ID 0, option 1. | For this exact candidate, NEW ID-0-disabled rule preserves but does not require option 1. Other unknown question parameters fail closed. |
| `isCantAcceptFullable` and `isCantSubmitFullable` are true. Current configured-save parser rejects more than 4096 dictionary entries. | Use **NEW dictionary-entry structural limit 4096**, with positive quantities, and reject Accept/Submit when current trusted inventory reaches it. This is not recovered bag slots, weight or original full-bag behavior. The model never changes inventory. |
| Exp type 1, amount 70, `isExtra=false`, `chance=0`; no item rewards. | For 1201 only, NEW deterministic 70 XP on successful Submit, exactly once in the same journal/receipt proposal. Original probability/default semantics are unknown. No level-up or external economy is implemented. Checked machine integer overflow is not a claimed original XP cap. |
| One TalkNPC condition, prototype 1002, group 1201200. | Only the exact current map/epoch/generation/source identity and trusted server contact may drive this condition. A future adapter must validate completion of the correct delivered dialogue; the pure model does not prove UI playback or completion callbacks. |
| Client `QuestDef` range constant is 1.5. | NEW server-side XZ distance at most 1.5; not a recovered original-server spatial predicate. |
| Repeat type None=0; cancel cost ID 0/value 10; other phases/scripts exist in the source schema. | One completion only; no cancellation, skipping, repeat, scripts or generic other quest execution. Unknown IDs/parameters are rejected. |

State proposal sequence: NotAccepted → Accept at publisher → Active → trusted Talk at verifier prototype 1002 → Ready → Submit at verifier → Completed with +70 XP. A repeated identical operation returns a replay result without additional XP or reverting current state; altered reuse of an operation ID fails. New operations after completion cannot award again.

Proposal state, journal and XP must be committed atomically with an expected-revision/checkpoint comparison. Trusted current inventory is a separate input snapshot whose hash must also be rechecked at commit. Pure tests may simulate CAS failures and reloads; those tests do not prove a real storage adapter is implemented.
