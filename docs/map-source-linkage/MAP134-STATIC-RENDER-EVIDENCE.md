# Map134: verified bytes, unresolved material closure

Map134 (`10134_wulingmeng`) was selected from existing inventories:571 uncached direct GUIDs +466 texture declarations,5 clips and75,356 visible tile cells. Other close candidates had more animation expansion risk. Only this selected29,371,143-byte map payload was fetched; it declared1,169 source payloads.

## Verified and unresolved

All1,169 original payloads and1,167 applicable meta files match exact pinned source identities.677 Sprite→texture edges,6 serialized ordered tile arrays and5 default controller/clip/frame chains match.466 independently fetched NEW PNG witnesses (27,186,864 bytes) match actual original bytes. No shared/staged single-download PNG witness was used. Missing, invalid, unknown edges and identity mismatches are zero; source-null textures are zero.

**`declaredRenderingSourceDependenciesByteClosed` remains false.** The existing checker rejects17 non-builtin exported materials; it was not changed or whitelisted. All17 exact material paths and metadata were then recovered: actual GUIDs link to `Assets/Shader/UnlitTransparent.shader` via GUID `90273b91ae034497a243136ba05af062`. The824-byte original shader and matching metadata are verified, and its name matches exported `Unlit/Transparent`. It includes `UnityCG.cginc`, an editor-toolchain dependency outside this recovered set. Identity proof is not shader behavior/equivalence proof. `map134-material-evidence.json` lists exact paths/GUIDs;43 supplemental receipts include34 material files,8 inspected shader meta files and1 proven shader. No shader was executed or rendering behavior implemented.

134 MeshRenderers are disabled. Their separate excluded external material GUID `b5ad548edd13f1542a34ebf130f2f4d5` is not claimed resolved. All prior8 closed-map rows remain unchanged; aggregate reports8 closed sets plus1 partial inspected set, not9 closed sets.

38 witnesses reuse verified cache bytes:4 same-path and34 exact-content aliases. New path/SHA declarations and actual metadata GUIDs are independently checked; no basename inference.2,298 source reads were needed. One transient `RemoteProtocolError: Server disconnected without sending a response` for `Assets/Texture2D/fangzi_015.png` succeeded on one bounded retry after local absence check. All other reads,34 material reads,8 shader metadata reads,1 shader read and466 converted PNG reads succeeded first-pass. No permission denial, rate-limit or transfer remains pending.

No Addressables binding, GS association, activation, geometry/pixel equivalence or render-ready claim is made. Original scene64MiB and small-data budgets are unchanged. No Unity/importer/Host/gameplay execution, Git write or user-computer action occurred.

## Reproduce with full prerequisites

Use the full repository (not isolated delta), Python3 and existing offline PyYAML dependency, baseline `closure_audit.py`, `chunked_evidence.py`, `test_chunked_evidence.py`, prior source catalogs, exact conversion/render manifests and selected exported payloads. Chunks remain <=128KiB with unchanged bounded reassembly. Only entire bundle absence is optional; missing/corrupt declared pieces fail closed.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map134_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python -m unittest discover -s tools/source-map-relations -p test_static_closure_scope.py
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map134 --output /tmp/map134-scope.json
```

The small `map134-decoded-scope-inspection.json` records each logical/decoded SHA256, byte length, schema/type and record count, plus explicit URL/credential-marker scan. The scan is not a universal secret detector. No raw original payloads are published. The inspector only decodes JSON evidence and does not execute it.

For all34 parser/identity checks with no skips, `MAP_CLOSURE_FIXTURE_ROOT` must contain:
- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without materialized originals,8 integration checks may skip; skips or zero discovered tests are not a full pass.
For exact static rederive, materialize2,336 declared source witnesses beneath the external example `unityRoot`; adjust only local paths in the example layout:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map134-static-closure-layout.example.json --maps 134 --output /tmp/map134-static-closure.json
sha256sum /tmp/map134-static-closure.json
```

Expected report SHA256: `88243f085cdb1df56bdceb1ac0641c123750ecb9e06529c351ec0468b5596fc0`. Shipped-shard rederive matched exactly, including the false closure gate. Supplemental material identity receipts are separate, not silently added to the pinned converter source declaration.
