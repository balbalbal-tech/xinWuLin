# Original item slot metadata, isolated candidate (not run / not applied)

## Actual source rule
Original jian2Code commit 28a9d045635b830e32b03ef55364de13c1c4f6d8 Item.GetItemAttachType looks up auto_item_column_prototype using class*100000+sub*1000+third, then class*100000+sub*1000, then class*100000. It returns entry.attachtype or None(0). IsItemEquipment uses this result, NOT itemClass==1. ItemStorage.EquipItem only forwards an equip request (optionally explicit attach type); it is not authority to infer slot from an item name.

ItemColumnPrototype reads five uint fields: id, itemClass, itemSubClass, item3rdClass, attachtype. ItemEquipAttachType enum gives Weapon=11, Weapon_Sub=12, Mount=24. Source files and UTF-8 SHA/Git blob identities are retained. These fetched decompiler files are a different source snapshot from the catalogue's original Unity-reader hash; no claim of byte identity to that earlier reader. Their five-field load layout matches the catalogue and the exact table payload length.

## Actual table and current directory join
Read existing feature-source-inputs-20261110/worlddb.bin only. Whole SHA256 53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7. The existing catalogue identifies offset 3203927, 389 stored bytes, SHA256 582829b1897e3b1208315bbaa06ccaa4e897c331d06e234a1786c43721f79652. Raw Deflate fully consumed; decoded 1141 bytes SHA256 0f35986fe83973e8dd9fad5142a439a90ba95ade949fd172129ed9d799f158fb. One-byte count57 followed by57*5uint rows, unique ids and no tail. Both stored/decoded hashes and whole file were checked in this read-only inspection. Full57 rows retained as text.

25 source-records rows joined by the original exact/fallback precedence:
- 1001–1015 plus1084: Weapon11 (16 rows).
- 21001: Mount24.
- 31570,31827,34801,34901,34925: Weapon_Sub12 (5 rows);34801 falls back from403002 to403000.
- 31509,32056,34546: no mapping, None0.
Thus22 have an original attach mapping, not17. Names such as 灵剑 and 飞鱼手 are not used for classification. No assertion that any of these are currently wearable or that the source enum matches NEW worn:2.

## Candidate boundaries
NewInventoryOriginalSlotProjection resolves only verified entries from the existing strict NEW-mobile-item-v1 directory, then uses the original57-row lookup. It labels three actually used enum values in Chinese. Unknown keys yield unknown metadata, no mapping yields no source slot (NOT cannot-use), future unsupported slot names remain unknown. No permissions/actions, mutation requests, profile/schema/save changes.
Details candidate is the frozen readout Details baseline plus one interpolation of this plain metadata in its already confirmed/owner-scoped detail text. candidate-identity records base/after SHA. It contains no paused refresh change. Old frozen source and all evidence untouched.

## Proposed pure verification (not created or run)
New independent8MiB/60s/512MiB-AS/384MiB-RSS target, prepare<=256KiB, original disk+lock guard. Source closure: production MobileItemDirectory, isolated projection, Probe. JSON actual57 rows+current25 records+source identities by read-only reference. Proposed checks: all25 joins including enum label;34801 exact-miss/subclass-fallback;opaque/unknown/malformed keys;name-independent known keys;16/5/1/3 count;all57 table identities; Details exact one-line diff preserving every owner/action guard. Actual worlddb table decode can be performed under guard with existing3.6MiB file read-only, no copied atlas or native resource target.
This pure scope proves source metadata mapping only, NOT native rendering, current equipment permission, or live server. No test process has been started. Native integration must wait appropriate approved window/budget and must not revive the paused40MiB refresh target.
