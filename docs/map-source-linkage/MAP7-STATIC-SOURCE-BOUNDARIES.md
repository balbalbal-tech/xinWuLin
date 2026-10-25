# Map7: exported byte closure with preserved inactive source coverage

Frozen raw report SHA256 `a35a7f972044f304a16027a5c30c684b408360beafee64815328003ed0e0e4d2`. Original Unity revision stays `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion stays `c68294fadf3699c5e9892bf28839a628f893071d`.

4,052 original paths (2,027 payloads + 2,025 metadata; 72,957,612 bytes) match exact size/SHA256/Git identities. The unchanged exported-dependency audit verifies 10 default animation chains, 7 ordered tile arrays and 1,098 exported Sprite→texture edges, with zero missing/invalid/unknown/mismatched declared dependencies. The narrow gate is true, giving **15 closed + 5 partial**. This does not establish whole-scene semantic completeness. All 19 earlier map queries remain unchanged.

## 87 retained records and 8 additional original cloud edges

The source has 3,547 nonnull SpriteRenderers versus 3,460 exported rendering draws. The 87 omitted-render sprites are all enabled and locally active, but every exact transform ancestor chain contains the serialized inactive `yun` ancestor. **All 87 records remain in map.json with active=false.** They are not missing map records. Original parent chains and serialized states were checked independently from the actual scene bytes; this is initial serialized state only, not proof of future runtime inactivity.

These 87 instances reference 8 distinct original Sprite assets and 8 corresponding original PNG paths. All eight source Sprite/meta/texture/meta chains are verified within the original declared byte set; no unresolved original-byte or guessed-path claim remains for those edges. Their texture GUIDs and sprite frames are absent from this converted export. Therefore original PNG path count is **889**, while exported texture count is **881**. The eight additional paths are preserved, not dropped or silently counted as converted/rendered assets. Their behavior if runtime state changes, and whole-scene semantics, remain unproven.

The source has 172 MeshRenderers: 171 disabled and one enabled on its own locally inactive `world` GameObject. The exact parent chain, builtin MeshFilter reference and inactive map meshRecord are retained. There is no enabled-and-source-hierarchy-active mesh renderer in the checked serialized state. This is not proof of future inactivity or builtin primitive behavior.

Two mandatory gzip JSON companions are hard-pinned under `config/source-map-render-closure-map7/`: `source-hierarchy-evidence.json.gz` and `omitted-source-asset-coverage.json.gz`. They reconstruct the exact frozen raw JSON bytes. Query output carries compact source-state/coverage evidence plus exact detail catalog paths/hashes, not hundreds of duplicated ancestor rows. Whole-bundle absence stays optional; missing/corrupt companions or declared chunks fail closed. Existing `/config/** -text` protection applies. No new transitive imports or attributes.

## Explicit single shared transport

881 converted PNG witnesses (37,002,449 bytes) comprise **880 independent reads + 1 shared payload**. Original `Assets/Texture2D/6.png` and NEW texture `77d2c0a29b916d544b160fd4ae4d02dc.png` independently reported the same Git blob identity; one actual transfer supplied 1,283,446 bytes, SHA256 `53bbefb7f455cbc6fdb474d87ac6d9828e4428f201b70339060176c56b67d0fd`, Git `0148de931a79f5178f28f2f37713ceea3de7799d`. The original directory's first 1,000 entries omitted the target; that is not source absence. Parent used only an unreferenced NEW staging commit `b6396230f9ac8abc230eb9bb852ea45b2c5c21a1`, with no ref or source-repository mutation. Do not count two independent downloads or publish the staging tree. Signed URLs were transient and absent from all artifacts.

471 cache witnesses preserve original paths and selected index/actual backing identities (3 same-path,468 explicit content-SHA aliases). 3,580 fresh decoded original files plus the one shared payload complete the source set. No protocol-disconnect retry or source permission denial occurred. A separate bounded check found neither pending map5 texture GUID `11ac7136f35c7454db0d726ddd4a38c8` nor map107 texture GUID `779b09663d62cdd4abe18005d5b5085c` in these 2,025 new source metas only. This neither proves global absence nor changes earlier frozen partial packets.

## Fully decoded scope and original-byte review

Every source index row has only path/bytes/SHA256/Git blob/verified fields, with canonical path/schema and actual byte checks. The 4,052-row index decodes to 1,003,221 JSON bytes, SHA256 `204e4491d9a0180aa62d06ec04d10f224aebef481278f80172a1dbe83392a4db`. All 72,957,612 referenced bytes were rehashed; empty supplementary material index verified. Existing scope inspection decodes all three logical bundle files. Additional companion review records exact compressed/decoded hashes, schemas, 87 omitted-render rows and one enabled-mesh row; the reusable original checker verifies actual ancestor chains, retained records, eight Sprite→PNG edges and shared receipt semantics. Known URL/credential marker checks are explicit scans, not universal secret detection.

Logical content is preserved; transport shards remain <=128 KiB. No raw original payload duplicates, credentials or signed URLs are published. Builtin material/shader/include execution, runtime binding, pixel equivalence, original Addressables scene binding, full-scene semantic completeness, render readiness and runtime activation remain unproven. No assets or GS associations are invented.

## Focused reproduction

Prerequisites: full checkout with all earlier catalogs/baseline closure/chunk/scope tools, Python3 and existing offline PyYAML. An isolated delta is insufficient. Original review needs the frozen raw handoff layout with report, main/supplement indexes, renderer/material/hierarchy/coverage evidence, map/render payloads and `witnesses/unity`. Source audit additionally needs exact conversion/render manifests and scene-association index. Original bytes are only parsed as inert data.

```sh
python tools/source-map-relations/verify_map7_static_closure.py --config-root config
python tools/source-map-relations/verify_map7_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map7 --output /tmp/map7-scope.json
python tools/source-map-relations/verify_map7_original_witnesses.py --raw-root /path/to/map7-source-recovery-20261025 --output /tmp/map7-witness-review.json
```

The last checker verifies the exact frozen companion bytes and their source facts, not a new cache-wide absence inference. Selected new7/prior22 unified results equal direct-reader payloads. Only the map-reader PINS value changes to `d8159ee0b176d14d416fec62da0bc6effa1ebff2987f9d00c9fafdb9d40aa7c0`, preserving all published task/NPC/item views, other pins and default behavior.

The one association test requires external fixture root containing `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map7_explicit_association
```

Adjust only local paths in the supplied example layout and rederive through shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map7-static-closure-layout.example.json --maps 7 --output /tmp/map7-static.json
sha256sum /tmp/map7-static.json
```

Expected SHA256 `13c6d35b2cfe1405117a7dea4fc41be757c1101c7915e471c286a5393444b14c`; packaged rederive is byte-identical. Focused counts/boundaries, absence, missing/corrupt chunks/companions, detached results, one association test and immutable prior queries pass. No broad parser/consumer/runtime replay, original GS/Lua, Unity importer, Host/gameplay, GPU or user-computer execution. Parent remains sole Git writer.
