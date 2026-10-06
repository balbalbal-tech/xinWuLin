# Wanted acceptance: finite source contract and smallest complete next slice

## Result and scope

The ordinary source is sufficient to implement the complete officer **acceptance body**, including its authentic admission menu, four ordered selections, saved quest data, real new-host timer/arrival registrations, and warrant inventory mutation. It does **not** create an NPC. The subsequent `CreateKiller` callback is a separate world-creation boundary. A new logical encounter can be created by an explicitly new-host operation, but its identity must never be reported as a recovered GS `CreateNpc` result or evidence of world spawn, proximity, attack rights, or native actor lifetime.

Three previously missing ordinary dependencies are now byte-verified: the 100 surname rows, 100 firstname rows, and KTabFile wrapper. Reused scripts/configurations are freshly verified against their pinned Git blobs. This audit reads 15 exact source files, creates evidence only in this directory, and changes no candidate or target files. No GS/Lua execution, builds, binary examination, exhaustive Include graph, external writes, or new executor occurred.

All sources are `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`. `source-manifest.json` contains full Git blob, SHA256, byte count, source URL, and local path for every accepted source. `source-excerpts.utf8.txt` is a numbered decoded view; original bytes remain authoritative. `acceptance-config.json` contains the exact name records, eligible templates, reachable maps/rect callbacks, timer row, and task access rows. Regenerate with `python acceptance-plan/capture_evidence.py` from the containing audit directory, or use its full path from the repository root.

## Actual acceptance conditions

### Officer entry, `捕头.lua:9–81`

The normal menu executes these calls in order:

1. `GetWorldPos()`; return silently if map is **5100**.
2. `IsSSstemOpen()` must return exactly **1**. This is `IsSubSystemOpen(26)`. Otherwise `Talk(1,"","当前尚未开启")`, then return.
3. Read current level, task1100, task1115, then `PlayerFunLib:GetTaskDaily(1108)`.
4. If total points were zero, read saved acceptance level1110 through `GetPointCoefficient()`, calculate `dailyCompleted * 100 * coefficient`, and `SetTask(1115, value)`. This can be a real zero/unchanged write and happens before time/level admission. Preserve final numeric conversion and source errors; the existing turn-in audit covers coefficient boundaries and missing key100.
5. `CheckTime()` runs `date("%w")`, `date("%H")`, and `date("%M")`; the weekday result is unused. Actual accepted minutes are **01:01 through 23:59 inclusive**, every day. 00:00–01:00 reject new acceptance. Comments/text mentioning 10:00, weekdays, or 10:01 are stale.
6. During that time, level **>=70** and task1100 exactly **0** expose `Task_Confirm`. Level<70 gets the source rejection. Existing state>=1 instead exposes finish/exit/cancel options. Outside the window, state>=1 still exposes those existing-task options; state0 gets time rejection. The map/system-switch gates still run first.

The source config declares `SYS_SWITCH_SHASHOU=26` and row `{26,1,"shashou"}`. Its initializer sets enabled entries through `SetSubSystemSwitch`. This proves the intended configuration, not the actual loaded switch value of any original live server. A new host can load this exact row into its own real switch store; a hardcoded success-returning `IsSubSystemOpen` is not an equivalent implementation.

The normal menu directly points to `Task_Confirm`. The alternative `Task_yanzheng2` menu line and its call inside `Task_Confirm` are commented out. No verification challenge is a live acceptance condition on this path. The unresolved verification task global still matters later during turn-in, as already documented there.

### `Task_Confirm`, lines112–189

This callback does **not** recheck map5100, system switch, level, time window, or state0. It relies on how the menu was reached. Authenticate and bind menu choices server-side; do not expose arbitrary callback invocation. A new policy that rechecks time or another gate when the player clicks must be identified separately from the original callback behavior.

