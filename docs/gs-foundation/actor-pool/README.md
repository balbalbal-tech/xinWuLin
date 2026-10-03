# GS segmented actor indices and identity arithmetic

## Delivered module

This independent .NET8 module implements **local index bookkeeping** for the proven Player/NPC segmented pool algorithm, the raw 32-bit identity-counter step, and the delayed-NPC-deletion identity comparison. It creates no `KPlayer` or `KNpc`, invokes no constructor or cleanup, and is not connected to heartbeat, authentication, sockets or dispatch. No worlddb or derivatives are used.

Important results:

- The original Player setup is total index limit **1800**, block stride **300**. Six block-local zero slots are reserved: **0, 300, 600, 900, 1200, 1500**. Thus **1794** indices can be allocated, not 1799
- Each block uses the dense order/inverse helper also used by connection indices, but a separate outer block-selection algorithm is proved here. It prefers any constructed block with space over constructing an earlier missing block
- A raw pointer lookup checks bounds, not active membership. A recycled object's storage can still be found. Managed storage observations and current local handles are separate APIs
- `KCoreObject+8` identity differs from `+0xc` pool index. The associated Player and NPC share the same identity while retaining separate pool indices
- The raw identity step skips results whose low 11 bits are `0x7ff`; it **can return zero** at wrap. It is not an unbounded uniqueness guarantee or a security credential

The module namespace is `Jianxia2.Server.GS.Actors`; source is under `server/GS/ActorPool`. All API names are `Recovered_*`. Original pool/method names were not recovered from exact dynamic symbols. Vtable/type symbols prove original `KCoreObject`, `KPlayer`, `KCharacter` and `KNpc`, not the invented name of a complete native pool class.

## Native pool dimensions and selection

The verified initialization chain is:

- `0x4b0749 -> 0x4babb0(total=1800, stride=300)`, stored in `g_GlobalVariable+0x12a9e0`
- `0x4b08c7 -> 0x4baeaa(total=configured NPC maximum, stride=signed maximum/10)`, stored in `g_GlobalVariable+0x12a9e8`. This module does not read a particular configured value
- Pool `+0` points to a pointer table of `total` entries, `+8` stores total, `+0xc` block stride, `+0x10` stores signed `total/stride` truncating quotient, and `+0x18` points to per-block 16-byte dense-index helpers
- Each helper is initialized by `0xf60fc2` with `stride`, reserves local 0 and has `stride-1` allocatable entries
- Pointer table starts zero. Object block creation publishes pointers only at `block*stride+1` through `block*stride+stride-1`. Player array object stride is `0x92e90`, NPC `0x1a30`. The entire registry is still a pointer array, not one globally contiguous actor array
- Native initializers attempt construction of block 0. Later blocks are lazy. Complete original constructors remain opaque, so the managed constructor does **not** infer that block 0 has been constructed

NPC allocation `0x4d5f80`, Player `0x4d60ca`:

1. Scan blocks in ascending order; skip a block when its used count equals `stride-1`
2. If the first object's pointer in a nonfull block is nonzero, use that block immediately: `0xf61386(flag=1)` obtains its next free local index and increments membership; return `block*stride+local`
3. Otherwise remember the first missing block and continue scanning. A later constructed block wins over this missing block
4. Only when no constructed block has space, construct the first remembered missing block (`0x4bc7c8` NPC / `0x4bbbaa` Player), then allocate from that block
5. No candidate or construction failure returns 0. The configured index limit is not expanded

The source's `+0x14` bookkeeping increments on object-block construction and on release making a block empty, and decrements on allocation from an already constructed empty block. The lazy-creation branch does not show that decrement. This field is deliberately not turned into an invariant called “number of empty blocks”; its broader consumers/reclamation policy are not restored.

### Non-divisible dimensions

Native block count truncates, so a positive non-divisible total has a tail beyond all complete blocks. No partial object block is created by these initializers. Raw lookup still accepts indices below total, while release derives `index/stride` after only a total bound check, potentially selecting beyond the allocated helper array in that tail. Zero/negative stride and invalid total are also not safely handled by the inspected native initializer.

The maintained module therefore accepts only `total >= stride >=2`, exact divisibility, and total<=1,000,000. Rejection of other parameters and this memory ceiling are **NEW safety policy**, not original server limits. There is no tail coercion, rounding or invented growth behavior.

## Managed APIs and authority

`Recovered_SegmentedActorIndexPool` holds only order/inverse arrays, used counts, copied caller observations and NEW local handle metadata:

