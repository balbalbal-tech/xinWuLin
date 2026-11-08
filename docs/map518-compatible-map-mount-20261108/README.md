# Optional source contract: existing map67 positive Main mount

Based on 53e4e042bd5524c13c1e4acb45ece3a2ee138038; no production changes. The isolated configuration retains the original rows67 and518, without modifying either availability or entry. Map67 uses source resource10067_yurongfeng. Map518 remains disabled.

The fixture reuses the exact255-file source closure (all47 Main partials), actual ClientInputs parsing and navigation identity capture, actual Main.Mount, MapLoader, original hero model and world-map catalog UI state. It supplies test position/empty entity roster; no server/authentication, gameplay or population entity admission is claimed. The actual source population catalog is still loaded for the read-only world-map metadata.

A test-only derived Main enters the real scene tree, overriding only launch _Ready and session _ExitTree callbacks; actual Main source and private Mount remain unchanged. Per-frame/input processing is disabled by ordinary Godot setters. This preserves real in-tree owner checks without starting Connect. After successful Mount the mounted subtree remains in the actual engine for two frames and is retired. This is a positive resource/identity/mount component, not a complete launcher or visual acceptance. No display server is used. No map518 opening, resource substitution or enlarged snapping is involved.

Read-only resource sizing selected an already-admitted smaller map: 184 original resource files,35,702,815 bytes, including171 map textures with113,935,460 RGBA bytes,683 source batches,1990 source sprites and1821 source tile cells. Every map texture is checked against its original map manifest hash. All copied assets are hashed; binaries remain local, not duplicated in Git.

Preparation uses the previous test's source closure and fresh-stage enforcement. The existing 60-second/2048 MiB aggregate/1024 MiB process guard and original runtime.lock remain mandatory, with coordinated exclusive execution. At preparation time this is not yet a passing test.

Initial runtime evidence: compilation passed, but keeping Main outside the tree (as in prior negative checks) was invalid for a positive mount. Real Presentation rejected configured_presentation_owner and ActorView reported out-of-tree global-transform errors. The attempt ended in10.29 seconds, no guard trigger. The fixture was corrected to supply the actual in-tree ownership required by production; no production assertion was removed. The next result is still pending.

Reproduction: run tests/Map518CompatibleMount/prepare.py with --stage pointing to a fresh cloud workspace directory and --source pointing to the verified complete source/asset checkout. Then, after acquiring the existing exclusive window and original runtime.lock, invoke tests/Map518ClientMountAdmission/run.sh with that stage under the unchanged guard. The generated project name remains Map518ClientMountAdmission because it reuses the same source-closure harness; the final PASS marker identifies this distinct map67 positive test.

The in-tree attempt compiled with zero errors/warnings and loaded actual resource10067:2141 draw batches,171 textures,682 native polygons. It exposed a real Main catalog bug: BuildWorldMapCatalog admitted population portals based only on target membership and inserted all population NPC rows, even for a valid smaller configuration. WorldMapCatalog correctly rejected world_map_portals. This was not a guard stop (10.29 seconds).

Production fix is restricted to three membership filters in BuildWorldMapCatalog: retained portal source and destination must both be configured; live portal metadata follows the same scope; NPC metadata must belong to a configured map. WorldMapCatalog validation remains unchanged. Admission, source coordinates, original population and availability are not altered. The test additionally constructs the complete189-map catalog and verifies all30177 source entity rows and original in-scope portal count are retained. This shared Main.cs edit must be reconciled with other unmerged startup changes.

## Final verification

The scoped production fix and fixture passed21 checks in real headless Godot. Build:0 warnings,0 errors; engine log:0 errors/warnings. Actual Main completed map67 mounting, real world-map/status update, in-tree actor/camera/resource ownership and subtree retirement. Original full189-map catalog retained all30177 entity rows and its portal count. The original guard finished in10.54 seconds, peak aggregate801248 KiB / process637132 KiB, no trigger.

This is a successful focused positive mount, not complete Main startup, authenticated TCP, populated NPC world, movement or screenshot acceptance. Map518 remains disabled. No binary assets or account/save data are published; adjacent hashes identify the existing original local resources.