- Reads current map, `GetTime()`, then saved task1112. Computes `1 - (now - lastAccepted)`; clamps only values `<0` to0. Thus the live cooldown is **1 second**, not the commented/displayed 5 minutes. A difference exactly1 is accepted; difference0 produces1 second remaining. A clock earlier than the saved time increases the displayed wait. A nil lastAccepted would error in subtraction **before** the later nil check; do not silently substitute0.
- Calls `TurnTime` to format the remaining time, then `GetTaskDaily(1108)`. The daily helper may write a rollover reset even if the callback later rejects.
- Rejects daily completed count **>=20**, then rejects cooldown `~=0`. These are the only live conditional rejection branches in `Task_Confirm` before selection.
- No money deduction, fee, gold check, required-item check, inventory-room check, reputation threshold, per-map quota, weekday exclusion, or upper player-level bound occurs here. `tabTaskPay` is declared in the header but never read by this path. The old per-map 100-acceptance code is commented.
- The daily counter increments on **successful turn-in**, not acceptance. The dialogue says “领取20次” but source enforces completed daily count. Cancellation/timeout do not increment1108.
- At the end, an absent warrant is added. This is an output, not an item price or prerequisite.

`GetTaskDaily` reads1108, observes `date("%y%m%d")`, and if `floor(saved/256)` differs from the date writes `dateNumber*256`. It returns the remainder mod256. Preserve this real write and each distinct date observation. Do not use acceptance date1109 as the daily counter’s clock or assume the original deployment timezone. Reuse the already verified daily helper from `turnin-dependencies`.

## Exact successful acceptance call/effect order

After the prerequisite reads and two checks above, the body follows this sequence. Each call’s normal return is significant; there is no source rollback or return-code success test for the mutating calls.

1. `createKillerData()` calls `getKillerNameID()`: obtain surname and firstname row counts, then draw surname row, then firstname row; read their numeric IDs.
2. `getKillerName` resolves both IDs and concatenates their source text. Then `SetTask(1103,surnameId)` and `SetTask(1104,firstnameId)`.
3. `GetLevel()` through `selectLevelArea`: levels<10 map to10; levels>70 map to70; otherwise `floor(level/10)*10`.
4. Build eligible template IDs by scanning source rows in order for exact matching Level. Draw one index, resolve its template name, `SetTask(1102,killerId)`.
5. Build position IDs by scanning source rows in order for `Level <= bucket` (capped at70). Draw one index; resolve map name, actual MapID, raw WorldX/Y and display MapX/Y. `SetTask(1101,positionId)`. Despite the constant name, **1101 stores PosID, not MapID**.
6. Observe `date("%y")`, `date("%m")`, `date("%d")` separately, concatenate, convert, and `SetTask(1109,dateNumber)`. Do not collapse these observations if strict source call order is required.
7. Return the selected name/template/map/coordinates, then `SetTask(1100,1)`.
8. Call `GetLevel()` again and `SetTask(1110,actualLevel)`. The selected bucket70 is not the saved actual player level. Do not eagerly replace this later read with the earlier selection-level snapshot.
9. `Say` the selected name, map name, and display MapX/MapY.
10. `CreateTrigger(1,400,500)`; `GetTrigger(500)`; `ContinueTimer(returnedHandle)`.
11. Observe a fresh `GetTime()` and `SetTask(1112,epochSeconds)`. This observation occurs **after timer continuation**, not at the earlier cooldown read or at dialog creation.
12. `GetTriggerID(selectedMapID)` looks up `pos_trigger_id` using its `PosID` column, whose values here are actual map IDs. It returns TriggerID and CustomID. `CreateTrigger(2,TriggerID,600)` uses hardcoded custom ID600; the returned **CustomID is ignored**.
13. `SetTask(1111,TriggerID)`.
14. `TaskTip("必须在30分钟完成任务，详细信息可通过物品通辑令查询！")`.
15. `GetItemCount(2,0,338)`. If <=0, `AddItem(2,0,338,1,1)`. The result is ignored. A normal failure result does not roll back quest/tasks/timers or turn into a different script branch. An actual host error stops the suffix at that call.

The body does not call `CreateNpc`, `CreateKiller`, or any attack function, does not assign1105, and does not set1107 to1. No automatic companion or top-killer selection occurs. Completion should mean this body finished, with separate records for its actual effects, rather than assuming the displayed `Say` guarantees warrant/timer success.

## Random selection and source configuration

