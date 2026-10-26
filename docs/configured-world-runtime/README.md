# NEW configured-world runtime catalog and travel

This is the shared/server substrate consumed by the separate `new-configured-world-v1`
entry, not a change to the original GS authority or the old map25/8 profiles.
The user authorized retained client worlddb rows as **temporary NEW world-authoring data**.
No name-based GS association is added, and no old save is imported or migrated.

## Identity and admission

- Client map IDs and resource basenames are retained from the existing client resource-chain
  configuration. Runtime business IDs are **NEW `1_000_000 + ClientMapId`**, never GS IDs.
- The configuration has 189 distinct logical maps, 189 scene IDs and 189 resource basenames.
  There is no same-scene alias that silently expands current conversion coverage.
- 29 maps have exact existing native-navigation snapshots. The catalog checks their SHA256,
  Unity scene/commit, bounded native polygon topology and walkable entry. It never fabricates
  terrain, navigation or an original GS coordinate projection.
- `WithPlayableRestriction` intersects this set with the entry lane's actual local map,
  ground, rendering and texture closure. `NativeNavigationAvailable` alone is **not** a claim
  that renderer assets are complete. Restricted IDs cannot be re-added, queried or travelled to.
- 150 configured expected scene paths do not occur in the pinned complete
  `Assets/AssetUse/Scene` inventory; this is a scoped path/tree result, not proof that no
  equivalent assets exist anywhere. Ten scene entries are present but their conversion
  reports missing source references. Detailed evidence is in `coverage.json`.

## Explicit temporary differences

1. Fresh entry is the vertex-average center of the largest existing native convex polygon,
   validated on the real navigation. It is **not** an original arrival point.
2. The independent world is one local ordinary map namespace; original dungeon/instance
   lifecycle is not recovered. Retained portal rows whose source/target map type is not 1
   remain visible unavailable diagnostics rather than being misrouted.
3. A supplemental **四海传送使** at each admitted map's entry offers every other admitted
   destination. Guide ID is `0xE0000000 + ClientMapId`; route key is `NEW-guide:S:T`.
   This NEW explicit network supplies connectivity without guessing missing original links.
4. Travel requires a registered route, current map epoch/revision, source contact within two
   units and a navigable contact segment. The target must be an admitted, walkable configured
   arrival. There is no client-provided target coordinate or direct world-map teleport.
5. Travel proposals are immutable, service-owned and revalidated before the host's atomic
   whole-character save. The travel layer does not own or rewrite inventory/resources.
   Actual whole-state preservation and durable failure handling belong to the entry store.
6. Guide travel is click-only, never arrival-triggered, so arrival at a guide cannot bounce
   the player back immediately. Model/effect presentation and the menu are separate consumers.

## APIs

`NewConfiguredWorldCatalog.Load(absoluteConfig, absoluteClientMapsDirectory)` loads the
snapshot. `Compile(bytes, readNavigation)` supports a verified local cache without copying
large bundles. Consumers use `Find`, `RequirePlayable`, `Entry`, `Contains`,
`ContainsSegment`, `FindPath`, `Maps`, `PlayableMaps` and `IdentitySha256`.

`NewConfiguredWorldTravel(catalog, portals, includeNewWorldGuides: true)` retains every
configured portal, including unavailable diagnostics. `ForMap` supplies presentation.
`Prepare(current, key, expectedEpoch, expectedRevision)` creates a destination proposal;
`ValidateCommit(current, proposal)` fences a subsequent atomic save. Departure increments
both map epoch and revision, rejecting stale callbacks/replayed proposals.

The normal host/controller/launcher entry, population, portal visuals and world-map UI are
separate integration lanes. Passing these pure checks does not claim a completed GUI run,
network play session or all-189-map resource closure.

## Verification

`check.json`: 238 checks pass with the actual 29 cached navigation snapshots. Coverage includes
all entries, navigation queries, all 812 NEW guide routes, exact runtime ID namespace,
stale/forged/replayed travel, input pins, path traversal, invalid arrival, duplicate routes,
nonfinite input, restrictions and the retained 295 portal rows. Before renderer restriction,
37 retained direct portals pass both source/arrival navigation; 39 fail destination,
195 fail source, 4 have no target, and 20 retain unsupported source instance type 16.

`build_catalog.py` reproduces `config/configured-world/maps.v1.json` byte-for-byte from the
existing resource-chain/readiness configs and the actual compressed navigation files.
It rechecks each readiness navigation hash before deriving the NEW entry.

No GS/Lua execution, old-save access, shared-source edit, user-PC action, deployment or Git
publication occurred in this lane.
