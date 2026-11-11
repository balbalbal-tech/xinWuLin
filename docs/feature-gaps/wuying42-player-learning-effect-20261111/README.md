# 玩家技能候选：无影脚 42 的学习、等级与效果边界

固定对照：`xinWuLin@031072598611092e3f40d5339e8a6569fe071e36`；原 GS：`5988037fa7f800370581c30c23d3b12a37655a9c`。只读源码与原字节，无 Lua/SDK/游戏执行。本专题接续原701身份核查，改选有明确玩家教师入口的**少林武僧无影脚42**，不把 NPC 普攻或 NEW 300ms 普攻准备当它的原版实现。

## 1. 为什么能选它：教师、表行和五份原 Lua 一致

[原玄苦脚本](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L73-L102) 明确有 `SKILLS[42]`，`main()` 仅在玩家 Faction1、Route4 时调用 `master_main(1,4)`。既有 `luohan35.source.base64` 虽以35命名，实际保留了这份完整教师脚本，包含42，不能按载体文件名裁掉后半内容。

该载体解出的原文为 2,247 字节，Git blob `bb9a06191ce2131ccdeaadbd0004fd435ca76f04`、SHA-256 `38a0a045df27eb274cf6e57a939667959aec76609efb0f99cbfe0cea857228d3`；与同一 GS 提交中 `script/中原一区/少林/npc/玄苦.lua` 的树条目一致。

