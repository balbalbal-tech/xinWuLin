# Ordinary task/NPC source-binding audit

## Result and bounded scope

This is an offline configuration parser and source audit, not a playable ordinary-task release. No Host, client, protocol, Store, production configuration or original GS code was executed or changed. No listeners, GUI, deployment, Git writes or old saves were used. Baseline inspected: `recovery-20261024/core-integration/published-base`, supplied main pin `bd328479a580492096c5c13eeaa23cccd87637a7`. Client evidence is explicitly the un-published `npc-fixed-text-preview/build/client` draft, not the bd baseline. Raw GS bytes were checked against recovered SHA256 and Git blob pins at `5988037fa7f800370581c30c23d3b12a37655a9c`; no network pin refresh was performed.

Parsed 1,272 task data rows; 85 explicitly listed task maps; 301 pinned region files plus `npcs.txt` for GS map100, yielding 38 fixed NPC instances. 78 tasks have at least one name-associated endpoint and 124 endpoints have candidates. These are **not admitted tasks**. Automatic bindings and enabled task operations: zero. `candidate-report-final.json` preserves all candidate instances and diagnostics. Task261–267 all have single-name candidates in this map, but uniqueness of a name in the audited subset is not proof of runtime identity, script dispatch or task capability. Multiple storage-keeper and guard instances remain ambiguous.

## Original source semantics, not guessed column indexes

All paths in this section refer to the pinned `Resources/original` subtree.

- `script/task/global_task/gtask_data.lua`, `gf_ReadAllInfo`, explicitly assigns `from_npc = TABLE_GT_MAIN:getCell(i,4)` and `to_npc = ...getCell(i,5)`. It reads task ID from column2 and task name from column1.
- `script/task/global_task/gtask_head.lua:672–679`, `get_main_table`, selects rows whose column4 OR column5 equals `sNpcName`, then repeats the explicit from/to assignments. This independently establishes the zero-based indexes3/4 used by the parser.
- `script/task/global_task/npc_talk.lua:10–20` builds the name set from those same columns. Its literal `Map_Information` table has 85 entries. `main` first requires `IsNewTaskSystemOpen()==1`, obtains `GetTargetNpcName`, obtains `GetWorldPos`, requires `Map_Information[tonumber(mapId)]==1`, and only then invokes `tGtNpcMain:npc_main(targetName)`. A map-list presence alone is therefore insufficient. The current offline parser reads only the literal table and never executes Lua or grants the switch/trigger side effects.
- `gtask_head.lua:737–786` builds the menu from active-task state, completion/acceptance conditions, recipient/giver name, trigger state, completion bits and route checks. `800–818` issues `Say` only when entries exist; its other-business branch calls `LevelGtask`, which resolves the actual NPC script. A literal Say/shop preview is not this task menu.
- `gtask_head.lua:902–918,954–956` prepares TaskFace acceptance/finish views. `gtask_data.lua` `OpenGTask`/`FinishGTask` perform task-slot, prerequisite, reserve, trigger, deletion and reward operations. The offline candidate parser implements none of these mutations.
- Region bytes are decoded with the existing published `server/GS/SourceSpawnCatalog/New_GsSpawnCatalogParser.cs:144–181` layout: validated section directory, fixed NPC section, 80-byte record prefix, exact template/name C strings, native position, script length and script bytes. Complete region SHA256/Git blob and per-record SHA256 are included; template existence is checked against pinned `npcs.txt`. Client models, Unity IDs and fallback visuals are never used as task identity.
- `maps/map_list.ini` explicitly binds `100=江南区\泉州`. The same stem also appears at map8045: a shared folder is NOT a unique map identity. This audit explicitly scopes to map100 and does not infer all map identities from the folder.

## Actual current routes and gaps

