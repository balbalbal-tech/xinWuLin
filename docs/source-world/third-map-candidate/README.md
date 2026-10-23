# GS108 / client9: explicit offline candidate, not third-map activation

Configuration: `config/source-map-candidates/gs108-map9-portal119-v3.json`.
Consumer: `SourceRuntimeMapBindingCompiler.CompileCandidateDiagnostic(configurationBytes, externalConfigurationSha256, definitions, navigationBytes)`.
It returns `SourceMapCandidateDiagnostic`, NOT a runtime binding plan. `ActivatesMaps` and `RuntimeReady` are false. The existing runtime compiler/loader reject version3; default `MobileMapDefinition.Resolve(9)` and all map9 portal resolution remain closed. Only `ResolveOfflineCandidate(9)` exposes the correctly named north definition. No default selection changes, no game/listener/save creation, no original assets in this change.

## Policy and evidence

GS108 -> client9/resource10009 is a NEW manually selected cross-version association, not a recovered foreign key. The original client loading chain is network MAPID -> map_info.sceneId -> resource_model.strFile, not a GS-ID join.

The NEW projection anchors GS arrival `(1396,3202)` (native `(44672,102464)`) to worlddb teleport_point119 `(16.059999465942383,10.289999961853027)`. It reuses the existing two-map NEW axis/scale convention: native /32, then +.32 X and -.16 Z per script unit. Existing map8 uses selected arrival115; map25 uses selected LiFengShou correspondence. Neither establishes a universal original GS transform. No camp spawn was substituted for a source arrival.

- GS repository `balbalbal-tech/gs`, revision `5988037fa7f800370581c30c23d3b12a37655a9c`; `script/江南区/泉州/trap/泉州to泉州府北.lua`, exact original GBK Git blob `742d0556be083cdd82868fc62f5c0a7523596934`: `NewWorld(108,1396,3202)`.
- Unity repository `balbalbal-tech/jianxia2`, revision `10997606fbcb870f23762487239e6a5fa9f7db72`; original worlddb SHA256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`. Actual `teleport_point` schema decoded, not numeric-ID guessing.
- `Assets/AssetUse/Scene/10009_quanzhoufubei.unity` Git blob `0e521dfd15ad77582cdc1d3e999ab3c6d1be8260`. Scene SHA256 `2778d082fc112c112347d329f093c838d82fcd3f3f29cb5763c62a797b1f269b` is inherited from prior ground/rendering conversion manifests and ground payload. This batch could not reread the entire 18,600,508-byte scene and does not claim fresh full-scene dependency closure.
- Original `Assets/NavMeshData/NavMesh_20.asset`, Git blob `5dffca4d7fb86407cd30bc033e3b2789a1225d0f`, SHA256 `961fa2943d0291e8580383d0d2f53735c3f52069e47158aa9a9c3cf9c6cef440`. `.meta` GUID `e412eab18d3bd3040b2c44b65b4bb936`; SHA256 `e8fe52943724ed86d204994aa83d94e3c8b193b601358afb0d715a6a752b8148`. Prior converted nav records this scene/asset/GUID chain. The actual original asset was decoded again: 248 tiles,1729 polygons,2643 triangles,2059 portals. Structural output exactly matched the existing converted nav.
- Existing `client/assets/maps/10009_quanzhoufubei/navigation.json.gz`, Git blob `072df0bb799ef51e4082cc207397f2c8bc3d6f05`, SHA256 `ad89a2aecd60c3f48de0c43c233cdba54d5192210b003da5f468a97b30fdff9d`. The candidate compiler verifies the supplied snapshot against this exact reviewed export; the test uses the production `MetricNavigation.LoadSnapshot`, not a synthetic nav fixture.

## Actual offline findings, not population readiness

The hash-verified original maps_s.pak contains four GS108 Number declarations:80,70,55,50, totaling **255 source attempts**. There are **129 source DAT anchors**. This projection yields **109 geometric containment passes and20 rejects**, with original coordinates and Number declarations unchanged. These are three different measures; 109 is NOT a successful population count. Two fixed-record coordinates are geometrically inside. No failed point is moved or snapped.

Independent semantic arrivals116/117 test the chosen119-based rule:116 residual4.169652m,117 residual9.080045m.117's projected location is outside native navigation, although all three original client arrivals are inside. The mismatch is retained, not hidden by refitting.

Rejected experimental alternatives: anchored axis least-squares gives121/129 with scales .2785494502/-.1518097428, shrinking X~13% and Z~5% and consuming116/117 as fitting rather than validation evidence. Three-pair affine gives119/129 with zero training residual by construction but adds shear. Neither is production policy or an original transform.

INI sort1 says 铁甲虫 while DAT says 铁甲; the raw mismatch remains. 238 expected regions have180 present and58 missing, not known-empty. Visual associations remain unknown and no map9 placeholder catalogue or host/client activation is fabricated here.

## Validation and next integration boundary

The existing four-argument SourceRuntimeMapBindings test retains its original behavior. An explicit new mode runs the candidate checks:

`RuntimeMapBindings.Tests --candidate DEFINITIONS CANDIDATE_JSON NAVIGATION_GZ PRIVATE_GS108_ROW RESULT_JSON`

The private GS108 row is a pinned existing source-import view, separately rechecked against original pak DAT offsets and fixed-region bytes. It is not distributed with this batch; test failures cannot silently substitute synthetic data. Full raw-source verification remains distinct from geometric tests.

Legacy runtime compiler/loader bodies and default map resolver are unchanged. Candidate tests cover missing/null/unknown/duplicate fields, pin/source/projection tampering, forbidden fitted scale, bounded configuration, immutable snapshots, real nav rejection, and prevention of legacy startup admission. The candidate is a dedicated diagnostic API, not an authoring/launch-ready bundle.

Next batch must explicitly wire authoring/nav selection, map9 placeholder configuration, fresh-session profile, host nav dictionary and client routes. Current SourcePresentationAuthor, MobileBootstrapLaunch.SourceWorld and BusinessServer still contain two-map assumptions; they are intentionally not bypassed. No claim that all624 inventory maps or this third map are ready.
