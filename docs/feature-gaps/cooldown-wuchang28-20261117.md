# 无常刀28 / mobile11041 冷却来源边界

核对基线：xinWuLin 当前 `main`（核对时 `a60efc2842bfaeba81c08260cfd93ac59f0acba3`）、固定 GS 表副本和仓库中的 mobile/Unity 技能数据。此记录只说明冷却来源，不改变生产规则。

## 能够确认的资料

- GS 固定表副本 [`skills.txt`](../active-skill/gs35-source/original/settings/skill/skills.txt) SHA-256 为 `6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5`。第 29 行原始技能 28 列有 `UseRange=96`、`skill_cast_interval=144` 和 `skill_interrupt_rate=-55`。该表副本未说明 interval 的单位，也没有说明它等于充能冷却。
- 固定 GS 28 脚本 [`28.lua`](../../config/runtime-skill-sources/wuchang/28.lua) SHA-256 为 `c07b30b2f77a523e52b87752901525d85c73d29a29d45def4b1e4e35a9798e3d`。其中记录等级1/7的 MP 6、`damage_life` 和 `damage_knockback` 属性，但没有 `cooldown`、`cdTime`、`cdCount` 或 `cdGroupTime` 字段。它不能证明 GS 的其他运行时层没有冷却。
- 移动端技能资料 [`unity_skills.json`](../../server/data/unity_skills.json) SHA-256 为 `a155c0c712e12da40d23957fc6f25ee34e043792e04702dcb2302c3a9f905d9e`，技能 11041 行关联 `skills/shaolin_sujia/WuChangDaoFa.lua`，并记有 `spellCooldownType=1`、`spellCooldownGroup=0`。
- 抽取的脚本字面量 [`unity_script_literals.json`](../../server/data/unity_script_literals.json) SHA-256 为 `49c4a55735b452fcd9771bcdaff403e20ab4606f67f8df9b07301f6800d1c283`；对应 `skills/shaolin_sujia/WuChangDaoFa.lua` 的字面量记录包含等级1/17 `cdTime=8000`。这是客户端脚本数据，不是 GS 表中的 144 的单位说明。

## 当前实现和未闭合处

当前 NEW 无常刀 28→11041 根技能策略使用 8000ms 冷却，定义位于 [`MobileBladeAdmissionShapes.cs`](../../shared/MobileBladeAdmissionShapes.cs)。现有 Host/TCP 冷却账本覆盖接受、冷却中拒绝、到期后再次接受、取消与冷恢复；本次复核没有发现生产缺陷，不应重复添加同一功能。

目前没有证据把 GS `skill_cast_interval=144` 换算为 8000ms，也没有证据把客户端 `Type=1, Group=0` 对应到服务端 198/199 冷却包中的具体 `Type`、`Key`。因此 8000ms 保持为当前实现值；它与客户端脚本字面量一致，但不能据此宣称 GS 原版冷却语义已恢复。

## 后续所需证据

需要 GS 对 interval 的单位/消费者调用链，以及客户端 198/199 生产者中的技能类别、组和恢复值样本，才能证明这两份冷却模型如何对应。在此之前不调整当前规则，不从数值相等或枚举名称推导兼容关系。
