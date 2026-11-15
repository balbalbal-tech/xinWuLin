# 普通绷带：NEW即时使用与原版治疗差距

本页末尾说明本次 NEW 独立绷带使用入口及其限制；此前审计按原时点保留，不代表当前功能全部仍缺失。

源码审计，2026-11-15。以头饰发布 `40ee4224` 对应的实际 Online/Client 源图为背景；未执行 Store、Host、原生界面或真实通关。

## 40ee4224时点的链路审计与原资料

普通制作的配方 2 产出绷带（1/0/1，一份）。已发布的 `StarterStoryEnvelope` 校验修复使合法成品能被普通行囊接纳显示，但没有增加药品使用 RPC。`client/UI/GameUi.StarterStory.cs` 的物品操作只为头饰礼包、头饰核对和现有装备提供入口；普通药品仍显示“使用暂未开放”。

已保留的原 `usable.txt` 字节 SHA256 为 `3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7`。第 53 行绷带含 `state_life_restore_per8f`、原列“每半秒回复属性1数值” 10、持续游戏帧数 10、替换/叠加字段 1、药效 ID 101、最大叠加 999。这是表字段证据，**不能单凭该行推定原版总治疗量、定时调度、叠加或冷却含义**。当前制作仍是一份一个实例，不据原表的 999 自动合堆。

## 生命值不是同一个状态域

| 源码位置（`server-business/Online/` 下） | 实际状态与写入范围 |
|---|---|
| `Adventure/AdventurePlayerState.cs`、`Adventure/AdventureInitialPolicy.cs` | 普通持久玩家 `Hp/MaxHp`，出生为 100/100。移动检查其范围；字段存在不代表有可达的普通受伤链。 |
| `OrdinaryCombat/OrdinaryCombatTrainingPolicy.cs`；`NoviceHunting/RabbitCombatPolicy.cs`、`LiveRabbitPolicy.cs` | 当前普通训练和兔战斗链消费目标 HP；没有在这些链中找到普通玩家受击扣血入口。 |
| `BusinessStore.MobilePracticeHealth.cs`、`MobileRootEnemyCombat.cs`、`MobilePlayerDeath.cs`、`SelfShield/BusinessStore.MobileWuxiang.cs` | Mobile 特定 owner/metric/resource 的受伤、死亡或护盾路径；并非普通角色直接可用。 |
| `BusinessStore.MobileHpMedicine.cs`、`MobileRootMedicine.cs` | 专属 Mobile 的物品/HP/actor/metric 提案及历史；药品 grant 身份和槽位不能移作普通制作绷带身份。 |
| `BusinessStore.MobileMetric.cs`、`MobileDachengPassive.cs` 与对应 Host publication | Mobile 资源同步/配置及镜像发布；不是通用普通治疗入口。 |
| `CombatSkills/CombatSkillService.cs`、`.Persistence.cs` | 独立 `CombatSkills` QA profile/contact 的 ActorPort 生命写入与恢复，不是普通 active-skill owner。 |
| `CombatTest/CombatTestCombatService.cs`、`CombatTestService.cs`、`CombatTestItems/CombatTestItemPolicy.cs` | CombatTest 专用反击/成长/物品资源；普通制作不应借此取得权限。 |
| `WantedCombat/WantedWorldService.cs` | Wanted 自有玩家/战斗模型的伤害与复活，不等于普通 AdventurePlayer 的库存事务。 |
| `FieldAi/NewMapScopedPlayerHealthAuthority.cs`、`.WindupImpact.cs`，及 Field/FieldV3/Prototype 变体 | ConfiguredWorld 的独立易失 `NewPlayerHealthState`，绑定 controller、地图 epoch 和连接；初始化自己的 100/100，不持久写普通 `StoredAdventurePlayer.Hp`。不是简单遗漏一个接收回包。 |

审计同时查看了直接 HP 赋值/增减、Owner/profile 准入以及 ConfiguredWorld record 更新。未找到可以直接承接普通制作绷带的普通持久玩家受伤入口；这不是断言其它专用模式没有玩家受伤。

## 真正接续前必须保留的接点

- `OrdinaryCrafting/OrdinaryCraftingService.cs`：完成制作 receipt 与成品实例必须精确对应，不能凭物品名删除库存。旧制作历史和旧存档验证不能被放宽。
- `OrdinaryCombat/SecondCombatLessonPolicy.History.cs`：保留捕获前缀、制作与资源历史及 revision 切点。
- `NoviceHunting/LiveRabbitPolicy.cs`：promoted owner 的 prefix player/actor、已知 revision 变更及历史重建；消费物品与恢复 HP 必须可在旧切点重演，不能只改当前值。
- 原子持久化应采用 whole-root 提案及 durable-write/publication 防护，独立精确操作 receipt。网络结果不明时保留原指令；重放确认不能取当前 LastOperation 代替旧操作 ACK。

**本次修订代码：NEW 独立绷带使用。** 普通非致死对练已由 `2d9589db` 发布，提供绑定出生与273完成证明的生命历史；上文以 `40ee4224` 为背景的受伤入口结论保留为历史审计，不代表当前全部功能。本次代码在存活、空闲且确实缺血时，消耗本人完成配方2所得的精确单件绷带，立即恢复 `min(20,缺口)`；满血拒绝且不消耗，无持续或叠加效果。此规则替代此前 `min(10,缺口)` 草案，不是原表药效还原，也不借279仓管解锁或 Mobile 药品权限。

原 `usable.txt` 第53行字段证据不变；物品消费到原生状态安装、替换/叠加、8f治疗及到期调度、扣物原子链仍未恢复。不能据表推总回血量，也不能把本次即时恢复20点称为原版效果。

代码将使用收据、物品退役及 HP 变更纳入同一持久提案，并在双 revision/时间历史中合并反击与治疗。Host 使用前精确核当前物品和格位；未经取出位置见证的物品，冷验不能独立重建其完整历史 BagCell 前像。因此本次 **不将 Use 收据作为后续移入空格的授权见证**，不据稀疏回放缺项推断空格。

本段描述本次修订代码，不预告发布成功。真实使用、消耗、完整存档冷加载、保存重登、受伤/治疗后继续入派及原生联机仍未验；源码和有限类型/协议检查不能替代这些验收。
