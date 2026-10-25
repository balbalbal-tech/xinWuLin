# Map2: inactive instances are not absent assets

Adds one narrow declared exported-byte-closed set: 22 closed + 5 partial. No whole-scene semantics, shader/runtime binding, rendering acceptance, Addressables binding or runtime activation is established. Map35 exact-input adapter labels and all prior queries are unchanged.

4,694 original files (2,348 payloads + 2,346 metas), 82,173,344 bytes; zero supplements. All 1,070 converted PNG witnesses were independently fetched and equal actual original bytes; no shared transport or staging. Direct unchanged/default-budget audit verifies 19 clips, 4 tile arrays and 1,215 Sprite→texture edges.

All 6,464 serialized source sprite IDs are retained in map records; 6,460 are exported. The four omitted draw instances are enabled but their own GameObjects are inactive. Each retained map record is inactive. Their four exact original Sprite→PNG+metadata chains are verified and are also used by respectively 5, 6, 5 and 1 other active exported instances. Therefore these are omitted inactive **instances**, not missing or unconverted assets. No substitute is invented; no future-inactivity assumption is made. No null Sprite pointers or extra original texture paths. All 119 source meshes are disabled; this is serialized state, not runtime acceptance.

Both full boundary companions are mandatory hash-pinned gzip JSON under the existing `/config/** -text` protection. Queries expose compact facts plus exact detail-catalog paths/pins. Missing/corrupt declared companions or chunks fail closed; only the entire optional map bundle absent is accepted. All prior material/Tilemap partial gates remain false.

## Prerequisites and reproducible static checks

Python 3 plus existing PyYAML; complete previous published map configuration/tool tree; frozen `map2-source-recovery-20261025`, original and converted witness roots and map/render payloads; pinned conversion/render manifests and scene association index referenced by the frozen input layout. `$TOOLS` is the repository tools/source-map-relations path and `$REPO` the complete repository root. Run from the recovery workspace root, using new output paths rather than overwriting frozen files.

```sh
python "$TOOLS/closure_audit.py" --workspace "$PWD" \
 --input-layout map2-source-recovery-20261025/audit/input-layout.final.json \
 --maps 2 --output /tmp/map2-rederived.json
python "$TOOLS/verify_map2_original_witnesses.py" \
 --raw-root map2-source-recovery-20261025 --output /tmp/map2-original-review.json
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map2_explicit_association
python "$TOOLS/verify_map2_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map2_unified_passthrough.py" --root "$REPO"
```

Exact rederived audit SHA256: `d314baee0fd938e00fac227c77c08ff278036bd08a4a343b8ebdc19efdce1401`. Map64MiB, compressed4MiB, decoded64MiB and scene64MiB limits remain unchanged; no adapter is used. To rederive shipped shards, create a new layout with absolute source input paths and only replace sourceReceiptIndex/convertedReceiptIndex with the shipped logical paths under config/source-map-render-closure-map2, preserving both logical SHA pins. The bounded reader reconstructs declared <=128KiB parts.

The independent reviewer decodes all source-index schemas, rehashes actual original/PNG bytes, and rederives exact source hierarchy and the four reused asset chains. Known URL/credential-marker scans are scoped, not universal secret detection. No signed URLs, credentials or original raw payload duplicates are published. Selected new2/prior41 unified output equals the direct reader; 26 prior query objects are unchanged. Only the unified map-reader pin changes, preserving other views/pins. No broad gameplay or renderer tests are implied.