The new host can use its own server-owned RNG at the exact original call sites; this is a new RNG implementation, not recovered legacy seeded-sequence parity. Record outcomes and bounds durably. The client cannot supply IDs, seed, draws, generated name, or target identity.

| Draw | Original form | Normal admitted-level candidate domain |
|---|---|---|
| 1 | `random(3,surnameRowCount)` | physical source rows3..102, 100 surnames, IDs1..100 |
| 2 | `random(3,firstnameRowCount)` | physical source rows3..102, 100 firstname rows, IDs1..100 |
| 3 | `random(1,getn(templateIds))` | four rows, KillerIDs1036..1039, names 杀手70..杀手73 |
| 4 | `random(1,getn(positionIds))` | all329 ordinary positions, in original row order |

The firstname table has **98 distinct text values** across100 rows. Do not deduplicate text or change probabilities. Selecting the first entry, picking a map uniformly before a position, limiting positions to level70, sorting by ID, or adding extra random draws changes the source process. Name suffixes70..73 are not evidence of actual actor combat level.

The positions by configured level are20:80,30:41,40:45,50:60,60:42,70:61. The catalog has36 template rows and44 map→trigger rows, but ordinary wanted positions cover only **22 actual maps**. Their rectangle rows1600..1621 all bind `killer_head.lua / CreateKiller`; each target map matches the selected map. Rows1622..1643 bind `CreateTopKiller`, but no ordinary position resolves to them, so no top-killer work is required for this slice.

The exact KTabFile ordinary wrapper delegates `getRow` to native `TabFile_GetRowCount`, `getCell` to `TabFile_GetData(...,"",0)`, and its `selectRowNum` scans from3 until the first numeric match, returning0 on no match. No binary parser semantics were investigated. A new table adapter should explicitly preserve the valid source rows and their indices; physical102-row selection is its documented source-data contract, not a newly proved native trailing-newline/parser behavior. Duplicate IDs, malformed data, missing rows, and hashes should fail admission rather than invent cells.

## Timer, map arrival, and target creation boundary

`settings/trigger/time.txt` row400 is `ID400, TriggerType0, TotalCount1800, script killer_head.lua, function TimeOut`. The acceptance tip says30 minutes, and `CreateKiller` computes lifetime from1800 and `GetTime` epoch seconds. This supports a **new host 1800-second quest policy** with an actual clock/scheduler. It does not establish the original trigger engine tick units, paused/offline behavior, duplicate registrations, handle allocator, or dispatch ordering.

The new implementation must retain a real allocated handle for500, registration identity, actual start/deadline, running/cancelled/fired state, callback binding, and a durable effect receipt. Do not set an `Active=true` flag while omitting scheduler behavior. No direct timer-expiry request may be accepted from the client. A single owning coordinator must serialize timeout, surrender, cancellation, arrival, and turn-in; choose and document its new restart/offline behavior without claiming native equivalence.

When actual expiry dispatch is supported, source `TimeOut` performs: `RemoveTrigger(GetTrigger(600))`; `RemoveTrigger(GetTrigger(500))`; failure TaskTip; `TaskPunish`; `SetTask(1107,0)`; `SetTask(1100,0)`; unconditional `DelItem(2,0,338,1,1)`. `TaskPunish` reduces nonnegative reputation by `min(reputation,2)` (negative values receive no modification), then emits its source messages. No daily increment or refund occurs. Do not manufacture a successful timeout if any required host capability or authentic reputation/inventory state is absent.

Rectangle rows have TriggerType0, a TargetMap and blank rectangle coordinates. They bind `CreateKiller`. Native map-enter event semantics remain unproved; a new host may implement a clearly named authoritative map-entry event. Never infer arrival from a client-supplied map or a UI click. Ordinary `CreateKiller` then:

1. Reads tasks1103/1104, creates `"杀手"..sourceName`, reads1102 and1101, and resolves template/map/raw world coordinates.
2. Calls `CreateNpc(template,name,mapId,worldX,worldY,-1,1,1,450)` and takes its actual returned index. Trailing arguments remain raw.
3. Reads1112 and then `GetTime()`, computes `max(1800-(now-accepted),0)`, and `SetNpcLifeTime(index,remaining)`.
4. `SetNpcScript(index,"\\script\\task\\killer\\killer_talk.lua")`.
5. `RemoveTrigger(GetTrigger(600))`.
6. `SetTask(1105,index)`.

