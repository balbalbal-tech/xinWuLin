# 阳炎刀 2458 冷却身份与恢复：原版证据边界

只读源码对照，2026-11-17。目标是当前已经接入的 GS 技能 2458（客户端展示技能 11926）。本记录不修改生产冷却规则，也不把客户端结构声明等同于 GS 的施放合同。

## 可由固定原始字节确认的事实

- GS `5988037fa7f800370581c30c23d3b12a37655a9c` 的技能表副本为 [`skills.txt`](../../active-skill/gs35-source/original/settings/skill/skills.txt)，SHA-256 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`。第 2153 行是技能 2458。表头及原始行提供 `NextSkillID=2481`、`MissleID=585`、`MissleWaitTime=8`、`SubSkill1ID=2465` 等字段；行尾脚本属性包括 `skill_cast_interval=1` 和 `skill_interrupt_rate=-55`。表没有给出这些等待值的时间单位，也没有将 `skill_cast_interval` 定义为冷却或恢复周期的字段说明，因此不能据此换算秒数或恢复语义。
- 同一 GS 固定版本的阳炎刀脚本 [`2458.lua`](../../../server-business/Online/CombatSkills/Resources/yangyan/2458.lua) SHA-256 为 `b7fecbfea4843391fc5cc3abc50127c60cec52b2f41e84c8f981169f0b8be4b3`（1486 字节）。该脚本没有 `cooldown`、`cdTime`、`cdCount` 或 `cdGroupTime` 项。它能证明此本地固定脚本未提供这些项，不能证明其他 GS 数据表或服务端代码不存在冷却来源。
- 原版参考客户端固定为 `jian2Code@28a9d045635b830e32b03ef55364de13c1c4f6d8`。`GameSessionHandler.cs` 将包号 198/199 分别绑定到添加/移除冷却处理；两个处理都读取角色 GUID、`Type`、`Key`，198 随后读取 `SpellCooldownInfo`。这是包字段顺序及客户端接收路径的源码证据，不是 2458 的抓包证据。
- 客户端 `SpellInfo.cs` 序列化 `spellCooldownType` 与 `spellCooldownGroup`；`SpellLevelArgs.cs` 会读取 Lua `cooldown` 段中的 `cdCount`、`cdTime`、`cdGroupTime`。这些字段表明客户端数据模型有冷却类别、组及等级参数，但在已检查的 C# 使用点中没有把 2458 的类别/组绑定到包 198/199 的 `Type`/`Key` 的映射。
- `SpellCooldownInfo.cs` 的包结构包含 `RecoveryTime`、`StorageMax`、`MoreCount`、`CDTime`、`CDPctTime`、`ExtraMax`、`ExtraRecover`。客户端按公式将 `RecoveryTime` 与 Hero 属性 14 和 `CDPctTime` 做百分比修正，并将 Hero 属性 13 和 `CDTime` 作加法修正；`Flush` 本地推算充能次数。公式与客户端本地计时方式可由代码确认，但不提供技能 2458 的字段值、服务端扣次时点或断线恢复合同。
- 当前仓库 [`MobileAggregatedQiRootContract.cs`](../../../shared/MobileAggregatedQiRootContract.cs) 明确标注 `NEW-cooldown1056=1000ms-2458=1500ms`。其中 2458 的 1500ms 是现行临时策略值，不是上述 GS/原客户端资料已证实的原版冷却。

## 尚未闭合的 2458 专属链路

在当前本地资料中未找到可把 2458/11926 绑定到原版 198/199 包中具体 `Type`、`Key` 的可信样本；也没有该技能对应的 `spellCooldownType`、`spellCooldownGroup`、等级 `cdCount/cdTime/cdGroupTime` 实值，或包中恢复/充能字段的 2458 实值。尚无证据确定施法何时扣次数、冷却如何受属性修正、取消或拒绝是否回滚、角色重连后是否保留充能。

检查范围：仓库固定的 GS `skills.txt` 和 `server-business/Online/CombatSkills/Resources/yangyan/2458.lua`；`/workspace/jian2Code` 固定提交中的 `GameSessionHandler.cs`、`CoolDownMgr.cs`、`SpellCooldownInfo.cs`、`SpellInfo.cs`、`SpellLevelArgs.cs`、`SpellLevelInfo.cs` 及其 C# 引用；本地 `/workspace/jianxia2/Assets` 的源码树；`/workspace/jx2Res/vn.adnx.jx2/assets/bin/Data` 的本地 Unity 缓存清单；仓库 `docs/validation` 中 198/199 与技能 2458/11926 的记录；`docs/skill-semantics-audit-20261013/skill-parameters.json`。最后一个技能审计文件列出的技能不含 2458/11926。缓存检查仅针对本地可识别源码/资源清单，不能断言其他机器或不透明二进制资产中不存在相关数据。

## 结论

现有资料足以锁定“客户端有按 Type/Key 收发冷却充能数据的通道”以及 GS 2458 表行和脚本的上述字节事实；不足以确定阳炎刀的原版冷却身份、准确周期、充能数或恢复/持久化语义。故本次不新增或调整任何生产冷却行为，不将现有 1500ms 临时策略称作原版数值，也不把静态源码核查称为运行验证。
