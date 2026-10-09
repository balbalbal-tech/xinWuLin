# Main HUD layout repair

This is a NEW responsive arrangement of retained original HUD widgets, not a
claim of an exact Unity screenshot reconstruction or an implemented MMO feature.
Existing source texture and serialized prefab bytes remain unchanged. The newly
restored minimap PNG is byte-identical to its original source.

## Confirmed defects

- The bound `$taskBtn` had its placeholder graphic hidden, leaving an invisible
  active journal hit area. It now uses the retained original quest icon.
- `$menuBtn` is inactive in the source prefab, and the adventure path never made
  it active. Its callback was unreachable, as was logout under its hidden menu.
- Independent HUD / NGUI skill containers, nested centered offsets and hardcoded
  bottom-relative control positions left functional groups distributed across
  the play area rather than occupying stable edge regions.
- The location was a bottom-left time label and coordinates existed only in its
  tooltip. The same retained label now shows the actual server coordinates.

## First repair scope

Left: original portrait bound by the verified source appearance mapping, bounded
character name, existing HP / unknown MP / unknown energy / actual experience
and manual upgrade. Left-middle: original quest entry and retained RoleTaskWindow
labels showing current accepted tasks. Top-right: map name, source Unity X/Z
coordinates (rounded as MiniMapForm.PositionCalculate) and the original Quanzhou minimap with the real server-position dot.
The GS fixed-point coordinate is explicitly identified in the tooltip. Bottom-
left: bounded actual server notices on the retained ChatPanel nine-slice. Bottom-
center: the two retained learned-skill slots. Bottom-right: equipment, bag and
skills; system opens role-list / logout. Stop remains a distinct right-side
control. Unsupported source entrypoints stay hidden, without invisible controls.
The existing isolated diagnostic actions are under System until the ordinary
service hides them, rather than covering location information.

Icon pixels remain original: NEW atlas-region clipping removes baked Vietnamese
captions from supported action icons and source-font Chinese captions name the
actual action. No texture file is modified. A user reference image guided the
functional grouping, not the source of any game state or fictional capabilities.

## Original evidence and remaining HUD work

- Resource repository: `balbalbal-tech/jianxia2`, fixed
  `10997606fbcb870f23762487239e6a5fa9f7db72`.
- Current source HUD: `Assets/Resources/UI/Forms/MainWindow.prefab`, retained as
  `client/assets/ui/source/MainWindow.json`; source SHA256
  `52463f1999cfbb3591ac009a8ea029c6597cf0c1056cb0a18c9d1364cc128516`.
- Original client logic: `balbalbal-tech/jian2Code`, fixed
  `28a9d045635b830e32b03ef55364de13c1c4f6d8`, `MainWindow.cs` blob
  `27db6a7d5d98c0b67d7dbc12bc5f01f19d31b148`.
- `MainWindow.OnInitialize` attaches `RoleTaskWindow` / `ChatPanel` / `ShowChat`.
  The retained NGUI `Assets/Resources/MainWindow.prefab` contains complete
  `$RoleTaskWindow?` (61 nodes) and `$ChatPanel?` (212 nodes) subtrees. Their seven
  referenced atlases are already present. This patch binds RoleTaskWindow labels
  to existing validated story replies and reuses ChatPanel/bg_0013 for actual
  notices; sending chat remains unimplemented. No pretend channel buttons exist.
- `MiniMapForm.cs` calls `LoadMiniMapBoundUI(m_mapInfo.sceneId.ToString())`.
  `UIItemTexture.cs` loads that Addressables key directly. Original
  `Assets/Resources/MiniMapForm.prefab` exists (blob
  `cdfe979cb286a87d69d81ce37c2826add4946f68`), and original mapbound textures exist
  under `Assets/OtherAssets/Texture/mapbound/`. Existing main `unity_npcs.json`
  contains map25/scene25/client10025 and source bounds. The previously supplied
  worlddb was recovered with exact hash verification; its resource-texture rows
  and map-setting25 close the portrait and image-aspect mappings. Exact resource
  provenance is in RESOURCE_BINDINGS.json. The local map is read-only; it
  follows the source RefreshHeroPos algorithm in ShowRoleMap's246×206 window,
  using MapSetting's doubled2880×1728 extent and source edge clamps. The texture
  crop follows the player, while the marker moves off center only at map edges.
  NEW remaining difference: clicking it does not open RoleMapForm, and unbound
  NPC/path/team markers are omitted. Image/marker clicks are consumed,
  preventing accidental movement behind the HUD. Outside edges remain transparent.
  MainWindow.timeLabel originally shows time/FPS/latency, not coordinates; this
  adapter reuses that label and explicitly labels the new content 世界坐标, while
  the original MiniMapForm.PositionCalculate defines its rounded X/Z convention.

The tracker selects the lowest source task ID among accepted, incomplete tasks;
other active tasks are counted. Completed history and unaccepted recommendations
are never represented as active. Empty, pending-sync and actual target/progress
states are distinct. Its retained title hit control opens the existing journal;
transparent edges remain world-clickable. No new business request is introduced.
Role retirement clears bindings, and mismatched or older task states are ignored.

Chat sending/channels, expanded interactive minimap and unavailable social/auto-
combat features remain unimplemented. This patch does not change movement,
server protocol, progression or gameplay transactions. MP/energy are explicitly
unavailable rather than fabricated full bars.

## Verification

`client/QA/MainHudLayoutProbe.tscn` refuses headless operation. It renders the
original Quanzhou map and character behind the actual GameUi, using explicitly
synthetic player values. It exercises 1280×720, 1300×585, 1920×1080 and 1024×768;
checks edge bounds, disjoint action targets, real Godot pointer dispatch,
movement-focus policy, modal blocking / return, camera zoom and login reset.
Screenshots must be inspected separately. It is not TCP / host / full gameplay
acceptance. Final run results are recorded in VALIDATION.md.
