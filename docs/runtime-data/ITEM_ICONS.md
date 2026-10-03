# Exact native initial-item icons

This independent sidecar does not rewrite the eight frozen native gameplay exports. It resolves every distinct item in the original `auto_create_role` initial inventories through:

`item_prototype.itemIconId → auto_resource_texture.Id/strFile → exact NGUI atlas sprite → atlas material GUID → _MainTex GUID → source PNG`

The correct source table is **auto_resource_texture**, not `auto_resource_icon`. Its complete source schema is only `Id: uint` and `strFile: string`, defined by `Assets/Scripts/Assembly-CSharp/Data/ResourceTexture.cs`. The exporter validates all three required table blocks against their exact C# readers, retaining table lengths, row counts, duplicate-key checks, hashes and EOF evidence.

## Deliverables

- `server/data/unity_item_icons.json`: 23 items, 22 distinct icon resource IDs, five exact atlases (`UI_Item`, `_1`, `_2`, `_3`, `_4`), no missing/ambiguous joins
- `tools/export_unity_item_icons.py`: independent, deterministic standard-library exporter
- `tools/tests/test_unity_item_icons.py`: nine passing focused unit/original-input tests
- `item-icon-export-report.json`: output hash, source input hash and scope counts
- `item-icon-tests.txt`: test output, including verification that the eight prior JSON hashes remain unchanged

## Runtime contract

Root `records` is an array sorted by native `itemTypeID`. Each record contains:

- `itemTypeID`, `itemIconId`
- `iconResource`: complete original `{Id, strFile}` table row
- `iconAtlas.name`: exact source atlas name
- `iconAtlas.prefab`, `.material`, `.texture`: source-relative path, actual GUID, SHA-256 and metadata SHA-256; texture also includes width/height read from the PNG header
- `iconAtlas.sprite`: all original sprite fields, including name, pixel rectangle, borders and padding
- `iconAtlas.rect`: `[x,y,width,height]`
- `iconAtlas.padding`: `{left,top,right,bottom}`
- `iconAtlas.logicalSize`: trimmed dimensions plus explicit original padding

Consumers should use the source sprite identifier from the data rather than hardcode a C# fallback. Keep padding: scaling the trimmed image directly to the whole logical slot changes the original appearance. The exporter does not crop or alter image pixels and does not copy whole tables into the sidecar.

## Item 1001 / 戒刀 source proof

Original item row `itemTypeID=1001` has `itemIconId=10001`. The complete resource row is:

```json
{"Id":10001,"strFile":"wea_bla_003a0"}
```

`Assets/Resources/UI_Item.prefab`, lines 5196–5208, supplies:

```text
name: wea_bla_003a0
x: 1523
y: 2
width: 104
height: 112
borderLeft: 0
borderRight: 0
borderTop: 0
borderBottom: 0
paddingLeft: 9
paddingRight: 7
paddingTop: 4
paddingBottom: 4
```

The untrimmed logical size is **120 × 120**. Atlas GUID `148a32e1a2a1c014e842682d0cac9170` references material GUID `c0dd52073d56b004abbfce7860075b87`, which resolves to `Assets/Material/UI_Item.mat`. Its `_MainTex` GUID `fd8bc3c4cd6c80740b9947b560f468d5` resolves to `Assets/Texture2D/UI_Item.png`, **2048 × 2048**.

Source file SHA-256:

- UI_Item.prefab: `286ce287ecb0daaa8e08a2c332ddf021818ca0f7499eb5c52f619dec9e0f177d`
- UI_Item.mat: `896371e7ac4069d556e036167b43e44bc31d93c66b6456fddc2d52c4f2e53466`
- UI_Item.png: `d6c2b728b17a1629169818215eefafa9b6da0f3677db6903ad9e142fd00da6e3`

Every other icon has the same complete GUID/hash/rectangle evidence in the sidecar. Item 1084 shares resource 30591 with item 1011, so 23 item records intentionally have 22 distinct icon IDs; this is not a missing record.

## Reproduce

```sh
python tools/export_unity_item_icons.py \
  --source-root ../source/jianxia2 \
  --worlddb ../inputs/runtime-db/db/worlddb.bin \
  --output server/data/unity_item_icons.json \
  --report docs/runtime-data/item-icon-export-report.json

UNITY_SOURCE_ROOT="$PWD/../source/jianxia2" \
UNITY_RUNTIME_DB="$PWD/../inputs/runtime-db/db" \
python -m unittest discover -s tools/tests -p 'test_unity_item_icons.py' -v
```

These checks verify original data and join provenance. In-engine icon placement/rendering remains the UI integration worker's separate validation step.
