# Source actor ground sampling

Source pin: `10997606fbcb870f23762487239e6a5fa9f7db72`. Source files remain read-only.

## Evidence and scope

- `Assets/Scripts/Assembly-CSharp/Character/Locatable.cs:125–142`: `GetNetPosition4Ground` casts downward from network position plus `(0,1,0)`, with maximum distance 10 and `SceneProxyManager.GetGroundLayerMask()`. A hit returns the hit point plus `(0,.29,0)`; a miss returns the network position unchanged. The source comment attributes compensation to the 60-degree model projection and original pivot.
- `Character/LocatableController.cs:514–515`: `AmendQuat = Quaternion.Euler(60,0,0)`. `Character/HeroController.cs:202` uses `GetNetPosition4Ground` on entry.
- `Map/SceneProxyManager.cs:260–263`: GroundMask includes Default (0), RefractLayer (21), and RoadLayer (28), as mapped by `ProjectSettings/TagManager.asset`.
- `ProjectSettings/DynamicsManager.asset:15–16`: ray queries exclude backfaces and include triggers. No script assignment overriding those two query settings was found.
- `Character/MoveableController.cs:147–169` is a distinct initial placement path, from Y+2.5 with unbounded downward distance. `Character/MovementComponent.cs:510–517` is another local movement path, from returnPos+.1, unbounded, using WalkableLayersMask (Default and RoadLayer, `Boot/AppGame.cs:314`). They are recorded, not silently mixed into this snapshot adapter. `PlayerController.cs:2548–2593` also overrides SetPosition for swimming. This slice matches the explicit Locatable network presentation contract, not the complete Unity CharacterController/water simulation.

There are 20,441 active, enabled source GroundMask colliders across the 29 supported scenes: 20,394 BoxColliders, 29 non-convex road MeshColliders, and 18 convex trigger MeshColliders. Other source colliders are inactive; no unsupported collider type or sheared active box was found. All active boxes and convex triggers are on Default; roads are on RoadLayer. It would be wrong to discard all triggers merely because they are not roads.

10001 source road is MeshCollider file ID 10164, scene line 2434, attached to GameObject 96 (`road`, layer 28), transform 5013. Its world vertices are Y=0. 10134 source road is MeshCollider 9671 (scene line 554), GameObject 81, transform 4771 beneath transform 4714; its world vertices are Y=1. The 10134 source tilemap and lower-layer ground sprite vertices are also Y=1 in the exact rendering export. Its height is not an authoring-only collider offset. The other 28 roads are Y=0.

## Implementation

`tools/convert_source_ground.py` exports deterministic `ground.json.gz` per scene with source scene SHA-256, original world transform, collider layer and trigger state, original mesh vertices/indices, and original box center/size. Box query planes derive from its transformed orthogonal axes. Convex mesh planes are the convex hull of original transformed vertices; original mesh data is retained alongside them. Export rejects unknown eligible shapes, degenerate/sheared boxes, excessive convex point counts, or unexpected project query policy. No map art or model resources are copied or imported.

`client/World/SourceGroundSampler.cs` is an engine-independent, presentation-only downward ray sampler:

- Origin `(networkX, networkY+1, networkZ)`, maximum distance 10, nearest downward/therefore highest eligible hit
- Original triangle winding rejects backfaces; convex/box half-space intersection includes source triggers and ignores a convex collider containing the ray origin
- A geometric surface exactly at ray origin can produce distance zero, which permits the source Y=1 plane from network Y=0 without an invented map-specific bias
- 8-unit query grid; 50,000-shape, 100,000-surface and 2,000,000-grid-entry bounds; finite source coordinates within 100,000 units
- Miss preserves the entire input position; a hit applies the source +.29 once; no ground-height result feeds server walkability, paths or network coordinates

`MapLoader.TrySampleActorGround(Vec3,out float sourceY)` returns the raw collider Y. `MapLoader.RenderActorPosition(Vec3)` returns `(X, hitY+.29, -Z)` on a hit or `(X, networkY, -Z)` on a miss. Only player/monster/NPC presentation callers should use the latter. General effect, loot and protocol coordinate conversion remain separate. Map load requires the source ground payload, and UnloadMap clears the sampler.

The original flat native-navigation collider remains a pointer/navigation surface only. It is deliberately not used for sampling ground height. This does not reintroduce road-mesh navigation fallback.

## Verification

- Pure .NET production sampler: 133 assertions, all 29 maps, all 20,441 shapes, 31,805 indexed surfaces
- All native camps hit their source roads: 28 ground Y=0 / actor Y=.29, and 10134 ground Y=1 / actor Y=1.29
- Synthetic cases: slope interpolation, rotated OBB, nearest overlapping hit, trigger inclusion, origin-inside exclusion, reversed winding, finite 10-unit endpoint, miss preservation, nonfinite rejection, and malformed triangle indices
- Python cross-check: all 29 payload hashes, source-scene hashes, source collider IDs and shape parameters against independent pre-existing source map records; original mesh vertices/indices; convex half-space containment; exact Y=1 tile geometry; deterministic gzip headers
- Godot 4.6.3 .NET small isolated headless project: 12 assertions through actual MapLoader loading of 10001 then 10134, with unload and frame release between them; source height, feet compensation, pure X/Z reflection, miss behavior, unchanged native walkability, and unload state reset
- Isolated Godot build: zero warnings/errors. This probe loads original PNG bytes only after tiny script import; no global resource import

`source-ground-manifest.json` records each exact compressed and decoded hash/size. Total: 2,033,561 compressed bytes, 15,275,551 decoded bytes. `probe-results/source-ground-algorithm.json` and `source-ground-probe.json` preserve measured results and input hashes.

## Explicit limits

The tests above are geometry/resource/API tests, not visual pixels or a Unity-vs-Godot engine replay. CPU triangle/ray tolerance is 1e-7; convex hull plane classification uses 1e-6. PhysX cooked convex hull tolerances are not reverse-engineered bit-for-bit. Export retains the original point clouds and triangles so that evidence remains available. Static source scene colliders are supported; dynamic collider motion and runtime water/CharacterController behavior are outside this narrow adapter. A separate real desktop run still needs to verify character feet and occlusion during integrated network map switches.
