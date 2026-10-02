# Original Unity map conversion

## Scope and correction

The source checkout remains read-only at commit `10997606fbcb870f23762487239e6a5fa9f7db72`.

**The earlier SpriteRenderer-only conversion was visually incomplete.** It omitted Unity `TilemapRenderer` geometry. The broad dark floor gaps seen in Godot were a converter defect, not missing ground art in the source. Dependency closure and SpriteRenderer assertions did not detect that omission. Original Tilemap cells are decoded and structurally validated; no synthetic grass/floor substitute is used.

The available renderer inventory contains 29 maps with 96,925 SpriteRenderers, 3,804 MeshRenderers, and 264 TilemapRenderers. All MeshRenderers in these scenes are disabled or inactive, and their source metadata/geometry remains retained. There are 1,507,214 serialized Tilemap cells. Fourteen other scenes have unresolved source GUIDs and remain explicitly failed in `failed-maps.json`.

One further source limitation is explicit: 10009 has one active cell at `(46,55,0)` referencing Sprite `0876737202271e945934fbbd6aef4d02`. Both Sprite render-data texture references are `fileID: 0`, and the TileBase reference is the exporter's `deadbeef` sentinel. Its tint, cell, Sprite identity and reason are retained under `tilemaps[].unresolvedCells`; no pixels are invented. This is a source warning on a usable map, distinct from the fourteen unavailable scenes. An unused, zero-reference tile-matrix slot in the same source scene contains Infinity/NaN; those audit values are retained as strings and never used to generate geometry.

## Outputs

- `tools/convert_maps.py`: deterministic read-only source conversion
- `client/World/MapLoader.cs`: native Godot 4.6.3 mesh, texture, scenery animation and road-collision loader
- `client/assets/maps/<scene>/map.json`: original source geometry and map metadata
- `client/assets/maps/textures/<guid>.png`: exact original PNG bytes, hard-linked during this migration
- `catalog.json`: selectable map metadata, names, spawns, bounds, hashes and warnings
- `conversion-manifest.json`: exact resource inventory and structural validation results
- `tilemap-conversion-report.json`: each affected map's original/emitted/inactive/null tile counts, before/after navigation and geometry hashes, payload size and render-depth evidence
- `failed-maps.json`: unresolved-source scene list, never represented as complete maps
- `camp-spawn-review.json`: post-tour camp position changes, unchanged geometry hashes, exact NPC offsets and navigation validation

Map JSON files are limited to less than 95,000,000 bytes. Tile cells are batched by original atlas, sorting layer/order and 16-world-unit spatial chunk, never represented by individual Godot nodes. Compact base64 int32 cell records retain the original cell attributes for audit.

## Commands

From the migration directory, with Python 3, NumPy and PyYAML:

```sh
python target/tools/convert_maps.py --source source/jianxia2 \
  --output target/client/assets/maps --maps 10001_wulingmeng 10002_chengdu

# All scenes without unresolved direct source references:
python target/tools/convert_maps.py --source source/jianxia2 \
  --output target/client/assets/maps --all

# Add original Tilemaps to existing payloads, preserving navigation and spawns:
python target/tools/convert_maps.py --source source/jianxia2 \
  --output target/client/assets/maps --all --augment-tilemaps
```

Use `--texture-mode copy` instead of the default hard-link mode when source/output are on different filesystems. The source pixels are never modified.

## Coordinate/camera and sorting contract

- Authoritative and network positions are original **Unity X,Z**
- Godot coordinates are `(sourceX, sourceY, -sourceZ)`
- Unity's camera is orthographic, rotated `(90,0,0)` and looking straight down; the isometric appearance is painted into the original art
- Godot camera rotation is `(-90,0,0)`. Screen-up points toward Godot `-Z`, equivalent to source `+Z`
- Unity orthographic half-height 3.5 becomes Godot camera `Size=7`
- Camera, spawn and bounds are separate. The new-game 10001 plaza spawn is `(0,12)`; source editor-camera metadata remains unchanged
- Map sorting height is visual only and never changes authoritative collision/movement coordinates

Visual height is `(sourceLayerIndex-8)*4 + sourceOrder*orderScale - sourcePivotZ*0.0001`, with tiny deterministic tie-breaks. `orderScale` is bounded using the sorting orders of both SpriteRenderers and TilemapRenderers, keeping each layer's order contribution within ±1.5. Thus layer priority always dominates order, including extreme source values. The source `modle` layer is index 8. Actors use `MapLoader.RenderHeightForActor(sourceZ)` as their base sort height.

## Exact Tilemap conversion

