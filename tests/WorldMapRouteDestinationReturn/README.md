# NEW read-only route destination round trip

After viewing a cross-map route's first entry on the current map, return to the destination and its entity query, kind and page. This closes the existing read-only browse flow; it does not add routes, movement, teleportation, NPC requests or permissions.

The capture occurs before Select(source) resets the detail state. A changed input draft uses page zero; an unchanged query keeps its page. BuildDetail re-evaluates the same immutable catalog and clamps the restored page. This is not a persistent bookmark: rebuilding or leaving that first-entry view retires its callback. Catalog, owner, current map, view generation, content and button lifetime/visibility are checked. A consumed return cannot replay. Zoom and point selection are not restored.

Source base: RouteFirstPreview blob 0368169faef2d88cb9903781ac8cfc69e8a7b3cc at 4116f1f4. No ConfiguredWorldMapView.cs or portal-return-focus candidate is included.

Validation on 2026-11-14: nine controlled checks passed using the actual new helper with explicit Godot and owner doubles; a separate compilation against official Godot 4.6.3 passed using the explicit Facade.cs owner contract. Compile/run/API compile exit 0, all process leaders reaped, process groups empty, 1.460 seconds, no timeout. Source wiring checks passed. The API compiler emitted CS2002 because the generated response file listed the same Facade.cs twice; no errors. This warning is retained and the run is not described as warning-free. The API DLL was not executed. The modified RouteFirstPreview method was source-checked, not compiled as part of a complete View/Client build. Native layout/keyboard and gameplay/server validation remain unperformed.

Reference boundary: original jianxia2 AutoWay.cs at 10997606fbcb870f23762487239e6a5fa9f7db72 (blob aff9e0b902a0d051a4d986316bc59d7369124f65) performs Unity NavMesh path calculation, path movement and network start/sync. It does not establish this read-only UI round-trip behavior or cross-map route equivalence. This feature is NEW convenience, not restoration of that movement implementation.
