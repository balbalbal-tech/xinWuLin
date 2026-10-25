# Maps25/8: closed declared static render-source sets

The existing map query exposes optional `sourceStaticClosureEvidence` for maps25/8.
Queries return compact counts/scope/blockers and a pinned `detailCatalog` pointer;
full GUID indices, source identities and graph edges remain in the immutable catalog.
This is a later, stronger evidence layer than the retained initial partial dependency
snapshot. It closes the **pinned export's declared active-render source set**, not every
Unity scene dependency or actual rendering behavior. The other187 client maps remain
uninspected by this checker. Addressables physical load-key binding, `renderReady`,
runtime activation and GS admission remain false/unchanged.

## Exact identities and graph closure

All input source paths came from the previously pinned converter manifests/map payloads.
No basename matching, guessed GUID mapping or full unrelated metadata crawl was used.
The two map payload hashes and compressed/decoded rendering hashes are checked against
the original pinned manifests before their source dictionaries can become authority.

| Evidence | Map25 | Map8 |
|---|---:|---:|
| Source payloads verified |2191/2191|1068/1068|
| Applicable source meta files verified |2189/2189|1066/1066|
| Original PNG payload identities |887/887|382/382|
| Sprite→texture edges |1257|588|
| Default controller→clip/frame chains |14|5|
| Exact ordered scene tile arrays |13|15|
| Serialized tile asset GUIDs |15|84|
| Scene sprite/material draw references |5475|1530|

The union is3257source payloads plus3255meta files (6512exact identities); two project
settings files are shared and have no required.meta. Each supplied file is checked by
actual SHA-256, Git blob and byte count, not a receipt boolean. All declared GUIDs are
unique within each inspected source set. The checked graphs have no missing/invalid
files, duplicate GUIDs, unknown/mismatched edges or external GUIDs outside that scope.
Sprite object fileIDs, texture dimensions, default animation frame order/times and
ordered Tilemap arrays are checked as data. This is not a geometry/pixel parity claim.

The source's nonbuiltin mesh GUIDs resolve exactly:

- Map25 `78bacb45e2cf36044833f1c6abe43f1c` → `Assets/Mesh/pb_Mesh515976.asset`.
- Map8 `86801a7bdc903c9438d30fc39290146e` → `Assets/Mesh/pb_Mesh1077020.asset`.

Both scene references target actual Mesh object fileID4300000. All233/25 MeshRenderers
are disabled; no enabled mesh-render dependency is invented. Exported active materials
are Unity builtin sprite material, not missing external .mat files.

## Original PNG versus exported PNG

Original source PNG proof and independently retrieved Godot PNG proof remain separate
fields. Every one of1269exported PNG payloads was fetched at fixed xinWuLin revision
`c68294fadf3699c5e9892bf28839a628f893071d`, decoded and Git/SHA/size checked against
the exact original PNG bytes. Sanitized frozen receipts preserve exact paths, hashes
and the source identity; duplicate PNG copies are not published. The checker verifies
the pinned receipt index and re-compares its identities to actual original source bytes.
This is immutable retrieval evidence, not a fresh deployment filesystem probe.

## Explicit remaining scene-wide gap

Map8 disabled MeshRenderer3184 (GameObject19, `m_Enabled:0`) references external material
GUID `65ba9a77ddc274048beb5e6c763039d2`. Its.meta→.mat path remains unresolved. Narrow
exact-GUID searches returned no result and REST marked results incomplete; that is not
proof the source is missing or access denied. It is explicitly outside the declared
active-export source closure. See `disabled-map8-material-evidence.json`.

Other excluded domains: non-default animation states/non-sprite curves, unexported
lighting/audio/gameplay dependencies, script/shader execution, geometric/pixel/runtime
behavior, and the original Addressables key registry. Do not describe these two scoped
closures as full Unity scene closure or renderer acceptance.

## Bounded recovery and reproduction

Before retrieval, disk had23GiB free.6496additional exact-path source/meta reads produced
59,204,374bytes; prior verified inputs/scenes were reused. The source PNG maximum is
843,891bytes (map8 maximum434,517), below the connector's practical1MiB boundary.
Four isolated source transport disconnects recovered with one retry each. Official
partial directory metadata supplied36additional successful exact-file downloads before
transient404s; that route was stopped, and fixed-ref base64 reads completed recovery.
No permission or rate-limit denial, source modification, login, credentials persistence,
original execution or user upload was needed. Signed URLs are absent from artifacts.

`closure_audit.py --input-layout PATH --maps 25 8 --output NEW_REPORT.json` performs
bounded data-only verification with duplicate-key/alias/custom-tag rejecting safe YAML
parsing. It never runs Unity, importer code, Lua or DLLs. PyYAML is an offline tooling
prerequisite, not a runtime/game dependency. Use the checked-in layout example and point
its source/export roots at locally materialized original data; source/converted receipt
indexes are frozen and SHA-pinned. Changed bytes, graph mismatch and invalid pins fail
closed. Source roots are caller-owned offline inputs, not a hardened runtime sandbox.

The existing query's new snapshot is optional: absence returns null, a present wrong
pin rejects, and returned structures are detached. All189client queries plus the prior
1723source identities and existing resource/readiness/GUID/dependency checks pass.
All22 pure parser/path/receipt/graph negative cases pass. No GUI, Host, client, listener,
gameplay, deployment or new map admission was performed.

## Small-file transport (logical evidence unchanged)

Each logical catalog is stored as a `.chunks.json` manifest plus ordered `.partNNN`
files, each at most 128 KiB. The two previously compressed catalogs retain their
exact compressed bytes; converted-texture receipt JSON uses deterministic gzip
transport, decoded back to its exact original JSON bytes. All previous logical
SHA256 pins and counts remain unchanged. Manifest fields pin transport and logical
byte lengths/SHA256, and every ordered chunk length/SHA256. Fixed canonical chunk
names, 64-chunk/8 MiB total limits, 32 KiB manifest limit, duplicate JSON-key
rejection, and bounded decompression apply. Missing/corrupt/reordered declared
chunks fail closed. Only removal of the entire `source-map-render-closure`
directory means optional absence; partial bundles fail configuration loading.
No original source payloads or signed URLs are included.

Reassemble and verify (without writing duplicate files), from repository root:

```sh
for logical in closure.v1.json.gz source-witnesses.v1.json.gz converted-texture-witnesses.v1.json; do
  python tools/source-map-relations/chunked_evidence.py "config/source-map-render-closure/$logical"
done
python -m unittest discover -s tools/source-map-relations -p 'test_*closure*.py'
python -m unittest discover -s tools/source-map-relations -p 'test_chunked_evidence.py'
python tools/source-map-relations/verify_static_closure.py --config-root config
```

The existing `closure_audit.py --input-layout` command and example retain logical input
paths; its frozen source/converted receipt readers reassemble them transparently.
