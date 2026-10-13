# GS checker cache 初始化与 reset：独立数据状态纯核

独立数据状态实现；验证范围见下文。不接 Host、Godot、Unity 或网络。

本次只重建原 ELF 已证明的数据写入。新增 `server/GS/CacheReset`，不改此前三 pair/0x34 编码核或六 switch scalar/pair 核，不推测 GS↔Unity 协议。原 GS 未运行或仿真。

## 1. API 与原机制边界

`Recovered_CheckerDataReset` 接受恰好 0x1c0（448）字节的、调用者持有的 managed byte view。偏移沿用 checker 原偏移，所有整数以原 ELF 的 little-endian 字节序读写。它不是原生结构体映射，不接受或生成可解引用的指针。

- `Recovered_InitializeDataState(view)`：只实现构造正常路径中的关系容器数据字样初始化及 `reset(this,null)` 数据部分。先将 +0x150/+0x158/+0x160 三 QWORD 置零，再调用数据 reset(ownerWord=0)。保留方法表 [0,0xa0)。这是供新数据状态使用的 initializer，不是原 C++ 构造器，也不能替代已有分配的关系容器 reset。
- `Recovered_ResetDataState(view, opaqueOwnerWord)`：实现 0x52f3a2 已观察到的全部数据写入：owner 字样、slot、count、scalar cache、两组 cache 数组、关系 finish 字样。只把 owner 参数作为 64 位原始值复制，不解引用、验证或管理真实 owner。
- `Recovered_ResetNotify0eCache(view)`：实现 0x52fab2 的全部 32 条数据写入，即 31 个不同位置。函数名称说明已证明的上游来源，不表示本核会解析 Notify、检查 player index/NPC 或调用网络接口。

所有方法仅返回后的单线程数据状态有等价目标；不声称原生 ABI、C++ 对象生命周期、JIT 机器存储粒度、并发可见性、异常路径或完整 C++ 函数/构造器等价。

### 正常域

真实原生 full reset 需要已构造、合法的关系容器；模型仅投影指针字样状态。正常构造/reset 后 slot=0，pending=0，普通恢复调用域 slot∈[0,9]、count∈[0,5]。初始化 owner=null，不足以进入正常原 tick：0x52f75f 读 owner 后，0x52f766 直接访问 owner+0x2fc。方法表还需合法初始化，owner 还需原生生命周期中绑定。提供这个数据视图绝不使它成为可用于原生 dispatch 的对象。

Notify subtype 0x0e 的原入口要求 player index>0，并解析到非空 player/NPC；这些上游约束未被移植。本 pure API 只操作调用者明确选择的数据投影。

### NEW managed 安全边界

三个方法在任何写入之前要求 view.Length==0x1c0，否则抛 `ArgumentException`，消息明确标注 NEW。这是新的受支持存储边界，不是原 GS 对非法内存的行为。没有新增 owner、slot、count 或关系指针判定，也没有整对象清零或任何“强制全量发送”状态。

## 2. 完整数据 reset 的精确写集

原 0x52f3a2 含 63 条立即写，62 个不同 (offset,width)，+0xd4 重复写。实现保留源逻辑次序及重复写，另恢复 owner 写、两个 memset 与关系 finish 更新。最终写入 233 个不同字节。

独立字节 union（右开范围）：

- 清零 [0xa0,0xa4)、[0xa8,0xc2)、[0xc4,0x10a)、[0x10c,0x112)、[0x114,0x132)、[0x134,0x14c)、[0x168,0x1a0)、[0x1bc,0x1bd)
- 其中 WORD +0x146 的最终值为 **2**，而不是零
- QWORD +0x1a0 写入调用者的 opaqueOwnerWord
- QWORD +0x158 复制原 +0x150，关系 begin 和 capacity-end 不变

count 清零并不擦除 pending 数组：[0x1a8,0x1bc) 的20字节保持原样。所有未列入写集的字节保留，包括方法表、+a4 等对齐间隙及 [0x1bd,0x1c0) 尾间隙。不能由 managed 新数组默认零值替代已证初始化语义。

data initializer 另清 +0x150/+0x160 的16字节，合计写249字节；+0x158 已含在 full reset 写集中。完整原构造器随后还清并装填 [0,0xa0) 十项成员方法指针，本核刻意不实现该步骤。调用方需要独立有效的方法表构造机制才谈得上原生对象使用。

### 关系 clear 的投影

0x52f68c → 0x539292 → 0x53950e/0x53954c：finish=begin，begin 与 capacity-end 保留。destroy 链 0x5394e4 → 0x539b04 → 0x539d74 最终为空函数，不擦除旧元素或释放分配。因此这里能够精确表达 **三个原始字样的状态转移**，无需也不会把容器整体置零。

模型不管理外部元素存储、allocator、对象生命周期或真实指针有效性；其容量保留是 capacity-end/begin 字样保留，不是新建一个 managed vector 模拟器。对任意64位字样的测试只验证复制位宽，不能证明对应原生地址可用。

