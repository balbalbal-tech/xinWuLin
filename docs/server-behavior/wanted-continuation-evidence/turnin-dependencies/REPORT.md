# Wanted Task_Finish: finite source dependencies and integration boundary

## Result

The original daily helpers and warrant record are recovered and byte-verified. Daily progress is a saved task value containing `YYMMDD * 256 + count`; a date-mismatched read writes a reset, and a date-mismatched increment performs **two separately observable SetTask calls**. The warrant is **通缉令**, GDP `(2,0,338)`, original weight **1**, price **0**, stack maximum **1**, in `settings/item/quest.txt:321`, not in `other.txt` or `usable.txt`.

The exact declaration of `TASK_KILLER_DONUM_yanzheng` is **not found**. The 42-file reachable literal Include/Import graph of the supplied Chengdu officer script contains four references and no declaration. This closes the bounded source search, not the runtime global environment: the value remains **Unknown**. Do not invent a task ID, silently omit the reset, or assert nil merely from the source search. An actually observed nil binding would follow the previously proven nil→task0 native behavior and would be a second task0 reset after the reward's Clause3 reset.

The final point write must preserve floating arithmetic and truncate only the final sum at SetTask. For saved level86–89, coefficient2.3 produces `100 * 2.3 = 229.99999999999997` under binary64; old total0 stores229, old total1 stores230, and old total100 stores330. Rounding the coefficient product to230, truncating it before addition, or doing integer-ratio arithmetic changes source behavior.

No GS or Lua code was executed. No builds, production files, GitHub writes, old VM internals, NPC parser/configuration, or world database authority were used or changed. All new files are under this directory. This is a source/data contract and module plan; it is not an implemented or successful complete turn-in.

## Exact sources and reproducibility

Source commit: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

| Newly verified original | Bytes | Git blob |
|---|---:|---|
| `script/lib/playerfunlib.lua` | 10729 | `2a7c365783aeeb7b3eecfc4f1d9abd9402e0a44c` |
| `script/lib/functionlib.lua` | 4386 | `6ff593d91a14999ba16f40050abb834fac34960d` |
| `script/task/killer/killyanzheng.lua` | 2386 | `2b4e5c3bed08c5171569d0d2d12a7408aa7b18e3` |
| `settings/item/quest.txt` | 334979 | `04ae9189bc726ac5a0d04ada3de9f90a7f1fa7db` |

The GitHub contents connector supplied decoded text. Re-encoding as GB18030, preserving the supplied line endings exactly, matched each original Git blob and byte count. `functionlib.lua` is ASCII, so UTF-8 and GB18030 yield the same original bytes. The original player library has LF endings; the other supplied originals retain their existing endings. No line-ending normalization or UTF-8 copy is passed off as original bytes.

`evidence-manifest.json` records these four sources plus five verified reused sources, their local paths, commit-pinned URLs, Git blobs, sizes, and SHA256 values. `capture_evidence.py` verifies them and regenerates `source-excerpts.utf8.txt`, `warrant-record.json`, `daily-examples.json`, and `point-binary64-examples.json`. It is an offline evidence extraction/arithmetic script and never loads GS or Lua.

The already supplied SetTask evidence is reused narrowly: `../task-write-boundary/lua-settask-entry.asm.txt` at `0xe3b687–0xe3b690` gets argument2 and executes `cvttsd2si eax,xmm0`; the associated report/manifest supplies storage/access and ordered notification evidence. This audit does not re-open the old VM or claim newly recovered overflow/error behavior.

## Daily helper implementation

The byte-verified original `playerfunlib.lua` has these bodies at lines110–118 and145–154:

```lua
function PlayerFunLib:GetTaskDaily(nTaskId)
	local nTaskValue =  self:GetActivityTask(nTaskId)
	local nCurDate = tonumber(date("%y%m%d"))
	if floor(nTaskValue/256) ~= nCurDate then
		nTaskValue = nCurDate * 256
		self:SetActivityTask(nTaskId, nTaskValue)
	end
	return mod(nTaskValue, 256)
end

function PlayerFunLib:AddTaskDaily(nTaskId, nValue)
	nValue = lib:NumberParamTrans(nValue)
	local nTaskValue =  self:GetActivityTask(nTaskId)
	local nCurDate = tonumber(date("%y%m%d"))
	if floor(nTaskValue/256) ~= nCurDate then
		nTaskValue = nCurDate * 256
		self:SetActivityTask(nTaskId, nTaskValue)
	end
	self:SetActivityTask(nTaskId, nTaskValue + nValue)
end
```