1. Original native-dialogue test route still hardcodes Li Fengshou: `BusinessServer.MobileNpcDialogueProof.cs:26` requires GUID24860, later source coordinates1607/2970 and the Chengdu script; `BusinessServer.MobileOriginalNpcDialogue.cs:72` and `BusinessServer.MobileNpcDialogue.cs:70` synthesize24860 for no-target replies. `ModernLua/VerifiedNpcScriptIdentity.cs:15` admits only exit_dialog, Info, lifeskill_Info, LearnNo and luaLearnLifeSkill. This is not general NPC task dispatch.
2. Existing admitted task route is different: `BusinessMain.MobileNpcApproach.RequestApproachedNpc` → negotiated `IsTaskFlowNpc/TrySelectTaskFlowNpc` → `OpenMobileStarter261` → `StarterStoryOp.StateRequest/Open/Accept/Finish` → `BusinessServer.MobileTaskFlowV2` → existing `StarterStoryService` and Store transition. Server state receipt, revision, menu token, NPC lease and saved-owner checks remain authoritative.
3. `StarterStory/Resources/task-runtime-bindings.json` currently has only NEW semantic contacts yesou24849 and weapons24834. `StarterStoryMobileV2Capabilities.cs:43–49` additionally binds those to `AdventureNavigation.Npcs`, map25/source100 and known positions. `BusinessServer.TaskNpcBindings.cs` rejects a configured record with a nonempty source-template key. These are deliberate fixture/semantic constraints, not GS fixed-population binding.
4. In the draft client, the `SourceFixedPresentation` branch in `BusinessMain.MobileNpcApproach.cs` runs BEFORE the task-flow branch, opens read-only shop/text previews, and returns. It explicitly says tasks/callbacks/transactions are unavailable. Adding task rows to a backend catalog cannot make those visible NPCs accept/finish tasks.
5. Existing rewards are real bounded Store operations, not preview entries: `StarterStoryService.MobileV2.cs` stages source-item grants; `BusinessStore.MobileTaskFlow.cs` verifies ordered receipts, prerequisite proofs, source action arguments, equipment-location history, quantities and cash/experience on reload. `StarterStoryConditionRules.cs:44–48` already compiles generic TaskID and Sex conditions. The prior restored item-flow run reports FINALPASS625 for261→263 including equip requirement and rollback; this audit did not rerun or claim that integration result as a new pass.

## Important ID correction and closed work

`gtask_prize.txt` row184, **prize ID253**, is `Item | 2,96,1,1 | 新手上衣包`, used by tasks264/265. This is not task253: `gtask_main.txt` row211 task253 is `女子遗愿`, flag1, contact王者祭灵幡. The raw4 grant/hold/save capability must never be described as proving the full task253 or task264/265 flow.

Task262 reward prize244 is the original11-argument item `0,0,10015,1,1,-1,-1,-1,-1,-1,-1` (侠少护腕). Task263 completion condition7000 is Equip2/0/0/10015; its finish rewards include Exp10 and Money50. Task264–267's name candidates, TaskID/Sex support and prize253 parseability do not admit those tasks. Their current closure remains unchanged. Unknown model handling remains untouched; no model association is inferred.

## Minimum genuinely general next integration, not authorized by this leaf

- Keep exact GS map + region path/hash + record index/hash + source template/name/script as source contact identity. Name matching is candidate discovery only. Never select first matching instance or reuse a Unity fixture UID. Require explicit validated source-to-runtime instance resolution; same-name instances/maps and missing evidence stay rejected.
- Add a separately reviewed Host adapter from that live fixed-instance lease to the existing whole-task admission and Store service. Revalidate owner, creation lifetime, selected map/instance, proximity/idle state, catalog identity, revision and one-shot session on read/open/accept/finish. Preserve the existing read-only preview route when no task capability is negotiated.
- Extend the client by a negotiated target-aware task-contact capability using existing task semantics, not generic five-callback reinterpretation or invented native opcode. Client world.bin may project source configuration for display, never authorize rewards.
- Before enabling any contact: prove source global-task interception and source script/switch relationships for the selected map/instance; define and review the NEW bounded adapter differences; run no-listener Host accept/finish/store/reopen tests and client component routing/stale-selection tests. Only then consider ordinary runtime acceptance under the separate core publication gate.

## Minimal proposed publication leaf

Only the following new leaf is proposed; no publication has been performed:
- `tools/task-npc-source-audit/task_npc_candidates.py`
- `tools/task-npc-source-audit/test_task_npc_candidates.py`
- `tools/task-npc-source-audit/source-pins.json`
- `tools/task-npc-source-audit/AUDIT.md`

Local-only generated validation evidence: `candidate-report-final.json` and `tests.log`; neither belongs in the four-file publication leaf. Do not publish the earlier candidate-report.json, __pycache__, copied source, build outputs or unrelated directories. The pins are a reviewed source-input inventory, not runtime grants.

