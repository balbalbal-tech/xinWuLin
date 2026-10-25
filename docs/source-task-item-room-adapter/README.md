# Disabled task-only room2 count adapter

## Result

`GsTaskItemRoomAdapter.CountVerifiedTaskOnly` is a bounded read-only bridge for **already validated task-only inventory**, not a general StoredAdventure inventory counter. No production caller, Item condition admission, deletion, task save/replay mutation or binding change is added. Actual Host Release build passed0 warnings/errors;18 pure contract-fixture checks passed across the2 shipping grant definitions in the inspected resource snapshot.

## Authority premise is mandatory

The task owner must first validate the COMPLETE task history, task/action membership, finish order, experience/flags and the source identity of grants and location events. This is the same precondition as existing TaskOnlySourceItemInventoryAdapter; a list parsed from a save/client does NOT establish it. Current BusinessStore.MobileTaskFlow builds verifiedGrants while checking each compiled action/context, then validates full location history. The new helper does not invoke that validator, mint an authorization token or pretend that hashing arbitrary receipts authorizes them. It remains disconnected until a future trusted callsite supplies this prerequisite without validator recursion. Synthetic tests exercise the inventory contracts, not real task eligibility or gameplay.

## Structural closure after that premise

1. SourceItemInventoryHostAdapter.Observe rejects missing shape/version and any StorageSlots, then copies the host observation.
2. SourceItemGrantPolicy.ValidateInventory requires every owned instance exactly once in bag OR equipment, unique locations, matching instance identity/generation, bounded shape/weight and no unlocated extras.
3. TaskOnlySourceItemInventoryAdapter.Validate requires exact equality of all inventory IDs and grant receipt IDs, canonical admitted definition/metadata identity, owner/generation and allocator-history closure. Mixed legacy/root/NPC/crafting producers therefore remain unknown, even if their visible bags look countable.
4. SourceItemGrantContract/SourceItemLocationContract validates grant/location replay and compares it to current bag/equipment. Grant receipts require quantity1. Valid equipment moves are excluded from source room2; a forged equipment dictionary without matching move history is unknown, not zero.
5. Query key must itself be in the admitted grant catalog. Every actual key must fit unsigned8 genre/detail and unsigned16 particular exactly; every stack must fit positive signed16. No narrowing cast is performed before checks. Unsupported keys/quantity/history return unknown, never a partial subtotal. Then native count helper receives room2 for bag and room1 for equipment; no optional native filter is requested.

Complete empty validated task-only inventory gives known0 for an admitted query. Unsupported query definitions give unknown, even when inventory is empty. The adapter does not equate an incomplete/mixed inventory with an empty one.

## Exact versus native normalization

Source tables/NPC joins may have separate producer-side normalization rules. This bridge neither aliases source tuples nor truncates query integers. It only projects canonical admitted grant keys whose components already fit native getter widths; wider tuples remain unknown. This matches the pinned GetItemCount exact comparisons and does not authorize raw table variants, normalization collisions, new item definitions or additional producers. The wider full source configuration is not a grant whitelist. Item-lane coordination independently confirmed both shipping tuples:0/0/10015 (weapon physical line988, quantity1) and2/96/1 (other physical line5597, quantity1). Both fit unsigned8/8/16 unchanged; source capability file SHA25610988792c68c43eb055d3798f8cea5549c1382868286b0e27771c23bcd16564b. No alias is required.

## Limits before activation

- A trusted full-task-validation callsite/authority boundary is still required; no client/save flag can opt in.
- Ordinary inventories with root/legacy/storage/crafting/NPC item producers are not complete under this task-only contract. Their receipt/projection closure is separate work.
- Current singleton grant definitions are covered; arbitrary stack merges/splits, consumption and producer-normalized tuples are not.
- Destructive finish expression semantics differ from availability visitation. Consumption planning, transactions, receipts and cold replay remain disabled, as documented in source-task-item-count.

Tests use pure grant proposals and synthetic location receipts: bag count1; valid equip count0; missing move/grant receipt, storage, duplicate location, altered quantity/key→unknown; unsupported query→unknown. No server/game/original executable ran.

Bounded check: `dotnet run --project tools/source-task-configuration/item-room-adapter-check -c Release`.
