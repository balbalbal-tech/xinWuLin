# Native navigation recovery (2026-10-03)

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`. These results were
recomputed from the restored source bytes, not copied from lost-cloud test claims.

## Source behavior and asset references

- `Assets/Scripts/Assembly-CSharp/AutoWay.cs:40` calls
  `NavMesh.CalculatePath` with the hero's area mask. The source road MeshCollider
  is a click surface, not the complete baked navigation authority.
- Each supported `Assets/AssetUse/Scene/*.unity` contains a `m_NavMeshData`
  fileID 23800000 reference. Resolve its GUID through
  `Assets/NavMeshData/*.asset.meta`; do not infer scene/asset correspondence
  from filenames. Example: 10001 references
  `9f291516e4cd3bf4b96daef2b014f702` (`NavMesh_27.asset`).
- The 29 supported scenes decode to 12,504 tiles / 73,287 native polygons.
  Exact per-map input hashes, reference paths, agent build settings and export
  hashes are in each `navigation.json.gz` and `native-navigation-manifest.json`.
- 28 assets declare Unity `2020.3.49f1c1`; one declares `2021.3.45f2c1`.
  Both use serialized file v22 and the same native tile layout v16.

## Validated binary layout

The v22 48-byte big-endian header gives metadata/file sizes and the data offset.
Metadata is little-endian with one type (class 238, NavMeshData), one object
(pathID 23800000), and a stored type tree. The decoder checks all object bounds.

The object starts with flags and three editor/prefab references (40 zero bytes),
an aligned string name, then a tile array. Each tile is a byte-array length,
native bytes, alignment, and a 16-byte hash. No signature scanning is used to
extract or advance between tiles.

Tile header is 72 bytes: magic `VAND`, version 16, X/Z tile coordinates, layer,
polygon/vertex/detail-mesh/detail-vertex/detail-triangle/BV-node counts, bounds,
and quantization factor. Following arrays are:

1. Vertices: 12 bytes, little-endian float XYZ
2. Polygons: 32 bytes, six uint16 vertex indices, six uint16 neighbors,
   uint32 flags, uint8 vertex count, uint8 area, uint16 type
3. Detail meshes: 12 bytes each
4. Detail vertices: 12 bytes each
5. Detail triangles: 8 bytes each
6. BV nodes: 16 bytes each

Every tile's exact length is checked against the count-derived length. Convex
surface polygons are preserved; the triangle index list is just a fan expansion
for compatibility and Godot's click collision shape. Internal neighbors are
one-based polygon indices. External neighbors carry 0x8000 plus a cardinal side.
Cross-tile portals are the overlap of oppositely facing edges in adjacent tiles;
partial edges are supported, so tile seams are not mistakenly disconnected.

All current files have empty heightmap/height-mesh/off-mesh-link arrays, identity
rotation and zero translation. The decoder rejects a different layout instead
of dropping unknown data. Off-mesh jumps are not invented or enabled.

The source tile coordinates have float seam discrepancies around 0.00003 world
units at larger positions. Geometry comparisons use a physical-distance tolerance
of 0.0001; a normalized segment parameter tolerance must not grow with ray length.

## Bounded runtime

`shared/NavigationMesh.cs` is independent of Godot. It indexes convex polygon
bounds in 8-unit cells, uses exact segment-vs-convex-polygon interval coverage,
A* over native portals, and checks every smoothed route segment. Limits cover
payload size, coordinates, vertices/polygons, spatial entries, portal counts,
search nodes and candidate spawn attempts. Nonfinite positions fail closed.

`server/NavigationSurface.cs` prefers an adjacent native `navigation.json.gz`.
`WorldZones` uses its validated native spawn when initializing catalog zones.
Legacy triangle fixtures are supported by the shared runtime for protocol regression tests; native
sidecar parse errors are not silently downgraded to road geometry. Client-side
walkability will use the same implementation. Existing authoritative per-tick
swept checks in `server/World.cs` remain in force.

## Reproduction

From repository root (source checkout is a sibling):

    python tools/convert_native_navigation.py --source ../source/jianxia2 --maps-root client/assets/maps --maps 10001_wulingmeng
    python tools/convert_native_navigation.py --source ../source/jianxia2 --maps-root client/assets/maps
    python tests/NativeNavigation/test_decoder.py ../source/jianxia2
    dotnet run --project tests/NativeNavigation -- client/assets/maps

No scene/texture conversion or Godot import is needed. This stage verifies native
navigation and its provenance; it is not a substitute for integrated runtime or
visual rendering QA.

## Fresh results

- Python source decoder: 3 tests pass, all 29 asset/sidecar matches and every portal
  midpoint checked against both convex source polygons
- C# focused query runner: 29 maps, 73,287 polygons, 145 routed paths, 515 assertions
  pass in 0.92 seconds (not an integrated TCP-server result)
- A 99,998-unit segment with a 0.01-unit hole remains blocked, proving segment
  tolerance does not scale into a long-distance wall skip
- Native boundaries exclude the old 10027 camp by 0.058865 units. Its sidecar stores
  X=14.783335, Z=56.615883, and the original road-derived camp for audit. The other
  28 camps remain unchanged. The exporter refuses automatic adjustments over one unit.

Integrated TCP regression after source-native server hookup: navigation destination/swept collision and real source map 2/2 scenarios (45 assertions), forced L-corridor detour 1/1 (20 assertions), real 29-map world/snapshot capacity 1/1 (282 assertions). Server and shared builds passed with zero warnings/errors. These are newly executed tests in this recovery, not the older baseline report.

Storage packaging uses deterministic gzip (level 6, mtime 0) as the single
authoritative navigation sidecar. Every decoded JSON byte is identical to the
previous verified sidecar; `native-navigation-storage-proof.json` records both
hashes and sizes for all 29 files. Shared decoding caps decompressed input at
64 MiB and never falls back after invalid gzip/native input.

After gzip packaging, fresh verification repeated all 515 shared assertions and
all four TCP scenarios (347 assertions) against an isolated publication snapshot:
HEAD baseline server/shared/tests plus exactly this stage’s NavigationMesh,
NavigationSurface and WorldZones, reading the real compressed 29-map assets.
The in-progress native-gameplay integration was intentionally excluded from
this stage-specific result; its aggregate regression remains a separate gate.
