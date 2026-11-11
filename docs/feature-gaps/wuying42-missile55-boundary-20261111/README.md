# 无影脚42：子弹55与候选历史的原版差距

固定当前提交：`xinWuLin@f3822a949dfec8328640dbb3751289fdf363d492`。原配置版本：`gs@5988037fa7f800370581c30c23d3b12a37655a9c`。本次只核静态材料，没有运行 Lua、原程序、SDK、Host 或客户端。

## 新增结论

原42相关五个技能节点确实指向**同一子弹模板55**。完整原子弹表字节现已核实，而不是只有旧报告里的“55”编号。它的表项不能等价成现有 NEW 单目标三次 ordinal；更不能把根的三枚子弹直接再乘上三次伤害。

已有原消费者还给出一个重要约束：在特定条件下，它使用**五槽可覆盖身份历史**，不是“这个目标永远只受击一次”的集合，也不是“成功造成伤害”的收据。该条件是否对42/55成立仍缺实际初始化关联，不能直接接入。

本专题补充原配置到生命周期的具体缺口，不重复学习身份、扣气事务或等级系数专题。[evidence.json](evidence.json) 含16份来源身份、23段精确摘录。

## 1. 原55表项已闭合到精确字节

同版 [missles.txt 第1行及第56行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/missles.txt#L56-L56)：

- ID=55，Name=无影脚，Type=0。
- LifeTime=2，Height=60，Speed=0，MoveKind=0。
- CollidRangeW/H=9/9，DamageRangeW/H=9/9。
- AutoExplode=1。
- ZSpeed、ZAcceleration、Param1、Param2、DamageNumLimit均为空字符串。

完整文件23463字节，Git blob `d25c89285a1a86bfbe222ca75333d10b6f28d59d`，SHA256 `1f0b77e29fbed3d69d36134eb90c0b4f8439f5de9f08f60a27b502702ecb2870`。解码文本分别按GBK和GB18030还原，均精确匹配原文件长度和Git blob。证据另保存原表头与第56行的原始字节编码及行hash；没有把UTF-8显示字节冒充原资源。

同版 [skills.txt 第42行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt#L42-L42) 与 [177–180行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/settings/skill/skills.txt#L177-L180) 把42、188、189、190、191全部指向MissleID55，五者并非五个不同子弹模板。42→188→189与189的190/191分支关系仍分别保留。

[原42 Lua 第18–21行](https://github.com/balbalbal-tech/gs/blob/5988037fa7f800370581c30c23d3b12a37655a9c/script/skill/少林武僧/无影脚.lua#L18-L21) 的L1 `skill_missle_num=3` 是根节点的子弹数量配置，**不是当前整个三ordinal计划的另一种表述**。

解释边界：

- 9是表字段值，不宣布为9米、9格半径或9个目标；2不直接换成2秒或任意毫秒数。
- Speed0、MoveKind0是原配置值；仍需真实初始化、激活和visit路径才能证明某一实例如何存活。
- AutoExplode1不证明“受理立即伤害”或“碰到目标就必定爆炸”。
- 空DamageNumLimit必须保持“空”，不能自行改成0、-1、无限制或1。解析默认值和实际写入者尚未闭合。

## 2. 从表到运行对象仍有真实选择与修改

现存同版 [6a4a92归档84–105行](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/6a4a92.asm#L84-L105) 不是把整行表简单复制进子弹：

1. 先前要找到模板和施法者并完成实际分配、定位对象槽。
2. 读取技能byte标志，为各项选择模板DWORD或virtual20按level/caster取得的值；每项重新读标志，不能把所有选择压成一次快照。
3. [293–311行](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/6a4a92.asm#L293-L311) 的末项从模板+54或selector57取值，再截为BYTE写入对象+24。不要因前面的偏移连续而把末项误写为模板+50。
4. 随后的 [312–345行](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/6a4a92.asm#L312-L345) 读取施法者属性100一次，将该值的两倍依次加到对象BYTE16/17/18/19，分别截为低8位写回。这里是确定的原指令操作，**尚未靠模板loader闭合表列到这些字段的映射**，因此不据它擅自计算“42实际范围=9+某属性”。

当前已有 [MissileInitializationPrefix](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/components/MissileCreationSlice/MissileInitializationPrefix.cs#L1-L43) 两段有限实现，覆盖上述选择前缀，到属性100操作前停止。它要求调用者提供真实模板/技能依赖，既不是55模板加载器，也不是完整42施放入口。不应再复制一套相同前缀，然后以两套组件数量增加当作原版进度。

本次只把归档显示机器码重组，6a4a92共2813字节与已有pin相符；没有重新读取ELF或复核FDE，也没有证明42一定走到这些调用边界。同版原程序身份沿用[既有来源记录](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/feature-gaps/missile-region-20261108/SOURCE_PINS.json#L1-L11)，不是本次新增原程序验证。

## 3. 原候选历史不是伤害幂等收据

同版 [e25d96 第489–526行](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/missile-receiver-history-slice-20261108/source/e25d96.asm#L489-L526)：

- 到达该地址前，原函数已经过其他施法者、技能及候选条件；单独调用历史检查不意味着这些条件满足。
- **仅对象DWORD C8==-1时**，检查D0、D4、D8、DC、E0五槽。
- 比较的是通过4b9eca读取的候选NPC+8，不是候选池索引。五槽都参与比较，包括值0；不是从“已成功命中数”推算有效槽数。
- 命中任何槽会跳过当前候选；C8非-1仅跳过这个过滤，不代表没有后续历史写入。

[735–779行](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/missile-receiver-history-slice-20261108/source/e25d96.asm#L735-L779) 显示receiver调用返回后的尾部：

1. 5b4484正常返回后进入e26a5e。
2. 重读候选NPC+8，将此时身份写到D0+4*E4。
3. E4递增并按5取余；这个写入不以receiver返回值或伤害是否为正作为条件。

所以前后身份读取不能合并；回调后的身份可能不同。五次后续写入可覆盖旧槽，原身份不再被这个局部过滤挡住。不能用永久HashSet、成功伤害列表、客户端HP变化或root ordinal收据替代这段原状态。

这里并未证明55的空DamageNumLimit最终令C8等于-1，也未证明该原候选路径对42已全程可达。原模板解析、C8生产者、候选遍历、关系判断、预算和receiver真实效果仍是独立缺口。

现有 [MissileReceiverHistory](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/components/MissileCreationSlice/MissileReceiverHistory.cs#L1-L29) 已实现这两个**到达指定边界后**的有限操作；[MissileReceiverExecution](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/components/MissileCreationSlice/MissileReceiverExecution.cs#L1-L31) 只桥接另一条有限sequential分支，任意传入delegate不是原伤害实现。已有组件不能当作玩家接线或原42完成证明。

本次重组e25d96的3880显示机器码字节及4b9eca的17字节，与现存pin吻合。该范围足以支持上述局部顺序，不替代缺失调用者。

## 4. 对当前NEW三击的具体影响

当前 [WuyingThreeImpactSource](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/server-business/Online/ActiveSkills/WuyingThreeImpactSource.cs#L5-L15) 和 [SchedulePolicy](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/server-business/Online/ActiveSkills/WuyingThreeSchedulePolicy.cs#L3-L24) 明确采用42/188/189三个ordinal、0/300/600ms、同一已受理目标creation。其 [算术契约](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/server-business/Online/ActiveSkills/WuyingThreeImpactCombatArithmetic.cs#L8-L25) 明说没有原missile55、没有AOE，miss也消费该ordinal。这仍是可保留的NEW有限玩法，不能把新表证据直接塞进旧协议后称原版。

另一个 [StationaryMissileLifecycle](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/server-business/Online/ActiveSkills/StationaryMissileLifecycle.cs#L1-L25) 是现accepted-Core时钟下的纯决策函数，不负责真实目标、碰撞或伤害。返回ProbeCollision不是已命中；单次collision后退休是它的有限约束，不自动适合原55。

当前网络写观察改进、原学习授权、权威扣气和子弹候选消费是不同工作。写反馈更准确不能证明原55运行；引入原55也不能绕过此前已证的学习owner不兼容或重复扣气。

## 5. 最小下一步与禁止跨越的边界

优先继续已有NEW玩家技能入口的独立授权/反馈工作。本专题不要求停下该线，也不建议立刻替换三击。

若要推进原55，最小可独立准备的依赖是：

1. **纯来源绑定。** 以这里已核的原表头、55行和五条技能关联固定配置，保留空字段，明确原单位；不要先造运行时默认值。
2. **实际模板读取者。** 闭合列到template DWORD/byte、空DamageNumLimit默认值及C8写入，连同技能覆盖标志和施法者属性生产者。缺任一项就保留Unknown，不能用合成对象填过。
3. **复用现有切片但补调用条件。** 仅在真实分配/对象身份和原到达条件成立时使用已有初始化与历史API。属性100修改是原前缀后确有的下一操作，但还需真实值来源及异常后所有权政策。
4. **另立子弹身份与候选消费层。** 根施放收据负责费用/重放，子弹实例负责生命周期，候选历史负责该局部过滤，伤害提交负责实际HP；四者不合并为一个ordinal集合。新多目标工作必须有新的版本化契约，不改变旧三击收据含义。
5. **最后才接目标和时钟。** 原坐标/单位、激活、候选遍历、目标关系和receiver证据齐备后，再讨论原多目标或多子弹；不能从9/9、LifeTime2或根missile_num3推出最终命中次数。

建议未来验证：空字段保持、模板/virtual逐项分支、低8位截断、C8=-1与非-1、初始零槽、五槽覆盖、receiver返回0后仍写历史、回调前后身份不同，以及失败后不得重播有副作用回调。**这些仅是待执行要求，本专题未运行测试。**

本增量没有修改现有三击、资源、目录、学习、Host部署或任何旧冻结文档；没有新增玩家验收或发布结论。

