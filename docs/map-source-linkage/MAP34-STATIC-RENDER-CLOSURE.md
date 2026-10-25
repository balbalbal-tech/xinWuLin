# Map34: declared source-byte closure, not rendering acceptance

Frozen raw report SHA256 `5c3d425b4d4e620e26c18eba23468ce9dbda656b9283ac8735084e9f7af546bf`. Original Unity revision remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

All 3,824 original files (1,913 declared payloads + 1,911 metadata; 44,694,867 bytes) match exact size/SHA256/Git identities. 770 independent exact NEW-path PNG receipts (18,063,646 bytes) match actual original bytes; no shared transport. The unchanged static audit verifies 14 default animation chains, 12 ordered tile arrays and 1,098 Sprite→texture edges, with zero missing/invalid/unknown/mismatched declared edges. The narrow declared dependency gate is true: aggregate **13 closed + 4 partial**. All 16 prior map outputs remain unchanged, including map1's false material gate.

## Initial authored state and scope limits

The exact scene contains 1,513 SpriteRenderers, all enabled and locally active, zero null Sprite pointers and no unexported nonnull SpriteRenderers. Both MeshRenderers are disabled: renderer 3099/GameObject 2 is locally active, renderer 3100/GameObject 24 locally inactive. These component and local GameObject states do not establish hierarchy/runtime activation. Neither component was activated.

Only builtin exported sprite material occurs. The zero-row supplementary index is verified, not replaced with invented material/shader sources. Disabled-renderer external materials, builtin shader bytes, UnityCG/external includes, runtime texture bindings, shader execution, pixel equivalence and full source-scene semantics remain outside the proven exported byte set. No new GS mapping, original Addressables scene binding, runtime admission or render-ready claim is made.

596 verified cache reuses preserve selected source-index identity and actual symlink backing (3 exact-path, 593 explicit content-SHA aliases); distinct original paths remain distinct. 3,228 new source reads and 770 independent converted reads are recorded. Sanitized provenance records one source RemoteProtocolError with one bounded retry, 32 already-read decoded responses fetched again after a local shell argument-size rejection, and two initial UTF8 shape probes. These are not described as a clean single-fetch run. No permission denial or large-PNG staging occurred. No signed URLs or credentials are published.

## Decoded publication scope

The entire 3,824-row source index decodes to 925,480 JSON bytes, SHA256 `03a80752ab53e403ed3b475c7308a47d2f3df231fbc6d607a617afa8ce2b5d4a`. Every record has only path/bytes/SHA256/Git blob/verified fields. Full canonical path/schema review and actual rehash of all 44,694,867 referenced original bytes passed. The existing scope inspector separately decodes all three logical files, checking logical hashes and counts. Known URL/credential marker checks are clean; they are explicit scans, not universal secret detection.

Logical hashes/content remain unchanged; <=128 KiB shards use the existing strict bounded reassembler. Whole-bundle absence remains optional; missing/corrupt declared shards fail closed. There are no new mandatory plain companions, transitive imports or attribute changes. No original source payload duplicates are published.

## Reproduction prerequisites and commands

Use a full checkout containing baseline catalogs, original closure/chunk/scope tools, Python3 and existing offline PyYAML. An isolated delta is insufficient. Source audit additionally needs the exact exported map/render payloads, pinned original conversion/render manifests, scene-association index and original witness bytes. The standalone original witness verifier consumes the frozen raw handoff layout including report/indexes/state/material evidence and `witnesses/unity`; it parses original bytes as inert data, never executes original code.

```sh
python tools/source-map-relations/verify_map34_static_closure.py --config-root config
python tools/source-map-relations/verify_map34_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map34 --output /tmp/map34-scope.json
python tools/source-map-relations/verify_map34_original_witnesses.py --raw-root /path/to/map34-source-recovery-20261025 --output /tmp/map34-witness-review.json
```

New34/prior1 unified results equal direct-reader results exactly. The unified entry changes only its map-reader PINS value to `c4a1c033182fbdf4c4b56609e94a0c35f849794c9b37eda9e714f27a69c5bf77`; all other pins/default behavior remain unchanged. Focused checks cover new counts, optional absence, missing/corrupt shards, detached results, and prior immutable outputs. No broad consumer/parser/transport suite was replayed.

The single added association test requires an external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map34_explicit_association
```

Adjust only local paths in the example layout and rederive through the shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map34-static-closure-layout.example.json --maps 34 --output /tmp/map34-static.json
sha256sum /tmp/map34-static.json
```

Expected SHA256 `e010b87ce2c8caa1b0d3213d0c7faf434cb8c87eec854b0ebdca04b42e6c6ee6`; integration reproduced the report byte-for-byte. No original GS/Lua, Unity importer, Host/gameplay, GPU or user-computer execution. Parent remains sole Git writer.
