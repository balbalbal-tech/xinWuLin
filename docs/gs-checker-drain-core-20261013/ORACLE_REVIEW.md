# CheckerDrain 候选独立复核

## 结论

**PASS，限隔离 Checker 调度 / 属性 drain 编排核。** 未发现阻止该候选继续整理的生产缺陷。此结论不涵盖真实 owner/getter/各 slot caller、关系求值、0x34编码/发送、socket flush、GS↔jian2Code翻译或Host/Godot集成；不得称为已完成网络属性同步。

复核对象：`gs-checker-drain-core-candidate-20261013/overlay/`。生产文件 `server/GS/CheckerDrain/Recovered_CheckerDrain.cs` SHA256：`fcb4513952d389e665f10a46ab70f8cea3e5b4a0fad53050502ef170605196b8`。

本复核者先从原ELF/asm独立生成并冻结oracle，再读取候选生产C#；未运行SDK，未执行或仿真原GS，未更改候选生产或测试代码。测试通过状态依据实际最终日志及被测试文件与交付overlay的逐文件一致性复核。

## 源码约束核对

- 负link先于NPC解析；NPC空早退先于slot索引。早退保留整个checker，包括预置pending、cache及损坏但未访问的slot。
- 执行旧slot一次，正常返回后重新读取slot，先写slot+1，结果>9才写0；drain看到已经提交的新slot。
- count按signed BYTE解释：1..5调用0x34边界，>5诊断，<=0不调用两者；builder正常返回后再次读count再作诊断。
- route由推进后slot==1决定；9→0仍Self。相同resolved NPC引用传给slot和drain。activePairs借用原存储活动前缀，保持原次序，没有快照复制/排序/新队列。
- 所有要求的边界正常返回后才写count=0；scheduler本身只写+a0 slot和+1bc count，不擦pair或cache，不判断发送结果，也无ACK、重试、计时、rollback或socket flush。
- slot7直接0x88保留为执行slot过程中的显式外部行为，发生在推进前；slot8空体也执行一个边界并推进。未将未知真实slot替换成生产no-op。
- 正常域明确是绑定有效owner、slots0..9/count0..5、同步串行调用与忠实外部适配。方法表、真实owner/pool、getter和sender均未伪造。

## NEW 保护和异常边界

exact448 B视图、非空delegate、入口及slot返回后的slot范围检查均清楚标为NEW保护。入口slot保护放在原link/NPC早退之后；slot执行已写入状态不因后续保护失败而回滚。

C#无catch/finally清空。注入的link/NPC/slot/builder/logger异常不造成额外推进、清count或回滚；这一点是NEW托管边界政策，不是原C++异常/fault/非返回行为已恢复的证据。异常场景独立计数，未混入232个源正常返回控制流oracle。

## 独立 oracle 与测试桥

冻结oracle manifest SHA256：`ffb8708da0bff4c93873b422b61d226d13c5da9cca59821a12fe8278eb6bfd95`。

候选复制fixture逐字节等于冻结版：

- `scenarios.json`：232场景；SHA256 `0427a8c6a61e41abb711c7a7d278cb22927350196077ffedcf6a3764e6fa3f29`
- `new_exception_boundary_cases.json`：10场景；SHA256 `56e8d36f38793dbf88ac5771a610e3bb9b2526972460f614337a1ea7f6c0c5c7`

OracleBridge在实际delegate入口和返回前核对真实buffer、slot/count、同一NPC、route、pair前缀；Advance/Clear/Return这些内部标签没有拼接成虚构actual trace。最终核对整个448 B SHA256，包含未活动pair尾部和对齐间隙。独立fixture内的slot写入和direct0x88是明确的测试注入，不宣称为真实getter/caller恢复。

复核中发现的可选partial测试风险已修复：入口及实现均为`private static partial void`，csproj强制编译OracleBridge，缺实现会编译失败；两份fixture由File.ReadAllBytes强制读取，缺文件不会静默略过；232/10分别断言并出现在最终JSON。生产代码不为测试加入事件钩子或返回成功bool。

## 最终实际验证记录

`logs/build-and-test-04.log`：2026-10-13 16:43:22Z开始，16:43:30Z结束；`build --no-restore`，0 warnings、0 errors。

实际测试：**697 cases / 11106 assertions，oracleCases=232、newPolicyCases=10，PASS。** 除独立oracle外还覆盖全部256个raw count、边界读取次序、cache/pair/间隙保持、借用activePairs窗口、capacity失败后重访，以及明确test-only的既有indexed helper组合。

production和tests的交付overlay与实际构建的verification-tree逐文件一致。审计的三个assets sources均空且无package依赖；本复核未触发restore或SDK。早期build02的单下划线lambda变量导致测试编译失败已修复，不能将其称为通过；本结论使用修复后build04结果。

仍未做原GS执行差分、真实owner/getter接线、抓包互通或网络送达验证。该候选只证明源约束范围内的隔离调度/状态次序，不能据此开放生产Host路径。
