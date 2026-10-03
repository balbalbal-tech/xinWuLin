# Bounded attribute reset / preparation contract

These are static program-point facts, not implemented attribute business or complete postconditions across unknown callbacks. Offsets below are relative to the attribute child at NPC `+0x1c0`, unless stated otherwise. Methods remain address-named because exact symbols are absent.

## `0x606ee2`: cleanup before NPC reset

NPC reset `0x5a998c` calls this helper at `0x5a99a6`, before Character reset. It is not a bulk numeric clear.

1. Call `0x60df58(this, 1)` at `0x606efb`
   - Iterate the list rooted at `+0xa98`
   - The flag value 1 skips its conditional node `+0x36` clear and `0x710bfe` effect branch; it does **not** skip unlinking and virtual cleanup
   - Then process containers `+0xbe8` (`0x617172`), `+0xb88` and `+0xbb8` (`0x4f3a26`), `+0x900` (`0x616e64`), `+0xcd8` (`0x61718c`)
2. Iterate list `+0xac8`, then list `+0xb58`
   - Query first node using `0x4f23a8 → 0x4f230c`
   - The query returns the child `+8` only if it and its own `+8` are nonnull. This is a sentinel-shaped list rule, not a generic null-terminated-list assumption
   - If node BYTE `+0x36` is nonzero, clear it **before** calling `0x710bfe`
   - The call receives `g_GlobalFunction+0x38`, owner from attribute `+0xa90`, node `+0x3c`, sign-extended BYTE `+0x34`, DWORD `+0x18`, DWORD `+0x38`, then stack arguments `1, 0, 0`
   - Its wider effect semantics are not reimplemented; the witness is the actual arguments/order, not an invented cancellation success
   - Call `0x4f2344` to unlink the node: patch prior/next neighbors if nonnull, then clear node QWORD `+0x10` and `+8`
   - Invoke node virtual slot `+8`, then query the list again. The source does not simply advance a cached next pointer
3. Only after these loops, `memset(this, 0, 0x7cc)` at `0x6070b3`, followed by DWORD `+0x2f8 = 10` at `0x6070bc`
4. Process further containers in exact lexical order:
   - `+0xb88`, `+0xbb8`, `+0x7d0`, `+0x800`, `+0x830`, `+0x860` via `0x4f3a26`
   - `+0x890` via `0x4f4ace`
   - `+0x8a0`, `+0x8b8`, `+0x8d0` via `0x4f5034`
   - `+0x8e8` via `0x616e40`; `+0x900` via `0x616e64`
   - `+0x930`, `+0x960`, `+0x990` via `0x616e7e`
5. Direct scalar / array writes:
   - DWORD `+0x9c0 = 0`, DWORD `+0x9c4 = 0`
   - Zero-fill `(offset,length)`: `(0x9c8,4)`, `(0xc18,0x40)`, `(0xc58,0x50)`, `(0xca8,0x2c)`, `(0xb28,0x28)`
   - DWORD `+0xb50 = 0`, DWORD `+0xb54 = -10`
6. Clear `+0xa30` via `0x616e98`, then `+0x9d0` and `+0xa00` via `0x616e26`
7. BYTE `+0xcd4 = 1`, DWORD `+0xa60 = -1`, DWORD `+0xa64 = 0`, DWORD `+0xa68 = 0`
8. Call `0xb1727a(this+0xa70)` to clean up event associations

There is no direct store clearing attribute owner `+0xa90` in this helper. Event owner `+0xa80` is a distinct field. Opaque calls can affect more state, so direct absence alone is not a preservation guarantee for the entire function.

### Node type and virtual cleanup

The ELF has the exact vtable symbol `KNpcAttribute::KCustomStateNode` at `0x1c227e0`. Its address-point slots 0/8 resolve to `0x6172a8` and `0x6172ea`. The latter calls the former, then the original deallocation symbol at `0x13543c0`. This is concrete destructor/deallocation evidence; ignoring virtual cleanup would lose real behavior.

It does not prove every runtime node in the three lists has that exact dynamic type. The type symbol does not name the three implemented index/owner functions or reveal a public API name for them. No native destructor, allocator, effect handler or Lua is called by this module.

## `0x606d74`: preparation with owner, containers and events

NPC template preparation `0x5a9844` passes `(this+0x1c0, this)` at `0x5a987e`.

The callee performs:

1. QWORD `+0xa90 = owner`
2. Zero-fill `[0,0x7cb]` inclusive (length `0x7cc`)
3. The same `+0x9c0/+0x9c4` DWORD zeros, five finite array fills and `+0xb50=0/+0xb54=-10` described above
4. Clear trees at `+0x9d0`, then `+0xa00` through `0x616e26 → 0x617e06`
5. BYTE `+0xcd4=1`, DWORD `+0xa60=-1`, DWORD `+0xa64=0`, DWORD `+0xa68=0`
6. `0xb1723c(this+0xa70, owner)`; ignore its return value

Unlike cleanup, this function does not directly overwrite `+0x2f8` with 10 after the zero-fill. Its witnessed value at that point is zero. That is a temporal write fact, not a complete later attribute-value guarantee.

### Why tree clearing remains a prerequisite

`0x616e26` is a wrapper, not a no-op. `0x617e06` obtains a link through `0x5d948e`, calls recursive `0x617adc`, then resets container links through accessors and writes QWORD count `+0x28 = 0`. `0x617adc` walks two links through `0x5da142` / `0x5da130` and calls `0x61971a` for per-node processing. Safe constructed-container invariants and all node/value ownership behavior have not yet been implemented. It is unsafe to replace these calls by zeroing a native header or assume the trees are empty.

### Event owners can diverge

`0xb1723c` reads event-child QWORD `+0x10` (attribute `+0xa80`). If already nonnull, it returns 0 without modifying it or DWORD `+0x18`. Otherwise it writes the supplied owner, zeroes DWORD `+0x18` and returns 1. It does not reject a null supplied owner.

Because the outer `0x606d74` has already unconditionally changed attribute `+0xa90` and ignores this return, the two owner fields can differ. Do not merge them into a mandatory single-owner invariant or report successful attachment from outer completion alone.

`0xb1727a` event cleanup returns immediately when event owner is null. Otherwise it first clears DWORD `+0x18`, then QWORD owner `+0x10`, then iterates value references. Each nonnull reference contributes UINT16 `value+0x22` and the value pointer to `0xb185a0` on the symbol-backed `KNpcEvent2Magic::ms_sMagicValueSetFactory`; after iteration it clears the container with `0xb1ea7c`. Factory processing and value lifetime behavior remain unsupported. A null-owner early return must not be treated as proof the container was empty or cleaned.

## Next prerequisites, bounded

The complete owner/index operations in this slice can be reused independently. Complete attribute reset/preparation must still account for constructed intrusive containers, value destruction/allocator behavior, conditional effect callbacks, dynamic-node cleanup, and event-value factory operations. This report neither skips them nor opens a full AI/combat audit. No table/profile data was needed for this slice.
