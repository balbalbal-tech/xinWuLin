# Map resource readiness: byte witnesses, not automatic admission

The existing `author_relations.py query` now exposes optional
`resourceEvidence.resourceReadinessEvidence`, from a pinned offline witness snapshot.
It does not turn a matching basename or conversion-manifest record into a playable map.
All previous resource/GS result fields and the two explicit NEW associations are preserved.

## Verified snapshot

Inputs are the exact original 189-row client/resource chain, the existing GS authoring
catalog, and four pinned Godot map manifests at xinWuLin commit
`cd49c78e05eb8528870e18cf566df79b6ddd5d98`. Those manifests name Unity source revision
`10997606fbcb870f23762487239e6a5fa9f7db72`. The complete original Unity scene and
NavMeshData Git-tree leaf inventory is recorded separately with blob IDs and byte sizes.

| Evidence | Count | Meaning |
|---|---:|---|
| Source client maps | 189 | Original database identities |
| Exact declared loading-key matches in conversion catalog | 39 | 29 converted, 10 failed; no physical identity inferred |
| Converted navigation compressed AND decoded hashes verified | 29 | 2,863,518 compressed bytes; actual payload read |
| Original Unity NavMesh bytes verified against source SHA-256 | 29 | Actual source payloads, not only file names |
| Original scene/nav paths present in pinned Unity Git trees | 29 pairs | Exact paths from navigation metadata; metadata presence, not scene byte verification |
| Godot map / rendering / ground byte witnesses | 1 each | Map25, exact existing manifest hashes |
| Existing reviewed NEW profile source witnesses cross-matched | 2 | Maps25/9, exact scene path/hash, native nav path/hash/GUID and exported nav hash |
| Original scene bytes verified | 29 | All materialized navigation source scenes; exact source SHA-256 and Git blob independently checked |
| Renderer-ready maps / new GS associations / activated maps | 0 | Dependency closure and admission are not established |

The remaining 150 client maps have no declared loading-key entry in these particular
pinned conversion manifests. This is **not** a claim that their original assets do not
exist. The overall conversion catalog has 43 entries; four do not join to these 189
original client loading keys and are not guessed into them.

## Relationship and readiness boundaries

The original database proves resource-model ID and loading key. Matching that key to an
explicit conversion-manifest key is reported as `DeclaredLoadKeyMatchOnly_NotPhysicalBinding`,
not as proof of the original Addressables key→asset registry. The checker uses exact
source scene/navigation paths and hashes carried by the authenticated navigation and
render/ground manifests. Only the two existing explicit source-domain profiles establish
the additional reviewed cross-check; their GS relationship remains explicitly NEW.

`sourceRepositoryEntries` carries source Git blob and size for those precise paths,
without claiming a SHA-256 match for unmaterialized scenes. Byte witnesses use
`ExactBytesVerified` versus `NotProvidedInWitnessRoot`; neither metadata presence nor
an unprovided local file is mislabeled as complete physical closure or absence upstream.

The recovered Unity project's `Assets/Scripts/Assembly-CSharp/Resource/AddressableManager.cs`,
blob `f1291ac7ba794612089eda8c57cc8ba0e2dd5187`, explicitly replaces original asset handling
with Resources and removes scene-loading support. It is not an original Addressables
catalog. Textures/materials/dependencies, remaining original scene bytes, actual load binding,
projection, fresh entry and renderer behavior remain separate requirements. Even map25's
verified converted bytes do not set `renderReady`, `physicalSceneBindingProven`, or activation.

### Recovered original witnesses

The previous transfer limit is resolved. `Assets/NavMeshData/NavMesh_11.asset`
(1,173,152 bytes, Git blob `f04ed217a569b886af0adbae938748c82b99012a`) now verifies
against SHA-256 `5914b8223d7cda070090143571a8f9b4bf5419b52e1033662f21d8eb736b01a1`.
All 29 native payloads are verified. All 29 materialized navigation source scenes were recovered
and hash-verified; the companion GUID checker proves all 29 exact scene→navigation edges.
Recovery used official GitHub Contents directory metadata and its supplied download URLs
in the cloud; no user upload, sign-in action or credential persistence was needed.
See `recovered-witness-provenance.json`, `materialized-scene-provenance.json` and
`GUID-LINKAGE.md` for exact identities.

## Reusable checker and existing queries

    python tools/source-map-relations/resource_readiness.py --config-root config --client-root CLIENT_ROOT --unity-root UNITY_ROOT --output NEW_READINESS.json.gz
    python tools/source-map-relations/author_relations.py query --config-root config --namespace client-map --key 10997606fbcb870f23762487239e6a5fa9f7db72:25
    python tools/source-map-relations/verify_resource_readiness.py --config-root config

`CLIENT_ROOT` contains `assets/maps` and its four existing manifests. `UNITY_ROOT` contains
original source `Assets/...` witnesses. Missing local witness files produce an explicit
unprovided status; supplied bytes with wrong hashes fail closed. All manifest/source
catalogs and the source-tree inventory are pinned. Paths must be portable relative paths;
these are caller-owned offline roots, not an adversarial runtime filesystem interface.
Individual reads/decompression are budgeted. The checker never executes game code.
Its gzip output is deterministic (fixed timestamp/OS marker) and uses create-new output.

The existing query reads the checked-in snapshot, not the filesystem at deployment time.
If absent, prior query behavior remains available with null readiness evidence. Present
but tampered snapshot bytes are rejected; result subtrees are deep-copied. Refreshing
witnesses requires explicitly regenerating and reviewing the snapshot and updating its pin.

Configuration checks passed for 189 readiness rows plus all 1,723 existing source query
keys, optional absence, tamper rejection and detached results. All 691 unknown GS/client
associations remain unknown. No GUI, Host, listener, gameplay or deployment was run.
