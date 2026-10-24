# NEW source bundle grant-only capability

This increment admits source reward `2,96,1,1` (新手上衣包) for server-compiled task finish transactions. It is a bounded NEW reconstruction, not an implementation of original bundle opening or native item defaults.

## Source and exact quantity

Authority: `balbalbal-tech/gs`, commit `5988037fa7f800370581c30c23d3b12a37655a9c`.

- `settings/gtask/gtask_prize.txt`, action253: Item `2,96,1,1`, 新手上衣包.
- `settings/item/other.txt`, physical5597: tuple2/96/1; weight0; level column24=1. Complete file1917130 bytes, SHA256 `06fb4e0834ff35e85a2d883ff4363c80422fc76ce2ae8533798ed862a7a31378`, Git blob `9e3571b29c42198aedd71b76e5984ca1b6be45d5`.
- `gtask_head.lua:1698–1709` invokes `gf_AddItemEx` with the source argument table.
- `globalfunctions.lua:407` takes quantity from table[4] when no override is supplied. Lines428–431 call four-argument native AddItem when table[5] is absent; otherwise they pass table[5] through table[13]. The separate `gf_AddItemEx2` defaults are not used here.

Therefore quantity is exactly1. Table max-stack9999 is not the reward quantity. Native defaults for binding, quality, status, expiry and stack placement remain unknown. No substitute defaults are fabricated. Raw4 remains raw4 in persisted receipts and wire task bindings; raw11 retains its exact existing tail. SourceArgumentCount distinguishes these admitted source forms, not the actual number of arguments in every native Lua branch.

## Limits

The admitted bundle supports grant and bag-view only. CanUse=false, CanEquip=false, combat stats unavailable. Each reward produces one immutable singleton bag instance through the existing authenticated task producer, shared instance allocator, receipt ledger and atomic save. There is no opening, drop, consume, merge/split, trade or native script execution. Multiple tasks may reuse the same configured admission; there are no task-ID-specific branches.

The complete original table is already tracked in CityTour resources. The project copies that existing file to the SourceItems output resource location, without adding a duplicate original table to version control. Parsing preserves physical row indexes; the real empty line7849 is ignored as an empty record, while nonempty wrong-column records remain invalid. Whole-file and selected-row hashes are mandatory.

Adding this admission changes the trusted policy hash and dependent catalog identities. Old-world receipts are not migrated or relabeled. Tests create new worlds and explicitly reject mixed-policy history.

Original tasks264–267 remain disabled. The male/female shop scripts only prove Sale42/Sale34, not a talk/task dispatch binding. Shop-preview permissions do not authorize task interactions. Jade equipment, female-profile availability and task-NPC dispatch remain outside this increment.

## Identity transition and regression evidence

The historical policy SHA256 is `284802d3eb0c8fd76ff7a02ef777a6196cebe2be0f64c8ed43b2e1b471d41e2b`; the new policy is `10988792c68c43eb055d3798f8cea5549c1382868286b0e27771c23bcd16564b`. The exact input changes are one additional pinned other.txt table descriptor and one grant-only raw4 descriptor for tuple2/96/1. Existing weapon admission is unchanged.

The shipping task catalog changes from `c4bf4ba1626ca96967f13c086dc4d5baa1a7814265bafb530453f53f5dfbaa05` to `4e7995a5029db3bbea5cd1b47b4b2c851c59f502e205d39bd71cd2a4d1b795f1`. SourceBundleGrant recomputes the historical value from a byte-exact historical policy fixture against the same original weapon source and current binary. It separately verifies the unchanged default enabled task set261/262/263 and rejection of old identity in a world opened against the new policy. This explains the updated identity expectation in TaskIdentityConditions without changing its actual task ordering, sex or rejection assertions.
