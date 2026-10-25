# Map1: declared bytes verified, material boundary remains partial

Frozen raw handoff SHA256 `76c8cfae1968872a33b49913af759bdcc7876a9f1cb3f01b0f5a4ba8ff07b225`. Unity source remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

3,202 declared original files (1,602 payloads + 1,600 metadata; 82,265,347 bytes), and 681 independent exact NEW-path PNG receipts (40,676,911 bytes) match actual original content, SHA256, size and Git blobs. No shared transports. The unchanged audit verifies 16 default animation chains, 6 ordered tile arrays and 873 Sprite→texture edges, with zero missing/invalid/unknown/mismatched declared identities. **The strict declared dependency closure remains false** because 59 exported nonbuiltin original materials are outside its supported material set. Aggregate is 12 closed + 4 partial; all 15 prior map outputs are unchanged.

## Separate material and initial-state evidence

120 supplemental original files (76,362 bytes) are separate from the immutable 3,202-row declared index: 59 material/meta pairs and one shader/meta pair. Actual material meta GUIDs match; 55 reference exact original shader GUID `90273b91ae034497a243136ba05af062`, and 4 reference Unity's builtin shader GUID. A builtin shader reference does not make an original material file a builtin material. All 118 serialized texture pointers in these 59 material files are exactly `{fileID: 0}`. No replacement is selected. Runtime texture binding, builtin shader bytes, external `UnityCG.cginc`, shader execution and pixel equivalence remain unproven. This bounded pointer result is not global source absence.

The original scene has 4,738 enabled, locally active SpriteRenderers, no null Sprite pointers or unexported nonnull SpriteRenderers. Its 134 MeshRenderers comprise 133 disabled components and one enabled component (fileID 9897) on locally inactive GameObject 115. This is local authored state, not hierarchy/runtime activation proof. Extra disabled-mesh material GUID `61c15a7735bb07044813cc37e6f3ff4b` remains outside the export scope, with unknown exact source path after the recorded cached-meta scan. It is not claimed globally absent or recovered. No Addressables load-key→scene binding, new GS association, runtime admission or render readiness is inferred.

Four exact hard-pinned mandatory companions are under `config/source-map-render-closure-map1/`: `material-evidence.json`, `source-renderer-states.json`, `disabled-mesh-material-boundary.json`, and `material-source-witnesses.v1.json.gz`. A wholly absent map1 bundle remains optional; missing/corrupt declared chunks or companions fail closed. Existing `/config/** -text` protection applies. No attributes or transitive imports are changed.

## Transparent scope and provenance

All three logical bundle files are decoded by the existing bounded scope inspector, preserving original logical hashes. The 3,202-row main index decodes to 788,080 JSON bytes; the 120-row supplement to 32,422. Every row contains only path/bytes/SHA256/Git blob/verified fields. Independent full-row schema/canonical path review and rehash of every referenced original file passed. Known URL/credential marker scans found none; this is an explicit scan, not a universal secret detector. Shards remain at most 128 KiB; no original payloads or signed URLs are published.

The first exact source read of `Assets/Texture2D/q轻烟01-007.png` returned isError with empty content. Its raw error detail was not retained, so the cause is **unknown**, not classified as network or permission. Queue/cache plus the empty-content guard establish known no-write before one same-action retry (not a separately recorded stat observation); that retry verified size/SHA/Git. The frozen `map1-source-single-retry-evidence.json` preserves this limit. No fresh read was used to invent the missing cause.

## Focused reproduction

Prerequisites: full repository checkout with all previous catalogs/tools, Python3 and existing offline PyYAML. An isolated publication delta is insufficient. Source rederive additionally needs exact exported map/render payloads, original conversion/render manifests, pinned scene-association index and externally materialized original witness files. The independent witness review uses the frozen raw recovery layout including its main/supplement indexes, raw report, renderer/material evidence and `witnesses/unity`; it executes only the configuration checker, never original code.

```sh
python tools/source-map-relations/verify_map1_static_closure.py --config-root config
python tools/source-map-relations/verify_map1_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map1 --output /tmp/map1-scope.json
python tools/source-map-relations/verify_map1_original_witnesses.py --raw-root /path/to/map1-source-recovery-20261025 --output /tmp/map1-witness-review.json
```

The unified change is exactly one map-reader PINS value to `d34355a7b38c54f889ae5bc22161b09ec43f23864d885c9deefb55f5c25dfdae`; all other pins/default behavior are unchanged. Selected new1 and prior27 payloads equal direct-reader output. Focused checks cover false closure, local states/material limits, mandatory companion and shard missing/corruption, whole-bundle absence, detached results and unchanged prior maps. No broad consumer/parser/transport replay was performed.

The single added association test needs the external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz` (explicit missing fixture fails):

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map1_explicit_association
```

Adjust only local paths in the supplied example layout, then rederive through the shipped source/converted shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map1-static-closure-layout.example.json --maps 1 --output /tmp/map1-static.json
sha256sum /tmp/map1-static.json
```

Expected report SHA256 `ec35e375f7ecbd30409c124684607fdfba325198dae79aa47e5d795b072e4b9f`; integration reproduced it byte-for-byte. Supplementary evidence does not silently redefine the declared audit index or its false gate. No original GS/Lua, Unity importer, gameplay, GPU or user-computer execution occurred. Parent is sole Git writer.
