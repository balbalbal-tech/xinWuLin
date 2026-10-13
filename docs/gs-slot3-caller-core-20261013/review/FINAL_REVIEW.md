# GS slot3完整caller隔离核：独立终审PASS

## 结论与范围

**完整8项slot3 caller可作为隔离纯核接纳。未发现阻塞性源语义缺口。** Host、NEW32/36、真实NPC业务生产端、scheduler/network接线仍未接/冻结，不将本次纯核通过描述为原GS运行或客户端联通。

本审阅者先在完全未读production时冻结原ELF完整caller、全部依赖读取边界、helper、source oracle和fixtures；冻结完成后才读取production/test代码。审阅过程中未占SDK，未执行或指令仿真原GS，未改production。SDK编译与运行由实施方独占完成，本审阅独立检查代码、日志、实际结果与hash。

## 源契约与恢复实现

原caller0x5302f8完整743B，8项来源按原顺序和位宽恢复：direct32+1814、direct16+1818、direct32+181c、direct16+1820、direct16+1822、attr32[2a]/[30]/[90]。所有cache16，word来源三个stage按raw16比较，其余五项sx16(cache)比完整raw32；第二word值sx16传helper，其他raw32原样传入。

独立源码检查确认：cache先读；dirty来源再次读取，不重比较；无容量提前返回；helper0止步而保留此前成功；尾项两种helper结果均退出；void caller；flag外层/内层独立读；global/pool读取先于negative-index检查；index0有效；owner结果未作gate、未读owner字段。原样helper53284a被调用8处，未用泛化批量append替换。

NEW guard限定为明确标注的工程边界：exact cache/pair长度、count0..5、三组存储不重叠、只有真正进入owner链才要求port存在；nullNPC先于所有guard返回。未冒充原始坏指针/负count/并发行为。

## 独立冻结身份

- 原ELF SHA256：ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
- source oracle manifest SHA256：44f3ef3f78908f03000be38e7933f967d89180f9d47091e15a95bff4058c7532
- 最终caller SHA256：c7eeb54ac800582bf73860ee12d014774403faa318473fd84430249bcb7c45ab
- 最终test SHA256：4f8b7a715f9a06dedfc14b4c4e84303afda2bce571dec52b1f0b57861fe58cef
- actual结果 SHA256：0e41024c2914efbf562603159a90441f3149aadc2b81eafeb53d8d25ab647029

原样11个dependency文件已按实际字节与上游身份双向检查。最终overlay与已还原verification-tree的caller/test字节一致。独立源freeze的所有清单项保持原hash。

## 验证结果

1. 静态源核验PASS：6完整函数/1292B（含2NOP）、16direct calls、13项switch、2重定位、16reset stores、constructor slot3关联。
2. source oracle自检PASS：1713个single、74个linked双次case。包含256 dirty子集×6个count、owner读取分支、两次read变化、cache-before-source注入和窄cache持续发送。65个width goldens及WORD65536域代数核验独立于production。
3. 独立actual回读PASS：1713+148=1861次执行的真实NEW raw-read port事件、每事件state hash、最终cache/pairs/count及consumed逐项等于冻结期望。linked运行保留同一actual State，仅由harness外部清count；未从第二fixture重载cache/pairs。
4. 实施方完整正向：19 NEW guards、11 compiled-managed-IL静态检查、196608个真实WORD穷举case（3字段×65536，每case前后两次访问），共3,959,251断言；原样scalar helper和AttributePackets回归PASS。穷举为实际production纯核运行，与source oracle单独的65536代数自检不同。
5. 23个已成功编译的变异全部拒绝：22个运行时fixture/guard变异、1个WORD第二次value零扩展的static-IL变异。另missing2/empty2 fixture fail-closed。负测后还原、重新编译、最终完整正向PASS，actual报告也由还原后末轮写入。
6. 本审阅另对临时证据副本执行7项tamper negatives：ASM byte、direct source width、cache width、switch项、缺owner ASM、缺reset references、错persistence golden全部拒绝。原source与oracle未变。

## 观测可信度边界

Port名属于NEW人为选择的raw-read边界，不是原GS native callbacks。actual recorder只从真实port调用写事件，没有把cache读取、比较、helper调用/写入或stop label拼成假的内部运行轨迹。状态快照来自actual cache/pairs/count与不变初态模板；与完整448B期望比较在测试内发生，报告按实际state hash压缩。

原样helper不暴露raw32实参观察器。第二WORD的sx16与zeroextend产生相同low16 bytes，普通fixture无法区分；测试明确通过独立反射解码的managed IL检查第二call后的conv.i2，并由编译变异验证其有效性。这是静态证据，不宣称helper实参已回调实测。helper内部逐store时序仍归源静态契约与原样helper独立核验，不从final bytes凭空推断。

## 已发现并关闭的问题

首轮测试harness对linked between_calls误读checker_offset_hex/preserve_all_other_bytes，冻结格式实际为offset_hex和值0。1713 single已通过后在linked检查处失败。实施方修正harness，保持freeze内容不变，使用同一actual State及第二input初态断言证明count-only drain，完整重跑已过。该错误未涉及production算法；原失败日志保留。

审阅第一次actual检查恰逢verification-tree负变异运行，发现其与overlay不一致后暂不签最终PASS；确认负测还原及最终重跑后，重新核验所有source/test/dependency/actual身份才出具本终审。

## 文件

- FINAL_ACTUAL_RESULT.json：独立actual/hash/dependency复核结果
- verify_actual_results.py：只读复算；可显式传--source冻结源目录、--candidate候选目录、--actual真实结果JSON
- STATIC_ARTIFACT_NEGATIVES.json：7项证据tamper测试结果
- check_static_artifact_negatives.py：仅临时副本的源证据负测

本审阅结论为隔离纯核PASS；正式交付、Git/Library发布、Host绑定和真实端到端网络验证均不属于本轮审阅完成事项。
