# Single iron-spear inventory capability: implementation contract

## Finite scope

One item only: original GS(0,6,97) 铁枪, mobile item1006, quantity1, slot10 weapon, existing right-hand model3008 and male class7 actions from the separately frozen presentation batch. This is NEW appearance-only test supply, just like the existing mobile six-item preview; it does not contribute GS attack stats, alter skill/range rules, or grant all15 categories. No generic equipment-v2 system.

## Explicit capability and old peers

New exact launch flag `--mobile-iron-spear`, defaultfalse. Require current equipment-crossmap plus Starter261 and combat-practice parents. Auth request/resume/result carry an independent negotiated bool. When the server explicitly enables this domain, character admission requires peer acceptance before initial82; an old peer does not enter a partly understood inventory world. A saved spear sidecar with the capability disabled fails closed with an explicit profile error, never discards the item. Existing saves without the optional sidecar continue unchanged. Claim is always a deliberate user action; enabling the flag alone creates no item.

## Item namespace and collision validation

Keep the old six-item list, source hash, identities and `(character−1)*6+i+1` untouched. Keep MP `0x80000000|character` and HP `0xc0000000|character`, and their separate source inventory, untouched. The spear GUID/Serial use `0x40000000|character`; the admitted owner domain must be positive and below0x40000000. Grant validates that the chosen GUID/serial are absent from every owner's old preview and all medicine grants, not just the current player's bag. A global sidecar validator also compares every spear to every old preview GUID/serial and every MP/HP wire GUID, and rejects duplicate spear IDs/owners. Existing medicine `GuidAvailable` and whole-state validation must see spear IDs too, so collision rejection works in both grant orders. No assumption that a high-bit prefix alone proves uniqueness.

## Independent saved receipt

An optional dictionary stores one immutable receipt and one current location per character. Receipt pins policy, original source SHA, character/generation, type1006, GUID/Serial, quantity1, source NPC24849 proof, accepted time, operation ID, and a bounded local revision. Location is either bag cell0–63 excluding6/7, or equipment slot10. Only explicit successful claim creates the row; at most one row per owner. Do not add it to AdventureInventory, whose medicine ledger intentionally accounts for exactly two possible drug instances. Do not add it to StoredMobileEquipmentPreview.Items, whose immutable six records still validate exactly as before.

## Claim authority

Use the actual map25 NPC24849 contact resolver and captured creation/owner/session/position proof, actual distance≤2m and idle path, valid current root/lease, living player, source level≥1. Revalidate authority and whole-state fingerprint immediately before replacement. Contact tokens are single-use and short-lived. No teleport, invented source actor, automatic lesson, level grant, resource refill or HP seed. On accepted grant choose a truly empty combined bag cell, deterministically preferring8; never use medicine6/7. Return original inventory-create102 only after the single durable replacement and owner publication. Repeat claim returns already-owned without creating a new instance or moving the old one.

## Atomic equip and unequip

Keep original C2S98/100 and S2C106/99/101/417 layouts. One combined read-only view overlays old six items and the independent spear. A narrow coordinator handles only this seventh type plus the original six, under the existing server gate and exact live owner lease.

- Equipping the spear swaps the existing slot10 weapon into its vacated combined bag cell.
- Equipping an old weapon while the spear is held moves the spear into that old weapon's vacated cell.
- Unequip selects an empty combined cell and rejects occupied/reserved6/7.
- Every original six-item identity remains located exactly once in its existing ledger. The spear remains located exactly once only in its sidecar. Equipment slot10 is mutually exclusive across ledgers.
- Clone one whole state, stage both sides, validate all identities/locations/collisions and authority, do one durable replace, then publish both owner records. No separate successful first half.
- Only after successful durable publication send106 then99/101 then417. Same-map exact known remote owners receive417. Initial82 and reconnect use the same combined view. Failure sends no successful ACK or partial inventory mutation; publication uncertainty enters existing recovery.

## Client and UI

