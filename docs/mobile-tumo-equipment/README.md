# Fresh Tumo source blade inventory

This is the inventory component of the separately negotiated, default-off Tumo action demo. It supplies a NEW fresh-character initial grant: one real source 戒刀, mobile display type1001, in bag cell0 of the existing authoritative 8×8 Adventure inventory. It is not initially equipped. The old six display items and their saved identities are unchanged.

## Identity and ownership

The original source row is GS(0,3,53), weapon.txt line98: weight30, series0, durability70, physical template20..40, no magic pair. Actual instance pairs are rebuilt by the existing source routine using a stored seed and creation time. The original row's 新手禁用 is an explicit NEW test-profile exception; ordinary non-test equipment rules are not widened.

The independent storage owner version1 has exactly one instance and one initial-grant receipt. Its wire GUID and serial are 0x64000000 | character (character1..<0x01000000); its real inventory source instance is1/generation1. The receipt, seed/time, rebuilt properties and authoritative location are saved together. It has no parallel bag-position field. The real bag is the one existing Adventure inventory; source native equipment slot2 maps to wire storage slot10 and original98 attach target11.

Initialization requires the exact new world marker, a valid newly created player, no previous owner, and an empty real inventory. It cannot re-grant or adopt an old item. All active item domains participate in the same bidirectional GUID/serial collision check. Swaps use the existing prepared whole-save transaction and preserve the live player's owned object. A replacement/publication failure retains the existing recovery latch rather than reporting success.

## Consumer contract

MobileTumoWeaponState is only a read-only qualification view. Known is produced only after source receipt and real inventory validation. Approved additionally requires that exact instance currently occupy native2/wire10. The common display type1001 alone never qualifies. BagSlot=-1 means equipped; -2 is the default unknown value. Bag/Equipped/CurrentWeapon and the view read one inventory. The Host author owns current connection/scope, idle/living and pending-cast guards around the original98/100 exchanges; this batch supplies no parallel permission path.

## Validation and scope

The independent helper tests/MobileTumoDemo/TumoWeaponChecks.cs actually ran once inside the successful fifth live fixture, after real fresh creation and before real98. Its eight bounded clone checks cover the source rebuild, equip/unequip qualification, no duplicate grant, invalid source/property/time and both foreign GUID/serial collision directions. These eight checks are included in the fixture total of 52, not 52 additional TCP transactions.

On 2026-10-18, the fifth Host build naturally exited 0 with 0 warnings/0 errors, followed by the single bounded TCP chain naturally exiting 0. The real chain observed initial bag ownership, 98 then 106/99/417/2961, 100 unequip and 98 re-equip, and loss/restoration of the exact blade qualification. A cold Host reload compared the whole source instance and both normal/cancel cast receipts exactly; cold actual login retained the equipped qualification and did not replay skill stages. The accepted casts each recorded the actual MP-before to MP-after minus 1 transaction; later legal idle regeneration is not equated to those historical snapshots.

All six component leaves remain identical to the original candidate, and all four C# leaves match the actual fifth-build Compile lock. This component had no production or helper repair. Earlier joint failure logs remain preserved; they are not replaced by the successful fifth result. Evidence is pinned in FINAL_DOC_RECEIPT.json, including mobile-tumo-demo-host/BUILD_INPUTS-fifth.json and integration/validation/mobile-tumo-demo-{host-build,tcp}-fifth.log with their natural exit files. These are clone, protocol and cold-persistence results; visual rendering is reported separately by the client author.

No skill-book entry, attack/damage formula, new NPC supply, durability loss or normal-player equipment migration is added here. The source-configuration batch reads original MP1 independently; the demo's Host owner controls debit and cast stages. Existing visual model/icon resources are separate prerequisites, not duplicate payload.
