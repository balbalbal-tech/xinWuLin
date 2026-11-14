# Headgear: source attachment categories are not an equipment transaction

Fixed comparison: original `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72` and current `xinWuLin@04fe27af26e769c0c00774b4de747d090c6daa35`. The twelve input files in `source-pins.json` were checked against their exact Git blobs. This is a source comparison, not an original runtime trace, native appearance test or rebuilt persistence test.

## What the additional original files establish

- `ItemEquipSlot` declares only `ItemEquipSlotCount = 42`. It does not enumerate the head slot or prove the rebuilt server's numeric equipment keys. `ItemSlotType.ItemSlotEquipType` denotes the equipment container, not a particular position within it.
- `ItemEquipAttachType` contains `Helm`, decoration and pendant categories. `Helm` has enum value 1, but this is an attachment category. `Item.GetItemAttachType` obtains it from `ItemColumnPrototype.attachtype`, trying increasingly broad class/subclass keys. Neither the enum nor this lookup is a mapping from the GS cap tuple to a current equipment slot.
- This checkout's `EquipManager` provides constants and a `Hero` reference, but its strengthen-count and total-gem-level functions simply return zero. Its presence is not evidence of a complete original equip/unequip handler or attribute recomputation.
- `ItemEquipPrototype` and `ItemEquipAttr` serialize per-type model, attachment and attribute arrays. `ItemArmorPrototype` also carries `itemModeId` and attribute arrays. These are schemas, not the populated rows for the two cap types or a defense formula.
- `Item.GetItemModelID` follows the resolved `ItemPrototype.itemTypeID` through the appropriate equipment or armor table; missing entries return zero. A cap's display name or GS tuple alone does not establish that Unity type/model correspondence.

## What the current ordinary headgear feature actually does

The pinned `cap.txt` rows 3 and 39 identify the two source tuples `0/103/2` and `0/103/38`: 风雨巾 and 彩木发簪. Their weight is 5, required level 8, durability 25, and the defense cell is the raw string `12;4`. These values do not establish a final combat-defense calculation or a current visual model.

The current `HeadgearPolicy` explicitly labels its male/female creation choice NEW rather than a recovered GS `GetBody` bridge. Consuming the exact quest-281 package creates one fixed cap instance; the receipt retains provenance and fixed base metadata. That metadata includes outer/inner values 12/4, but storing metadata does not apply it to combat.

Current cap identity requires `EquipmentSlot == 0`. Validation requires the granted instance to exist exactly once in bag or storage and explicitly rejects it in `Inventory.Equipment`. General inventory validation separately requires an equipped item's declared slot to match its equipment dictionary key. Thus merely adding a client equip button, assigning the enum value 1, or changing the cap's slot in place would not complete the feature: it would conflict with existing identity, receipt and location-conservation rules.

## Smallest honest next functional scope

An actual ordinary headgear feature needs one coherent, versioned transaction contract: exact eligible issued instance, authoritative equip/unequip location change, unchanged issuance provenance, revision and replay fencing, and compatible bag/storage/history validation. UI selection must consume that contract rather than invent success locally. Existing saves must not be silently migrated or have receipt metadata rewritten.

Original visual or defense parity additionally needs the exact GS-to-Unity type mapping, populated prototype/model assets and the relevant attribute consumer/formula. Those have not been established by the inspected files. A deliberately NEW head slot, visual representation or defense rule may be designed separately, but must be named as NEW and verified end to end instead of borrowing authority from these enums or raw cap cells.

This document changes no production code, capability, item metadata, save or default setting. It does not claim that all original assets are absent, only that these inspected inputs do not prove the missing links.
