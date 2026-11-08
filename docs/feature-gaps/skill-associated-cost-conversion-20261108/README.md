# 非空关联门后的caster成本转换与初次库存边界

原69ea1c完整FDE5599bytes与固定ELF逐字节复核；复用212节完整反汇编。这里只解释新增连续段，不声称全部成本或技能已执行。CONSTANTS.json按PT_LOAD读取原8byte浮点常量，不从反汇编猜数值。

## 69f059..69f1db：关联对象是门，属性来自caster

上游HPcost在local84、manaCost在localA0。HPcost非正跳69f27c，不进入HP扣费。HPcost正且先前5ffb94捕获的关联指针非空才读caster当前attrF；必须signed currentMana > manaCost才继续，**相等不转换**。

随后从同一caster+1C0按顺序读取B4、B3；先检查B3>0，再B4>0。不是读取关联对象属性。通过后读取caster1E5。精确计算：

1. double(attr1E5)/(-100.0)+1.0，再转float32；float负时改+0。原常量13c01e8为-100.0，13c01f0为1.0。
2. signed B4转float32，与上述float32相乘，再cvttss2si转signed32。不能改成纯整数百分比；超范围转换语义也须明确，不能悄悄饱和。
3. numerator=wrap32(HPcost*scaledB4)，denominator=wrap32(B3*10)。signed32 idiv得到transfer。B3正不保证wrap后分母有效；原没有额外零/商溢出guard。托管有限域可明确拒绝除零/INT_MIN÷-1，不能伪称原码自动处理。
4. signed比较transfer和wrap32(currentMana-manaCost)，前者较大才改成后者。
5. manaCost=wrap32(manaCost+transfer)；HPcost=wrap32(HPcost-truncSigned(wrap32(transfer*B3)/10))。

读取顺序和32位回绕均影响结果；不要将三步合并成64位“更精确”算式。原在转换后不重新检查HPcost>0，而直接到69f1db当前HP读取/比较及扣费。负转换结果不应被擅自归零。

## 后续扣费不是原子事务

69f1db先caster HP，再69f27c在关联非空及manaCost>0时caster mana。第四byte非零表示检查路径，不足即时返回0；第四byte0不足仍分别把HP写1或mana写0，并设置累计结果false继续。正常变更使用mode1的wrap负cost。最终返回false不能撤销此前已发生写入。

非空关联后69f338还有额外资源规则，故不能将HP/mana段当完整周期消耗。第五byte1确实跳过两个库存循环，但不代表它跳过此前全部额外成本。

## 初次库存第一循环的真实边界

到69fa27，关联空跳最终返回；第五byte1跳过库存。第五byte0时依次读取五对等级字段索引2B..2F与30..34，地址为skill+0x98+level*0x160+index*4。packed!=0且signed数量>0才处理；packed逻辑右移16与低16拆分，不按signed高WORD。

对关联对象+3A8调用766042(this,2,1,high16,low16,0)查询。数量不足：第四byte非零立即返回0；变更路径若现有数量>0调用76a31e(this,2,1,high16,low16,current,0)，然后累计结果false并继续下一对。数量足够仅变更路径调用同callee消费requested。调用返回不检查；不存在预先全库存检查、统一提交或失败回滚。

第二循环35..39/3A..3E有独立处理，未在本批完整解释；766042/76a31e具体存储语义仍须恢复，不能凭调用签名宣称真实背包消费成功。飞弹phase1完整运动也不在本批重复恢复。