This callback contains no ownership, task-state, or duplicate-spawn guard. Those must be provided by authentic scheduler context and any explicitly new-host authorization policy. It does not remove timer500. A real world implementation must produce an actual created entity before returning from CreateNpc; generating a logical ID alone is not that evidence.

`Task_CancelConfirm` resets1100/1107, says its source message, punishes, conditionally deletes one warrant, then removes600 and500. It does not directly clear1105, erase all assignment metadata, or call `SetNpcLifeTime(0)`. Source omission is not a guarantee that native cleanup occurs elsewhere.

## What can be genuinely implemented now

| Field/effect | Available authority and required treatment |
|---|---|
| Character ID/generation, current level/map | Read existing authenticated `LearningActor`; do not trust request values. Existing X/Y are a host coordinate domain, not proven wanted raw-world transform |
| Selected surname/firstname/template/position and text | Fully pinned ordinary source rows; four server draws can create genuine new-host selected data |
| Tasks1100..1115 access | All16 original rows have AccessCode0 and ClientModify0. Expand the finite supported set only for actual used IDs and use the shared setter; configuration permission is not a saved player value |
| Current quest/daily/point state | Existing actual saved state or explicitly initialized new-host player state; never fabricate missing legacy values from access rows |
| Acceptance date and epoch | Real clock observations at their source positions. Existing explicit calendar can be reused if truly supplied; unknown original timezone stays Unknown |
| System switch26 | Pin config entry26 with enabled value1 and instantiate a real new-host switch store. Its runtime ownership/configuration must be explicit |
| Money | Existing shared wallet is genuine; no acceptance charge should occur |
| Warrant | Exact GDP338, name通缉令, weight1, price0, stack1, from quest.txt line321. Existing actual inventory can be extended for this exact AddItem vector |
| Timer/rectangle registrations | Implement actual new-host resources with allocated identities, state, callbacks and clock/event behavior. Original scheduler parity remains Unknown |
| Logical encounter identity/generation/ownership | Allocate and persist through a separately named new-host operation. Mark kind=`logical-quest-target`; it grants only the supported logical dialogue capability |
| World spawn/actor attributes/attack eligibility | Unknown; source catalog and logical identity do not grant these capabilities |

Current frozen implementation integration facts: `WantedTaskAccess` supports only0/1100/1108/1110/1115. Acceptance needs additional writes1101/1102/1103/1104/1109/1111/1112; later arrival needs1105 and cancellation/timeout needs1107. Existing `TurnInInventory.AddItem` rejects warrant creation because the warrant’s `RewardLuaArity` is0; count/deletion are already available. The existing assignment type requires a positive target identity and imported timer fields, so it cannot honestly represent accepted-but-uncreated target state. Use separate acceptance/registration records or a versioned stage model instead of inventing valid target fields. Existing `TargetName` and `PlayerSex` came from trusted import; source-backed name can now be generated, while a fresh character’s sex text requires real host character data or an explicit new-host choice and cannot be guessed. Existing actual inventory and reputation are likewise not generic defaults for a new character.

## Smallest useful complete slice for shared architecture approval

