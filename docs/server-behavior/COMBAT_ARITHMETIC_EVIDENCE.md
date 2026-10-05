# 普通攻击：已复核算术证据与未闭合的最终损血

日期：2026-10-05。性质：**静态证据备份，不是新增战斗实现或战斗验收**。原GS未运行，server/client/default入口无代码变化。下一产品目标仍为同一个“真实角色→合法目标→HP/死亡→场景反馈”闭环，见[计划](COMBAT_VERTICAL_SLICE_PLAN.md)。不以更多参数CLI代替可玩业务。

## 来源与复核范围

固定来源为`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c`。[来源清单](combat-evidence/source-manifest.json)记录7份原脚本/配置的路径、Git blob、字节数、SHA256。连接器文本视图经GBK编码还原后逐份通过原Git blob核验；这不是把UTF-8显示文本当原字节。原文件仍可通过清单的固定commit链接读取，不在本片重复上传约490KB资源。

静态输入ELF为26,589,960字节，SHA256 `ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`，与既有静态输入一致。[有限字节证据](combat-evidence/binary-evidence.json)记录半开VA区间、文件偏移、SHA256和原字节。普通指令地址采用地址限定名；objdump显示的“最近导出符号+偏移”不是真实函数名。下面仅在精确动态导出或虚表已有证据时使用原名。

独立只读复核覆盖：因素值/概率算术、M分支、已有属性取样、非双方flag0x200命中分支、配置加载、概率工具与UseAR字段链。它未复核完整普通组0、状态/暴击/抗性组合、最终HP和死亡链，也没有运行测试原GS。[验算记录](combat-evidence/static-validation.json)是另外执行的文档算术模型及来源/字节核验，不将独立复核与运行次数混为一谈。

## 普通配置与脚本绑定

- `settings/skill/skills.txt`共2895数据行，ID1–12绑定`script/skill/普通攻击/普通攻击.lua`；ID701–710绑定`npc普通攻击.lua`。前者MaxLevel=1，后者MaxLevel=20。文件存在和绑定不是角色获得技能或真实NPC出生证明。
- 普通脚本只有`damage_life`的X点列`{1,100}→{2,100}`；NPC普通脚本为`{1,50}→{20,1000}`，因此合法样例等级1/10/20得到系数50/500/1000，**不是最终掉血数**。
- `skillfunctions.lua`第95–185行定义Line/Conic/Link，第187–240行定义GetSkillLevelData。每项曲线先`floor`；缺省15因素为伤害A/B/C/D/E/F/M/X/Y/Z、概率A/B/C/D/X，其中仅概率D、X默认100，其余0。缺索引返回-1。Link可外推且给点表补默认函数，不能将其外推能力当越级技能权限。
- ID1原值：DamageType0、TargetType2、WeaponLimit32768、UseAR1、UseRange96、BurstTime17、MissleWaitTime6、MissleID74、CastInCity0；ID3原范围112、MissleID71。尚不把时间6/17猜成毫秒，不把显示距离当合法攻击半径。
- `skill_adjust.txt`提供调整配置；`magic_attenuation.txt`是睡眠等状态衰减配置，不是普通攻击防御公式。

## UseAR及普通分组入口

1. 配置加载器`0x6a59b6–0x6a6200`中，键`UseAR`（字符串VA`0x13b41b9`）的目的地址是skill+0x40，默认1；`DamageType`（`0x13b4183`）目的地址是skill+0x28。
2. 精确动态导出的`vtable for KSkill`为`0x1c228a0`。对象虚表函数区起点`0x1c228b0`，slot+0x10对应`0x1c228c0`的8字节`e4136b0000000000`，即`0x6b13e4`。该getter完整27字节返回`[this+8+4*index]`。所以index14读+0x40，index8读+0x28。
3. impact路径`0x5b5083–0x5b50b7`确实经slot+0x10读取index14；需要检查命中时，在`0x5b50d8`调用`0x5cfbe0`，再在`0x5b50e5`调用概率比较`0x4d4a00`。前面的强制/忽略命中条件、完整技能资格尚未闭合，不能说“UseAR1总是这一条路径”。
4. 普通dispatch`0x5b5dfc–0x5b6276`读取DamageType/index8并在`0x5b5fc8`传mode0给攻击输入函数`0x5c372a`。group0进入`0x5c5d52`，group1进入`0x5c4904`，group2进入`0x5c4008`。
5. 普通魔法名表每项32字节，`common_probability`在`0x13b5c60`，`damage_life`在`0x13b5da0`，索引10。组0跳表`0x13879a4`将10导向`0x5c6b1d`。这条链后续还有状态、额外概率、修饰和HP后处理，当前不宣称已闭合。