`GetActivityTask` at lines12–14 returns `GetTask(nTaskId)`. `SetActivityTask` at lines20–22 returns `SetTask(nTaskId,nValue)`. `lib:NumberParamTrans` in `functionlib.lua:89–96` returns a numeric argument unchanged; for a string it executes `dostring("return "..pParam)`; otherwise it implicitly returns nil. The real caller passes literal numeric1. Its reachable branch needs `type`, not `dostring`, dynamic expressions, or a generalized string evaluator.

Required primitive contracts for this exact numeric caller:

- `GetTask(id)` must read actual current saved state at the source call position
- `SetTask(id,value)` must preserve the real write, default access0, normal-return boundary, and ordered native/new-host notification contract; it cannot be a silent no-op or a canned success
- `date("%y%m%d")` must observe the configured server calendar at this source position, after the saved-task read; the original deployment's timezone and date provider are not established by the source. Do not substitute user timezone, UTC, or acceptance date silently
- `tonumber`, `floor`, `mod`, `type`, method lookup, arithmetic, and comparisons are the source's numeric/runtime dependencies. For normal nonnegative saved counters, quotient/remainder correspond to division by256 and remainder0..255. General negative, malformed, nonnumeric, or unsupported runtime inputs are not silently normalized

The six-digit date number, rather than epoch days or a separate date column, occupies the quotient. There is no daily counter clamp in either helper, and no upper-bound check in AddTaskDaily. The officer's separate acceptance check rejects `nDoNum >= 20`; that is not a limit enforced by the helper or by Task_Finish.

Example date text `261006` gives base66817536. Same-day saved66817543 reads7 without a write; increment1 writes66817544. Previous-day saved66817299 (`261005*256+19`) is reset to66817536 by the getter; AddTaskDaily writes66817536 then66817537. If the low count is255, increment1 carries into the quotient; a subsequent same-date getter sees a date mismatch and resets the count. Do not implement a wrapping byte increment instead.

Both helpers keep a local copy. A callback invoked during SetTask can change stored state, but the source does not re-read it before returning its local remainder or issuing its second local-value write. Neither setter return is tested. A host error/termination stops the actual remaining source suffix; an ordinary normal return does not. AddTaskDaily has no explicit return and yields zero Lua values.

## Verification symbol search and remaining environment boundary

The original officer includes `killyanzheng.lua` at line6. That file reads the question table and includes the world task header, but declares no `TASK_KILLER_DONUM_yanzheng` value. Its only references set that symbol's task to1 at line75 and to3 at line87. The officer reads it at line96 and writes0 at line202. The ordinary `TASK_KILLER_DONUM = 1108` declaration at `killer_head.lua:42` is a different symbol and does not resolve the verification symbol.

`literal-source-graph.json` records the reachable42 files and literal Include/Import edges from `script/中原二区/成都/npc/捕头.lua`; `reachableMissing` is empty. It includes both original static-script wrappers and the VNG bridge/definitions. The graph record also retains unrelated diagnostic inputs; only `reachable` and `reachableEdges` are used for this conclusion. Dynamic includes, generated assignments, host-injected globals, preloaded scripts, other runtime scripts, and native loader state are outside this graph.

The non-core files were inspected as connector text in `declaration-search-connector-views.json` and `declaration-search-import-views.json`, alongside existing local sources. Some auxiliary mixed-encoding strings contain replacement characters. Those views are explicitly not byte-verified originals and are not suitable for deploying as source. The ASCII identifier references and literal path search establish the bounded inspected-text finding; they do not prove a whole-runtime absence. A Git blob API attempt for a mixed-encoding auxiliary file was rejected as non-UTF-8; no alternate authority or fabricated byte reconstruction was used.