Unity classes `1839735485` (Tilemap), `483693784` (TilemapRenderer), and `156049354` (Grid) are decoded explicitly.

Each cell retains and uses:

1. Serialized cell coordinates and Sprite index
2. Original Sprite tight-mesh vertices, triangle indices, texture rectangle, pivot, pixels-per-unit and atlas UV mapping
3. Grid cell size/gap, tile anchor, per-cell transform matrix, tile orientation matrix and complete parent Transform hierarchy
4. Tilemap tint multiplied by per-cell color
5. Tilemap renderer sorting layer/order and active/enabled state

All supplied Grids use rectangular layout and XYZ swizzle. Other layouts fail explicitly rather than being approximated. Source Tilemap animated-cell dictionaries are empty; separate SpriteRenderer scenery animations are handled independently.

Example: 10003 has five Tilemaps and 28,075 cells, including 22,642 grass-base cells. Its Grid is rotated 90 degrees around X and scaled approximately 0.64; cell size is 1×1, anchor is `(0.5,0.5,0)`, and the floor Sprite uses 64 pixels per unit. A unit Sprite quad centered at the anchor spans exactly one source cell. `m_Origin` is retained as the Tilemap's bounds origin, not incorrectly added a second time to already absolute cell coordinates.

`tilemaps[].cells` is little-endian int32 base64 with stride 9: x, y, z, Sprite index, transform-matrix index, color index, TileBase index, object index, flags. Batches with `sourceKind="tilemap"` have their exact `tileCount` and `vertexCount`.

Count conservation is enforced:

`sourceTileCells = visibleTileCells + nullSpriteTileCells + inactiveTileCells`

`sourceNullTextureTileCells` is a documented subset of `nullSpriteTileCells`. 10029's 14,297 source-inactive cells remain audited and are not drawn. The one source-null-texture cell in 10009 is explicitly unresolved.

## Runtime API and materials

Namespace: `Jianxia2.Client.World`.

```csharp
var map = new MapLoader();
world.AddChild(map);
map.LoadMap("res://assets/maps/10001_wulingmeng/map.json");
Vector2 spawnXZ = map.SourceSpawn;
bool walkable = map.IsWalkable(spawnXZ);
```

Public properties include `MapId`, `MapName`, `DisplayName`, `CameraSize`, `SourceBounds`, `SourceSpawn`, `BatchCount`, `SourceSpriteCount`, `SourceTileCellCount`, `VisibleTileCellCount`, `TilemapCount`, and `LoadedTilemapBatchCount`. Runtime logging reports loaded Tilemap cells/batches separately so SpriteRenderer success cannot stand in for floor coverage.

Static source art uses unshaded, double-sided, linearly filtered **AlphaDepthPrePass / Mix** materials. The original PNG alpha is preserved. The earlier alpha-scissor mode incorrectly made semitransparent dark tree-shadow pixels opaque; native A/B testing confirmed the fix. For example, source `1710-18_1.png` contains 46,714 dark semitransparent pixels with median alpha 109/255, versus only 2,170 opaque dark pixels. No texture repainting or fabricated shadow was used.

Scenery uses original default-state SpriteRenderer frame curves, timing, speed and looping. Shared frame meshes and MultiMesh groups keep 3,875 active source Animator instances efficient; three inactive source flags remain inactive. Source additive materials use additive blending. Arbitrary gameplay MonoBehaviours and general Animator state-machine transitions are not emulated.

PNGs load directly in the project; standard PCK exports can use imported texture remaps through the ResourceLoader fallback. Include JSON in export filters. Native resources are released on reload/exit and decoded CPU images immediately after texture creation. Reusing one MapLoader avoids keeping two large maps during queued replacement.

## Navigation and preserved data

`navigation.vertices` is flat source `[x,z,...]`; `navigation.indices` is flat triangle indices; bounds are `[minX,minZ,maxX,maxZ]`. The active original road MeshCollider supplies walkability and native Godot road collision. Binary Unity NavMeshData is **not decoded**, and a rectangular substitute is not used.

The Tilemap-restoration stage preserved every existing navigation payload and selected spawn byte-for-byte. Subsequent metadata-only camp corrections are separately recorded below; the road vertices, indices and bounds remain identical. Original SpriteRenderer projected XZ coordinates, UVs, indices and colors also remain identical. Where Tilemap orders require tighter normalization, only visual renderY changes; before/after hashes distinguish that from projected geometry changes. Two original zero-area triangles in 10033 are retained in source audit data and rejected by navigation consumers.

## Verification boundaries

