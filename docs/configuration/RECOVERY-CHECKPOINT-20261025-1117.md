# 剑侠源配置恢复检查点 · 2026-10-25 11:17 UTC

**已推进的是云端源证据、只读配置消费者及静态闭合；不是“全部配置完成”，更不是玩法验收。** 按“继续五路推进／先全部配置完了，再测试”保持玩法测试后置。

截面：`balbalbal-tech/xinWuLin` **`0af8ebd33df5b63bb9aad07c08e54da96fd6430a`**。原 GS：`5988037fa7f800370581c30c23d3b12a37655a9c`；原 Unity：`10997606fbcb870f23762487239e6a5fa9f7db72`；独立导出 PNG 取证版本：`c68294fadf3699c5e9892bf28839a628f893071d`。机器可读计数、证据文件哈希及发布前像见[同名 JSON](RECOVERY-CHECKPOINT-20261025-1117.json)。这是新增文档，不覆盖历史报告。

## 1. 源库存 ≠ 可玩数量

| 域 | 已有源库存与边界 |
|---|---|
| 物品 | **195 表、38,339 numeric descriptors**；不能将原始行数解释成发放或装备准入数。 |
| 技能 | **2,895 master rows / 2,835 indexed rows / 2,420 unique scripts**；41 行脚本字段原本为空、19 行缺精确路径；另有 5 行最大等级未知。 |
| 任务 | **1,272 main / 1,870 condition / 1,648 prize rows**；不是可完成任务数量。 |
| 地图 | 693 GS 地图、189 客户端地图；**691 个 GS↔client 关联仍未知**。已有 **29 对原 scene/nav 精确字节及引用证明**，不等于 29 张可入场地图。 |
| NPC | 4,952 个导入宽度行（含保留说明行）、19,808 个四槽位置；源行/槽存在不证明 native 加载、actor 创建或 AI 启用。 |

## 2. 已发布的纯配置／查询能力

- **物品限制**：weapon、cloth、cap、shoe、ring、horse、ornament、armory 共 **8 个部分字段族、16,849 个视图**；其余 21,490 描述符仍不支持该字段族查询。不是完整 `CanEquip`，也没有执行装备判定。最新 [armory 证据](../item-configuration/native-restrictions/ARMORY_ADAPTER.md)发布于 `87d203f888c17b322816e6585c0f53cc326db590`。
- **技能 V1–V4 合并查询**：51 个固定输入；可读 **29,946 master-row levels / 24,191 unique-script levels**，分别以 29,985 / 24,210 为 indexed 分母。仍有 **19 个无效 unique-script levels**（展开别名为 39 row-levels）；这与“19 条缺路径 master rows”不是同一组。见[查询及复现](../../tools/skill-configuration-query/README.md)，发布 `197b846ff88ede3e3d9fdea0300264ea800d234e`。**空脚本 native 表默认值／优先级证据仍待完成，不能宣称 default-only 技能已经实现。**
- **任务 finish 配置计划**：1,272 主行中 **1,268 可投影、4 阻断**，`RuntimeEnabled=false`、`TransactionAuthority=false`。924/949 缺 7001/7002；1007/1009 的 `Plate` handler 未解决。已有 [finish plan](../source-task-finish-consumption/README.md)（`d3fe58b9caa2d23af7251db85a0386aff4f34627`）及 [Item 源链接](../source-task-finish-item-links/README.md)（`1585106b20d8781961468814524f260874aa14d1`）：**746 个 Item occurrences / 2,934 条有序候选链接**；保留 **479 个 canonical 多候选、13 个无匹配**及 **9 个 UnsupportedArguments prize rows**。源匹配不证明可获得、可删除或可完成；不选择赢家、不产生事务。
- **NPC**：[四槽源引用](../source-monster-skill-references/README.md)保留原字段；[条件式 key prelude](../source-monster-drop-item-reference/native-key-prelude-v2/README.md)仅解释 123 个空名称 + 4 个空 Genre 的条件式提前跳过，**新增 key 为 0**，实际加载／完整 row eligibility／重复键赢家仍 Unknown。最新[有符号槽选择器](../source-monster-skill-selection/README.md)需要显式假设 actor state 与显式 EAX draws；默认 state unavailable，不创建或调用 RNG。6,104 个正 ID 引用与 6,100 个复制赋值是不同阶段，另 13,708 槽清零。三处源 chance **500 → BYTE 244 → signed weight −12**，绝不改称百分比。已证真实 `KActiveAttack2AI` member context；**common-loop 安装、归属及调用链仍未闭合**，没有 live AI。

### 地图：七个限定静态源集合

| 客户端图 | source payload / meta | 原始↔导出 PNG 身份 | 独立 / 共享 |
|---:|---:|---:|---:|
| 25 | 2,191 / 2,189 | 887 | 887 / 0 |
| 8 | 1,068 / 1,066 | 382 | 382 / 0 |
| 9 | 689 / 687 | 187 | 187 / 0 |
| 105 | 318 / 316 | 113 | 112 / 1 |
| 67 | 472 / 470 | 171 | 171 / 0 |
| 38 | 1,139 / 1,137 | 482 | 481 / 1 |
| 71 | 689 / 687 | 223 | 223 / 0 |

