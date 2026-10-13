# GS Checker 调度与属性 drain 独立核

## 结论与交付范围

已实现原 `0x52f74e..0x52f963` 的独立同步编排与数据状态子集：入口资格、一次旧槽调用、槽后重读与推进、0x34 活动前缀边界、正常返回后的 count 逻辑清零。**这不是完整 GS checker/caller、owner/NPC 身份、S2C builder、网络发送或 GS↔jian2Code 接线恢复。** 仅新增 `server/GS/CheckerDrain`；不修改已有 GS 核、生产 Host、NEW32/36、战斗或 UI。

最终验证：SDK 8.0.425，0 警告、0 错误；697 个测试场景、11106 次断言。包含独立于实现产生并冻结的 232 个源控制流 oracle 场景，以及单列的 10 个 NEW 异常/防护场景。源 ELF 从未加载、执行或模拟。原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

## 1. 最小同步接口

`Recovered_CheckerDrain<TNpc>.Recovered_RunOnce(Span<byte> checker)` 使用调用方持有的 **448 B / 0x1c0** 小端字节视图。大小及字段偏移兼容已恢复 reset/indexed 核，但生产项目没有引用它们，也不复制它们的实现。

必须显式提供五个同步边界：

1. `ReadCheckerOwnerLink(ReadOnlySpan<byte>) -> int`：真实适配方按绑定 owner 读取 link。核心不解引用视图中的 owner 字段。
2. `ResolveCheckerNpc<TNpc>(ReadOnlySpan<byte>) -> TNpc?`：仅在 link 非负之后解析 NPC。null 只表示 NPC 解析为空，不能当作原代码不存在的 null-owner 安全分支。
3. `ExecuteCheckerSlot<TNpc>(oldSlot, npc, Span<byte>) -> void`：真实槽执行器可写 cache、pending pairs/count，也可直接执行其它动作。核心不给它构造属性快照、空壳 getter 或默认 slot7 no-op。
4. `DispatchChecker34<TNpc>(npc, signedCount, route, ReadOnlySpan<byte> activePairBytes) -> void`：代表 `0x64c262` 调用边界。传入同一个已解析 NPC 引用及原存储的活动前缀，不复制、不排序、不去重。该借用仅在本次同步调用内有效；禁止保留 span、异步使用、别名改写或并发/重入。
5. `ReportCheckerExcessPending(signedCount) -> void`：代表源日志调用的语义边界。它需要正常返回才能到达 clear。传 count 是 NEW 托管适配器的诊断参数，**不是原 logger 原生参数签名的恢复声明**。

这些 delegate 是显式集成边界，不是恢复完成的 owner、pool、getter、caller、relation、encoder 或 sender。`TNpc` 为不透明引用类型，以对象同一性贯穿 slot 与 builder；它不自行建立 NPCID→客户端对象映射。禁止 async-void adapter。调用者负责串行化同一视图。

返回 `NegativeLink / MissingNpc / Completed` 仅描述本次控制流。`Completed` 不表示有包、不表示成功发送、不表示到达、不表示 ACK。接口没有送达 bool、序号、revision、重试或计时器。

## 2. 源约束与写入顺序

|源位置|本核行为|
|---|---|
|0x52f75f..0x52f76e|先读 owner link；signed link<0 立即退出，不解析 NPC、不校验 slot、不写任何 checker 字节|
|0x52f778..0x52f7a6|非负 link 后解析 NPC；为空同样全状态不变|
|0x52f7b0..0x52f880|以旧 slot 调一次外部 executor；无返回码参与决定|
|0x52f886..0x52f8b3|executor 正常返回后重新读 slot；先写 slot+1，再在结果>9时写0；不使用缓存的旧 slot|
|0x52f8c3 / 0x52f8d2|以 signed BYTE 解释 count；仅1..5调用 builder 一次|
|0x52f8de|route 由推进后的 slot==1 判定；正常0→1为AOI，9→0仍self|
|0x52f8f2..0x52f91d|向 builder 传 count、原活动 pair 前缀、先前同一 NPC、route；不查成功码|
|0x52f926..0x52f949|builder正常返回后再次读 signed count；>5调用诊断边界|
|0x52f952|到达这一行才将 count 写0；不擦20 B物理pairs，不回滚cache，不重置其它字段|

