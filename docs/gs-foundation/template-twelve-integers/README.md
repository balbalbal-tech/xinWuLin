# Held NPC template twelve-integer fragment

This independent NEW entry holds the first twelve evidenced integer fields in actual owned template values. It uses the already published, explicitly NEW digits-equals-tail conversion where needed. The original full loader, later map insertion, template application, global startup and actor readiness remain incomplete.

## Entry and held state

```csharp
New_TemplateIntegerBuildResult
New_NpcTemplateQueryFragment.New_ImportTwelveIntegerFragmentWithAsciiEqualsTail8192(
    byte[] confirmedPlainTable,
    Recovered_TableInputForm inputForm,
    New_TemplateQueryLimits limits,
    New_TemplateObservationLimits observationLimits);
```

The old 4096 and 8192 name/row entries and the strict first-integer entry retain their signatures and complete import-body behavior. The new entry requires an explicit independent observation budget. It returns an owned fragment only after all eligible rows have completed this bounded import. Failure returns no owner, the NEW refusal reason, and separate source-value/index and observation cleanup accounting.

Each retained Value holds its own twelve-element array of readonly value-type records: SourceRow, SourceColumn, TemplateOffset, StoreWidth, SourceCellStatus, ParsedValue and Route. New_CopyInitialIntegerObservations returns a copy; no external mutable collection is accepted or exposed. The specific zero fallback and legacy fragments have no fabricated getter records. Release drops the actual held array reference. Copies already returned to callers remain independently owned.

FirstIntegerContinuationAddress remains the historical first-store boundary 5f7122. The new TwelveIntegerContinuationAddress is 5f73e0. Availability describes a fragment, not a complete source template.

## Exact source order and knowledge

The unnamed loader at 5f6eec invokes KTabFile vtable +50 with caller default 0 in this order. Source return statuses do not choose branches; output values supply the stores.

| Source column | Template offset | Store width |
|---|---:|---:|
| 2 | +44 | byte |
| 3 | +4c | byte |
| 4 | +4d | byte |
| 5 | +48 | DWORD |
| 6 | +4e | byte |
| 7 | +4f | byte |
| 8 | +50 | byte |
| 9 | +51 | byte |
| 10 | +54 | DWORD |
| 13 | +60 | WORD |
| 14 | +62 | WORD |
| 15 | +64 | WORD |

Stores use the low source-width bits, including negative and out-of-game-range values; there is no game-range clamp. The 21 integer bytes plus the proved 68 row/name bytes make **89 known bytes within the bounded represented 364-byte value**. The other **275 bytes remain unknown**. The earlier temporary memset is not used to label them final zeros.

Every eligible duplicate name/hash also executes all twelve numeric reads before the private first-value retention test. Numeric refusal on a duplicate therefore aborts and cleans the whole unpublished import. A successfully parsed duplicate does not allocate another held observation array or replace the first retained value/provenance.

Source name filtering alone is retained: empty and over-63-byte names are skipped. No additional comment-row, HP, duplicate or bad-number filtering is introduced. The source table bytes and names are unchanged.

The next column 16 string call at 5f741b and parser 4b3a3a at 5f7431 are unexecuted. The original map insertion at 5f7d16 remains later. The previously established nonoverlap of later *direct local destinations* is not a claim that every unclosed callee preserves this prefix.

Exact instruction bytes and four function spans are reused, hash-pinned, from [the first-field proof](../template-initial-integers/README.md). test_contract.py decodes those bytes afresh and checks the full twelve-column arguments/stores and negative instruction mutations. It neither executes nor emulates the original program. source-contract.json records the new implementation boundary separately; historical proof/manifests remain unchanged.

## Conversion provenance and actual tables

The strict and NEW routes are the published [Tab equals-tail contract](../tab-ascii-equals-tail/README.md), not identification or reconstruction of the deployed libc. Each field records the route it actually used. The bounded aggregate compatibility-read count also includes successful duplicate-row reads, while retained per-value observations describe only the first value.

Actual sources:

- settings_s.pak SHA256 3a738f52b39a45d730f98fe87464702c43b441109f93cafc7a4e1309185e5cb0
- Extracted settings/npcs.txt SHA256 2d61bb7a0cddbacbc56c52c9dc8982565e6442e7535e544da6412a59b5f2196a
- Loose settings/npcs.txt SHA256 914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47

Complete Pack succeeds with **3811 actual held keys**, 3855 eligible rows, 44 duplicates and **46,260 getter reads**. Exactly row 6 columns 3/4 take the NEW route for raw bytes 34 3d 48 e1 61 and yield 4.

