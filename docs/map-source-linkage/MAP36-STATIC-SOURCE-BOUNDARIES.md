# Map36: exported byte closure, retained inactive original source

Frozen raw report SHA256 `4d61c6a842347701ca1665395c7c84e55bf419387cb03617649ec7a0cb3a986e`. Original Unity revision remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

4,460 original paths (2,231 payloads +2,229 metadata;84,709,041 bytes) match exact size/SHA256/Git identities. The unchanged audit verifies17 default animation chains,15 ordered tile arrays and1,238 exported Sprite→texture edges, with zero declared missing/invalid/unknown/mismatches. The narrow exported dependency gate is true: aggregate **17 closed +5 partial**. All21 earlier map outputs remain unchanged. Whole-scene/source semantic completeness remains unproven.

## One inactive record and one original-only texture chain

All3,138 source SpriteRenderer records remain in map.json. The3,137 exported sprite IDs exactly equal the serialized enabled-and-hierarchy-active source set. Renderer10105 on GameObject1082 (`1-1`) is enabled but its own GameObject is locally inactive, and its retained map record has active=false. It is not a missing record. Exact transform chains and serialized state were checked from original bytes; future inactivity/runtime activation is not inferred.

Original Sprite GUID `b63101dc94de6aa4a9e9c932bf6d48ee`, `Assets/Sprite/1-1.asset`, refers to texture GUID `886afd6dddcb64f4b9b18ff1fea85c17`, `Assets/Texture2D/1-1.png`. Both original assets and both metas are verified in the declared source set. The3,145,506-byte PNG was independently recovered from an official fresh directory URL as an **original-only** payload. It is absent from converted texture/frame declarations; no converted path was invented. Therefore original PNG count is940 versus939 exported textures. Changed-state rendering and full-scene behavior remain unproven.

All338 MeshRenderers are disabled, including one whose GameObject is locally inactive; inactive map mesh records are retained. Export materials are builtin Sprites/Default only; zero material/shader supplements or auxiliary files. Builtin shader/UnityCG bytes, shader execution, runtime texture bindings, geometry/pixel equivalence, original authoring completeness, Addressables binding and render readiness remain unproven. Prior map4 ProjectVersion auxiliary remains separate and is not re-probed or promoted to runtime proof.

Two mandatory exact gzip companions under `config/source-map-render-closure-map36/` preserve frozen hierarchy/asset-coverage JSON: `source-hierarchy-evidence.json.gz` and `omitted-source-asset-coverage.json.gz`. Query evidence is compact with pinned detail catalogs. Missing/corrupt companions or declared shards fail closed; only wholly absent bundle is optional. Existing `/config/** -text` protection applies; no attributes or transitive imports change.

## Three shared payloads, not duplicate independent downloads

939 converted PNGs (34,138,498 bytes) comprise **936 independent +3 explicit shared payloads**. Parent used only existing NEW blobs in unreferenced staging commit `5eeed3e013b736d5c3ba20fd60abcef09cbe527e`; one transfer per shared witness proves both separately pinned source/converted identities, not two independent downloads. No ref/source-repository mutation or staging-tree publication. Exact tuples and transport receipts remain in the pinned converted index/raw report; no signed URLs or credentials are persisted.

Original modes:3,736 decoded-base64 files +1 original-only fresh-directory PNG +3 shared staged payloads +720 cache witnesses (3 same-path,717 explicit content-SHA with distinct original paths/backing provenance). Five first-pass outcomes were saved before parsing: one transient metadata retry succeeded and four large-content cases were resolved. No permission denial. A bounded check of these2,229 new metas found neither pending map5 texture GUID `11ac7136f35c7454db0d726ddd4a38c8` nor map107 texture GUID `779b09663d62cdd4abe18005d5b5085c`; this is not global absence and does not alter older packets.

## Fully decoded scope and reproducibility

All4,460 source rows were schema/canonical-path checked and84,709,041 actual bytes rehashed. Fields are only path/bytes/SHA256/Git blob/verified. Decoded index length1,081,104 bytes, SHA256 `18145a2084556c05d2875d67ae83bf3ae2ad6c97568037e487335426d1837b1d`. Empty material index also verified. Existing scope inspection decodes all three logical files; companion inspection checks exact compressed/decoded hashes and one omitted-render row/zero enabled mesh rows. The original verifier rechecks the actual chain, retained record, exact Sprite→PNG/meta edge and shared receipts. Known URL/credential marker scans are explicit checks, not universal secret detection. No raw original duplicates published; logical content retained and transport shards <=128 KiB.

Prerequisites: full checkout with all earlier catalogs/baseline tools, Python3 and existing offline PyYAML; isolated deltas are insufficient. Original review needs frozen raw report/indexes, material/state/hierarchy/coverage evidence, exact map/render payloads and `witnesses/unity`. Source audit also needs original conversion/render manifests and pinned scene-association index. Original data is parsed, never executed.

```sh
python tools/source-map-relations/verify_map36_static_closure.py --config-root config
python tools/source-map-relations/verify_map36_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map36 --output /tmp/map36-scope.json
python tools/source-map-relations/verify_map36_original_witnesses.py --raw-root /path/to/map36-source-recovery-20261025 --output /tmp/map36-witness-review.json
```

Selected new36/prior4 unified results equal direct-reader payloads. Only its map-reader PINS value changes to `771d394dff1e632a6c8b3a561183673638a956efebdfc380410ed095c77ef0bc`, preserving every newest published view, other pin and default behavior.

The one association test requires external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map36_explicit_association
```

Adjust only local paths in the example layout and rederive through shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map36-static-closure-layout.example.json --maps 36 --output /tmp/map36-static.json
sha256sum /tmp/map36-static.json
```

Expected SHA256 `3bacd31dd0e4979a7a7323462f9ccfa2086c8e983c73e98711ca19f542d0b6d6`; packaged rederive is byte-identical. Focused missing/corrupt companions/chunks, absence, detached results, one association test and prior immutable outputs pass. No broad parser/consumer/runtime replay, original GS/Lua, Unity importer, gameplay/GPU or user-computer execution. Parent remains sole Git writer.
