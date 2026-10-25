# Task prize target declarations: TaskNext and Rand

**Read-only configuration. No target is selected, accepted, completed or made playable.** `RuntimeEnabled=false` and `TransactionAuthority=false` throughout. Existing shipping admission remains tasks **261/262/263**, with `AcceptItemAvailabilityEnabled=false`. The existing four blocked finish plans are unchanged.

## Gap closed

`GsTaskReferenceIndex` already retains main → prize lexical references but leaves target IDs inside TaskNext/Rand argument cells unlinked. `GsTaskPrizeTargetSourceIndex` adds that missing source-only bridge; it does not create another task runtime or infer a producer/execution graph.

The index preserves:

- Every physical TaskNext/Rand prize declaration, including unreferenced and malformed rows.
- Full raw cells and target/weight token lists, original physical order, repeated tokens, and per-occurrence identities.
- Every matching main-row candidate in physical order. Missing and duplicate targets remain diagnostics; no row wins by position or ID alone.
- Both source-proven main prize columns: zero-based 7 (`acceptActions`) and 8 (`finishRewards`). Every lexical reference survives, including non-target prizes, missing/ambiguous prize candidates and repeated IDs. The existing syntax tree remains an authoring tree, not branch truth or execution order.
- Separate source-document and physical-row hashes. Occurrence identities bind both participating document hashes, anchor row, ordinal, raw token and relevant offset/weight. Caller-byte mutation cannot rewrite constructed rows.

Other prize kinds—including Script/Command—and cancellation columns are not interpreted. No recursive task-chain traversal, reachability, cycles, random-number generator, probability normalization or evaluation is added. A source-reference match is not evidence that the original cache was initialized or any helper was invoked.

## Exact source evidence

Original repository/revision: `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`.

| Source | SHA-256 |
| --- | --- |
| `settings/gtask/gtask_main.txt` | `7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926` |
| `settings/gtask/gtask_prize.txt` | `2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f` |
| `script/task/global_task/gtask_head.lua` | `5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026` |

The production constructor requires all three exact byte hashes before parsing, then strict CP936 round-trip and complete numeric-row shape. Synthetic fixtures have different source paths/origins and no handler-source hash.

`independent-audit.json` preserves exact source text/physical lines:

- `gtask_head.lua:701–709` binds main columns 8 and 9 to action/reward expressions.
- Lines **1631–1638** convert the TaskNext argument with `tonumber` and call `start_task_talk(target,1)` when non-nil.
- Lines **1640–1665** split Rand target and weight strings by `;`, total the weights, make a random draw, scan cumulative weights, and pass the selected nonzero/non-nil target to `start_task_talk`. **None of those operations is executed here.** The source call flag is retained as evidence, not imported as bypass authority.
- Lines **1904–1905** register TaskNext/Rand to those handlers.
- Lines **1922–1947** show lazy prize-cache loading of columns 3..8, handler dispatch, normal `return 1`, and expression substitution. In particular, a handler's nil return is not a source-proven transaction failure, nor is normal dispatcher return proof of successful acceptance.

## Deliberately bounded declaration subset

Target tokens must be positive ASCII-digit Int32 values; Rand weight tokens must be nonnegative ASCII-digit Int32 values, lists must have equal lengths, and the weight sum must be positive and at most Int32.MaxValue. Leading zeros and zero weights remain raw source text. A TaskNext argument is **one token**, never a semicolon list. No whitespace, signs, decimals, Lua expression or native `tonumber` coercion is inferred.

These are NEW safe projection limits, not full native numeric/split/random equivalence. There are no calculated probabilities. `DeclaredWeightSum` is only arithmetic over explicitly supported weight tokens; it is not a random outcome. `ConfigurationSupported` means only that this bounded declaration's syntax/weights and unique raw target links are supported—not that the surrounding expression is valid or executed, or the target is admitted.

Defensive limits: 2 MiB per source document, 4,096 physical lines, 8,192 cell characters per numeric row, original 13/14 main or ten prize cells, and 256 target/weight tokens. Overbudget declarations retain their complete bounded raw lists but expose no truncated target-link list as supported. Missing/ambiguous target rows deny declaration support. The existing expression parser's own syntax limits remain unchanged.

## Exact corpus results

| Domain | Count |
| --- | ---: |
| Main / prize numeric rows | 1,272 / 1,648 |
| TaskNext / Rand declarations | 4 / 21 |
| Raw target tokens / parsed target IDs | 223 / 222 |
| Uniquely linked parsed target occurrences | 198 |
| Target occurrences absent from this pinned main catalog | 24 |
| Fully linked bounded declarations / declarations with diagnostics | 14 / 11 |
| Main lexical references to these declarations | 9 (all accept-action; zero finish-reward) |

All four TaskNext declarations are outside this main catalog: prize IDs **4015/4016/4017/4055** name **1076/1081/1074/1086**. Rand **102** has empty target/weight cells and remains unsupported. Missing targets also occur in Rand **9014/5266/5278/5279/5280/5281**. All **24** missing IDs are retained in `independent-audit.json`; this is not a global claim that those tasks do not exist elsewhere.

The nine referencing main IDs, in physical order, are **46,47,102,258,259,260,61,68,75**. Main102's Rand133 declaration preserves **135 targets**; a runtime action-reference budget of 32 is not misapplied to this separate source list. Unreferenced declarations remain in the complete inventory rather than being discarded or called unreachable.

## Query and reproduction

Additive view, preserving existing view results:

```sh
python tools/source-configuration-query/query.py ROOT task --id 102 --view prize-targets
```

This per-main query exposes all lexical prize references and linked target declarations. `catalogDeclarationCount` describes the complete declaration index; it does not imply all 25 declarations are referenced by that main. The full inventory, including unreferenced declarations, is `configuration-inventory.v1.json.gz`.

Build the real `server-business/Online/Jianxia2.BusinessHost.csproj` and `tools/source-task-configuration/prize-targets-check/PrizeTargetsCheck.csproj` in Release. Run the check DLL with `StarterStory/Resources` and output JSON paths. Run `audit_source.py RESOURCES PROJECTION_JSON AUDIT_JSON` for an independent CP936 byte/row/link audit. Build the existing standalone `HostReader.csproj`; `check_query.py ROOT HOST_READER RESOURCES REPORT [BASELINE_READER]` checks only task views and optionally exact old/new JSON parity.

Verification: actual **71-project Host closure** and checker/standalone adapter builds have **0 warnings / 0 errors**; **11,424** C# configuration assertions and **3,769** independent source assertions pass. Query verification retains exact old/new direct JSON for existing raw/reference/item-link views and all four blocked finish-plan cases; see `query-checks.json`. These are configuration-integrity checks, not broad tests, original GS/Lua execution, gameplay, save migration, network, live task acceptance, inventory, receipts or transactional tests.
