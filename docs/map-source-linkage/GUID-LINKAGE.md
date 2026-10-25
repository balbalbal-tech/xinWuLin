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

Meta GUID equality proves which navigation asset the export identifies. It does not
prove that the original scene's `NavMeshSettings.m_NavMeshData` actually references that
GUID. **Zero original scene→navigation references were verified in this pass.**
`sceneToNavReferenceVerified`, `physicalSceneBindingProven`, `renderReady` and activation
remain false. An Addressables load-key→physical scene binding is also still unproven.
The 691 unknown legacy GS/client relationships remain untouched.

Neither priority scene was present in the current local source witness root:

- `Assets/AssetUse/Scene/10025_quanzhou.unity`: 44,497,835 bytes, Git blob
  `d1f9e012948b2d97f108d457d419d7d6bccb15ee`.
- `Assets/AssetUse/Scene/10008_quanzhoufuxi.unity`: 13,080,411 bytes, Git blob
  `990fc5595e747ed6aba3beb672ed564b46bd475f`.

Connected file reads bounded to lines 1–100 returned successful metadata but empty content
for both. The exact map25 Git blob request failed with `Transport closed`, without bytes.
This is an unresolved source-byte retrieval limit, **not a claim that the source files
are absent or that access was denied**. No repeated large-blob retrieval was attempted.
The other scene payloads were not broadly downloaded; their reference edges remain pending.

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
gameplay or deployment was run. The preceding seven-file readiness batch is unchanged.
