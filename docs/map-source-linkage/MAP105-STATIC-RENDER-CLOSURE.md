# Map105: bounded static source closure

Map105 (`10105_huashan`) was selected from the remaining exact scene inventory:
lowest missing direct dependency count (201), with7 active Tilemaps and5,183
visible tile cells. Only this map was recovered. No maps were activated, no GS
associations added, and no Unity/importer/gameplay code executed.

318 original source payloads and316 applicable metadata files are verified at
Unity revision `10997606fbcb870f23762487239e6a5fa9f7db72`;197 Sprite→texture
edges and7 ordered scene tile arrays match the pinned converter export. All113
original texture identities are verified, with zero missing/unknown/mismatched
edges in the declared source set. There are no declared source-null texture cells
for this map; this is not whole-scene/rendering/runtime acceptance.

## One shared payload, not two independent downloads

112 converted PNG witnesses were independently retrieved at NEW revision
`c68294fadf3699c5e9892bf28839a628f893071d`. The remaining1,365,322-byte PNG
is an honestly shared witness: original `Assets/Texture2D/21-1.png`, texture GUID
`f79c0e20998a95048b8188db16973f66`, SHA256
`caa006e7fa9c32ae0976cdcb3d6b68c1e94ec2e5ca26c4c723d61a0b2df70cef`.
It is actively used by Sprite draw3494/name21-1, not an unused optional asset.

Small-file base64 returned empty for this large file; exact file/Git-data fetch
rejected non-UTF8 payloads and directory listings stopped at1,000 entries. Those
were transfer limits, not permission denial or source absence. Parent recovered
the already-existing NEW Git blob through an unreferenced diagnostic commit and
its authentic Contents-directory download metadata. No source repository changed,
no branch/ref changed, no new payload uploaded, and no signed URL persisted.

Original source path/SHA and texture length were independently pinned by original
converter declarations; actual recovered bytes match those and Git blob
`405ab36e557ebcee8b7f8037b4efaca6cd5033fb`. This same physical payload was reused
as the original-byte witness. The query explicitly reports112 independent plus1
shared witness,113 verified converted identities, and
`allConvertedPngPayloadsIndependentlyVerified=false`. It never claims two network
downloads. Sanitized transport provenance is in `map105-shared-payload-provenance.json`.

## Consumer and reproduction

The additive `source-map-render-closure-map105` bundle uses the existing bounded
128KiB shard loader. Existing25/8/9 query rows and logical pins are unchanged.
Whole-bundle absence is optional; partial/corrupt declared components fail closed.
Original scene and renderer-payload limits were not changed.

From a full repository checkout with baseline tools/configs assembled:

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map105_static_closure.py --config-root config
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map105-static-closure-layout.example.json --maps 105 --output /tmp/map105-static-closure.json
```

The explicit fixture root must contain the two exact original fixture inputs
listed in `MAP9-STATIC-RENDER-CLOSURE.md`. When provided, missing fixtures fail;
without it, ordinary repository-only runs may skip3 optional integration tests.
Recorded local validation:29 parser/identity tests with no skips,21 transport
tests, all query regressions, and exact report re-derivation through shipped shards.
The final audit command needs source witnesses in the example's external root.
