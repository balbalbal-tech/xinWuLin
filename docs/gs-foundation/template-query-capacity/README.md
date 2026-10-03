# Explicit NEW template-query capacity profile

The complete original loose `npcs.txt` now successfully creates an actual held
query fragment with **4,672 distinct keys**, using one real managed red-black tree.
Its 4,953 parsed rows include the header, 273 duplicate data rows and seven empty
names. The first value for each key, exact original name bytes, 68 known bytes per
row/name fragment, 296 unknown bytes and the same distinct zero fallback are retained.
The full original loader and entity template initialization are still incomplete.

## Small additive change

Only these three existing production sources change; complete before bytes, exact
unified diffs and before/after SHA-256 values are in `evidence/shared-delta.json`:

1. `IdentityRegistryNodes/Recovered_IdentityRegistryNodes.cs`: adds the explicit
   `New_ForTemplateQuery8192` factory. The old public constructor still selects its
   original recovered-adapter domain of at most 163,840 logical bytes / 4,096 nodes.
2. `IdentityRegistry/Recovered_IdentityRegistry.cs`: adds the same explicitly named
   factory. It uses the existing tree insertion, rotations, recoloring, lookup and
   release bodies unchanged. The old `Recovered_ConstructAt4d4e8a` route stays 4,096.
3. `NpcTemplateQuery/New_NpcTemplateQueryFragment.cs`: adds
   `New_ImportNameRowFragment8192`. The original `New_ImportNameRowFragment` route
   continues to reject requested capacities above 4,096 and rejects the complete
   loose table when invoked with its old maximum. Value/copy/query/cleanup behavior
   and all original source boundaries remain unchanged.

8192 is an explicitly NEW bounded managed profile, not a recovered GS setting or
native allocator capacity. It does not depend on the unrelated NPC2000 instance
pool setting. There is no sharding, substitute dictionary, external factory,
successful callback token or new template-ready permission.

The private index is still a managed ordinal index. Its 40-byte storage does not
claim equivalence to the original template-node layout. Each actual template value
is held separately with its own 364-byte logical extent and knowledge mask. The
original GS unsigned-key / first-value / missing-key semantics are those proved in
`../npc-template-query`; this capacity adaptation adds no original machine-code
behavior or source-field inference.

## Limits and allocation accounting

The new entry accepts an explicit caller limit up to 8,192 distinct keys and an
explicit maximum of `(8192+1)*364 = 2,982,252` logical value bytes. The mandatory
fallback accounts for the extra value. The separate private index is bounded by
`8192*40 = 327,680` logical bytes. Existing cumulative/request bounds and all default
4096 entry points remain unchanged.

Actual full-loose logical state:

- 4,672 actual index nodes: 186,880 logical index bytes
- 4,673 actual values including fallback: 1,700,972 logical value bytes

These are logical adapter budgets. They exclude CLR object headers, references,
nullable-byte knowledge representation, parser buffers, copied input and temporary
copy objects. They are not native allocation statistics.

One isolated .NET 8.0.31 sample in each configuration, under a 512 MiB GC limit:

| Measurement | Release | Debug |
|---|---:|---:|
| Complete loose factory | 22.33 ms | 35.26 ms |
| Current-thread allocation during factory | 30,079,832 B | 30,079,832 B |
| Managed held increment after full GC | 4,883,840 B | 4,883,840 B |
| Process peak working set in entire test run | 68,198,400 B | 71,319,552 B |

Raw measurements are frozen in `evidence/memory-{release,debug}.json`. Input bytes
exist before the measurement baseline. Disposal is measured with the disposed
owner and its diagnostic metadata deliberately still held. Logical live bytes and
nodes become zero; the retained owner metadata and process-wide peak are not
mistaken for per-value memory. These are observations, not portable timing limits,
real-OOM cleanup guarantees or native allocator equivalence.

## Verification

New Debug and Release each pass **11 scenarios / 4,063,518 assertions**:

- Entire original loose input succeeds; every key and first retained row/name is
  checked against an independent byte-hash oracle; every deferred byte is unknown
- 8,192 distinct keys succeed; 8,193-key input fails as a whole and releases all
  previously held private state, returning no owner
- Every byte neighboring relevant 4096/4097/4672/8192 logical budget boundaries
- Deterministic back-half value/index failures, including real loose failures at
  4097 and 4672, preserve cumulative accounting and release actual state
- Ascending, descending and alternating 8192-key trees have valid unsigned ordering,
  actual parent links, red/black invariants and equal black heights; duplicates
  return the same actual node and capacity failure preserves existing tree shape
- Default constructors/factories still reject 4097; ownership, unknown-read guards,
  repeated-disposal guards, first-value policy and shared fallback persist

All original C# test files are copied byte-for-byte and compiled against the **current
three-file overlay assemblies**, including the latest compact NPC implementation:

| Unchanged suite | Debug | Release |
|---|---:|---:|
| IdentityRegistryNodes | 17 / 100884 | 17 / 100877 |
| IdentityRegistry | 18 / 2036600 | 18 / 2036487 |
| NpcTemplateQuery | 18 / 26141 | 18 / 26141 |
| NpcCreationPrefix | 18 / 14929 | 18 / 14929 |

Historical static suites pass separately: 20 node, 26 registry, 29 query and 27
creation-prefix tests. Their original manifests are not rewritten to conceal shared
source changes. The node static proof predates the already-published compact root;
four exact `d9023b30...` root dependency files are retained only in its separate
historical static tree. Current C# regressions keep the latest compact root bytes.

Ten new delta checks validate exact before/after hashes, untouched algorithm/value
bodies, both explicit capacity routes and matching diff evidence. They reject an
unapproved fourth source change or a changed byte within any approved source.
`baseline-files.json` pins 104 source, project, test and historical evidence files to
published `8e61e740bf0b4e922a93d07c01757de9257d13b4`.

Old strict hash commands are therefore historical checks, not a claim that their old
dependency manifests accept the new sources. The aggregate reproduces both proof
domains explicitly. No old test assertion or historical manifest was changed.

## Reproduce

With the approved .NET 8 SDK and Python/objdump/readelf available, from repository root:

```sh
python -B tools/gs_template_query_capacity/run_checks.py \
  --dependency-root "$PWD" \
  --elf /path/to/SO2GameSvrD.decoder-verified.elf \
  --settings /path/to/settings_s.pak \
  --loose-npcs /path/to/approved/loose/settings/npcs.txt
```

For isolated staging, set `--dependency-root` to the published repository. The
preparer accepts only exact before or after bytes for the approved three files and
exact pinned bytes for all others. It creates historical/current trees and every
build artifact beneath root `runtime/gs-foundation/template-query-capacity`. Tests
are outside the server source glob. No versioned source, Git state or source input is
modified by these commands.

This stage contains no worlddb input, original executable/native allocator/Lua
execution, network operation, global startup, property-preparation callback or pool
readiness grant. Numeric template loading is the next independent dependency.

`FILES.sha256` is the exact integration whitelist; runtime, original tables and ELF
are excluded. The parent independently performs whole-server integration verification.