Integration must carry an explicit global-binding observation/provenance for this identifier. Unknown is a capability boundary. If a deliberately isolated new-host Lua environment actually observes the binding as nil, record that observation and preserve `SetTask(nil,0)` through native normalization; identify that environment as new-host behavior rather than proof of the original live global environment. A nonnil supplied binding must be checked against the real task access/state source. No task number is recommended by this audit.

## Warrant source record

`settings/item/quest.txt:321` is the unique GDP `(2,0,338)` row in that full byte-verified file. All raw columns and the exact row byte offset/hash are in `warrant-record.json`.

| Column | Source value |
|---|---|
| Name | 通缉令 |
| Genre/detail/particular | 2 / 0 / 338 |
| Weight / price / maximum stack | 1 / 0 / 1 |
| Small image | `\image\item\other\quest_008a1.spr` |
| Large image | `\image\item\other\quest_008a0.spr` |
| Description | 用来通缉罪犯的令牌，右键单击查看相关信息 |
| Category text | 任务物品 |
| Script | `\script\item\tongjiling.lua` |
| Level / trade column / discard column | 1 / 2 / 0 |

The trade column header describes0 and1 but the row contains2; preserve raw2 instead of inventing its semantics. No warrant-use script was executed or included in the completion module. Neither complete `other.txt` nor `usable.txt` contains this GDP. Part338 alone is not an identity: other.txt contains unrelated records with other detail values.

The officer checks `GetItemCount(2,0,338) <= 0` before `AddItem(2,0,338,1,1)` during acceptance (lines183–185). Completion does not require possession before rewards; it queries after point storage and deletes one with `DelItem(2,0,338,1,1)` only if the count is positive. The last literal1 must be preserved without assigning an unsupported meaning. This source audit does not prove native GetItemCount/DelItem inventory-domain, filtering, failure, selection, callback, or persistence semantics. Those are separate boundaries for any claimed native-equivalent implementation.

## Complete source order for the final turn-in

The original `Task_Finish` is `捕头.lua:195–216`. Preserve execution and ordinary-return/error behavior, not just final scalar values:

1. `GetTask(TASK_KILLER_STATE_ID=1100)`. Only equality to2 enters completion. Otherwise one `Say` rejection occurs and none of the following work runs
2. The success-text `Say(...,0)` occurs **before** reward calls. It is not a success receipt for the whole operation
3. Call `KillerAward()`. Its original body first reads task1110 once for `nLevel`, then twice more for the unused experience expression. The exp modification is commented. It checks room/weight, modifies Money by20000, modifies reputation by10, and calls `tAllAward[17]:giveClause()` in that order. Existing reward evidence supplies the actual draw, item call, Clause3 task0 reset, formatting/GetName suffix, and their native/host boundaries. Room/weight failure makes KillerAward return0, which Task_Finish **ignores**; normal return0 still reaches step4. Actual errors prevent later steps
4. `SetTask(1100,0)` resets quest state; wait for that host call's normal return
5. `SetTask(TASK_KILLER_DONUM_yanzheng,0)` uses the actual runtime symbol. Its unresolved binding must not be invented or skipped
6. `PlayerFunLib:AddTaskDaily(1108,1)`: numeric conversion; `GetTask(1108)`; date observation; optional rollover `SetTask(1108,date*256)`; final `SetTask(1108,localValue+1)`. Preserve both calls and the local snapshot even if a callback changes storage
7. `GetTask(1115)` captures the current total points
8. `GetPointCoefficient()` reads `GetTask(1110)` **now**, computes `floor(level/10)*10`, adds5 only when `level - bucket > 5`, and indexes the source coefficient table. No new level clamp occurs here
9. Compute `oldTotal + 100*coefficient` in source evaluation order; `SetTask(1115,result)` performs the native boundary conversion of the **final sum**
10. `GetItemCount(2,0,338)`; if its result is positive, `DelItem(2,0,338,1,1)`. Its return is ignored. No call occurs for zero/nonpositive count
11. Return implicitly with zero values. This body does not clear1107, remove triggers, clear acceptance time, or clear all saved quest metadata. Such edits would be new behavior

For task IDs1100,1108,1110,1115, the verified `taskid_status.txt` rows1103,1111,1113,1118 all explicitly contain AccessCode0. Task0 is also explicitly permitted by row3. Those configuration facts do not supply a player's current old values or prove loaded runtime configuration. The existing native write boundary includes mission callbacks, conditional named events, and eligible client sync; observers/listeners and their state remain Unknown unless actually supplied. Do not suppress unchanged writes or assume callbacks are absent. A failure at a later call does not establish rollback of earlier calls.

