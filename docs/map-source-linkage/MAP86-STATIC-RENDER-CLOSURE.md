# Map86: bounded static source and animation closure

Map86 (`10086_yanmenguan`) was selected using existing per-map inventories,
conversion manifests and prior verified caches:467 uncached direct GUIDs+253
texture declarations≈720, with2 clips. Other remaining proxies exceeded1,037
with5+ clips. No bulk candidate payload download was performed. The exact
12,421,586-byte map payload confirmed739 source paths, including the limited
animation-frame expansion. This one map has8 active Tilemaps/34,424 visible cells.

## Verified source evidence

At Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`, all739 payloads
and737 applicable metadata files are verified.468 Sprite→texture edges,
11 serialized ordered tile arrays (including inactive arrays) and2 default-state
controller/clip/frame chains match source/exported data. No missing/unknown/
mismatched dependencies or source-null textures remain in the declared source set.
126 MeshRenderers are disabled; no external disabled material GUIDs were found.

253 independent NEW PNG byte witnesses (10,778,847 bytes) at revision
`c68294fadf3699c5e9892bf28839a628f893071d` match actual original bytes. No
shared single-download witness or large-file staging was required.
1,452 source/meta files were newly read. One exact read of
`Assets/Sprite/304_2_6.asset` returned `RemoteProtocolError: Server disconnected
without sending a response`; after confirming no local payload, one bounded
retry succeeded and its Git/SHA identity verified. This was not a permission denial
or rate limit. All remaining reads and253 converted PNG checks succeeded first-pass.
No transfer remains pending.

24 verified source witnesses were reused:4 exact-path witnesses and20 PNG payloads
already present under other original paths. New source path/SHA declarations are
independently pinned, cached bytes rehashed, and actual new metadata/GUID edges
verified. `map86-cache-reuse-evidence.json` records each identity; no basename
inference is used. Original scene bytes were symlink-reused, not duplicated.

## Scope and consumer compatibility

This is pinned converter-declared static dependency closure, not whole-scene
semantics, original Addressables binding, new GS association, shader/material,
geometry/pixel equivalence, rendering acceptance or runtime readiness. No Unity,
importer, Host or gameplay execution occurred. No map was activated, Git written,
or backup uploaded by this lane.
The additive map86 bundle uses existing128KiB chunks with strict bounded reassembly.
Only whole-bundle absence is optional; missing/corrupt components fail closed.
Prior seven closure rows/pins and original null/shared limitations remain unchanged.
Parser/scene/renderer-payload budgets were not changed.

## Reproduction prerequisites

Use a full repository checkout with baseline `closure_audit.py`,
`chunked_evidence.py`, `test_chunked_evidence.py`, prior source catalogs, exact
conversion/render manifests and map86 exported payloads. Isolated deltas are not
sufficient. Python3 and the existing offline PyYAML dependency are required.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map86_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
```

For all33 parser/identity tests without skips, the explicit fixture root must
contain these exact prior inputs:

- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Checkout-only runs without original fixtures may
skip7 integration checks; skips or zero discovered tests are not a full pass.
Recorded results:33 tests/0 skips,21 transport tests,all12 query verifiers PASS.

For complete static re-derivation, materialize the1,476 original witness paths
beneath the example layout's external `unityRoot` (adjust that local path):

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map86-static-closure-layout.example.json --maps 86 --output /tmp/map86-static-closure.json
```

Receipt indexes and explicit scene associations are SHA-pinned. Shipped-shard
re-derivation exactly matches the frozen report. Original payload bytes and signed
URLs are not included in this configuration bundle.
