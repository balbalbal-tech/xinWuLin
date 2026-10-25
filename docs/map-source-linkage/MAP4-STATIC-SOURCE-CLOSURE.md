# Map4: declared byte closure, separate project-version auxiliary

Frozen raw report SHA256 `7f29fbecc8cc731ccbe4731fe955c4d56dcc32c85b19f215cf04dde04e0dbf97`. Original Unity revision stays `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion stays `c68294fadf3699c5e9892bf28839a628f893071d`.

4,236 original paths (2,119 payloads +2,117 metadata;65,907,184 bytes) match exact size/SHA256/Git identities. The unchanged audit verifies13 default animation chains,6 ordered tile arrays and1,127 exported Sprite→texture edges, with zero missing/invalid/unknown/mismatched declared dependencies. The narrow gate is true: aggregate **16 closed +5 partial**. All20 earlier map outputs retain their original gates and boundaries.

## Exact source/export sets, not runtime semantics

All4,101 source SpriteRenderer IDs exactly match retained map-record IDs and exported sprite-draw IDs. Actual serialized parent-chain inspection confirms all are enabled and hierarchy-active in this source state. There are0 null pointers,0 unexported nonnull sprites and0 extra original texture paths:955 original PNG paths exactly match955 converted texture declarations. All402 MeshRenderers are disabled (one owning GameObject locally inactive), and402 inactive map meshRecords remain retained. This proves only current serialized state/set equality, not future runtime activity or whole-scene semantics.

The exported material set is builtin-only, with zero supplemental material/shader files. Builtin shader/include execution, runtime binding, authoring provenance, geometry/pixel equivalence, Addressables scene binding, rendering readiness and activation remain unproven. No replacement asset or GS association is invented.

## 954 independent PNGs plus one shared payload

955 converted PNG witnesses (30,444,718 bytes) comprise **954 independently retrieved +1 shared exact Git-blob transport**. Original `Assets/Texture2D/28-1.png` and NEW texture `b91a0d55427e6da4199e984ec0cdb30d.png` both pin Git blob `8f1edf447da02b0b051e2ad91b386a4856e875fc`; actual1,330,395 bytes have SHA256 `c69824f2edfc1817f759179a98a26d82015bbc0cccf115916bb5c0d9aa310aed`. The original directory's first1,000 entries omitted the target, not proof of absence. Parent used an unreferenced NEW staging commit `f468a9115bb4dcbd1413379467c3ac50171da312` for one transfer, without ref/source-repository mutation. Do not count two independent downloads or publish the staging tree. Official download URLs remained transient.

589 verified cache witnesses preserve distinct paths and selected-index/actual-backing provenance (3 same-path,586 explicit content-SHA).3,646 fresh source files plus the shared payload complete the declared set. One source RemoteProtocolError on2557-2_7.png was saved before parsing and recovered by one bounded retry; the separate large-file empty-body/API identity outcome was also retained. No source permission denial occurred.

## Auxiliary export-project declaration: not runtime/version compatibility

Exact original `ProjectSettings/ProjectVersion.txt` is separately verified:89 bytes, Git `5fcf4e261f7bf7559fc3df910172048577bd9d9b`, SHA256 `e3263866efd72cadc04a9201805b50df0d7e8d3e946fec78f06b231eb865d45e`. It declares **2021.3.45f2c1 (8058fe21db2f)** at the pinned export-project revision. This establishes that file's declaration only—not the retail runtime version, original authoring-pipeline version, original UnityCG distribution, shader/include compatibility or pixel equivalence. No vendor fetch/install or material-gate change follows.

`map4-auxiliary-source-witnesses.v1.json.gz` is a distinct1-row receipt index; `map4-project-version-evidence.json` and `map4-project-version-update.json` preserve the scoped provenance. The89-byte source is not inserted into the4,236-row declared map index or zero-row material index, and no duplicate raw source payload is published. Exact raw bytes reside in the separately backed-up original witness root. The older bounded-cache unknown audit remains historical and unchanged; it never claimed repository absence.

A separate bounded new-meta check found neither pending map5 textureGUID `11ac7136f35c7454db0d726ddd4a38c8` nor map107 textureGUID `779b09663d62cdd4abe18005d5b5085c` in these2,117 new metas only. This is not global absence and does not modify earlier partial packets.

## Fully decoded publication scope

All4,236 main rows were decoded, checked for exact schema/canonical paths, and rehashed against65,907,184 actual original bytes. Main fields are path/bytes/SHA256/Git blob/verified only. Decoded length1,026,402 bytes, SHA256 `346538ef595e12b2bbbe135033e08c8bcf021f70173acd6bb4a501c04434cd1d`. The separate auxiliary receipt is fully decoded with its explicit repository/revision/scope fields, and its actual89 source bytes reverified. Existing scope inspection covers the three logical bundle files. Known URL/credential marker scans are explicit checks, not universal secret detection.

Logical content is preserved; transport shards stay <=128 KiB. Whole-bundle absence is optional; missing/corrupt declared chunks fail closed. No new mandatory reader companions, transitive imports or attributes. No raw source duplicates, signed URLs or credentials are published.

## Focused reproduction

Use a full checkout with earlier catalogs/baseline closure/chunk/scope tools, Python3 and existing offline PyYAML; isolated deltas are insufficient. Original witness review requires the frozen raw handoff layout: report/indexes/material/renderer/hierarchy/export evidence, auxiliary receipt/project-version evidence, exact map/render payloads and `witnesses/unity`. Source audit additionally needs original conversion/render manifests and scene-association index. Original data is parsed, never executed.

```sh
python tools/source-map-relations/verify_map4_static_closure.py --config-root config
python tools/source-map-relations/verify_map4_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map4 --output /tmp/map4-scope.json
python tools/source-map-relations/verify_map4_original_witnesses.py --raw-root /path/to/map4-source-recovery-20261025 --output /tmp/map4-witness-review.json
```

Selected new4/prior7 unified payloads equal direct-reader output. Only the map-reader PINS value changes to `b1d9aba3350c2574dfd7a0f2c63d1a8215b7ce1de7295ac8039645236ef5876c`, preserving the newest published task/NPC/item views, all other pins and default behavior.

The one association test needs external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map4_explicit_association
```

Adjust only local paths in the example layout and rederive through shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map4-static-closure-layout.example.json --maps 4 --output /tmp/map4-static.json
sha256sum /tmp/map4-static.json
```

Expected SHA256 `fe7ab75f8f72d6ad5230c4cb58e94f562cffe3b24e02042b45d6cde9bf87f5bf`; packaged rederive is byte-identical. Focused absence/missing/corrupt chunks, detached results, one association test and immutable prior outputs pass. No broad parser/consumer/runtime replay, original GS/Lua, Unity/importer, Host/gameplay, GPU or user-computer execution. Parent remains sole Git writer.
