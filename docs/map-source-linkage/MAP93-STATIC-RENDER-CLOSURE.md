# Map93: bounded static source and animation closure

Map93 (`10093_huiningfu`) was selected using existing per-map inventories and animation-aware cost estimates:612 uncached direct GUIDs+460 textures,7 clips,59,698 visible tile cells. Only this selected22,832,719-byte map payload was recovered. It declares1,183 source payload paths; no candidate-wide asset crawl occurred.

## Exact evidence and scope

At Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`, all1,183 payloads and1,181 applicable metadata files are verified.695 Sprite→texture edges,11 serialized ordered tile arrays and7 default-state controller/clip/frame chains match source/export data. Missing/invalid/unknown/mismatched dependencies and source-null texture cases are zero.111 MeshRenderers are disabled; no external disabled material GUIDs were found. Only built-in sprite material is exported.

460 independent NEW PNG byte witnesses (31,313,586 bytes) at revision `c68294fadf3699c5e9892bf28839a628f893071d` match actual original bytes. No shared single-download witness or large-file staging was required.106 source witnesses reuse verified cache bytes:4 same-path and102 content-SHA aliases, with separately pinned new source paths and actual metadata GUID verification. No basename inference or original scene duplication.

2,258 source/meta files were newly read. Two isolated `RemoteProtocolError: Server disconnected without sending a response` failures affected `Assets/Sprite/1830-9_0.asset` and `Assets/Texture2D/d大火焰-004.png`. Each succeeded on one bounded retry after confirming local absence; both exact Git/SHA identities match. All other source and460 converted PNG reads succeeded first-pass. No denial, rate-limit or transfer is pending.

This proves pinned converter-declared static dependency closure, not complete Unity scene semantics, original Addressables binding, new GS associations, shader/geometry/pixel equivalence or runtime/rendering readiness. No Unity/importer/Host/gameplay execution occurred. Original scene/payload limits and strict checker remain unchanged. Prior8 closed maps and map134's explicit partial material gate remain unchanged; this adds one closed set, not a repaired134 result.

## Reproduction prerequisites

Use the full repository with baseline `closure_audit.py`, `chunked_evidence.py`, `test_chunked_evidence.py`, `inspect_static_closure_scope.py`, prior catalogs, exact conversion/render manifests and map93 exported payloads. Python3 and existing offline PyYAML are required. Isolated deltas cannot reproduce the complete suite. Chunks remain <=128KiB; missing/corrupt declared chunks fail closed, only whole-bundle absence is optional.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map93_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python -m unittest discover -s tools/source-map-relations -p test_static_closure_scope.py
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map93 --output /tmp/map93-scope.json
```

`map93-decoded-scope-inspection.json` records logical/decoded hashes, lengths, schema/type and counts, plus an explicit URL/credential-marker scan (not a universal secret detector). Only JSON identities/dependency evidence is published, not original payloads.

For all35 parser/identity tests with no skips, the explicit fixture root must contain:
- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without original fixtures,9 integration tests may skip; skips or zero discovered tests are not full acceptance.
For complete static rederive, materialize2,364 original witness paths beneath the example external `unityRoot`, adjusting local paths only:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map93-static-closure-layout.example.json --maps 93 --output /tmp/map93-static-closure.json
sha256sum /tmp/map93-static-closure.json
```

Expected report SHA256: `0247d1cbded29df2d6afe1f1952fa570833b485ded6111f3876207fbb3ed9438`. The packaged-shard strict rederive exactly matches this frozen report. No source executable or signed URL is included.
