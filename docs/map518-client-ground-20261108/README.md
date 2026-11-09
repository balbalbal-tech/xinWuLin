# Tianlao 518 source-ground sidecar

This isolated resource follows the existing MapLoader ground schema. It depends
on map518-client-navigation commit 5bc9347e3 and its recovered source chain.
It does not change map admission, install a runtime map bundle, or open Tianlao.

The pinned Android scene has one enabled, active, non-convex MeshCollider on
layer 28 (`road`), and one enabled BoxCollider on an inactive GameObject
(`world`, layer 0). The exporter preserves source transform, vertices, triangle
winding, layer and trigger state; the inactive box is recorded and excluded.
Navigation geometry is never substituted for ground. Unsupported eligible
colliders, unexpected cooking/submesh/index formats, changed source bundles,
and changed source physics policy fail closed.

Physics query settings are separately witnessed by the exact file
`ProjectSettings/DynamicsManager.asset` from balbalbal-tech/jianxia2 revision
10997606fbcb870f23762487239e6a5fa9f7db72. That source project specifies trigger
hits enabled and backface hits disabled. This is not evidence that an Android
bundle embeds that project's global PhysicsManager. Both provenance revisions
remain distinct in the manifest; no commit identity has been relabeled.

The tiny test project compiles the actual client/World/SourceGroundSampler.cs,
with the existing verbatim Vec3 source slice, without building the Client or
Host. It checks original upward triangle centroids and heights, original
teleport 759, excluded inactive geometry, outside points, layer masks and
backface behavior. Navigation-center hit counts are diagnostics, not a relaxed
walkability or activation criterion. No Unity/PhysX runtime equivalence is
claimed for mesh cooking, and no complete scene or visual test is claimed.

Reproduce in the configured cloud environment with run.sh under the original
shared runtime lock and run_bounded.py, timeout 60 seconds, group 2048 MiB,
process 1024 MiB, after exclusive-window coordination and a 2 GiB disk reserve.
Rendering and map.json remain separate follow-up work.

## Verified result

Actual component build: 0 warnings, 0 errors. 275 checks passed: all 133 upward
source triangle centroids hit at their original height, and original teleport
759 hits source Y=0 (not the navigation bake height ~0.0094113). All 301 original
navigation polygon centers also produced ground hits. The original guard ran
4.26 seconds, group peak 313888 KiB, process peak 163108 KiB, no protection event.
This sampled coverage is not a proof of every point or every future runtime ray.

The sidecar contains only 135 source vertices and 399 indices. Source geometry
has zero Y throughout; it was not flattened by this converter. Bounds and both
compressed/decoded hashes are recorded in resources/manifest.json. The global
physics settings pin remains an explicit separate-source limitation.
