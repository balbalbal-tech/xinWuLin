# World map client restoration (2026-10-26)

2026-11-08 resource follow-up: [original local images168/170](original-images-168-170-20261108/README.md) adds two pinned source PNGs. The 2026-10-26 counts below describe the earlier 29-image subset; current local-image count is31.

## Actual source, not a screenshot mockup

- Logic: `balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`.
  - `MainWindow.OnClick_WorldMapBtn` opens `WorldMapWindow`.
  - `WorldMapWindow` displays the `world` Addressables texture at 2600×1950, places the current-map flag at the matching map child, searches/paginates map names, and opens `RoleMapForm` on map selection. Selecting a world region does **not** directly teleport.
  - Its original list includes only type1 maps and excludes IDs1/67/134. Its fixed13-page/10-row scheme is not retained as a limitation or copied with its inclusive-boundary bug.
  - `RoleMapForm` loads the selected map's `sceneId` texture, uses `scene_info.minimap_*` bounds and `auto_map_setting` dimensions, and shows `icon_npc`, `icon_guaiwu`, `icon_chuansong`, `icon_zishen`. Original NPC/ground-click routing goes through `AutoPath`, not an arbitrary map-ID teleport.
- Assets: `balbalbal-tech/jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`.
  - `Assets/Resources/WorldMapWindow.prefab`, Git blob `173827a87779b2fce94181941cafcab700ed64cd`: exact78 map child positions and original collider sizes preserved in `OriginalWorldMapRegions.cs`.
  - `Assets/Resources/RoleMapForm.prefab`, Git blob `88f054ec0886494c45fb592b1a048aa31b09daeb`.
  - `Assets/OtherAssets/Texture/uitexture/world.png`, Git blob `3e54460977a2c5be25a211b1cb9605c7adc40901`: actual788×588 parchment world artwork. The source code's2600×1950 presentation size is preserved, not mistaken for source pixel resolution.
  - `Assets/OtherAssets/Texture/uitexture/form_tbg2.png`, Git blob `e9c82ed40914ef181632afa9722180cac58a2385`: original title-band texture.
  - `WorldMapWindow.$mapChess → UI_Icon.mapChess-001`: source atlas region193/579/26/30; source `UI_Icon.prefab` blob `49e30969d67ca53d166db5bec94dd25340f19319`. Uses the existing retained atlas, not a new flag drawing.
  -29 original local-map PNGs from `Assets/OtherAssets/Texture/mapbound/{sceneId}.png`, covering every map currently marked `NativeNavigationAvailable` in the runtime configuration. No whole-game asset dump.
- Source worlddb SHA256: `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`. `map_info`, `scene_info`, and declarative `MapSetting`3-uint row schema provide173 exact local-map calibrations. No original C#/Lua execution.
- `client/assets/ui/source/worldmap/provenance.json` contains all31 source image paths, Git blobs, SHA256 hashes, byte lengths and decoded dimensions. Total29,874,964bytes. Original bytes remain unchanged.

## Implementation / ownership

`ConfiguredWorldMapView` is a real Godot Control. The active full-world controller owns the catalog and current connection/map epoch. It calls `SetCatalog`, `SetLocation`, `Open/Close/Toggle` and listens to `PortalWalkRequested`.

The window contains searchable all-map navigation, the original region map, a source current-map flag, selected-map detail with calibrated original map imagery, current location, source portal connections, and paged NPC/monster information. It does not infer map geography for maps missing original anchors or source-calibrated images. Catalog name/ID comes from the active runtime, not an embedded admission whitelist.

Portal requests contain source map, exact portal key, spawn ID and owner epoch. The UI accepts only a currently available portal of the currently owned map. The runtime must still validate the current key/epoch, find a real walkable route to the source NPC, and obtain server proximity/admission approval. Multiple destination choices sharing one guide NPC remain separate by key. A region click never emits travel.

Map/connection-epoch changes close the window. Close/reopen, catalog refresh, selection changes and rebuilds invalidate previous button generations. Deferred source-map centering is fenced to its exact window. Resize rebuilds preserve correct marker/image calibration. Locally decoded images/atlas wrappers are owned by this window and released without disposing shared source icon resources.

## Explicit NEW adaptations / limitations

- Full runtime-configured-map listing replaces the original type1/exclusion/fixed-page restriction. Search accepts names or IDs. This listing does not claim every map has completed scene/navigation conversion.
- Godot responsive chrome, detail layout, zoom controls, and paged entity lists adapt NGUI behavior; not a pixel-identical port of every prefab widget.
- Current location is labeled according to the caller's current movement presentation; source NPC/monster rows are configuration locations, not claims of remote live state.
- Only explicit current-map portal walking is connected. Original cross-map AutoPath, ground clicking inside the region image, teleport item/payment settings, PK/team tracking and other unimplemented original systems are not simulated.
- The actual entry can provide a NEW M shortcut. The recovered source evidence establishes the `$WorldMapBtn` button, not an original keyboard key.
-160 configured-map rows currently lack a materialized local-map image and/or source calibration in this bounded asset subset. Exact IDs, source image paths/blobs and current runtime availability are recorded in `missing-local-map-resources.json`. The UI shows a missing-resource notice instead of reusing another map or inventing a minimap. The full list and source details can still open.

## Verification boundary

-27 pure-model assertions passed: all-map search, exact source anchors/calibration, current-map-only action gating, duplicate/unknown-data rejection, multiple destinations on one NPC, close/reopen, catalog replacement, stale callbacks, reconnect/map change, nonfinite-location handling.
- Actual new UI source compiled against the current real GodotSharp and client assemblies with0warnings/0errors. This is a component API compile, not the root aggregate client build.
-31 original PNGs had pinned Git-blob/SHA256 verification and full pixel decode. Original world, title and representative local-map pixels were visually inspected.
- No Godot engine run, screenshot of the implemented window, listener, live deployment, user-PC access, old-GS execution or live-save mutation was performed in this lane. Root owns aggregate build/integration and subsequent authorized runtime QA.
