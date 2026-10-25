# MapLoader preparation-before-retirement (NEW policy)

## Observed call boundaries

`client/World/MapLoader.cs:LoadMap` previously called `UnloadMap` before parsing the map and validating the three sidecars. It also assigned identity/statistics before validation. A caller reusing a populated loader could therefore lose its current loader-owned map on an identity/CPU parsing failure.

This is not a claim that the admitted mobile carrier transition lacks ownership protection. `AdventureView.MobileBootstrap.cs:ApplyMobileBootstrap` calls `Clear(false)` when a newly committed server map projection changes scope; `LoadMobileGeometry` verifies assets, builds an invisible candidate, checks cancellation/binding ownership before publishing, and releases failed candidates in `finally`. Retaining an interactive obsolete scope would be unsafe and is NOT introduced. `Main.cs:LoadPendingMapAsync` deliberately retires actors/resources before its engine-frame boundary and closes the current connection on owned failure; that caller policy is unchanged.

## Small change

Prepare map identity/statistics, all three decoded sidecar documents, their identity contract, ground sampler, native navigation, spawn/bounds and navigation arrays into locals. Only after these operations succeed does this loader call `UnloadMap` and assign prepared values. The same parsed documents are consumed afterward; no extra file reads or duplicate parsing were added. CPU snapshots briefly coexist with the loader's old CPU data; new textures/meshes are still allocated only after retirement.

The texture/render construction and every other method are byte-identical to the previous implementation. This is NOT whole-load transactionality: PNG decode/upload, material/mesh construction and later errors can still occur after retirement. Caller candidate cleanup remains required. Nor does this patch undo caller-level retirement that happened before `LoadMap` was invoked.

Default valid 25/8 behavior, admission, portal rules, cancellation ownership, resource release ordering, existing limits and identity authenticity checks are unchanged. Map9 remains offline. OriginalGsPairingRecovered=false; no original GS pairing or original client recovery claim. No save edits, deployment, scene/story admission or runtime acceptance.

## Verification

Run from repository root: `python tools/map-loader-preparation-integrity/check.py`.
This is a static source-order guard, not an engine state test. It checks no loader field assignment before the commit boundary, CPU validation before retirement, exactly three sidecar byte reads and reuse of the rendering document. A synthetic early field write is detected.

The complete real Godot client project was rebuilt using its existing SDK/project references and current source tree, without stubs, manual class extraction, old diagnostic assembly references or downloading assets. Command:

```
dotnet build client/Jianxia2.Client.csproj --no-restore -m:1 -nr:false -p:BuildInParallel=false --nologo
```

See `map-loader-preparation-build.log` and `map-loader-preparation-check.json`. No Godot engine/GPU/gameplay test was performed, so preservation of a live populated Node on failure is supported by source-order inspection and actual compilation, not claimed as an executed engine scenario.
