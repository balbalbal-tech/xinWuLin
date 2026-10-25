# Map29: verified declared bytes, authored-inactive Tilemap boundary

Exact source revision `10997606fbcb870f23762487239e6a5fa9f7db72` and converted revision `c68294fadf3699c5e9892bf28839a628f893071d` remain pinned. All 1,621 original payloads + 1,619 metadata files are verified.657 independent NEW PNG witnesses (17,448,947 bytes) match actual original bytes; no shared transport was needed.8 default animation chains,17 ordered tile arrays and933 Sprite→texture edges match.507 cache reuses (5 same-path,502 exact-content aliases) preserve original paths; all2,733 new source reads and657 converted reads succeeded first-pass.

## Exact initial-state distinction, not weakened closure

The unchanged strict `declaredRenderingSourceDependenciesByteClosed` gate remains **false** because10 Sprite GUIDs in a serialized tile array have no verified metadata in the converter-declared source set. The immutable3,240-row source index is not expanded or rewritten.

All10 exact GUIDs occur in original scene Tilemap fileID7755 / GameObject54 (`草-1`). Actual source `m_IsActive: 0` and exported `active:false` agree:14,297 serialized source cells,0 exported rendered cells. The GUIDs are absent from exported spriteFrames. They are therefore classified as **authored-inactive Tilemap dependencies**, not asserted missing bytes for current-active rendered content. This is **serialized initial-state evidence only**; no claim is made that runtime can never activate this layer.

A bounded exact-GUID lookup over already verified map source/meta indices found0 authoritative paths. No basename inference, broad crawl, guessed original path, replacement asset or supplementary fetch occurred. No source-wide file absence is claimed. Existing strict unknown-edge list is retained unchanged, and a mandatory hard-pinned companion exposes the initial-state scope through authoring queries. Missing/corrupt companion or declared chunks fail closed; only whole-bundle absence is optional.

Prior map outputs and null/shared/material limitations are unchanged. No full-scene semantics, original Addressables binding, GS mapping, shader/pixel equivalence, activation or render-ready claim is made. No Unity/importer/Host/gameplay or user-computer execution occurred. No original scene duplication or Git write by this lane.

## Reproduce with full inputs

Use the full checkout with baseline closure/chunk/scope tools, Python3 and existing offline PyYAML, prior catalogs, exact conversion/render manifests and map29 exported map/render payloads. Isolated deltas are insufficient. Existing128KiB chunk limits and original scene64MiB budget remain unchanged. The plain companion is covered by existing `/config/** -text` protection.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map29_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python -m unittest discover -s tools/source-map-relations -p test_static_closure_scope.py
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map29 --output /tmp/map29-scope.json
```

Decoded scope inspection records logical/decoded hashes, lengths, schema/type and counts. URL/credential-marker scan is explicit, not a universal secret detector. Only evidence JSON is published, not original payloads or signed URLs.

For all38 parser/identity tests without skips, the explicit fixture root must contain:
- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without originals,12 integration checks may skip; skipped/zero tests are not full acceptance. Materialize3,240 declared source witnesses under example external `unityRoot`, adjusting only local paths:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map29-static-closure-layout.example.json --maps 29 --output /tmp/map29-static-evidence.json
python tools/source-map-relations/rederive_map29_inactive_boundary.py --unity-root /path/to/original-unity --map-payload client/assets/maps/10029_yangzhou/map.json --output /tmp/map29-inactive-boundary.json
sha256sum /tmp/map29-static-evidence.json /tmp/map29-inactive-boundary.json
```

Expected report SHA256 `8023103838f4cf3d72a7aa1d9c6ca61536a1a91835bf1a9500274f18db00be18`; boundary SHA256 `59044a7d89dd9e559aa36ab486be099fcc97da082ac8206ba62a0cc5aece04eb`. The boundary rederive verifies actual scene activity/GUID references and declared metadata absence; its0 cached-path field refers to the separately documented frozen bounded lookup, not a new global search or global absence claim.
