# Bounded NPC constructor prerequisites

The root constructor-like function is `0x5a8f9c`. It first calls the already closed normal Character path `0x5ff9f8` at `0x5a8fb2`, then assigns KNpc's vtable before these nine child calls, in order:

| NPC offset | Call site | Constructor entry | Current bounded status |
|---|---|---|---|
| `+0x1c0` | `0x5a8fd6` | `0x60633c` | Attribute normal-prefix inventory and direct writes; complete constructor/reset still unavailable |
| `+0xef8` | `0x5a8fe8` | `0x58af20` | Temporary constructors/copies/destructors visible (`0x591cae`, `0x591d5c`, `0x591cc8`, then another group); not closed |
| `+0x1058` | `0x5a8ffa` | `0x5f0830` | **Complete in this slice**, two pure callees |
| `+0x1228` | `0x5a900c` | `0x4f501a` | Wrapper through `0x4f7dbc`; deeper initialization not claimed closed here |
| `+0x1240` | `0x5a901e` | `0x5e0904` | Calls `0x5e8802` at child `+0x18/+0x48`, then additional operations; not closed |
| `+0x1388` | `0x5a9030` | `0x5d7bbe` | Calls `0x5d758e(child+0xb8)`; finite candidate for a later slice, not added to this API |
| `+0x144c` | `0x5a9042` | `0x5da9e8` | Existing command-FIFO constructor evidence: cursor clear, not physical slot zero-fill |
| `+0x14d8` | `0x5a9054` | `0x6b2a58` | Multiple containers and index storage, including `0xf60fc2(...,0x40)`; not a complete skill host |
| `+0x1928` | `0x5a9066` | `0xcc1df8` | Three child objects at `+0x10` with `0x30` stride, via `0xcc893e`, then further processing; not closed |

Only the +1058 row is newly implemented. The additional observations for the other rows are next-entry pointers, not a claim their whole normal/destruction closure was audited. After these calls, the parent writes QWORD `+0x1a28 = null` then invokes full NPC reset `0x5a998c` at `0x5a9081`. The parent constructor also has later work and exception paths. No runtime composition advances past these unresolved prerequisites.

## Attribute normal-prefix facts

The bounded success prefix `0x60633c..0x60654c` contains 26 child-constructor calls and a memset. Its exception-unwind path starts outside the checked prefix; it is not silently included in a “complete function” claim.

The proved existing tree constructor `0x4f3ebe` appears at attribute offsets `+0x7d0`, `+0x800`, `+0x830`, `+0x860`, `+0xb88`, `+0xbb8`. Its fresh empty-header behavior was already closed in the Character-construction slice. This does not establish all other containers have the same shape or algorithm.

Three intrusive lists at attribute `+0xa98`, `+0xac8`, `+0xb58` call `0x4b9cfa`. That helper is independently finite:

1. Construct a KNode at relative `+0`, with both links null
2. Construct a second KNode at relative `+0x18`, with both links null
3. Write front link `+8 = back`
4. Write back link `+0x10 = front` (list-relative `+0x28`)

Immediately after this helper returns, front's `+8` points to the back sentinel, and back's `+8` is null. The original query `0x4f23a8 → 0x4f230c` therefore returns null: it returns front's `+8` only when both that pointer and its own `+8` are nonnull. This proves the immediate fresh-list empty result from actual stores; it is not an assumption that an arbitrary list is empty.

Other constructors are still opaque, including one between the second and third list construction (`0x616c5e` at attribute `+0xaf8`) and several later containers. Preservation across their full effects has not yet been established. Consequently this slice does **not** execute the attribute cleanup loops, issue an empty-state certificate, or skip the later factory/container operations on an asserted-fresh whole attribute object.

The event child at attribute `+0xa70` uses `0xb171b8`. It first calls unresolved inner constructor `0xb1e950`; only after that returns does it explicitly zero its DWORD `+0x18` and QWORD owner `+0x10`. These are program-point facts, not proof that the inner container is fully constructed or its destruction requires no work.

Finally, after the normal-prefix child calls return, the attribute constructor zero-fills exactly its first `0x7cc` bytes and directly writes its separate QWORD owner `+0xa90 = null`. The memset ends at `+0x7cb`, before the first tree at `+0x7d0`; it must not be stretched into container headers. The event owner (attribute `+0xa80`) is distinct from attribute owner `+0xa90`, as established in the earlier subobject contract.

## Legitimate next composition rule

When a source constructor's entire relevant normal path and preservation have been closed, its witnessed empty state may justify the matching empty-branch decision. Until then, isolated helper return facts must remain scoped to their program point. An opaque destructor, effect handler, event factory or allocator is not a successful no-op just because nearby fields were initialized to zero.

The next full-NPC blocker remains real attribute cleanup `0x606ee2`, followed by other reset dependencies. This finite child slice neither expands combat/AI nor materializes a pool block. Core/Character state, command FIFO and index setup remain the previously verified independent components.
