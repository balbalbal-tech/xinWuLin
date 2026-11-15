# NEW: witnessed two-item swap at the storage keeper

This is a finite NEW interaction, not recovered GS drag/drop or automatic sorting. In the existing ordinary storage-keeper session, choose **交换两件**, select two eligible bag items, then confirm. Both must be source-admitted singletons with a retained warehouse-withdrawal position witness. Empty targets, stacking, unknown items, equipment slots and warehouse slots are not swap destinations. Ordinary starter weapons lack retained equip/unequip position history and are excluded. The UI states this limitation; normal deposit/withdraw eligibility is unchanged.

The existing completed-279, live owner/contact, stopped/noncombat, no pending crafting/rest/growth and saved-state gates remain. Mobile/CombatTest domains are excluded. No cash, item quantity, item identity, weight, equipment, capacity, source reward or crafting rule changes. This adds no remote or carry-anywhere warehouse access.

Protocol rollout: update this client and server together. New storage replies add `bagMove*` fields that the old strict client cannot parse; the new client accepts older replies without these fields and keeps swapping disabled.

## Persistence and boundary

New opcodes2423/2424 carry the exact old two cells, both item identities/generations, player/actor revisions and a separate swap-history sequence. Inventory.Version remains its existing schema version. The nullable storage child ledger is independent of transfer receipts, limited to256 swaps, and does not spend the reserved withdrawal receipts or revision/snapshot capacity. The transaction validates/clones the whole root, swaps only the two bag entries and atomically saves both revisions and the receipt. Durable retry checks the original command; its acknowledgement is independent of the latest displayed state. Unknown results retain the original request across panel close/reopen, rather than inventing a replacement swap.

Cold replay relies on **existing validated storage receipts as withdrawal authority**. It does not newly prove the entire bag was empty at every historical withdrawal. Within this explicit boundary it tracks the two witnessed positions through subsequent transfers, swaps, recorded headgear equipment changes and retained quest/headgear consumption. It rejects invented position jumps, an untracked counterpart, empty-target swaps and different consuming operations sharing one revision. Only consumption entries from the same original novice task batch may share a revision. Historical skill/lesson snapshots retain every prior swap receipt; new receipts must be after both saved revision cuts. No current-layout coincidence or self-reported digest substitutes for these checks.

## Necessary checks

- Shared283-source type compile:2026-11-15 02:28:42 UTC,7.949s,csc0, no warnings/errors; one pre-existing CS9236 info. Inputs088f47c4; output8917d3a6.
- Online945-source type compile:2026-11-15 02:30:29 UTC,31.760s,csc0, no warnings/errors; one pre-existing CS9236 info. Inputs65df530a; outputd9de9d40. Includes published ordinary35 upgrade and the narrowly merged history file.
- Actual Replay/Shared-rule checks:2026-11-15 02:31:59 UTC, compile0/run0,8/8 assertions,1.235s. Inputsffcc4a7d; outputd9f71f95. Explicit structural and source-admission doubles are used. One unused-double EquipmentSlot CS0649 warning is retained, not suppressed. These checks do not execute real source admission, Store, Host or a business artifact.
- Client1653-source type compile:2026-11-15 02:37:07 UTC,60.404s,csc0, no warnings/errors;12 pre-existing CS9258 infos. Inputs e402694f; output e62da8ce. The combination includes this swap feature plus independent non-Quanzhou HUD copy76b7c582 and map waypoint deletion e15df36a; those two features are not in this publication package.

The eight checks cover legal witnessed swap, empty target rejection, forged next source, missing second withdrawal, intervening storage, subsequent task consumption, cross-consumer revision collision and recorded headgear equipment transitions. Input hashes stayed unchanged and all check/compiler process groups ended. No real save, restart/reconnect session, native UI/focus or network acceptance has been performed. Previously known unrelated held map/Patrol changes are not in this batch.
