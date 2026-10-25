# Original client map relationships, not GS runtime bindings

This configuration-only authoring/import tool recovers the relationships actually present in the original Unity data. It does not activate maps, create a new projection, change existing profiles, or grant player/NPC/network capabilities.

## Exact evidence

The source repository is `balbalbal-tech/jianxia2`, commit `10997606fbcb870f23762487239e6a5fa9f7db72` (verified commit tree `ffc4d165f19669ecff60ec32de7d357e0de32f6d`). The original supplied `worlddb.bin` is 3,607,550 bytes, SHA-256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`.

`client-relations.v1.json.gz` contains:
- 189 original MapInfo rows joined by the explicit `sceneId` field to 189 SceneInfo rows. `strSceneFile` is preserved as the original resource address, not asserted to be a verified physical asset path.
- All 652 original TeleportPoint rows, joined by original `map_id` to the client namespace. These are original table coordinates, not GS native coordinates or selected fresh player entries.
- All 106 MapZone rows, including original polygon vertices. These are not a recovered native player footprint or a replacement for navigation/collision data.
- Per-table block offsets, compressed/decoded hashes, row counts and zero unread bytes. The six required C# schema/registration files and the existing declarative decoder are checked by exact Git blob hashes before parsing.

All map, portal and zone foreign keys resolve within this particular original client database. `clientMapId → sceneId → strSceneFile` is proved by the source schema and actual rows. Equality of map ID and scene ID in these 189 rows is observed, not generalized into a new arithmetic naming rule. Resource bytes, nav pins, renderer readiness, and GS native projection remain unverified by this package.

## Cross-version candidates remain blocked

`blocked-candidates.v1.json.gz` consumes the exact already-published GS693 authoring catalog (compressed SHA-256 `cfe12c12aaf22273f53cfca03dc042b0bfaa38b4f0d9ad18364e5cef4e2c94da`). Its 455 GS rows have at least one exact display-name match to an original client map. These are candidate source rows, not 455 admitted bindings or necessarily distinct client maps. The other 238 GS rows have no exact-name candidate.

Names do not prove cross-version identity. Neither do shared numbers: 40 numeric IDs overlap, but GS100 names 泉州 while Unity100 names 天池. The original GS navigation settings inspected in this pass refer to GS internal IDs and legacy world-map marker coordinates, not Unity foreign keys. Consequently this package admits **zero new GS→client bindings**. The existing two separately reviewed NEW associations remain unchanged; the other 691 bindings are still unknown. A candidate can overlap those two known NEW associations without claiming an original-source relationship.

Every candidate has `admitted: false`. Native projection is null, physical scene assets are unverified, and runtime activation is false. To promote a candidate, supply an explicit audited semantic association (clearly NEW if the original key is absent), an independently supported native→client coordinate transform, exact nav/resource pins, and a valid fresh-entry policy. Do not infer a transform from minimap bounds, map names, legacy world-map pixels, or an ID prefix. Unknown NPC model mapping remains governed by the existing null + explicit NEW fallback configuration; this package supplies no model mappings or source HP/level defaults.

## Reproducible export and strict import

Python 3 standard library only. The existing repository `tools/decode_unity_worlddb.py` must have Git blob `55d4d00c5d26bab549cc598d2a311576e3bec233`. It parses declarative C# serialization schema; no Unity or GS executable is executed. `UNITY_SOURCE_ROOT` provides the original six schema files under `Assets/Scripts/Assembly-CSharp/{Data,Core}`. Only pinned bytes are copied into a temporary schema view, so unrelated source classes do not participate.

    python tools/source-map-relations/author_relations.py export --decoder tools/decode_unity_worlddb.py --unity-source-root UNITY_SOURCE_ROOT --worlddb WORLDDB --gs-maps config/source-map-authoring/maps.v1.json.gz --output-dir OUTPUT
    python tools/source-map-relations/author_relations.py verify --decoder tools/decode_unity_worlddb.py --unity-source-root UNITY_SOURCE_ROOT --worlddb WORLDDB --gs-maps config/source-map-authoring/maps.v1.json.gz --output-dir config/source-map-relations

`consume(path, expected)` is the strict authoring consumer. `verify` re-derives every value from pinned source inputs, rejects duplicate/non-finite JSON, enforces 2 MiB compressed / 16 MiB decoded budgets, and compares both the complete document and canonical deterministic gzip bytes. It is not a permissive runtime loader. Export uses create-new files and never overwrites existing output. Root paths are locators and are not embedded in exported identity. Original checkout files are treated as caller-owned authoring inputs; this tool does not claim the secure portable runtime reader's adversarial filesystem containment guarantees.

This batch ran syntax compilation and source/configuration integrity export/re-import only. No gameplay, GUI, listener, connection, or broad functional regression was run.


## Offline configuration queries

The existing authoring CLI now also exposes `query`, backed by `query_configuration.py`.
It authenticates the three published compressed catalogs by full SHA-256 before decoding,
with 2 MiB compressed / 16 MiB decoded limits. It does not need the original private
worlddb/schema locators. This is a read-only pinned configuration consumer, not a runtime
loader or an alternative source derivation. Future catalog revisions require explicit
review and pin updates; arbitrary edited catalogs are rejected.

    python tools/source-map-relations/author_relations.py query --config-root config
    python tools/source-map-relations/author_relations.py query --config-root config --namespace gs-map --key 5988037fa7f800370581c30c23d3b12a37655a9c:100
    python tools/source-map-relations/author_relations.py query --config-root config --namespace client-map --key 10997606fbcb870f23762487239e6a5fa9f7db72:25
    python tools/source-map-relations/author_relations.py query --config-root config --namespace teleport --key 10997606fbcb870f23762487239e6a5fa9f7db72:74

Namespaces are mandatory with keys, including `scene`. IDs are canonical decimal integers
qualified by the exact source revision; bare IDs, foreign revisions and padded keys fail.
Client map results include their exact original scene, teleport points and zones. Teleport
results identify the original client `map_id`, not an inferred destination, GS transfer edge
or fresh entry. Scene queries return all referencing client-map keys, without assuming map
and scene IDs are equal. Missing identities return `NotFoundInPinnedCatalog`, not a guessed
fallback. Python callers can use `MapConfiguration(root).query(namespace, key)`; returned
rows are detached copies and cannot alter future queries.

GS map queries preserve full source evidence, explicit NEW binding details and separately
labelled blocked name candidates. They deliberately do not join those candidates to a
runtime map. Each result reports unresolved projection/resource/admission boundaries.
There are still 2 explicit NEW associations, 691 unknown client bindings and zero newly
admitted bindings. No default launch, listener, runtime configuration or gameplay changed.

Validation is Python syntax compilation and bounded pinned configuration/schema/index
integrity only, including all 693 GS / 189 client / 189 scene / 652 teleport key lookups.
No gameplay, GUI, network, or broad functional regression is implied.

## Actual resource-model evidence in the existing query entry point

The existing `author_relations.py query` / `MapConfiguration` consumer now also reads
`config/source-map-resource-chain/catalog.v1.json.gz` when present. Its full compressed
SHA-256 is pinned to `46b8ac15b46fdc883ec942fa99ed57ed8f8cbc5650a0362af127f149a948b69a`.
All 189 original map/scene records are cross-checked against the old catalog before
any additional resource evidence is returned. The resource table has 1,679 rows.

This is an additive result extension. Existing `configuration`, `resourceAddress`,
`bindingStatus`, `blockedNameCandidate`, `clientRelations`, coordinates, capability
boundaries and source keys remain unchanged. In particular, `resourceAddress` retains
its legacy scene-info meaning for compatibility; it is not relabeled as an actual
loading key. The new `resourceEvidence` reports the source `resourceModelId`, original
`sourceResourceFile`, `clientLoadAddress`, scene-info filename comparison and load-key
ambiguity among client maps. Scene/teleport queries also expose the applicable evidence.

For GS queries, `explicitNewBindingResource` only annotates the two existing explicit
NEW associations. `blockedNameCandidateResources` is a separate diagnostic list;
`candidateAmbiguityStatus` distinguishes zero, one or multiple name-only candidates.
Even a single name candidate is **not** original identity proof. All 691 unknown
associations remain unknown, `clientRelations` stays null, and no resource result
claims physical asset/nav closure, native projection or map admission.

Do not confuse the source resource-table key with the existing NEW numeric resource
label: for GS100's existing client25 association, `resourceModelId` is **25**, its actual
load key is `10025_quanzhou`, and the existing `clientResourceMapId` **10025** remains
untouched. None is derived by adding or removing an ID prefix.

Legacy callers with only the original three config files still work; evidence says
`ResourceCatalogUnavailable` with null resource key/address. A present resource catalog
with an invalid pin is rejected, not silently treated as absent. Query results remain
detached snapshots, including the new nested lists. No extra export arguments or source
schema changes are required for existing `author_relations.py` usage.

    python tools/source-map-relations/author_relations.py query --config-root config --namespace gs-map --key 5988037fa7f800370581c30c23d3b12a37655a9c:100
    python tools/source-map-relations/verify_query_configuration.py --config-root config
    python tools/source-map-relations/verify_resource_configuration.py --config-root config

All 1,723 old query identities passed the existing configuration checks and retained all
old result fields when optional resource evidence was toggled. New checks cover all
189 resource chains, 693 GS association boundaries, resource-ID namespace separation,
optional absence, detached results and tampered-catalog rejection.

A scoped inspection of the restored Shared/BusinessHost C# source closure found no
`resourceAddress` or `strSceneFile` consumer. The exact original client consumer is
`AppState.SceneId` (resource-model lookup and basename-without-extension), not a runtime
callsite in this query tool. Therefore no game loader, Shared/Host code, activation,
assets, navigation or existing manually reviewed pairings were changed by this batch.
