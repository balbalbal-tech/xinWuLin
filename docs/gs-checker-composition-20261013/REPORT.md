# Current packaging and dependency compatibility

For current segmented transport, actual standard project verification, and the 281-entry same-repository runtime prerequisite closure, use REPACK_REPORT.md, REPRODUCTION.md, REPACK_VERIFICATION.json and ROUTING_COMPAT_VERIFICATION.json. The report below is historical implementation evidence; its original SDK/reproduction chronology and original 507-entry dependency context are preserved rather than rewritten as a new run.

# 真实十槽 GS checker 隔离组合核，2026-10-13

## 结果

**PASS：真实十槽组合 candidate 已实现，并经独立 source-first oracle、旧回归、compiled mutants、真实 fixture 故障恢复及正式同仓重定位全量实跑。** 本成果仍是隔离 candidate，未发布 Git/Library，不能宣称所有前置模块已在 main，也不是原 GS/客户端联网完成。

生产文件：server/GS/CheckerComposition/Recovered_CheckerComposition.cs。SHA256：`7d5fa36d488c64289f6410594e48a2c58b6724e9c4e61844017afa51265bfcb6`。整个验证期间生产源码未为适配 expected 而修改。

## 实际接通

- 同一 Memory<byte>(448) 和唯一持久 RelationBinding；constructor 只绑定/验证，不偷偷 reset，不改 method bytes、cache 或 pending。
- 原 Drain 负责两条早退、post-slot reread、advance/wrap、post-builder count reread、diagnostic、count-only clear。
- 固定十槽 switch 实际调用 slot0、原位 slot1..6、canonical-arena slot7、真实 slot9；slot8 是源已证空体。固定表不宣称任意 member-pointer/vtable ABI。
- 同一 raw source interface 提供真实 owner/NPC/pool/GOT/source 读取；slot9 真做10项，额外 helper index10只作为另行 helper overlap 验证。
- slot7 每次实时读 owner+2fc 和 GOT/global130b20，捕获当次 sender identity；直接0x88先于槽推进及随后0x34，和self0x34共用显式 DirectSender 边界。
- 实际原0x34 encoder与self route运行；whole AOI64844a保留外部边界，本期没有接入另行完成的AOI实现。
- FullReset/Notify0e调用 Binding assembly 拥有的原reset类型，same448/header与arena一致；共享记录/override状态，不重建关系结果。

完整边界说明见 BOUNDARIES.md。没有 copyback、finally rollback/clear、额外retry/成功boolean或网络送达保证。

## 独立冻结与实际证据

oracle FREEZE SHA256：`9bd4ca88e05693cc8b23ae768a2d60c990fb84468d83c85878fda5e38090d20d`，冻结于20:20:59UTC。

实现者与oracle作者确有并行工作：冻结时新production已在另一worker独立写入，但oracle作者没有读新production或actual，expected由原source及已固定组件数学模型产生；不伪称“全球尚未存在production”。冻结后完成102case source重推核验才开始SDK。245个source依赖、原ELF hash/159个asm静态机器字节证据及旧组件模型交叉验证都留在oracle-root；不复制或执行ELF。

实际输入与expected完全分流。可执行harness仅接input gzip、output路径和input SHA256；创建原始memory/records/arena，运行真实production。每次raw read、真实Direct/AOI callback和既有relation observer都同步捕获所有checker448B、所有arena容量bytes和完整共享relation state。NameIndex descriptor每次快照前核对实际canonical map。结果不由expected拼接。

最终本地及归档解包正式同仓实跑均逐event、逐完整state相等：

- 102 cases：73 normal-stable，29明确分开的read-tape/NEW-boundary/scheduler-only probes
- 1,235 ticks，38,778 raw reads
- 112个direct0x88、421个direct0x34、70个whole-AOI0x34边界调用
- 多轮十槽、count0..5 capacity-prefix、signedWORD非收敛、slot9十项、slot8已有pending、reset保留inactive arena/stale pairs、两checker共享expiry erase
- 异常路径只证明新托管实现已提交prefix/没有擅加cleanup，不称原C++异常或非法指针等价

这些发送数字是实际边界调用（含明确throw probes），不是网络送达数。ACTUAL_METRICS.json由actual独立统计。

## 旧回归与身份

全部重编后运行，仍使用本次独立module assemblies：

- AttributePackets、Scalar、Indexed、Reset、Drain、slot0..6旧caller、slot7、slot9、Binding、Routing
- slot0：1,093 frozen cases / 1,115 invocations / 57,587 raw reads
- slot7：219 scenarios / 401 calls；Binding：234cases / 458operations / 242 real13B calls
- routing：133 cases / 1,514 raw reads
- BYTE helpers：20,016 cases / 22,200 calls，比较返回及全448B；该旧harness不输出动态machine-store trace，本报告不增称此证明
- inplace：8,810 source cases / 29,457steps / 238,945raw reads，另15,418 NEW guard cases / 15,460steps / 120,313raw reads

其他旧suite的完整统计保存在stdout logs。Binding独占Slot7与Reset；Inplace独占raw interface。真实PE/type ownership/引用、source、responsefile、compiler和reference identities均保留；没有另引重复旧Slot7/CacheReset definitions。

## 反例与故障恢复

最终19个真实编译mutants均正常运行harness后被独立逐event/fullstate比较杀死，保存各mutant源码、PE、actual、比较差异和compile receipt。覆盖9个非空slot被置空、slot8丢pending、提前advance、slot7不调真实boundary、错sender、预捕获singleton、full/partial reset失效、arena错误清空、整448延迟copyback及relation不共享。

如实保留两项工具修正：

1. 首轮Notify no-op选在cache本已为0的样本，确实存活。改选冻结corpus中已有“先30ticks写脏再Notify”序列后重跑全部19通过，未改expected。首轮日志保留。
2. 各compile原rsp路径会被下一次编译覆盖。19份历史rsp由健康rsp仅替换唯一source路径恢复，逐份精确等原receipt SHA；明确标注hash-identical reconstruction，不冒充当时已归档。最终runner已改为及时存档，PE/source/actual从未重建或替换。

5个真实package fixture故障：缺input、损坏input、空input、缺expected、截断expected均fail closed；原始inode先移走再造故障，原独立freeze未损坏，随后全hash恢复。另健康actual复制后改变一个真实read中的checker byte，比较器必须FAIL；健康copy必须PASS。7项检查后，再从归档解包执行正式同仓完整重编/全回归/全部102case，均PASS。

首次旧BYTE-helper比较脚本误把expected附带的stores也当成旧actual字段，已按旧harness原契约修正为returned/full448比较；生产没有修改，失败日志保留。

## 正式重现与剩余范围

reproduce-tests.sh是严格same-repository入口，所有依赖必须存在于该repo且匹配hash；禁止workspace候选fallback。此次从code archive解包后实际完成35个独立CSC命令和全部测试，formal-all.compile.json记录formalSameRepository=true。依赖SDK 8.0.425 / net8 ref8.0.31，单flock且无其他dotnet进程；无NuGet/restore/MSBuild。标准csproj构建仍未验证。

20:32:30UTC，正式全量复测结束、确认无dotnet进程后释放SDK；本worker之后没有再占SDK。打包收尾只有文件/哈希/Python工作。最终包的技术源码与脚本身份逐项对照实际运行的正式解包目录；后来加入的是报告与证据。

尚未接Host、NEW32/36、socket/flush/client、modifier-table绑定、完整AOI fanout，亦未解决原GS与jian2Code的身份/属性/协议翻译。这里没有声称这些范围已恢复。