1. **One coordinator and authoritative quest/profile store.** Introduce a versioned accepted assignment with stages covering selected data, pending arrival/logical activation, actual logical dialogue, completion, cancellation/expiry, and interrupted effect. Do not overload source task1100 with invented numeric states. Keep stage metadata separately. Persist operation identity and actual call/effect prefix; replay returns the same receipt, without redrawing or replaying effects. Reuse actual player inventory, reputation, calendar and tasks instead of separate per-operation copies.
2. **Verified source slice.** Execute exact `Task_Confirm`, `createKillerData`, selection/name/position/trigger helpers, `TurnTime`, and daily getter with a bounded table adapter. For the authentic officer menu include `main`, switch/time/coefficient helpers and source menu options. Mark slicing and compatibility aliases as new-host integration. Unused medicine/pay/top/companion tables and their full Include tree are not required. Do not replace the body with a canned success.
3. **Actual source-ordered acceptance effects.** Add required task access IDs and one shared durable setter; extend genuine inventory with exact warrant addition; add functional timer500 and rectangle600 registration APIs. Determine API-call budgets from the chosen table adapter: invoking a host call per source table cell easily exceeds the current64/96-call limits. Bounded Lua-resident table data or explicitly bounded scans are legitimate new-host implementations; silently truncating the329 candidates is not.
4. **Explicit logical encounter bridge.** To connect current surrender/turn-in without claiming world spawn, allocate a separate owned logical target and bind the selected source name. Record the new-host provenance and operation that supplies its logical task1105 identity. Do not invoke `CreateKiller` with fake `CreateNpc` success. If the UI requires actual map arrival/world spawn, stop at pending arrival until the authoritative map/actor capability exists. Expose no attack capability from this bridge; the existing non-surrender fight branch remains honestly unsupported until its prerequisites exist.
5. **Whole supported-path verification.** From authenticated officer menu, perform real acceptance, persist/reload selected source data and real registrations, reach the explicitly identified logical target, execute the real surrender branch, and turn in using the same task/inventory/calendar state. Prove no stopped assignment import was needed for that run. Keep this result labelled a logical quest loop, not full original-world monster combat.

The coordinator must decide timer policy, calendar source, switch-store ownership, new-character initialization, logical activation semantics, and shared persistence/migration before implementation begins. This report does not pick hidden defaults or authorize fabricated legacy state.

## Explicit Unknown gates and stopping conditions

- **Calendar/runtime state:** source does not determine original server timezone, current switch value, prior player tasks, character sex, current reputation, or inventory. Missing authoritative host state blocks the relevant operation.
- **Native table/runtime parity:** original TabFile parse/error semantics and RNG algorithm/seed are not recovered. The new strict verified adapter/RNG must be named as such.
- **Native trigger behavior:** count units, start/stop/resume/restart semantics, handle behavior and native event order remain Unknown. A working documented new scheduler is permitted; a mocked expiry/success is not.
- **Arrival/world creation:** original coordinate transform/passability, actual world NPC creation, model, attributes, attack rights and combat are unresolved. No target record is proof of these.
- **Later turn-in verification binding:** the actual unresolved source global still requires the existing explicit observation/provenance contract. Acceptance itself does not require that inactive challenge.

Focused tests should cover map5100/switch0, levels69/70/100, 01:00/01:01/23:59/00:00, daily19/20/rollover side effects, cooldown0/1-second and backward-clock cases, exactly four server draws/bounds/order, all329 reachable rows and22 maps, duplicate firstname text preservation, task1101=PosID, selected bucket70 versus actual saved level, timer-before-accept-time order, hardcoded rectangle custom600, warrant existing/absent/full inventory, source normal failure versus error prefixes, concurrent/deduplicated accept requests, actual clock-driven timeout races, cancellation, restart/interrupted receipts, and no world/attack capability from logical records. Tests injecting RNG/clock fixtures must stay test-only; fixtures are not runtime defaults.

## New source recovery note

| Required dependency | Bytes | Original Git blob |
|---|---:|---|
| killer_surname.txt |796|5f521df6e31a786d9447f4e331f33bed1c242a34|
| killer_firstname.txt |842|4e57f19331f6400d2b23ac9e57d0b50cedd96095|
| script/class/ktabfile.lua |9666|941d42828e3fa62ae417795832514b948fe288b2|

The connector’s “base64” representation was base64 of its decoded UTF-8 view, not original bytes. Firstname/KTabFile re-encoded as GBK match exactly. Surname was auto-decoded as Korean Windows CP949; reversing CP949 plus its standard user-defined U+E000..E0BB mapping yields796 bytes matching the exact Git blob, then GBK decoding gives the Chinese surnames. The failed raw Git-blob read returned a UTF-8-only error; no access restriction was bypassed. This byte-hash proof, not visual plausibility, admits the recovered names. Only the three required dependency bodies were fetched; the finite directory metadata listing was used for source size/identity, not broader content discovery.
