# 原客户端任务执行链静态取证（只读）

**结论：1201 可作为“静态数据 + 客户端请求链闭合”的首批 TalkNPC 候选；不是原服务器资格/发奖语义闭包，也不是 NEW 已实现/已互动验收。**

- 固定来源：`balbalbal-tech/jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。
- 37 个相关源文件的完整原文本已保留于 `sources/` 和 `evidence/`，全部逐字节验证 GitBlob、SHA256、tree size。`source-pins.json` 列每文件原 pin；报告只给必要符号/少量片段。
- 未改运行源码、旧 pack、父目录能力清单；没有 Git 写入、engine 启动、服务器执行或存档变更。
- `python3 new-world-quest-execution-source-20261026/source-chain-review/verify_review.py` 可重跑 pin、枚举、数据引用检查；结果 `verification.json`。依赖同工作区已固定输入；不是可运行游戏包。

## 接取 → 条件 → 提交链

1. **显示可接取不是本地资格校验。** `QuestStorage.HandleUpdateQuestWatchStatusPacket` 收到 `uint questId + sbyte status`，`IsCareQuestStatus` 仅决定哪些状态保留/展示。`NpcFunctionTools.GetNpcQuestChoices` 只将 watch status `AVAILABLE=4` 变成接取选项。等级/职业/前置任务/背包等字段虽在 `QuestPrototype` 存在，审阅链没有这些权威求值器。
2. `CreatureController.OnClickFunction` 先尝试已有任务条件，再走 `NpcMainWindow.RunNpcQuest`；`NpcFunctionTools.AddNpcRelationQuest` 使用 `Locatable.GetQuestConditionId` 精确匹配 publisher/verifier。`NPC=2` 是 spawn ID，`NPCPt=4` 是 prototype entry，不能同名猜。
3. `NpcFunctionTools.ChoiceNpcQuest` 可先播放 `questBeforeDialogues[0]`，打开 `TaskForm`。`TaskForm.SendAcceptTask` 调 `GameSession.SendAcceptQuest`：**124，写 GUID，再写 questTypeID**，通过 AsyncRPC。UI 回调不是独立权威“接取已落盘”证据。服务器驱动面板另有 `251/252 → TaskForm.m_questBtnResp → NpcPanelCache.Reply(0)`，其发送 **240，选项 int**，不能误当所有接取均走124。
4. `QuestStorage.HandleCreateQuestPacket` 与 `HandleUpdateQuestPacket` 接收实例状态；`inst_quest_prop.Load` 含 quest ID、状态、时间、各条件 `long progress + long userData`。`QuestLog.IsFinished`：失败 bit 2 优先 false；完成 bit 1 为 true；否则依据 `progress >= conditionNum`，`isAnyCondition` 选择 OR/AND。它比较同步来的进度，不是击杀、对话或道具的服务端计数器。watch status 枚举与 instance status bitfield 是两种不同数据。
5. **TalkNPC 直接匹配与对白：** `QuestStorage.IsConditionRelationWithNpc` 用 `conditionArgs[0]` 确定身份类型，再在 `conditionIds` 查精确 ID。`CreatureController.ExecuteQuest` 使用 `conditionArgs[1]` 作为对白组 ID，交给 `DialogueForm.StartQuestDialogue`。`DialogueForm.GetDialogueMsgStrs` 从 groupId 取行，读取文字并替换 PlayerName/NpcName。
6. 对白结束回调 `OnFinished` 在 `IsStatusProcessing()` 时调 `SendQuestDialogueFinished`：**161，仅 GUID、questTypeID**；包里没有 conditionIdx、progress 或奖励值。客户端没有在此自增 progress；需服务端同步后再判断。
7. `TaskForm.OnClick_FinishBtn → SendSubmitQuest`：**126，GUID、quest ID**。`QuestStorage.HandleSubmitQuestPacket`（接收130）移除日志并发 UI/自动任务事件，不发经验/道具。`TaskForm.GetRewardCheques/GetRewardItems` 只是构造展示，不能视作实际发奖。

### 原逻辑边界和风险

- `CreatureController.ExecuteQuest` 的 TalkNPC 分支在匹配条件后，重新选**第一个** type=1、progress!=1、ids非null的条件，未再次校验当前NPC。应优先单 TalkNPC、`conditionNum=1`；不能照搬为多条件正确性证明。
- `DialogueForm` 普通关闭按钮默认不调用 TalkNPC 回调（`isReplyReq=false`）；翻完对白才调用。缺对白组产生空列表并非“正确对白已展示”，必须先做引用校验。
- `QuestStorage.CreatePrototypeByPacket` 明确允许服务端覆盖 conditions/rewards/dialogues/subclass/verifier；静态 worlddb 不一定是运行时最终原型。
- `HandleQuestFinishPacket`（131）发“可完成”事件；本方法本身不设置 finished bit，不能等同于已提交/已发奖。
- 该完整 tree 无名为 QuestMgr/QuestTools 的文件；这是文件名检索结果，不是证明仓库没有任何服务器逻辑。GitHub默认分支搜索对已知存在的字段也返回0，因此搜索阴性不用于证明不存在。

## 候选1201的闭包与明确缺口

`talknpc-candidate-data.json` 保留原整行字段、精确 NPC 引用和 5 行对白。

| 项目 | 固定事实 |
|---|---|
| publisher | map1，spawn13154，少林方丈玄慈 |
| verifier | map1，spawn13420/prototype1002，少林俗家首座玄悲 |
| 条件 | 唯一 TalkNPC=1，ids[1002]，args[4,1201200]，num1，flags[false,false] |
| 条件对象 | prototype1002 在现有 1152 个保留NPC中精确命中上述一项 |
| 对白组 | before-accept1201100有4行；condition1201200有1行 |
| 原始要求 | minLv1、reqCareer2、question{0,1}；无前置任务列表、背包要求条目或脚本ID |
| 原始奖励 | ChequeType.Exp=1，value70，isExtra=false，chance0；无奖励道具 |
| 额外字段 | isCantAcceptFullable=true、isCantSubmitFullable=true；cancelCostID0/cancelCost10 |

**仍未知，必须保留或显式制定 NEW 兼容策略：**

- `questReqCareer=2` 的原服务器职业谓词。`PlayerCareer` enum 中俗家=1、禅宗=2；同组任务1201/1204/1207的要求分别2/4/8、对应俗家/禅宗/武宗目标，**与 `1 << career` 一致，但仅数据推断**，不是已找到服务端位掩码求值器。见 `career-mask-data-inference.json`。
- `{questionId:0,optionId:1}` 的零ID短路含义。`QuestQuestionReq` 只序列化这两个字段；不能因为ID0就宣称完整要求无条件满足。
- fullable 两个 true 在空道具奖励时是否仍检查任务槽、货币/背包容量，以及检查顺序，客户端链未给出。
- `chance=0` 是默认必给还是概率零、isExtra控制什么、经验上限/溢出/升级处理、重复请求幂等、事务提交顺序，均非展示代码可证明。
- 取消费用字段也不应默默丢弃。若首批不支持取消，应明示不支持。

因此静态候选可供设计，不可据此宣称“原版任务已可接取/交付/发奖”。若 NEW 采用显式临时规则，应版本化记录这些原版差异并按错误职业、未接取、错误NPC、重复对话、未达条件提交、重复提交、断线重载、经验容量/溢出等场景独立验收。

## 枚举/数据分母

`condition-enumeration.json` 精确保存 0..20 的原 enum：None、TalkNPC、KillCreature、DefeatCreature、HaveCheque、HaveItem、UseItem、SubmitItem、PlayExplorer、PlayStory、CastSpell、Question、FinishQuest、FinishActivity、ConvoyAuto、ConvoyFollow、BattleScore、FriendCount、LevelReach、Placeholder、Count；另列 worlddb 条件行数量及是否有 `QuestLog.RunExecuteQuest` case。**有客户端case ≠ 服务端条件实现**，没case也不是证明条件不可被服务端推进。

844 条任务中229条恰好单TalkNPC且num1；157条 conditionIds=null、44条使用静态objType0，仅28条具有显式NPC2/NPCPt4身份和对白参数。前201条不能按此客户端直接NPC关联链补猜目标；它们可能依赖服务器动态原型，证据未给出。每条分类在 `talknpc-candidate-data.json`，不能把229一概叫“简单可运行任务”。

## 主要源码 pins（所有行号见source-chain-findings.json）

| 文件 | GitBlob |
|---|---|
| QuestStorage.cs | e1058ad5284095747980ef5785423612db5bf356 |
| NpcFunctionTools.cs | 2e88a580913be29a4629ddeb8fd6e921dab428b2 |
| QuestLog.cs | 93bfbcbec5bedb7b4a2dd156d9c29757354ab027 |
| CreatureController.cs | 69ecdd898da7ca27065cd2ab31b180933487e3d6 |
| TaskForm.cs | 0e8fe29124f5c670872390595089d4a1b88833b0 |
| GameSession.cs | 25533ad17e459838ba20ece0c2b764f9ce6fb3c1 |
| GameSessionHandler.cs | ef5b39ffab35c8c9971403ab4e5480fc86dd59b0 |
| DialogueForm.cs | 2a51108a6484d5983b3abf7096b8abf79f87c8fc |
| Locatable.cs | 18478bd30a30904e594bb28b6b3617e08c233482 |
| PlayerCareer.cs | ebd9e9086f0bf58a1fcd554b0e6709146fa642ce |
| QuestChequeReward.cs | 7b24089ffeaeb5c76fc4af57fb254d4d7d2be2f5 |
| QuestQuestionReq.cs | eafed0ef020eb1a4487765c34068b5f43b5f9de9 |
