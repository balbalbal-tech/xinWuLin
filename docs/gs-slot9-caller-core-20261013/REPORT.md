# GS slot9 caller 0x5317d4：独立最小核心

2026-10-13 UTC。已实现、编译并验证默认 globals 正常域的同步 caller。没有运行或仿真原 GS，没有真实 NPC/owner/Host/客户端接线，没有上传或发布。

## 交付与边界

- 生产：`server/GS/Slot9AttributeCaller/Recovered_Slot9AttributeCaller.cs`，独立 net8.0 模块。
- API：`void Recovered_Slot9AttributeCaller.Recovered_Check5317d4DefaultGlobals(Span<byte> checker, IExternalSlot9NpcReadPort? npc)`。
- 外部读取端口：`ReadPlayerMask4b9eee(): uint`、`ResolveOwner5ffb94(): object?`、`ReadAttribute4d483a(int signedAttributeIndex): uint`。
- 生产直接引用已闭合的 `IndexedAttributeHelpers`，没有可替换“append成功”桩。该依赖源文件 SHA256 `2867060a71310a29a9a82b53d2d06ed22be8c87f32962cfa80dad65233423e63`，此次未改。
- 组合测试直接引用独立 `CheckerDrain` 模块，使用原样副本；不是生产新依赖。两份旧模块均不在本 overlay allowlist 中。
- 同一 NPC 端口代表本次调用的同一观测目标；每次 getter 调用才产生一个完整 DWORD 读取。生产接口没有属性列表、双快照、预计算 change-set 或读取阶段参数。
- 全部接口同步。未恢复 NPC 对象、owner/player pool、native 指针映射、网络/0x34 编码、定时器、十槽生产接线或可靠投递。

## 逐条保留的原行为

1. null NPC 最先正常返回；不读 checker 或任何外部端口。非 null 之后才执行 NEW 视图/count 保护。
2. 始终调用一次 `0x4b9eee` 边界，非零才调用一次完整 `0x5ffb94` 边界。owner 返回值明确丢弃；null 不会阻止随后属性循环。
3. owner 边界包含它自己的第二次 flag 读取和条件性 pool lookup。caller 不将入口 flag、owner 指针或解析结果缓存给该边界。
4. 每次从 index0 开始，以默认独占上限10依次检查。十项映射见 `tests/GsSlot9AttributeCaller/INDEX_MAP.tsv`：getter0x191..0x19a、cache+0x168..+0x17a、selector0x72..0x7b。
5. 先读取 cache WORD 并符号扩展至32位，再执行第一次 getter；使用完整 raw32 位模式比较。未将 getter 截16位。cacheffff 与 getter0000ffff 不相等，cacheffff 与 getterffffffff 相等。
6. 判异才再次调用同一 getter；第二次值直接交给原样 helper。不重比第二次值，即使它回到旧 cache 也继续追加。
7. count5不造成 caller 入口容量早退；首个判异项仍有两次 getter，随后 helper 正常拒绝，caller 才正常返回。count5但全相等时会检查全部10项。
8. 成功项的 cache/pair/count 写入即时生效；后续 helper 返回0时保留成功前缀，后面索引不再读。caller 不推进 slot、不清 count、不清 stale pair、不自动 drain，不回滚。
9. 每次重访仍从0开始。持续 unsigned 高值可以与截断缓存反复不等，前五项占满 pending，尾项饥饿。没有“公平”游标、低16去重或强制进度改写。

## 静态源证据

原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

`SOURCE_MAP.json` 与 `asm/` 自足保存5个完整函数：slot9 caller、attribute getter、player flag、owner resolver、indexed helper。总602字节、170条指令。slot9本体249字节、70条指令。验证器重新读取匹配 ELF，经 PT_LOAD 定位，与新 GNU objdump 输出逐条核对全部源字节和指令，验证33个语义见证、5个直接 call 点、owner局部值只写不读、5个默认 global 初值及 RIP 指向和完整十项索引投影。

`verify_evidence.py` 必须读取已存在的 SOURCE_MAP、CONTRACT、生产源码及固定 oracle，缺失时失败，不现场生成证据。CONTRACT绑定8个生产/测试工件的 SHA256。原 ELF 不随交付附带。

默认快照限制：原函数在循环/第二读/helper入口多次读取 globals，没有运行时不变证明。本实现只对应原 ELF 初值：getter base0x191、caller selector base0x72、caller exclusive limit10，以及既有helper base0x72/inclusive limit10。并未声称支持动态 globals；caller依然只发10项，不能因helper允许第11项而扩大。

