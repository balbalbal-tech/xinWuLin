# Player +5148 / +51c8 owned prerequisites and +52d8 allocation boundary

Authority: static original ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original GS, native library, Lua or database code was executed. This slice adds two independently usable, address-qualified owned managed objects; it does not construct a Player. The enclosing original type names and native `sizeof` remain unproved.

## Independently closed source paths

| Player call | Constructor | Reached functions | Calls / writes / object reads | Represented extent |
|---|---|---:|---:|---:|
| `4d90f2`, this = Player +5148 | `54180c` | 9 | 8 / 20 / 1 | 0x78 |
| `4d9104`, this = Player +51c8 | `80133c` | 3 | 15 / 42 / 0 | 0x100 |

These are highest proved write extents, not inferred class sizes or CLR sizes. The three caller argument setups at `4d90e5..4d911b` are byte-pinned separately. All reached instructions, call order, stores, reads, branches and full bounded function hashes are in `evidence/construction-contract.json`.

### +5148: small child, tree, fresh reset, five scalar stores

`541826 -> 743c20` constructs the owned child at +18: null QWORD at relative 0, then zero DWORDs +c,+10,+8,+14. `541836 -> 4f3ebe` constructs the tree at +48 through the exact previously proved chain `4f620e -> 4f9984 -> {4fcc5e -> 4fe85e, 4fcc78}`. The unchanged published tree representation is reused by exact entry and byte equality. The small child is a local typed representation of exactly the same `743c20` fields; its previous +3a8 wrapper was bound to another owner and is not misused or edited.

Then `54183f` writes -1 at root +8; `541851 -> 743df2` at child +18 **executes separately**. It reads the freshly proved null pointer at `743e02`, skips the nonnull backing `memset` path, and still writes DWORD zero at child+8 (`743e41`, root+20). Finally root +c=0, +10=0, +40=1, +30=-1 are stored at `54185a/65/70/7b`. There are no old-object or unknown-byte reads on the reached path and no native allocation/import call. The null pointer is a real precondition, not a generic successful callback. The internal null-path reset rejects a nonnull pointer.

Final observation: 64 scalar bytes +16 symbolic self-reference bytes +40 unknown bytes. Unknown ranges within 0x78 are `[0,8)`, `[14,18)`, `[34,40)`, `[44,50)`, `[54,58)` (hex). Owner at +0 is unknown. Native padding and later initialization are not silently zeroed.

Fresh normal cleanup `4f3474` has 10 functions, 9 calls, 5 stores, 2 proved reads. It calls tree destruction `4f348e -> 4f33a6` at +48; null root skips nonempty erase. It then calls `4f34c3 -> 743c62 -> 743d86` at +18; null backing skips native delete[] and rewrites the five small fields. The complete cleanup source values remain unchanged. The separate unwind blocks visible inside the bounded function are not mistaken for normal calls, and full native EH routing is not recovered.

### +51c8: five owned dual-sentinel lists

The source loop calls `80135c -> 4b9cfa` exactly five times at `0,30,60,90,c0` (hex), independently proven from its counter, stride and branch. Each exact helper calls `4b9cc6` twice and links head.next to tail and tail.previous to head. The original KNode identity is supported by GOT relocation `1e8a8e8`, GLOB_DAT `_ZTV5KNode` at `1c20bc0`, size32, address point `1c20bd0`. These are symbolic source identities, not process addresses. The ten vtable GOT reads are relocation-supported metadata loads, not reads of prior object fields. The final root stores `801378` and `801387` write null QWORDs +f0 and +f8. These are not evidence of an initialized Player owner.

The unchanged `Recovered_DualSentinelList.Recovered_ConstructAt4b9cfa` is reused after exact constructor byte equality against its published witness. Each owned list has private actual head/tail KNode objects. Guarded views expose identities and symbolic vptr facts without exposing mutation-capable raw lists/nodes. The NEW backing uses a zero node budget because this slice has no insertion operation. Within extent0x100, 96 bytes are scalar nulls, 80 are symbolic self-links, 80 are symbolic KNode vptrs. Bytes at +100 and beyond remain unknown.

Fresh cleanup `4f34d2` has 3 reached functions, 15 calls, 10 stores, no object reads. It iterates lists 4 to 0, calling `4be8c0`; each calls `4b9c6a` for tail then head. Each destructor actually rewrites its owned symbolic vptr fact. A literal zero flag skips the native delete[] branch. Links are not cleared by this source destructor. NEW managed disposal drops owned references, and retained views reject later live access. Nonfresh lists are rejected before any cleanup mutation; this is a deliberately stricter NEW fresh-only API, not a claimed recovered native guard.

## NEW allocation, lifetime and failures

All C# objects/arrays are NEW managed storage, not original allocator/ABI equivalence. No native allocation is reached in these two constructors or their proved fresh cleanup paths. Managed allocation can fail even where the source has no allocation. No partially built root is published. Completion is tracked at child/list boundaries; explicit test faults clean only completed members, reversing source member order. Partially allocated managed wrappers that never complete remain unpublished and GC-owned; their internal CLR allocation/EH behavior is not claimed equivalent to native EH. Completed +5148 cleanup order is tree then small child; +51c8 is last completed list to first, tail then head. The test fault recorder is bounded to five entries, preallocated, and has no user callback.

