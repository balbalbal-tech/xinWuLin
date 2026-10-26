# NEW configured world: integrated delivery, 2026-10-26

> NPC增量：同一BAT菜单26现同时加载固定NPC来源配置。走近源NPC后可点击查看原任务关联/对白与功能资料；这是明确NEW只读预览，不启用接取、完成或奖励。当前31图人口已逐图验收；详见[只读交互实测](../new-configured-world-npc-interaction/ACTUAL-READONLY-ACCEPTANCE.md)。

> 后续170增量：同一BAT菜单26默认选择 `maps.NEW168-170.v1.json` 与独立 `runtime/new-configured-world-road168-170-v1-save`，当前31图。25→168→170→25已通过云端headless真实输入/传送验收；原29模式保留。详见[170验收](map170-runtime-20261026/README.md)。下文168/29历史证据保留原版本范围，不代表旧存档自动兼容。

> 2026-10-26 NEW168 增量：原 BAT 菜单26现选择独立 `maps.NEW168.v1.json` 与 `runtime/new-configured-world-road168-v1-save`，30图（29原导航+168临时点道路导航）。旧29可通过 `Start-ConfiguredWorld.ps1 -Target Server/Client -NativeOnly` 分别启动。旧存档不迁移、不删除。168已通过云端Godot headless实际进入/鼠标移动/绕行/往返传送验收，不代表Windows GPU画面或全部玩法验收；详见 [本次验收](map168-runtime-20261026/README.md)。以下此前29图证据保留原时间/版本口径。


## Updated legacy launcher entry and full29-map headless check

The original `Start-MobileTest-Server.bat` / `Start-MobileTest-Client.bat` now offer **26: NEW configured world /29 maps**. Select26 at both ends. The original `Start-MobileEquipmentCrossMap-Server.bat` / Client pair also offers26; Enter preserves its old direct equipment mode and M opens the full test menu. Existing1–25, first default8, old saved selection and old saves are unchanged. The standalone ConfiguredWorld BATs remain supported. This is still a separate single-owner NEW profile, not an upgrade of old combat or a migration of characters.

Subsequent verification traversed **all29 admitted maps** in6 sequential real Mono/TCP headless batches:908 assertions,748 NPCs,6097 monsters,29 NEW guides and107 total portal carriers. All clients and their test servers exited0. This later test is pinned to product commit `703a35ef583f58390e02f07d037593750535a3ee` / Client SHA `8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991`; it does not claim GPU pixels, combat, original FX, or access to the other160 configuration entries (not a count of missing original-game maps). See [the full29-map report](../configured-world-map-batches-20261026/REPORT.md). The original two-map48-check evidence below is retained as the earlier milestone. Native Windows PowerShell was unavailable; the launcher update has53 static/byte-integrity checks, not a claimed Windows execution.


## Start locally

Pull `main`, then run `Start-ConfiguredWorld-Server.bat`. Wait for `NEW configured world listening 127.0.0.1:9007`, then run `Start-ConfiguredWorld-Client.bat`.

This is **not menu25**. It is a separate, single-local-owner movement/population/portal/UI test world, profile `new-configured-world-v1`, save `runtime/new-configured-world-v1-save`. It neither imports nor deletes old characters. The launcher reuses the existing local Godot configuration; no whole-library editor import is required by the raw-byte NEW asset loaders. C# builds still run unless `-NoBuild` is explicitly requested. Windows PowerShell itself was not executed in this Linux verification.

## Delivered scope

- **189 configuration / SceneInstance references, not the original game's implemented-map total or a completion denominator**; **29 complete terrain/navigation/ground/render/texture bundles** are integrated and admitted. IDs: 1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134. The other160 entries remain configuration references unmatched by current resource admission; this does not establish that original-game maps are missing or unreleased. The repository inventory is44 scene paths /43 distinct assets (duplicate `10001` LFS object at two paths), comprising39 `map_info` matches and4 wedding entries. After the29 actually verified maps, the other10 `map_info`-matched scene assets are the next recovery priority.
- All116 required map core files and20,337 texture PNGs were verified already present in parent `ffcc5b1e`; no cloud cache copying is required. This commit adds31 original world/local-map UI PNGs.
- Retained worlddb authoring contains30,177 entities:1,152 NPCs,28,730 monsters,295 portals. Forty maps have no retained population rows; that is not evidence the original game had none. The managed29-map traversal observed6,923 distinct population records, not30,177 loaded simultaneously.
- Unknown/wrong model bindings use verified 无赖 model4058 / `monster_10019`; entity IDs, names and roles remain intact. Intentional empty-model portal NPC carriers stay empty except their label and **explicitly NEW provisional animated pulse**. Original portal FX binding remains unresolved.
- 37 retained portal routes pass available-map admission. A visible 四海传送使 provides812 directed NEW guide choices across29 maps, grouped into one guide carrier per map. Travel is server-validated against current map/epoch/revision/contact; map-region selection alone never teleports.
- Original world map artwork,78 region positions, original local-map art and Chinese font are used. The world PNG is788×588;2600×1950 is its logical coordinate canvas. Search, current map, detail, NPC/monster pages and portal walk requests are implemented. The189-entry configuration listing is a labelled NEW extension, not an original-game map count.

