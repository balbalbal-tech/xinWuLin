# 范围技能客户端证据：2439 / 11392

只读审查。jian2Code 固定树 28a9d045635b830e32b03ef55364de13c1c4f6d8；未执行旧GS，未新增运行实现。来源、原blob、规范化读回哈希见[来源清单](source-provenance.json)。

## 可证明的模板与输入

- 麒麟蛊 GS2439 对应 Unity11392。effect714：FocusEnemies=8、Circle=0、spellSelectArgs=[2.0]、spellSelectNumber=0、isOnlyCreature=true、isTargetDeadable=false、isExcludeCaster=false、effectMaxCount=1。主招 target Enemy，isTargetNullable=false；castDistMax=3.0。
- 2438 /11391 的 Attack713：Enemies=5、Rect=3、[4,2,0]；其 AuraAttack837 是 Reference。2440 /11393 的 Attack838：Enemies=5、Sector=2、[4,90,0,0]；后续 RunAuraScript839 是 Reference。三者不能只因同为范围就共用猜测的圆心规则。完整原值见[技能参数](skill-parameters.json)的roots 2438／2439／2440。
- SpellLevelArgs.FillEffectMiscArgs（既有固定源第345–374行）从每招等级 Lua 的 effectName+'_misc' 读取参数；skill_valid_object 改 spellSelectType，chance 改概率，range 覆盖 spellSelectArgs[0]。因此 2.0 是模板首参数，不是已闭合的某等级最终半径。
- HeroController.CastSpell（[HeroController.cs:350–389](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/HeroController.cs#L350-L389)）先拒绝死者/不合法死目标，按 target.PositionReal-caster.PositionReal 转向，随后调用 SendSpellCast(spellIdx,SN,targetGuid,Vector3_INVALID)。tgtEffPos 可空入参在该方法中未用于发送。普通施法输入保留主目标身份，而没有传一个有效点击点。
- GameSession.SendSpellCast（[GameSession.cs:574–588](https://github.com/balbalbal-tech/jian2Code/blob/28a9d045635b830e32b03ef55364de13c1c4f6d8/GameSession.cs#L574-L588)）在 packet187 按序发送 spellID、spellSN、targetGuid、tgtEffPos、SpeedSyncInst、caster.PositionReal、caster.DirectionReal。这只是本客户端协议，不能用 packet187 或字段布局解释旧 GS 协议。
- 另一手柄入口 HeroController.SetSpell（:115–209）确实有有效 spellLastPos 分支，但限定11942、ChekIsQingGong以及指定ID；普通 else 仍发 Vector3_INVALID。ChekIsQingGong 依赖 SpellName 表第一个非零 spellId（SpellMgr.cs:120–135），未在本轮取表，故不宣称所有输入路径都已对11392排除点击点。

## 施法选主目标不是效果范围算法

- AutoState.FindTargetBySpellCastType（:935–989）Enemy 调 AppGame.GetNearestHostileUnitController；玩家优先偏好可先调 ByPlayer 版本。
- AutoState.UpdateCombat（:543–548）用 GetDistanceSq(caster,target) <= castDistMax*castDistMax 判断主目标在施放距离内。LocatableController.GetDistanceSq（:460–469）为 PositionReal 差向量的 Unity Vector3.sqrMagnitude。可证明这里是三维位置尺度、闭边界；不能把这个距离算法和 <= 边界复制到尚未找到的 Circle 效果算法。
- AppGame.GetNearestHostileUnitController（:1147–1169）遍历 m_Dir，要求 TYPE_UNIT、Hero.IsHostile、调用者过滤，取严格更近者 num>distance；同距保留遍历先到者。未见 ID 排序或稳定性承诺。此为主目标选择的实现，不是多目标伤害集合。
- AppGame.GetNearestHostileUnitControllerList（:1192–1213）名称容易误导：它只在 distance 比此前最小值更小时追加，得到枚举中的逐次最近纪录，而不是所有范围敌人，也不是最终距离排序。没有证据它服务于 effect714，严禁拿此方法直接作 Circle 执行器。
- SpellJoyStick.SelectAutoCombatTarget（:137起）手柄点附近0.5距离只是辅助选一个主目标，不是本招2.0范围。

## 没有闭合的决定性问题

1. FocusEnemies 圆心最终取主目标实时位置、施放时位置、施法者，还是服务器重写的 focus，尚缺效果选择器实现。
2. args[0] 最终值需 QiLinGu.lua；其单位相对当前重建地图的转换、是否二维/三维、是否含目标碰撞半径、边界等均未知。施放3.0与GS UseRange600不能推导比例。
3. spellSelectNumber=0 到底无限、默认限额、无选择或其他语义，序列化字段未说明；effectMaxCount=1 不是目标数。未找到消费该字段的范围执行器。
4. FocusEnemies + isOnlyCreature 及 UI“只能对NPC伤害”证明模板意图；服务器详细敌我关系、宠物/召唤物/友方NPC处理、过滤先后与运行时脚本覆盖仍未闭合。
5. 无多目标稳定排序、重复消除、上限截断优先级或服务器枚举稳定性证据。

## 检索边界

- 重新读取固定根树与 CodeShare/CodeMain/CodeHotfix 三个具体子树；这些树中没有 SelectSpec 或 TargetSelect 命名源文件。代码索引搜 SelectSpec、FocusEnemies、spellSelectNumber 均空，索引阴性不证明全仓库无内容。
- 请求 recursive=1 后 connector 实际仍返回根树，原研究根树记录已明确标注不是全仓库递归库存（本批仅保留[来源边界](source-provenance.json)，不附完整树），不能声称全仓库递归检索完成。
- 已定向取 SpellEffect、SpellLevelEffectInfo、Spell_Cast、Spell_Cast_Sub、SpellJoyStick、AutoState、SpellCasting、SpellState、SpellSync、PlayerController、AppGame、LocatableController、vector3f、HeroController、SpellMgr、GameSession。来源URL/blob在[来源清单](source-provenance.json)。
- SpellEffect 是客户端 VFX 播放/跟随/投射物显示类。SpellLevelEffectInfo、Spell_Cast、Spell_Cast_Sub 是序列化表结构。不能因类名中有 Effect 就把特效目标 m_targetGuid 当伤害选区中心。
- QiLinGu.lua / YanGu.lua / TaYinGu.lua 仍沿用上轮有限脚本检索缺口，本轮未声称它们在整个仓库不存在。

## 最小正确落地建议（未实施）

先保留数据描述符与证据状态：castTarget=Enemy、selector=FocusEnemies、mode=Circle、rawArgs=[2]、rawSelectNumber=0、onlyCreature=true；将 Center/Unit/Boundary/Cap/Order 明确置为 unresolved。普通主目标GUID与效果目标集合分开。范围执行入口保持 blocked，不把0解释成无限、不假定目标圆心、不用600÷3或现有单impact推半径。不新增生产范围执行器，不按NEW规则称为原版恢复。若后续获得同版服务端 SelectSpec/选择器和三招等级脚本，先逐问题验收再接实际伤害。原子多目标提交可作为后续架构要求，但不构成本次原版几何证据。


相关报告：[范围几何结论](area-geometry.md) · [GS静态证据](gs-static-evidence.md) · [README](README.md)。
