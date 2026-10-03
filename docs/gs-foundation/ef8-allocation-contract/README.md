# +0xef8 successful-empty storage and lifetime contract

This audit follows the actual normal constructor at `0x58af20`, including both temporary constructions, held copies, and mandatory normal temporary destruction. It provides a conditional local storage/lifetime contract and exact code evidence. The separately frozen executable size helper is in [allocation-arithmetic](../allocation-arithmetic/README.md).

The successful-empty local catalog contains **123 function entries**, **188 distinct direct-call sites**, **241 expanded local invocations**, and **14 distinct conditional sites**. Its only native-runtime boundaries are `operator new[]` at `0x1355000` and `operator delete[]` at `0x13543c0`. No original code or library is executed.

## Conditions, and proof scope

The local successful path requires:

1. Each allocation returns an adequately sized region distinct from other live allocations
2. Allocation and release return normally
3. Native hooks do not interfere with live caller-visible regions or the chosen constructor control flow
4. The element count is exactly zero, and widths are the original 12 or 20 bytes

These are explicit runtime assumptions, not fabricated successful hook calls. The verifier checks the full chosen instruction paths against the pinned ELF, their control-flow and call closure, the bounded arithmetic/layout facts, and the resulting allocation/release order. It is **not a generic all-input dataflow equivalence prover**. Nonempty elements, source native unwinding and lower allocator internals remain outside this contract.

This gives a concrete basis for a separately identified NEW owned .NET memory backend. Such a backend can preserve the proved local storage relations and normal lifetime order while intentionally not recreating TCMalloc or unknown hooks. That is a documented behavioral adaptation, not native allocator equivalence or proof that original hooks cannot affect the game.

## Native allocator boundary: actual bodies, not just names

The exact ELF symbols show:

- `_Znam` and `_Znwm` share the same 217-byte body at `0x1355000`
- `_ZdaPv`, `_ZdlPv`, `free`, `__libc_free`, `cfree` and nothrow-delete aliases share the 312-byte body at `0x13543c0`
- These functions are defined in the supplied ELF's `google_malloc` section; they are not merely unresolved imports

The bodies visibly implement TCMalloc-linked size-class lookup, TLS/thread-cache and free-list updates, and accounting state. Deallocation can overwrite the released allocation's first QWORD with a free-list link. Lower allocation, cache-refill, page lookup and failure machinery are retained as native-runtime boundaries. This audit does not recreate libc or all allocator internals.

Names shown by objdump as `nearest_symbol + offset` do not identify the actual function. In particular, nearby Arbiter or CryptoPP labels are not evidence that an allocator helper performs authentication or cryptography.

### Allocation callbacks

The first global check in `_Znam` refers to `0x1f24980`; the slow path eventually dispatches through `0x133a830`. That routine gathers up to seven non-null callback pointers and calls each with:

- `RDI`: the returned allocation pointer
- `RSI`: the originally requested byte count

At `0x1354f9b`, the result pointer is saved before dispatch, then restored at `0x1354fa5`. A normal hook return value does not replace that pointer. Nevertheless, a callback can alter the allocated bytes or other visible state, or fail to return normally. No callback identity or registration has been established, and no GS-specific callback is claimed.

### Deletion callbacks

The delete/free entry checks global `0x49ed880`. The slow path calls `0x133a270` before ordinary release bookkeeping. That routine gathers up to seven callbacks and calls each with the pointer being released. Return values are ignored, but side effects are not thereby harmless.

Only code bytes and symbol metadata were inspected. Neither global's runtime contents, hook identities, credentials nor deployment state were read. A managed replacement must plainly state that these native hooks were not run; it must never simulate successful hook execution with an empty callback.

## Exact successful empty geometry

Both variants begin with the complete header prerequisites already published in [npc-child-ef8](../npc-child-ef8/README.md). Their allocating setup entries are:

- Width 12: `0x5928a0`
- Width 20: `0x592d12`

For both, count zero still allocates a map and one node:

- `elementsPerNode = 512 / elementWidth`: 42 or 25
- `nodeSlots = count / elementsPerNode + 1`: 1
- `mapEntries = max(8, nodeSlots + 2)`: 8
- First occupied map index `(8 - 1) / 2`: 3
- Pointer-map allocation request: **64 bytes**
- Node allocation request: **504 bytes** for width 12, **500 bytes** for width 20

The node-construction loops at `0x59352a` and `0x59383e` iterate over `[map+24, map+32)` with an eight-byte step. Exactly one map slot, index 3, receives the node pointer. Slots **0, 1, 2, 4, 5, 6, 7 have no local constructor writes**. They remain logically unknown rather than being inferred null from a managed array's default contents.

No element is constructed or copied on the chosen zero-count path. All 504 or 500 node payload bytes have no local initialization and remain logically unknown. The native allocator or its callbacks may have written unspecified bytes; “locally unwritten” is not a claim about their physical contents.

