# Player +52d8: explicitly NEW owned 40-record backing adapter

This finite prerequisite provides an actual owned 320-byte managed resource, 40 source-ordered `(i,i)` records, explicit current header provenance, and real NEW clear/drop release. The original allocator, TCMalloc/global hooks, native ABI, and exception behavior remain outside the recovered implementation. The public factory is deliberately `New_OwnedPlayer52d8.New_ConstructWithManagedBacking()`, profile `NEW_MANAGED_PLAYER_52D8_40_RECORDS_V1`. No ready-Player facade or native successful callback is supplied.

Authority: original static ELF SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. No original GS/native/Lua was executed, and no worlddb or worlddb-derived data was read. Original enclosing type and native `sizeof` remain unproved. The byte-pinned earlier cohort contract is an unchanged dependency.

## Exact caller and local normal closure

`4d9116 -> 868254`, RDI=Player+52d8, verified with all caller setup bytes `4d9109..4d911b`.

1. `86826b -> 870704`, this=root+8
2. `87071a -> 4a27ac` writes null QWORD at root+8 (`4a27b8`), DWORD capacity0 at +10 (`4a27c3`), DWORD count0 at +14 (`4a27ce`), in that order
3. `87072b -> f60fc2`, ESI=40. The read at `f60fd5` observes the just-written capacity0; unequal-to40 goes to `f60ff5 -> f60f78`. This fresh-null backing read skips free and all field stores
4. `f61006 -> 1354b00`, RDI=40×8=320. This is an explicitly unrecovered allocator boundary. Original ELF aliases at this address are `malloc` and `__libc_malloc`; these names do not establish implementation equivalence to the current host library
5. `f61012` writes the returned pointer identity at root+8. If nonnull, `f61028` writes capacity40 at root+10 and the loop writes two DWORDs for every i=0..39: backing[i×8]=i at `f6104c`, then backing[i×8+4]=i at `f61066`
6. `f60fc2` returns a boolean. `870730` unconditionally jumps to its epilogue without testing the result. Only after that helper returns does `868274` write null at root+0

The root null write is not moved before child construction merely because a CLR reference initially contains null. The source constructor represents only 24 bytes of root fields. Offsets >=24 remain unknown; no adjacent-member subtraction is used as `sizeof`, nor is the later inline payload/reset fabricated.

### Separate source boundary-result profiles

The static checker walks both possible **assumed allocator return values**, without interpreting or executing its native body. It does not claim to have proved which failures the actual allocator can produce.

| Assumed allocator result | Reached local functions | Local calls | Stores | Proved object reads | Allocation boundaries |
|---|---:|---:|---:|---:|---:|
| nonnull owned identity | 5 | 4 | 86 | 125 | 1 |
| null | 5 | 4 | 5 | 4 | 1 |

Success has 6 root/header stores and 80 backing stores; all 320 requested backing bytes become source-known. The null profile still writes returned null at root+8 and eventually root+0, leaves capacity/count at their constructor-proved zeros, has no backing, and returns helper boolean0 which the caller ignores. This is evidence, not an implementation that silently returns an empty object when managed allocation fails.

The executable byte-level verifier has explicit stack/register/object/backing domains, strict known-byte reads, bounded call/instruction budgets, exact pointer/byte bounds, reached-branch traces, and explicit native allocation/release boundary records. The original allocator/free bodies are never called. The full reached instruction paths, all local function byte hashes, ordered stores, reads, branches and same-address aliases are frozen in `evidence/construction-contract.json`.

## Source cleanup and NEW release

`86827e -> 87075a -> 4a27d8 -> f60f78` forms four reached local functions and three local calls. On nonnull backing, `f60f9a -> 13543c0` is the release boundary, with original aliases including `_ZdaPv`, `free`, `__libc_free`, `cfree` and other operator-delete variants. After that call returns, source writes pointer null at root+8 (`f60fa3`), capacity0 at +10 (`f60fae`), count0 at +14 (`f60fb9`). This profile has two proved reads, one release boundary and three stores. The null cleanup profile has one read and no release or store. Root+0 is unchanged by cleanup.

The adapter implements a separately declared NEW release policy:

1. Validate this complete owned profile before any mutation
2. Actually clear the private managed 320-byte array
3. Actually drop that resource's backing-array reference and invalidate its live handle
4. Clear the root's typed backing reference, capacity and count in the three source-local store positions, with their current provenance

Clear, drop and each later field store are separately recorded in a bounded summary with execution order 1..5. These records are not evidence of native free/global effects. Retained resource handles reject live access after release. A current immutable header snapshot remains available after disposal and explicitly records the released pointer/capacity/count origins. A prior caller-owned byte copy is independent storage; the adapter does not pretend to revoke it. Dispose is idempotent and serial/caller-synchronized. No concurrent lifetime or native exception guarantee is claimed.