The default public factories have no external allocation callbacks or fake success tokens. Source metadata can be copied after disposal; it is immutable bounded history, not a live object. Live state and retained child views are guarded. Metadata arrays and observation snapshots are caller-owned defensive copies. Each object stores typed member state and small fixed ownership structures, not a per-byte record array or unbounded audit log. No Player pool is materialized.

## +52d8 is a real next resource boundary

The actual next call is `4d9116 -> 868254`, this=Player+52d8. Root `86826b -> 870704` at +8 first calls `4a27ac` (null backing, zero capacity/count), then `87072b -> f60fc2` with ESI=40. The normal path reads known capacity0, calls `f60f78` on known null backing, then `f61006 -> 1354b00` with 40×8=320 bytes. This is a native allocation boundary, not another empty constructor. Original ELF symbols at 1354b00 include `malloc` / `__libc_malloc`; 13543c0 has `free`, `__libc_free`, `_ZdaPv` and other deallocation aliases. These are exact same-address symbol facts, not a claim about current host-library bodies or allocator behavior.

- Successful return stores backing identity at root+8, capacity40 at root+10, and initializes 40 records, each two DWORDs `(i,i)` for i=0..39. The count at root+14 remains proved zero
- Null allocation return stores null backing; capacity remains zero and the record loop is skipped. `f60fc2` returns a boolean, but `870704` ignores it. Root `868274` still writes null at +0 after the helper returns
- The inline payload at root offsets >=18 is not written by this constructor. Later reset/owner methods must remain separate
- Cleanup `86827e -> 87075a -> 4a27d8 -> f60f78` skips release on null; nonnull reaches `13543c0` (native delete[] wrapper). Its host/global/allocator consequences remain unmodeled

The exact local function bytes and both allocation-result branches are frozen as evidence, not implemented by a callback returning empty success. Recommended next finite slice: review a clearly NEW 320-byte/40-record managed backing adapter, preserving success/null-result profiles and initialization order, then close this resource-owning member and fresh release. Native allocation/hooks, native capacity beyond proven source fields, exceptions/global effects, and ABI representation cannot be inferred from current host libraries. The present slice stops before this dependency and does not install or execute a native allocator.

`541960` owner/reset/resource work and Player `4d95ac -> 80139c` later owner/scalar initialization are separate boundaries. In particular, the latter writes +f0 and DWORDs +100,+104,+108; these are not pulled into the default +51c8 constructor.

## Whole Player frontier and memory discipline

The prior byte-pinned inventory had 48 unresolved initial member positions. These two independent closures reduce that count to 46, with +52d8 next. The previous 23 later local call-site phases and 100 direct root stores still have not been composed into whole-Player construction. The three already proved initial helper positions remain separate from those 46; the string prerequisite continues to use its explicitly NEW standard-semantics profile. No claim that Player is nearly complete is made.

Further grouping requires complete per-entry byte/read/write/resource evidence. One cohort here deliberately stops at a real allocation boundary rather than broadening into gameplay. Whole-Player work should use typed members, compact raw scalar storage/knownness intervals or bit masks, symbolic references, and bounded template-level histories. Native stride0x92e90 does not establish CLR retained/peak heap cost. Measure actual managed costs and choose an explicit budget before any attempted 299-object block materialization. This slice does not alter previously verified modules.

## Reproduce

Use an explicitly selected official .NET8 SDK environment and the original authorized ELF path. From this staging/integrated repository root:

```sh
source "$GAME_DEV_ENV"
export ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python -B tools/gs_player_cohort_5148/verify_elf.py --elf "$ELF"
python -B tools/gs_player_cohort_5148/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerCohort5148/GsFoundation.PlayerCohort5148.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-cohort-5148/bin/tests/Release/net8.0/GsFoundation.PlayerCohort5148.Tests.dll
"$DOTNET" build tests/GsFoundation.CharacterConstruction/GsFoundation.CharacterConstruction.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/character-construction/bin/tests/Release/net8.0/GsFoundation.CharacterConstruction.Tests.dll
"$DOTNET" build tests/GsFoundation.IntrusiveLists/GsFoundation.IntrusiveLists.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/intrusive-lists/bin/tests/Release/net8.0/GsFoundation.IntrusiveLists.Tests.dll runtime/intrusive-regression
python -B tools/gs_player_cohort_5148/check_whitelist.py --published-root /path/to/published/target
python -B tools/gs_player_cohort_5148/test_compiled_mutants.py --output runtime/compiled-mutants-new
python -B tools/gs_player_cohort_5148/prepare_isolated_validation.py --published-root /path/to/published/target --output runtime/isolated-new
```

Serial `-m:1`, default project references, Release are verified. Prior slices and independent parent checks saw unexplained bare parallel Restore exit1 with zero warning/error; this slice does not claim to fix or validate that mode. Never overlap builds using the same output directories. Output/intermediate paths are outside source globs. The isolated output and mutant scripts require new directories and never delete an existing directory.

## Delivery

Frozen new-file hashes and exact unchanged dependency hashes are in `evidence/delivery-whitelist.json`. There are no shared edits; each dependency is checked both locally and against the supplied published root. The scoped checker rejects extra source/test/tool/doc files in this slice. Integration verification belongs outside those four scoped directories. The full original ELF is deliberately not copied into the delivery. Validation includes actual state and all-byte knownness, source call/write order, separate reset operation, defensive ownership, all bounded failure points, fresh-only atomic guards, retained-view lifetimes, static negatives, compiled behavioral mutants, unchanged Character and IntrusiveLists regressions, and a fresh whitelist-only snapshot.