- Constructor requires one explicit observed-materialization fact per block. All local indices begin unreserved; importing an already-active native registry is unsupported
- `Recovered_ReserveLocalIndex` yields `ReservedLocalIndex`, `Full`, `NeedsUnrestoredBlockConstruction`, or `NewGenerationExhausted`
- `NeedsUnrestoredBlockConstruction` reports the first missing block and leaves every slot, generation and observation unchanged. No source identity is consumed: the allocator never receives the identity counter
- `Recovered_RecordObservedMaterializedBlock` records a caller fact only. It neither constructs objects nor consumes a slot. A later reserve starts a fresh scan. This explicit two-call boundary is a NEW adaptation, not emulation of the original constructor call stack; no interleaving mutation yields the same selected index on retry
- `Recovered_IsLocalIndexReserved` checks local active membership. `Recovered_InspectRawStorageIndex` reports bounds/reserved-zero/unmaterialized/constructed-inactive/constructed-locally-reserved separately. “Constructed” is based solely on the caller's observation, never verification by this library. No object or pointer is returned
- `Recovered_IsCurrentLocalHandle` additionally requires matching NEW pool identity/generation
- `Recovered_ReleaseLocalIndex` updates the permutation only. It cannot report native removal, logout, role-save, region cleanup or destructor completion. Actual cleanup must be independently established by a future owner
- `Recovered_CopyActiveRawIndices` and observed-block snapshots are owned copies. Active order is per-block dense order, with blocks ascending, not sorted by raw index after removal

Handle fields are `NewPoolIdentity`, `RawIndex`, `NewGeneration`. They are separate from original identity. Local generation increases for reservations, never wraps, and refuses further reservations at `ulong.MaxValue`. This, cross-pool/duplicate/stale rejection, input copying, output ownership and the memory/domain guards are NEW. Handles are in-process bookkeeping, not authentication tokens. Caller-supplied generation seed is solely NEW testing/state input. There are no default players or trusted packet adapters.

Operations require a single owner or external serialization. The native threading contract is not inferred. No managed reinit/reset/object-block unload API is added because original full cleanup is not restored.

### Exact reuse trace

For total10, stride5, both blocks observed constructed:

- Reserve 1,2,3,4 in block 0
- Release 2: active order 1,4,3; release 1: active 3,4
- Reserve again yields 1 then 2, restoring active 3,4,1,2
- Next reserve yields 6; index 5 is block 1's reserved zero
- Duplicate release changes nothing. Removal swaps the final active entry into the removed position, places the removed entry at the free boundary and decrements count

This trace and a 100,000-operation independent list/stack model test the original order, rather than substituting a lowest-free-ID allocator.

## Identity and cleanup are finite, separate contracts

`Recovered_ActorIdentity.Recovered_AdvanceRawCounter` implements exactly:

1. `next = uint32(observedCounter +1)`
2. If `(uint32(next+1) &0x7ff)==0`, `next = uint32(next+1)`
3. Return next

The caller must supply the raw counter observation. No initial seed, global value, persistence policy or uniqueness guarantee is supplied. Synthetic examples: `0x7fe→0x800`, `0x7ff→0x800`, `0xfffffffe→0`, `0xffffffff→0`. Zero is not skipped, and arbitrary imported counter values can produce duplicates.

`Recovered_CompareDelayedNpcIdentity` returns `IdentityMismatch` or `WouldReachUnrestoredCleanup`. Null input yields `MissingObjectNewGuard`, a NEW guard absent in the original dispatcher. Equality at zero also reaches that last result; comparison alone is not evidence of active membership. The API executes no cleanup and accepts no raw envelope. [LIFECYCLE.md](LIFECYCLE.md) records exact assignment and cleanup call order, including Player/NPC composition.

## Reproduce

From repository root with the existing .NET8 SDK and Python3:

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Standalone staging only, if the already merged reader is elsewhere:
# export GS_NETWORK_VERIFIER=/path/to/repo/tools/gs_network/verify_elf.py
python tools/gs_actor_pool/verify_elf.py
PYTHONDONTWRITEBYTECODE=1 python tests/GsFoundation.ActorPool/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.ActorPool/GsFoundation.ActorPool.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
# Also repeat with -c Release
```

The verifier is read-only by default; `--write` explicitly regenerates its evidence JSON. It checks the fixed original ELF SHA256, 26 bounded function hashes, 40 instruction spans, 46 direct calls and 5 global/type relocations. No original code, dynamic loader, native library, Lua, socket, real player save or credential is used. Tests run only self-written managed/Python code, with outputs under ignored root `runtime/gs-foundation/actor-pool`. Projects set output paths before SDK.props; no test Main or generated obj source is placed under server.

See [evidence/validation.txt](evidence/validation.txt) for actual final test counts and [evidence/source-manifest.json](evidence/source-manifest.json) for source/provenance boundaries. Earlier committed modules remain unchanged.
