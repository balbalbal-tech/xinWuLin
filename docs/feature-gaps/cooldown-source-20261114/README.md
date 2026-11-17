# 冷却与充能：原版参考源码和当前技能栏并非同一合同

2026-11-14 源码核查。原版参考固定 `jianxia2@10997606fbcb870f23762487239e6a5fa9f7db72`，重建技能栏固定 `xinWuLin@a9599bf25f32001819c2e6c1dfc1c023680745d4`；精确路径与哈希见 source-pins.json。本次只读，不改变游戏数值、权限、协议或执行旧程序。

## 原版参考里有两条不同表示

`CoolDown` 是较旧的 type/subtype/key/id 定时对象。构造与更新使用 `Time.time * 1000`，把服务器剩余时间折算进开始时刻。`CoolDownMgr` 分开保存技能、物品、技能类别、物品类别和全局定时器。不能把某一个技能数字当成所有类别共用的唯一键。

`SpellCooldownInfo` 是另一种充能式结构。包内读取 RecoveryTime、StorageMax、已过时间、MoreCount、CDTime、CDPctTime、ExtraMax、ExtraRecover。它用 `Time.realtimeSinceStartup * 1000` 建立本地起点，不等同前一类的 Time.time。

- 有效最大次数为 max(max(StorageMax, 1) + ExtraMax, 1)。
- 恢复周期由 RecoveryTime、Hero 属性14加CDPctTime的百分比修正，以及Hero属性13加CDTime的加法修正计算，并限制为非负。这里只确认表达式，不给未证实的属性名称或技能实际值。
- `Flush` 按完整经过周期增加次数；每周期增量是 ExtraRecover+1（正值才增加），满次时封顶。零恢复周期直接补满。
- MoreCount 至少1时 `GetRemainder` 返回0，否则估算下一恢复周期剩余毫秒。客户端 `CanCast` 仅比较该剩余值，不是完整服务端资格证明。

`CoolDownMgr.AddCoolDownFast` 在固定参考源码中为空；`GetCoolDown` 对取出的结构调用Flush，但这不证明所有服务器同步、消耗或保存流程已经完整移植。不能仅凭这些方法宣称原版本完整行为已运行，也不能为兼容照搬未验证的溢出/时钟边界。

## 当前 NEW 技能栏的边界

已核 `CombatTestSkillBook` 是本地显示/快捷槽合同：9个会话内绑定槽、已保存技能快照、单调 gate sequence、owner/revision 约束和本地 pending 防重复。每个显示 gate 提供 RemainingMs 和 DurationMs；它从观察时刻递减剩余值，剩余归零不会把服务器 CanCast=false 改成true。`TryCast` 仍须当前 Gate 允许才设置 pending。

这个已核文件没有原版 StorageMax/MoreCount/ExtraRecover 式充能计数，不应将当前单个倒计时图形或快捷键称为原版多次储存机制。本文只界定该显示合同，不宣称全仓服务器都没有其他冷却/充能模型。当前1–9快捷键只是另一种调用既有 Gate 的方式，不增发次数、恢复资源或清除未知请求。

## 后续差距

恢复原版充能需要固定真实技能/等级配置、对应原协议与实际服务器更新/消耗语义，并设计权威保存和重复回包处理；再验证多次充能、部分恢复、百分比/固定修正、时间边界、断线重进等。原生倒计时显示与真实联机仍在后续集中验收范围。本文没有新增此功能，也没有把源码审查计作运行测试。

## 2026-11-17 具体类别追踪：GS35 罗汉拳

选择客户端充能映射中“技能自身”这一候选类别追踪 GS 技能35，而不把静态映射误当作服务器已使用证明。

- **GS 表可证事实：** 固定 GS `5988037fa7f800370581c30c23d3b12a37655a9c` 的 `settings/skill/skills.txt` 导出行35对应罗汉拳，七级上限。当前仓库的 byte-pinned `config/runtime-skill-sources/native/skills.txt` 也是该技能表（SHA-256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`）。行35默认属性是 `cost_gas_point=1`、`skill_cast_effect_time=3`、`skill_interrupt_rate=-55`；该行没有 `skill_cast_interval` 字段，也不含 `RecoveryTime`、`StorageMax`、初始 `MoreCount` 或冷却类别字段。由此可证成本、效果时间和打断率，不可把这些值解释成充能周期或次数。
- **原客户端可证路径：** 固定原客户端 `28a9d045635b830e32b03ef55364de13c1c4f6d8` 的 `CoolDownMgr.GetCoolDownSpell(35)` 会查 `m_cooldownMap[0][35]` 并 `Flush`；`SpellCooldownInfo` 的结构支持恢复周期、存量、当前计数和两种修正。它证明客户端存在“技能ID作为Key的Type 0充能记录”读取路径。它没有证明 GS35 会创建/发送该记录、Type 0 是服务端同名类别、施法消耗何时扣次数，或恢复状态是否跨重登保存。`AddCoolDownFast` 为空也不能补足这些语义。
- **当前行为边界：** 当前代码保留两种不同的 NEW 单截止时间合同：隔离 QA `ActiveSkillService` 的 GS35 L1 路径标明 `1400ms`，而独立 Luohan whole-ledger 记录标明 `2000ms`。其回归各自验证对应 NEW 合同；它们都没有 `StorageMax/MoreCount` 充能计数，不能合并成原版数字，也不是原版充能恢复。不得把 GS 表 `skill_cast_effect_time=3`、客户端 Type 0 的查表路径或 NEW 截止时间组合推成原版冷却。
- **未闭合证据 / 下一步：** 缺与 GS35 对应的原版198/199回包捕获或可信服务端处理源码，能将技能35映射到上述 Type 0 记录的证据，以及从接受施法到扣存量、周期恢复和冷重登的权威语义。现有来源只能完成静态对照；没有可支持的最小生产实现或新增运行断言，因此本次不改冷却代码、不运行原版/GS，不编译，也不提交实现。

## 2026-11-17 NEW：Native 11017 普攻冷却提示

当前 Unity-source Native 角色的私有快照会公开单项技能 `11017` 的 `ReadyAtUnixMs`；客户端原自动普攻按钮此前没有显示这个服务端截止时间。本次只在该按钮 tooltip 增加 `NEW` 临时提示：按最近快照的服务器时间加本地经过时间估算剩余秒数，截止后显示“服务器估算已就绪”。缺少该技能状态时明确显示不可用，不把缺数据推断为可施放。提示不改 Cast 请求、不拦截输入，也不替代服务端接受/拒绝结果。

这不是原版冷却数值或充能恢复移植。原版来源仍只能证明通用的客户端冷却/充能表示，不能证明 11017 对应的具体周期或完整服务端语义；服务器当前 NEW 的冷却策略与默认值仍由 `server/data/native_combat_rules.json` 控制。当前新增回归只覆盖提示文本投影，客户端完整构建通过；Godot 内运行和真实游戏内可见性仍需用户验收。
