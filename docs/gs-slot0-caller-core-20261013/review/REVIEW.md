# slot0 caller 独立审查

## 当前结论

**最终 PASS，限声明的正常纯核域。** 生产源码、冻结oracle对实际结果、56个已编译语义变体、6个缺失/空/截断fixture拒绝、canonical恢复、最终二进制身份及旧四核回归均已审查，未发现阻塞项。

审查目标：`../gs-slot0-caller-core-candidate-20261013/overlay/server/GS/Slot0AttributeCaller/Recovered_Slot0AttributeCaller.cs`。

审查者在两套独立 fixtures 冻结后才读取 production，未改 overlay，未占用或调用 SDK。独立源证据及数学规格在 `../gs-slot0-readiness-20261013`。

## 独立完成的工作

1. 从原 ELF 闭合15个完整函数、3,070源字节、65个直接调用点、18项type表和3个GOT重定位。静态逐字节核验，不执行或仿真 GS。
2. 从原始字段构造独立数学参考，保留NPC/player/manager/VIP身份、原始位宽、32位回绕、cache读取先后及容量懒拒绝。spec、generator、contract及证据hash均在读production前冻结。
3. 冻结1093个单次场景，其中1058个正常域、35个单列仪器probe；另有7条链、40步、22次caller。仅保存确定性gzip并校验压缩/未压缩双hash。
4. 审查C# caller、raw port、runner、NEW guard测试；独立重算每个实际调用的state摘要和每条外部read事件轨迹摘要。

## 源码审查发现

当前caller没有发现阻塞性功能偏差。

- 18项顺序为0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17，type及cache偏移正确。
- 普通cache按有符号16位扩展后与完整32位结果比较；仅index0/16/17比较low16。uint/unchecked保留32位回绕；NPC有符号BYTE和会进位的加法没有变成无符号拼接或OR。
- source-first与cache-first位置符合原证。index8/9/10/13保留条件性重读、用第二次结果并且不再次比较；没有提前count5返回或全字段snapshot。
- flags保留13次独立DWORD读取、原顺序、BYTE==1、DWORD!=0、全部输出bit及caller的GOT读取。没有捏造血量百分比。
- owner使用独立的反向NPC映射，两次flag读取、signed边界和manager加载先于leaf负index拒绝都正确；没有替换成checker+0x1a0。
- 两个VIP调用各自读取内部指针两次、门槛index两次，实际使用第二次指针与index。第一次正、第二次0的index仍允许leaf查第0项。不同VIP阶段独立解析NPC，没有替换为输入NPC。
- 每项追加使用未改的Indexed默认表核，边界有明确声明。正常count4能写第5项；容量失败保留成功前缀，拒绝项不写，后项不读。
- nullNPC最先返回，早于NEW shape/count/port guard。非法shape/count/null port、owner/VIP不安全解引用前的新增异常均标为工程保护。owner空指针到index7才拦截，保留此前合法前缀。
- caller不引入scheduler/reset/send/Host。链测试调用现有独立reset核；drain仅是测试driver改count0。

## 实际输出独立复算

`ACTUAL_COMPARISON.json`及`verify_actual.py`已核对：

- 1093个单次场景
- 7条链内额外22次caller
- 合计1115次caller
- 57,587条实际外部raw read事件：address、width、value及read前完整checker构成独立摘要
- 1,133个最终/外部setup完整448B state摘要，以及cache/pending/count摘要
- runner报告15个单列NEW guard测试、348,237条断言

审过的C# runner在每次实际port读取前、每次caller及setup步骤结束后逐字节比较完整448B，再输出compact摘要。独立复算重新计算预期hash并比对，没有将“审查摘要”冒充“审查者再次执行SDK”。参考预期未调用SUT helper。缺读、多读、错地址/宽度/值、顺序、成功前缀或最终state差异均能拒绝。

## 结论边界

这是静态来源到managed纯核的恢复，不是原GS动态样本、源CPU仿真、完整服务器生命周期或客户端/Host集成。1058个正常场景与35个仪器probe分列，后者只显露cache读取依赖，不定义普通并发API。

原helper的table GOT/entry读取属于既有Indexed helper的默认表抽象，不在新caller external port内；动态改写原表未被证明不存在。原GS↔jian2Code翻译、业务生产者语义、任意坏指针、并发失效及非法native count/index仍不在等价结论内。不能将本片宣传为端到端原版广播服务。

## 最终负测试、恢复与回归

56个语义变体均先成功编译，再因行为断言失败被拒绝，未把编译失败当测试有效。包括18项source/cache顺序全部反转、四项省略重读/重比较、flags snapshot、符号宽度、VIP指针/index/NPC身份、容量前缀及reset错误。另两套fixture各missing/empty/truncated共6项全部fail-closed。

已逐份检查变体build/test日志，确认最终源文件恢复；slot0 production源码SHA256为01219426ab0d5d87969dcd5b4de041ae2ae2c0d48e8e6f562449683e9c7b2639。最终恢复运行的1115次caller再通过，assembly SHA与actual报告一致。21个旧依赖文件逐字节与原candidate一致。

旧四核报告全部PASS：Indexed 76,559,389，Scalar 50,094,729，AttributePackets 1,179,894，Reset 17,588,317条断言。5项目构建均0警告/0错误。10份asset文件空sources、package_count=0，hash与实际文件一致。审查者没有重跑SDK，结论来自日志审计与源码/摘要独立校验。

先前提示的相邻旧源证据路径已在打包目录保留；针对overlay副本直接运行static verifier再次PASS。两套规格gzip也已在临时目录独立重生成并确认双hash完全一致。完整machine-readable结论见FINAL_REVIEW_RESULT.json。
