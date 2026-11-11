# 1267 的真实升3入口与650奖励根

**范围：静态源码对照，未执行任何生产组件或玩家流程。** 当前实现固定为 `xinWuLin@54f09c3d06f0c92beca417f124b027f48f084e13`。本专题补足已有 FG-GUIDE-001 至004之外的“新角色如何取得等级资格、哪一步实际写根”。不重述原PlayExplorer协议，也不把组件模拟回复当服务端凭证。逐源Git blob、SHA256、行范围和原行JSON pointer见 [evidence.json](evidence.json)。

## 1. 真实新角色从1级、0经验起步；升3需要10+20

[角色工厂27–32行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/Online/CharacterDirectory/NewDefault1267CharacterWorldRootFactory.cs#L27-L32)要求 `DerivedLevel=1`、`TotalExperience=0`、Reviewed partition为空，不能用预置3级代替玩家入口。

实际项目把 `All31ManualLevelAggregate/config/auto_paly_levelinfo.decoded.bin` 嵌入为 `level-table.bin`。本次静态读回该文件5281字节，Git blob `e7143e456c5c70d1270fba611ea2b1478bee99c0`，SHA256 `7966e93cca571e0a9601e0bf4e669813dd67a7eb2e27c0eb5bec4a2eaef415b9`，与固定树一致。按[真实LevelTable读取布局](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/ManualLevelLedger/core/LevelTable.cs#L14-L22)解码：首字节120；每行44字节；第1/2行Exp位于文件偏移5/49，各为10/20。第3行Exp40是3→4的下一次费用。

[LevelTransactions25–35行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/LevelTransactions.cs#L25-L35)每次按当前等级取Cost，只新增一条升级收据，只升一级。因此1→3需要两次独立确认、累计花费30经验。只累计经验不会自动升3。`CreationSeedLevel`继续为1，实际资格读 `DerivedLevel`。

**这是NEW显式逐级扣费策略，不是已恢复的原服务端升级算法。** 本次原字节哈希恰与历史SourceSha256常量相同，但验证来自文件本身，不能由常量冒充运行时资源身份。

## 2. 已有同根经验入口，无需先造1267奖励

固定实现支持职业编号1/2/3。静态最短候选分别为：

- 职业1：1201接取、Talk、Submit，Submit增加70；模型的NEW位掩码门只接受职业1。[QuestModel284–312行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/Quest1201/model/QuestModel.cs#L284-L312)。
- 职业2：1204；职业3：1207。[固定六任务原行容器](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/config/new-configured-world/ordinary-guide1206-1209-source-deployment.v2.json)的两个源行均minLv1、无前置、Talk条件、奖励70，职业mask分别4/8。当前[Eligible48–54行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/GenericQuestCore/core/Recovery.cs#L48-L54)按 `1<<Career` 检查；这不额外证明原服务端位掩码规则。

这三条不是独立经验仓：1201经[Quest1201View7–22行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/Quest1201StoreView.cs#L7-L22)写同一Aggregate；1204/1207经[GenericRootTransactions68–77行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/GenericRootTransactions.cs#L68-L77)将交易写进同根GenericRoot。当前Host的Manual、normalGeneric和default1267共享实际save/lease；1201会话在map1建立，报文路由先停移动并同步真实位置。[Host253–264、285、734–740行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/Online/New_ConfiguredWorldHost.cs#L253-L285)。

因此可准备“对应职业第一笔70→Manual扣10→Manual扣20→3级余40”的真实集成路径。尚未证明客户端每职业实际可完成该旅程、地图可达、NPC交互与网络运行成功。

## 3. 1267本身不要求先完成1206或1209

[保留原1267行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/config/reviewed-task-candidates/guide1267-1269-admission.v1.json) sourceJson SHA256 `fdfb2c78a846354bbdf861c707a8f31dc6659194207a1c34eb239a7a67765dbc`：minLv3、maxLv0、reqQuests=null、career/sect/gender/camp均0。目标是Guide8、次数1，publisher spawn13548/prototype1067，verifier13547/1068，均map1。自动接取/交付均false；原奖励字段为Exp650、chance0、isExtra=false。

当前[ReviewedGuide1267Admission35–37行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/GenericQuestCore/core/ReviewedGuide1267Admission.cs#L35-L37)明确1267前置为空。1201/1204/1207是可用经验来源，不是新加的1267任务前置，更不能把1206/1209的650当必经流程。

以上原行/客户端归档延续 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8` 的既有来源链，不等于原GS实际验证了这些条件。原表容量标志和取消费用仍不是已恢复的服务端经济规则。

## 4. 四次业务写入不是四页，更不一定是相邻全局revision

固定[HostSession90–111行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/Online/ReviewedGuide1267/NewDefault1267HostSession.cs#L90-L111)与[CombinedGuideRootJournal15–19、195–204行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/CombinedGuideRootJournal.cs#L195-L204)组成：

| 步骤 | Reviewed partition revision | 内层任务revision | 持久效果 |
|---|---:|---:|---|
| 首次BeginAccept→Attach→QuestEngine构造 | 0→1 | -1→0 | 空Genesis；尚无任务、无奖励 |
| 四页逐页ACK | 不变 | 不变 | 只推进临时页/token |
| ExecuteAccept | 1→2 | 0→1 | 同instance的Active、progress0 |
| Host确认实际Guide8到访 | 2→3 | 1→2 | Ready、progress1、到访收据；零经验 |
| ExecuteSubmit | 3→4 | 2→3 | Completed、唯一650奖励收据 |

首次BeginAccept并非完全只读。源Contact先核实际等级3、准确NPC和1.5距离内，之后Attach写空Genesis，再提供第一页。取消只清会话证据，不撤回Genesis。若之后冷重连，已有partition但未attach的会话会ReadOnly。不能把“未点最终接受”解释为“保存从未改变”。[Host35–52行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/Online/ReviewedGuide1267/NewDefault1267HostSession.cs#L35-L52)。

四次业务写入各自记录真实 `RootRevision` 和 `BeforeRootSha256`。移动、其他任务或Manual交易可夹在其中，不能把partition计数当全局StoreRevision。有效主线保持同一连接、life和map owner；换图、死亡、冷恢复的1267续接另有缺口。

## 5. 650落盘与回复的真实边界

实际到访由Host在 `path.Count==0` 时调用TryCommittedVisit；[visit验证8–20行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/CombinedGuide1267VisitValidation.cs#L8-L20)要求同Active instance、同源目标、实际前一根、owner/pose和三维距离平方≤2.25。只推进Ready，不加经验。

提交必须在实际verifier接触内，以一次性capability和精确完整root CAS调用Confirm。固定[submit144–151行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/CombinedGuideRootJournal.cs#L144-L151)同时要求Ready、交易哈希链、确切650和Completed，奖励receipt绑定角色、任务、instance、源hash、经验与deployment。随后写同Aggregate的Reviewed partition，`TotalExperience`由各持久奖励分区合计；不另造UI650账。

[Store199–222行](https://github.com/balbalbal-tech/xinWuLin/blob/54f09c3d06f0c92beca417f124b027f48f084e13/server-business/All31ManualLevelAggregate/store/FreshCombatQuestStore.cs#L199-L222)先验证完整下一根，再写snapshot和发布commit，之后更新当前root。特定写入异常锁定OutcomeUnknown，不得补发奖励。Core还核journal ack、交易hash、after hash和同world，再向Host返回Applied；网络成功交付仍是另一层事实。

原 `QuestChequeReward.LoadFromBuffer` 只读入float chance；没有给出0的发奖语义。NEW loader只接收该字段为0的单一Exp奖励，并用明确 `NEW-guide1267-deterministic650-once-v1-not-original-chance` 策略确定发650。**不能称原版0%或100%，也不能说已证原版按概率发奖而NEW改为确定发奖。**

## 6. 下一步最小集成验收，不改变已有安全边界

1. 各职业新建同schema22根，从1级/0经验开始；实际1201、1204或1207提交70。读取对应持久收据，不灌预置经验。
2. 走实际Manual Open/Confirm两次，核10/20、两个唯一operation/receipt、前根、commit revision、DerivedLevel3及余40。Manual只读返回或Prompt都不是升级。
3. 在同连接/life/map owner上走四次1267业务写入；每步读取真实root、instance和receipt。仅在最后650确定提交且权威Read返回后显示余额。若没有其他奖励或升级，预期Earned720、Spent30、Available690，这是算术预期而非已跑日志。
4. 单独核首BeginAccept后取消/断线，以及四页阅读超时。当前四页共享Begin时的10秒窗口：ACK轮换token但不刷新deadline；ContactWorld也按原deadline核每页。快速合成ACK通过不能证明人类能完成阅读。本专题不修改时限。
5. 核旧root、旧owner、重复请求、Unknown、死亡/切图和冷恢复不重复奖励；明确区分预期只读与支持续接。schema22必须继续与observed prepared-strike14互斥。

层级保持分开：现有源码路径已定位；本次仅静态hash/表行检查；纯集成尚未由本专题执行；完整Host、Client/Godot、网络和玩家流程未验收。原服务端等级、chance和任务执行器也未因这条NEW链而闭合。
