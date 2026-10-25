# Map38: animated static source closure

Map38 (`10038_kunlun`) had the lowest remaining direct uncached GUID count after
rehashing25/8/9/105/67 cache metadata:409. Its4 active Tilemaps contain1,775
visible cells and it has6 default-state animation chains. The exact5,849,964-byte
map payload revealed the larger recursive cost:1,139 source payload paths.
Only this one map was recovered; original scene bytes were reused, not duplicated.

At Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`, all1,139 payloads
and1,137 applicable metadata files are verified.633 Sprite→texture edges,
4 ordered scene tile arrays and all6 controller/default clip/frame chains match
the pinned converter output. There are no missing/unknown/mismatched edges or
source-null texture cells within the declared exported source dependency set.
No Addressables binding, GS association, runtime activation or render readiness
follows. Scripts, non-default animation behavior, lighting/audio, shader/material
and geometry/pixel equivalence remain outside this static evidence scope.

##481 independent texture witnesses plus1 shared payload

482 original texture identities are verified.481 Godot PNGs were independently
retrieved at NEW revision `c68294fadf3699c5e9892bf28839a628f893071d` and compared
to actual original bytes. The remaining1,274,264-byte texture is an explicitly
shared payload: original `Assets/Texture2D/6-1_0.png`, GUID
`b391973748bae7642a187bdaee806aa4`, SHA256
`a63946154ab5c7819e093832fdb4487bdf9c4304ac03518de883960f68431c3c`, Git blob
`e19f3747241a063275c987cd7a618fb67540b5f6`.

Its exact base64 file fetch returned empty content plus its Git identity. Parent
recovered that existing NEW blob through authentic Contents-directory metadata
of an unreferenced private diagnostic commit, with no new content upload, branch
or ref update, source-repository write, credential handling, or stored signed URL.
Original path/SHA and texture length were independently pinned; the same actual
payload satisfies those identities. This is one download, not two independent
network witnesses. Query evidence explicitly reports481 independent,1 shared,
482 verified, and `allConvertedPngPayloadsIndependentlyVerified=false`.
Sanitized provenance: `map38-shared-payload-provenance.json`.

All2,271 small source/meta reads and481 converted PNG reads succeeded first-pass.
4 original witnesses were reused; the large shared witness completes2,276 source
files. There were no permission denials or rate-limit failures. Nothing was
activated or executed in Unity, the importer, Host or gameplay.

## Bounded additive configuration and reproduction

The map38 bundle uses existing128KiB chunk transport. Whole-bundle absence is
optional; any missing/corrupt declared component fails closed. Prior25/8/9/105/67
catalogs and query rows remain unchanged, including original null/shared evidence.
Original scene and renderer-payload budgets were not changed.

Use a full repository checkout containing baseline tools (`closure_audit.py`,
`chunked_evidence.py`, `test_chunked_evidence.py`), all prior source catalogs,
original conversion/render manifests and map38 exported payloads. Python3 and the
existing offline PyYAML dependency are required. An isolated delta is insufficient.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map38_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
```

For all31 parser/identity tests without skips, the explicit fixture root requires:

- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without them, normal repository-only tests may
skip5 optional integration checks; skipped or zero tests are not a full pass.
Recorded results:31 tests/0 skips,21 transport tests,all10 query verifiers PASS.

For full static re-derivation, materialize the2,276 exact original source paths
under the example layout's external `unityRoot` (adjust that local input path):

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map38-static-closure-layout.example.json --maps 38 --output /tmp/map38-static-closure.json
```

Source/converted receipt indexes and the existing explicit scene-association index
are SHA-pinned. No basename or numeric-ID association is inferred. Re-derivation
through the shipped shards exactly matches the frozen report. Original bytes are
not included in this config bundle; no backup was reuploaded in this work.
