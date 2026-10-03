# Owned NPC template-query fragment

## Delivered boundary

The executable component owns a bounded template-value collection, performs exact
uint32 existence/name queries, preserves the first value for a duplicate hash, and
returns the same distinct zero fallback on every miss. It imports only the original
row/name fragment from explicit plaintext GS table bytes. It does **not** run or
claim completion of `KNpcTemplate`'s full loader, global startup, or NPC template
initialization. All three public completion properties remain false.

Release and Debug each pass **18 scenarios / 26,141 assertions**. The independent
static suite passes **29 tests**, checking 31 complete pinned ELF function bodies.
The 13 unchanged dependencies match published commit
`ea594bb43518241f8c7d57d54102551237be00f5`. No shared source was edited.

The full package table succeeds: 3,863 parsed rows including the header, 3,811 held
keys, 44 duplicate data rows, seven empty names, and no overlong names. All resulting
keys, original name bytes, retained first-row values and numeric unknowns are checked.

The full loose table has 4,953 parsed rows including the header and 4,672 distinct
keys, with 273 duplicate data rows and seven empty names. The current private RB
backend supports at most 4,096 keys. This input therefore **fails as a whole** at the
capacity boundary: it returns no owner and releases all 4,096 private nodes and
4,097 held values (including the fallback). It is never silently truncated. Parsing
capacity and held-key capacity are separate. The instance-pool NPC2000 setting is
unrelated and is not used to reduce template kinds. A later capacity adaptation is
needed for complete loose-table success; the published registry limits are unchanged.

## Source and exact queries

ELF SHA-256:
`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`.
`KNpcTemplate` is supported by its destructor symbol and `g_NpcTemplate` by its
global symbol. Other method names in this component are explicitly recovered names.
Objdump's nearest-symbol suffixes are not treated as original method identities.

- Existence: `5d7a66 -> 5d7e3c -> 5d8830 -> 5d9394`. The search uses the exact
  `45d3a8` unsigned DWORD comparator. Lower-bound results require an equality check;
  existence compares the final iterator against the same manager's end sentinel.
- Value: `5f816a` uses that same search. A hit obtains the node pair at `+0x20`, then
  adds four bytes, so the actual template value starts at node `+0x24`.
- Miss: the function returns manager `+0x60`. The explicit loader fragment at
  `5f6f4f` zeroes exactly `0x16c` bytes there. The NEW fragment privately establishes
  this actual owned value; no caller-provided “initialized” boolean is accepted.
  Receiving the fallback does not make an absent template present.
- Name query: `5f8128 -> 4b306a(mode 0) -> 5f816a`. Original bytes are retained.
  ASCII letters are lowered; high bytes are signed for the wrapping hash. There is
  no Unicode conversion or slash normalization. The name hash and row number differ.
- Publication: `5f7d16 -> 5fe38a -> 5fe658` performs unique insertion. Its duplicate
  branch at `5fe87f` returns the existing node and false; no value is overwritten.
  The loader's caller also performs no mapped-value overwrite after this return.
  This first-value rule belongs to this template container. It does not alter the
  identity-registry caller's separately proved index overwrite at `4caaf3`.
- On an actual native insertion, `5fed84` calls the imported rebalancer before
  `5fed99` increments count. Native allocation, hooks, libstdc++ bodies and unwind
  have not executed. The existing tested NEW managed RB implementation is reused
  privately as an index; its 40-byte node is not a native template node.

## Actual held values, copy and unknowns

Each template value owns its own `0x16c`-byte logical representation and knowledge
mask. The bounded represented value is not a claim about the manager's native
`sizeof`. A private index contains NEW ordinals into these independently owned
values. No mutable registry entry is exposed, and query values have no public
constructor or setter.

`New_ImportNameRowFragment` copies the input and uses the existing `KTabFile` parser.
The input form must already be confirmed plaintext; source-file selection and
pre-transformation remain the established separate configuration contract. It then
applies the witnessed row/name subset:

1. Start at source row 2
2. Read column 1 with capacity 128; skip empty names and names longer than 63 bytes
3. Copy 64 name-buffer bytes using the source padding/termination semantics
4. Calculate the exact name hash and retain the original row DWORD
5. Import with the witnessed unique-key rule into the private held collection

This is explicitly a NEW partial import composition, not the whole original loader
with intermediate calls treated as successful. Existing candidate lists are not
accepted as a substitute. Inputs have an exact SHA-256 provenance, and every key can
be traced to its retained original name bytes and row.