## 3. Notify0e 局部 reset

原 0x52fab2 含32条立即写，31个不同位置，+0xd4重复。只有84个不同字节被写零：

- [0xb0,0xbc)
- [0xbe,0xc0)
- [0xc4,0x104)
- [0x17e,0x182)
- [0x18c,0x18e)

这等于11个 DWORD、17个 scalar WORD、3个 broadcast WORD。保留 slot、pending count、全部 pending 槽、owner、+0xa8、+0xbc/+0xbd/+0xc0、+0x104及后续未列出的 cache、方法表、关系字样、slot9缓存及其他广播缓存。

原 Notify 跳表基址0x13ab0c0，第14项0x13ab0f8的字节 a7 9e 2b ff 指向0x664f67；0x664f77 调用0x52fab2。分支没有立即发送或 slot 调度。清零后的当前值如果仍为零，不会仅因这个 reset 被自动补发。

## 4. 复用已有两核心

- 新生产模块不需要任何项目依赖。已有 scalar 核原样接受本视图的 `Slice(0xa8,0xa4)`，字节窗口与原 API 完全一致。
- 三 pair 核仍接收原独立 ulong cache、五个 pair 槽与 int count，没有改为原生内存 alias。新测试用显式 little-endian 读写适配 +a8、+1a8 和 +1bc；这些适配只在测试中，不是生产协议转换，也不推断 record struct 的本机布局。
- 测试项目通过相对 ProjectReference 引用新增 CacheReset 与既有 ScalarPairAttributeHelpers，后者原样引用 AttributePackets。verification-tree 只复制现有 source/project/test 所需文件，逐个 hash 核对；旧文件不包含在本次新 overlay。
- 编译产物全部进入 runtime/gs-foundation/cache-reset，避免落入现有 server/** 源码递归 glob。没有修改 Host 项目或新增调用。

## 5. 原证据与可重跑静态核验

原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

前置证据在仓库 `docs/gs-network-attribute-helper-closure-20261013/init`，其初始化合同 SHA256 另存 SOURCE_MAP。新 SOURCE_MAP 包含16个完整函数或明确标记的调用窗口、2445原始代码字节、归档指令、全部95条立即写、extra operations 与 Notify0e 相对跳表项。原地址而非 objdump 最近符号用于函数识别。

从合并 overlay 后的仓库根运行：

    python3 docs/gs-cache-reset-core-20261013/verify_evidence.py --elf /path/to/SO2GameSvrD.unpacked.elf

脚本只读 ELF，以独立 PT_LOAD 解析验证源字节及 SHA，重新 objdump 16个范围，逐项验证63/32条立即写、关系链、no-op终点、memset参数及Notify跳表目标。没有 --elf 时只做归档一致性检查，输出明确区分；不把这种检查冒充原 ELF 验证。该脚本不执行原 ELF，不安装软件，不修改证据。

## 6. 实际构建与测试

唯一使用已有 .NET SDK **8.0.425**。通过共享 flock 锁和 dotnet 进程检查独占执行；离线 NuGet 配置清空所有源，无SDK/包安装。restore/build 均强制单进程，禁用并行构建与共享编译。测试只在复制出来的 verification-tree 运行。

实际结果：

- 新 reset：8组，**17,588,317断言 PASS**
- 既有 scalar/pair：11组，14,079,507 helper calls，50,094,729断言 PASS
- 既有三 pair/0x34：14组，1,179,894断言 PASS
- 三项目实际 restore/build 均成功，0 warning、0 error

新测试的 full/partial 各覆盖255种非零逐字节旋转 ×10个正常slot ×6个正常count，比较整个448字节视图及前后guard字节。测试独立手写union，不从候选C#或SOURCE_MAP生成预期；精确检查初值2、方法表/间隙/尾部/旧pending保存、重复reset、owner rebinding、relation字样保留。NEW长度错误对0..512除448外每个长度、三个入口检查抛错前状态不变。任意opaque字样的表示测试和原生正常域测试分组说明。

组合测试覆盖全部59个已证scalar case → partial → full；三pair + scalar填满五槽 → partial保留count/槽并保持容量拒绝 → full只清count → 新写仅覆盖活动前缀；0x34普通消息及18缓存子集确认读取reset后的实际字节。

初始两次显式restore仅输出“Determining projects to restore...”后返回失败，未显示诊断。加上 restore 的 `-m:1 -p:BuildInParallel=false` 后全套成功。这里只记录观察到的参数差异，不推断未经验证的底层失败原因；失败与成功原始日志均保留在候选审阅记录。

## 7. 未声称完成

没有运行/仿真原GS、全客户端、真实账号或真实网络互通；没有Host/Godot/Unity接入；没有getter、差值判断、scheduler、send、自身/AOI发送路径、owner解引用、真实method pointer或协议映射。这里只补齐已证同步cache数据状态核心，不能称联网接入完成。
