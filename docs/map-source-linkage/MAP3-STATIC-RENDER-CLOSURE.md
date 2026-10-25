# Map3: exact declared source closure and one unified-reader pin update

Raw input report SHA256 `12d947ab284e393dc1a9ddaad1ab5a199a7b7f92300d1f319edb768a61275c21` is frozen under original Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72` and converted NEW revision `c68294fadf3699c5e9892bf28839a628f893071d`.

All 1,699 source payloads + 1,697 metadata files are Git/SHA/size verified.761 independently retrieved converted PNGs (19,762,434 bytes) match actual original bytes.909 Sprite→texture edges,5 ordered tile arrays and10 default animation chains match. Missing/invalid/unknown/mismatched declared dependencies are zero. Serialized and exported SpriteRenderer counts are both972, with0 exact null Sprite pointers.31 MeshRenderers are disabled; no external disabled material GUIDs were found. Only exact built-in Sprites/Default material is exported.

327 source witnesses were reused:4 same-path and323 exact-content aliases, with separate original path/GUID proof. All3,069 new source and761 converted reads succeeded first-pass; no shared single-download witness, retry, staging, rate limit or pending transfer. Original scene bytes were not duplicated.

The unchanged strict checker reports byte closure only for this pinned declared set. Aggregate becomes11 closed +3 partial sets; all prior13 map outputs/limits remain unchanged. No full scene semantics, original Addressables binding, GS association, shader/pixel equivalence, rendering readiness or activation is claimed. No Unity/importer/Host/gameplay/user-computer execution occurred. Parent alone publishes Git.

## Unified entry reconciliation

`tools/source-configuration-query/query.py` changes exactly one PINS value: the map reader SHA256 becomes `c5875562924d24f6853bdc69ad5f25eb92c8de29616bfa9272c350bdf7c1d12e`. All other pins and behavior text remain byte-identical. No transitive imports were introduced. Existing code/config `-text` protections apply; no attribute edits are needed.

Selected new map3 and prior map29 results through the unified entry exactly equal the direct map-reader payloads. Map29 retains its authored-inactive dependency scope and false gate. No other consumer was replayed.

## Focused reproduction

Use the full repository, Python3, existing offline PyYAML, baseline closure/chunk/scope tools, prior catalogs, exact conversion/render manifests and selected map3 payloads. Isolated deltas are insufficient. All chunks remain <=128KiB; parser/transport bounds are unchanged. No new plain companion is required by the reader.

```sh
python tools/source-map-relations/verify_map3_static_closure.py --config-root config
python tools/source-map-relations/verify_map3_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map3 --output /tmp/map3-scope.json
```

The first verifier checks new-map counts, optional whole-bundle absence, missing/corrupt chunks, detached query results and all13 previous map outputs. The second checks only new3/prior29 unified pass-through. Decoded scope evidence records logical/decoded hashes, schema/type, lengths/counts and an explicit URL/credential-marker scan (not a universal secret detector).

The new explicit scene-association test needs `MAP_CLOSURE_FIXTURE_ROOT` containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest test_closure_audit.Parser.test_map3_explicit_association
```

Targeted checks only were rerun; unchanged broad parser/transport/all-consumer suites were not replayed. Explicit missing association fixture fails.

For source-byte rederive, materialize3,396 declared source witness paths beneath the example external `unityRoot`, adjusting local paths only:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map3-static-closure-layout.example.json --maps 3 --output /tmp/map3-static-closure.json
sha256sum /tmp/map3-static-closure.json
```

Expected report SHA256: `00a6c1a6f123bffe504275cfdb10aeb0c932b5836e677aa48ac796eee3ded6f3`. The packaged-shard strict rederive is byte-exact. Original payloads and signed URLs are not published.