For imported rows, bytes `[0,0x44)` are known: four row bytes plus the 64-byte name
buffer. Bytes `[0x44,0x16c)` are **296 unmodeled bytes**, not proven source-unwritten
padding. The original temporary's initial zeros cannot replace the later numeric
loader writes. `ReadByte` returns null for these fields; `ReadDword` reports unknown
with no numeric value, and `RequireKnownDword` throws before a consumer can use one.
The fallback is different: all 364 bytes are known zero from its own explicit
memset fragment. Results separately report `FoundInFragment`.

`Recovered_TemplatePairCopy` closes the finite `5fe23c` and `5fe2e4` value-copy
semantics: a four-byte key plus exactly 364 value bytes. It preserves each unknown
through both copies. Inputs and output snapshots are independently owned. The copy
object cannot be used to inject values into the query owner. Native pointer values
are never synthesized.

## Limits, failures and disposal

All limits are NEW: 8 MiB plaintext input, the established parser's 1,000,000-cell
bound, 100,000 rows, and 4,096 unique held keys. Value storage has an explicit budget
of at most `4097 * 364 = 1,491,308` logical bytes, including the mandatory fallback.
The private index separately uses at most `4096 * 40 = 163,840` logical bytes.
These counts do not estimate CLR heap use, reference arrays, knowledge masks,
temporary pair copies, parser buffers, wrappers or object headers.

The value and its copy metadata are allocated before insertion into the private
index. Successful publication of a value is followed only by bounded value-type
updates and assignments. The factory result is a readonly struct; no result-object
allocation is required after owner publication. Only a completely imported owner
can escape. Ordinary validation exceptions propagate. Deterministic value/index
request failures and budget failures clean up the private held state and return
no owner, with an immutable accounting receipt. A value constructed before a failed
index request is included in cumulative/peak value accounting and is released.
No counter or successful-allocation history is refunded.

Tests cover every failure ordinal in a four-key fixture and every byte budget from
zero through its neighboring success boundary, duplicate insertion at capacity,
all uint32 query/key-copy boundaries, wrong owner, repeated disposal, use after
release, and input/output aliasing. Cleanup is explicitly NEW owner cleanup;
neither the original outer destructor nor native unwind is claimed. Real CLR OOM
does not have a universal receipt/retry guarantee, particularly before an owner
exists or if cleanup itself throws. No failure is hidden by an empty catch.

## Next concrete dependency

The instance creation prefix is still stopped before `5ad3f6`. This query component
does not change the root or resume that prefix. Next steps are finite:

1. Adapt capacity to hold the complete 4,672-key loose profile without altering old
   registry limits or silently reducing template kinds
2. Close `KTabFile` integer getter `f5afd8` (actual vtable slot `+0x50`, distinct from
   the already implemented INI getter), then individual proved numeric loader fields
   and defaults, preserving the same held value/knownness
3. Only then attach `5ad46a`'s root `+0x1380` store and the initial row/subworld gates
   with explicit meaningful subworld observations. The next actual entity call is
   `5ad566 -> 5a9844 -> 606d74`: attribute preparation is not the existing reset and
   cannot be skipped. Its owner/tree/event operations and two separate global-frame
   reads need their own evidence and same-instance implementation

No worlddb, original GS/native/Lua execution, socket, activation, template-ready
token or pool permission is part of this slice.

## Reproduce after integration

From repository root with the installed .NET 8 SDK and `objdump`/`readelf` available:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
export GS_SETTINGS=/path/to/settings_s.pak
export GS_LOOSE_NPCS=/path/to/approved/loose/settings/npcs.txt
export GS_DEPENDENCY_ROOT="$PWD"
export DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2
python -B tools/gs_npc_template_query/prepare_test_input.py --settings "$GS_SETTINGS"
python -B tools/gs_npc_template_query/verify_elf.py
python -B tests/GsFoundation.NpcTemplateQuery/test_elf_verifier.py
dotnet build tests/GsFoundation.NpcTemplateQuery/GsFoundation.NpcTemplateQuery.Tests.csproj \
  -c Release -p:UseSharedCompilation=false -m:1
dotnet runtime/gs-foundation/npc-template-query/bin/tests/Release/net8.0/GsFoundation.NpcTemplateQuery.Tests.dll \
  "$GS_LOOSE_NPCS" runtime/gs-foundation/npc-template-query/pack-npcs.txt
```

Repeat the build/run with `Debug`. For isolated staging, run `prepare_dependencies.py
--dependency-root /path/to/published/repository` and set the build property
`GsFoundationDependenciesRoot` to its generated runtime dependency `server/GS`
directory. Both production projects and unchanged dependencies put bin/obj beneath
root runtime before SDK imports. Tests remain outside the server source glob.

`FILES.sha256` is the exact integration whitelist. Runtime files, extracted original
tables, packages and the ELF are excluded.
