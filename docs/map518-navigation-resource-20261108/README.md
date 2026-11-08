# Tianlao 518 native navigation resource

This increment depends on `006e9c107bfa02c07536d410dd20425c3eb289a9` and the existing pinned source-recovery chain. It adds an isolated NavigationMesh resource, not a runtime map installation or admission change.

## Conversion

The exporter verifies the original scene/shader bundle pins using the existing recovery adapter, resolves NavMeshData, and parses all 50 VAND16 tiles with the existing bounded decoder. Unlike the earlier 2D navigation JSON, this resource preserves each native vertex's Y height directly from the tile bytes. Unity (x,y,z) becomes Godot (x,y,-z), matching the verified static scene. Polygon order is reversed to preserve the source-facing normal across the reflection. All 301 source polygons and the source agent settings are retained. Per-polygon flags/areas and explicit source portal links are preserved in the receipt only; they are not silently interpreted as Godot navigation layers or path costs.

The JSON receipt preserves source identity, raw-object hash scope, exact transformed vertices and indices, agent settings and the resource SHA256. It explicitly has a null entryPoint. Neither an interior test point nor a mesh centroid is used as an invented spawn.

## Scope limits

Loading a NavigationMesh and assigning it to an isolated NavigationRegion3D is not a successful client login, admission, pathfinding, collision or playability test. Cross-tile connectivity, visual alignment, movement integration, authoritative server restrictions and verified original entry coordinates remain separate work. No full Client rebuild, source animation implementation, runtime assets change or main merge is included.

## Validation

- Two Python regressions passed: independent raw VAND vertex decode (all 660 heights and reflected coordinates), complete polygon order, metadata/portal preservation, original source identity and resource digest.
- First Godot probe loaded the resource but its direct Array equality failed on all polygons. JSON numbers are floating point, whereas NavigationMesh uses integer arrays. That failed receipt is retained. The corrected test checks lengths and each index's exact numeric value without rounding or tolerance, with negative controls for fractional and changed indices; no source/resource data was changed to obtain a pass.
- Corrected Godot 4.6.3 probe passed with zero errors. See PASS.json for the actual check count. It checks all transformed vertices, all polygon sizes and indices, radius/height and region assignment. Pathfinding remains explicitly unverified.
- Original guard, 60 seconds / 2048 MiB group / 1024 MiB process, original restored runtime.lock, four-route coordination. Export/tests: 2.76 seconds, group peak115920 KiB. Corrected engine probe: 0.5 seconds, exit0; sampled596 KiB is a short-process sampling artifact, not a reliable memory-peak claim. No guard trigger.
- Uses process-local workspace XDG directories. Full logs remain in the owned map518-navigation-stage-20261108; no runtime installation or entry coordinate was generated.

Reproduce conversion with the pinned Python dependencies: `python3 tools/map518-source-recovery/export_navigation_resource.py --out tests/Map518NavigationResource/resources`, then run its unittest directory. For the engine probe, copy those resources, probe.gd and the existing Map518EngineResources/engine/project.godot into a fresh isolated stage; set workspace XDG directories and use the verified lock/original guard to run Godot `--headless --path <stage> --script res://probe.gd`. Do not run concurrently with other engine/Host work.
