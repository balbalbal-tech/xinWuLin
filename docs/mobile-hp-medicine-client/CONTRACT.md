# HP medicine client extension (NEW, default off)

This candidate is reconstructed against `beea1d03d133817cea4fdc9a1e4ab2e14a9a1511`. It does not inherit validation results from the unrecovered HP50 candidate.

## Negotiation and entry

- Both endpoints must explicitly enable `--mobile-combat-hp-medicine true`, in addition to the existing medicine/practice prerequisites. Windows repeated launcher switch: `-MobileCombatHpMedicine`. Persisted launcher JSON key: `MobileCombatHpMedicine` (strict boolean). The ordinary launcher preserves the key without activating it.
- Client construction appends `enableCombatHpMedicine=false`; it requires `enableCombatMedicine`. Auth and resume request `CombatHpMedicine`; a successful auth must return the exact `CombatHpMedicineAccepted` value. A local flag cannot grant inventory or restore HP.
- Added HP fields use `WhenWritingDefault`, or `WhenWritingNull` for `HpItem`. Old MP-only auth, claim, and state payloads do not gain false/null/zero HP fields. Old MP state names retain their meanings.

## Inventory and original messages

- MP keeps mobile display34511, bag slot6, wire GUID `0x80000000 | characterId`, character IDs below `0x80000000`. Existing shortcut slot30 stays bound to MP34511.
- HP uses mobile display34501, bag slot7, GUID `0xc0000000 | characterId`, character IDs below `0x40000000`. Negotiating HP does not globally reduce the valid MP character-ID range.
- Source instance IDs follow actual claim order (1 or 2), source generation1. They are not fixed to potion kind. A state cannot declare the same source instance for both items or change a known source identity.
- Hero82 filters only each negotiated, exact medicine identity after checking type, slot, GUID/serial, owner/creator, status, and quantity. Unexpected high-namespace inventory remains an admission error. Unnegotiated HP items are never silently hidden.
- Original88 emits storage1/slot7/count1 for HP and unchanged storage1/slot6/count1 for MP. Original102,109,103 are the sole wire inventory updates. HP comes from the existing real Hero85 property3 consumer, preserving the exact Hero creation; no local heal is applied.
- Both medicines share the pending-operation fence. A2904 use completion must match the shared attempt number, the selected medicine's durable use sequence, the unchanged other medicine sequence, and the actual single-dose inventory decrement. Original89 never releases the fence.
- Equipment keeps reserved slot6 while MP is negotiated, and slot7 while HP is negotiated, including after a stack is consumed. Create/swap/unequip selection cannot occupy those slots.

## Original UI consumers

The original `LegacyRoleBagForm`, `LegacyItemTips`, and `LegacyNpcMainWindow` host the added HP item, its single-use action, and a separately gated claim button. Owner, Hero creation, bag epoch, contact token, state identity, and revision are rechecked before actions. Pending requests disable both claim buttons. HP has no new shortcut binding. Displayed counts and HP/MP use server state only.

The GS medicine effects are NEW practice mappings: HP续命丹(1/0/42) and MP无常散(1/0/45), each restoring60% of the corresponding maximum through the server. Neither the mobile item name nor borrowed original icon is represented as an original mobile gameplay effect. Dead characters cannot use the HP medicine to revive; server-side reverse-life and other policy checks remain authoritative.

## Focused verification

`tests/MobileHpMedicineClient` compiles the production Networking files and checks the default-off/legacy serialization, Auth/Resume requests, dependency rejection, source declaration order, exact wire identities, negotiated Hero filtering, equipment exclusion, and the original85 HP consumer. These focused contracts do not claim a live Godot interaction recording or a full client/server TCP scenario. Build and run results must be taken from the newly compiled candidate's logs, not from the old MP or unrecovered HP candidate.