### Header and iterators

Each 80-byte storage header holds:

- `+0`: its own map reference
- `+8`: map-entry count 8
- Start record at `+0x10`
- Finish record at `+0x30`

Each 32-byte record has four source fields:

- Relative `+0`: current position
- Relative `+8`: first position in the node
- Relative `+0x10`: last position, one past that node's capacity
- Relative `+0x18`: the address of the occupied map slot

For an empty sequence, start and finish have identical relations: current=first=node base; last=node base+504 or +500; map-position=map+24. These are symbolic region-and-offset relations, not fabricated native addresses.

The actual setters `0x5933c8` and `0x5938ce` write the map-position, load the node pointer, and calculate its end. The outer setup then writes start.current and finish.current from the node base and count remainder.

## Held copy is a new allocation, even when empty

The original root constructs the width-12 temporary, copies it into child `+0xc0`, destroys the temporary, then repeats with width 20 into child `+0x110`.

The copy base at `0x592b28` or `0x592f9c` runs its own storage setup. Therefore the held copy makes another map request and another node request before the temporary is released. Distinct live storage follows the stated allocation semantics; it is not a shallow copy of the temporary's map/node pointers.

The width-12 copy chain reaches `0x59498c`; width 20 reaches `0x594a22`. Their distance helpers (`0x594b88` / `0x594d0e`) evaluate the same-node empty relation:

`elementsPerNode * (mapDifference / 8 - 1) + (finish.current - finish.first) / width + (start.last - start.current) / width`

Here that is `-elementsPerNode + 0 + elementsPerNode = 0`. The source reciprocal-multiply arithmetic and signed positive-count branch are checked. Both element-copy loops are skipped. Only iterator/header observations are copied through their local wrappers; node payloads receive no element writes.

## Mandatory normal destruction order

`0x591cc8` and `0x591d9c` are actually called on the normal path. Their element-range helpers at `0x592132` and `0x59242c` are complete decoded no-op bodies for these source types; no opaque element destructor is ignored.

The base destructors see non-null successful maps. They release nodes in `[start.mapPosition, finish.mapPosition + 8)`, then release the pointer map. With both positions at slot 3, there is one node release. The normal order is:

1. Allocate temporary-12 map, then temporary-12 node
2. Allocate held-12 map, then held-12 node
3. Release temporary-12 node, then temporary-12 map
4. Allocate temporary-20 map, then temporary-20 node
5. Allocate held-20 map, then held-20 node
6. Release temporary-20 node, then temporary-20 map

There are eight allocation requests and four releases. Four allocations remain live: both held maps and both held nodes. The source temporary destructor does not turn a destroyed header into a reusable zeroed container; a managed adaptation should mark its resources released and reject later use under an explicit NEW lifetime policy.

Only after both normal temporary destructors return does the root write child QWORD `+0xa8=0` and `+0xb0=0`. Within the bounded child prefix `[0,0x160)`, the local constructor writes no scalar bytes in `[0,0xa8)` or `[0xb8,0xc0)`: 176 bytes remain unknown. The two held 80-byte headers are at `+0xc0` and `+0x110`. This is not a recovered native sizeof.

## Smallest useful managed next step

A fresh-only owned-storage adapter can now be implemented with these limits:

- Only the two proved zero-count widths initially; no general nonempty container API
- Separate typed identities for map and node regions; no serialized pointer numbers
- An eight-slot map with only slot 3 known; all other map entries and all payload bytes retain unknown observations
- Exact 64/504/500 requested sizes and the four iterator relations
- Separate held-copy allocations and the exact successful normal release order above
- Explicit NEW use-after-release/ownership guards and bounded allocation-failure handling before publication
- Clearly absent native hooks, TCMalloc counters, profiling and source signal/unwind behavior

The user-approved managed adaptation can preserve the recovered local constructor state without claiming the native allocator ran. It still does not establish original whole-NPC preservation, close every other child, or permit pool materialization. The prior attribute reset must not be moved ahead of unclosed child work.

## Reproduction and frozen evidence

From the integrated repository root:

```sh
export GS_ELF=/path/to/approved/SO2GameSvrD.decoder-verified.elf
python3 tools/gs_ef8_allocation_contract/verify_elf.py --elf "$GS_ELF"
python3 tests/GsFoundation.Ef8AllocationContract/test_elf_verifier.py
```

Isolated staging may set `GS_NETWORK_VERIFIER` to the published read-only ELF reader. Outputs stay under `runtime`. The independent static suite passes **20/20**, including mutated machine bytes, false operand text, branch decisions, missing callees, altered native bodies, release-order reversal, nonempty-input rejection and explicit unknown/hook boundary checks. No runtime adapter is shipped in this contract checkpoint.
