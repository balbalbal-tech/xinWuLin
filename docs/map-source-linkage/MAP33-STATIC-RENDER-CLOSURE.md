# Map33: declared-set byte closure, not semantic repair

Frozen raw report SHA256 `a863eee6eec6eb58e16a368b536d717adf90931cf158b4b3894176e0e261f5a2` supplies the input authority. Original Unity revision: `10997606fbcb870f23762487239e6a5fa9f7db72`; converted NEW revision: `c68294fadf3699c5e9892bf28839a628f893071d`.

All 1,267 original payloads + 1,265 metadata files match their exact declared source identities. The unchanged checker verifies 9 default animation chains, 13 ordered tile arrays and 729 Sprite→texture edges, with no missing/invalid/unknown/mismatched declared edges. Its `declaredRenderingSourceDependenciesByteClosed` is true for this narrow pinned set. Aggregate becomes 10 such closed sets + 2 partial sets; 134/107 limitations remain unchanged. This is not full scene semantics, shader/pixel equivalence, original Addressables binding, GS mapping, rendering readiness or activation.

## Preserved source distinctions

- Renderer 10810, GameObject 3758 (`2435-2`), has exact `m_Sprite: {fileID: 0}`; enabled=1, locally active=1, no exported draw. This is a null Sprite pointer, not a null texture. No hierarchy activation or replacement is inferred.
- Serialized source has 4,676 SpriteRenderers: 1 null + 4,675 nonnull. Exported SpriteRenderer statistic is 4,674, not the serialized count.
- The declared set retains 505 texture paths versus 504 exported texture declarations. Exact Sprite `Assets/Sprite/2506-1.asset` → Texture `Assets/Texture2D/2506-1.png` belongs to renderer 13341 / GameObject 4684; enabled=1, locally active=0, no exported draw. It is retained, not discarded or activated.
- Only exact built-in Sprites/Default material is exported. No original builtin shader implementation or shader execution is claimed.

Existing authoring queries surface these null/unexported boundaries via mandatory hard-pinned companions. Missing/corrupt companions fail closed whenever the map33 bundle exists; whole-bundle absence remains optional. Prior 11 map queries are unchanged, including their original null/shared/material limits.

## Independent versus shared PNG provenance

504 converted PNG identities (33,919,799 bytes) match original bytes: **503 independently retrieved + 1 shared payload**, not 504 independent downloads. `allConvertedPngPayloadsIndependentlyVerified=false`, while `allConvertedPngPayloadsVerified=true`.

Large `Assets/Texture2D/22-1.png` is 2,418,882 bytes, SHA256 `48b2bcc0dc69f70a344d52b502e7bc8a5485e9748b10557a05d4bce5a78d074c`, Git blob `ce7cfed58925d672f23a137da0f4731601b004a8`. Original and NEW path identities independently name that blob, but bytes were downloaded once through parent-authorized existing-blob staging at unreferenced NEW commit `213389fc9b497588e91c1c428535f03816de668d`. No branch/source-repository update or separate-download claim.

136 cache reuses (3 same path + 133 exact-content aliases) preserve distinct declared original paths. The recovery report records one local argument-length failure before writing, bounded repeated reads after that known local failure, binary adapter/1,000-entry limits, and final shared transport. It does not recast those limits as source absence or permission denial. No transfer remains pending. Original scene bytes were reused, not duplicated. No Unity/importer/Host/gameplay or user-computer execution occurred; parent alone writes Git.

## Reproduce

Use the full checkout, Python3, existing offline PyYAML, baseline closure/chunk/scope tools, prior catalogs, exact conversion/render manifests and map33 exported inputs. Isolated deltas are insufficient. Existing 128 KiB chunk and parser budgets are unchanged. Plain companion files are protected by the existing `/config/** -text` rule.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map33_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python -m unittest discover -s tools/source-map-relations -p test_static_closure_scope.py
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map33 --output /tmp/map33-scope.json
```

Decoded scope inspection records logical/decoded hashes, schema/type, lengths and record counts. Its URL/credential-marker scan is explicit, not a universal secret detector. No original payload or signed URL is published.

For all 37 parser/identity tests without skips, the explicit fixture root must contain:
- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without originals, 11 integration tests may skip; skipped/zero tests are not a full pass. Materialize 2,532 original witness paths under the example external `unityRoot` and adjust local layout paths:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map33-static-closure-layout.example.json --maps 33 --output /tmp/map33-static-closure.json
python tools/source-map-relations/rederive_map33_source_boundaries.py --unity-root /path/to/original-unity --rendering client/assets/maps/10033_mingjiao/rendering.json.gz --map-payload client/assets/maps/10033_mingjiao/map.json --output-dir /tmp/map33-boundaries
sha256sum /tmp/map33-static-closure.json /tmp/map33-boundaries/*.json
```

Expected report SHA256: `bfd777d59676002662511ba7b70f9cdc44350322d45b958cf3e836b1f406cae3`; null companion: `e93ed75b480b4a2d65cc457df0a9cca26faa0a7f1b4049e111ef95f2502e8b17`; unexported companion: `55419f910509aaf5707707ef10f225f8ea837e29e52e4980759f156a2d99d0ea`. All rederive byte-exactly from pinned inputs; no source executable is run.