## Actual managed state, knownness and failures

Each instance has one private byte[320], a typed backing object, a monotone initialized-DWORD frontier, and a few header/provenance/phase fields. Only completed DWORDs are source-known. Physically zeroed CLR backing and physically null CLR references are not automatically source-known. Intermediate test observations demonstrate unknown root+0 until its final source store and unknown unwritten backing bytes even when their physical bytes are zero. Final records use explicit little-endian writes/reads matching this ELF.

The NEW public factory returns only after all source-success-profile local initialization is complete. CLR allocation/initialization exceptions propagate; no partially built root is published and no CLR failure is called the original helper's return0. If any managed backing was obtained, failure cleanup actually clears and drops it. This cleanup is marked NEW, without inventing source field writes or recovered native EH routes. The default API accepts no arbitrary allocator/cleanup callback. A sealed internal friend-test recorder supplies only deterministic failure points; it is not a production allocation hook.

There are 87 tested boundaries: before any source field writes, after initial header writes/before allocation, after NEW allocation/before pointer store, after pointer store, after capacity store, after each of 80 DWORD stores, before root null, and after root null/before publication. A separate deterministic `OutOfMemoryException` test demonstrates the NEW exception policy; it does not intentionally exhaust host memory. Failure recorder buffers are bounded and preallocated; snapshots exist only on the test path. A pending resource allocated before the source pointer store is still owned and released if construction fails.

Public source mapping snapshots are fixed-size, generated on demand, with uniquely qualified helper `Player52d8SourceFacts`. No unbounded per-object audit log or giant Player layout is allocated. All new internal names are unique in the whole-server namespaces. There are no changes to existing factories or other slices.

## Remaining boundaries

`86829c` later owner/reset work, the inline member payload, gameplay and Player root composition are not implemented. Native usable allocation size, allocator capacity/overhead, TCMalloc/global hooks, native deallocation behavior, native exceptions and full unwinding remain unknown. The proven request320 and source capacity field40 do not imply native allocator usable capacity320. The profile flags preserve these distinctions.

This adds one explicit NEW resource-backed prerequisite after the two-member cohort, leaving 45 initial member positions unresolved in the prior inventory. The previous 23 later local call-site phases and 100 direct root stores still are not composed into a Player. Native stride0x92e90 is not CLR heap cost or approval to instantiate a 299-object block. Future grouping continues to require independent per-entry effect/read/resource proofs and measured managed memory budgets.

## Reproduction and delivery

From a delivery repository root, select the authorized official .NET8 environment explicitly:

```sh
source "$GAME_DEV_ENV"
export ELF=/path/to/SO2GameSvrD.decoder-verified.elf
python -B tools/gs_player_child_52d8/verify_elf.py --elf "$ELF"
python -B tools/gs_player_child_52d8/test_static_contract.py --elf "$ELF"
"$DOTNET" build tests/GsFoundation.PlayerChild52d8/GsFoundation.PlayerChild52d8.Tests.csproj -c Release -m:1
"$DOTNET" runtime/gs-foundation/player-child-52d8/bin/tests/Release/net8.0/GsFoundation.PlayerChild52d8.Tests.dll
python -B tools/gs_player_child_52d8/check_whitelist.py --published-root /path/to/published/target
python -B tools/gs_player_child_52d8/test_compiled_mutants.py --output runtime/compiled-mutants-new
python -B tools/gs_player_child_52d8/prepare_isolated_validation.py --published-root /path/to/published/target --output runtime/isolated-new
```

The module is BCL-only, with default project references from its test project. Release serial `-m:1` is verified. This does not fix or claim bare parallel build support; prior independent parent checks reported unexplained Restore exit1 with zero warning/error. Full-server compilation/integration is a separate parent verification, not inferred from a standalone module pass. Shared C# dependencies are not changed or referenced by this slice, so no old C# regression is represented as having run here. Intermediate/output directories are outside source globs. Fresh mutant/snapshot destinations must not already exist; scripts never delete them.

`evidence/delivery-whitelist.json` pins every new file and both unchanged static dependencies, with equal old/new hashes. The checker rejects extra files within this slice's source/test/tool/doc directories. Integration verification belongs outside those scopes. Validation covers actual state/byte knownness/provenance, source order, 87 partial-construction boundaries, simulated CLR allocation exception, meaningful atomic preflight failure, defensive copies, retained-handle lifetime, actual backing clear/drop, independent source success/null proofs, static negatives, compiled behavioral mutants and a fresh whitelist-only snapshot. The original ELF is an external authorized input, never part of the delivered code.
