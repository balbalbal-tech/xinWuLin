# NEW 单槽基础设施实现前独立审查

2026-11-10，只读核对 8 个当前源文件（pins）；不修改战斗实现或冻结文档，不表示候选通过测试。第一子功能是独立实验基础链，不提供战术收益承诺，也不默认启用。

## 必须守住的现有 owner 边界

1. Host 的普通 63028 Attack 路由在 session.Attack 之前 ClearPath 并退休交互。若准备中拒绝普通攻击，只在 session 内拒绝仍有先行副作用；Host 也应在副作用前判共享门，不能依赖客户端禁用。
2. all31.Tick 目前仅站定或重生到期运行。准备取消必须在移动时也获得检查；不能为了新计时器改变已有路线、重生或持久化节奏。到期与移动发生同帧时先明确取消优先级。
3. session.Attack 在检查 scope/死亡等之前消耗 session.lastRequest；core 只在 Publish 成功后消耗自身 lastRequest。不可准备时调用 Attack 做“预检”，到期再复用序号。准备序列、最终结算序列与重复查询必须明确定义。
4. owner 构造用 authenticated character + connection generation + map epoch + journal lease；地图替换 dispose，退出 sessionActive=false。pending 必须归属于该实例，不得保留在全局任务。死亡仅看 Hp 的现有 OwnerAlive 不足以保护新 pending：捕获 LifeSequence，并在复活后仍拒绝旧生命的准备。
5. 最终结算应通过实际 session Attack / 原 core 单次提交。Host 正常成功链还有任务死亡对账、Health/Progress/State 及 TakeOrdinaryReaction。另开定时分支不得只扣血而遗漏这些后续；也不能先宣布技能成功再执行 core。

## 精确提交/未知结局

- All31Combat/core/WorldCombatCore.cs:80–126：保存前建立私有 candidate；只有 Publish 收到正确 Committed + mutation SHA + checkpoint 才更新内存与死亡回执。
- 同文件 Publish：journal 抛异常、null、OutcomeUnknown 或返回身份不匹配均 fault，结果 CommitOutcomeUnknown；明确 Rejected ack 才是 Rejected:commit。
- MapJournal.cs:56–58：只有 QuestStoreConflictException 映射确定拒绝；其他异常退休 journal 并返回 OutcomeUnknown。
- FreshCombatQuestStore.Commit/PublishCommit 的文件发布可能已成功但其后 fault，内存尚未更新。因此旧内存 HP/checkpoint 不是“未执行”证据，不能重试、退款或回报 Cancelled。
- session.IsFaulted 合并 scheduler/core/save。保存前 save.Commit(position) 抛错也不得被技能 wrapper 广泛 catch 成确定取消。未知需维持锁定并走既有恢复，不生成假终态。
- 客户端 All31 Ready 依赖完整 Published 且非 WaitingForHealth/pending/committed；Committed 回执并不立即解锁，仍需整页 HP 校验。未知 code 会 Reset+throw，由 Main fail/断连处理；30 秒超时要求显式重连，无自动重发。

## 建议独立针对性检查

未协商/未知 slot；准备阶段不调用伤害；重复序号；准备后普通 63028 不产生提前 ClearPath 副作用；移动中及时取消；同帧移动/到期；死亡再复活；map/session dispose；当前目标重生/pose变化；Rejected ack 与 CommitOutcomeUnknown 严格分开；保存已发布后 fault；成功回执丢失只对账不再扣血；Committed 后健康页未完整仍锁；任务击杀与反击通知单次。组件检查不能替代完整 Host 网络验证。

## 原技能消耗/效果仍需下一闭合步骤

旧 ActiveSkill 的技能学习、气值、Root/Stage/PresentationID 与 Mobile root 武器/MP 合同不能直接移到 Configured。当前聚合 PlayerLife 只有生命/HP/DeathNonce，新的 MP/气值/技能独立冷却要有同事务字段、恢复校验及消费幂等，不能从旧 owner 借数。原效果必须绑定已确认施放/结果身份，不能用普通伤害猜原技能；暂时无音效/粒子不妨碍基础生命周期的诚实验收。
