# Map subfeature integration inventory, 2026-11-08

This is a static inventory of published commits and touched production areas, not a merge result or aggregate validation. No main merge or deployment is performed by this document. Base: `b40e2c87871573553ad2340f415fc12a3b67d7a2`.

## Explicit dependency chains

1. Original-image resources: `da0e569b517c0f80ca94e16f37f30f162d120e58` (source audit/tooling) → `45225065f192f5f1582172d0c8e2053c1d3cccc8` (exact original images168/170, provenance/missing-report update and adjusted audit tests). Apply in this order. The later asset report supersedes the earlier audit's resource-count snapshot.
2. Configured minimap: `39c1cc811bf759a58672c19814bb6d1ad32a256a` (source-calibrated29-map coverage) → branch `cloud/configured-minimap-facing-20261108` (this feature: actual rendered-heading indicator). Coverage works without the image chain; the exact31-image resource fixture from45225065f was separately tested against the coverage projection.

## Independent base-derived commits

- `f700741770c31ad50daf69dca58c3cbd5406816a`: explicit zoom preserves viewport center; `ConfiguredWorldMapView.cs` zoom rebuild section and `WorldMapLocalZoom.cs`.
- `8c605924d73fe63a1b0521ecf6ed8e0f14d4baa2`: bounded later portal itinerary; only `WorldMapCatalog.DescribePortalRoute` production body.
- `1c83f7ec7903c775f8dde4896f3d2f0acef96b4f`: unknown portal evidence distinguished from a verified block; `NewConfiguredPortalFeedback.cs` plus existing portal row/tooltip binding in `ConfiguredWorldMapView.cs`.

The two big-map View edits above are in separate sections; the minimap chain uses a separate View and its Main minimap partial. This file/section separation is not a guarantee of conflict-free cherry-picks or combined behavior. After selecting a set, inspect actual integration changes and rerun the affected scoped tests. Engine/UI and full aggregate acceptance remain separate gates with their existing resource constraints.

## Explicitly excluded

The local `cloud/map-exact-id-search-20261108` candidate has passing focused search/admission tests but its full Client build failed with a recorded Roslyn allocation failure. It has not been published or included in these chains. Its `WorldMapCatalog` search edits are separate from itinerary text, while its input-tooltip edits are near the portal View section; do not silently include it or treat other scoped test passes as resolving its build failure.
