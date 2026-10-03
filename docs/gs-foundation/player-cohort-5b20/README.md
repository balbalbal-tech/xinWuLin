# Four consecutive Player prerequisites: +5b20, +5cd8, +5cf0, +5eb0

Four independently proved source members now have actual owned state, compact knownness, source-order construction and fresh cleanup. An optional NEW four-member owner constructs them in original order and releases completed members in reverse order. This is not a Player root, ready token, task/inventory system or pool materialization.

Authority: static original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original GS/native/Lua execution or worlddb/worlddb-derived input. Enclosing original class names and native `sizeof` are not inferred from nearby symbols or neighboring member offsets. Only original exported function identity strings are retained where their GOT relocations prove them.

## Independent normal closures

| Player call / offset | Constructor | Local functions | Calls* / stores / object reads | Known / unknown in represented extent |
|---|---|---:|---:|---:|
| 4d9128 / +5b20 | 5100ac | 2 | 1 / 9 / 0 | 28 / 4 in 0x20 |
| 4d913a / +5cd8 | a6396c | 1 | 0 / 4 / 0 | 20 / 0 in 0x14 |
| 4d914c / +5cf0 | 52f1e4 | 13 | 15 / 92 / 2 | 409 / 36 in 0x1bd |
| 4d915e / +5eb0 | db8ddc | 1 | 2 / 6 / 0 | 73 / 3 in 0x4c |

*Call counts include explicit imported memset calls, not execution of any stored function identity. A bulk memset operation counts as one store effect, with its full exact width. Local function counts exclude the unrecovered libc body. Extents are proven highest write boundaries, not class sizes. Observations beyond them remain unknown.

### +5b20

`5100c4 -> 510110`, RSI explicitly zero. The helper writes BYTE +d=0, BYTE +e=1, DWORD +4=0, DWORD +0=0, DWORD +8=0, BYTE +c=ff, QWORD +10=the supplied null argument. Root then writes BYTE +18=0 and DWORD +1c=0. It never reads old object state. Bytes +f and +19..+1b remain unknown. The later helper's nonnull argument use is not a constructed Player identity here.

Cleanup `5100de` calls `510110` with explicit null and repeats the two trailing stores. Its nine actual stores are executed, not skipped merely because final values equal the constructor defaults. Normal cleanup has two local functions, one call, nine stores and no object reads.

### +5cd8

`a6396c` writes DWORD +8=0, +c=1, +10=0, then QWORD +0=null. `a639a2` independently proves the same four cleanup stores in the same order. Both are call-free/read-free. Native extent beyond0x14 remains unknown; adjacent-member spacing is not used to invent padding initialization or class size. Nonnull owner-dependent methods starting at `a639d8` are not included.

### +5cf0: owned null vector and symbolic function table

`52f200 -> 53920a` constructs the child at +150 through `53942e -> 539a78 -> 539d2e -> 539eca`. The last leaf has no object effects. `539a94/9f/ab` then write three null QWORDs at child0,+8,+10. These are held as an actual private typed child with explicit knownness, not a fabricated ready vector or allocated element array.

`52f211 -> 52f3a2`, RSI explicitly null, stores that argument at +1a0 and performs the exact fixed scalar/reset program. It includes WORD +146=2; all other scalar constants in this helper are zero. At `52f68c -> 539292 -> 53950e`, the freshly constructed start/end pointers are read. The null interval passes through `5394d6`, `5394e4`, `539b04`, `539d74`; the latter is a fully inspected call-free/no-object-effect leaf. `53954c` **still executes a distinct end-pointer-null store**. It is guarded as fresh-only in managed code. Passing null as the first argument to the inspected empty helper chain is modeled only because none of its reached instructions dereference it; no general null-method safety is inferred.

The helper zero-fills [17c,1a0) (0x24 bytes at `52f6a8`) and [168,17c) (0x14 bytes at `52f747`). Root then zero-fills [0,a0) at `52f227` before setting ten symbolic function identities at offsets0,10,...,90 (hex), with each adjacent QWORD +8 set zero. It finally stores DWORD +a0=0 again. The exact function symbols/GOT addresses and source addresses are in the contract. They refer to exported `KPlayerSyncCheck` method symbols, but are not C# delegates, native pointers, invoked callbacks, or proof of the enclosing member's original type. No callback body or sync-check gameplay is claimed implemented.

Final unknown ranges (hex): [a4,a8), [c2,c4), [10a,10c), [112,114), [132,134), [14c,150), [1a8,1bc). Eighty known bytes are symbolic function identities; the remaining329 known bytes are scalar/null facts. Raw C# storage is not used as invented pointer bytes.

Fresh cleanup `52f382 -> 539224` at +150 closes eleven local functions, ten calls, five proved object reads and zero object stores. The interval destruction chain is empty. `539448` reads capacity/start nulls and performs literal 0−0 arithmetic; `539ad0` sees null and skips the nonempty native-deallocation branch to `539d52`. Allocator destruction ends at the inspected call-free leaf `539d48`. A nonfresh vector is rejected before managed release; general range destruction/free is not faked.

### +5eb0

