# Map12: exact original-only inactive asset

This completes static audit coverage of the original 29 recovered-scene denominator: **24 narrow declared exported-byte-closed + 5 partial**. It does not establish readiness for all 189 ResourceModel-linked maps, rendering, full source/scene semantics, Addressables binding or runtime activation. Partial sets 134/107/29/1/5 remain unchanged. Map35 retains its exact-input adapter labels; map12 uses default limits without an adapter.

6,838 original files (3,420 payloads + 3,418 metas), 118,413,405 bytes; no material/auxiliary supplements. All 1,405 converted PNGs (42,271,487 bytes) are independently retrieved and equal actual original bytes. No shared payload, staging, recorded failure or retry. Direct unchanged audit: 23 default clips, 8 Tilemap arrays, 1,813 Sprite→texture edges.

7,588 source/map sprite records versus 7,587 exported draws are reconciled by one exact enabled, own-GameObject-inactive instance: Renderer18420 / GO186 `1229-12`. Its serialized parent chain and retained inactive map record are verified. Assets/Sprite/1229-12_0.asset GUID3e15c62cd32245b4e94d2457000b812e points to Assets/Texture2D/1229-12_0.png GUIDa0b20485cd0b4354dada03425753247e. Sprite, PNG and both original metas are byte-witnessed. This asset has no active exported instance or converted texture/render mesh/sprite-frame declaration; no converted path or substitute is invented. The original texture count is 1,406, export count 1,405. Exact content-cache reuse preserves the distinct target path and actual backing receipts, not a second download claim. Zero null sprites; all 395 meshes disabled. No future inactivity or whole-scene completeness inference.

Mandatory gzip hierarchy and original-only asset companions are pinned under `/config/** -text`. Query outputs retain compact boundary facts/detail catalogs. Missing/corrupt declared shards or companions fail closed; only entire bundle absence is optional.

## Reproduction

Requires Python 3 plus existing PyYAML, complete prior published map config/tools, frozen map12-source-recovery-20261025 original/converted witnesses and payloads, and pinned conversion/render/association manifests referenced by its layout. `$TOOLS` is the repository tools/source-map-relations directory and `$REPO` the complete repository root. Run from recovery workspace root; outputs must be new writable files, not frozen inputs.

```sh
python "$TOOLS/closure_audit.py" --workspace "$PWD" \
 --input-layout map12-source-recovery-20261025/audit/input-layout.final.json \
 --maps 12 --output /tmp/map12-rederived.json
python "$TOOLS/verify_map12_original_witnesses.py" \
 --raw-root map12-source-recovery-20261025 --output /tmp/map12-original-review.json
MAP_CLOSURE_FIXTURE_ROOT="$PWD" PYTHONPATH="$TOOLS" python -m unittest test_closure_audit.Parser.test_map12_explicit_association
python "$TOOLS/verify_map12_static_closure.py" --config-root "$REPO/config"
python "$TOOLS/verify_map12_unified_passthrough.py" --root "$REPO"
```

Exact rederived audit SHA256: `75692cd05b72c82d3d2ba63e0c09237d6c29b22bf2d27dd7b207a4188d9711ad`. Default map64MiB/compressed4MiB/decoded64MiB/scene64MiB caps remain unchanged. To rederive shipped shards, create a new layout with absolute source inputs and change only sourceReceiptIndex/convertedReceiptIndex to shipped logical files under config/source-map-render-closure-map12, preserving their SHA pins. Bounded chunk parts remain <=128KiB.

Independent review fully decodes witness schemas, rehashes all original/actual PNG bytes and verifies the actual inactive source hierarchy and original-only Sprite→PNG/meta edge. URL/credential scans target known markers, not a universal secret detector. No signed URLs, credentials or complete raw payload duplicates are published. Selected new12/prior14 unified equality and 28 old query objects pass; only the unified map-reader pin changes. No broad game/render tests are implied.
