# Source-only finish-consumption configuration plan

**Configuration only: `RuntimeEnabled=false`, `TransactionAuthority=false`.** This does not enable a task, remove an item, debit experience, evaluate live inventory, write a store/receipt, create a transaction, or alter shipping bindings. The existing accept-only Item opt-in and all runtime admission gates are untouched.

## Exact source boundary

Pinned GS revision: `5988037fa7f800370581c30c23d3b12a37655a9c`. `source-evidence.json` records exact file hashes, physical line numbers and source text:

- `gtask_head.lua:693–699` builds the finish **availability** expression from one-based main column 7; line 715 separately retains that raw expression in `data[10]`.
- `gtask_data.lua:345–381` checks task availability first, then invokes `del_item_confirm(data[10])` at line 370. A nil result exits before `DeleteTask` at line 378 and `DoPrize` at line 381. There is no rollback in this source fragment. Availability success is not itself consumption success.
- `gtask_head.lua:1544–1563`: Item calls `DelItem(genre,detail,particular,quantity)` and maps return 1 to true, anything else to nil. Exp compares `GetExp()` with `tonumber(value)`, then calls `ModifyExp(-value)` and returns 1. Other initialized source types reach constant 1.
- `gtask_head.lua:1593–1603` independently substitutes `&` → `and`, `|` → `or`, and digit runs → `check_del_item(id)`. Empty source is true.
- Existing static native evidence in `tools/source-task-configuration/expression-contract/` establishes equal logical precedence and left associativity: both AND/OR table pairs are 1/1 at VA `0x157f700`, native parser `0xf8d179` uses the strict-greater branch at `0xf8d293`. Thus `A|B&C` is `(A|B)&C`, not modern AND-first precedence. No Lua interpreter or original binary is executed here.

**Important state limitation:** source `check_del_item` reads the already initialized `g_GtCondition` cache. This planner authenticates raw table rows; it does not prove that the original availability pass initialized a particular cache entry. A trace assumes the declared source-row leaf meaning and explicitly supplied request results. It is not a simulation of the original cache, native inventory, current experience balance, or a completed task. In particular, synthetic OR fixtures do not establish original availability/cache equivalence.

## Projection and strict unsupported policy

`GsTaskFinishConsumptionPlan.Compile(mainRow, referenceIndex, sourceEvidence)` produces an independent AST and an ordered occurrence list. Leaves are explicitly `ItemDeleteRequest`, `ExperienceDebitRequest`, `SourceConstantTrue`, or `Unsupported`. Repeated IDs remain separate occurrences; no deduplication or quantity merging occurs.

Pinned source evidence requires exact main/condition SHA-256, strict CP936 round-trip, physical-line and raw-cell equality. Every bound row carries its document hash and raw physical-row hash (excluding CR/LF). Every occurrence identity binds source document/path, main physical line/raw-row hash, column, lexical offset, ordinal, token, and condition row hashes/physical lines. Input bytes/cells are copied, so later caller mutation cannot rewrite the plan. Synthetic fixtures use a different explicit origin/path and cannot claim pinned source provenance.

Every branch resolves and validates before any hypothetical trace. Missing/ambiguous rows, unknown types, malformed syntax, stale provenance and budget overruns block the entire plan. This is deliberately stricter than the original unconditional final return 1 for a missing cache entry; missing configuration is never fabricated as success.

`SourceConstantTrue` is restricted to known non-Item/non-Exp labels in `tConditionType` (`gtask_head.lua:1491–1507`). It says only that the destructive helper has no special branch for that initialized type; it does not validate its availability arguments or run Script/Killer/other behavior. In current source, task IDs **1007 and 1009** reference `Plate`, absent from that registry, and remain Unsupported. Tasks **924** (main line 861, `7001&6007&6047`) and **949** (main line 886, `6029&7002&6031`) also remain Unsupported because condition IDs **7001/7002 are absent**. Their resolvable Item occurrences are retained, not dropped.

NEW defensive limits: 2 MiB per source document, 4,096 physical lines, 32 cells/8,192 total characters per row, 512 expression characters, 32 occurrences, 16 nested groups, eight ambiguity candidates. Item requests preserve nonnegative Int32 tuple integers and positive Int32 quantity exactly, without narrowing, aliases, native item lookup, grant admission, or instance selection. Exp requests are limited to positive Int32 amounts; decimal, negative, exponential and other native numeric forms are unsupported rather than guessed. These are configuration-projection bounds, not a recovered native deletion capability.

## Optional hypothetical trace

`TraceAssumptions` accepts an explicit dictionary of occurrence identity → assumed Boolean result. It has no callbacks. Known constant leaves remain true and cannot be overridden. Missing request results are **unknown**, not zero or false; an unknown halts traversal without speculatively visiting the right branch. All supplied keys are validated first; foreign/stale/constant identities are rejected.

Short circuit follows the independent Lua4-style AST. A first assumed Item success followed by a later assumed failure leaves both requests in the ordered trace. These are requests/assumptions, not evidence that any deletion happened; no rollback or atomicity is claimed. A trace result is never runtime or transaction authority, even if true.

## Current configuration inventory

Independent raw-byte Python audit and focused C# projection agree:

| Inventory | Count |
|---|---:|
| Numeric main rows | 1,272 |
| Numeric condition rows | 1,870 |
| Item condition rows | 893 |
| Finish main rows containing Item | 634 |
| Finish Item occurrences | 746 |
| Unique finish Item source IDs | 654 |
| Current finish Item expressions containing OR | 0 |
| Accept Item references | 0 |
| Current Exp condition rows | 0 |

Of 634 Item-bearing main rows, **632** have supported configuration projections and **two** retain missing-reference blockers. Of all 1,272 mains, **1,268** project successfully and **four** fail closed (missing 7001/7002 and two Plate references). None of these projections is runtime admission. `configuration-inventory.v1.json.gz` preserves every main row and every ordered occurrence with provenance. OR and Exp tests are explicitly **synthetic**, not existing task fixtures.

## Reproduce bounded verification

Build the actual `server-business/Online/Jianxia2.BusinessHost.csproj` in Release, then build `tools/source-task-configuration/finish-consumption-check/FinishConsumptionCheck.csproj`. Run that check with the StarterStory `Resources` directory and a temporary output JSON path. It reads configuration bytes and calls pure planning helpers only; it never starts the Host. Run `audit_source.py RESOURCES OUTPUT_JSON` for independent raw CP936 counts and pinned source excerpts.

Focused coverage includes empty versus missing cells, `(A|B)&C` and explicit parentheses, constant-true skipping right Item, later failure retaining prior assumed request, repeated Item occurrences, Exp unknown, unknown/missing/ambiguous hidden OR branches, syntax/reference/depth limits, provenance mismatch, copied input isolation, and complete source/config equality. `verification.json` records the actual build/check result and exact artifact hashes. This is not broad gameplay, original GS/Lua, full runtime regression, rollback, or end-to-end task-completion testing.
