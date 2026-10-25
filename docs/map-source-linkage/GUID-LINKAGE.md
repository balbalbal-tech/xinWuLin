# Exact source GUID evidence and the remaining scene-reference boundary

The 29 materialized converted navigation records have now been checked against **58
actual original `.meta` files** at Unity revision
`10997606fbcb870f23762487239e6a5fa9f7db72`: each navigation asset's meta plus each
explicitly referenced source scene's meta. Every file's byte count and Git blob match
the already pinned Unity tree inventory; every navigation meta GUID exactly equals
the exported navigation's source GUID. Scene GUIDs are independently preserved.
No name matching or resource-ID arithmetic is used to assign a GUID.

## Priority map evidence

| Client map | Original navigation asset | Exact source navigation GUID | Main object file ID | Original scene GUID |
|---|---|---|---:|---|
| 25 | `Assets/NavMeshData/NavMesh_16.asset` | `f2106a57214aa5041b247d0026093a4f` | 23800000 | `1a9ce2e2c94fde845a8f2dfd2ea50943` |
| 8 | `Assets/NavMeshData/NavMesh_21.asset` | `1d3f4674f9c4ba642a6d92c5618f0391` | 23800000 | `23b359e62c739ef4b9ca16d48e584ca6` |

The pinned snapshot records all 29 pairs with meta SHA-256/Git blob identities. It also
carries the other 160 client-map rows explicitly without a materialized navigation-source
witness. It adds `sourceGuidEvidence` to the existing query's resource evidence; previous
readiness/catalog fields remain unchanged.

## What this does NOT prove

All **29 materialized source scenes** are now actual byte witnesses. All pass
Git blob/size and source SHA-256 checks and the strict single class-196
`NavMeshSettings.m_NavMeshData` parser: their GUID, fileID 23800000 and type 2 match
their exact original navigation meta files (priority examples listed above). `sceneToNavReferenceVerified`
is true for all 29 rows with materialized navigation sources. The other 160 client rows remain without this witness.

- `Assets/AssetUse/Scene/10025_quanzhou.unity`: 44,497,835 bytes, Git blob
  `d1f9e012948b2d97f108d457d419d7d6bccb15ee`, SHA-256
  `45f662b274c95d140e8c868e928c8b36052c751e338c14667ab126c04d8b8441`.
- `Assets/AssetUse/Scene/10008_quanzhoufuxi.unity`: 13,080,411 bytes, Git blob
  `990fc5595e747ed6aba3beb672ed564b46bd475f`, SHA-256
  `9f27e55d64ad4518a02efe9c2391b46fa9d89df91c35377c407d455645f813b6`.

The earlier empty connector responses and transport failure were overcome by official
GitHub Contents directory metadata and its supplied download URLs in the cloud.
No transient URLs or credentials are retained in published evidence.

This proves original **scene→navigation**, not the original Addressables
**resource loading key→physical scene** registry. `physicalSceneBindingProven`,
`renderReady` and activation remain false. The 691 unknown legacy GS/client associations
remain unknown. Neither scene byte availability nor navigation references prove rendering,
projection, geometry correctness or gameplay readiness.

## Reusable strict checker

    python tools/source-map-relations/guid_linkage.py --config-root config --unity-root UNITY_ROOT --output NEW_GUID_LINKAGE.json.gz
    python tools/source-map-relations/verify_guid_linkage.py --config-root config
    python tools/source-map-relations/author_relations.py query --config-root config --namespace client-map --key 10997606fbcb870f23762487239e6a5fa9f7db72:25

The checker consumes pinned readiness and exact source-tree inventories. It reads only
explicit indexed source paths, verifies meta bytes against Git identities and parses one
unambiguous GUID/main-object field. Missing input files remain unprovided witnesses.
If exact original scene bytes are supplied, it additionally verifies both Git blob and
source SHA-256, requires one Unity class-196 `NavMeshSettings` block, and compares its
single `m_NavMeshData` reference's GUID, fileID and type against the actual navigation meta.
A wrong, duplicate, missing or ambiguous reference is rejected. No general YAML tag or
code execution is performed. Source reads are bounded (16 KiB meta; 64 MiB scene), using
caller-owned offline roots rather than a secure runtime filesystem interface.

The checked-in snapshot is immutable evidence, not a deployment probe. Existing queries
work without it and return null GUID evidence; a present wrong pin fails closed. Adding
future verified scene bytes requires regenerating/reviewing the snapshot and updating its
pin; it still cannot grant renderer closure, native projection or gameplay admission.

58 source-meta byte verifications, all 1,723 prior query identities and all 189 current
GUID evidence rows passed. Five malformed synthetic parser fixtures were rejected; those
fixtures are explicitly not original scene evidence. No Host, client, GUI, listener,
gameplay or deployment was run. The original readiness snapshot is refreshed in this batch to 29 native nav witnesses and 29 scene witnesses.

## Full materialized-scene closure

The additional 27 files total 598,090,709 bytes. The largest is 60,315,858 bytes;
all fit the unchanged 64 MiB per-scene checker budget. Disk capacity was checked before
recovery (24 GiB available). Each file passed Git blob/size, pinned source SHA-256 and
strict scene-reference validation. Exact per-file provenance is in
`materialized-scene-provenance.json`. Signed download URLs were transient and are not
published. Three initial HTTP errors were resolved by one refreshed official directory
metadata retrieval; no file remains blocked. No scene payload copies are published.
