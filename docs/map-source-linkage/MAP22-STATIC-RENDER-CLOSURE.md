# Map22: narrow declared source-byte closure

Frozen raw report SHA256 `9842aefaffd53a99b3da3306b5173a5a970e8fbf741817cdc479b3f33900949d`. Original Unity revision remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

All 3,434 original paths (1,718 payloads + 1,716 metadata; 59,907,336 bytes) match exact size/SHA256/Git identities. 774 independently retrieved NEW PNGs (30,246,089 bytes) match actual original bytes; no shared transport. The unchanged audit verifies 15 default animation chains, 5 ordered tile arrays and 905 Sprite→texture edges with zero missing/invalid/unknown/mismatched declared edges. The narrow declared dependency gate is true: aggregate **14 closed + 5 partial**. All 18 prior map outputs, including map5's false material gate/shared transport, are unchanged.

## Authored states and unresolved semantics

The exact source scene has 4,152 enabled, locally active SpriteRenderers, zero null Sprite pointers and no unexported nonnull SpriteRenderers. All 283 MeshRenderers are disabled: 282 owning GameObjects locally active, one locally inactive. Component enabled state, local GameObject state and hierarchy/runtime activation are distinct. No disabled component is activated.

The exported material set is builtin-only. The zero-row supplement is verified, not filled with invented shader/material sources. Builtin shader bytes, external includes/UnityCG, shader execution, runtime texture binding, full source-scene semantics and pixel equivalence remain unproven. No Addressables scene binding, GS association, render readiness or runtime admission is inferred.

277 verified cache witnesses preserve distinct original paths and selected index/actual backing provenance (3 same-path,274 explicit content-SHA aliases). 3,157 source files and 774 converted PNGs were freshly retrieved. The raw lane actually used concurrency1 throughout; later authorization for2 did not change its already-running startup snapshot. No failed reads, retries, staging or source permission denials occurred. Official directory URLs for the two pinned payloads remained transient; no signed URLs or credentials are published.

## Decoded scope and strict transport

All 3,434 rows were decoded, checked for exact schema/canonical source paths and rehashed against 59,907,336 actual original bytes. Fields are only path/bytes/SHA256/Git blob/verified. Decoded index length is 817,523 bytes, SHA256 `312fa49acf527a7bda124a391bf9ad68441a01d66be1042832a5d903daecb40f`. The existing scope inspector also decodes all three logical bundle files, checking hashes/counts and known URL/credential markers. These explicit scans are not universal secret detection. No original raw payload duplicates are published.

Logical hashes/content remain exact; existing <=128 KiB shards and bounded strict reassembly are unchanged. Whole-bundle absence is optional; missing/corrupt declared chunks fail closed. No new mandatory plain companions, transitive imports or attributes are introduced.

## Focused reproduction

Use a full checkout with all previous catalogs/baseline closure, chunk and scope tools, Python3 and existing offline PyYAML. An isolated delta is insufficient. Source audit requires exact exported map/render payloads, original conversion/render manifests, pinned scene-association index and original witnesses. The original witness checker needs the frozen raw layout including its report/indexes/state/material evidence and `witnesses/unity`; original bytes are parsed as inert data, never executed.

```sh
python tools/source-map-relations/verify_map22_static_closure.py --config-root config
python tools/source-map-relations/verify_map22_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map22 --output /tmp/map22-scope.json
python tools/source-map-relations/verify_map22_original_witnesses.py --raw-root /path/to/map22-source-recovery-20261025 --output /tmp/map22-witness-review.json
```

Selected new22/prior5 unified payloads must equal direct-reader output. The unified update changes only its map-reader PINS value to `544e30825c82faf04ed001db76c4c67ad21ceefde234486f225dcdc9c41cca3e`, preserving the newest published task prize-targets and NPC native-seeds views and all other pins/default behavior. No new transitive import is introduced by this map update.

The single association test requires external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map22_explicit_association
```

Adjust only local paths in the example layout and rederive through the shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map22-static-closure-layout.example.json --maps 22 --output /tmp/map22-static.json
sha256sum /tmp/map22-static.json
```

Expected SHA256 `fa11736eda70027fc7e99b2d3f099856d616a862a29daa38e7215c59fe6ecebd`; packaged rederive is byte-identical. Focused new counts, optional absence, shard missing/corruption, detached results and prior outputs pass; no broad parser/consumer/runtime replay. No original GS/Lua, Unity importer, Host/gameplay, GPU or user-computer execution. Parent remains sole Git writer.
