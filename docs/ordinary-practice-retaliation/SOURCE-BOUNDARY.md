# 普通练功反击：NEW 与原版 AI 的边界

本说明对应本批代码设计，不表示功能已发布或真实游戏验收通过。

本批复用的是重建工程中已有的普通角色、V2 练功兔完整身份与技能命中历史，不是把原 GS 怪物实体或默认 Configured 战斗状态导入普通存档。`OrdinaryRetaliationHistory` 校验真实 Sparring 入场、目标历史与 HP 切点；`OrdinaryHealthHistory` 合并反击与既有对练、绷带使用记录。HP 来源不能用重新赋值 100 代替。

`OrdinaryRetaliationService.Runtime` 与 `OrdinaryRetaliationSchedule` 实现显式继续后的有限定时反击：NEW 至少 2 秒、沿用工程 Q16 距离算法的范围 160、单次至多 5 HP、最低 1 HP、每会话 16 次及每角色 4 会话（见 `OrdinaryRetaliationStructure` 常量与 `ValidateStructure`）。这些数值和固定目标策略不是已恢复的原版怪物攻击参数。目标 HP 仍由原有 V2 技能/基础攻击历史决定；本批没有新增击杀奖励、追击、仇恨切换、自然重生或死亡复活。

现有 `FieldAi/NewConfiguredMapScopedFieldCombatSession` 绑定独立的 Configured 保存、WorldCombatCore 与租约；`NewMapScopedFieldAiController` 的巡逻、追击与返乡属于这套地图控制器。其 `Proactive` 分支还显式限定地图 93，并标注 NEW、非恢复 GS AI；其存在不能证明本批普通练功兔具备原版仇恨、脱战或返回出生点行为。也不能将原数据中单独的刷新字段解释成已证明的时间单位或刷新条件。

后续若恢复原版 AI，仍需独立取得并验证实际目标选择、敌我/可见性判定、攻击调度、受击/死亡及刷新消费者与其权威实体输入。当前证据不足以宣称这些调用链已接入普通角色。有限解析、源码审查和类型编译均不能替代原版运行等价或真实存档、联机验收。

源码定位：[反击结构与常量](../../server-business/Online/OrdinaryRetaliation/OrdinaryRetaliationStructure.cs)、[调度器](../../server-business/Online/OrdinaryRetaliation/OrdinaryRetaliationSchedule.cs)、[HP 历史](../../server-business/Online/OrdinaryHealth/OrdinaryHealthHistory.cs)、[Configured 会话](../../server-business/Online/FieldAi/NewConfiguredMapScopedFieldCombatSession.cs)、[独立主动发现分支](../../server-business/Online/FieldAi/NewMapScopedFieldAiController.Proactive.cs)。本说明不改变任何原始资源、默认启用开关或持久历史规则。

## 原 GS 死亡计数更新的条件边界（静态证据补记）

以下仅核对仓库 `977c5d2c` 的既有反汇编文本，不表示已执行原 GS 或恢复普通角色的重生流程。

- 死亡路径 `5b8539–5b853d` 对计数作有符号比较；计数非正直接跳至 `5b857f`，跳过 `5b857a → 5d79d0`。正计数才写减一值；两支随后均以 `(NPC, 0x200000, 0)` 调用 `5a9398`（`5b8593`）。本次没有读取该被调函数体。
- `5d79d0` 仅在找到条目时写 `entry+4`，并在 `5d7a57–5d7a61` 将全局对象 `+0x1c` 的值写到 `entry+8`。因此，这条死亡路径的非正计数分支不会经此 setter 更新 `entry+8`；不能把它命名为“每次死亡的重生起算时刻”。这不排除尚未核对的其他写入者。
- 对照登记路径 `90621e → 90625d → 90628c`：先调用设置标志的接口，再读计数、写加一值；这段前缀没有先检验旧标志，不能据此宣称重复登记幂等。`4d48ce` 读 NPC `+0x1380`，`4d48e2` 检验 `+0x1448` 的位掩码；`5d78e4` 缺键路径还会插入零值，并非纯查询。

这些分支只约束登记/死亡计数解释，不证明重生触发、周期或时间单位，也不证明实体 ID 复用、生命代次或当前 NEW 目标身份与原版等价。

固定原文（链接为对应提交路径，括号为逐字核对的 Git blob）：
- [5d78e4.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/death-world-template-counter-20261108/5d78e4.asm) (`6581653593212bc109f86aea86eec8b31ab57f71`)
- [5d79d0.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/death-world-template-counter-20261108/5d79d0.asm) (`1d65286a307d2b11799a006e5df5e925dd79b650`)
- [9061b6.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/death-world-template-counter-20261108/9061b6.asm) (`548c2c5e507c9612d82a44e9f858a970b7d9bc0b`)
- [4d48ce.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/death-world-template-counter-20261108/4d48ce.asm) (`52e75c550a067ff872b4eb05b4f8444cc3ed3327`)
- [4d48e2.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/death-world-template-counter-20261108/4d48e2.asm) (`61660e7038c0a23763e539d46d69fbb110db353b`)
- [5b6bfe.asm](https://github.com/balbalbal-tech/xinWuLin/blob/977c5d2c/docs/feature-gaps/npc-death-action-world-order-20261108/5b6bfe.asm) (`388a3c280e55ac7fdfc4dd792d2e12632a433644`)
