# NEW 全地图人口投影（不是原版 GS 刷怪权威）

用户于 2026-10-26 明确允许将保留的客户端 worlddb 行用于独立、标注清楚的临时测试世界，之后再与 GS 校准。本配置不混用旧存档，不给旧 GS 地图 ID 增添推断对应关系。

## 数据与覆盖

- 保留输入：`worlddb.bin`，SHA-256 `53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7`。这是 **NEW authoring 输入**，不是已证实的原版 GS 人口。
- 读取字段布局：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 的 `CreatureSpawn`、`CharPrototype`、`StaticObjectSpawn`、`SObjPrototype`、`TeleportPoint`、`MapInfo`、`string_text_list` 和 `DBMgr`。每个 schema 的 Git blob、字节哈希、每表数量/偏移/解压校验在 `derivation-evidence.json`。
- 解码 189 个地图、29,896 条 creature_spawn；14 条未进入运行配置：10 条 `map_id=999`（map_info 不含该图），4 条 `entry=0`（无模板）。所有例外明确列在证据文件中。
- 运行投影：**1,152 NPC、28,730 怪物、295 传送点**，共 **30,177** 个实体；单图最大 **946**。149 个地图有保留人口行。40 个地图没有已配置行，**不是原版空图的证明**；每图 original NPC/monster count 均为 null。
- 原始字段（包括全部原始 flags、脚本 ID/参数、level、map_type、stageIndex、trait、radius、respawn 参数）完整留存在 `retained-source-fields.gzip-base64.json`（gzip-base64 文本载体，解码为 `retained-source-fields.json.gz`）；该文件仅用于审计，不进入脚本解释器。每个运行实体还保留 source table/row ID、原始行字节 SHA、原始模型 ID、原始 charElite/charRace 和 map_type。
- 地图 ID 直接取行内 `map_id`；位置直接取 `x/y/z/o`，没有按名称推断地图，也没有移植 GS native XY 到这些位置。

## 明确的临时规则和与原版的差异

1. `NEW-preview-all-spawns`：每条可解析 creature_spawn 在其 client map 内显示一次。没有执行原始脚本、trait、stage 或活动条件，未重建波次、实例隔离或服务器动态生成。全部条件原字段仍可审计；未知的脚本生成数量/位置不编造。
2. `NEW-retained-client-row-placement-v1`：使用保留 XYZ/o 作为独立测试世界的放置参数；不是已证实的原版 GS 坐标转换，也不为这些点声称导航可达。人口显示与移动/传送导航验证分离。
3. 显示角色分类：原客户端 `Creature.IsNPC()` 判定 `charElite==1`，`IsFriendly()` 判定 `charRace==3`；本 NEW 投影把两者归为非战斗 `Npc`。其余 elite 2–7 归为 `Monster`，包括 255 个 hostile/elite7（原客户端称 SevenType），这部分统一显示分类是 NEW 规则，不冒称原版战斗规则。模型占位不改变角色、名称或 source ID。
4. 名称使用客户端字符串键 `(STRING_TEXT_TYPE << 32)+prototypeId` 的中文值，字符类型 9 / 静态物体类型 13；此次没有缺失名称。未绑定的 NPC 功能不会因显示出来而自动宣称已实现。
5. NEW 实例 EntityId 为 `100000000+creature_spawn.spawnId` 或 `200000000+staticobject_spawn.spawnId`，与原始 SourceId 分开保留。
6. NEW 生命周期：每次进入地图创建一个 bounded session；所有死亡/重生操作绑定地图 epoch 和实体 generation。只有 Monster 可以进入死亡状态；源行 isRespawn 标记为真时用 **NEW 固定 30 秒**重生，不把源模板 min/maxRespawnTime 的未证实时间语义冒充已还原逻辑。卸载释放该 session，旧 epoch/旧 generation 不得操作重入后的实体。此模块不授予攻击、伤害、掉落或奖励权限。
7. 295 传送点中 291 有直接 `staticobject_spawn.entry → sobj_prototype.teleportPointID → teleport_point.Id` 目标。409/457/474/475 四行是 `teleportPointID=0, playScriptIds=[16]` 的脚本传送点：**显示，但目标为空/不可使用，不由名称猜目标**。20 行源与目的 map_type=16，保留为可见实体，但普通 type1 传送服务须拒绝。剩余链接仍须经过实际导航/到达位置/地图可用性检查。
8. 与 runtime lane 的新增引路人/地图连接政策分离：那些是额外 NEW portal，不计入上述 295 保留行，也不混进 source row 数量。

## 空配置覆盖（仍保留地图）

130, 131, 132, 133, 135, 136, 137, 138, 139, 140, 141, 142, 143, 144, 145, 146, 147, 148, 152, 153, 156, 157, 158, 159, 160, 165, 167, 168, 169, 170, 171, 506, 508, 509, 510, 511, 513, 514, 515, 516。

## 与 GS 证据的分界

现存 `config/source-populations-v1` 是另一条固定 GS revision `5988037fa7f800370581c30c23d3b12a37655a9c` 的证据链：693 地图、547 动态声明、461 记录、32,933 候选点；源报告 3,814 固定记录，但当前配置仅物化 48 条，并报告 8,692 未解析 region。这些数量不是 live population。它们 **没有**因本次 NEW client-ID 世界而得到通用 GS→client 外键，本模块没有读取或执行 GS/Lua 来补猜人口。

## 消费与验证

- `NewConfiguredPopulationCatalog.Load(absolutePath)` 读取运行配置，校验固定输入/schema pin、角色/ID 命名空间、每图数量、重复字段、有限坐标、外键和完整/全空目标组。运行时按 ClientMapId 取得该图实体。
- `NewConfiguredPopulationSession.Create(catalog,mapId,epoch)` / `Snapshot()` / `TryMarkDead(epoch,id,generation)` / `Tick(epoch)` / `Dispose()` 是实际 host map-entry/exit 生命周期使用接口。
- 纯检查 `tools/configured-world-population/check/ConfiguredPopulationCheck.csproj`：覆盖全部 189 图、数量/角色/原始类型、旧 epoch/generation、重生次数、卸载取消、重入独立性与坏配置拒绝。没有执行引擎、旧 GS、Lua、监听器或用户存档。
- 可再生成命令：`python tools/configured-world-population/derive_population.py --worlddb PINNED_INPUT --decoder tools/decode_unity_worlddb.py --schema-root PINNED_LOGIC_SCHEMA_ROOT --output-root OUTPUT`。schema-root 采用 `Assets/Scripts/Assembly-CSharp/Data/` 与 `Core/GameTime.cs` 布局，文件字节必须匹配证据中的 jian2Code pins。

## 文本打包

推荐运行配置 `config/new-configured-world/population.packed.v1.json`；它是 gzip-base64 JSON 封套，解码后与作者生成的 `population.v1.json` 完全相同。两者均可传给 Load，逻辑 IdentitySha256 统一为原始 JSON 的 SHA，而非容器字节 SHA。读取限制为 8 MiB 封套、4 MiB 压缩内容、128 MiB 解压上限，校验压缩与解压 SHA、实际长度、完整JSON与重复字段，拒绝嵌套封套。发布只需 packed 文件；plain JSON 可由工具再生，不需重复进Git。
