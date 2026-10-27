# NEW worlddb quest 1201 execution slice

This overlay follows the frozen NPC source-readonly profile. It does not alter that delivery, the original 29 native navigations, old 168 mode, or ordinary/Blade saves. Root owns publication and actual engine acceptance.

## Explicit activation

Add **both** flags to server and client, retaining the exact 31-map config/navigation mode and NPC source option:

```
--configured-world-quest-execution NEW-worlddb-quest1201-execution-v1
--configured-world-quest-policy <absolute>/config/new-configured-world/quest1201-new-policy.v1.json
```

Use an entirely separate server `--data-dir`, suggested `runtime/new-world-quest1201-fresh-v1-save`. The client token is `<that-dir>/quest1201.access-token`, not the old configured-world token. The policy is still the unchanged earlier preparation artifact with its historical `runtimeExecutionEnabled=false`; this later Host activation is a separate explicit contract, not an edit to that evidence. Missing mode/policy/NPC source, wrong policy hash, wrong save profile, or different backend contract fails closed. There is no import, migration, reset, overwrite, or old-save reader on this branch.

The fresh aggregate is the sole owner of character name, world position, current inventory, quest journal, receipts and XP. No second character/XP save is used. World changes and the synchronous authority/CAS callback share the Host's one serialized authenticated connection owner; the asynchronous socket read does not mutate world state.

## Real interaction path

Walk normally to the original map 1 NPC, within **1.5 XZ units**. Click its actual source NPC mesh/name, then the original-source menu choice for quest 1201. That merely requests a separate NEW execution inspection; the readonly SourcePreview/menu token is never an execution capability. Other tasks and functions remain readonly/denied.

- Publisher: spawn 13154, prototype 1001, entity 100013154 (少林方丈玄慈).
- Verifier/condition NPC: spawn 13420, prototype 1002, entity 100013420 (少林俗家首座玄悲).
- Only an explicit server capability enables original TaskForm Accept/Submit.
- Active at the verifier: the clearly NEW `开始条件对白 1201200` button requests the pinned **single** original condition page. This is not the four-page before-Accept group 1201100 or a readonly preview.
- Only normal Pressed on the original DialogueForm's explicitly labeled confirmation control sends that issued page's one-use nonce. Server checks current connection/character, world and quest fences, original NPC identity, contact and the current aggregate again. Client `Talk` or fabricated completion is denied.
- Actual Submit at the verifier atomically commits the one 70-XP receipt. Restart reads the same completed aggregate; duplicate packets cannot re-award.
- Close, Escape, focus loss, movement, map UI/travel, unload/reconnect and expiry invalidate capabilities. Pending responses are correlated to request/opcode/target/source/connection; stale readonly responses cannot cancel a newer execution panel.

The client never marks progression or credits XP from a model proposal. `CommitOutcomeUnknown` explicitly says a commit may already have reached disk and prohibits automatic retry. A nonce proves server issuance and acknowledgement ordering, **not** a human reading pixels. Actual mouse/engine checks are a separate root-owned acceptance stage.

## NEW differences and limits

Fresh seed is 新侠客, level 1, career enum 1, sect 0, XP 0, empty inventory. This slice adopts explicitly NEW career-bitmask/max-level-zero/question-zero/capacity and fixed-reward rules from the pinned evaluated policy. It does not claim recovered GS task IDs, original probability semantics, Lua, equipment tutorial execution, level-up, cancel/repeat, item reward or other conditions. Missing QUEST_DESC remains missing. Literal NpcName/PlayerName placeholders are preserved. Original source quest numbers never alias GS grants.

- Linux: `Linux-dir-fsync-v1`, file flush plus directory fsync.
- Windows: only canonical local fixed NTFS, no UNC/mapped remote/reparse paths; `Windows-NTFS-process-crash-v1`. Native Windows execution is **NOT_RUN**. No Windows power-loss durability guarantee or private-ACL claim is made. Use a trusted pre-existing parent directory. Backend contracts are pinned and cannot be silently migrated.

## Integration/build

Backend is the separately frozen single implementation under `server-business/Quest1201/{model,storage,authority,durability}`. Add `../Quest1201/authority/QuestAuthority.csproj` as a ProjectReference in `server-business/Online`; do not compile duplicate copies of these classes in Online. Client uses the two original-resource UI packages and seven new client classes (six UI classes plus coordinator). Runtime assets are real directories with regular-file hardlinks only; source/project files are independent physical copies, never external Compile Link paths or asset symlinks.

Build/test evidence and final byte manifests live beside this README. Tokens and live nonces are deliberately excluded from publication; TCP logs use irreversible per-run HMAC aliases. Old profile inputs and frozen release outputs must remain byte-identical.
