# GS foundation: local link-index pool and raw record storage

## Result and strict scope

This slice implements the original dense index-allocation/removal algorithm and a bounded subset of link-record storage in a standalone .NET8 library. It is **in-memory bookkeeping**, not a network service, player login or complete native disconnect. It uses no client database, exported client JSON/CSV, existing `GameServer`/protocol DTO, native loader, socket or original GS execution. The old GS protocol has not been shown compatible with Unity; this module does not claim compatibility.

The exact class/type names of this pool and record were not recovered from dynamic symbols. Managed names use `Recovered_`; raw storage members retain offsets rather than claiming original field names. `OnConnected` is supported by an original diagnostic literal, not an exact function symbol. No fabricated authentication, password, gateway ticket, role creation, player ownership or exchange-server handler is provided.

## Static findings

Input: approved local `SO2GameSvrD.decoder-verified.elf`, SHA-256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`. All reads are static. The new verifier reuses the already verified ELF reader in `tools/gs_network/verify_elf.py`, then checks the connection-specific bytes, calls and labels. Evidence is in `evidence/connection-evidence.json`; it is GS evidence, not client-world data.

| Address / site | Exact observation | Implementation boundary |
|---|---|---|
| Outer initialization0x485fd8, call0x485ff6 | Calls base pool initializer0x49b4ea; later creates capacity+8 auxiliary16-byte entries and configures other external components | Only base index/record behavior is represented; no external transport or dynamic-password component |
| Base initialization0x49b4ea | Capacity<=0 returns0 before cleanup. Positive capacity calls0x49b640, initializes index storage with capacity+1, constructs capacity records at stride0x88, and stores capacity at pool+8 | Fixed capacity; explicit reinitialization is a destructive reset, not automatic live growth |
| Index initializer0xf60fc2 |8-byte entries hold two32-bit values; initializes both to their own index. Used count is at helper+0xc; index0 is reserved | Managed order/inverse arrays preserve the observed permutation and used-prefix semantics |
| Allocation0xf61386 | If used>=size-1, returns0. Otherwise reads order[used+1], optionally increments used when flag!=0 | OnConnected passes1. Full pool fails; no allocation-time expansion |
| Diagnostic-supported OnConnected0x49c282 | Null connection returns0. Calls allocation; zero result logs full and makes an unresolved virtual call. Success writes index-1 to output link ID | Raw IDs start at0. Full/null failures do not allocate a managed slot |
| OnConnected field writes | Record+0x60=0, +0x5c=0; +0x48=(helper0x4772f6 result+0x5a), +0x4c=5; connection pointer stored at+0 | Managed storage mirrors these values, including32-bit modular addition. Later [session-routing evidence](../session-routing/README.md#6-time-units-evidence-upgrade) establishes cached **logical-frame** units: the addition is 90 frames, not seconds or milliseconds |
| Load/store helpers0x49bb9c /0x49bc2c | Read/write32-bit record+0x60 at base+linkId×0x88 | Raw storage only; no recovered transition graph inferred |
| Helpers0x45b788 /0x49bbf8 | Read/write32-bit record+0x5c | Stores an already-resolved numeric reference only. It does not perform GS role attachment |
| Removal0xf6108e | Valid one-based ID locates position through inverse[id]. Position>used is already free, so no mutation. Otherwise swaps last active ID into the removed position, updates inverse entries, decrements used | Exact local permutation algorithm; managed stale/duplicate handles are explicitly rejected before mutation |
| Native disconnect0x49c00e | Bounds-checks raw ID, removes index, reads player/state/exchange fields, invokes state-dependent role/exchange routines, clears buffer/connection pointer, then raw fields | **Not fully implemented.** `Recovered_ReleaseSlot` performs only local index/record bookkeeping and never claims native logout/role cleanup completed |
| Reset0x49beb6 | Clears +0x60/+0x5c/+0x68 and several other raw fields | The represented subset is cleared. This is not a byte-for-byte136-byte native record layout |

### Corrected cleanup boundary

**0x4862f2 is a no-op**, not a recovered stop-client function. Its entire ten-byte body is `55 48 89 e5 48 89 7d f8 c9 c3` (prologue, store argument, leave, ret).

Actual adjacent outer cleanup is0x4862fc: call0x48631a→0x4ab472 on `this+0xb0` with0; call0x486326→0x49b640; release `this+0xf8` auxiliary allocation if nonnull, then clear that pointer and `this+0x100`. Base cleanup0x49b640 destructs the0x88-stride records, clears base/capacity, calls0xf60f78 on the embedded index helper and clears `this+0x10`. These addresses have no exact recovered dynamic method symbols. External cleanup effects are not replaced with fake callbacks or modeled as completed by the managed local reset.

### Allocation/reuse order derived from instructions

For capacity4, the one-based permutation starts `[1,2,3,4]` with used0:

1. Four allocations return raw IDs0,1,2,3; used4
2. Release raw1 (one-based2, position2): swap index4 into position2. Used raw order becomes `[0,3,2]`; index2 sits at the free boundary
3. Release raw0 (one-based1, position1): swap current final index3 into position1. Used raw order becomes `[2,3]`
4. The next allocations read the next two permutation entries and return raw0 then raw1. Final used raw order is `[2,3,0,1]`
5. Releasing an already free ID has inverse position>used in the native helper and does not alter its ordering. The managed API additionally rejects the inactive/stale handle

Tests check this explicit trace plus20,000 random operations against an independently expressed dense-list model. A queue, lowest-free-ID search or arbitrary container iteration order was not substituted.

## Five original diagnostic labels, not recovered enum symbols

Native diagnostics at0x49c5cb..0x49c5e6 bounds-check state0..4 and read a pointer table at0x1e8f140. Static bytes resolve to:

| Raw state | Original diagnostic string | String VA |
|---:|---|---|
|0|`PlayerBegin`|0x135c640|
|1|`PlayerInputPassword`|0x135c64c|
|2|`PlayerSyncEnd`|0x135c660|
|3|`PlayerPlaying`|0x135c66e|
|4|`PlayerExchangingServer`|0x135c67c|

These improve the earlier report's unnamed-state4 description. They are original **diagnostic strings**, not proof of a named C++ enum or complete state-transition semantics. The separate packet-router five-way branch table remains evidence only. `Recovered_SetRawState` is a bounded local integer store: writing3 does not authenticate, attach a role or enable gameplay. No automatic session transitions or packet admission API exist.

## Role attachment and native disconnect remain blocked

The bounded original chain is gateway role data/preload handling, then client connection attachment to an **existing** player:

- Gateway handler0x47f5b0 calls0x67d6b6 at0x47f855 and0x673f24 at0x47f9eb (byte-verified direct calls; complete gateway schema/trust is unresolved)
- Login branch0x4880e0 calls wrapper0x67b924 at0x488245; wrapper calls0x6487b8 at0x67b967
- Helper0x6487b8 rejects raw link IDs above0x707 in this path, iterates existing player objects, requires player+0x2fc==-1, checks player+0x188 is a nonzero16-byte block and compares that block with the supplied16bytes. On match it writes link ID to+0x2fc, another caller value to+0x304, and returns the existing index

This is not enough to define a secure public ticket protocol. The block's exact type, creation, expiry, confidentiality and gateway trust are not established. The pool does not reproduce that matching as authentication or create a player from a packet. The hardcoded0x707 bound belongs to the inspected attach path; it is not silently imposed as the generic allocator's configured capacity.

Native disconnect0x49c00e is more than slot removal: states0/1/2 call0x67c778; other states may follow0x49caf0 and other checks; certain state4/exchange cases call0x49c78c or skip later detachment; another branch conditionally calls0x67521e. The role's current connection comparison prevents some detach paths. The underlying role/save/exchange semantics are not reconstructed here. No user should interpret `Recovered_ReleaseSlot` or `Recovered_ClearLocal` as durable logout, gateway cleanup, closing a socket or safely transferring a character.

Unresolved transport virtual methods at slots+0x50 and+0x10 remain unnamed. OnConnected calls+0x50 with rawLinkId on success and999999 on full; outer release invokes+0x10 on the returned connection. The managed pool stores opaque references and invokes **no** external method, including overridden equality/hash functions.

## Explicit NEW managed policies

- Handle = separate `NewPoolIdentity`, `RawLinkId`, `NewGeneration`. These are not inserted into the native record or represented as original GS fields. Pool identity/generation are non-secret local stale-reference guards, never authentication tokens
- Generation monotonically increases for successful connections, survives reinit/clear, and refuses atulong exhaustion rather than wrapping. Optional constructor seed is NEW generation-state/testing input, not a loaded GS connection record
- Locking serializes local operations; original thread-safety is not inferred
- Empty pool, bad index, inactive/stale/cross-pool handle and duplicate opaque connection references are rejected. Raw state is restricted0..4 and raw player reference to nonnegativeint. Original raw accessors did not enforce all these checks
- Capacity is limited to1,000,000 as a NEW memory budget, not an original player limit. Arrays are built before replacing live managed state, so rejected/failed initialization preserves it; original positive-capacity initialization calls cleanup before allocation
- Local init/reset clears opaque references and records without external callbacks. It cannot stand in for native disconnect side effects
- No automatic deadlines, timeout conversion, state transition, role existence/ownership validation, unique-player binding, networking, persistence or handler dispatch. A stored player index is only an inert field value

## Reproduction and integration boundary

Repository layout: `server/GS/Connections`, `tests/GsFoundation.Connections`, `tools/gs_connections`, `docs/gs-foundation/connections`. The module has no references to existing server/shared projects. SDK output paths are configured before importing SDK props and go to the ignored root `runtime/gs-foundation/connections/{bin,obj}/{module,tests}`. Parent `server` compile globs therefore cannot collect generated module `obj` files or test top-level `Program`.

Run from the repository root with existing Python3 and .NET8. The static verifier uses the existing GS network ELF parser; in a standalone staging tree set `GS_NETWORK_VERIFIER` to its verified location. No package download or original GS execution is needed.

```sh
export GS_ELF=/path/to/SO2GameSvrD.decoder-verified.elf
# Only for a staging layout without the already-merged network verifier:
# export GS_NETWORK_VERIFIER=/path/to/repo/tools/gs_network/verify_elf.py
python tools/gs_connections/verify_elf.py
python tests/GsFoundation.Connections/test_elf_verifier.py
DOTNET_GCHeapHardLimit=0x20000000 DOTNET_PROCESSOR_COUNT=2 \
  dotnet run --project tests/GsFoundation.Connections/GsFoundation.Connections.Tests.csproj \
  -p:UseSharedCompilation=false -m:1
```

Verification is read-only by default. `--write` explicitly regenerates only `Recovered_LinkEvidence.g.cs` and `connection-evidence.json`. The source ELF stays fixed. Negative tests reject altered no-op bytes, cleanup call targets, diagnostic labels and a wrong ELF. Managed tests cover native allocation/reuse ordering, full capacity, repeated release, raw fields/logical-frame-addition overflow,NEW guards, lifecycle resets, generation exhaustion, random model agreement and concurrent local operations. Actual results are recorded in `evidence/validation.txt`.

This slice ends at tested local bookkeeping. It does not implement or activate connection transport, login, server exchange, role registry or gameplay. Those require separate static proof and reviewed integration.