## 正常域与 NEW 差异

正常域：null NPC，或非 null 同步端口；后者使用恰好448字节 little-endian checker，原始 count0..5，串行/非重入调用，无其它线程或别名改写 checker，端口正常返回且 faithfully 实现外部读取边界。

NEW 管理式保护：非 null NPC 下，长度不等于448抛 ArgumentException；raw count大于5抛 InvalidOperationException。这些异常发生在外部端口之前，且不写 checker。非法 native 指针、负 signed-count 位模式或损坏内存的行为不被恢复为安全拒绝。

管理式外部异常原样传播，不 catch/retry/finally clear；之前已成功提交的 cache/pair/count 保留。异常测试只约束新实现的编排边界，不宣称原 C++ fault/异常等价。owner 和其它 slot 的测试替身仅是测试，不是已恢复的模型。

## 验证结果

最终 .NET SDK8.0.425 Release checked build：0 warnings、0 errors；3329 cases、1,778,332 assertions，全部通过。

- 12条独立静态路径 trace，来自原 asm 手工选定控制路径。脚本仅物化固定路径，不读取生产输出，不执行原指令。fixture SHA256在测试中固定，缺失或改变即失败。
- OraclePort逐个核对全部外部边界次序及getter索引/脚本消费；只在观测逻辑append之后更新预期存储，并在每个后续外部边界和正常返回时逐字节检查448字节与外侧32字节canary。append/return标记是测试诊断，不是新生产接口或原返回码。
- 3300组补充宽度/容量测试：10索引×6合法count×5缓存WORD边界值×11完整getter DWORD值。覆盖全部5个可写 pending 槽、count已满、符号扩展、高位影响判异、外部精确读取次数、全部非目标字节保持。
- 3组 owner 边界检查：入口flag非零而 resolver内部第二次flag变零，仍完整执行resolver并继续getter；opaque返回与null都不影响循环。
- 7组 NEW guard 边界样本：长度0/447/449，count6/127/128/255。不是整个非法域穷举。每个样本也检查null NPC先返回、不验证坏视图/count。
- 5组未吞异常边界：player probe、owner resolver、首次getter、第二次getter、前项成功后后项getter。检查原异常对象、准确调用次数、前缀保留与无复位/回滚。
- 2组真实模块组合：十项变化在第一次slot9只收前五项，第六项二次读后拒绝；原样CheckerDrain推进9→0、self dispatch并count-only clear，其他slot使用明确TEST no-op桩循环回9，下一次slot9接收实际整份存储，从0重查再提交后五项。另一组连续5次真实drain/重访，重复首五个ffff高值并证明尾项持续不提交。

fail-closed与反例：2种fixture负测（缺失、内容变更）、7种管理式语义突变（低16比较、去owner、复用首读、提前容量返回、失败后继续、从index1开始、二次重比取消）全部被测试拒绝。突变仅发生于本地 verification-tree，正式源码不变；之后原样恢复、重新build与完整3329测试再通过。5种静态证据负测（缺SOURCE_MAP、asm字节变化、默认global变化、缺trace、索引表变化）全部拒绝。

## 构建可复现性与提交范围

使用已存在 SDK8.0.425，全程 `.sdk-owner.lock` 排他锁并确认无运行中的dotnet，没有下载/安装。一次独立的离线assets准备使用显式空packageSources、NuGetAudit=false；4份assets均已审计sources为空、package数为0、仅project引用与本地net8 BCL。之后构建均为 `--no-restore`，禁共享编译和并行，无外部feed、ignore-source fallback或绕过审查。

源证据重核：`python3 docs/gs-slot9-caller-core-20261013/verify_evidence.py --elf /path/to/matching/SO2GameSvrD.unpacked.elf`。

测试项目：`tests/GsSlot9AttributeCaller/GsSlot9AttributeCaller.csproj`，需同树已有原样 IndexedAttributeHelpers 和 CheckerDrain 两模块。不能把单独slot9 overlay声称为完整可运行GS。项目将bin/obj输出移至runtime/gs-foundation，避免现有server递归Compile拾取生成源码。

候选根的 MANIFEST.json 的 files 数组是唯一提交 allowlist，基准目录为overlay。它只含本轮新slot9模块、测试/固定oracle和正式源证据文档。排除verification-tree、旧依赖副本、logs、runtime/bin/obj、SDK/home、原ELF及本地构建脚本。未改旧核、Host、共享reset、dispatcher、客户端或其它模块，未上传Git/Library。