按各地图身份出现项合计 **2,445 = 2,443 独立 + 2 共享**，不是跨地图去重总数，也不是两次独立下载都已证。闭合的是固定 converter 声明的静态源集合，**不是全 Unity scene、renderReady 或运行激活**。Map9 的原始 null texture cell 保留，`tilemapSourceSemanticallyComplete=false`；Map8 禁用 renderer 的外部材质仍在该限定闭合之外。详见 [25/8](../map-source-linkage/STATIC-RENDER-CLOSURE.md)、[9](../map-source-linkage/MAP9-STATIC-RENDER-CLOSURE.md)、[105](../map-source-linkage/MAP105-STATIC-RENDER-CLOSURE.md)、[67](../map-source-linkage/MAP67-STATIC-RENDER-CLOSURE.md)、[38](../map-source-linkage/MAP38-STATIC-RENDER-CLOSURE.md)、[71](../map-source-linkage/MAP71-STATIC-RENDER-CLOSURE.md)。仅据 compile mirror 缺少地图文件不能推断未发布；这里依据逐项发布回执与实际 overlay 报告。

## 3. 实际部署输出／准入边界未扩张

- 本轮没有部署。preflight 中 `deployed*` 指构建输出内的配置/资源，不是线上服务探测。既有 **26 runtime-cost rows**及配置 SHA256 `9b14a89bf32ca3cf7c43813ce9be7de9de5d2fb61b4a6c5ca578ae5765777aed` 未变；无新增施法、发放、装备、任务事务、地图准入或自然 AI。
- 默认的特定 `StarterStory` 源目录仍为 **261/262/263**；该范围不代表游戏只有三个任务，也不抹去其他既有任务目录。
- selector 集成后的真实 Host Release 构建 **0 warnings / 0 errors**；**660 个 PDB source documents，0 mismatch**。11:20 UTC 针对此截面再次逐文件重算，660/0；随后其他增量继续修改共享编译副本，不纳入本固定截面。DLL/PDB 哈希写入 JSON。该证明不是客户端构建或 CI 证明。
- 最新名为 `integrated1103` 的配置 preflight：构建 0/0、结果 `complete=pass`、stderr 为空；JSONL 与 V4、[已发布 JSONL](../verification/configuration-startup-preflight-20261025.evidence.jsonl) **逐字节相同**（13,978 bytes；SHA256 `ca5d94d3f5385108720d7d33f3c2d886e8ca8ab29c86cc0b96238d9132dd5ed1`）。这与上面的最新 Host 源图是不同范围的证据，不能把 preflight 说成遍历所有新配置或完整回归。

## 4. 下一步与阻断状态

| 状态／目标 | 已完成 | 下一步与原因 |
|---|---|---|
| 待完成：空脚本 41 行 | 原始字段、最大等级状态均保留 | 闭合 native 表默认值加载及优先级；发布前不合并为可执行技能。 |
| 未解决：19 精确脚本路径 | [固定版本目录与已有备份索引复核](../skill-configuration/missing-exact-source-v1/README.md)，**0 recovered** | 继续寻找有出处的精确身份字节或原生路径解析证据；不猜别名，不推断用户现在必须上传。既有一次 parent 404 是未解决取证，不是权限拒绝或全局不存在证明。 |
| 未解决：4 个任务计划 | 缺引用／Plate 原样保留，Item links 不解除阻断 | 查 7001/7002 的源定义及 Plate 初始化/handler；之后才能缩小配置缺口。消耗、回滚及持久化契约另列。 |
| 待完成：物品／NPC | 部分字段族、条件 key prelude、显式输入选择 leaf | 补完整条件、真实加载及调用归属证据；不把部分证明提升为 native equip/AI。 |
| 待完成：地图 | 29 对 scene/nav；7 个静态源集合 | 继续其余源集合及 Addressables 物理绑定；691 个 GS↔client 未知关联仍阻断新增关联。 |
| 后置：玩法验收 | 本截面未执行 | 配置恢复与源语义缺口缩小后再安排；当前不运行原 GS/Lua、Host 服务、客户端 GUI、联网、存档、掉落或端到端玩法。 |

本次文档整理没有被拒绝的执行动作；上表区分“待完成”和“证据未解决”，不把它们包装为审批阻断。后续若出现拒绝、未确认执行或权限问题，应记录准确动作、目标、原因和已完成工作，不跨通道规避。

## 5. 可复现的配置检查

在固定版本的**完整独立副本**中操作（不是只含 delta 的目录）；.NET SDK 8、Python 3 及地图工具既有 PyYAML 为前提。不启动 Host 服务，不执行原 GS/Lua。以下是复现命令，不声称本次文档整理重新运行了全部检查：

```sh
dotnet build server-business/Online/Jianxia2.BusinessHost.csproj -c Release -m:1 -p:UseSharedCompilation=false
dotnet build tools/configuration-startup-preflight/ConfigurationStartupPreflight.csproj -c Debug -m:1
dotnet tools/configuration-startup-preflight/bin/Debug/net8.0/Jianxia2.BusinessHost.Tests.dll --source-root .
python3 -B tools/skill-configuration-query/query.py .
python3 -B tools/skill-configuration-query/test_query.py . --report /tmp/skill-query-checkpoint.json
python3 tools/source-map-relations/verify_static_closure.py --config-root config
for id in 9 105 67 38 71; do
  python3 tools/source-map-relations/verify_map${id}_static_closure.py --config-root config
done
python3 tools/source-monster-skill-selection-check/audit_source.py server-business/Online/CombatTestMap/Resources/npcs.original.txt
```

物品与任务的真实 checker 项目及参数分别见上述 armory、finish plan、Item links 文档；地图完整重推需要各 layout 声明的原始 witnesses。缺 fixture、跳过检查或零测试不能报告整套通过。新版本 pin 不符时先核对并版本化，不删除 pin 求通过。**无完成百分比、无全局完成声明、无继承旧 CI 结论。**