## Point coefficients and final truncation

`killer_head.lua:64–81` has keys20,25,...,95 with coefficients1.0,1.1,...,2.5. The strict `>5` condition yields these normal accepted-level bands:

| Saved level | Table key | Coefficient |
|---|---:|---:|
| 70–75 | 70 | 2.0 |
| 76–79 | 75 | 2.1 |
| 80–85 | 80 | 2.2 |
| 86–89 | 85 | 2.3 |
| 90–95 | 90 | 2.4 |
| 96–99 | 95 | 2.5 |

At level100 the table lookup of key100 has no row; indexing `[1]` errors before the final point SetTask and before warrant query/deletion. On this source path quest reset and daily increment have already occurred. The accepting script permits levels>=70 without an upper bound, so a blanket cap at95/99 would hide this behavior. The source's empty `if nLevelCoefficient~=nil then end` does not guard the preceding missing-table index.

`point-binary64-examples.json` records full17-digit decimals and binary64 bit patterns for source expressions. Examples are calculated without running Lua or GS; they apply to a modern Lua implementation using its usual binary64 numeric representation. The existing native `cvttsd2si` instruction establishes truncation toward zero for representable finite int32 inputs. It does not justify invented overflow, NaN, malformed-type, or older-VM arithmetic behavior.

For level86: old total0→229;1→230;25→254;26→255;27→257;100→330;230→460. This last pair of examples demonstrates why neither early truncation nor decimal rounding is an equivalent rewrite. Level85 retains coefficient2.2, whose binary64 product is220.00000000000003 and truncates to220 from total0.

## Bounded module plan and stopping conditions

1. **Source slice and dependencies.** Keep the exact Task_Finish body, GetPointCoefficient/table, GetTaskDaily/AddTaskDaily, Get/SetActivityTask, and numeric NumberParamTrans branch with original source-span/hash metadata. Bind only their required compatibility functions and already approved reward slice. Do not load the entire unrelated activity/VNG feature library just to obtain four helper bodies; mark slicing/compatibility as new-host integration
2. **Explicit operation context.** Admit a turn-in only with authentic player/quest ownership, current task1100/1108/1110/1115 state, real task0 state when used, loaded access configuration, the verification-global observation, server calendar provider, inventory state, and supported observer dispatch. Missing state is Unknown. A pre-admission capability error is a new-host policy, not a recovered source branch. Once accepted, execute in source order and retain the actual effect prefix on a stopping call
3. **Shared task dispatcher.** Reuse the actual task setter for the Clause3 reset, quest reset, verification reset, each daily write, and point write. Preserve final-double-to-int32 conversion and each old-value/notification boundary. Do not batch these into one synthesized atomic completion or precompute later reads before callbacks
4. **Warrant inventory support.** Import the exact GDP338 source record with weight1 and stack1 into the new host's whitelist. Implement authentic inventory count/delete effects and read them at step10. If native-equivalent behavior is required, GetItemCount/DelItem wrappers and their finite ownership/filtering semantics remain to be established; otherwise document the explicitly new-host operation rules and avoid claiming native equivalence
5. **Durable receipt and focused verification.** Extend the already proposed receipt/operation identity across the entire ordered suffix. Preserve chosen reward and accepted effect prefix across duplicate/reload/error handling. Verify same-day versus rollover (one/two writes), a getter's reset side effect, normal reward return0 continuing, errors stopping precisely, the strict level75/76 and85/86 boundaries, level100 error position, final-sum truncation examples, warrant absent/present outcomes, actual inventory mutation, repeated task0 reset when an observed nil binding is used, observer mutation between calls, and duplicate operation replay. Receipt/storage choices are new-host design, not recovered GS crash guarantees

The source and item metadata gaps are closed except for the verification symbol's original runtime value. No complete turn-in success can be claimed while that value, required saved state/calendar, actual task notifications, or inventory count/delete handlers are unsupported. This audit stops here rather than broadening into the original VM, full native inventory engine, or world database.
