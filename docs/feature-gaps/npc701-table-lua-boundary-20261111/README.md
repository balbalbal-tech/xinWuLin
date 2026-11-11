# 原 701 的表、Lua 与 NEW 300ms 准备：不能合并的三层

对照基线：`xinWuLin@031072598611092e3f40d5339e8a6569fe071e36`；原 GS：`5988037fa7f800370581c30c23d3b12a37655a9c`。本专题只核静态原字节、表行、调用边界，不新增编译或玩家验收。

## 本次新增结论

**原 701 可精确对应“NPC近外功攻击”，不能据此把当前玩家的 NEW 300ms 准备命名为原 701 蓄力。** 原 Lua 的空消耗/子弹分类表示没有该分类的逐等级覆盖项；它不抹掉技能表里的 `MissleID=199`，也不证明完整玩家施放免费。当前观察式准备到期走普通攻击结算，没有技能 ID/等级选择字段。

最直接的实现边界是：**Preparing 被接受，不等于攻击已经通过 CD、距离与效果结算。** 当前 NEW 普通 CD 和距离在到期进入核心时才检查，不应提前展示为原技能施放成功。

完整源身份、逐列原值及行号见 [evidence.json](evidence.json)。其中 `O-*` 是原表/Lua证据，`C-*` 是当前实现，静态算术推导单独标记。

## 1. 先核 ID，再看脚本名

