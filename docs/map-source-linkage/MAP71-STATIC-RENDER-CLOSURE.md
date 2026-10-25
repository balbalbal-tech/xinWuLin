# Map71: lower recursive-cost static source closure

Map71 (`10071_dalifu`) was selected using existing scene and conversion manifests,
not a bulk download of candidate payloads. After rehashing prior cache metadata,
the cost proxy was462 uncached direct GUIDs+223 textures≈685, with zero animation
clips (no unknown frame expansion),8 active Tilemaps and30,207 visible cells.
The next proxy was map86≈720 plus2 animation clips. The exact15,534,274-byte map71
payload then confirmed689 source paths. Only map71 was recovered.

## Verified byte/dependency evidence

At Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`, all689 source
payloads and687 applicable metadata files are verified.452 Sprite→texture edges
and8 ordered scene tile arrays match the original/exported data. There are no
missing/unknown/mismatched edges or source-null texture cells within this declared
source set.325 serialized MeshRenderers are disabled; no disabled nonbuiltin
material GUIDs were found. No animations are declared for this map.

223 NEW PNG witnesses (8,954,250 bytes) were independently fetched at revision
`c68294fadf3699c5e9892bf28839a628f893071d` and matched actual original bytes.
No large-file staging or shared single-download witness was required.
All1,331 small original source/meta reads and223 PNG checks succeeded first-pass,
with no permission denials or rate-limit failures.

## Exact-content cache reuse, not basename inference

45 source witnesses were reused:4 exact-path witnesses and41 PNG payloads whose
bytes were already verified under other original paths. The new exact map payload
independently pins each new original path/SHA. Actual cached bytes were rehashed,
new metadata was fetched and actual GUID relationships checked. No name matching
or numeric map-ID inference substitutes for identity. Per-file evidence is in
`map71-cache-reuse-evidence.json`. Existing original scenes were symlink-reused,
not duplicated. No raw original/converted PNG bytes are added to this config bundle.

## Scope and existing consumer

This proves the pinned converter-declared static source set, not whole Unity scene
behavior, original Addressables binding, GS association, shader/material/geometry
or pixel equivalence, rendering acceptance or runtime readiness. No Unity/importer,
Host or gameplay code ran; no map was activated or backup reuploaded.
The additive map71 bundle uses the existing128KiB chunk format. Whole-bundle absence
is optional; partial/corrupt components fail closed. Prior six map queries/catalogs,
including original null/shared-payload limitations, remain unchanged. All byte and
parser limits remain unchanged.

## Reproduction prerequisites and commands

Use a full repository checkout with baseline `closure_audit.py`,
`chunked_evidence.py`, `test_chunked_evidence.py`, prior source catalogs, exact
conversion/render manifests and map71 exported payloads. An isolated delta is
insufficient. Python3 and existing offline PyYAML are required.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map71_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
```

For all32 parser/identity checks with no skips, the explicit fixture root must
contain the exact prior inputs at these relative paths:

- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

An explicit missing fixture fails. Ordinary checkout-only runs without fixtures
may skip6 optional integration checks; skips or zero tests are not a full pass.
Recorded results:32 checks/0 skips,21 transport checks,all11 query verifiers PASS.

For full static re-derivation, materialize the1,376 source witness paths beneath
the example's external `unityRoot`, adjusting only that local input path:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map71-static-closure-layout.example.json --maps 71 --output /tmp/map71-static-closure.json
```

Receipt indexes and existing explicit scene associations are independently pinned.
Re-derivation through the shipped shards equals the frozen report exactly.
