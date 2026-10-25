# Four unresolved task source gaps

**Result: no authentic source extension was proven in this bounded audit. Keep all four existing plans unsupported; do not invent missing conditions or a `Plate` handler.** This is documentation only, not a global claim that no extension exists anywhere.

## Exact unresolved inventory

Original repository: `balbalbal-tech/gs`, revision `5988037fa7f800370581c30c23d3b12a37655a9c`.

| Task | Main physical line | Finish expression (column 7) | Unresolved source |
|---|---:|---|---|
| 924 | 861 | `7001&6007&6047` | No numeric condition row 7001 in the pinned condition table. |
| 949 | 886 | `6029&7002&6031` | No numeric condition row 7002 in that table. |
| 1007 | 967 | `995` | Condition 995 exists at line 911: type `Plate`, argument `1`; no matching handler registration proven. |
| 1009 | 969 | `1001` | Condition 1001 exists at line 917: type `Plate`, argument `2`; no matching handler registration proven. |

`unresolved-inventory.json` preserves exact main/condition rows, physical lines, raw-row bytes and hashes, file hashes, and the relevant source excerpts. A row hash excludes its line terminator. Existing matches for other Item leaves cannot clear a blocked plan's diagnostics.

## Initialization and mutation evidence

- `script/task/global_task/gtask_head.lua:5–17` imports the core helpers and binds `TABLE_GT_CONDITION` specifically to `settings/gtask/gtask_condition.txt` at line 14. The pinned directory contains five tables, all inspected.
- `script/class/ktabfile.lua:29–50,71–83` stores the supplied filename, delegates cell reads to that filename, searches rows from 3, and returns row number 0 when its numeric search finds no match. Native row-0 behavior was not executed or inferred.
- `gtask_head.lua:1491–1508` declares 16 condition labels, excluding `Plate`. Its lazy cache path at 1511–1526 reads the same condition table. `gtask_data.lua:85–100` bulk-populates the same cache from the same table; its immediate call is commented at 102. These are the only inspected scripts containing the literal cache/type-table symbols.
- Do not infer that every original-runtime lookup safely returns nil: the lazy path populates its cache before the type guard, so later calls can bypass that guard and reach dispatch at line 1525. This static audit establishes neither the native missing-row value nor an observed execution outcome.
- All 15 `script/task/global_task` scripts were authenticated. The separate five-file `script/isolate/functions/gtask` module imports the same head/data readers (`handler.lua:1–3`); no alternate condition supplier was identified. Its module and `gtask_event.lua` registrations are commented in `script/isolate/function_list.lua:11,18`. Commented entries are not proof of observed runtime activation or deactivation.
- `script/system_switch_config.lua:22,64,146–148` contains a `PlateSystem` feature switch and accessor, not a `tGtCondition` handler. Neither the switch nor source text describing equipping/inlaying a plate establishes condition semantics.

## Coverage and limits

46 exact files / 1,721,009 bytes were authenticated by Git blob identity and SHA256. Coverage includes the complete three directories above, the core table reader and direct task helpers, task/access/value registries, world task helpers, isolate initialization, startup configuration, and the selected VNG task-control chain. See `source-pins.json` for every exact path/hash and the bounded directory receipts.

`bounded-scan.json` records 92 literal symbol hits and 123 literal active Include/Import edges, with 40 uninspected targets explicitly retained. This is **not** a complete import closure, Lua parser, runtime trace, native registry audit, or repository-wide absence proof. Alias-based/dynamically generated mutations and other uninspected scripts remain outside the proof. Connector code search returned zero results for known present symbols and was therefore not treated as evidence of absence.

In particular, native `TabFile_*` and Import/VM behavior, the isolate controller, and the active `armory`/`old_sys` registry targets were not inspected. These boundaries prevent a global nonexistence or runtime-impossibility conclusion.

Initial UTF-8 transport loss and one stale-URL HTTP 404 were resolved with freshly supplied directory download URLs. In particular, `gtask_event.lua` authenticates to blob `439fb0ae3f5bed1ac76614511c7c6eb459a8febd`, 5,248 bytes, SHA256 `268b14ba687db15df5b16edb88a926185f39486cb4297a647d74d09e993aa84a`. No guessed byte reconstruction or download credentials are retained in these artifacts.

## Validation and stopping point

Read-only integrity checks pass: all 46 source pins, complete 15/5/5 directory coverage, 1,272 numeric main rows, 1,870 numeric condition rows, 893 Item rows, and the four exact diagnostics above. No Host compilation was needed because no production/build source changed. No GS/Lua was executed; no rows, handlers, plans, shipping bindings, transactions, receipts, or inventory state were changed. The slice stops at this unresolved-source inventory. Further integration requires an authentic exact extension and its initialization/registration linkage, not a plausible substitute.
