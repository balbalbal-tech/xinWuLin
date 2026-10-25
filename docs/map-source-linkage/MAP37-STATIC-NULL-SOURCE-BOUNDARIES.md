# Map37: declared bytes verified, original null Sprite pointers preserved

Frozen raw report SHA256 `d5060b5f538714fdcd108505130991d4eca3a63d737e553e8981f30198df6928`. Original Unity revision remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

4,504 original paths (2,253 payloads +2,251 metadata;71,626,550 bytes) match exact size/SHA256/Git identities. The unchanged declared export audit verifies12 default animation chains,11 ordered tile arrays and1,240 Sprite→texture edges with zero declared missing/invalid/unknown/mismatches. Narrow byte closure is true: **18 closed +5 partial**. All22 prior map outputs and their limitations remain unchanged. This is not full-scene or authoring-semantic completeness.

## 179 original null pointers are not missing PNGs

All3,802 source SpriteRenderer IDs remain in map.json. Exactly179 serialized `m_Sprite` references are **{fileID: 0}**. All179 components are enabled, their own GameObjects locally active, and their exact source parent chains active. Their retained map records remain `sprite: null`; no asset ID, replacement Sprite/PNG or render draw is invented. Null Sprite pointers are distinct from null texture fields, missing asset bytes and inactive renderers. Source authoring intent or possible runtime bindings are unknown.

All3,623 nonnull source SpriteRenderer IDs exactly match the exported sprite-draw set and the enabled/hierarchy-active nonnull set.973 original PNG paths equal973 exported texture declarations; there are no extra texture paths or unexported nonnull sprites. Both MeshRenderers are disabled, one owning GameObject locally inactive, and inactive map mesh records remain retained. Serialized activity is not proof of future runtime behavior.

Three mandatory hard-pinned gzip companions preserve exact frozen JSON under `config/source-map-render-closure-map37/`: `source-null-sprite-renderers.v1.json.gz`, `source-hierarchy-evidence.json.gz`, and `source-export-coverage.json.gz`. Query output contains compact null/hierarchy/coverage summaries and exact detail catalog hashes, not repeated179-row chains. Gzip transport is used for the existing large null/hierarchy evidence without changing its logical bytes or plain-file bounds. Missing/corrupt companions/chunks fail closed; wholly absent bundle remains optional. Existing `/config/** -text` protection applies. No new transitive imports or attributes.

## Shared transport and bounded provenance

973 converted PNG witnesses (20,189,790 bytes) comprise **972 independent reads +1 shared payload**. Parent's unreferenced staging commit `ebb7d74fb4a1152a96a5171414883fc6516b5a67` reused existing NEW Git blob `51d3823cd18c4db9236947aaabb0891815d70892` for one shared2,764,319-byte27-1.png payload. This is not two independent downloads. Exact source/converted tuples and sanitized transport are pinned in the receipts; no staging-tree/ref/source-repository mutation or signed URL publication.

3,762 decoded-base64 source files +1 shared payload +741 cache witnesses complete the original set (3 cache same-path,738 explicit content-SHA aliases preserving distinct targets/backings). Four first-pass outcomes were saved before parsing; three transient failures each resolved through one bounded retry, and one large-content case through staging. No permission denial. Neither pending map5 texture GUID `11ac7136f35c7454db0d726ddd4a38c8` nor map107 GUID `779b09663d62cdd4abe18005d5b5085c` matched these2,251 newly verified metas only; no global absence or older packet change follows.

Builtin exported material only; zero supplemental material/shader and auxiliary files. No repeat ProjectVersion probe. Original builtin shader/UnityCG bytes, shader execution, runtime texture binding, authoring completeness, pixel equivalence, Addressables binding and rendering readiness remain unproven. No runtime activation, GS association or replacement asset is introduced.

## Fully decoded review and focused reproduction

All4,504 source rows were schema/canonical-path checked and71,626,550 actual bytes rehashed. Main fields are only path/bytes/SHA256/Git blob/verified. Decoded index length1,090,222 bytes, SHA256 `9977e1a12f862c4f7b99e8234e28a9c124d7bc09791bbdbfdf74e9d63e587d60`. Empty material index verified. Existing scope inspection decodes all three logical bundle files; companion inspection records exact compressed/decoded hashes, schemas and179 null records. The original checker separately parses actual null pointers, exact active ancestor chains and retained map records. Known URL/credential marker checks are explicit scans, not universal secret detection. No raw original duplicates; logical contents exact and transport shards <=128 KiB.

Prerequisites: full checkout with prior catalogs/baseline closure/chunk/scope tools, Python3 and existing offline PyYAML; isolated deltas are insufficient. Original review needs the frozen raw report/indexes, material/renderer/null/hierarchy/coverage evidence, exact map/render payloads and `witnesses/unity`. Audit additionally needs original conversion/render manifests and pinned scene-association index. Original bytes are only parsed as inert data.

```sh
python tools/source-map-relations/verify_map37_static_closure.py --config-root config
python tools/source-map-relations/verify_map37_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map37 --output /tmp/map37-scope.json
python tools/source-map-relations/verify_map37_original_witnesses.py --raw-root /path/to/map37-source-recovery-20261025 --output /tmp/map37-witness-review.json
```

Selected new37/prior36 unified outputs equal direct-reader payloads. Only its map-reader PINS value changes to `5ea479bf80e4573033e53c961b43ee8b575af5c916b6ea8ebc59dd7a82442724`, preserving every newest published view, other pin and default behavior.

The one association test requires external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map37_explicit_association
```

Adjust only local paths in the example layout and rederive through shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map37-static-closure-layout.example.json --maps 37 --output /tmp/map37-static.json
sha256sum /tmp/map37-static.json
```

Expected SHA256 `c6478a422792c2ca814eb43a9d34bf7b43aa92cf4842d60635a8b568e25689a3`; packaged rederive is byte-identical. Focused null semantics, missing/corrupt companions/chunks, optional absence, detached results, one association test and immutable prior outputs pass. No broad parser/consumer/runtime replay, original GS/Lua, Unity/importer, gameplay/GPU or user-computer execution. Parent remains sole Git writer.
