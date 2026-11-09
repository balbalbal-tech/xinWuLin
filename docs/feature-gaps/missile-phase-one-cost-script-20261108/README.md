# phase1首尾真实规则及蛊虫成本原脚本

e2494c完整1902bytes已对原ELF/FDE核验；中段移动曾有独立证据，本批聚焦未恢复的首尾门。guding.original.lua为固定gs提交原GBK字节，7818bytes及Git blob已核验，不执行脚本。

## phase1首部：过期可能先触发效果再退役

slot90负数→e275c4(force1,0)立即返回。
取模板20到局部kind。若signed slot88>=slot08，或slot0C<=0且kind不是1/2，进入结束分支：**重新查模板**，其50非零先e27224(this,0)，然后不管该调用内部怎样改变对象，再e275c4(this,0,0)，退出。不是phase2和phase3二选一，也不是写phase2后等待下一帧；实际callee后继不可省略。

未结束时skill虚槽10 selector20非零且selector9等于0才检查caster坐标锁。按slot4C重查caster空，或5ffc8a返回坐标不等slot74/78，均e275c4(force0,0)退出。其余继续。不能一概认为飞弹离手后不受caster移动影响。

slot14原始byte非零时：slot0C=wrap32(slot0C+signextendBYTE14)，负则置0；随后重新读取BYTE14和BYTE15，以byte回绕相减写回14。不能把14作为unsigned加速度，也不能提前用更新后的0C重跑本帧期限门。

## phase1尾部：实际技能后继与两套节拍

只有中段控制流真正到e24ef9才能进入这里；不是任何移动返回都执行。

依次调用skill虚槽18 selector49(level)，正才selector4A(level)，正才检查slot88>0。随后**捕获88，再次调用selector4A**，用第二返回作signed idiv除数；余数0才6a3260(skill,0,signedBYTE38,this)。第二返回可变，不能缓存第一次正值；原无第二次非零保护，托管安全域需明确拒绝无效除法。

再用首部捕获kind检查==4，slot1C>0且signed slot88%slot1C==0才进入另一触发。此门没有88>0限制，0或负整倍数也可通过。slot20逻辑高16为skillID、低16为level，6c0140(manager,id,level,0,-1)非空才取5d7ab4位置，以**slot5C**为施法source参数调用6a2804(skill,slot5C,level,x,y,0)，不是slot4C或飞弹index。返回被忽略。

前一个6a3260可有副作用，后一个kind使用旧捕获值，但1C/88/20/5C是后续现场读取。不能把两套节拍合并成固定定时器或成功发射计数。6a3260内部与中段全部运动效果依赖仍未恢复，完整phase1不能据此声称已运行。

## 类别11蛊虫：原脚本把任务计数和背包组合

原guding.lua第57..61行定义物品类别(2,17)，任务基数2201；GetAvailableGuInsectNum第270..273行直接返回GetItemCount(2,17,nID)+GetTask(2201+nID-1)。脚本返回如何写入原caster1110仍属引擎桥接依赖，不能直接假设与普通查询同契约。

RemoveGuInsectFromBottle第246..268行：

1. 读任务计数。若任务计数>=需求，先SetTask(旧-需求)，再SyncGuInsectNumInGuDing(id,新值)，返回1，不查询背包。
2. 否则读背包数量，总和足够才DelItem(2,17,id,需求-任务计数)。只有返回**恰1**才SetTask(0)、Sync(...,0)、返回1；否则返回0。
3. 总量不足直接0，不先清空任务计数或背包。无本函数内ID/负数校验，不能将其他Add函数的范围检查移植成原Remove行为。

这与原69ea1c外层“需求不足时传现存量消费”的策略是两层逻辑：脚本自身不足直接失败，外层仍可能要求消耗现存量，且不检查删除脚本返回。同步API及真实Store/背包callee尚未恢复，不声称玩家库存已正确消耗。
