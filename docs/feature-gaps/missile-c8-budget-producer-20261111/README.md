# 飞弹 C8 生产者与模板候选预算：不能由空 DamageNumLimit 推导

本专题只补原无影脚42／飞弹55的一个缺口：C8在哪里产生、模板候选预算从哪里来、调用顺序如何限制移植。原版本固定为 `balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`，反汇编与实现对照固定为 `xinWuLin@f3822a949dfec8328640dbb3751289fdf363d492`。发布检查点为 `66f3f3717e58078cdfe01869b054ffa5bc5f6bc5`，其 server-business、components、client、shared 树与固定对照相同。候选尚未发布，不改以前的冻结专题。

## 1. 已闭合的生产者：C8来自技能 selector70

[e23cf4 L446–488](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/e23cf4.asm#L446-L488) 的确切顺序是：

1. BC、C0、C4各写 -1。
2. 取当前 missile+30 的技能对象及其 virtual+20；等级是 missile+38 **有符号字节**，不是默认1或无符号等级；第4参数是本次 e23cf4 开头查得、保存于局部变量的 caster。
3. 调用 virtual20(selector=0x46，即70, level, caster)，将返回的32位值写 C8。
4. CC写0，清 D0起20字节，即五个32位槽，E4、E8、EC依次写0。随后仍有 selector75→F0 和其他尾部工作，不能把这一片段当完整激活。

**这不是从 missles.txt 的空 DamageNumLimit 直接赋值 C8。** 原表第56行的ID55末列确实为空，但那只是一项原字节事实。

调用条件不能省略：[e23b3e L101–128](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/e23b3e.asm#L101-L128) 在先前caster／条件性保留门通过后，只有 signed32(slot88)>=signed32(slot68) 才调用 e23cf4。e23cf4 又查一次caster，空则false；slot54>0的目标分支检查目标存在、身份等于slot58、world等于slot3C，失败在C8写入之前返回false。位置及区域字段可能在该失败之前已改变，不能把此入口实现成无副作用预检或失败自动回滚。本文只恢复到达上述片段的依赖关系，不重新宣称完整phase0/1已实现。

## 2. KSkill分支还能推进一步，但不能填造42的实际C8

既有 [KSkill vtable记录](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/timing-integer-slot20-portable-20261029/packages/slot20-reconstructed-20261029/evidence/vtable-static.json) 将 virtual20 指向6ab57e、virtual18指向6b1400。

- 若实际技能对象走这一分支，6ab57e先取virtual18(selector,level)，再以 skill+8、类别1、相同selector、base值调用 caster+1928 的 cc214e。不能绕过caster修饰直接读一个静态表值。
- 6b1400按 `skill+0x98+level*0x160+selector*4` 读32位值，selector70对应 `skill+0x1B0+level*0x160`。这里只给读取地址，不证明该单元如何初始化。
- cc214e中，查询结果为空时返回base；非空时使用记录+4的加项及+8的百分比项，包含32位乘加与带符号除100。不能换成无限精度实数运算或默认不存在修饰。

原42.lua整个原字节文件没有 `missle_damage_interval`，其子弹属性段仅列 `skill_missle_num`。这**不证明**selector70为0、-1或任何固定值，也不证明 `missle_damage_interval` 的名字就是selector70。还缺同版本公共默认／等级初始化、属性名→selector映射，以及42实际技能对象进入此分支的生产链。该数值分支保持unknown。

## 3. 实际模板loader：+58有独立请求，空格语义尚未闭合

原归档路径引用把68ed54的 `0x13b0f00` 指向 `\settings\skill\missles.txt`。该函数为每个模板分配0x5C字节，行迭代从2开始；ID读取结果须在1..65535，随后建立ID→模板序号映射。

[68ed54 L363–378](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/reverse/gs-ai/phase2/payload/evidence/68ed54.asm#L363-L378) 是+58的实际调用点：table对象virtual48，第2参数当前行，第3参数key地址 `0x13b0fd7`，第4参数 `0xFFFFFFFF`，第5参数模板+58地址，第6参数1。它与前面+20..+54读取的第4参数0不同。

因此可证的是 **+58输出请求与传入的-1**。尚未取得该key的原始字符串字节，也没有闭合table对象virtual48的实际目标和空字段分支；目前不能把-1提升成“55空字段最终被读取为-1”，也不能仅按字段顺序确认key就是DamageNumLimit。名称对应是待核假设。调用返回值在该位置没有被检查，构造函数6950b0若在读取失败时留下何值也尚未证明。

下一份所需材料已精确缩小：0x13B0FD7的NUL结尾字符串字节；f5a0d4返回对象的vtable及virtual48完整实现；若该实现可能不写输出，补6950b0对+58的初始化。缺这些原字节时，停止空值推断，不用另一版本库的“常见默认行为”代替。

## 4. 候选预算与C8的消费先后

[e25d96](https://github.com/balbalbal-tech/xinWuLin/blob/f3822a949dfec8328640dbb3751289fdf363d492/docs/missile-receiver-history-slice-20261108/source/e25d96.asm) 的到达顺序可以直接约束实现：

- L12–56：先检查技能selector31、两个尺寸字节和caster。若C8>0，先写 `CC=wrap32(globalFrame+C8)`。
- L189–199：局部计数清0，按missile+28查模板，读取 **template+58**。值为0则跳到e26b34，跳过候选遍历。它不是函数开头的无副作用return；此前CC等工作不能删掉或重排。
- L747–779：receiver返回后再读取候选身份、写五槽循环历史；只有预算>0才增加本次调用的局部计数，并在计数>=预算时退出候选遍历。负数只是禁用这一正预算限制，不代表整个过程无限制。
- 五槽查重仅在C8==-1时启用。历史记录在receiver正常返回后写入，不以返回值代表命中或扣血成功；会覆盖旧槽，不是永久幂等账本。不能据此取代NEW技能的operation/ordinal权威结果记录。

例如，已到达预算读取且C8>0、预算0，仍可有CC更新而没有本次候选receiver调用；C8==-1、预算1并不能推出“只成功伤害一次”。这两种边界都不需要猜测55的实际配置值。

## 5. 当前实现差距与最小可接线范围

现有 `MissileInitializationPrefix.cs` 两个片段只接6a4bb7/6a4d55的字段选择，读selectors76..87并写早期字段；并未提供上面的phase0 selector70→C8生产者。`MissileReceiverHistory.cs` 已有明确到达条件下的C8==-1检查与receiver后五槽写入，不能再造同一组件，也不能假定它解决了C8来源。

当前 `WuyingThreeImpactSource.cs` / `WuyingThreeSchedulePolicy.cs` 明确使用NEW的42/188/189三个ordinal及0/300/600毫秒；`WuyingThreeImpactCombatArithmetic.cs` 明确排除原missile55/AOE/原GS时钟换算，并保留单一权威ordinal结果、miss消耗ordinal、取消/死亡/换scope停止待执行项。此次没有新增代码、协议或玩家入口。

建议实施顺序：

1. 保持现有NEW三击的权威记录、目标身份和取消边界。别用五槽历史替换重复包／重放防护，也别用55空字段改变当前玩家伤害数。
2. 若实现原版有限片段，先建立**已到达 e24336**的显式依赖契约：持有的飞弹、有效技能对象、从+38读取的signed等级、本次e23cf4捕获的caster和真实virtual20调用。按原顺序写BC/C0/C4→调用→C8→CC→历史/E4/E8/EC。不得提前缓存selector70结果或跳过已有前序门。未实现后续F0和尾部时必须保持片段边界。
3. 模板预算应作为独立输入传给已到达的candidate应用片段，至少区分0、负、正三类；保持C8/CC更新、候选筛选、receiver、历史、预算计数的先后。正预算计数是receiver调用尾计数，不是成功伤害计数。
4. 先补齐上节的key/getter/构造证据及42等级单元生产者，再决定原55的真实运行参数。参数不明时可准备有限依赖接口或静态用例，不能称为原42玩家技能完成。

静态用例至少覆盖：signed等级0xFF传为-1；virtual20修改后返回值写入C8；C8>0且预算0仍保留CC先行写；预算-1/0/1分支；receiver返回0仍写历史并消耗正预算；第六个历史身份覆盖首槽但不产生持久重放保证。这是待实施验收清单，本批没有运行它们。

## 证据与验证范围

`evidence.json`保存固定提交、文件blob、SHA256、精确行号与摘录。8段完整函数的已有反汇编显示字节重组为8,101字节，与既有函数pins一致；不是重新读取原ELF、FDE复验或执行证明。原表55行和42.lua只做原字节读取／hash核验，没有执行Lua。未运行SDK、Host、Client或游戏。完整原技能参数、候选世界接线及玩家表现仍待验证。
