# Map5: verified declared bytes, unresolved material dependency

Frozen raw report SHA256 `96bb21f942311fc32bc5160f7d8749d5815d041dc6c873d806a92e343f2b6b62`. Original Unity revision remains `10997606fbcb870f23762487239e6a5fa9f7db72`; NEW conversion remains `c68294fadf3699c5e9892bf28839a628f893071d`.

The 4,172 declared originals (2,087 payloads + 2,085 metadata; 55,988,297 bytes) match exact size/SHA256/Git identities. A separate 4-file material/shader supplement contains 2,269 bytes. The unchanged audit verifies 15 default animation chains, 7 ordered tile arrays and 1,120 Sprite→texture edges, with zero missing/invalid/unknown/mismatched declared identities. **Strict source dependency closure remains false** because the exported material is unsupported and its nonnull texture dependency is unresolved. Aggregate is **13 closed + 5 partial**, with all 17 prior map outputs unchanged.

## One shared payload, not two downloads

926 converted PNG witnesses (23,761,269 bytes) match actual originals: **925 independently retrieved + 1 shared transport**. For `Assets/Texture2D/25-1_0.png` and exact NEW texture `4c03c1cd273cf054496fefd624675372.png`, separate source/NEW connector metadata reported the same Git blob but empty content. The original directory's first 1,000 entries omitted the target (not absence); NEW metadata transfer was UTF8-only. Parent staged only the already-existing NEW blob in unreferenced commit `9daf9b50854f4b188d1f3c6b43854d58aef78af7`, with no ref/main or source repository modification. One official transient URL delivered 3,825,831 bytes, SHA256 `56036aa5598558c36d005cc139b574af346fe497957d1bd53db23b4afa0fe458`, Git blob `ebd1d6f10cfd1ee85fc15629973c8f2413bb9aa5`. It is one verified shared byte witness, not independent source and converted downloads. No signed URL or credential is persisted in publication artifacts.

720 cached witnesses retain distinct original paths and selected index/actual backing provenance (3 main exact paths, 715 explicit content-SHA aliases, 2 exact shader/meta paths). One source metadata RemoteProtocolError was preserved before parsing; an actual no-target-write precheck preceded one successful same-action retry. Failed large transfers and UTF8-only metadata outcomes remain separate from that retry. No permission denial or bypass is claimed.

## Material and authored-state boundaries

Original `Assets/Material/1169-2.mat`, GUID `c779960b27f7a7e42acf55e37cf86fe8`, is used by 101 exported draws. Its meta and exact shader GUID `90273b91ae034497a243136ba05af062` were byte-verified. `_AlphaTex` is exactly `{fileID: 0}`; `_MainTex` is nonnull GUID `11ac7136f35c7454db0d726ddd4a38c8`. Do not conflate them. That GUID is absent only from the bounded known inputs: 926 map texture declarations, the 20,337-entry pinned converted texture manifest and 20,516 distinct verified cached metas. Exact original texture path remains unknown; this is not global repository absence. No name-based path guess or replacement is selected. External `UnityCG.cginc`, runtime texture binding, shader execution, pixel equivalence and source semantic completeness remain unproven.

Three hard-pinned mandatory companions under `config/source-map-render-closure-map5/` preserve this boundary: `material-evidence.json`, `material-texture-discovery-boundary.json`, `material-source-witnesses.v1.json.gz`. The supplement is never silently merged into the immutable main declared index. Existing `/config/** -text` protection applies. Missing/corrupt companions or declared chunks fail closed; only wholly absent map5 evidence remains optional.

The scene contains 3,449 enabled, locally active SpriteRenderers, zero null Sprite pointers and no unexported nonnull renderers. All 237 MeshRenderers are disabled; 236 owning GameObjects are locally active and one locally inactive. Local state is not hierarchy/runtime activation proof. No disabled component was enabled; no GS association, Addressables binding, render readiness or runtime acceptance is inferred.

## Transparent decoded scope

All 4,176 actual original files (55,990,566 bytes) were rehashed. Every main/supplement record has only path/bytes/SHA256/Git blob/verified fields and passed canonical schema/path checks. The main index decodes to 1,011,792 JSON bytes, SHA256 `4156583d56e58f03dc1644b91af569e7c5557c378153c9bff4aa3c02f2f46f91`; the supplement decodes to 960 bytes. Known URL/credential marker scans are clean, not claimed as universal secret detection. Existing scope inspection decodes all three logical bundle files and checks hashes/counts. No raw original payload duplicates are published. Logical contents remain exact; transport chunks are at most 128 KiB.

## Focused reproduction

Prerequisites: full checkout with prior catalogs and baseline closure/chunk/scope tools, Python3 and existing offline PyYAML. Isolated deltas are insufficient. Source rederive requires exact exported map/render payloads, conversion/render manifests, scene association index and external original witnesses. Original witness verification needs the frozen raw handoff layout (report, main/supplement indexes, material/renderer evidence and `witnesses/unity`). Only data is parsed; original code is never executed.

```sh
python tools/source-map-relations/verify_map5_static_closure.py --config-root config
python tools/source-map-relations/verify_map5_unified_passthrough.py --root .
python tools/source-map-relations/inspect_static_closure_scope.py --bundle config/source-map-render-closure-map5 --output /tmp/map5-scope.json
python tools/source-map-relations/verify_map5_original_witnesses.py --raw-root /path/to/map5-source-recovery-20261025 --output /tmp/map5-witness-review.json
```

Selected new5/prior34 unified payloads equal the direct reader. Only the unified map-reader PINS value changes to `bb61ef34e75d3cdee87bc8b04f8801b652a4ed73a6001e075df08cda61a6dad3`; all other pins/default views remain unchanged. The unpublished task prize-targets view is deliberately not included; parent applies that surgical view addition afterward without reverting this map pin. No new transitive imports or attributes.

The single added association test requires external fixture root `map-all-scene-witnesses-20261025/check/config/source-map-guid-linkage/linkage.v1.json.gz`; explicit missing fixtures fail:

```sh
PYTHONPATH=tools/source-map-relations MAP_CLOSURE_FIXTURE_ROOT=/path/to/witness-workspace python -m unittest test_closure_audit.Parser.test_map5_explicit_association
```

Adjust only local paths in the supplied example layout and rederive via shipped shards:

```sh
python tools/source-map-relations/closure_audit.py --input-layout tools/source-map-relations/map5-static-closure-layout.example.json --maps 5 --output /tmp/map5-static.json
sha256sum /tmp/map5-static.json
```

Expected report SHA256 `8b05fc76c42bf2750c95423bf31695ad4cc375e1eb15d9cfd0c36b691b5c0cea`; packaged rederive is byte-identical. Focused counts, false material gate, shared provenance, optional absence, missing/corrupt companions/chunks, detached results and previous outputs pass. No broad parser/consumer replay, original GS/Lua, Unity/importer, gameplay, GPU or user-computer execution. Parent remains sole Git writer.
