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
