# Original Chengdu west/north regional-map images

Branch `cloud/map-chengdu-original-images-20261108` is explicitly stacked on
`45225065f192f5f1582172d0c8e2053c1d3cccc8` (168/170 original images), which itself
builds on `da0e569b517c0f80ca94e16f37f30f162d120e58` (source audit). No main merge.
This is asset restoration, not another display notice or synthetic artwork.

Recovered exact original images for Chengdu's two currently missing neighboring
regional maps:

| Map | Scene | Original PNG | Bytes | Git blob |
|---|---|---|---:|---|
| 成都府西 10 | 10 | 480×480 RGBA | 671530 | 6b6d7a25502bfd503d53f5e5e9f5e6e2d47286c2 |
| 成都府北 11 | 11 | 480×352 RGBA | 478034 | 65855e23db3d8abeb1cddc3b487a8a7167afa756 |

Source: `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`,
`Assets/OtherAssets/Texture/mapbound/{10,11}.png`, fetched through GitHub Contents
API at that exact revision. The existing missing-resource ledger independently
pinned both Git blobs before retrieval. All original bytes are unchanged.

SHA256:
- 10: `18d55ba0b66dec8a32ced7ccacc6e6e1c62a5e66915347060a267ee5d6a9ca10`
- 11: `94886fd34a4aa8df9c07191a697f7624ffeeae450d89e34ca0b896aa434bd863`

Existing OriginalWorldMapLocalMap source calibration is retained unchanged:
- Map 10 logical size 720×720; X 0.2698709964752197..77.1781997680664,
  Z 0.053966499865055084..76.9614028930664.
- Map 11 logical size 720×528; X -0.07556919753551483..77.07230377197266,
  Z -0.0856667011976242..56.727298736572266.

Logical sizes differ from PNG pixels intentionally, matching original MapSetting.
The existing map-detail loader now has real art for these two directory entries
where the active scope permits selection; it need not show missing-image text.
This does **not** open walking or teleport travel to these maps. Both remain
NotConverted in all three runtime profiles. No navigation, scene, portal, server,
spawn, calibration or scope files are changed. Native navigable count stays 29.

## Verification

- Both files match pre-existing pinned source blobs, API byte sizes, SHA256 and PNG
  dimensions. Pillow fully decoded their pixels; both images visually inspected.
- All 35 manifested source images fully decoded (33 regional images, world/title).
- Seventeen source-audit tests passed, including new exact-pin and unchanged map
  availability checks. Existing 173 calibrations/78 region anchors remain valid.
- `audit.json`: source-image count 31→33, missing map count 158→156. Full PNG asset
  bytes now 31,119,630. No source image or world geometry was invented.
- `git diff --check` passed. These are bounded Python checks only; no large build,
  Godot process, screenshot of rendered UI, gameplay or full-client QA claimed.
  Engine QA still requires the existing verified shared runtime lock. Resource
  guard settings were not modified, and >2GiB disk headroom remains.

Commands:
```
python3 tools/map-source-audit/test_audit.py
python3 tools/map-source-audit/audit.py --output docs/world-map-ui/chengdu-original-images-20261108/audit.json
```
Pixel decoder results are in `pixel-decode.json`; unit output in `tests.txt`.

## Integration

Integrate the source-audit → 168/170 original-image → this branch chain in order,
or explicitly reconcile provenance and missing-resource ledgers. Do not overwrite
another asset branch's entries/counts when resolving manifest conflicts. This
branch changes shared ledger/test expected counts, but no map UI/runtime source;
it has no dependency on the later map UI convenience branches. Future map opening
still needs real scene/navigation recovery and its own appropriate verification.
