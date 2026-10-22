# Source-native spawn descriptors and NEW display diagnostics

This is an inert shared-data boundary, not an activation path. It does not change `MobileConfiguredSpawn`, the existing 24-point layout/validators, pool capacities, world construction, the production entry point, snapshot sending, original GS execution, native selector/RNG/terrain, AI, scripts, loot or respawn.

## Authority and identity

- `SourceNativeSpawnDescriptor.Native` contains the authoritative signed int32 pair. `AnchorNative` independently preserves the original candidate anchor, including when a caller describes an explicit placement candidate. Neither is derived from a display float.
- The map manifest identifies the GS map, claimed Git revision, map stem and exact source file path/content SHA256/byte count. `SourceSpawnFileDigest.Capture` hashes actual supplied bytes and optionally enforces a pin. A revision/path label is not cryptographic repository authentication. The source catalog must validate the semantics of these files first.
- The descriptor retains the original template key and uint lookup hash, template table and physical row/hash (excluding CRLF, matching the catalog), DAT file/record offset and hash, INI sort, DAT record, anchor index/file offset, point kind and nullable attempt index. Source template hash is **not** an instance UID or proven Unity prototype ID.
- A candidate anchor has `AttemptIndex = null`, and its native point must equal its anchor. A placement candidate must have an explicit nonnegative attempt index; this is a caller-supplied ledger identity, not proof of actual selection, terrain success or NPC creation. Anchor count is not attempt count or living population.
- The origin digest identifies source/map/sort/attempt/anchor provenance. The full descriptor digest additionally includes both native pairs. Changing a coordinate produces a new full identity; supplying the old expected identity rejects the change. Collection validation rejects duplicate origins and conflicting positions, including across same-numbered maps with different manifests. Distinct source anchors in the same cell or at identical XY remain legal. This API intentionally does not impose NEW spacing, unique-cell, nav-disk or whitelist rules.
- These are source/configuration identities, not runtime world ownership, spawn-generation identity, authenticated placement or wire object IDs. A downstream attempt ledger must separately enforce attempt sequencing, original PRNG/selection/terrain behavior, generation and world lifetime.
- All public descriptor/map properties are get-only. Collections own copies. Canonical digests use versioned, length-prefixed binary fields, strict UTF-8 and normalized digest case; file ordering cannot change a map identity. Invalid surrogate strings fail instead of causing replacement-character identity collisions.

## Original region/cell arithmetic and qualified domain

`SourceNativeGridCoordinates.From` uses signed integer division toward zero: region X = X/512, region Y = Y/1024; local = native minus region extent; cell = local/32; within-cell = local minus cell*32. The decomposition is exact for every int32 pair, including `int.MinValue` and `int.MaxValue`.

`SourceNativeSpawnValidation.Locate` follows the existing nonwrapping source subset in `server/GS/RegionGrid/Recovered_RegionGrid.cs` and `RegionTopology/Recovered_NativeRegionLocation.cs`: inclusive bounded rectangle, 100000-region NEW parser bound, signed16 region delta guard, checked row-major index, explicit unsafe cell status. No unsigned wrapping, floor division or clamping is substituted. For example (-1,-1) decomposes to region(0,0), cell(0,0), remainder(-1,-1); the original cell-index guard alone does not reject that remainder. (-32,0) has an unsafe negative cell. Describing these facts is not permission to use them for native terrain or activation.

## NEW display is explicitly separate

`NewSourceSpawnDisplayProjection` is immutable and explicitly named `NEW-*`. It supports a caller-declared affine policy or an explicitly unsupported policy. It contains both source GS and mobile map IDs, native and metric anchors, axis/scales and a separate complete policy digest. There is no default fallback for unsupported policies/maps and no method that writes a display-derived native coordinate into a descriptor.

