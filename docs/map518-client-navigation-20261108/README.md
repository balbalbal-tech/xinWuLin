# 518 existing-client navigation sidecar, not admitted

Depends on3f2401893 and the source-recovery/connectivity chain. This increment produces the navigation.json.gz format consumed by the current MapLoader and exercises the real shared NavigationMesh implementation in a small isolated component. It does not build or launch the full Client/Host, install map assets, or change runtime admission.

## Coordinate and identity contract

The sidecar wraps the exact recovered source navigation in schemaVersion1/navigation. Vertices remain original Unity X/Z,301 source polygons retain their original3–6 vertices, and332 explicit source portals remain intact. It must not substitute the1122-triangle Godot proof resource into this parser: that resource served a different engine contract.

Spawn X/Z is the verified original teleport_point759→map518. Original Y, orientation and radius are retained in spawnProvenance; they are not invented movement permissions. The native source scene identity is Assets/AssetUse/Scene/10518_tianlao.unity, and source.commit remains the actual jx2Res revision80d85636b0cd82bd5f334a2a6a360f507f4abdb7. It is not relabeled as a different Unity repository revision just to pass an identity check.

The gzip is deterministic and its manifest records both compressed bytes and decoded payload hashes. MapLoader's original negotiation uses decoded navigation identity; downstream packaging must reconcile the same exact bytes and resource provenance.

## Required remaining bundle contract

- map.json: schemaVersion1, resource id10518/name10518_tianlao, actual source commit, original camera values, source renderer statistics and verified texture paths. Do not use the native world mapID518 as the scene-resource ID.
- ground.json.gz: original active collider geometry, transforms, layer and trigger flags, plus verified source query policy. Recover the actual BoxCollider/MeshCollider; do not substitute flattened navigation triangles for original ground sampling.
- rendering.json.gz: original full world-space meshes, UVs, material mappings, renderer order and animation handling in the current AddSourceRenderers contract. The previous static glTF alone does not satisfy original animation/render closure.
- navigation.json.gz: this isolated candidate, with verified original entrance and native source topology.
- NewMapBundleIdentityContract requires map/source scene and commit identities to agree across all four files. NewConfiguredWorldNavigationPolicy independently requires explicit runtime admission. Neither check is bypassed here.

## Test scope and source fidelity

The component compiles the repository's actual shared/NavigationMesh.cs, not a mock parser or replacement pathfinder. Its only type extraction is the verbatim Vec3 declaration from shared/Protocol.cs, with the slice hash recorded; this avoids compiling the unrelated entire protocol/Client graph. No parser behavior is patched for518.

From original entrance759 it checks paths to all301 original polygon centers, every returned segment with the real ContainsSegment, exact final targets, outside-map and nonfinite rejection. Synthetic target centers are QA coverage only, never candidate entry points.

## Reproduction

Run prepare.py in tests/Map518ClientNavigation, then build that component project with the pinned SDK in a coordinated short window under the unchanged guard. Run its DLL with resources/navigation.json.gz as the argument. The component has no external package sources. Treat its pass as a bounded parser/pathfinding integration result, not a full Client acceptance test.

## Actual validation

Release component build passed with0warnings/0errors. Real NavigationMesh loaded301 polygons and accepted the original759 entry. All301 target routes and1112 returned segments passed,2020 assertions total, including invalid/outside requests. Original guard60s/2048MiB group/1024MiB process:exit0,4.01seconds,317040KiB group/164484KiB single sampled peak. Four other routes yielded the window; no full Client/Host or engine was started. navigation.json.gz is12204bytes, decoded payload76018bytes. PASS.json and guard/log receipts are actual output.
