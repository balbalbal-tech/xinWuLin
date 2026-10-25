# Diagnostic map9: exact static source dependency closure

689 original payloads and 687 applicable metadata files are byte-verified at
Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`. All187 original PNGs
match independently decoded Godot PNG bytes at NEW revision
`c68294fadf3699c5e9892bf28839a628f893071d`. This is the existing converter-declared
source set, not whole-scene/runtime/rendering acceptance. No maps were activated,
no GS associations added and no original code executed.

The exact19,289,780-byte map payload supplies689 source paths and hashes.
1371 additional exact-path files were retrieved;5 verified prior files reused
without duplicating original scene bytes. There were no transfer failures,
permission denials or rate-limit events. No signed URLs are retained.

## Original null cell is not repaired by byte closure

Scene Tilemap4429 at cell[46,55,0] references sprite index13 / tile index1.
Original `Assets/Sprite/Sprite.asset`, GUID`0876737202271e945934fbbd6aef4d02`,
has texture fileID0 in both render and atlas data. The tile asset uses the
original builtin deadbeef sentinel. Exact source bytes and scene indices prove
this is preserved original null data, not a missing downloaded PNG. No replacement
was invented. Query evidence explicitly exposes `sourceSemanticLimitations`:
`tilemapSourceSemanticallyComplete=false`, despite verified byte closure.

405 Sprite→texture edges and18 ordered scene tile arrays were checked. There are
no missing/invalid/mismatched/unknown edges within scope. No Addressables key to
physical-scene binding, material/shader/render parity or runtime behavior is proven.

## Small transport and existing consumer

`config/source-map-render-closure-map9` is an additive independently pinned bundle.
Its logical catalogs use the existing strict128KiB-chunk transport. Published25/8
catalog bytes/pins are unchanged; existing map-authoring queries now expose map9
through `sourceStaticClosureEvidence`. Whole-bundle absence is optional; any
missing/corrupt declared component fails closed. Ordinary queries omit bulky
identity/edge arrays and retain a pinned full-catalog pointer.

Reproduce from repository root (Python3 and existing offline PyYAML prerequisite):

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map9_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p 'test_closure_audit.py'
python -m unittest discover -s tools/source-map-relations -p 'test_chunked_evidence.py'
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map9-static-closure-layout.example.json --maps 9 --output /tmp/map9-static-closure.json
```

The last command requires original source witnesses in the example's explicitly
configured external root; adjust that local input path only. Existing NEW map,
render and conversion manifests provide independent fixed hashes. New requested
map IDs require exact entries in the SHA-pinned prior scene linkage index; no
numeric or basename identity inference is accepted. All parsing bounds remain
unchanged: original scene64MiB, current map9 payload64MiB. The separately discussed
map35 offline128MiB budget was not needed or applied here.

### Full fixture reproduction versus ordinary repository tests

The parser suite includes optional original-source fixture integration checks.
A normal repository checkout without those external witness inputs intentionally
skips them; this does not mean they passed. The recorded no-skip run used the
materialized cloud witness workspace. To reproduce it with the updated test suite,
set an explicit local fixture root:

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace \
  python -m unittest discover -s tools/source-map-relations -p 'test_closure_audit.py'
```

Required relative fixture paths beneath that root are
`map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
and `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`.
They must be the prior exact verified bytes. The published transport test module
`tools/source-map-relations/test_chunked_evidence.py` comes from the baseline
25/8 sharded bundle; assemble baseline files plus this overlay before running its
21 tests. An isolated delta directory lacking that module can report zero tests,
which is not a valid transport-test pass.