## 1. 已有攻击属性取样，未恢复属性初始来源

`0x5c372a–0x5c3a54`读的是actor已经持有的属性，**不解析NPC模板**。DamageType0读min/max槽0x1e/0x1f；type1读0x20/0x21；type2直接设min=0、max=1，不读取属性槽。

先以signed int32求max+min；结果≤0时两个输出都写0。其它路径的第一输出：

- mode0：min=max时直接用min；不等时先求`min + rand() % (max-min)`。之后，属性0xb6非零，或概率比较属性0xdb通过，则覆盖为max；否则若属性0xd8的概率比较通过，覆盖为向零取整的中点
- mode1=min；mode2=max；mode3=向零取整的`(min+max)/2`

所以`[min,max)`仅在mode0、max>min、max+min正且无有符号溢出、且没有后续覆盖时成立。libc rand原始draw显式给定；不拿Python/.NET随机流当GS原随机流。第二输出的完整武器来源、min/max初值/成长/装备派生仍Unknown。测试向量只指定外部已知min/max及分支条件，不会绕回暂停的column16解析。

## 2. 有限因素值计算与M

`0x5b5670–0x5b5dfc`的72字节行布局：概率A/B/C/D/X在+00/+04/+08/+0c/+10；伤害A/B/C/D/E/F/M/X/Y/Z在+14/+18/+1c/+20/+24/+28/+2c/+30/+34/+38；magic index在+3c；结果概率+40；结果值+44。

以下记T为向零取整；a为传入攻击值，w为传入武器项，L为技能等级，sA…sE分别取属性槽0x12、0x15、0x13、0x14、0x16。此处限定普通非owner代理分支：

```
S = T(A*sA/100) + T(B*sB/100) + T(C*sC/100)
  + T(D*sD/100) + T(E*sE/100)
raw = T( T(X*a/100) + (1 + double(Y)*double(L)/100)*S
       + T(F*w/100) + Z )
```

整乘/整加实际是32位，S的每项先截断，不能先把所有分数相加再一次floor。Y/L相乘在double域进行。最后`cvttsd2si`向零截断，不等于负数floor。它计算的是中间因素值，并非最终损血。

随后对raw调用调整助手`0xcc214e–0xcc21ce`。查找无记录时保持原值；有记录时为`pointAdd + T((100+percent)*value/100)`。查找表建立/完整激活规则未闭合，不因为拥有skill_adjust配置就默认某条调整不存在。

**原始M≤0时跳过cap**；M>0时先对M执行同样的调整，再与已调整raw取signed min（`0x5d816b–0x5d8194`）。所有M示例均显式假设调整查找缺失或恒等。不能把M=0解释成最终伤害强制为0。

## 3. 概率公式不能照抄Lua注释

普通非type13代理分支，令E为已形成的有效等级差：

```
rawP = T(( T(PA*a/100) + PB*E + T(PC*L/100) )*PD/100) + PX
P = max(rawP, 0)
```

关键是PA乘**同一外部攻击输入a**，不是row+44的computed damage；PB*E**没有再除100**。已证指令区间`0x5b5bf6–0x5b5cc4`。普通脚本默认PA/PB/PC=0、PD/PX=100，会掩盖这两项差异。

非代理等级差先由signed16 actor等级减目标等级；若为负，加容忍值后只有跨正数才改为0。type13后续owner等级修正是另一分支，未包含在这些向量中。`0x5b5da2–0x5b5de0`是所有行共有的尾部，负概率改为0；不存在对应的100上限。不能把P一律夹到0…100，或把普通默认公式外推为全部技能。

## 4. 非双方flag0x200的命中率

