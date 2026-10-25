# Original task progress declarations — not live progress

`task --view progress-declarations` is a read-only composition of the **existing** `GsTaskProgressSourceIndex`, `GsKillTriggerCatalog` and original lexical reference index. It creates no production parser, runtime condition/action, actor callback or new task capability. There are no live counters, kill receipts, trigger registrations, native selected winners, NPC/name/scene joins, or completion claims.

## Full pinned cohort

| Original source cohort | Count |
| --- | ---: |
| Trigger prize declarations | 512 |
| Killer condition declarations | 470 |
| Kill definitions (duplicates retained) | 800 |
| Trigger rows whose parsed type is 0 | 482 |
| Type0 rows with one definition candidate | 464 |
| Type0 rows with two definition candidates | 18 |
| Unsupported nonnumeric Trigger type tokens | 30 |

The source main catalog has **806 lexical references** to these declarations: **416** accept-action Trigger occurrences, **1** finish-reward Trigger occurrence and **389** finish-condition Killer occurrences. None of the 30 unsupported type tokens is referenced by this pinned main catalog. Their full raw names, IDs, cells and order remain in the complete inventory, rather than being discarded or called globally unreachable. The per-main view includes all references in original columns 5/6/7/8 (zero-based), including non-progress references with empty declaration lists, syntax metadata, repeated tokens and all source row candidates. Cancellation semantics are not introduced.

`catalogCounts` describes the full pinned corpus; it is not a count of active triggers or completed objectives for the queried task. Missing main IDs remain `NotFoundInPinnedScope`, not global absence. Every reference has `selectedKillDefinition=null`, including references with a unique source candidate. A source declaration/definition link is not evidence of native table insertion, selection or trigger creation.

## Original Tables ownership is deliberate

The existing `GsTaskSourceCatalog.ProgressSources` cache is constructed from **EffectiveTables**, which may contain explicitly NEW overrides. This view does not reuse that cache. It constructs:

```csharp
new GsTaskProgressSourceIndex(catalog.Tables,
    GsKillTriggerCatalog.LoadFile(Path.Combine(root, "source-kill-trigger.v1.json")))
```

Here `catalog.Tables` is the authenticated **original** table collection. Reference candidates are linked to the typed declarations by exact original row-object ownership (`ReferenceEquals`), not a new name join, an ID-only winner, or a reparsed table. The existing constructor only reads table cells and immutable indexes; it requires no player/task state. All existing typed/source models and numeric parsing behavior are reused unchanged.

A configuration-only override fixture replaces a referenced Trigger's type and a referenced Killer's name/count in the NEW override layer. Existing EffectiveTables metadata demonstrably changes, while the new view's complete `readerResult` retains exactly the same JSON data as the original view for all selected tasks. This guards against accidentally switching to the existing effective cache.

## Exact source evidence and unavailable semantics

Original GS revision: `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `gtask_main.txt`: SHA256 `7cdfe0a965c935fa7805b99f6277025f040a5f49cdcd98eae350f26b4842f926`.
- `gtask_condition.txt`: SHA256 `07142c8fc043276b71d4c61b16cfaadc86f86006f7c07672938e90ecc93af025`.
- `gtask_prize.txt`: SHA256 `2d0886728481f1f28d62b1bb35b8ca5f523c975e0767b7e5edfaa85fa951680f`.
- `gtask_head.lua`: SHA256 `5a6eca0e91455ccaa047e3aea7362813789d733047ce1d39199bdb455f528026`.
- `settings/trigger/kill.txt`: **63,659 bytes**, SHA256 `76b956bed14bb5b14b5423299d73b355f2c1c991264ba53f81995797f8e1084d`, Git blob `aabc2615c8aa400ac35fd0336a11505834ff2afb`.

The existing kill catalog authenticates the wrapper's identity fields, complete decoded source length/hash/Git blob, strict CP936 round-trip, header and 800 numeric definitions. It retains header/non-numeric/empty rows separately, duplicate definitions in physical order, raw target names, IDs, maps, counts and script-reference strings. The existing 31-byte native-name prefix evidence is forwarded unchanged; it does not resolve an NPC or a scene.

Pinned `gtask_head.lua` evidence:

- Lines 683–709 read the four original condition/action/reward columns.
- Lines 1498 and 1898 register Killer and Trigger handlers; 1511–1525 and 1923–1938 show their table dispatch/argument boundaries.
- **`check_kill`, 1251–1253, returns 1. This is not evidence that a kill occurred, a count was reached, or a task completed.** It does not inspect the authored name/count cells.
- **`create_trigger`, 1609–1629, requires task-temp/task-byte state.** It reads the current task ID, reads/increments a task byte, synthesizes a trigger ID using the task ID/count/offset, calls `CreateTrigger`, and conditionally calls `ContinueTimer`. None of those reads, writes, calculations or calls is performed or projected by this view. In particular, the authored third argument is not reported as the synthesized runtime trigger ID.

`runtimeEnabled=false`, `transactionAuthority=false` and `currentProgressAvailable=false`. The original code is inspected as bytes only; no GS/Lua/native handler, gameplay or Host service entry point is executed.

## Evidence and reproduction

- `configuration-inventory.v1.json.gz` retains every 512 Trigger, 470 Killer and 800 kill-definition record, all kill source rows, all 806 ordered linked lexical occurrences, selected direct API outputs and the explicitly NEW override fixture. It is an inspection artifact, not runtime configuration.
- `independent-audit.json` independently reconstructs original rows, integer-status metadata, candidate order, complete names/byte prefixes and lexical source positions; 2,605 assertions pass. It includes exact handler windows as raw Base64 with hashes.
- `query-checks.json` records 100 focused assertions: selected exact adapter/wrapper outputs, override isolation, kill-byte tamper rejection, scoped missing/invalid queries and prior scalar/usable/NPC-motion/map parity. Comparisons of wrapper envelopes omit only the necessarily different adapter build path/SHA; actual reader results and source provenance remain equal.
- A final five-check rebase receipt in `verification.json` verifies exact map4/map7 output parity, the new map4 pin, and selected task920 output after refreshing all three unified preimages from `9813d10462405b66724ea01497f58a6ca794faa5`. The 100-check run above remains explicitly scoped to its earlier scalar/usable base.
- Adapter, baseline adapter and checker builds are standalone references to the captured real integrated Host, not a replacement Host implementation. No full source copy or Host build was made by this lane. `verification.json` records exact referenced Host and adapter/PDB identities and the integration base.

Build `tools/source-configuration-query/HostReader.csproj` and the new `progress-declarations-check/ProgressDeclarations.Check.csproj` with `-p:HostAssembly=ABSOLUTE_REAL_HOST_DLL`. Run the check DLL with absolute `StarterStory/Resources` and output JSON paths; run `audit_source.py RESOURCES INVENTORY_JSON AUDIT_JSON` independently. The integration query checker uses a small packet directory containing `reader/`, `baseline-reader/`, `check/`, `base/`, `overlay/` and `verification/`, plus external source/config input roots. It never builds or starts the Host.

There are no new raw-byte consumers: the original tables/handler are already exactly protected, the existing kill loader validates decoded source bytes rather than JSON whitespace, and the new gzip inventory is binary. No `.gitattributes`, production source, project/resource, preflight or task-admission changes are required.
