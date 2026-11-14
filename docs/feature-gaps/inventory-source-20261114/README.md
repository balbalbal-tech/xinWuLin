# Original inventory evidence and current singleton boundary

Fixed comparison: original `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`; current `xinWuLin@c9bb27c9bdae52f8c05a194ac2bda5bd5d608d7f`. Source audit only, not an original server trace or live inventory acceptance.

## What the original client actually establishes

- `ItemStorage` allocates 128 bag slots, 350 bank slots, and separate 300-slot life-material/other stores. Those array lengths are not the player's current capacity: `LoadFromCreatePacket` reads capacities; `GetBagCapacity` returns that value; setters update it and may emit an upgrade event. `ItemDef` also declares reserved bag/extra-bag values of 30, but these constants alone do not prove the unlocked capacity of a particular character.
- `GetBagItemCount` counts occupied bag cells. In contrast, `GetItemAmount` sums item counts for a selected type with binding/container flags and an optional consumable-count interpretation. Occupied cells, instance count and total quantity are not interchangeable.
- `Item` separately carries instance GUID, type ID, slot type/index and item count. `GetItemCount`, `GetItemAmount` and `GetOverlap` return the instance's count. The add/sub count packet handlers assign the received final count, not a locally inferred addition/subtraction.
- `ItemPrototype` serializes an `itemStack` field and independent use/trade/shortcut flags. This establishes a schema field, not its values for every item, the original server merge/split algorithm, or permission to invent stacking in the rebuilt protocol.
- Several original ItemStorage use/UI paths are commented in this reference checkout. Their presence is not evidence that the reference client branch executes those paths.

## Current behavior and declared differences

- The fresh-player policy explicitly declares NEW 8×8 capacity, weight limit 1000, singleton inventory and no old-save backfill. These are reconstruction rules, not a claim that original characters started with 64 slots or that the original bag arrays were 64.
- The current read contract exposes item instance/generation, quantity, bag cell/equipment slot, weight and required level. It also exposes free cells and aggregate current/maximum weight. Merely exposing quantity does not implement merging or splitting.
- Ordinary crafting completion creates a new instance with quantity 1 and puts it into one free bag cell. The ownership validator requires the exact completed receipt, singleton quantity and source tuple. It does not merge into a same-name stack. The existing loaf-only storage/quest caller boundary remains distinct from the broader two-recipe product identity.
- The crafting output-room check requires a free cell. It cannot be relaxed by assuming that a same-type existing item would accept a stack. The current client-side quantity selector represents a bounded sequence of separate requests, not an original bulk stack transaction.

## Next functional boundary

Before adding stacking/splitting, establish exact per-item source limits and authoritative transaction semantics, including instance identity after split/merge, generation/revision changes, weight accounting, binding/expiry compatibility, receipt/replay behavior and validation of fresh saves. Do not change existing singleton identities, infer original rules from array sizes, or add an automatic old-save conversion.

This comparison adds no executable operation, protocol permission or inventory mutation. It does not validate native bag layout, resource loading, server persistence or gameplay.