Complete loose input is genuinely attempted and refused at **row 4948 column 5**, whose unchanged text is **50000000000**. The factory releases the **4666 earlier unique held values and observation arrays**, the fallback and all private index nodes. No partial owner is published. This refusal is the managed signed32 domain boundary, not a claim that the original GS/libc necessarily failed. No wrapped/clamped HP policy is invented.

## Ownership, failure and memory

The temporary twelve-record workspace is fixed-size stack storage. After all reads and duplicate selection, the new entry checks value and observation budgets, allocates all required owned value/observation metadata, and only then asks the actual private RB index to insert. It reuses the approved NEW 8192 tree adaptation, not an original template-node layout. No required result-object allocation occurs after success publication: the result is a readonly record struct.

Deterministic value, index and observation request faults have distinct boundaries. An index refusal releases the just-allocated value/array as well as earlier private values. A thrown index exception releases the not-yet-adopted value and propagates before outer cleanup. The tests cover every request in a 20-value fixture, a late duplicate numeric error and a real-table late observation fault. These are managed cleanup semantics. They do not claim native allocator/unwind equivalence or a universal receipt/recovery guarantee under arbitrary CLR out-of-memory failures.

Memory categories are intentionally separate:

- Source represented value budget: 364 logical bytes per value, plus one fallback
- Private NEW index: its existing 40-byte logical node budget
- NEW observation payload: 12 × 7 × 4 = **336 bytes per retained value**, bounded independently to at most 8192 arrays; no fallback observation allocation
- CLR arrays, object headers, references, parsing temporaries and allocator overhead: measured separately, not covered by native/logical byte claims

The held Value now has an optional observation-array reference, including in legacy mode; legacy factories allocate no observation arrays. Whole-factory memory measurements therefore include shared-object metadata and parsing/runtime costs, not merely the 336-byte payload. Per-configuration measurements are in evidence/memory-*.json. The bounded current accounting reports attempted/successful requests, cumulative/peak/live payload and compatibility reads. Normal disposal clears live payload; cumulative history remains bounded scalar accounting.

## Shared delta and reproduction

Only server/GS/NpcTemplateQuery/New_NpcTemplateQueryFragment.cs changes. Its exact before SHA256 is 56d3ffc059fcc07d0b3923c8bf23d99123a5a71522d1ad3caeb97b194d16d4b9. The complete before file and exact diff are retained. KTab, INI, parser, registry, pair-copy, source data and old C# assertions stay hash-pinned to published ddc7e7f8e0b05bcaf171acba61fad55b79d68eb7.

The original strict delivery manifests remain historical evidence. They are not rewritten to make changed current source pass. The compatibility bridge checks the exact single-file delta, then runs unchanged name-query, capacity, first-field, strict-Tab and equals-tail assertions against both before/current assemblies in Debug and Release.

```sh
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python -B tools/gs_template_twelve_integers/run_checks.py \
  --dependency-root "$GS_REPO" --elf "$GS_ELF" \
  --settings "$GS_SETTINGS_PAK" --loose-npcs "$GS_LOOSE_NPCS"
```

The delivery check reads this fragment's FILES.sha256 under docs (or sparse-staging root); it validates manifest-selected paths, not every unrelated server source in a full checkout. Tests also run inside an isolated complete-checkout candidate. All builds and generated evidence use runtime. Validation logs distinguish the actually run commands and results. No original GS/native/Lua code, worlddb, credentials, network service or whole-template importer is executed.

## Frozen verification

- Installed-layout new suite: Debug and Release each **21 scenarios / 1,638,488 assertions**
- Static code-byte/argument/write-set, exact delta and negative checks: **32 passed**
- Unchanged old suites, each historical/current and Debug/Release: query **18 / 26,141**; capacity **11 / 4,063,518**; first field **17 / 2,718,597**; strict Tab **14 / 39,023**; equals-tail **16 / 224,854**
- **22 builds**, all zero warnings/errors
- The isolated installed-layout candidate included all **203 current managed server source/project files (135 C# sources)**, required test/proof files and external read-only fixtures. It excluded generated preexisting bin/obj and Godot artwork; its generated test/build footprint was about 17 MiB

The new observation arrays measured **360 CLR bytes each** for 336 payload bytes on .NET 8.0.31. Full Pack observation payload is **1,280,496 bytes**; source represented values/fallback are **1,387,568 logical bytes** and the private index is **152,440 logical bytes**. Whole-factory and held managed-memory measurements differ from these budgets and are retained separately for each configuration.
