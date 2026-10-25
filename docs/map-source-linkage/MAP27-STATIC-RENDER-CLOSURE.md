# Map27: declared source-byte closure, disabled-renderer boundary preserved

Frozen raw report SHA256 `8b295d489fbda04a648d819f5db0a72a8cd34a2f78134263bbfee144d1aef03b` supplies the input authority. Unity revision stays `10997606fbcb870f23762487239e6a5fa9f7db72`; converted NEW revision stays `c68294fadf3699c5e9892bf28839a628f893071d`.

All 1,505 original payloads + 1,503 metadata files match Git/SHA/size identities.621 independent NEW PNG receipts (9,722,024 bytes) match actual original bytes, with0 shared transports.19 default animation chains,12 ordered tile arrays and819 Sprite→texture edges match. Missing/invalid/unknown/mismatched declared dependencies are zero.2,596 new source reads and621 converted reads succeeded without failures/retries; one preliminary source probe is separately recorded.

412 cached witnesses preserve distinct declared paths (3 exact-path,409 explicit content-SHA aliases). The frozen raw provenance distinguishes selected verified index identity from actual symlink backing:95 backing locations differ but bytes match exactly. No basename inference or original scene duplication.

## Authored renderer states, not runtime admission

There are1,101 source SpriteRenderers, all enabled and locally active, with0 exact null pointers or unexported nonnull renderers.111 MeshRenderers are **all disabled**:110 owning GameObjects locally active,1 locally inactive. These exact original bytes were rechecked during integration. Local GameObject state, component enabled state and hierarchy/runtime activation are not interchangeable. No disabled mesh was activated; original material/shader behavior was not executed. Detailed fileIDs/states remain in `map27-source-renderer-states.json`.

Only built-in Sprites/Default material is exported; no applicable nonbuiltin material/shader supplement is invented. Builtin shader bytes, UnityCG/external includes, shader/GPU/pixel equivalence and original GS/Lua/importer/gameplay behavior remain unproven.

The unchanged strict gate is true only for the pinned declared dependency set. Aggregate becomes12 closed +3 partial sets; all prior14 map queries and their null/shared/material/inactive-layer limits are unchanged. No full scene semantics, original Addressables binding, GS mapping, render-ready or runtime activation claim is made.

## Transparent artifact scope

The exact source-witness gzip decodes to734,525 JSON bytes /3,008 rows. Every row has only `path`, `bytes`, `sha256`, `gitBlob`, `verified`; all canonical source paths and referenced original bytes were rechecked (30,842,633 original bytes). `map27-source-witness-decoded-review.json` records decoded SHA, directory counts and the full-row identity review. No URL/credential markers were found. This is JSON receipt data, not original payload bytes or executable source. The scan is explicit, not a universal secret detector.

All logical contents retain exact original hashes. Existing <=128KiB transport shards and strict bounded reassembly are unchanged. Nothing is recompressed or reformatted to evade inspection. No signed URLs, credentials or raw source duplicates are published.

## Unified-reader reconciliation and focused reproduction

The unified query changes exactly one map-reader PINS value to `b26beca980f01f8d3ba8205e28fc0cbfa9483663f07037612496b205d652f716`. Other pins/default behavior text are identical; no transitive import is introduced. New27/prior3 unified results equal direct-reader payloads exactly. Existing code/config `-text` protections apply, with no attribute edits.

Use a full checkout, Python3, existing offline PyYAML, baseline closure/chunk/scope tools, previous catalogs, exact conversion/render manifests and map27 exported inputs. Isolated deltas are insufficient.

```sh
python tools/source-map-relations/verify_map27_static_closure.py --config-root config
python tools/source-map-relations/verify_map27_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map27 --output /tmp/map27-scope.json
```

These checks cover new-map counts, optional whole-bundle absence, missing/corrupt shards, detached results,14 previous map outputs and exactly two selected unified maps. No other consumer or broad suite was replayed.

The one added association test requires `MAP_CLOSURE_FIXTURE_ROOT` containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest test_closure_audit.Parser.test_map27_explicit_association
```

Explicit missing fixture fails. To rederive source-byte evidence, materialize3,008 declared source paths beneath example external `unityRoot`, adjusting only local layout paths:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map27-static-closure-layout.example.json --maps 27 --output /tmp/map27-static-closure.json
sha256sum /tmp/map27-static-closure.json
```

Expected report SHA256 `cc8e00e1e60aaa3987037090ab599bd771ad2aa368308a530df5dda751499c4e`. Packaged-shard rederive matches byte-exactly. No Unity, original GS/Lua, Host, gameplay, GPU or user-computer execution was performed; root remains the sole Git writer.
