# 周期成本尾部可达闭合与初次第二库存循环

本批复核69ea1c及4a2a40完整FDE5639bytes；后者为signed max返回较大值指针，不是min。脚本原字符串附原字节，未运行脚本或原GS。

## 第五byte恰1：已到达69f338的尾部没有额外callee

此前218节保留未知额外成本，现精确沿原控制流解决该特定域：

- 69f338关联非空时local6C先置0，第五byte1经69f359跳69f425；正值门失败，不读attr11或写资源。
- 69f565关联非空时三个local置0，第五byte1经69f597跳69f69b，成本为0，不读/写attrBD。
- 69f7ba关联非空时local58=0，第五byte1经69f7db跳69f811，不调用关联871A8资源。
- 69f8b3关联非空时local54=0，第五byte1经69f8d4跳69f90a，不调用关联91158资源。
- 69f965的7DF检查经69f97f跳过，两库存循环经69fa41、69fc05跳过；最后69ffeb返回已有localA4结果。关联空则按各门跳过并到同一返回。

所以在明确第五byte1、正常到达69f338且保持原局部值语义的域，可直接接返回累计结果，不必制造额外资源接口。不是全69ea1c：此前非空关联mana及B3/B4转换仍必须实际执行，也不代表技能已生成。对于任意原始byte2等值，xor1/test并非一般bool，不扩大这个证明。

## 第五byte0额外资源概要

69f338：关联非空，5175e6(关联5FD0)真且skill+118+160*level非负则取该字段（条件后重读），否则vslot20(selector1F)。正cost再结合4e6812返回结构signedWORD+E和caster attr36做wrap32百分比，正结果从caster attr11扣除。不足的检查路径返回false，变更路径写0并累计false。

69f565：关联非空时，读caster BD；vslot20(selector24)-caster10E取signed max(0,结果)，再加trunc(wrap32(skill+12C+160*level * 捕获BD)/100)。正值扣BD；足够且变更时后续还以skill+CC+160*level乘成本，lowBYTE传5d769c，再5ce1d8。不能将写BD替代两个后继。

随后关联871A8使用skill+134+160*level，关联91158使用skill+140+160*level。后者不足无论第四byte如何都立即返回false，与先前“清零继续”不同。7DF分支仅第四byte非零检查skill+138+160*level需求；各callee真实资源名称/生产未在本批确定，保留字段和地址而不臆测。

## 第二库存循环35..39/3A..3E

关联非空且第五byte0才到达。读取地址仍skill+98+160*level+index*4；packed非零且signed需求>0才执行。

类别解析与第一循环不同：**signed packed>65535**才取逻辑高16，否则类别3；低16为子ID。负packed因此落类别3，不能通用化为无符号高16。

- 类别B/F：7685b0(关联3A8,1,0,C)取槽→4f3e80对象→74cf86类别匹配；成功以74cfbe的实际子ID覆盖原低16，再766042(this,1,2,category,id,0)查量。空/类别错：检查路径立即false，变更路径累计false，数量仍0。**无论足够或不足，B/F均不调用76a31e消费**，不能套普通物品扣减。
- 类别11：4b1c86调用原`\script\item\guding.lua`的`GetAvailableGuInsectNum`，参数为子ID；返回非零才读取caster1110作为数量，否则0。变更时通过f5680b取得路径key，再4b223a调用`RemoveGuInsectFromBottle`，格式`dd`，参数子ID与数量。脚本未执行、内容及副作用仍缺证。
- 其他类别：766042(this,2,2,category,id,0)查量；不足变更路径若量正消费现存量，足够则消费需求，均76a31e(this,2,2,category,id,amount,0)。检查路径不足直接返回false。

类别11不足变更路径仅现存量>0调用脚本，足够则需求量调用；普通/B/F/11不足均最终累计false。按原循环继续后续字段，不做回滚、不预先合计、不检查消费回调返回。不得把类别B/F判为“查询后已扣除”。

飞弹phase1入口e2494c已有完整体及部分移动证据，本批不重复宣称其完整运行已恢复。