`db8ddc` writes two null QWORDs +0/+8, DWORD zeros +44/+48, then zero-fills [28,41) with length0x19 and [10,28) with length0x18. Bytes [41,44) remain unknown. Cleanup `db8e4c` has an independently pinned matching four-store/two-memset sequence. No prior object read, allocation, owner dereference or native resource release occurs on these paths.

## Imported memset boundary

All seven constructor/cleanup memset call sites are separately checked for this offset, byte value0, and exact length. PLT44b268 is resolved to its real GOT relocation for `memset`. The native libc body/provider/global/exception effects are not recovered. Managed code executes explicit bounded NEW zero-write semantics over the proven intervals. It never calls the original library, assumes adjacent padding is zero, or accepts an unknown external call as a successful no-op.

## Actual ownership, source programs and failures

Each member owns a bounded byte array for scalar storage and a packed ulong knownness mask. A CLR-zero byte is unknown until a proved store sets its bit. +5cf0 also owns one typed three-pointer child and ten symbolic function slots. Source-specific C# store programs are frozen compile-time data generated from independently verified ELF effects; applying them mutates actual owned state. Source metadata histories are defensive on-demand copies, not the state itself or an unbounded per-instance log. Internal helpers use the unique Player5b20 prefix to coexist with all GS sources in the full-server assembly.

Public address-qualified member factories support independent ownership. `New_OwnedPlayer5b20Cohort.New_ConstructConsecutivePrerequisites()` adds only convenience ownership of these four members. Its returned member references are borrowed for observation; attempting to dispose one separately is rejected before mutation. Cohort Dispose preflights all completed members, then cleans +5eb0, +5cf0, +5cd8, +5b20. Retained member/vector views reject live access after owner disposal. Independent member Dispose is idempotent. Physical managed buffers are cleared/dropped as an explicit NEW policy after the proved source cleanup effects; this is not a claim that native destructors clear unknown bytes.

NEW CLR allocation/exception behavior is not native ABI/allocator/EH equivalence. The source paths here perform no native allocation and reach no native free. Managed representation allocation may fail. No partial member or cohort is published. Deterministic tests inject a fault before stores or after every source store in each member. A partially initialized vector receives no fabricated completed destructor; once all three constructor pointer stores complete, the proven fresh-null cleanup is available on a NEW failure route. Previously completed members are cleaned in reverse source order. Complete native EH routing and source exception tables remain unimplemented.

Tests also mutate already known scalar bytes, execute cleanup separately and verify actual rewrites, so an implementation that merely reports a cleanup history cannot pass. Vector nonfresh preflight failure preserves all four members. Function identities remain descriptive immutable metadata with no Invoke API.

The serial test loop measures allocated bytes for a small four-member NEW cohort after warmup and enforces a documented NEW test ceiling of16KiB per cohort. This is a measured CLR allocation metric, not native sizeof, retained/peak heap analysis, or authorization to multiply it into a Player pool. Source scalar storage totals573 bytes, with88 bytes of knownness masks plus typed references and normal CLR overhead. No 0x92e90 root array is allocated.

## Remaining Player boundary

Four initial positions are closed here, reducing the prior45 unresolved initial-member positions to41. The whole Player root, previous23 later local call-site phases, and100 direct root stores are still not composed. Source call `4d99db -> 510db4` at +5b20 remains a separate later phase. Next initial call is `4d9170 -> 4ffd78` at +5f00, preserved from the original ordered inventory. This slice does not silently expand into those methods or gameplay.

Constructor-unwind call-site bytes prove the four cleanup entry identities and this offsets (`4da11d`, `4da0fe`, `4da0df`, `4da0c0`), but do not establish complete EH routing. Evidence differentiates reached normal paths from nearby unwind blocks. Whole-Player/pool materialization remains pending; further grouping requires independent byte/effect/resource proof.

## Reproduce

From the delivered root, explicitly select the authorized official SDK environment and original ELF:

```sh
source "$GAME_DEV_ENV"
export ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python -B tools/gs_player_cohort_5b20/verify_elf.py --elf "$ELF"
python -B tools/gs_player_cohort_5b20/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerCohort5b20/GsFoundation.PlayerCohort5b20.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-cohort-5b20/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5b20.Tests.dll
python -B tools/gs_player_cohort_5b20/check_whitelist.py --published-root /path/to/published/target
python -B tools/gs_player_cohort_5b20/test_compiled_mutants.py --output runtime/mutants-new
python -B tools/gs_player_cohort_5b20/prepare_isolated_validation.py --published-root /path/to/published/target --output runtime/isolated-new
```

Release serial `-m:1`, default project references are tested. Bare parallel support is not claimed; previous parent verification saw unexplained Restore exit1 with zero warning/error. Full-server integration is a separate parent check. This BCL-only slice has no shared C# edits/dependencies, so no old C# regression run is invented. Outputs/intermediates are outside source globs; mutation/snapshot scripts require new paths and never delete directories.

The strict whitelist pins every new file and three unchanged static dependencies with equal old/new hashes. It rejects extra files under the four scoped source/test/tool/doc directories; integration reports belong outside those scopes. The ELF remains an external authorized input. Validation includes all-byte/partial-write knownness, current held values, pointer/function identities, real scalar and vector reset operations, independent cleanup effects, source-order ownership and failures, lifetime/defensive copies, static negative cases, compiled behavioral mutants and a fresh whitelist-only build/test snapshot.
