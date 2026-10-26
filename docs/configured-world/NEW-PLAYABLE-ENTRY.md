# NEW configured-world playable entry

> NPC增量：同一BAT菜单26现同时加载固定NPC来源配置。走近源NPC后可点击查看原任务关联/对白与功能资料；这是明确NEW只读预览，不启用接取、完成或奖励。当前31图人口已逐图验收；详见[只读交互实测](../new-configured-world-npc-interaction/ACTUAL-READONLY-ACCEPTANCE.md)。

> 后续170增量：同一BAT菜单26默认选择 `maps.NEW168-170.v1.json` 与独立 `runtime/new-configured-world-road168-170-v1-save`，当前31图。25→168→170→25已通过云端headless真实输入/传送验收；原29模式保留。详见[170验收](map170-runtime-20261026/README.md)。下文168/29历史证据保留原版本范围，不代表旧存档自动兼容。

> 2026-10-26 NEW168 增量：原 BAT 菜单26现选择独立 `maps.NEW168.v1.json` 与 `runtime/new-configured-world-road168-v1-save`，30图（29原导航+168临时点道路导航）。旧29可通过 `Start-ConfiguredWorld.ps1 -Target Server/Client -NativeOnly` 分别启动。旧存档不迁移、不删除。168已通过云端Godot headless实际进入/鼠标移动/绕行/往返传送验收，不代表Windows GPU画面或全部玩法验收；详见 [本次验收](map168-runtime-20261026/README.md)。以下此前29图证据保留原时间/版本口径。


## Updated legacy launcher entry and full29-map headless check

The original `Start-MobileTest-Server.bat` / `Start-MobileTest-Client.bat` now offer **26: NEW configured world /29 maps**. Select26 at both ends. The original `Start-MobileEquipmentCrossMap-Server.bat` / Client pair also offers26; Enter preserves its old direct equipment mode and M opens the full test menu. Existing1–25, first default8, old saved selection and old saves are unchanged. The standalone ConfiguredWorld BATs remain supported. This is still a separate single-owner NEW profile, not an upgrade of old combat or a migration of characters.

Subsequent verification traversed **all29 admitted maps** in6 sequential real Mono/TCP headless batches:908 assertions,748 NPCs,6097 monsters,29 NEW guides and107 total portal carriers. All clients and their test servers exited0. This later test is pinned to product commit `703a35ef583f58390e02f07d037593750535a3ee` / Client SHA `8a55654f58e0206ee67b50dedc84614ca1e2719603a2de6646287246f7322991`; it does not claim GPU pixels, combat, original FX, or access to the other160 configuration entries (not a count of missing original-game maps). See [the full29-map report](../configured-world-map-batches-20261026/REPORT.md). The original two-map48-check evidence below is retained as the earlier milestone. Native Windows PowerShell was unavailable; the launcher update has53 static/byte-integrity checks, not a claimed Windows execution.


This is a separate explicitly selected temporary world, **not** original GS recovery, not menu25/BladeRootEndurance, and not an old-save upgrade. It uses original client map identities with a separate runtime namespace (`1,000,000 + clientMapId`) and user-authorized retained client rows for NEW population/portal placement. Original GS IDs are never inferred from client IDs.

## Start on a prepared Windows checkout

1. `Start-ConfiguredWorld-Server.bat` builds/runs the opt-in server on loopback9007.
2. `Start-ConfiguredWorld-Client.bat` builds/runs the normal Business scene with the explicit NEW profile. Supply an existing Godot .NET executable if it is not in a supported local path.
3. Click terrain to walk; click a portal NPC to approach it; the synthetic Four Seas guide opens destination choices. `M` opens the world-map UI. The server authorizes travel only after current-source contact. The NEW guide routes join all currently complete maps and are explicitly not recovered original routes.

Advanced entry: `scripts/Start-ConfiguredWorld.ps1 -Target Server|Client [-Godot ABS_EXE] [-Port 9007] [-StartMap CLIENT_ID] [-SaveDirectory ABS_NEW_DIRECTORY] [-NoBuild]`.

The default separate store is `runtime/new-configured-world-v1-save`. A random local access-token file authorizes one active local character, **not a legacy account login**. The server locks its store. Any nonempty legacy directory, mixed profile flags, changed catalog identity, off-navigation saved position, or rollback is rejected. No save is copied, migrated or erased. Travel atomically preserves the whole NEW character object including inventory. A save I/O failure stops further writes until restart/reload.

## What is implemented

- Actual dedicated TCP endpoint selected before old BusinessEntry/GS initialization, and normal Business scene routing before old client profile parsing.
- Strict opt-in options; server catalog/nav/asset preflight precedes save creation and listening.
- Repeated client clicks coalesce to the latest intended target while one movement command awaits acknowledgement; map transitions and disconnects retire that queue.
- Server-planned source-navigation movement at NEW speed6; command/transition revisions and map epochs fence stale actions. Pose ticks do not increment the command revision.
- Contact-validated source portal destinations; unknown script-only destinations remain visible but unavailable; unsupported instance map types do not become ordinary travel.
- NEW helper NPC per playable map, with explicit destination choices, avoiding automatic first-choice travel and arrival ping-pong.
- On every map epoch, the previous population session and renderer are retired; bounded acknowledged roster pages publish a complete current-map population before accepting presentation input.
- Actual original-art MapLoader, hero model, NPC/monster rows, named fallback models, portal presentation, and world-map window. The world-map detail panel reads the complete local packed population and verifies its decoded identity against the server; foreign-map details are not falsely shown as empty. Only negotiated current-map portals can become actions.
- Reconnect retires transport/scene ownership, obtains a new map epoch, and reloads only the isolated NEW character.

