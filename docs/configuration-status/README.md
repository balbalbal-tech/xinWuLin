# 全量源配置导入状态与累计编译收据

截至 2026-10-24。机器可读明细见 [status.v1.json](status.v1.json)。原始 GS 配置固定于 `balbalbal-tech/gs` 的 `5988037fa7f800370581c30c23d3b12a37655a9c`。

## 三种状态不可混同

- **已导入配置**：原始字节、行、引用、坐标和未支持原因已保留，可由严格消费者读取或查询。
- **已开放运行**：仍由现有显式玩法策略、资源绑定和容量限制决定。本批导入没有自动开放所有技能、物品、任务、NPC 或地图。
- **已完成功能测试**：本轮仅完成编译及有界资源/配置完整性检查。按“先配置、后测试”的要求，功能回归与 GUI/实际游玩验收延期；编译通过不能替代它们。

## 各系统覆盖与缺口

| 系统 | 已导入/索引 | 仍明确保留的限制 |
|---|---|---|
| 技能 | 主表 2895 行；既有学习列表 1245 行；14475 个关系字段槽，952 个正数候选中 949 个可解析；604 条学习列表声明边 | 3 个数字引用未解析。配置不自动授予技能或补全等级脚本、目标、费用、效果。既有 Type1 主技能限定配置为 6 家族、视觉收据为 5 家族，不能把它们当作全游戏可执行总数。 |
| 物品 | 195 个源文件条目；193 个取得精确字节，其中 179 个可解码、14 个保留不透明原字节；94395 个物理行（含表头），38339 个数字描述符行 | 2 个源文件尚不可用：`settings/item/item_use_add.ini`、`settings/item/pet_summon.txt`，不据此宣称仓库不存在。既有装备定义 87、发放计划 28 不因导入扩大。 |
| 任务 | 主任务 1272、条件 1870、奖励 1648、对话 3756 行；保留 146862 个原始单元格，索引 6360 个表达式、6930 个 token | 22 个缺失引用、38 个未解释表达式；接取/完成对话各缺 52 个引用。既有选定任务片段 261–263 及其他既有准入规则不变；名称匹配不能自动选中 NPC 联系对象。 |
| 地图 | 693 个 GS 地图定义，其中 server-1 选择 318；完整源身份与证据保留 | 仅保留 2 个既有显式 NEW 关联，其余 691 个没有新增运行绑定。GS ID、Unity 地图 ID、场景资源 ID 不因同名或同数相等。未宣称全地图渲染/导航/入口资源完整。 |
| NPC/怪物 | 4952 个物理模板行；693 图均有配置状态；合计 461 条动态记录、32933 个原坐标候选点、3814 条固定记录 | 632 图严格导入，61 图仍阻断。全局 Unity 模型映射仍为 4952 个 null；NEW 显示回退不是原版模型映射。未自动激活地图、生成 NPC 或选择模板赢家。 |

NPC 名称保留 4945 个非空行、4672 个不同非空名称；显示查询状态为 4646 个唯一名行、299 个歧义行、7 个空名行。重复名称没有被合并。

怪物主配置保留 `443 / 32261 / 3716` 条动态记录/候选点/固定记录；独立 **Unlinked** 补充再保留 `18 / 672 / 98`，二者合计与原库存精确一致。61 个阻断原因分别是：39 个缺 INI 观测、17 个缺 DAT 观测、3 个缺 sort 名称、1 个重复 section、1 个 DAT 大小不符。缺少观测不等于仓库不存在；未关联记录不等于可运行生成计划。另有 61 个 loose 文件已恢复并通过字节数、SHA256、Git blob 三重核对。

源证据与消费者：
- [技能覆盖](../skill-configuration/COVERAGE.json)、[技能关系](../skill-configuration/RELATION_COVERAGE.json)。
- [物品覆盖](../item-configuration/COVERAGE.json)、[最终物品分片清单](../../config/item-configuration/all-source-items.v1.parts.json)。
- [任务原始配置](../../server-business/Online/StarterStory/Resources/source-task-configuration.v1.json.gz)、[任务引用完整性](../../tools/source-task-configuration/reference-integrity.v1.json)。
- [地图配置](../../config/source-map-authoring/maps.v1.json.gz)。
- [怪物主清单](../../config/source-monster-authoring/manifest.json)、[未关联原记录](../../config/source-monster-unlinked/unlinked-components.v1.json.gz)、[NPC 显示清单](../../config/source-npc-presentation/manifest.json)。
- [实际怪物 C# 消费者](../../server-business/Online/SourceMonsterConfiguration.cs)，经现有 `SourcePopulationAudit.LoadImportedConfiguration` 显式读取，返回只读的 Imported / Blocked / Unlinked 查询结果。

## 最终累计编译与资源联接：通过

最终累计包含 portable/performance、技能与关系、任务与引用索引、怪物 C# 消费者、NPC 显示加载器及**最终物品 42 叶/32 分片版本**。

- Shared：0 警告、0 错误；170 个物理源码文档与 PDB 一致，0 差异。
  SHA256：`0dbfbd00da81cb5e77b8f6d0ac9da142607ac9bb41ec0ab7c2b1945b0d03ca66`。
- Host：0 警告、0 错误；610 个物理源码文档与 PDB 一致，0 差异；明确引用上述新 Shared。
  SHA256：`20861f1b2a3f279bf0e1214244ba622764cdceebf7071ff717b3cfc4ce3ad96a`。
- 实际程序集的 49 个嵌入资源已核对。物品 32 片均不超过 204800 字节，逐片、合并压缩流和解压内容的长度/哈希及 schema 均匹配；压缩合计 6493197 字节，解压 50460324 字节。技能 coverage 资源和两个任务配置 Content 的哈希也一致。
- 资源采用加法合并，保留既有资源；旧物品单一大 gzip 资源名已排除。没有变更默认启动、运行授权或功能测试范围。

**状态更新**：本收据明确取代较早物品 `COVERAGE.json`/说明中“累计编译待完成”的历史表述。物品最终分片已经参加本次真实 Shared/Host 累计编译；原有源数据缺口以及功能测试延期的说明仍然有效。

## 原字节补充修订

地图 813 的 `maps/世界地图/天机搂.ini` 已从固定 GS 树精确恢复（141 字节，Git blob `c2f34e00d3c5f0d10fff580a5af413d43489dd6e`），通过原严格解析器和已有生产配置消费者的 schema 校验。该图从 Blocked 转为 Imported，因此最新状态为 **632 / 61**；怪物记录总数、原坐标、运行准入和上述编译程序集均未改变。证据见[原始源文件观测](../../config/source-monster-overlays/map813-source-witness.v1.json)。其余 56 个缺文件观测对应 38 个唯一路径，均在固定版本的完整直属父树中核对为无精确或大小写/编码规范化匹配；未用相似名称代替。
