# Map107: exact source bytes with explicit material and null-pointer limits

Frozen recovery report SHA256 `7a22520ac97c054db899da81526228ab1ad1a01a22c7b90bd101b780921f78da` is the input authority. Original Unity revision is `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion evidence remains pinned to `c68294fadf3699c5e9892bf28839a628f893071d`.

All1,201 declared payloads and1,199 applicable metadata files are Git/SHA/size verified.504 independently retrieved NEW PNG witnesses (19,349,232 bytes) match actual original bytes.673 Sprite→texture edges,6 ordered tile arrays and6 default animation chains match. Missing/invalid/unknown declared edges and mismatches are zero.98 witnesses were cache-reused (3 same-path,95 explicit content-SHA aliases); no original scene duplication or inferred paths.

## Deliberately partial

`declaredRenderingSourceDependenciesByteClosed` stays **false**.146 exported draws use non-builtin material GUID `0dac6a059465c4a4a96fbc3065775fad`, exact path `Assets/Material/Snipaste_2023-09-15_11-18-58.mat`. Its actual shader GUID links to verified `Assets/Shader/UnlitTransparent.shader`. Material `_MainTex` GUID `779b09663d62cdd4abe18005d5b5085c` is absent from declared map textures and unresolved to original path/bytes; `UnityCG.cginc` is an unresolved external editor-toolchain dependency. Four supplemental material/shader files have a separate identity index; they do not silently extend the converter-declared source set or change the checker gate.

Bounded authoritative Texture2D tree discovery returned `Transport closed` twice, with no candidate listing obtained. Parent additionally reported no basename search results and one exact-name candidate metadata404 at the pinned revision. These observations do not prove global source absence. No alternate texture, guessed path, external include version or rendering implementation was substituted.

Exactly32 serialized SpriteRenderers contain `m_Sprite: {fileID: 0}`. This is a **null Sprite pointer**, not a Sprite with null texture. They are locally enabled/active and absent from exported draws; hierarchy activation is not inferred. The pinned companion evidence lists actual renderer/GameObject fileIDs and makes no replacement/completeness claim. Existing map-authoring query now surfaces compact null-pointer counts and material boundaries, with pinned detail path; both companions are mandatory whenever the107 bundle exists. Missing/corrupt companions fail closed.

Aggregate remains9 closed sets plus2 partial sets (134,107), not11 closed. Prior10 map queries remain unchanged, including134's material limit and9's original null-texture cells. No original Addressables binding, GS association, runtime activation, render-ready, shader/pixel equivalence or gameplay claim is made.

Recovery transport history:2 initially empty error responses had unavailable original reasons, plus1 explicit remote disconnect; bounded retries recovered exact bytes.504 converted reads had0 retries. The separate missing material-texture discovery remains unresolved. Do not recast unavailable error reasons as permission denials or absence. Source repositories were read-only; no Git writes, user-computer, Unity/importer/Host/gameplay execution occurred.

## Reproducible validation

Use a full checkout, Python3 and existing offline PyYAML dependency, baseline closure/chunk/scope tools, previous source catalogs, exact conversion/render manifests and107 exported map/render payloads. Isolated deltas are insufficient. Chunks stay <=128KiB with existing bounds; original scene limit remains64MiB.

```sh
python tools/source-map-relations/verify_static_closure.py --config-root config
python tools/source-map-relations/verify_map107_static_closure.py --config-root config
python -m unittest discover -s tools/source-map-relations -p test_chunked_evidence.py
python -m unittest discover -s tools/source-map-relations -p test_static_closure_scope.py
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map107 --output /tmp/map107-scope.json
```

Decoded scope inspection records logical/decoded hashes, byte lengths, schema/type and counts; URL/credential-marker scan is explicit, not a universal secret detector. Companion plain JSON is separately hard-pinned in the query loader and mutation-tested. Only evidence/configuration is published, not original payloads or signed URLs.

For36 parser/identity tests without skips, explicit `MAP_CLOSURE_FIXTURE_ROOT` must contain:
- `map-resource-readiness-20261025/inputs/client/assets/maps/10025_quanzhou/map.json`
- `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`

```sh
MAP_CLOSURE_FIXTURE_ROOT=/path/to/materialized-witness-workspace python -m unittest discover -s tools/source-map-relations -p test_closure_audit.py
```

Explicit missing fixtures fail. Without originals,10 integration tests may skip; skipped or zero tests are not a full pass.
Materialize2,400 declared original witnesses and4 supplemental originals beneath external `unityRoot`, then adjust local paths in example layout:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map107-static-closure-layout.example.json --maps 107 --output /tmp/map107-static-evidence.json
python tools/source-map-relations/rederive_map107_source_boundaries.py --unity-root /path/to/original-unity --rendering client/assets/maps/10107_fengxiangfu/rendering.json.gz --output-dir /tmp/map107-boundaries
sha256sum /tmp/map107-static-evidence.json /tmp/map107-boundaries/*.json
```

Expected report SHA256 `f1ebdf937bb475155732d867bd250a3c597303b77863bc51414f63cf881eee6c`; null-pointer evidence `09ccd5ebdb91c15e110b45c3c9b6da94e10685c4c9e8e8bb79f90ceb4c06be60`; material evidence `9c3e8c1eca931c83d6028190dd26679f19508f86a00a03ad8dd4b5cfd6958e4a`. All three rederive exactly, including false closure and unresolved boundaries. No source code is executed by these static data checks.
