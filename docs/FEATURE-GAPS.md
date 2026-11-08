# 原版差距：普通地图目录与传送入口

本页仅审计当前 main `b40e2c87871573553ad2340f415fc12a3b67d7a2` 的普通启动→地图目录→传送入口，2026-11-08。不是全项目完成度，也不是实际运行报告。

## 可行动结论

- **189个目录行不等于189张可玩地图。** 两个BAT使用 All31/ManualLevel/CharacterDirectory；启动脚本选择 maps.NEW168-170.v1.json 和168/170隔离点导航模式。配置含29张native导航候选、2张NEW道路点角色候选，其余158张不能仅凭目录记录开放。资源检查还会收窄候选，All31存档入口要求精确地图集合，否则拒绝启动，不会自动降级为任意残缺地图子集。
- **普通新人物默认25，旧人物不是被强制搬回25。** StartMap只为新存档选择初始图。25的来源传送点281指向46（罗浮山），但46当前不在导航候选集合；282→9、283→8只通过目录集合条件，是否可通行仍需要导航、位置、接触及Host验收。
- **保留来源入口与NEW导游网络是两套证据。** 数据含295条Portal；78条来源图在候选31图内，37条目的图也在候选集合。这37条尚未验证导航/接触，不能叫“已通37条”。Host在最终PlayableMaps之间另外生成“四海传送使”网络；该网络可达不等于原版传送网络恢复。
- **有来源入口但无目的地，不能按名字猜。** 候选图86的入口409、候选图107的入口457缺目的图。先追溯目的地/到达坐标的可信来源；保持不可用提示。不要填最近地图或导游坐标来伪装原版入口。
- **当前普通路径不是MobilePortalTravel。** 生产链是 New_ConfiguredWorldEntry→NewConfiguredWorldCatalog→NewConfiguredWorldTravel；其他Mobile入口的协议回归不能替代这条路径验收。

## 给地图路的下一步

1. 先整合核验已有入口状态反馈候选，再以25→46等具体来源行验收其“目标不可用”与“尚未观测”区别；保留NEW导游与来源入口的来源区分，禁止只改UI Available或移除服务端门。
2. 若新增46或其他地图，需要导航/资源闭包、普通All31精确集合策略、人口/怪物配置及服务端存档兼容策略一起评估。只添加地图目录行无法让普通启动成功，不授权迁移旧存档。
3. 对已在候选集合的来源点先做实际导航入口与落点核验，再做同一普通构建的接触、跨图及重新入场测试。当前主图目录的首段要求观测为Available；后续路段可以是未验证参考，不能把路线预览当服务端能力票据。

## 原版证据与测试边界

此处“来源”指仓库内保留的客户端worlddb配置，不是本轮重新读取原GS。配置明确 originalGsPairingRecovered=false；population覆盖声明均为 RetainedClientRowsNotOriginalVerified。原GS地图外键、坐标换算、脚本/活动门及未列出的动态入口仍未由本项恢复。零来源入口不证明原版没有入口。

[逐入口分类、来源摘要和静态核验](map-entry-reachability-20261108/README.md)固定12个输入文件，33项检查通过，其中5项只是纯分类fixture。没有启动Host、Godot、原GS或Windows BAT，没有确认189/31/37中的任何一个数代表本轮实际运行数量。

## 已发布但未入main的相关候选

远端独立分支 `cloud/map-unverified-portal-status-20261108` 已发布 [1c83f7ec7903c775f8dde4896f3d2f0acef96b4f](https://github.com/balbalbal-tech/xinWuLin/commit/1c83f7ec7903c775f8dde4896f3d2f0acef96b4f)，区分未核验入口与已确认不可用的文字提示，并将AvailabilityKnown传给行标签/tooltip。已读取其源码和报告；报告记载40项C#断言、4项静态绑定检查，不含Client/Godot/Host验收。本轮未重跑这些测试，也未合并该候选。上述main快照缺口不能解释为全项目尚无此实现；下一步是集成后核验，而非重复开发同一反馈。

## 普通技能入口与来源配置

[普通技能可达审计](ordinary-skill-entry-audit-20261108/README.md)区分已嵌入的2895行来源配置、旧模式已有生活技能页、普通入口实际Attack目标请求。普通wire无SkillId/SkillLevel，不能用配置数量宣称技能体系完成。当前普通伤害已有有界来源算术和NEW输入，按钮“没有原版公式”的提示需要收窄；这不是新增学习授权。已对314个非隔离发布head的五条精确路径查重，未见不同版本，但不排除其他路径/模式或后续提交。

## 原版NPC组件接入前的Host映射

[身份、双时钟与生命周期清单](ordinary-npc-adapter-boundaries-20261108/README.md)固定普通Host已有边界：配置PrototypeId不等于当前目标生命；进程TickCount64与持久逻辑毫秒不是同一时钟；恢复保留实例并更换epoch，复活递增generation。原生owner/index/frame/距离需要逐项映射证据，不能仅把组件加入工程就宣称实战接入。现有恢复fixture已定位，本轮仅37项静态检查，无Host运行。

## 已发布候选的实际接入关系

[任务unified、装备与地图衔接审计](published-entry-seams-20261108/README.md)确认任务ecf已经包含装备claim-v2祖先，但同一TLS route明确不协商equipment/upgrade，且movement保持同Map/Epoch；不能把已有代码误称为默认玩家一条链已打通。地图状态候选与任务改动文件无交集仅是静态结果。另列completion取消/失焦/进行中关闭的动态覆盖缺口，供任务路继续验证。

## 来源取消字段与真正放弃任务

[六任务取消字段投影审计](ordinary-quest-abandonment-gap-20261108/README.md)确认1204–1209保留cost10/ID0，但普通QuestDefinition与ActionKind没有放弃/费用操作；CancelContact仅撤销临时能力，原giveUp按钮明确只读刷新。新查320个非隔离发布head的7种GenericQuestCore tree和7种journal view，结论限定这些路径。成本单位及原规则未验证，不能猜扣费或以删除任务代替恢复。

## 怪物来源字段的实际消费边界

[来源人口到普通Host矩阵](ordinary-monster-source-consumers-20261108/README.md)确认joinCombat/undead/keepDirection等门已经消费；aiScriptId/senseRadius等仍留在完整原型支持记录，未投影为普通调度规则。1183源sense0不等于NEW Detection6；OutCombatRevive=false与Respawn=true可同时存在，不能混用。新审计提供64原型字段及46反例行，仅建议来源诊断/防误映射验证，不开启攻击或猜原版语义。
