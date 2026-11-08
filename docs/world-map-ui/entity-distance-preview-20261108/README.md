# Read-only distance when locating a configuration point

After a successful right-click or explicit read-only point-picker selection, the map's existing preview notice now includes the current map's straight-line coordinate distance from the presented player position to the selected static configuration point.

Example wording: “本次定位时直线参考 ≈5.0坐标单位（本机呈现位置 → 静态配置点；非寻路距离或到达判定）。”

This NEW display is a **snapshot at the explicit locate action**, not a continuously updated live range. It is not labelled metres because the reconstruction has not established that unit equivalence. Zero does not confirm arrival. Obstacles, walkability, path distance, interaction range and server admission are not inferred from this number.

## Gates and behavior retained

- Both existing locate paths call the same formatter only after `LocateEntityPoint` succeeds, so current view/row generation, allowed map, exact catalog row identity and available calibrated image checks are retained.
- Distance additionally requires the selected point, projection and current player to belong to the same map. Both positions must be finite and within valid original calibration bounds.
- Remote-map points, unknown player location or invalid/out-of-bounds values keep the existing static point notice without a distance. No misleading comparison of coordinates from different maps is made.
- The original point coordinates, static-not-live disclaimer and read-only highlight remain. No click/walk/attack/portal callback, selection permission, runtime source or save changes.
- A stable Euclidean norm avoids unnecessary square overflow. Unrepresentable distances fail closed instead of displaying infinity.

## Actual checks

- **554 C# assertions passed** against real production math/catalog/calibration sources, including all173 calibrated maps, corner/midpoint distances, map mismatch, missing data, out-of-bounds/nonfinite/degenerate bounds, zero distance and extreme numeric behavior.
- The actual big-map View, all its partials and their real production UI/resource dependencies compile with the real Godot4.6.3 SDK: **0 warnings, 0 errors**,3.45seconds. No stub view, source-prefab, font, asset-reader or feedback implementation was used. An initial fixture dependency declaration omitted `SourcePrefabView`; the real dependency closure was added, with the original failure log retained. No runtime/product workaround was introduced.
- The unchanged existing guard used120seconds,2048MiB group/1536MiB process RSS and its original GC heap limit. Pure test elapsed3.26seconds, sampled group peak340460KiB; successful component build elapsed3.76seconds, group peak403216KiB. No guard limit termination.
- No full Client, Godot engine run, native mouse/window behavior or pixel-layout acceptance, Host, movement, network or save mutation was run or claimed. Component compilation does not replace those later checks and does not retry the separate blocked exact-ID-search build.

Reproduce from repository root:

    dotnet run --project tests/WorldMapEntityDistance/WorldMapEntityDistance.csproj --disable-build-servers -v:minimal
    dotnet build tests/WorldMapEntityDistance/ViewCompile/ViewCompile.csproj -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false -v:minimal

## Integration

Independent base `b40e2c87871573553ad2340f415fc12a3b67d7a2`. Adds `WorldMapEntityDistance.cs` and the new `ConfiguredWorldMapView.EntityPreview.cs` partial. The existing View changes are only the two successful point-preview text expressions, outside the published zoom, portal-row/status and search-input tooltip sections. It does not include or depend on any previous map candidate. Later actual integrations still need selected scoped tests rerun; no main merge was performed.
