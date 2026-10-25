# Map67: one-map static source closure

Map67 (`10067_yurongfeng`) was selected after recomputing remaining direct GUID
coverage against the verified25/8/9/105 caches. It had the lowest remaining count:
296 uncached direct GUIDs, with3 active Tilemaps and1,821 visible tile cells.
Only this map was recovered; no additional map admission or GS binding follows.

472 original source payloads and470 applicable metadata files are byte-verified
at Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`.
The exact4,443,802-byte map payload supplies fixed source paths/hashes.
4 existing source witnesses were reused and938 exact-path source/meta files read.
171 independently fetched Godot PNG byte witnesses match actual original bytes
at NEW revision `c68294fadf3699c5e9892bf28839a628f893071d` (14,394,531 bytes).
All transfers succeeded first-pass; no large-file staging, denials, signed URL
persistence, or source-repository writes occurred. Original bytes are not copied
into this configuration-only bundle.

The strict checker verifies291 Sprite→texture edges and3 ordered scene tile
arrays, with zero missing/unknown/mismatched dependencies in the declared set.
There are no source-null texture cells. All64 serialized MeshRenderers are disabled;
two nonbuiltin mesh GUIDs resolve through actual metadata to original mesh bytes.
No disabled external material GUIDs were found. These facts do not establish
whole-scene semantics, Addressables binding, shader/material/pixel equivalence,
script behavior, rendering acceptance or runtime readiness. No game test ran.

## Existing query and bounded transport

The additive `source-map-render-closure-map67` bundle uses the existing strict
128KiB chunk transport. All25/8/9/105 query rows and catalog pins are unchanged,
including map9's original null cell and map105's explicitly shared PNG witness.
Whole-bundle absence is optional; missing/corrupt declared components fail closed.
No parser/scene/renderer-payload bounds changed. Ordinary authoring queries retain
compact evidence and a pinned pointer to the complete identity/edge snapshot.

## Reproduction prerequisites

Use a full repository checkout with the already-published source-query tools,
`chunked_evidence.py`, `closure_audit.py`, `test_chunked_evidence.py`, all prior
source catalogs, original conversion/render manifests and map67 exported payloads.
An isolated delta directory is insufficient. Python3 and the existing offline
PyYAML installation are required; no installation/network step is part of checks.

Pure configuration/transport checks from repository root:

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map67_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
```

For the full30 parser/identity tests without skips, materialize the prior exact
fixture inputs beneath an explicit local workspace root:

- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

An explicitly configured missing fixture fails. Without the explicit root,
ordinary repository-only runs may skip4 optional original-input integration tests;
a skip or zero discovered tests is not a full-suite pass. Recorded local results:
30 tests,0 skips;21 transport tests;all9 query verifiers PASS.

For complete static re-derivation, materialize the942 source-witness files under
the example layout's `unityRoot` (relative to the layout file), preserving exact
original relative paths. Adjust only that local input root as appropriate:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map67-static-closure-layout.example.json --maps 67 --output /tmp/map67-static-closure.json
```

The source receipt index, converted receipt index and explicit scene-association
index are SHA-pinned; no basename or numeric-ID mapping inference is accepted.
Recorded re-derivation through the shipped shards equals the frozen report exactly.
