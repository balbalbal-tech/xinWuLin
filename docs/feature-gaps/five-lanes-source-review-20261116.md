# 五方向源码调查快照（2026-11-16）

## 范围

固定仓库 `balbalbal-tech/xinWuLin` 的 `main@16f025e7d7943939df8fa4c6ed8b0be9d4319ff1`。这是基于当前已发布源码与已有证据文件的静态调查，用于后续恢复分工；没有执行编译、测试、Host、Main、Godot 场景或原版 GS。该文档本身不代表五路编码完成或游戏验收。

本次只在以下明确域之间分别核对，不把普通 Business、默认 Configured、Mobile 或 CombatTest 的行为互相归因。保留既有审查限制：不恢复 Lua `_STDERR`／mixed-rehash 分支，不触碰 data-capture01 出生身份竞态与 CP 捕获接线，也不重试发布范围不明的旧 FEATURE-GAPS 候选。

## 1. 战斗技能与怪物 AI 合并路线

- 当前源码分布在 `client/Business/New_ConfiguredWorldMain.PreparedStrike.cs`、`New_ConfiguredWorldMain.ObservedPreparedStrike.cs`、`server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs` 与 `server-business/Online/FieldAi/`。这证明存在多套显式 NEW 准备攻击、观察式攻击和地图限定 Field AI 代码；不能单凭源码存在推断默认入口启用或原版技能／AI 已恢复。
- `QA/ordinary-post-result-attack-cue-v1.md` 明确将原攻击动作限定为已由服务端确认伤害之后的 NEW 表现提示。`server-business/Online/FieldAi/README.md` 将野外反击／追击实验限定为显式开启、默认关闭，并列出地图与原型范围。
- 当前下一步应继续按运行域、launch gate、状态 owner 和实际结算链梳理，把玩家技能、怪物攻击、追击与结果表现分别标出，不因共享战斗主线而扩大启用范围。原版学习、属性、资源、冷却和 AI 选择的缺口仍依 `docs/FEATURE-GAPS.md` 的固定来源专题逐项保留。

## 2. 原版对照／FEATURE-GAPS 路线

- 主索引 `docs/FEATURE-GAPS.md` 保存了按固定原始来源提交和具体功能边界组织的历史材料。其开头含默认 Map25 资源差集、装备反馈与少林 Route4 条目；后续技能／AI 专题明确区分原版来源、NEW 实现、组件检查和玩家流程。
- `docs/feature-gaps/active-lanes-status-20261111/README.md` 仍以 2026-11-11 固定源码截点为主；其中“未接入”“未发布”等历史句子应按所注明的提交和证据范围理解，不能直接覆盖当前 `main` 的近期修复。
- 本轮核对确认应使用“固定来源证据 + 当前 main 状态增量”方式维护，不能覆盖主索引历史文本或重放范围不明的旧候选。本文件不尝试更新任何原版规则，也不对未经重新核实的专题作状态翻转。

## 3. 地图与导航路线

- 当前本地世界地图/位置功能分布于 `client/UI/WorldMapCatalog.cs`、`client/UI/ConfiguredWorldMapView.*.cs`、`client/Business/New_ConfiguredWorldMain.WorldMap*.cs` 和 `shared/New_ConfiguredWorldNavigation*.cs`。现有能力含只读地点/实体目录、路线预览、坐标步行或显式导航动作；目录预览不授予服务器 travel 或导航能力。
- `docs/feature-gaps/default-map25-entry-assets-20261112/README.md` 固定记录：Map25 有 887 个纹理目标；在该报告所比对的 Map8 素材池里，125 个目标可复用，另外 762 个目标／748 个唯一摘要未在该池找到。该数字只描述指定素材池，不能推广为全仓库或全部来源缺失。
- 189 条地图配置分成 29 条 native、150 条未转换、10 条来源转换失败；这些是配置状态，不是全图运行验收。下一步应按已固定的资源差集、授权素材来源和全量入口依赖推进，避免重下已有核心文件或把局部地图成功写成完整玩家闭环。

## 4. NPC 与任务路线

- 当前 NPC/任务客户端与协议可从 `client/Business/BusinessMain.Quest283.cs`、`client/UI/GameUi.Quest283.cs`、`shared/Quest283StoryBridge.cs`、`server-business/Online/BusinessServer.Quest283.cs` 及 `server-business/Online/Quest283Transactions/` 定位。源码显示明确的 owner、移动状态、NPC 接触、journal/read 与 commit 分支；这不等于所有 NPC 或原版任务协议已恢复。
- `docs/qa/ordinary-guide1209-six-task/README.md` 记录职业3的 1207→1208→1209 实际独立链，和前五项任务“全域已重验”是两回事。
- 16f025e7 新增的第三课学习收据目前仍没有普通入口、协议菜单绑定或施放注册：`server-business/Online/BusinessServer.ThirdCombatLesson.cs` 将开关固定为 `false`。`docs/qa/ordinary-third-lesson-sidecar/README.md` 明确该批只是默认关闭的基础设施，运行链启用前还缺后续战斗历史与冷存档等证据。本次不开放该开关。

## 5. 装备与物品路线

- 默认 Configured 域装备/物品相关代码可从 `server-business/Online/SourceItems/`、`client/Business/OrdinaryCraftingProductLocator.cs`、`client/Business/New_ConfiguredWorldMain.TrainingEquipment.cs` 和对应 UI partial 定位。现有功能包含来源物品、训练装备、制作结果查看与奖励实例定位的有限子链；不能与 Mobile 装备服务或 CombatTest 背包混算为一个默认闭环。
- `docs/FEATURE-GAPS.md` 的 `FG-EQUIP-FEEDBACK-003` 已区分原版关页/刷新和当前 NEW 成功回执：当前确认后的物品守恒回执是真实的一类结果，但显式返回后重新只读背包读取是另一类结果；读取失败不能反推前一笔装备提交失败。
- 下一步适合调查当前 Main owner 下的装备动作确认、手动返回、背包新读取成功/失败三段如何组合；原版逐错误码提示与完整物品流转顺序仍不能从现有组件证据推出。

## 工作状态

- 五路均已完成一次当前源码入口与既有证据的定位；这是调查，不是五路编码、全量对照或验收。
- 除本调查文档外，没有源码或配置更改。由于当前云环境没有 .NET SDK，任何 C# 修改均须在取得工具链后针对性构建，成功前不提交 `main`。
- 文档所列既有 `PASS` 仅按其原报告的固定输入、运行域与范围成立；本轮没有重跑或升级这些证据。
