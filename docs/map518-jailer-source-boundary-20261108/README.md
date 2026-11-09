# Original Tianlao jailer: source join and unresolved server menu authority

Based on2a6b27f7613f01f6f990ca3e3891350cee2f31e7. This increment is read-only source recovery; it does not modify runtime, availability, NPC behavior or travel permission.

## What the original package establishes

The complete3,607,550-byte worlddb at jx2Res80d85636 is verified against its LFS SHA256. Three complete tables are decoded with original jianxia2 schemas pinned to revision10997606, including source Git blob hashes, row counts, uniqueness and zero unread bytes:

- creature_spawn:29896 rows. Map518 contains one row: spawn46875, prototype4379, type1, position(25.419200897216797,0,35.49769973754883), heading180. The existing retained population names this NPC 狱卒; the raw spawn/prototype tables themselves do not contain that localized name.
- char_prototype:3376 rows. Prototype4379 uses model4138, no left weapon and right weapon3063. isJoinCombat and isTransfer are false; aiScriptId is0 and spawn/dead/play script IDs/arguments are empty. Source isRespawn=true is preserved as source data, not automatically installed into the reconstruction's runtime respawn policy.
- auto_npc_function:193 rows. There is no prototype4379 or spawn46875 binding anywhere in this complete table. This is a statement about this table, not proof of no NPC interaction.

No coordinates are inferred from IDs. Teleport759 is still the independently recovered entrance point; spawn46875 is a nearby different entity, not a replacement teleport or an eligibility rule. Model4138/right weapon3063 are resource requirements, not claims that those assets were rendered here.

## Why an empty static function list does not authorize anything

The independently pinned jian2Code revision28a9d045 supplies the client consumer chain:

1. CreatureController.OnClickFunction checks CanInteractive and quest interaction alternatives before calling NpcMainWindow.RunFunc.
2. RunFunc creates packet241 and writes the live creature Guid. It does not send spawn46875 or prototype4379 as a substitute runtime identity.
3. The response callback consumes NpcPanelCache's server-provided buttons, names and orders. GameSessionHandler.HandleAddButton/HandleAddButtonEx populate that cache from received data; cache clear and message/name handlers also exist.
4. Choosing a button uses NpcPanelCache.Reply: packet240 carries the selected button index, optionally user data. The index is not a source-table function ID or a teleport ID.
5. jx_NpcFuncMgr's static index separately groups explicit protoIDs; a null protoIDs list is skipped. Its empty lookup cannot explain or replace the server-generated menu path.

These are retained mobile client data/code sources from different authorized repositories/revisions. They do not establish the original GS runtime-map association, server dispatch implementation, prison qualification, release conditions, menu contents or outcome. No response opcode mapping is invented, no request is sent to a live server, and these historical opcode numbers are not added to the reconstructed protocol.

## Reproduction and remaining work

Run tools/map518-npc-source/recover.py --worlddb <verified original file> --output <report> under the existing guard and original exclusive runtime.lock. The tool verifies every included schema/client-code blob, fully decodes the three tables, emits selected source rows and validates negative cases. The full original binary is not duplicated in Git. No downloaded original code is executed. Client consumer files are stored with LF line endings; source-pins records the original CRLF sizes/hashes, and the tool reconstructs and validates the exact original Git blob bytes. Schemas retain their original LF form.

Next required evidence is the matching server-side dynamic-menu/selection and prison-entry/release policy, or an independently authorized server capture tied to this source build. Filename searches in complete jian2Code and jianxia2 script trees did not identify a dedicated prison/jail source file; this limited search is not a claim that no such rule exists. Original broad repository tree truncation was detected and replaced by a complete Scripts subtree listing before making that limited observation.

Validation passed:13 checks,33465 fully decoded rows, zero static bindings, original Git blob verification including CRLF reconstruction. Original guard completed in1.0 second, peak55,768 KiB, no trigger. An initial scratch script named inspect.py shadowed Python’s standard module and was renamed before decoding; no source/parser rule was relaxed.518 remains closed, and the preceding fail-closed travel rule remains intact.
