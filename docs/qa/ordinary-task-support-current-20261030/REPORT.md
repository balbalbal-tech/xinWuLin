# 普通启动任务支持增量核对

固定已发布提交 `b05d6e446d4f4f734e71e29b688130de483109fb`。本次通过固定 ref 重新读取并逐一核对 12 个 Git blob，见 INPUTS.json；没有修改生产或执行新引擎测试。这里更新旧 dd96c44 任务报告的路由状态，不重复统计地图人口，也不把当前路由称为所有任务的实际验收。

## 目前正常入口

- server.bat 默认携带 All31Combat、All31SourceMotion、ManualLevel 和 CharacterDirectory。具名新建人物策略只接受职业 1、2，未提供职业 3。
- 当前普通 Generic 部署含 1204、1205、1207、1208。1204/1205 的原职业掩码为 4，按现有 NEW 位掩码规则对应职业 2，因此普通新角色可进入该源链。1205 仍须先完成 1204，不能跳前置。
- 1207/1208 的原职业掩码为 8，对应职业 3。代码配置中有路由不等于普通创建界面可用：职业 1/2 都不满足，不能把它们列作当前普通玩家可完成的新增链。
- 职业 1 的既有 1201/1202/1203 保留在 legacy 链，不与 Generic 奖励重复。既有 normal-career1-legacy-composite-20261030.json 的 33 项证明是历史组件回归，明确用了受控几何/时钟，不是本次 TCP/Main 复跑。
- 这些源链位于地图 1；普通出生仍是泉州 25。不能因此说泉州全部任务已接通。当前目录人物 1204 自动接近后对话的修正仍由独立 Main 回归验证，本静态核对不提前判通过。

## 为什么不能直接启用 GuideSix

已有 GuideSixQuestCore 是独立的 XinWuLin.GuideSixQuest 类型系统。实际 FreshCombatQuestStore.GenericRootTransactions 与 NewDefaultGenericQuestCoordinator 使用 XinWuLin.GenericNewQuest；Host 工程只引用 GenericQuestCore。GuideSix 的 Aggregate 额外保存 GuideVisits，恢复规则也不同。因此不能只改配置文件/开关或把另一套内存进度当作同根任务接入。

1206 和 1209 的保留配置分别要求完成 1205、1208，职业掩码分别 4、8。两者都使用地图 1 的原路标 2，坐标约 (-34.8, 0, -10.7)，完成条件为 type 8、args [1]、flags [true,false]，提交经验各 650。原发布者分别 13421/13422，提交者 13548。这些数据不证明原 GS 完成算法已经恢复。

## 最小可用的下一阶段范围

先实现普通职业 2 的 1206；不同时扩展职业 3，也不为了让 1209 可用篡改职业掩码。1209 可继续作为同源配置候选，但其普通入口应单独决定。

1. 将已有 GuideVisit 证据与恢复规则接入当前唯一 Generic 同根链，或明确新 fresh schema 后统一选择 GuideSix；两种方式只能选一个，不能平行建立第二份经验账本。推荐在当前 Generic 链内移植已审的 GuideVisit 能力，避免替换所有 Talk/Kill 接口。原 GuideSix 可以保留为参考与对照，不在生产同时计奖。
2. Store 必须以实际 lease、角色/连接/map epoch/life、已提交当前位置、直接前序 root 和真实 Active 实例提供 IGuideRootProofAuthority 等价证明。到达路标的 Visit 事务仅把进度变为 Ready，经验为 0；最终源 NPC 对话 ACK/提交才发一次 650。
3. Host 在完整 roster ACK 后绑定该能力，跨图、死亡、取消、重连时撤销旧能力；协议只接收动作意图，不接受客户端自行上报“已到达”当作证明。保留真实 3D 1.5 米源门槛和单次限时能力。
4. Main 接入真实源 NPC 接取/提交及路标到达显示；先跑职业 2 的 1204→1205→1206 原流程，再测路标外、未完成前置、死后、旧连接、重复 Visit、重复提交、重开保持以及手动升级共用经验余额。不能种预完成存档替代端到端证明。

本片只完成现状与实施边界核对，未开始以上生产修改。原导航、原 NPC/对话数据仍须逐项绑定；不新增 BAT，不做旧档迁移。

## 复核输入

INPUTS.json 记录固定提交、仓库路径和精确 Git blob/SHA256。SUMMARY.json 是从保留配置原字段计算出的职业与前置摘要。原文件可从指定提交取回后复算；本证据没有复制私有凭据、存档或运行目录。没有将旧源码引用或历史验收误称新运行结果。
