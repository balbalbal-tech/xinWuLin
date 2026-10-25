# Map14: exact empty inactive Tilemap retained

Adds one narrow declared exported-byte-closed set: 23 closed + 5 partial. No full source semantics, shader/runtime binding, Addressables binding, rendering acceptance or activation is claimed. Prior map35 retains its explicit exact-input adapter labels; this map uses unchanged default budgets.

5,148 original files (2,575 payloads + 2,573 metas), 74,904,562 bytes; no material supplements. All 1,100 independent converted PNGs (31,017,691 bytes) match actual original bytes. Zero shared transport/staging or recorded retrieval failures. The strict audit verifies 15 clips, 9 tile arrays and 1,429 Sprite→texture edges. All 4,423 source/map/export sprite IDs agree; no null or extra-original texture paths. All 36 meshes are disabled, one own GameObject locally inactive.

Nine source Tilemaps and renderer components are retained as map records; eight enabled/hierarchy-active IDs exactly equal exported Tilemap draw IDs. Tilemap15102 / Renderer15093 / GameObject40 is locally inactive and retained inactive. Its source cells, animated cells and tile asset/sprite/matrix/color/instantiation arrays are empty. Its Tilemap has zero GUID edges and renderer no nonbuiltin GUID edges. The retained map record is empty too. This is not silently dropped cells or an absent-asset gap, nor proof that the object can never be populated or activated later.

The mandatory gzip companion contains exact source object snippets, hashes, serialized parent-chain evidence and retained-record data. The query verifies its hash/scope and exposes a detail catalog; it does not synthesize replacements. Missing/corrupt companion or declared shards fails closed; only whole-bundle absence is optional. Existing `/config/** -text` protects byte pins.

## Reproduction prerequisites

Python 3, existing PyYAML, full prior published map config/tools, frozen `map14-source-recovery-20261025` and actual original/converted witness roots, pinned map/render payloads, conversion/render manifests and scene association index referenced by its layout. `$TOOLS` is repository tools/source-map-relations; `$REPO` is the complete repository root. Run from recovery workspace root and write new output files, not frozen inputs.

```sh
python "$TOOLS/closure_audit.py" --workspace "$PWD" \
 --input-layout map14-source-recovery-20261025/audit/input-layout.final.json \
 --maps 14 --output /tmp/map14-rederived.json
python "$TOOLS/verify_map14_original_witnesses.py" \
 --raw-root map14-source-recovery-20261025 --output /tmp/map14-original-review.json
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map14_explicit_association
python "$TOOLS/verify_map14_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map14_unified_passthrough.py" --root "$REPO"
```

Exact rederive SHA256: `fd4dcbec8be55c20dae77c2b6775cad5297a58f770e2012ef15ce65ef367d69c`. Original map64MiB/compressed4MiB/decoded64MiB/scene64MiB limits remain unchanged. To check shipped shards, make a new layout using absolute source paths and change only sourceReceiptIndex/convertedReceiptIndex to the shipped logical paths under config/source-map-render-closure-map14, preserving their logical SHA pins. Bounded parts are <=128KiB.

All witness schemas/actual original bytes/actual PNGs and the exact empty Tilemap/source hierarchy are independently reviewed. Known URL/credential scans are scoped, not a universal secret detector. No signed URLs, credentials or complete raw source payload duplicates are published. New14/prior2 unified queries equal direct outputs; 27 previous query objects unchanged. Only the unified map-reader SHA changes; all other views/pins remain intact. No broad runtime/gameplay/renderer testing is represented.