wrapper`0x5cfbe0–0x5cfc74`：空指针返回50；双方均通过`0x4b9eee`（读npc+0x138的bit0x200）时走另一函数`0x5cfd98`；否则走本次完整复核的`0x5d00dc–0x5d041c`。本片不将bit语义或另一分支自动概括为全PvP/PvE规则。

取第一actor槽0x1d9为H，第二actor槽0x1d8为D；第二槽0x1d1为reduce，第一槽0x1d3为bonus。F32表示float32舍入，本片算术向量假设默认IEEE nearest-even浮点环境；未观察原进程MXCSR初值。

```
Df = max(F32(D), 1.0f)
denominator = F32(F32(A) * Df)
q = T(double(F32(H))*100.0 / double(denominator))
hit = min(max(q*B - reduce + bonus, minRate), maxRate)
```

原中间还先做100减法再减回，以上简式限定无溢出域。不能改成全double计算、floor，或先乘B后取整。配置加载`0xd286ca–0xd28e44`的index10/11/12/13绑定`GlovalVariable`原拼写下的gblvarNpcDogeParaA/B、MinHitRateNpc、MaxHitRateNpc；此源文件为10、10、5、95。加载允许范围分别1…10000、1…10000、0…100、0…100；异常配置处理不属于当前有效输入向量。

例：H59/D100结果50；H-1/D3且bonus40结果10；H16777217/D167772170结果5，全double误算会得到10。命中检查仍只是完整攻击的一道门槛。

## 5. 概率draw消费

工具`0x4d4a00–0x4d4a20`先调用`0xf628c6(100)`，再返回`draw < P`。**即使P≤0或P≥100也会消费一次draw**，不可优化成提前返回而改变后续概率顺序。

`0xf628c6–0xf62903`对非零模数更新全局uint32状态：`seed = (seed*3877 + 29573) mod 2^32`，返回seed模n；n=0返回0且不推进。种子0的首draw73，P73失败、P74成功。此utility与取攻击用的libc rand不同。原seed初始化、多个系统之间消费顺序仍Unknown；这里只证明这一小段，不能承诺整场战斗随机序列一致。

## 有效域与当前禁止的推论

本片向量限定所有相关int32乘积/加减、除数和浮点→int32转换均有效，不将溢出、NaN、Infinity或out-of-range cvtt返回值纳入高层公式。原字节确实会发生32位截断；未来自有host若拒绝越界，须标NEW准入，不称原规则。本片仅LCG明确采用uint32模2^32。

特别是精确导出的`KSpecialAttribute::DamageLife(int,KNpc*,int)`在`0x729988`，属于特殊属性回调表的id0x273。它**不是**上述普通group0/index10入口。其防御百分比、封顶、最小值不能移植来冒充普通攻击最终结算；`DamageLifeDirectly`同样不能代替普通HP链。

以下均保持Unknown/未验收：普通组0全部必要修饰→防御/抗性→最终损血顺序；HP下限、免死/复活、死亡一次与归属/掉落；普通目标合法性、武器/技能获得、施法时序；实际怪物模板初值与出生；与现有Godot视觉实体的合法目标绑定。无always-hit、无flat-defense、无“HP归零就发任务奖励”的假闭环。

下一只读范围是普通group0/index10、明确无特殊态的有限必要路径及最终HP/死亡门槛；必须逐个证明排除条件，不能把未识别属性全部默认0。闭合并独立验证后才实施自有服务器战斗。暂停NPC column16和旧Lua分支不参与；不执行原GS、不恢复旧VM、不让worlddb成为规则权威。

## 复现本片验证

在已有、相同hash的静态输入和7份原字节文件上运行：

```bash
python3 docs/server-behavior/combat-evidence/verify_static_evidence.py \
  --elf /path/to/SO2GameSvrD.unpacked.elf \
  --source-root /path/to/verified-gs-source
```

该脚本仅读取文件、核对hash/有限字节和执行文档算术模型；不载入ELF、不调用原代码、不启动服务器。输出的`nativeGsExecution:false`及`ordinaryHpClosure:false`是范围说明，而非可以跳过的验收门槛。独立期望常量见[向量](combat-evidence/static-vectors.json)。不传原文件只能得到模型自检，不算本片完整来源验证。
