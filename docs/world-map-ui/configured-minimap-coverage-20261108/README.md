# Extend the configured explorer's read-only minimap

Previously `ConfiguredWorldMinimapView` reused the legacy mobile resolver, which only knows maps25 and8. The configured explorer consequently hid its minimap on other maps even when the exact original local artwork and calibration already existed.

This subfeature gives the configured explorer its own bounded source-map projection. It reuses `OriginalWorldMapLocalMap` and the exact existing `worldmap/local/{sceneId}.png` path. It does not copy artwork, invent bounds or reuse another map's image. The current base has **29** materialized local maps; applying the separately published168/170 original-image resource commit expands this to **31** without another code change.

## Behavior

- The player gets the existing following crop and own-position dot on every admitted current map with a matching source calibration **and** successfully loaded original image.
- Source `MiniMapForm` scaling remains twice the authored `auto_map_setting` dimensions; physical PNG dimensions only determine sampling scale. The crop remains246×206.
- Missing calibration, missing/invalid image, nonfinite/out-of-bounds location or invalid observation continues to hide the minimap. A calibration entry alone does not make a map playable or provide a fallback image.
- Only the configured explorer changes. `MobileMinimapProjection` and its legacy mobile map/monster consumers are untouched.
- No new click, drag, wheel, movement, portal, target selection or wire callback. Existing actor/map/epoch ownership, visibility reset, bounded safe asset reading and texture retirement remain unchanged. The View change is exactly two resolver/projection references.

## Actual verification

- **6389 assertions passed** in a small C# project compiling the actual new projection, original calibration and unchanged legacy projection. Covers all173 calibrations, seven positions each, crop/marker bounds, coordinate reconstruction, rejected invalid/retired positions, invariant caption, exact25/8 legacy equivalence and all29 physically materialized source-image paths.
- **6393 assertions passed** using the exact same compiled projection with a separate asset fixture exported from resource commit `45225065f192f5f1582172d0c8e2053c1d3cccc8`. This verifies the31-image resource data is compatible; it is not a full merged Client or engine test.
- The actual changed Godot view and its six production dependencies compile through the real Godot4.6.3 SDK: **0 warnings, 0 errors**,2.74 seconds. No fake Ui, texture, font or asset-reader stub was used. The first fixture attempt omitted `SourceFonts.cs`; that dependency declaration was corrected and the original failed log is retained. No production workaround or guard change was used.
- Both build/test commands used the unchanged existing process-group guard,120-second timeout,2048MiB group/1536MiB process RSS and its original managed heap limit. Projection run:3.01s, sampled group peak310348KiB. Component build:3.01s, sampled group peak350228KiB. Neither hit a guard limit.
- Original25/8 `minimap` PNGs were byte-compared with their `worldmap/local` counterparts and are identical: SHA256 `8450c9d8badc586abca5cf5994d91f98ba957c8e9d71ca8228b30894003e477e` and `5bb8a9c113bdf39a1cf4da91194b9b06aa936e193aa2c2cb6d0d56a46a46e780`, respectively.

No full Client build, Godot engine run, actual HUD screenshot, Windows/GPU acceptance, Host, navigation, packet or save mutation is claimed. The component build is a compile check, not native execution. Existing engine lock/resource restrictions remain in force. This does not retry the separate blocked exact-ID-search build.

## Reproduce

From the repository root with the supported .NET/Godot SDK:

    dotnet run --project tests/ConfiguredMinimapCoverage/ConfiguredMinimapCoverage.csproj --disable-build-servers -v:minimal -- .
    dotnet build tests/ConfiguredMinimapCoverage/ViewCompile/ViewCompile.csproj -m:1 /p:BuildInParallel=false /p:UseSharedCompilation=false -v:minimal

The companion `.csproj` includes only the real production View, new projection, source calibration, Ui, SourceIcons, SourceFonts and AssetFile. It does not alter normal Client build inputs.

## Integration

Independent branch based on b40e2c87871573553ad2340f415fc12a3b67d7a2. It changes `ConfiguredWorldMinimapView.cs` and adds `ConfiguredWorldMinimapProjection.cs`; no big-map, portal-feedback, route-itinerary, search or zoom files overlap. It works with the existing29 images; the separate168/170 resource branch is optional for the extra two maps and was data-compatibility tested as noted above.