[原技能表](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt#L42) 物理第42行对应 ID42、名称无影脚、Faction1、Route4、MaxLevel9，脚本指向 `少林武僧/无影脚.lua`。后续188/189/190/191位于物理177–180行，不按“行号=ID”猜测。五份 Lua 均已恢复精确原字节，逐份与当前仓库 blob 和既有资源清单相符。

完整表行原字节、列号、归档 pointer、源码行和静态等级矩阵见 [evidence.json](evidence.json)。这是明确玩家技能来源，不代表当前角色已经学会或当前默认客户端已经能施放。

## 2. 学习边界：39/L6 与 FormerSkillID38951 不能混用

教师 [74–78行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/%E4%B8%AD%E5%8E%9F%E4%B8%80%E5%8C%BA/%E5%B0%91%E6%9E%97/npc/%E7%8E%84%E8%8B%A6.lua#L74-L78) 给出：

- 学习前提 `levelless={3,1,0,39,6}`：一个前提39/L6；同版 helper 的 `Calfroskill` 对已学技能直接通过，对未学技能按这里的前提检查。
- 三个关键点为 `{1,48,180000,1000}`、`{2,50,30000,1000}`、`{9,64,0,1000}`。字段是技能等级、玩家等级、经验参数和第4列要求。
- 技能表另有 `FormerSkillID=38951`。这是独立的表字段，不是教师前提39/L6的另一个写法；本专题未证明38951的完整连招消费语义。

原 [门派头文件599–648行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/task/faction/faction_head.lua#L599-L648) 给出“学习武功”菜单，路线匹配后调用 `AllowLearnSkill()`。原 [技能树操作25–67行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/%E6%8A%80%E8%83%BD%E6%A0%91%E6%93%8D%E4%BD%9C.lua#L25-L67) 检查玩家等级、经验、前提及金钱。假设引擎将未学等级返回0，首次学习静态结果为：48级、39至少6级、180000经验和90000铜钱。

**第4列1000不能直接写成已执行的声望门槛。** 教师注释称门派贡献度，helper 提示文本称声望；其 `GetReputation()` 检查在47行被注释，`yeslearn` 也未显示声望扣除。本专题只确认这份 Lua 的行为，不排除尚未核的引擎侧要求。

[yeslearn 103–129行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/global/%E6%8A%80%E8%83%BD%E6%A0%91%E6%93%8D%E4%BD%9C.lua#L103-L129) 先重新检查，随后依次调用 `ModifyExp`、`Pay`、`LearnSkill/LevelUpSkill`。这证明调用顺序，不证明底层借记成功、整体原子提交或失败回滚。当前若做玩家学习账本，应另立清楚的提交政策，而不是把这一串调用当成原版事务保证。原生学习窗口到42选择回调、真实玩家等级哨兵和上述引擎 API 效果仍未闭合。

## 3. 目标、资源与效果图

下列均是同一原表行/脚本的可核事实；原始单位和枚举不擅自翻译成现代距离或毫秒。

- 五个ID均为 `TargetType=2`、`ValidObject=456`、`UseRange=96`、`WeaponLimit=1`、`DamageType=1`、`Series=7`。42/188/189的 `UseAR=1`，190/191为0。这些差别不能统一套成一次普通攻击。
- 根42的表默认属性是 `cost_gas_point=3`、`skill_cast_effect_time=2`、`skill_interrupt_rate=-55`。**42的 Lua cost 表虽空，根表仍有气值3。** 本次未证明原引擎究竟在哪个阶段借记、失败是否退还。
- 表配置链为42 `NextSkillID=188`，188 `NextSkillID=189`，189 `SubSkill1ID=190/SubSkill2ID=191`。下一技能和概率子技能是不同关系，不把所有节点直接开放成玩家快捷槽。
- 五行均配 `MissleID=55`。42表内 `BurstTime=18/NextSkillWaitTime=12/MissleWaitTime=5`；其 L1 Lua 覆盖分别为burst12、next-wait6、missile-num3。188表内next-wait12，而其 L1 Lua 覆盖为2、missile-num1。
- 五份 Lua 都没有 state 或 immediate 项，damage项均为 `damage_life`。这不足以证明所有引擎外部状态作用不存在，也不能跳过各节点的目标、命中和子弹处理。

因此不能从“42→188→189三个ID”推出原版仅打三次，也不能把根的 `missile_num=3` 直接解释为当前三个 ordinal。原子弹实例生成、碰撞去重、目标消费、分支替换与时钟尚需各自的证据。

## 4. 等级会改变结构，不只是增加一个伤害数

下表只用原点列和同版 [Line/Link/取整 helper](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/skillfunctions.lua#L95-L238) 做静态算术。X是百分比系数，时序保持原始数值；不是运行记录。

| 等级 | 根42：burst / next-wait / 弹数 / X | 188：next-wait / 弹数 / X | 189 X | 190分支概率/因子 | 191分支概率/因子 |
| --- | --- | --- | --- | --- | --- |
| 1 | 12 / 6 / 3 / 30 | 2 / 1 / 30 | 85 | 0 / 0 | 0 / 0 |
| 3 | 12 / 7 / 4 / 40 | 2 / 1 / 40 | 95 | 0 / 0 | 0 / 0 |
| 4 | 12 / 7 / 4 / 45 | 2 / 1 / 45 | 100 | 8 / 10 | 0 / 0 |
| 5 | 18 / 7 / 5 / 50 | 2 / 1 / 90 | 110 | 9 / 12 | 0 / 0 |
| 6 | 18 / 7 / 5 / 55 | 2 / 1 / 95 | 120 | 10 / 14 | 0 / 0 |
| 7 | 22 / 8 / 6 / 60 | 2 / 1 / 90 | 130 | 11 / 16 | 0 / 0 |
| 8 | 22 / 8 / 6 / 65 | 2 / 1 / 95 | 150 | 12 / 18 | 3 / 9 |
| 9 | 22 / 8 / 6 / 70 | 6 / 2 / 100 | 150 | 15 / 20 | 5 / 12 |

直接影响升级移植的细节：

1. **188的X不是单调增长。** 原文从L6的95降到L7的90，再回升，不能用通用线性升级替换整张曲线。
2. L4开始189的190分支出现非零参数，L8开始191分支出现非零参数。不能把L1“两个概率均0”的限定永久推广到高等级，也不能仅凭这些参数就声称分支调度和随机顺序已恢复。
3. 190/191自身的X曲线也不同，L1为136/188，L9为342/535；它们不是把根伤害乘上上述“因子”即可擅自合成的两个追加命中。
4. 五行 `MaxLevel=9`，教师也止于9。Lua里存在19级关键点不能单独授权学习到19级或证明等级加成的有效上限。

原曲线具体见 [42](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E5%B0%91%E6%9E%97%E6%AD%A6%E5%83%A7/%E6%97%A0%E5%BD%B1%E8%84%9A.lua#L8-L38)、[188](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E5%B0%91%E6%9E%97%E6%AD%A6%E5%83%A7/%E6%97%A0%E5%BD%B1%E8%84%9A%28%E5%AD%90%29.lua#L8-L37)、[189](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/%E5%B0%91%E6%9E%97%E6%AD%A6%E5%83%A7/%E6%97%A0%E5%BD%B1%E8%84%9A%28%E5%AD%90%E5%AD%90%29.lua#L8-L39)；证据文件保留190/191全文及所有1..9级数值。

## 5. 当前已有实现：不能另造一个“三击”而忽略它

当前 [MobilePlayerRootBatch2Contract](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/shared/MobilePlayerRootBatch2Contract.cs#L5-L55) 已存在明确的 NEW 移动端技能目录适配：根42、当前显示ID11076、仅L1、气3、族冷却4000ms和三个ordinal。这里的 catalog20 是技能目录版本，不是 configured 存储 schema20/22 的兼容证明。

- [参数读取](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/ActiveSkills/WuyingThreeImpactSource.cs#L4-L61) 已读取42/188/189三份真实 Lua 的L1系数，计划固定X30/30/85与0/300/600ms。不能写成“原Lua完全未接”。
- [现算术](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/ActiveSkills/WuyingThreeImpactCombatArithmetic.cs#L9-L64) 明确NEW有限角色：PlayerLevel1、Route0、特定手套和固定属性域。它不是原玄苦的48级/Route4学习角色，也不是默认玩家原生技能的身份凭据。
- [Host后续调度](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileTumoDemo.cs#L387-L402) 和 [实际HP发布](https://github.com/balbalbal-tech/xinWuLin/blob/031072598611092e3f40d5339e8a6569fe071e36/server-business/Online/BusinessServer.MobileBladeRootCombat.cs#L80-L112) 的源码调用已在当前提交中。首次impact提交并发布HP后才记录时钟锚点，后续按独立NEW计划推进；晚到tick最多给一个ordinal，不是原弹数补发规则。
- 现计划明确不含原子弹55、190/191替换随机链、原FormerSkillID连招条件或一般等级。目标创建身份、死亡及取消停止规则有独立NEW处理，不由原Lua曲线自动推出。
- 本次检查的 `ConfiguredLearningExperience` 只提供35与1228入口；不能据此断言全仓不存在42学习，但本专题没有找到“原玄苦42规则→目标玩家的已学账本→默认快捷槽→当前施放owner”的完整证据。

因此当前状态是**已有NEW有限技能源码接线，原玩家完整学习和施放未证**。本次没有运行上述组件，不能把它们标成新近编译通过、Host跑通或玩家已验。既有 NEW 300ms observed 普攻请求也没有因此获得42身份。

## 6. 建议的下一项玩家移植候选

**候选：把无影脚42/L1作为一个明确命名的玩家技能入口，接通已学身份、气值与已有有限效果owner；暂不开放升级或原版连击等价宣传。** 先选择承载该入口的现有玩家 profile，保持移动端有限目录与 configured schema14 普攻准备的权限、存储和协议各自独立。

最小顺序：

1. 建立可核的学习结果与槽位授权。原教师39/L6、等级/经验/铜钱规则可以作来源依据，但应先核实际角色资源与学习API；未学、前提不足、资源不足和重复学习必须有明确结果。若为了可玩性采用NEW获取方式，单列差异，不能冒称原玄苦学习完成。
2. 施放请求携带经服务端验证的42/L1身份，读取同一玩家的气值owner并处理气3，而不是给零消耗普通攻击换图标。已有原Lua成本空表不是免气依据。
3. 复用已存在的L1参数和有限三ordinal实现时，保留其NEW时序、角色输入、目标与提交边界，不移植成另一套重复代码。若目标profile不满足其有限输入，先定义新的有证据输入域，不能强行通过旧适配器。
4. 等级2以上继续关闭，直到上述等级矩阵、子弹/子技能图、等级继承、原时钟、命中与分支随机消费者分别落实。纯系数检查、学习事务检查、技能owner组件检查和真实玩家端到端验证分开记账。

这份建议是下一步范围，不是已完成实现或运行结论。20份来源、38段精确摘录和五份恢复Lua的身份已静态核验；旧冻结专题保持不变，新文档未发布。