调度器自身只写 `+0xa0` 的4 B slot 和 `+0x1bc` 的1 B count。其余变化只能由调用方槽执行器明确产生。视图包含方法表、owner 和 relation 数据的字节，但本核不执行 native 方法指针、不验证其生命周期、不读取/解引用指针，不构造 native checker。

源初始化正常表的十个方法地址均非0。native 表中零方法指针的跳过分支、虚表/this-adjustment 及任意表篡改不在本核输入域；不能将 delegate 看作完整 C++ member-pointer ABI。

### Slot7 / Slot8

- slot7 的关系变化可在 executor 内先更新关系数据并直接发 `0x88`；随后才推进 slot，再走通用 `0x34` drain。核心不会把直接发送改成 pair 或移到 drain 之后。
- slot8 原函数是空体，但仍通过一次明确的槽执行边界并推进。
- 两者若入口已有 pending，仍可在槽后按通用 self 路线 drain。核心没有入口清队列，也不因为它们通常无追加就丢弃已有 count。

### 有符号 count 的额外源分支

除正常 count0..5，本核保留可静态闭合的 count 分支：原始 BYTE 6..127 不调用 builder，先诊断再清；128..255 解释为负数，不调用 builder/诊断，直接走清 count；0也不调用 builder。测试遍历全部256个原始字节。**这仅是无追加 executor 注入下的调度分支验证，不证明 native append helpers 或损坏对象对异常 count 安全。** 不能将它扩展为完整异常状态的 GS 等价声明。

## 3. 正常域、NEW 防护与故障限制

正常等价声明限于：有效已绑定非空 owner、原正常方法表、slot0..9、pending count0..5、真实适配器、串行无重入/并发/别名改写、所有被调用边界正常返回。源 tick 不检查 owner=null，本核也未把它假造为跳过理由。

NEW 托管防护明确为新增差异：

- 构造时五个 delegate 必须非null。
- 入口视图长度必须恰448 B；错误在任何 adapter 调用前抛出。
- 初次 slot0..9 校验位于原 link/NPC 两条早退之后。因此负link/无NPC时，即使预置 slot 非法，仍保留所有字节并正常早退。
- executor 正常返回后也检查重读的 slot0..9；非法时抛出，保留已发生的 executor 写入，没有回滚或 clear。原 native 对非法slot先索引方法表，本核安全拒绝不能称为恢复了 native 损坏状态行为。

特意注入“executor改slot”仅验证 `0x52f886` 重新读取的控制语义；不声称原十个槽真实会改slot。测试也有 builder 通过数组别名改count以验证诊断重读位置；这种注入不属于支持的并发/别名使用方式。

没有 `finally` 清零、catch-and-retry、异常回滚。测试证实 link/NPC/slot/builder/logger 的托管抛出直接传播，保留当时已完成的写入；尤其 builder/logger 抛出时 slot 已推进、count 未自动清零。**这是本实现的 NEW 异常边界说明，不是原 C++ 异常、fault、非局部退出或永不返回行为的证明。** 未实测永久阻塞、native fault 或并发竞态。

## 4. pending drain 与 socket flush 分离

`0x64c262` 原 builder 可因 self资格过滤而正常返回而根本没有调用 sender；真正调用 sender 时也没有将其返回值交由 tick判断。只要builder正常返回，tick继续诊断/清 count。因此本核 void dispatch 不携带成功 bool。测试以 sender0/1/-1/37 和 not-player/owner-missing/owner-index-zero 等纯注入路径覆盖正常返回，均无cache回滚或自动补发。

连接层 `0x4a6c74` 不同：stream发送返回1才进入其缓冲 reset。该逻辑只作为排除混层的证据保留，**未在本模块实现、调用或测试真实socket**。没有flush、sleep、定时器、18Hz/9Hz保证、网络包翻译、账号/服务连接。

## 5. 实际验证与独立性

### C# 最终运行