The known diagnostic policy reuses the existing GS105/mobile8 chosen anchor pair: script(1594,3198) => native(51008,102336), portal115 metric(67.41000366210938,7.599999904632568), script-unit scales .32/-.16. It is **not** a proven original GS/mobile conversion. Arithmetic widens before subtracting opposite int32 extremes, and only final display fields become binary32.

`NewSourceSpawnDisplaySample` retains the exact original descriptor and reports DisplayOnly / UnsupportedPolicy / ForeignSourceMap / NonFiniteDisplay. Separate diagnostic fields report floor-classified native values and continuous native error, or an unrepresentable inverse. Even Exact roundtrip is only numerical information. No navigation, terrain, disk-clearance, path, placement or activation capability is implied. `Activatable` is always false; no world is accepted by the API.

## Verification

The small package-free .NET8 test links the exact three new shared files and existing read-only catalog/FileSource/PAK reader sources. It does not consume a generated business JSON as its source. Tests read the original raw files/package, pin the archive plus map-list/INI/WOR/DAT/npcs/replacement-table SHA256, preserve all 179 consumed source/file digests in the evidence manifest, rehash every DAT record and selected template row, and compare every descriptor point against the raw little-endian DAT bytes.

Final focused result: **PASS 2238 assertions, 0 warnings/errors**. This is not the root Shared/Host/Client full build, gameplay activation or original executable execution.

| Source key | Original anchors retained | Inside existing client polygon | Exact native roundtrip after binary32 |
|---|---:|---:|---:|
| 小白兔 | 29 | 29 | 9 |
| 小灰兔 | 44 | 43 | 13 |
| 小黑兔 | 4 | 4 | 0 |
| 无赖 | 31 | 25 | 10 |
| 小野猪 | 30 | 19 | 4 |
| Total | 138 | 120 | 36 |

All 138 original anchors remain unchanged in 82 source regions. INI Number totals 351 initialization attempts, not a promise of 351 living NPCs. Eighteen nav-outside points and 102 lossy roundtrips are diagnostic findings, not source defects to repair. Convex polygon containment reproduces only the existing point-containment geometry/epsilon .0001, not disk containment, reachable paths, native terrain or original scatter. Negative/extreme coverage tests all 484 combinations of 22 boundary values for exact decomposition and float-projection nonmutation.

Negative cases cover changed raw SHA; changed coordinate against old expected identity; duplicate/conflicting origins; map/manifest isolation; bad attempt/kind/offset/hash/key; invalid/empty/duplicate manifest files; immutable collection/input snapshots; explicit unsupported map projection; zero/NaN/infinite affine values; finite display with unrepresentable inverse; non-finite display overflow; unsafe cells, out-of-map and signed16 region-index cases. Same-cell, same-anchor different attempts and distinct source-anchor provenance remain supported without inventing native selection semantics.

Actual failed attempt retained: first standalone test build failed CS8801 because its top-level local helper `Sha` collided with the linked catalog reader's static import. Only the test helper was renamed `TestSha`. The second build/test passed2215; extra negative/configuration/identity tests then passed2238. No original catalog source was modified and no failure was relabeled as a pass.

### Run in an integrated source tree

Requires the catalog slice at `server/GS/SourceSpawnCatalog` and existing .NET8; no NuGet package additions.

```sh
DOTNET_CLI_HOME=/a/writable/home dotnet run \
  --project tests/SourceNativeSpawnDescriptor/SourceNativeSpawnDescriptor.csproj \
  -- /absolute/original/raw /absolute/original/maps_s.pak \
  /absolute/source/server-business/Online/CombatTestMap/Resources/quanzhou-west-navigation.json.gz \
  /a/writable/diagnostic-output.json
```

For isolated verification, build with `-p:GsSourceRoot=/absolute/baseline/server/GS -p:GsCatalogSourceRoot=/absolute/catalog-slice/server/GS/SourceSpawnCatalog -m:1 -nodeReuse:false`, then invoke the resulting test DLL with the four arguments. This avoids writing build output into the read-only baseline/catalog. Full integration builds and publication are separate from this standalone verification.
