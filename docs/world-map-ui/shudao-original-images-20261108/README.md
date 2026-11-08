# Original Jiange Shudao / Jianmen Guan regional-map images

Branch `cloud/map-shudao-original-images-20261108` stacks on Chengdu-image commit
`a531285b4cdad63d28ee8d0949139b94c1e71714`, after source audit → 168/170 → Chengdu.
No main merge and no UI-hint-only change. Shared asset ledger/tests are cumulative.

Restored byte-exact source files from `balbalbal-tech/jianxia2` revision
`10997606fbcb870f23762487239e6a5fa9f7db72` under
`Assets/OtherAssets/Texture/mapbound/`:

| Map | PNG | Bytes | Git blob |
|---|---|---:|---|
| 剑阁蜀道 6 | 1120×512 RGBA | 1717023 | bd476cfdabfbaedd8246783ce095c8bc5d3d7a43 |
| 剑门关 17 | 1024×512 RGBA | 683958 | be6147fd92238865868bcd71a528850746c4338f |

SHA256:
- 6: `eee7ce84ffe6e05dbb97d8b05e5b2a9a3f9205f29b5560e055dd69ad58b79635`
- 17: `e835ecf2b0c6f55ad89454dbb916346119bd93ea868fbdc3f6e00a2ad7001611`

Both blobs were already pinned in the missing-resource ledger before retrieval.
Map 6 exceeds GitHub Contents' inline payload limit: its exact pinned Git blob
was retrieved via Git Data API; map 17 came from Contents base64. No bytes edited.
Existing source calibrations stay unchanged. Logical map 6 is 1120×512; map 17 is
1200×912, deliberately distinct from its PNG pixels. No invented geometry.

## Actual opening obstacle, not an image permission toggle

Both maps remain NotConverted with null navigationSha256/entryX/entryZ in every
current profile. We also inspected the pinned original revision's direct
`Assets/AssetUse/Scene` directory, the path used by convert_maps.py. Its 90 entries
contain no expected 10006_jiangeshudao.unity or 10017_jianmenguan.unity. The same
bounded check found no expected scenes for maps 10, 11, 13. Exact listing and
configuration evidence are in `scene-input-evidence.json`.

This establishes a missing direct input to the existing converter, not absence
from every source/archive or absence in the original game. We did not search the
entire repository or attempt a heavy conversion. Opening requires locating a
valid original scene/dependency and navigation source, converting it, and verifying
runtime behavior. A map PNG is not walkability. No configuration/portal/navigation
permission was changed; native navigable maps remain 29. Existing map detail can
now show these original images wherever active scope permits directory selection.

## Verification

- 18 source-audit tests passed: exact pinned bytes/dimensions, all profiles, no
  accidental navigation/entry claims, calibrated coverage and missing ledger.
- All 37 manifested images (35 local, world/title) fully decoded with Pillow;
  both restored images visually inspected. Reports adjacent.
- Source image coverage 33→35; configured maps missing imagery 156→154. Original
  173 calibrations and 78 region anchors unchanged. Total images 33,520,611 bytes.
- `git diff --check` passed. Only bounded Python/image checks; no Godot, large
  compile or conversion started. Existing guard unchanged, >2GiB disk reserve.
  No gameplay opening, rendered-engine screenshot or full-client acceptance claim.

Commands: `python3 tools/map-source-audit/test_audit.py` and
`python3 tools/map-source-audit/audit.py --output <report>`.

## Integration

Apply cumulative source-audit → 168/170 → Chengdu → this branch in order, or
explicitly reconcile all provenance/missing-ledger entries and test counts.
Never overwrite other asset restoration entries with older counts. No dependency
on independently published map UI branches; no runtime C# source modified.