Structural checks cover finite geometry, triangle bounds, texture existence/hashes, animation timing/frame references, exact tile-cell conservation, source transforms and layer ordering, unchanged navigation, and the per-file size limit.

Native Godot 10003 verification showed the same fence/cart/NPC camp changing from broad teal gaps to continuous original grass/dirt. Native AlphaDepthPrePass A/B fixed dark shadow interiors and softened original alpha edges while solid objects remained correct. Full 29-map rendered tour results are a separate acceptance gate; source/dependency counts alone are not visual verification.

Remaining rendering approximation: translucent scenery is grouped by source clip and static chunks, so very complex overlapping semitransparent shapes can sort differently from Unity. Camera, actor/UI overlays, gameplay behavior and complete online-system verification belong to the integrated client/server acceptance tests.

## Final Tilemap handoff results

- All 29 available map payloads are stable; 264 source Tilemaps and 1,507,214 serialized cells are accounted for
- 1,492,916 cells emitted as native batched geometry; 14,297 source-inactive cells retained without rendering; exactly one source-null-texture cell in 10009 retained as unresolved metadata
- Added 27,668 spatial/atlas batches and 5,971,664 original tile vertices
- At the Tilemap-restoration checkpoint, every navigation/spawn payload hash was unchanged. Later reviewed camp changes affect only spawn metadata. Every original SpriteRenderer projected XZ/UV/index/color hash remains unchanged
- Sorting normalization changed only visual renderY on 10001, 10008, 10009, 10071 and 10134 to incorporate the Tilemap order range
- Source maps 10008, 10025 and 10037 contain 24,505 original stray painted cells far outside their navigable areas, reaching source Z values near −296,598, −449,923 and −186,560. Their exact XZ/cell/UV data remains retained. Only the tile Z-sort contribution is bounded outside ±500 source units to prevent off-map paint from crossing visual layer bands
- All source-layer separation checks pass. Global renderY, including scenery instances, is `[-33.51095962524414, 4.206789914285714]`, inside the native camera's depth range
- Largest payload: `10035_tianboyangfu/map.json`, 69,552,168 bytes, below the enforced 95,000,000-byte limit
- 20,337 referenced original PNGs. The fourteen unavailable source scenes remain explicitly failed; 10009 is a separate usable scene with one disclosed source warning
- Final manifest SHA256: `982d70941d88ca3c128dd8d644906eb1846b5cbd5dfee9af09c44642bad2c1df`
- Final Tilemap report SHA256: `1c903b1e3493a25c0ec9bdd8a3bcd25b4e0ddda6675aabb6866378092d4946ce`

Final acceptance includes the rendered 29-map tour and complete gameplay/client-server regression; see QA_CLIENT.md and QA_NATIVE.md.

## Rendered-tour camp corrections

The integrated 29-map tour passed 585 structural/input assertions, but independent pixel review found that walkability alone did not guarantee a clear camp composition. Source road geometry can overlap painted building projections. Explicit new-game overrides now select these independently reviewed clear areas:

- 10025 泉州: `(53.961,49.904668)` → `(61,49.9)`, open paved plaza away from the blacksmith roof and wall
- 10038 昆仑: `(84.3,55.3)` → `(82,55.3)`, moving the forge NPC left of the entrance bonsai
- 10071 大理府: `(79.253893,33.714349)` → `(70,43)`, broad dirt square with space for all three NPCs

`REVIEWED_CAMP_SPAWNS` in the converter makes these choices deterministic. `apply_reviewed_camp_spawn` validates the exact player/merchant/quest/forge positions at offsets `(0,0)`, `(-2.5,0)`, `(2.5,0)` and `(0,2.5)`. Every camp passes 100 points covering ±0.5 around all four feet positions at 0.25 spacing, all six pairwise continuous road segments, and all nine original-ground support samples. An isolated C# executable linking the unchanged production `NavigationSurface.cs` also passes all 336 assertions: 100 containment, six complete-segment and six path checks per map.

All three placement previews were independently reviewed against original decoded art. Actual native Godot rerender is the remaining integrated acceptance gate. No source scenery, SpriteRenderer/Tilemap transforms, mesh data, navigation vertices/indices/bounds, materials or textures changed. `camp-spawn-review.json` records pre/post payload and navigation-metadata hashes plus matching geometry/non-navigation hashes. Its SHA256 is `77ba3a6d5e8a029a6227c3bf2d4a4d9b86fe55fa565f1117a3a1874e2dd49f93`. The Tilemap report retains its earlier stage hashes and separately labels current hashes for these three maps.