## Actual verification

1. Complete BusinessHost build: zero warnings/errors;697 PDB source documents, zero mismatches. Shared:178 documents, zero mismatches. Final Host SHA256 `48fb0587498fc7599609869113463356ee17bc03c97875a008318224918a12ef`; Shared `bd1e464fa2852025e50dc8e7dfb029930551d9ea1a5e71984ccc603bc31d284d`.
2. Complete client build:1,124 explicit sources, zero warnings/errors;3,255 physical PDB documents, zero mismatches. Final Client SHA256 `8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991`. This cloud artifact includes verification-only friend metadata; users build the normal repository client project.
3. All29 bundles pass the actual C# identity parser,420 checks over28 bounded two-map batches. Entry/config/isolated-save checks:88. Prior-profile configuration preflight against the final Host:PASS. Actual Git `core.autocrlf=true` checkout preserves all three new byte-sealed catalogs.
4. Actual managed Host Serve, driven by duplex streams:29 maps,812 NEW guide edges,37 retained routes,849 population retirements, stale commands, native navigation movement, reconnect, inventory preservation and IO-fault latching.287,274 repeated assertions are **not** a full-game feature count. No listener was used for this matrix.
5. Portal presentation regression:42 pure checks; the baseline reproduces5 failed assertions. Client recovery:31 checks. Seven additional real managed Host cancellation/EOF/write-failure scenarios:71 checks. Test doubles and native-engine limits are explicit in their reports.
6. **Final actual official Godot Mono4.6.3 + TCP server smoke:48 checks PASS.** Real map25 loads6,965 mesh instances,66 source identity labels and4 portal carriers; the animated pulse changes scale. World map M/Escape/reopen, original world/local PNGs, source SimHei font and NPC lists work. Normal UI guide actions complete **25→8→25**, with retired prior-world nodes and rebuilt target populations/portals; map8 has253 identity labels and3 portal carriers. Both client and server exit0, no engine ERROR/SCRIPT ERROR, and the spawned server is stopped. See `integration/final-engine-smoke.json` and logs.

The first engine failure is retained: old BusinessMain physics still ran after the NEW scene bypassed legacy initialization. The NEW route now also calls `SetPhysicsProcess(false)`. A separate QA-only error confused logical canvas dimensions with original PNG dimensions; that assertion was corrected without changing original art.

## Remaining boundaries

This is **not original GS authority, original map-ID pairing, full original combat/AI/drop/quest recovery, or every configuration entry admitted**. Runtime map IDs deliberately use a NEW namespace. The authoring source was expressly approved for a temporary isolated world; future GS calibration remains necessary. No original GS binary/Lua was run here.

All actual engine checks were headless: they prove scene creation, raw resource parsing, TCP state and UI/guide lifecycle, **not Windows GPU pixels, performance, arbitrary mouse walking or combat**. The initial48-check milestone covered25/8; the later6-batch report above proves real node/resource/guide traversal for all29 admitted maps. Neither result is a29-map GPU screenshot acceptance. Native Windows local verification remains the user's next step.

Current resource-set conversion and reference gaps must be solved rather than hidden. Ten scene assets matched to `map_info` are the immediate recovery target; a scene being indexed does not prove a matching NavMeshData or complete bundle has been recovered. Other unmatched configuration entries are not silently declared playable, nor treated as proof of missing or unreleased original-game maps.

A forced OS kill between temporary save creation and atomic rename may leave `.tmp-*`; the strict save-directory admission then safely refuses startup instead of silently deleting unknown files. No broad migration or automatic crash-repair rule was added. Do not publish access-token files or test saves; `runtime/` is ignored by Git.