This entry supplies walking/travel/population presentation. It does not claim legacy combat, rewards, AI, quest, multiplayer, or original GS mechanics parity. Existing profiles still supply their unchanged implemented gameplay. Portal FX remains explicitly NEW provisional unless separately resolved by its presentation lane.

## Asset truth and materialization

The catalog contains **189 configuration / SceneInstance references**, not the total number of implemented maps in the original game and not a completion denominator. The current repository has **44 scene paths / 43 distinct scene assets**: the same `10001` LFS object occurs at two paths; 39 assets match `map_info`, and four are wedding entries. These are current repository inventory counts, not an asserted original-game total. **29 maps are integrated and actually traversed in Mono/TCP headless checks**; the next resource-recovery priority is the other ten scene assets matched to `map_info`. The remaining catalog entries are configuration references: no matching bundle in the current resource set does not prove the original game lacked or never released a map.

Historical initial lane cache audit at2026-10-26 found29 map payloads, all29 navigation payloads, and every declared texture available by exact SHA either under converted targets or source `Assets/Texture2D` witnesses. No filename-based substitution is performed. At that initial snapshot, four bundles (8/9/25/105) had all four sidecars and25 needed1,772,371bytes of known ground sidecars. Root subsequently recovered and verified all25: the integrated delivery now has29 complete bundles. All116 core files and20,337 required PNGs are already present at main parent ffcc5b1e; users do not need this cloud cache. No terrain or texture is fabricated.

`asset-availability.json` contains exact per-map file witnesses and a20,439-entry materialization map (1,427,674,046 reusable bytes, including mandatory hero/Wulai/font closures). This is an offline cache report, not engine rendering acceptance. `materialize_assets.py --client-root ABS_CLIENT --check-only` validates without mutation; omit `--check-only` to hardlink verified cached bytes. Copy mode requires explicit `--mode copy` and enough free disk. Both reject mismatches, path escape and target symlinks; neither fetches or overwrites files. Partial cached bundles are materialized too so strict catalog navigation reads remain possible; that does not make them playable. Regenerate the inventory after recovering exact ground bytes.

Runtime startup checks native navigation plus four matching sidecars and every declared PNG digest; unmatched configuration entries remain searchable as references but are excluded from guide destinations and server travel. Even complete byte bundles are **not** proof of Godot rendering, shader, gameplay or original-world parity.

## Verification boundary

Lane ran6small Python materializer checks (dry run, hardlink identity, idempotence, source mismatch and path escape). It did not run a listener, engine, old GS/Lua, live save, deployment or Git mutation. Root integration owns builds and the provided `tools/configured-world-entry-check` C# checks. Full engine interaction tests remain distinct from pure/build checks. Root subsequently completed the real Mono/TCP NEW guide25→8→25 and world-map UI smoke; see INTEGRATION-RESULTS.md for the final scope and retained first failure.

## Exact NEW map35 budget adapter

The old actual `MapLoader.LoadMap` reads its map JSON without the legacy QA reader's64MiB pre-read limit, and its sidecar decoder permits64MiB compressed/decoded. Therefore a legacy QA4/64 limit is not itself evidence of that loader failing. Neither old path nor old QA checks were widened.

The NEW entry now calls explicit `LoadConfiguredWorldMap`, with bounded pre-allocation reads shared with server startup:

- Ordinary map JSON≤64MiB; compressed sidecars≤4MiB; PNG≤16MiB and≤16,777,216pixels.
- **Only** `res://assets/maps/10035_tianboyangfu/map.json` may use80MiB, and only at exact69,552,168bytes / SHA256`7615bc3d67859a7412a648c4c4014e901e661f70fe8f0392ff3c139eb9fa074c`.
- **Only** its `rendering.json.gz` may use8MiB, and only at exact4,732,697bytes / SHA256`76afa8304962c41b90c9de947d3fe3131b36b20642451d20abae9573e1b45e99`.
- Sidecar decoded budget remains64MiB. A renamed, modified or differently sized exception input is rejected, even if smaller.

Actual recovered29-bundle byte audit found exactly these two over-default files. All29 sidecar expansions fit64MiB (maximum43,537,571bytes, map35 rendering);20,337 unique map PNGs fit the ordinary limits (maximum4,401,734bytes and4,194,304pixels). See `loader-budget-audit.json`. This is byte/schema/budget evidence, not engine/GPU rendering acceptance.

Root can run `tools/configured-world-entry-check` with optional fourth argument `CLIENT_ASSET_ROOT` to execute the real shared budget/identity/texture verifier and the actual pure client `SourceGroundSampler` parser over every admitted navigation map. The lane did not execute that .NET build or run an engine.
