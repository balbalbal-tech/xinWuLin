# GS100 explicit NEW affine candidate

This is a static research candidate, not a production map activation. It preserves all 38 original region native points. X maps to Unity X; source Y maps to Unity Z with negative scale. Native anchor (51424,95040) is exactly script anchor (1607,2970) multiplied by32. Subtraction occurs in native units and divides32 once; double equation casts to float32 like SourceFixedAdmission.Require. Metric anchor precision is copied without rounding from MobileMapDefinition.

All38 point tests passed nav polygon containment, nav bounds and downward ground query. Drugstore: native46080,93959 -> float XZ72.11599731445312,57.805599212646484; polygon965, ground shape11961, Y0. No point was moved or snapped. SourceGroundSampler semantics were ported for this model (upward mesh winding, convex plane interval, inside-collider exclusion, triggers enabled, no backfaces), with networkY0 originY1 length10. This is not C# execution or game acceptance.

REFERENCES hashes identify bytes actually read. Provenance JSON explicitly describes the old NEW affine design; it is not proof of an original cross-version foreign key. Nav/ground files exist locally; no new large download was required. At the original model baseline, repo pin verification and full source inventory were still pending. The corrected independent review below verifies the remote geometry blobs. Generic explicit source/nav/projection pin support is now independently reviewed and being published; this report does not itself enable it. GS100 package-derived inventory is a separate actual-byte reconstruction candidate requiring independent review and production Load revalidation, not a copied GS105 identity.

Only one visual template currently has a proposed independently verified NEW selection. 38 geometric points passing does not imply 38 visual mappings, behaviors, ready entries, or live entities. Missing mapping/policy/resource/source validation still blocks allocation. The candidate JSON is not silently inserted into a runtime binding and unknown metadata remains unchanged pending reviewed integration.

## Corrected v2 scope

Supersedes original8dbb model: navigation now uses GetSingle(float32) vertices, convex half-plane physical epsilon0.0001 and the production query-grid candidate rule. Ground now includes production AABB screening before triangle/plane intersection. Independent publisher review found the same38 admitted point/polygon lists and ground heights; this corrected run also finds38/38. The original model remains byte-identical for audit.

This is only an empirical model of these38 points, not a reusable equivalent of the full production navigation/ground loader. It does not implement all shape/layer/schema/spatial/budget constructor checks, and no C# or game run occurred. Publisher read main0ef7fc06e448f48f24968a82a771d7d8651a79af metadata: navigation blob66aceba08f191c3d8a1540faf255c22bf8969b7d/77338B and ground blob4cd1ae4dd256f74172a63a0a43045b4a55be6d4e/94041B match actual local bytes/hash. NavigationMesh source blobbf2bebbfcdc1c2b5bf16735f32943c094721c298. CaptureFixed produces networkY0; +0.29 and Z reflection happen only later in rendering, so this check remains Unity XZ.

## Archive usage, not a checkout-ready tool

This deliverable is a research evidence archive. Its Python scripts depend on the original research workspace layout and the actual input files referenced there; copying this folder into a checkout does not make them runnable. A standard CLI adapter is not included. They must not decide production readiness. The affine policy remains a candidate and no runtime loads this archive automatically. Suggested archive location: docs/validation/gs100-fixed-geometry-v3-20261023.
