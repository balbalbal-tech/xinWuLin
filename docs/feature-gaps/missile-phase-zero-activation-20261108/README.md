# 飞弹phase0到phase1：原始门与非事务副作用

本批仅静态复核原ELF三完整FDE共3597字节，引用既有phase2反汇编，不复制大文件。SOURCE_PINS记录精确范围、字节及来源。未执行GS，未实现Host或改变冻结入口。

## e23b3e：等待与强制退役均不是激活

1. 以slot4C查询4bb42e，空则e275c4(this,1,0)并返回。
2. slot64为负时依次检查模板20（两次lookup，2/3跳过限制）、caster15C（4/E跳过）。其余必须4d4906(caster,7)非零且5d74f8非空，并再次5d74f8取当前技能selector0；该值等于本飞弹skill.selector13反而进入强制退役。不可把该比较反向解释为匹配准入，也不能缓存两次查询。
3. 保留门通过后，以signed32比较slot88与slot68。前者较小直接返回，**本函数不递增88**。达到门才调用e23cf4；false调用e275c4(1,0)，true调用e24486。共同update尾递增不应移进此函数。

## e23cf4不是只读布尔检查

完整体已核验，但本批不声称全部路径完成解释。明确的关键顺序：再次lookup caster，空返回false；技能selector1D==3时按slot64是否正，选择另一飞弹位置或caster位置，对slot40/44累加位置差。接着6d9ade直接写slot90/94/98/9C/A0。随后slot54正值分支才查目标，要求非空、GUID匹配slot58、world匹配slot3C；失败返回false。

因此返回false也可能已经改变位置及区域坐标字段，不能预检失败后自动回滚、也不能把此函数替换为无副作用的许可接口。其后方向/速度/技能虚字段等完整指令仍在已固定原体中，需逐段恢复，不能用默认0补齐。

## e24486：真实phase1写入在最后

- 先再次按slot4C lookup；空直接返回，不写8C。
- 模板20不是4，或735d6c(slot5C)为true，直接到e2492f写8C=1。
- 只有模板20==4且上述callee为false，才进入关联NPC创建路径：模板名取32bytes并强制最后byte0，4b306a查询模板，4cb242(...,world,slot40,slot44,kindE)。返回空则e275c4(1,0)并退出，**不继续写1**。
- 创建非空后还遍历skill通道0记录、调用属性写入；不是仅写phase。后段将wrap32(global frame+slot08-slot88)写新NPC1840，caster身份写1348/1344并复制至E8/EC；技能selector0写134C、signedBYTE38写1350、slot2C写1354。随后6005ae(newNPC,signedBYTE48)，新NPC index/GUID写回slot5C/60，64acea通知，最后才写8C=1。
- 这些调用可能有额外业务副作用，本批不将4cb242/属性循环/通知假定为成功空操作，也不称完整关联NPC创建已恢复。仅一般不需创建的分支可在明确依赖观测下恢复短路径。

## 与创建和worldupdate衔接

e23b26写8C=0后，不能立即宣称phase1；既有e236ae单次分发到本phase0函数，改变phase不会在同一分发点重新执行phase1。此前6954a6已经登记region/活动索引，与本阶段写入分离。phase2的e27224及phase3的e275c4已另有证据，不在本批重复宣布为新发现。

state7剩余成本的关联对象B3/B4转换、初次施法库存消耗尚未在本批恢复；技能路线当前无关联对象的有限扣费域不能扩展为所有NPC。
