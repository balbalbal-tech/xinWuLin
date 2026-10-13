# 冻结后 AOI34 candidate 独立源码审查

审查时间：2026-10-13，oracle先于production读取冻结。独立审查者未修改candidate，未启动SDK或执行原GS。

## 当前结果

- 12个冻结输入的完整raw事件比较PASS：3552个事件、131次Send；包括每条read的宽度、地址、返回值、顺序以及sender/link/length/packet bytes。
- production源 SHA256 `04f9ede592b11867239b5ec2553911e5946304f9022e1ae2f248dbfa3a60de54` 已逐段读对原source。
- harness `Program.cs` SHA256 `01b1e93f97e53369291882b9f0e0b74d71f69fa9f38defc4e81b1c71eb2ea2a8` 已读，实际执行candidate类，输入不含expected。
- focused `NewGuardTests.cs` SHA256 `1e0145829d19017c76c14c27b15b2776271c23be7d6e2b8b0f64886d03f2ee94` 已读；实现方19组本地日志PASS。本审查没有再次抢占SDK运行它们。
- mutant挑战已由实现方完成，10个均成功编译后发生预期行为失败；独立检查脚本及记录，未将编译/工具失败计为kill。最终baseline恢复PE、source及actual哈希已独立复核，见FINAL_REVIEW_RESULT.json。

## 源码审查要点

1. KNpc专用入口在原始source vptr和vptr+0x10读取后核验0x5d74e8，不执行native pointer、不声称通用player/sourceObject路径恢复。
2. nullable byte[]入口分别保留source-null和packet-null；Span空视图属于NEW拒绝。初始opcode0x34检查也是显式NEW域门，不是伪装为原早退。
3. world/region按signed32解释，保存一次；subworld-array和neighbor两次读取按原指令次序。没有按budget提前退出外层、没有dedup或零邻region拒绝。
4. 两条哨兵链真实Next四次/三次/一次读取按原短路；每body后扣budget再Next；始终取得第二链head。
5. player→NPC pool读取先于link资格门，负link不读flag4，source identity例外正确。NPC pool可返回null且正常门通过时不解引用它，符合默认null modifier域；无效player/secondary pool不会被自动skip。
6. 每eligible player直接从同一Span重读opcode，再读global-function identity及slot34首QWORD；owner变化和非null method都在原sender捕获之前NEW拒绝，保留prefix，无回滚。
7. 每sender重新读+130b20，捕获后重读link；第二链不做modifier和self例外。sender返回值忽略。length原样转交，不读packet header重算。
8. packet没有复制/重建/延迟队列；隐式Span→ReadOnlySpan保留backing。每次Send时harness用Unsafe.AreSame/MemoryMarshal实际比较原byte[]首元素引用，再标记packetIdentity；不是仅将固定字符串当证明。
9. `IRecovered_CheckerRawMemory`复用既有InplaceAttributeCallers owner，sender接口来自CheckerRouting。candidate没有复制接口同名定义，也没有把partial/harness塞入production类。
10. NEW checked opaque-address算术、constructor-owner声明与未知target拒绝均有文档；原native可能接受/崩溃的越界/溢出/任意modifier不纳入已恢复域。

## 独立测试强度与保留范围

原source次序决定oracle预期；candidate executable只读取INPUTS，以actual读取事件产生输出。独立Python比较器在外部加载EXPECTED，不能由生产函数提前知道预期结果。focused tests使用原始byte arena及真实pool/list字段，而非已过滤recipient数组。

19组中有受控read/sender变动探针，标明只验证提交/读取时点，不是并发或重入授权。真实routing builder→AOI adapter→raw fanout的focused组合调用已存在；这不等于完整十slot checker集成或Host/socket互通。

标准csproj/MSBuild入口没有在本轮验证；已存在结果来自锁定SDK、离线Roslyn及固定net8 reference assemblies。不能把explicit-build PASS写成项目标准构建全PASS。
