# 下一批七招原版语义审查

2026-10-13。只读来源审查；没有执行旧GS，没有新增运行实现或“已恢复技能”。

本报告是七招初审的历史结论和下一步建议。后续[范围几何复核](area-geometry.md)是三招范围原版语义的最新停止边界：2438／2439／2440仍保持blocked。本批没有实施范围执行器，不把以下NEW试验建议写成已完成结果。来源版本及原值见[参数](skill-parameters.json)、[GS原行](gs-skill-rows.json)与[来源清单](source-provenance.json)。

## 结论

**七招都不应直接新增动作挂到现有单目标single-impact，然后称为完整原招。优先实现可验证的范围选择及原子多目标结果通用原语，首个最小落点为麒麟蛊2439。** 这不是七招全部需要同一种执行器：351/361需要脚本驱动、持续/状态能力；2438/2439/2440需要范围与组合效果；2381/2382还涉及灵貂指挥、子技能链。没有依据把所有“蛊”都叫毒DOT，也没有依据把Self脚本说成自身增益。

审查时点[main固定24bc4da8b06ef4e0707d2112c78aab81e701fa9f的CombatTestCombatService](https://github.com/balbalbal-tech/xinWuLin/blob/24bc4da8b06ef4e0707d2112c78aab81e701fa9f/server-business/Online/CombatTest/CombatTestCombatService.cs)显示：PolicyId仍为new-source-monster-single-impact-five-models-v2，Executable仅检查非派生、Type1、TargetType2、DamageType0/1/2及UseRange。Cast只校验并改变一个request.TargetId，扣固定测试资源，以NEW物理代理算一次damage。已有原动作与来源身份改善不改变该玩法边界。同期固定来源ZhanmoSourceData也经核对，已有嗜血/蚀毒刃等分支，不把本次七招计入完成数。

## 逐招小表

数值为原worlddb基础模板默认值；Lua可覆盖stage、cost、选择类型/半径、chance及效果参数。下列“时刻”证明进入效果阶段，不证明GS命中时间或未恢复脚本真正伤害发生时间。

|GS／Unity|可证明触发与目标|反馈时刻与类别|资源链|当前代理差异／阻断|
|---|---|---|---|---|
|351 疯蛊／11398|主动，spellTargetType Enemy；effect720 **Self**，RunAuraTickScript202，脚本**265**，args 0,0,0,265,11478,2571|Cast默认866ms开始self tick脚本；不是root直接Attack。UI称单敌蛊虫攻击并流血，11478子行为AuraAttack支持状态伤害方向，tick周期未闭合|skill_5d_2004；Channel0ms xg1；子11478→level11481→cast0，effect913 FocusEnemies[1] AuraAttack，label16。根直接FX/missile表空不能排除脚本实体FX|GS missile112/wait18，无Next/Sub显式值；FengGu.lua及GS疯蛊.lua缺口。自身脚本入口≠自身buff，亦未证明SummonObject。流血具体数值/时长/叠加/终止未定|
|361 万蛊蚀天／11408|主动Enemy、targetNullable=true；effect730 **Self** RunAuraTickScript202，脚本**2306**，args 0,0,0,2306,11461,1012|Cast866ms脚本启动；UI称蛊虫所到之处所有敌人且流血。effectMaxCount0不能自己改成一次|skill_5d_2004；Channel0ms wgstA；ProgressStage2；子11461→同号cast，effects844 FocusEnemies[2] Attack、846 Reference ChangeAttrs、847 Reference Attack|GS missile114/wait36，Next/Sub空。需要移动/范围/持续子事件真相；1012只是脚本尾参，不能因为数值撞到NPC技能1012就认作万蛊的直接子技能|
|2438 魇蛊／11391|effect713 **Enemies/Rect** args[4,2,0] Attack；837 **Reference**[1] AuraAttack、label8；二者isOnlyCreature=true|Channel默认866ms同时两效果；不是Cast1732ms。范围伤害+关联aura，非普通单体|skill_5d_2004；Channel866ms fgA；根直接FX/原missile行空|GS missile626/wait18；Lua YanGu。UI明确范围NPC伤害与基础蛊术连锁。范围几何、Reference承接、aura参数待执行器/脚本|
|2439 麒麟蛊／11392|effect714 **FocusEnemies/Circle** args[2] Attack，isOnlyCreature=true|Cast默认1000ms；Channel声音800ms；模板仅一个Attack，最小可验证范围候选|skill_5d_2003；fgA；stage[800,200,66,0]；根直接FX/原missile行空|GS missile626/wait18；Lua QiLinGu。UI称范围NPC伤害与连锁，Lua伤害/连锁未闭合；不能直接称纯单体，也不能称完整范围原版|
|2440 踏影蛊／11393|838 **Enemies/Sector**[4,90,0,0] Attack、isOnlyCreature；839 **Reference**[1] RunAuraScript201、脚本**213**、isResumable=true|Cast默认966ms；Channel声音866ms；范围打击+可恢复脚本状态|skill_5d_2001；wgstA；stage[866,100,33,0]；root FX空|GS missile626/wait18；Lua TaYinGu。213与沉醉吟同脚本号不证明同参数行为；需Reference效果生命周期及连锁，不能只播一下扣血|
|2381 折花令／11874|effect3830 **Enemy**[5] Attack，但chance=0、maxCount=0、args=null，isOnlyCreature=true；主动、isJudgeHit=false|Chant默认0ms只是模板触发位置，不能凭空认定可靠即时伤害|skill_cy_2011仅w1/w2树身份；Channel bdyaxja缺精确资源，bdyxja不是已证别名|UI明确吹笛指挥灵貂伤害范围NPC；GS2381→Next2384→Sub2387。Unity ZheHuaLing及GS三段Lua未闭合；不能取Enemy字段覆盖召唤物指挥语义|
|2382 雨霖铃／11875|effect1734 **Enemy**[7] Attack，chance1、maxCount1、isOnlyCreature=true、isSubSkillDisable=true；主动、isJudgeHit=false|Cast默认0ms；存在单目标模板Attack，但不等于整个技能一次单体|skill_cy_2010仅w1/w2；Channel0ms thza；root直接FX/原missile行空|UI明确吹笛指挥灵貂制造毒雾伤害范围NPC；GS2382→Next2388→Sub2391。YuLingLing及GS三段Lua未闭合；毒雾持续/范围与宠物事件不能用一次代理代替|

所有七招isPassive=false、isAttack=true、isSummonSpell=false。后三个五毒基础招isJudgeHit=true；351/361与两翠烟招false。isSummonSpell=false只证明根标志，**不反证脚本或已召灵貂的参与**。五个蛊术costItem34801×1；翠烟两招模板无物品费，均不证明Lua覆盖后的全部消耗。

## 2439范围几何：已证与未证

- 已证：selector=FocusEnemies(8)、mode=Circle(0)、spellSelectArgs=[2.0]、spellSelectNumber=0、isOnlyCreature=true；spellCastDistMax=3.0（施放距离，与效果范围不是同一字段）。effect714只有一个Attack模板，chance1、maxCount1。
- **中心未闭合**：FocusEnemies枚举名提示围绕focus选敌，但当前原客户端源码与表不足以证明focus最终指向主目标、点击位置还是运行时替换对象；本次不把“必定以敌人为圆心”写成原版事实。
- **半径候选2.0，单位/边界未闭合**：FillEffectMiscArgs的range覆盖spellSelectArgs[0]，支持首参数作范围；但实际选择器距离算法、Unity→当前地图尺度、闭/开边界未证明，且QiLinGu.lua可覆盖它。
- **角度无已证参数**：Circle行只有[2.0]，没有扇形角度；不能借2440的90度，也不能自行加入朝向限制。
- **目标上限未闭合**：spellSelectNumber=0是原值，不直接解释成无限或0目标；effectMaxCount=1是另一字段，不可混同“最多命中1个敌人”。实际目标上限/排序应找原执行器或以清楚标注的NEW临时规则另定。
- 下一实现若尚无更多证据，只能先做独立、可配置的Circle选择器/多目标事务测试（显式NEW中心、半径单位、边界、排序/预算规则），暂不宣称已按原2439完整接通。接到原UI时必须显式差异标识并保留上述缺口；最小任务不依赖猜出原几何。

## GS交叉核对

原skills.txt本次按gb18030解码并保存完整七根及递归Next/Sub行。七根Type1、TargetType2、UseRange600；五毒DamageType1/WeaponLimit2048，翠烟DamageType0/WeaponLimit4096。这些GS枚举不应与Unity相同数字混用。所有七根PoisonFlag/PoisonSeries列为空，因此不能从GS列证明毒DOT或证明完全无毒。

- 351/361：Type1/Target2、ValidObject456、UseAR0，分别Missle112/114。根无显式Next/Sub不等于无脚本子技能。
- 2438/2439/2440：Type1/Target2、ValidObject128、UseAR1、Missle626。
- 2381/2382：Type1/Target2、ValidObject128、UseAR0；Missle477/wait6与475/wait12；NextWait均1。2384/2388为Type2/Target0/ValidObject2/UseRange9999；Sub2387/2391同样Type2/Target0，不能经现Executable当可主动施放root。
- GS原LvlSetScript均确指相应中文Lua（见[GS原行](gs-skill-rows.json)）。MissleWaitTime不在此换算毫秒，未闭合原tick单位与每招脚本，不能套Unity时钟。

## 时刻与资源证据边界

本次重新解码6张原表，所有declaredRows=decodedRows、duplicateKeys=unreadBytes=0；SpellInfo→SpellLevel→Cast/Effects按真实ID关联，特别11874→level11892、11875→level11893。不要把levelID当spellID，Unity11892本身是另一招桃花瘴。

原SpellSelectType明确Enemy3、Enemies5、FocusEnemies8、Reference13，SpellSelectMode明确Circle0、Sector2、Rect3。SpellDef.GetSpellEffectScriptID规定RunAuraScript跳一字段、RunAuraTickScript跳三字段，因此265/2306/213是实证脚本号。

SpellLevelArgs.GetSpellLevelProto会Clone后调用FillCostArgs、FillStageTimeArgs、FillMiscArgs、FillMissileArgs、FillSubSkillArgs、FillEffectArgs、FillEffectSubSkillArgs。FillEffectMiscArgs允许Lua改变skill_valid_object、chance、range。故2381的chance0是模板阻断，**不是声称正式原游戏永远不造成伤害**。其运行时覆盖尚缺。

动画与音频精确树身份/哈希沿用既有已验证证据，见[资源证据](resource-evidence.json)；本轮未取回新动画曲线或验证骨架，不冒称已可播放。xg1=42262B、wgstA=75158B超过旧32768读取上限；fgA=11386B、thza=8113B。根字段与missile表空是局部结论；状态、实体、子技能资源仍可由脚本或其他表提供。所有候选尚不能给“整招无FX”的结论。

## 脚本与静态边界

有界检索覆盖37个已有归档的Lua成员名、审查时可见的Lua文件名，以及已有原jian2Code根树与Resources树，未命中七招对应Lua。范围详见[来源清单](source-provenance.json)；这不是全仓库不存在证明。已有原Lua/GS脚本未形成闭环，未把异名脚本强行当替代。

原GS ELF与静态恢复资料可供核对，但符号里Poison/Aura/NextSkill/CastSkill仅证明引擎有通用能力，不能恢复外置Lua中本招数值和流程。本次未运行ELF，未把符号存在当特定技能实现证据。

## 下一实施最多三项

1. **通用范围选择＋原子多目标结果，先2439。** 用显式技能语义描述符分开CastTarget与EffectSelector，先实现FocusEnemies/Circle和NPC限制，保留原模板[2]证据，但中心、真实半径/尺度、边界和目标上限未闭合；先以显式NEW策略单测，不冒充原选择器。一个operation下验证所有目标generation/revision、预算和资源，再一次保存多目标damage/miss/death，不在客户端为每目标重发根cast。每个结果有稳定effect/target身份与去重；测试半径边界、零/一/多目标、友方/玩家排除、跨代、重放、保存失败原子性。2439基本范围能做成有意义NEW试验，不宣称Lua连锁/原数值已恢复。
2. **状态/aura与定时效果原语，随后2438/2440。** 生命周期与source operation/effect/target generation绑定；Reference关联上一选择集；明确apply/tick/remove与断线、死亡、重入、地图切换处理，先实现可证明状态框架，不猜265/2306/213脚本。351/361留待自身脚本、流血与子链参数闭合，再接入而非自造持续次数。
3. **子技能/受控实体命令证据闭合，再两翠烟。** 优先定位已有资料中GS2384/2387/2388/2391与Unity ZheHuaLing/YuLingLing及召唤物映射；建立父operation→子事件→目标结果契约，区别“已有灵貂收到指令”和“本招新召唤”。无证据时保持blocked，不用召一个假模型或补通用毒雾冒充恢复。

新原语前保持已发布root回归，不把整套旧单impact迁移当先决条件。若新增visualCoverage枚举，**技能/世界协议已独立：Host与客户端各自codec白名单/枚举、快照缓存与不变响应都须同步测试**；同时新增效果事件不是仅增枚举可完成。零毫秒呈现必须pending owner建立后才派发，延迟声音与伤害时刻分开，取消清理仍须覆盖death/new cast/map exit/detach。

## 本批随附与原研究定位

- [技能参数](skill-parameters.json)：七根完整Unity模板、UI原文、审查注释及去重后的子招／辨异行；六表静态解码校验。
- [GS原行](gs-skill-rows.json)：七根与递归Next/Sub完整原行。
- [资源证据](resource-evidence.json)：既有精确资源身份、未验证边界与固定仓库出处。
- [来源清单](source-provenance.json)：固定main回读、原表、客户端源、有限脚本检索边界。
- 原研究的解码脚本、日志、main源文件和检索工作记录不随附；本批不提供其运行时验证。原研究报告与输入哈希保存在[MANIFEST](MANIFEST.json)。