Run from the repository root (Python 3; standard library only):

    python -m unittest discover -s tools/task-npc-source-audit -p 'test_*.py'

This runs 29 synthetic/component checks and explicitly skips three source-dependent checks when source roots are absent. For all 32 checks and the full offline report, supply external, locally available source roots:

    export TASK_NPC_TASK_ROOT=/path/to/Resources
    export TASK_NPC_NPC_ROOT=/path/to/extracted-npc-source
    python -m unittest discover -s tools/task-npc-source-audit -p 'test_*.py'
    python tools/task-npc-source-audit/task_npc_candidates.py --task-root "$TASK_NPC_TASK_ROOT" --npc-root "$TASK_NPC_NPC_ROOT" --pins tools/task-npc-source-audit/source-pins.json --output /path/to/new-report.json

`--task-root` is the parent of `original/`, whose relative files match `taskFiles` in the pins. `--npc-root` contains `maps/` and `settings/`; the leading backslash in pinned virtual paths denotes this root, not the operating-system root. The roots must contain the exact pinned bytes, supplied separately; this leaf does not download, publish or execute GS sources. `--output` must be a new file under an existing writable parent directory and is never overwritten.

The audit verifies all 10 task files and 303 NPC files (301 regions, `npcs.txt`, and `map_list.ini`). The five remaining NPC inventory entries (map `.ini`/`.wor`, two replacement-name tables, and `data/maps_s.pak`) are metadata only and are not read or verified by this command. Do not describe the whole inventory as freshly verified.

The frozen draft’s 14 component tests passed independently. The revised leaf passes 32 tests with explicit source roots (29 pass and three explicitly skip without source roots). Includes real pinned input inventory, all endpoints fail-closed, same-name/multi-map cases, missing script/template, duplicate task ID, empty names, template-name fallback rejection, unsupported/duplicate literal map syntax, truncated region data, source corruption and map-stem mismatch. This is Python component validation only; no C# Host build, runtime mutation, native execution or client GUI acceptance was performed.

## Follow-up published prize253 terminology check

No actual published documentation/logic error was found in this bounded review, so no corrective patch is warranted:

- `tests/SourceBundleGrant/README.md:3,5,16` explicitly says original **prize253**, NEW tasks250/251 and finish actions243&253.
- `docs/SOURCE_BUNDLE_GRANT_ONLY.md:9` says **action253**; the Limits section explicitly leaves original264–267 disabled.
- `tests/SourceBundleGrant/Program.cs:127` fetches `Tables["prize"]` ID253; lines200/207 place it in finish actions of NEW250/251. Lines224–226 distinguish `ActionSourceId==253` from task IDs250/251; lines299–300 verify source-action receipts, not task253.
- `tests/SourceBundleGrant/VALIDATION.json:30` uses `sourcePrize:253`. The production source-item policy is tuple/capability based, not a task253 enablement.
- Raw source proof: `gtask_main.txt:219–220` tasks264/265 finish expression `253&246`; `gtask_prize.txt:184` action253 raw4 bundle; `gtask_main.txt:211` task253 `女子遗愿`, contacts王者祭灵幡, finish expression `222&223&240`.

The incorrect “task253 bundle” wording was background shorthand only, not evidence of a published bug. The findings above do not expand runtime scope.

## Independent parser hardening

The parser rejects missing/repeated map-field commas and unsupported table expressions. A lexical comment/string masker handles Lua line comments, long comments/strings with matching equals levels, and quoted strings without executing Lua; commented or quoted map decoys cannot supply the literal table. It is not a general Lua validator or a proof that the script executes the table assignment. Both task-table header prefixes are checked against the original source; only exactly empty data lines are skipped, and every nonempty malformed data row is rejected. Duplicate numeric task IDs remain candidate ambiguity diagnostics, never admission.

Independent regression coverage adds path traversal, child symlink, Git-blob mismatch, file budget, unterminated C string, region overlap/count/trailing bytes, malformed task rows and headers, literal separators, comment/string decoys and unterminated Lua tokens. No test enables runtime bindings, Host, tasks, or source execution. The four-leaf deliverable contains only Python, pins and documentation, not the original GS/resource/save bytes or generated reports.