Negotiated capability permits exactly the seventh type and its namespace, not arbitrary inventory records. Initial82 admits six or seven items; original102 can add exactly the newly claimed spear. All owner, GUID/Serial, unique type/location, count1, reserved slots, revision and417-vs-inventory checks remain. Current equipment mutations still wait for real106+ACK+417 before appearance. Bag icon/name and own/remote appearance use the previously frozen exact mapping. Expose a separately named “领取铁枪（NEW外观测试）” action in actual NPC24849 dialogue, with current contact checks and a one-shot request fence. The original bag/equipment UI then equips it normally.

## Launch and tests

Add a separately named paired FieldCombat+Weituo+IronSpear17 test preset and new save directory; do not silently modify the already shipped FieldCombat-v1 preset, BAT, local JSON or save. Reuse only configured Maps/Native/Godot paths. New capability is explicitly paired on both processes.

Minimum checks: strict defaultoff/parent/capability gates; exact one-time source grant; collisions in both medicine/spear grant orders; original six IDs unchanged; atomic old↔spear swap and reserved medicine slots; failed replacement no published success; reconnect/initial82 retains exactly one spear and417 matches combined equipment. One small actual TCP claim/equip/swap/reconnect path, server/client builds, no visual claim. Preserve first failure logs and diagnose cause; no broad regression matrix or production seed changes.

## Validation on 2026-10-17

Final integrated source base: `8f98767b647fba8b956f45fb15c7bd0709f8430c` (separate Weituo preset), including the previously published iron-spear appearance batch `9636186c8ee6ee049c5c8f3068a6dc8a375318a5`.

- Host plus the production Networking consumer compiled with0 warnings/0 errors on the third incremental build.
- The first and only actual TCP run passed120 checks and exited0. It used a unique new temporary save, original map25 navigation47/49, original task261/earned level2/explicit GS35 lesson, actual teacher contact, HP grant before spear and MP grant after spear, one spear102, original six identities, both exchange directions106→99/101→417, reserved cells6/7, capability rejection before82, cold82, and a second same-map player's actual82/417. No production HP, level, RNG or positions were injected.
- The same run deliberately injected one exception after the single whole-state replacement in that temporary test save. Neither live owner half nor a successful106/ACK/417 was published. Recovery stayed latched, normal shutdown refused a stale checkpoint, and cold reopening loaded both replaced inventory halves consistently. This is a controlled after-replacement fault test, not a claim that every storage fault was tested.
- Source-level collision cases checked the actual production validators in both medicine/spear directions, including preview Serial overlap. The old six-item immutable records stayed byte-equivalent through normal and fault-recovered swaps. Whole-state idle revisions naturally advance, so the preservation assertion compares exact medicine/skill ledgers and actual HP/MP/Third values rather than pretending heartbeat revisions are frozen.
- Godot C# production compiled with0 warnings/0 errors and exited0 (1m28.08s).
- The actual merged PowerShell parameter/config/argument code passed32 checks and exited0: exact paired17 capabilities, separate save, oldField15/Weituo16 preservation, parent gates, fixed overrides, unchanged JSON and BAT pause behavior. That check did not run a game/native library or create a game save.

Retained failures: first Host compilation exposed a receipt field typed `string` where the existing `PracticeCreation` domain is `long`; the receipt now stores and validates that actual positive creation generation. Second compilation reached the test consumer and exposed an `int` literal in a `ushort` opcode collection; the test literal is now explicitly `ushort`. There were no failed TCP runs and no gameplay rule/seed changes to make the test pass.

Logs are named `iron-spear-inventory-build-{first,second,third}.log`, `iron-spear-inventory-tcp-first.log`, `iron-spear-inventory-godot-first.log`, and `iron-spear-inventory-launcher-first.log` in the validation bundle. This batch does not claim Windows double-click execution, Godot visual inspection, a full old-profile regression matrix, combat-stat spear equipment, female spear actions, or all weapon categories. Those remain outside this one-item capability.
