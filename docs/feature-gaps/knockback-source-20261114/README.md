# 无常棍法击退：配置、恢复片段与 NEW 位移的边界

核查日期：2026-11-14。精确仓库、固定提交、Git blob 与 SHA256 见 `source-pins.json`。本次只读既有源码和素材；未执行 GS、Lua、Main/Auth/Store、原生客户端或网络服务，也未获取尚待核清授权范围的资源输入。

## 已证事实

1. 已有 `28.lua` 的 `damage_knockback` 项配置 `damage_factor_z={{1,1},{7,1}}`。这是配置中的系数，不是“位移 1 个地图单位”的定义；Include 指向的算法没有在本次执行。Lua 中一级伤害 X=140、法力消耗为 6，也不能补足击退单位或目标规则。
2. 已恢复的 `KnockbackStepDecision.InspectImmunity` 对传入的正值做免疫判断，并提出 event10；它明确不覆盖更早的属性生产者和事件接受。`SelectMovement` 在 state9 中用事件值与 callback 入口 counter 比较，再单独选 raw step 30 或 7。原顺序中的 15 分支被前面的条件遮蔽，不能自行改成合理的缓动曲线。counter 不是已证的毫秒时间。
3. `Recovered_KnockbackPreProbe` 仅恢复移动前段：step 上限 31，方向限定 0..63，再乘以原方向表的分量。方向表基准幅值为 1024，不能称为米或当前地图投影单位。terrain probe 返回 0/4 只允许继续；位置、占位、region、脚本与同步提交尾尚未实现。`CommitExecuted` 恒为 false。朝向 proposal 发生在 probe 之前，也不等于位移成功。
4. 原客户端的两个枚举并不等价：`SpellTargetType` 中 1=Anyone，而 `SpellSelectType` 中 1=Self。当前 `SourceSkillConfiguration` 只把表的 `Cells[11]` 原样作为 TargetType，声明表配置不提供执行许可。本次未找到把 GS 表值、两个客户端枚举及实际目标 dispatcher 对应起来的证据。

这些事实说明不能从 Z=1 直接做 1 单位击退；它们也**没有证明** Lua Z 值已经无转换地接到所恢复 event10 片段。不能把几个恢复片段拼称已完成的原版击退链。

## 尚缺的恢复证据

- 实际 magic handler 到 event10 的值计算、接受规则及 counter 初始化。
- callback 时序、完整移动/占位提交尾，以及原 region/cell/fixed offset 到当前投影坐标的转换。
- GS TargetType dispatcher，以及技能回执到准确目标生命与运行时姿态所有者的绑定。

在这些证据闭合前，不扩大 SourcePrimary 已承认的六个技能家族，不把客户端状态或同名字段当执行依据。

## 对当前玩法开发的影响

当前配置世界 V4 的普通攻击与运行时怪物 pose 有自己的权威链，可以另做显式 opt-in、独立版本身份的 NEW 受击位移。这是临时新玩法，不是原版技能 28 的击退恢复，也不是学习技能或获得施放资格。任何自行选定的距离、阻挡、牵引范围和重连行为都应在该功能包中明确记录；本说明不宣称该候选已发布或已运行验收。

本次验证为七份现存输入的字节哈希核对及源码审阅，没有新增运行测试。配置事实、恢复片段、NEW 功能和最终原生/联机验收应分别汇报。