[原 skills.txt 物理第 663 行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt#L663) 的表头和记录均为 61 列。0 基列号 0/1/2 为 `701 / NPC近外功攻击 / 20`，列 46 `LvlSetScript` 为 `\script\skill\普通攻击\npc普通攻击.lua`。这是 ID→脚本的证据，不由现文件名 `701.lua` 反推。

- 整个原表 470,245 字节，Git blob `965d2b04a914b5aa486dfa7ddb920beb4487b56d`。去行尾的第 663 行 SHA-256 为 `066755f52e03d328c9d2c387f9c74b2381b4715e79350eea465e7867e8a5a733`。
- [原 NPC 脚本](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB/npc%E6%99%AE%E9%80%9A%E6%94%BB%E5%87%BB.lua#L1-L43) 936 字节，Git blob `4960409a88bb3f69334567ae7d5e0c1b6547aec7`。本次从既有原字节读入，并与当前仓库的 [base64 原文载体](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server/GS/NativeSkill701/Resources/npc701.gbk.base64) 解码结果逐字节比较一致。
- 它不在最近恢复的 44 条 Lua 路径内，但既有精确原字节可用，无须补造或下载替代脚本。显示文本按 GB18030 解码；字节身份使用原文件，不使用显示文本的 UTF-8 编码。
- 本专题未证明原玩家学习槽、客户端展示 ID 或蓄力入口对应 701；名称中的 NPC 也不能单独证明引擎永远禁止玩家引用它。这里保留这个映射缺口。

## 2. 空 Lua 分类不等于空技能配置

同一原表行同时包含这些数据。数值及拼写照原表保留，不为未知枚举和时钟单位添解释。

| 功能层 | 原表字段及值 | 可证明及不可外推的边界 |
| --- | --- | --- |
| 目标 | `TargetType=2`、`ValidObject=456`、`UseRange=96`、`EffectRadius=1` | 原始配置值已证。不能直接等同当前实体 ID、敌我条件、1.5 米或范围伤害。 |
| 命中 | `UseAR=1` | 命中相关开关存在；Lua 概率默认 100 不能代替完整命中链。 |
| 施放时序 | `BurstTime=17`、`BurstSpeed=100` | 本专题没有单位、调度周期及阶段换算证据，不能称为 300ms。 |
| 子弹 | `MissleID=199`、`MissleWaitTime=6`、`MissleNum=1` | Lua 子弹分类为空，仍有表内子弹配置；不据空分类删除它。 |
| 子弹构形 | `MisslesForm=1`、`MissleReferenceFrame=1`、`MissleGenerateOrder=2` | 这里只保留配置，不推定实际轨迹、客户端表现或命中时点。 |

原脚本 8–18、36–42 行的 base/cost/missile/state/immediate 表均为空。原 [GetSkillLevelData 187–202 行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua#L187-L202) 对缺少的索引返回 **-1**，不是返回数值 0。因此可以记录“无此 Lua 等级覆盖项”，不能记录成“无全部资源消耗”“无表内子弹”或“无需原施放管线”。

当前有限恢复也把两层分开：[Recovered_Skill701Bindings](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server/GS/NativeSkill701/Recovered_Skill701Bindings.cs#L18-L56) 分别保留 `TargetType/UseAR/MissleID` 和等级块的 `ValidObject/UseRange/BurstTime/BurstSpeed/MissleNum/MissleWaitTime`。这是现实现的绑定证据，不替代缺失的原运行调用链，也不是所有消费者已接的证明。

## 3. 唯一 damage_life 项：可移植系数，不是完整伤害

原脚本 29–34 行只有一项：`magic="damage_life"`、`damage_factor_x={{1,50},{20,1000}}`。同版本 helper 的 [Line/Link](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua#L95-L161) 和 [缺省系数/取整](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua#L204-L236) 足以作静态推导：在整数等级 1..20 内，X=50×等级。

- L1/L2/L20 的 X 分别为 50/100/1000。脚本注释把 X 定义为百分比系数；L2 的 100 不是“必扣 100 HP”。
- A/B/C/D/E/F/M/Y/Z 缺省为 0；概率 A/B/C 为 0，D/X 为 100。L2 的输出字段顺序为 `damage_life,0,0,0,0,0,0,0,100,0,0,0,0,0,100,100`。
- 这是读源码后的算术结论，没有运行 Lua，也没有证明任何等级已被真实角色拥有、装载或成功施放。角色普通攻击力、命中层、防御、随机与实际 HP 仍决定最终结果。

当前 [MobileNpc701OriginalParameters 16–38 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/MobileNpc701OriginalParameters.cs#L16-L38) 只接 `701/L2`，要求读到上述唯一伤害记录。已有用途是两个明确标注 NEW 的敌方适配器：

- [Practice100](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/MobileNpc701PracticeSource.cs#L13-L38)：原 L2 系数配 NEW Attack8、命中/随机计划、3 米和保持玩家 HP≥1 的规则。
- [Root105](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/MobileNpc701RootSource.cs#L7-L30)：同一系数来源，NEW 敌方属性和实际 HP 致死截断规则。

不能把“已有原参数消费”抹成完全没接；也不能把这两个适配器说成原 701 完整施放，或玩家准备按钮调用了它们。源码中的来源 SHA 常量不是运行时已载字节证明，本次身份核验也只是静态文件核验。

## 4. NEW 300ms 准备实际在哪一层

[当前协议 7–20、46–50 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/shared/New_ConfiguredObservedPreparedStrikeProtocol.cs#L7-L50) 固定 `prepared-ordinary-strike` 和 300ms；请求包裹普通 `NewConfiguredAll31Attack`，没有 SkillId 或 SkillLevel。该普通攻击 DTO 也没有这两个字段。

静态可追的流程为：

1. [Start 281–304 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs#L281-L304) 检查协商、owner、scope/序号、目标生命与版本，捕获观察式上下文，再设 `Due=now+300`。此阶段没有选择原 701，也没有按原技能成本扣费。
2. [Advance 335–359 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/New_ConfiguredManualLevelCombatSession.PreparedStrike.cs#L335-L359) 先重查 owner/位置和目标，再检查到期；到期调用 `AttackOwned`。这些 NEW 失效与取消规则不是从原 Lua 空分类推导的。
3. [AttackOwned 130–145 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/New_ConfiguredManualLevelCombatSession.cs#L130-L145) 绑定结算上下文，进入普通 `AttackObservedAtRuntimePose`，没有转向 `MobileNpc701OriginalParameters` 或原技能装载入口。
4. [Core 88–132 行](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/All31Combat/core/WorldCombatCore.cs#L88-L132) 才检查普通 CD、精确姿态、距离及几何，形成普通伤害提案并请求发布。当前 [政策](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/All31Combat/core/Contracts.cs#L7-L13) 是 CD 750ms、范围 1.5；伤害使用 journal binding 或普通后备值 25，**不能概括为永远固定 25 或必命中**。

因此，准备已受理仍可能在到期时因 `Rejected:cooldown`、`Rejected:runtime_pose`、`Rejected:range` 等拒绝。300ms 不是 750ms 的替代，也不是原 `BurstTime=17/MissleWaitTime=6` 的换算。原表 96、NEW 玩家普通范围 1.5、NEW 敌方 Practice 范围 3 属于不同层，不能仅按数值比例互换。

## 5. 最小移植顺序与保持开放的缺口

1. **可先做纯数据对应。** 固定 GS 提交、ID、物理表行、脚本 blob、helper blob；保留表配置、Lua 覆盖和缺项 -1 三种来源，不把缺项填成原规则的 0。L1/L2/L20 系数可作为未来组件检查的预期值，本专题没有执行这些检查。
2. **玩家技能身份另立入口。** 在任何“原技能701”按钮或协议字段之前，先补玩家所有权/学习槽与原 ID 的证据。现 NEW prepared 槽继续如实命名普通准备；不能把701敌方参数适配器复用当作这一步完成。
3. **目标和时序分别补消费端。** 需要同版本目标枚举/掩码消费、96 的坐标尺度、17/6 的时钟及子弹199实际消费者；缺任何一项就保留 unknown 或明确 NEW 规则。空 Lua missile 表不能省略这一步。
4. **先说明提交时点，再移植消耗/CD。** 界面区分 Preparing、Rejected、Committed、OutcomeUnknown；原成本、CD writer/通知与取消退款仍按各自证据边界推进。这里的参数表不补齐旧专题缺少的 selector/CD 原始字节。

这是一份独立增量，不改既有冻结资料。已发布的首组差异文档保留；本专题及未发布客户端候选不算已发布成果。本次未执行 Lua、原可执行文件、Host、Client 或游戏，未新增组件运行验证，也未完成玩家技能闭环。
