# 麒麟蛊范围几何定向复核

2026-10-13。首样本GS2439 / Unity11392，仅比较同组2438/2440。仅源代码只读与静态反汇编，不执行旧GS，不新增运行实现。

这是[七招初审](seven-skill-semantics.md)后的定向复核；其停止边界适用于本批研究结论。

## 结论

**目前仍不能声称已闭合原版麒麟蛊的圆心、最终半径/单位/边界、目标上限0、效果敌我过滤及稳定排序。应保持范围执行 blocked，不发明 Circle 规则。** 本轮新增的硬证据主要把“普通施法输入”“客户端主目标选择”“客户端VFX”“GS等级参数加载”“GS脚本命令提交”分开，排除了几条容易误恢复的路径。

## 新增的已证链

1. **客户端普通施法输入有主目标身份，效果中心仍未证。** HeroController.CastSpell:350–389 向 GameSession.SendSpellCast 发送 targetGuid + Vector3_INVALID。GameSession:574–588 的packet187另带施法者PositionReal和DirectionReal。这不是把点击点当圆心的通用调用，更不能凭此断言服务器最终focus始终是主目标。手柄另有有限有效位置分支，详见[客户端证据](client-evidence.md)。
2. **主目标距离算法不能移植到效果几何。** AutoState:543–548 / LocatableController:460–469 可证明施放距离使用PositionReal三维距离平方及<=。这不证明effect714的Circle边界。AppGame:1192–1213名为GetNearestHostileUnitControllerList的方法只追加遍历中逐次更近者，不是全部范围敌人，更不是稳定排序的伤害选集。
3. **GS原字段独立且可被等级Lua覆盖。** 0x6a6200 分别读 ValidObject / UseRange / EffectRadius，随后LvlSetScript→GetSkillLevelData→0x6a7146写等级属性。EffectRadius在0x6a673e起按逗号分词；第一值先写radius，第二值存在时第一值复制到void_radius、第二值变为radius。GS等级字段为KSkill+0xa8+level*0x160（radius）、+0xac（void_radius），与Unity的Circle+[2]不是同一个格式。成功处理脚本后0x6a6fac–0x6a7015还给正UseRange加32，这不是对EffectRadius的操作。三招原GS表EffectRadius=1不能当最终半径，也不能靠600÷3猜地图比例。
4. **三招原GS显式链为空，但脚本链尚不能否定。** 0x6a59b6读取NextSkillID→+0x50、SubSkill1/2→+0x60/+0x64；三招表行这些字段空。Lua绑定DoSkill2Target在原ELF注册表指向0x9ddc14，说明有NPC目标命令提交路径；“输入一个主目标”不代表“最后只伤害一个对象”。没有三招Lua，不能编造本招的脚本连锁，也不能因表空断言无连锁。

## 证据矩阵

|问题|已证|仍缺|
|---|---|---|
|中心|普通Unity施法传targetGuid；模板FocusEnemies|效果选择器消费focus时的对象/坐标与快照时点|
|半径|Unity模板[2]、range覆盖首参；GS表1且radius/void_radius可覆盖|三招等级Lua最终值、同版选择器单位、地图转换|
|边界|主目标施放距离使用<=|Circle效果开闭边界、二维/三维、碰撞半径修正|
|目标上限0|spellSelectNumber=0独立于effectMaxCount=1|消费number的执行代码；0的语义|
|敌我|FocusEnemies与onlyCreature模板、UI仅NPC|实际服务器关系判定、召唤物/宠物、过滤顺序|
|排序稳定性|主目标nearest同距留遍历先者|效果目标枚举/排序/截断/去重语义|
|GS根/Next/Sub|读表偏移、三招显式字段空、脚本命令入口|技能特定Lua与从命令到实际目标扩散/伤害的闭环|

## 最小正确实现建议（未实施）

保留原始数据描述符：FocusEnemies / Circle / [2] / selectNumber0 / onlyCreature；将center、unit、boundary、cap、order明确标unresolved，CastTarget与EffectTargets分离。在获得同版效果选择器与QiLinGu.lua之前，不启用此招范围伤害、不把0默认为无限、不称单impact为原版。2438 Rect与2440 Sector同样保留原参数和缺口，不借麒麟蛊猜统一中心。后续若建立多目标事务，其一致性要求也不能充当原版几何证据。

## 随附证据与停止边界

- [客户端证据](client-evidence.md)：逐函数／行号、检索边界及完整缺口。固定源文件未随附，其仓库URL、原blob和规范化读回SHA256在[来源清单](source-provenance.json)。
- [技能参数](skill-parameters.json)：三招原模板保存在roots中，与原三招摘录逐字段一致；不重复附一份相同数据。
- [GS静态报告](gs-static-evidence.md)及[关键地址证据](gs-address-evidence.json)：保留字段、注册表、函数区间和未随附反汇编的哈希。
- 原Lua仍是已有有限检索范围内未找到；没有声称全仓库不存在。recursive=1请求实际只返回根树，不算全仓库递归检索。

到上述源缺口停止，不扩全部75技能，不写新范围执行器。回到[README](README.md)查看版本边界与验收范围。