- SDK 8.0.425；占用 `.sdk-owner.lock` 并先确认无dotnet进程；单进程构建 `-m:1`、`BuildInParallel=false`、`UseSharedCompilation=false`。
- 697 cases / 11106 assertions，包括正常十槽×count0..5；96个含非法slot/count的双早退组合及signed link边界；槽后重读；全部256种signed count；返回值/过滤无关；异常与NEW guard；完整448 B哨兵与活动/未活动pair保持；同一NPC引用；活动pair借用重叠检测。
- 真实旧 Indexed helper 仅作**测试依赖**：首轮追加五项，第六项容量拒绝，槽正常返回后仍推进并drain五项；绕十槽后重访从index0开始重比，再追加剩余五项；注入sender0不导致cache回滚/自造重发。这个测试的caller/getter是局部测试模型，不能当作源slot9 caller恢复。它固定使用1000..1009，未覆盖原caller条件性第二次getter读取；不保证任意值下尾项能推进或无饥饿。源signed-WORD cache与完整DWORD getter比较可能使前项反复判异，这类完整caller语义仍在本核范围外。
- 独立232源场景＋10 NEW边界场景，fixture在审阅production C#前由另一工作者从源汇编产生并冻结。`OracleBridge.cs` 只检查真实delegate观察与返回后的全448 B SHA256，不把expected里的内部Advance/Clear标签拼成“实际事件”。
- 桥接是编译期必需的private partial实现，csproj明确包含文件；两个fixture运行时必读。实测拿走运行输出目录的独立fixture，进程exit1且无PASS；还原原文件后重新运行仍PASS。

### 静态证据

`verify_evidence.py` 实际通过：10段、1982源字节、520条连续指令、42个分支/操作见证。独立 `oracle/verify_oracle.py` 实际通过：27指令锚点、232＋10场景及256个signed BYTE派生分支检查。只读ELF，没有GS执行/模拟。另将复制的asm源字节与独立fixture期望分别篡改，两个verifier都exit1拒绝；源原件未改。封装后的verifier只需本目录证据和指定原ELF，不依赖旧工作目录报告。49个既有GS核overlay文件前后hash保持一致，新7个源码/项目/运行fixture文件与实际测试目录逐字节一致。

### 保留的失败记录

首次restore/build链使用清空源离线config和NuGetAudit=false，但工具审查因检测到api.nuget.org访问而终止；其内部触发原因未证实，不能称首次运行通过。只读审计已产生的3份assets：sources均为空、package依赖0，仅本地ProjectReference。没有重试restore、放开网络、安装或下载。随后仅以这些已证明本地assets执行 `build --no-restore`，显式禁用workload resolver和通知，再直接执行测试DLL。第二次构建发现测试单underscore参数误赋值的编译错误，已修正。最终build04及负例还原复测通过。

## 6. 证据/复算与提交边界

- `SOURCE_MAP.json`：源地址、NEW差异、边界和文件身份。
- `EVIDENCE.json`、`asm/`、`CONTRACT.json`：已固定的只读原证据。
- `oracle/`：未修改的独立模型、fixtures、27源锚点、原冻结manifest和证明。
- `VERIFICATION_RESULT.json`：最终实测汇总；`ORACLE_REVIEW.md`为独立语义审阅。
- 根 `MANIFEST.json` 中 `files` 才是精确overlay提交allowlist。logs、bin/obj、runtime、verification-tree、SDK home、复制的Indexed依赖、ELF、本地脚本及根manifest本身不在提交集。运行测试fixture与oracle冻结副本保持字节一致，额外复制仅为测试运行布置。

只读复算（仓库/overlay根下）：

    python3 docs/gs-checker-drain-core-20261013/verify_evidence.py --elf /path/to/SO2GameSvrD.unpacked.elf
    python3 docs/gs-checker-drain-core-20261013/oracle/verify_oracle.py --elf /path/to/SO2GameSvrD.unpacked.elf

本次已审计本地assets下编译测试的关键参数：

    dotnet build tests/GsCheckerDrain/GsCheckerDrain.csproj --configuration Release --no-restore -p:UseSharedCompilation=false -p:BuildInParallel=false -p:MSBuildEnableWorkloadResolver=false -m:1

测试需同版本独立Indexed helper模块；生产CheckerDrain项目本身只用BCL。fresh环境没有assets时不能把 `--no-restore` 当成完整的一步复算，也不能以本报告授予下载包权限。

## 7. 尚未验证或实现

- NEW真实owner绑定、NPC/player pool、link及NPCID身份映射。
- 十个槽完整caller的getter、比较宽度、条件重读、组合算术、helper调用与失败早退。
- slot0/6特殊来源与slot7关系容器/键/关系求值和真实0x88动作。
- 真正0x34 encoder、self二次owner解析/过滤、AOI预算与modifier、sender安装。
- socket缓冲flush、重连、抓包互通、送达、ACK、频率及性能。
- 原GS执行差分或仿真；任何Host生命字段、NEW32/36或现客户端业务接线。

结论只到独立调度/drain核。测试适配器全部局限tests，不能用它们填补上述缺口。
