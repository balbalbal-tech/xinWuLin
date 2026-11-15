# 普通练功反击：NEW 与原版 AI 的边界

本说明对应本批代码设计，不表示功能已发布或真实游戏验收通过。

本批复用的是重建工程中已有的普通角色、V2 练功兔完整身份与技能命中历史，不是把原 GS 怪物实体或默认 Configured 战斗状态导入普通存档。`OrdinaryRetaliationHistory` 校验真实 Sparring 入场、目标历史与 HP 切点；`OrdinaryHealthHistory` 合并反击与既有对练、绷带使用记录。HP 来源不能用重新赋值 100 代替。

`OrdinaryRetaliationService.Runtime` 与 `OrdinaryRetaliationSchedule` 实现显式继续后的有限定时反击：NEW 至少 2 秒、沿用工程 Q16 距离算法的范围 160、单次至多 5 HP、最低 1 HP、每会话 16 次及每角色 4 会话（见 `OrdinaryRetaliationStructure` 常量与 `ValidateStructure`）。这些数值和固定目标策略不是已恢复的原版怪物攻击参数。目标 HP 仍由原有 V2 技能/基础攻击历史决定；本批没有新增击杀奖励、追击、仇恨切换、自然重生或死亡复活。

现有 `FieldAi/NewConfiguredMapScopedFieldCombatSession` 绑定独立的 Configured 保存、WorldCombatCore 与租约；`NewMapScopedFieldAiController` 的巡逻、追击与返乡属于这套地图控制器。其 `Proactive` 分支还显式限定地图 93，并标注 NEW、非恢复 GS AI；其存在不能证明本批普通练功兔具备原版仇恨、脱战或返回出生点行为。也不能将原数据中单独的刷新字段解释成已证明的时间单位或刷新条件。

后续若恢复原版 AI，仍需独立取得并验证实际目标选择、敌我/可见性判定、攻击调度、受击/死亡及刷新消费者与其权威实体输入。当前证据不足以宣称这些调用链已接入普通角色。有限解析、源码审查和类型编译均不能替代原版运行等价或真实存档、联机验收。

源码定位：[反击结构与常量](../../server-business/Online/OrdinaryRetaliation/OrdinaryRetaliationStructure.cs)、[调度器](../../server-business/Online/OrdinaryRetaliation/OrdinaryRetaliationSchedule.cs)、[HP 历史](../../server-business/Online/OrdinaryHealth/OrdinaryHealthHistory.cs)、[Configured 会话](../../server-business/Online/FieldAi/NewConfiguredMapScopedFieldCombatSession.cs)、[独立主动发现分支](../../server-business/Online/FieldAi/NewMapScopedFieldAiController.Proactive.cs)。本说明不改变任何原始资源、默认启用开关或持久历史规则。
