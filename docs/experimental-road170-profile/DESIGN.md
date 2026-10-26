# NEW 168 + 170 点角色道路增量

## 实现与准入状态

已实现独立 server/client 接入并通过完整编译、纯测试与真实 TCP；170 实际 Godot engine 验收由 root 执行，本交付不自称已开放。168 原冻结包与 build 未修改。此增量基于 a6e 业务源码 + 冻结168 overlay，launcher 由 root 单独处理。

固定注册表仅含168/170。通用 `NewRegisteredRoadNavigation` 同时服务这两个已注册道路，不按地图复制算法；其几何/query 核心与冻结168类名归一化后逐字相同，502条168路径 bitwise parity、旧168完整60项回归通过。旧 `NewSourceRoadNavigation` 与候选原字节保留。169没有注册；已发现真实纹理/动画闭包缺项不能被此能力绕过。

| 模式 | 可玩集合 |
|---|---|
| 无实验 CLI | 原29 native |
| `NEW-map168-point-agent-isolated-test-v1` | 原29 +168；绝不含170 |
| `NEW-map168-map170-point-agent-isolated-test-v1` | 原29 +168+170；必须两图完整校验 |

双端均需 `--configured-world-navigation NEW-map168-map170-point-agent-isolated-test-v1`；新配置 `config/configured-world/maps.NEW168-170.v1.json`，SHA `b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8`。建议独立 save `runtime/new-configured-world-road168-170-v1-save`。旧29/168各自 config/save 原样保留；没有静默迁移、hash放宽、删档或重置。以旧168save配新config会明确拒绝且保持原字节。

## 来源与安全合同

170为原321顶点/319三角、真实共享边路径。规范 entry `(30.81443920597059,0,15.549697909108614)`，真实ground九点复核。runtimeId1000170，resource `10170_dongfanghuazhu`，客户端拾取节点 `NEW_PointRoad170`。guide键遵循 `NEW-guide:25:170` / `NEW-guide:170:168` / `NEW-guide:170:25` 等明确NEW连接。

- kind `NEW-source-road-point-navigation-v1`，rule `NEW-point-agent-on-source-road-v1`；仅radius0，不恢复原半径/高度/动态障碍。正半径或要求高度净空明确拒绝，不静默降级。
- 未恢复原native GUID `e5e279d7d3326a04d9e38a5f129f9d35`。native Availability仍失败，不伪写`unity-native-navmesh-v16`；原29 `NavigationMesh` 和旧profiles行为不变。
- 固定身份表 pin 地图、scene、mesh、entry、完整candidate SHA；外层以独占同一snapshot先hash，再给严格bounded loader clone。未知地图、跨图asset、错误source、重复JSON均拒绝。
- `map.json`、`ground.json.gz`、`rendering.json.gz`、`NEW-navigation170.json`四sidecar以及112张真实PNG完整校验；目录/文件名先验证，不允许路径穿越。没有矩形假地形或native失败回退。
- NEW导航必须位于 `client/assets/maps/10170_dongfanghuazhu/NEW-navigation170.json`；不是`navigation.json.gz`。
- nav manifest `map170-road-navigation-20261026/integration-manifest.json` SHA `c6b6c959305a3ddd01b231199415be8ca9bfc22e6b9f1825c2d19cd3e53ccf80`。
- candidate SHA `0c071e687c821ecfa1f5393ae0e43490e0e97ff26a0e8ba3afbdc1baf3004383`。
- render manifest `map170-render-source-recovery-20261026/manifest.json` SHA `44ad1bcbb696c89377307199f507b4221f0d293bfa03263ea704fd33d8aed745`，115文件/112PNG，9332原source draws。

## 权威移动与呈现

服务端double XZ逐步检查真实segment，原road Y逐步重采样。客户端沿用168已审的double逐段安全平滑：State只Retarget；每帧Advance最多一leg，抵达真实角点即停该帧，剩余dt不跨下一leg。每个相邻帧弦都在原road内；通过后才float渲染，+.29只为呈现偏移。ActorView snap跳过自身无road约束的Lerp，但不是服务器snapshot跳格；每帧仍平滑Advance，FacePoint保留朝向。原29保留旧平滑策略。HUD/详情显示当前NEW168或NEW170，不能宣称与原版体验相同。

## 构建与验证

`build/client` 为1126份源码的物理独立工程，非外部Compile+Link。`physical-client-source-inputs.json`逐份证明authority→physical相同；346个生成ScriptPath均实际存在且不含`..`，BusinessMain=`res://Business/BusinessMain.cs`。可由root按Godot要求将Release原字节stage为Debug，不能重用旧168程序集。

- Shared184 / Server695 / Client1126完整编译均0warning/0error。
- PDB187 /698 /3257文档全部核对，assembly-PDB身份匹配。
- 旧168兼容60项、新170集成27项、19170独立真实TCP7项通过，服务进程已退出。
- 170真实640路线/108621权威步骤、640平滑路线/107981逐帧检查通过。
- 默认29/旧模式30/新模式31、范围拒绝、四文件与纹理tamper、跨图拒绝、entry-ground、guide往返、旧save不动均覆盖。
- 独立review：`source-road-nav-evaluation-20261026/runtime-review170/review-result.json`；没有关键回归，不作为engine准入签字。

本目录 `manifest.json` 是精确168增量：`files`仅变化/新增，`carriedBaselineFiles`列出原样携带文件，应用时不得删除原文件。render115文件由独立manifest合入。实际Godot视觉/操作及最终发布由root串行验收。
