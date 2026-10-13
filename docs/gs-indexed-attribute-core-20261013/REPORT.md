# GS indexed 属性 helper 独立纯核候选

状态：独立候选，等待根线程独立审查。未接入 Host/client/调度，未上传或发布。实际验证结果见同目录 `VERIFICATION_RESULT.json`；提交范围只限候选根 `MANIFEST.json` 的 overlay 文件。

实测：新增7组、76,559,389断言；连同三套未改纯核回归，共40组、145,422,329断言通过，所有小项目构建0警告/0错误。静态证据重新核对3246源字节、862条指令；隔离复算与4项篡改拒绝也通过。

## API 与复用选择

新增一个无项目依赖的 .NET 8 模块 `server/GS/IndexedAttributeHelpers`，只有两个入口：

- `Recovered_Append5330c8DefaultGlobals(int rawSelector, uint rawValue, Span<byte> checker)`
- `Recovered_Append5331aaDefaultTable(int rawIndex, uint rawValue, Span<byte> checker)`

采用 caller-owned、精确 `0x1c0` 字节、little-endian raw checker 数据视图，与既有 CacheReset 数据视图的尺寸/偏移兼容。没有为了复用更改旧核心；生产模块不依赖 CacheReset、ScalarPairAttributeHelpers 或 AttributePackets。相比额外传入 cache/count/pairs 三种存储，单一 span 消除了多个可重叠参数入口；各字段采用固定偏移，唯一有意保留的缓存重叠是原 `5330c8 index10 -> +17c -> broadcast[0]`。外部别名/并发改写不可能由 span 证明不存在，仍要求调用者独占、串行、调用中无外部修改。该视图不是原 C++ 对象构造或 native pointer mapper。

长度精确性、非法 count 与非法 broadcast index 的异常均是显式 NEW 工程保护；不是原版错误码。参数按值接收，value 接受全部 DWORD 位模式，只在原 WORD 写入点取低16位，不钳制、不去重。

## 0x5330c8：固定原 ELF 默认 globals

仅恢复原 ELF 数据初值 `DWORD[1e955a8]=0x72`、`DWORD[1e955ac]=10` 下的函数行为。函数原本每次读取这些 globals；实现以方法名 `DefaultGlobals` 明示快照边界。没有证明 native globals 在进程生命周期中不可变，也不声称本候选支持运行时修改后的 base/limit。

1. 正常 signed BYTE count=0..5；count5 返回0，整份视图不变。
2. 对完整 selector32 作32位环绕减法：`index = unchecked(rawSelector - 0x72)`，再以 signed32 检查 `index < 0 || index > 10`。不先截 WORD，不作64位无溢出的替代运算。
3. 在这些默认 globals 下，helper 接受完整 DWORD selector `0x72..0x7c`，对应 index0..10。已证 caller `0x5317d4` 采用默认 selector base `1e955b8=0x72`，循环 limit `1e955bc=10` 且比较为 `<`，正常仅 index0..9。caller getter base `1e955b4=0x191` 只作为来源证据，不移植 getter。
4. 成功按源码逻辑顺序写 WORD cache `+168+2*index`、pending type16、pending value16、BYTE count+1，返回1。index10 写 `+17c`，覆盖广播缓存首项；不得改成只接受10项后声称恢复原函数本体。

本体拒绝 selector 或 count5 时，所有缓存、owner、relation words、slot、padding、20个 pending 物理字节与 count 保持原值。

## 0x5331aa：正常索引域与原表快照

`rawIndex` 是 signed32 缓存索引，不是 wire type。原函数没有 index 检查：先写 `+17c+2*index` 的 WORD cache，才经 GOT `1e8d988` 读取 DWORD table `1e95560[index]`，再写 pending type低16、value低16、count+1。因此原版非法 index 可能先破坏缓存，再在表访问中失败，不能称为无副作用拒绝。

该管理式 API 只支持已证 caller 的 index0..17，原18项 DWORD table 按缓存索引顺序固定为：

`1e,1f,2c,20,21,22,23,50,3c,54,55,45,52,64,66,67,80,81`

这是原 ELF 表快照，不声称运行时表不可变。caller 检查顺序 `0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17` 不改变 table/cache 映射。合法 index 与 count0..4 成功返回1；count5 返回0且所有状态不变。无 getter、比较、去重、发送或回滚。

## NEW 安全域

- `checker.Length != 0x1c0`：先抛 ArgumentException，不读/写内部字段。
- count 原始 BYTE 不属于0..5（包括128..255负 signed BYTE位模式）：抛 InvalidOperationException，不写状态。原版负 count 会通过容量判断并形成危险索引，未仿真此域。
- `5331aa rawIndex` 不属于0..17：抛 ArgumentOutOfRangeException，先于任何写入；即使 count5 也抛异常。这是非法输入域的 NEW 保护。原版 count5 会先返回0且不访问 index；本 API 在 count5+非法 index 时先抛异常。原版可能危险的越界访问发生在容量允许、实际继续使用非法 index 的路径。
- 不接收可变 table、可变 base/limit、native pointer 或独立可能别名的 cache/pending/count 参数。存储分区固定且已验证范围内访问。
- 保留源码的逻辑写入次序，但不承诺 JIT 机器存储粒度、异常中断原子性或并发观察次序。

## 证据、oracle 与组合验证

原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。只使用静态 ELF 读取与 GNU objdump，绝不执行或仿真 GS。

`SOURCE_MAP.json` 自足保存两个完整 helper 和两个 caller 的源字节与逐条指令，所有 helper 分支、返回、cache/pending/count 写入、默认 globals 与18 DWORD表、GOT relocation另有核验见证。`verify_evidence.py --elf ...` 重新核对 ELF 身份、PT_LOAD映射、源字节、新反汇编和固定表/GOT证据。

独立工作者仅从 ELF/asm/table 生成29行 `oracle.tsv` 和普通/18项缓存消息两条 `goldens.tsv`，不从生产 C# 反推。verifier也核对这两份输入；测试从它们读取预期映射。状态测试逐字节比较整份 checker 与外侧 canary；不把与生产代码重复的 switch 当作独立证据。

受测覆盖：

- 全部11+18映射，count0..5，12种 DWORD value位模式与7种非零哨兵；全部缓存、pending物理槽与其它字节原值保留。
- 全65536种低16 selector、每种count0/5；11个合法低WORD分别抽查4个高WORD（0x0001/0x7fff/0x8000/0xffff）；signed32溢出边界及20000个确定性DWORD抽样。
- 18个broadcast index分别验证，并按原caller顺序组合后确认最终cache-index/table-index映射。
- 同值重复也追加；填满5项后无副作用失败；helper额外 index10 覆盖broadcast0，后续broadcast0反向覆盖同一物理WORD，pending类型各自保留。
- 所有不合法 BYTE count6..255；长度0..512除合法448；signed index极值、负数、18及更大值。所有NEW异常均确认状态不变。
- indexed→普通0x34与18项缓存0x34两条独立固定golden，保留未更改的旧缓存与编码前后count/pending状态。
- 使用原样复制的既有三pair、scalar、reset核心进行组合测试，再重跑其全部既有测试。copy bridge仅为测试支架，未新增生产适配器或修改旧代码。

## 构建隔离与交付

新增 overlay 只含本模块、测试与文档。旧源精确复制到候选的另一个 `verification-tree`；此目录及SDK输出不在唯一提交manifest中。`logs/dependency-copies.json` 记录每份旧依赖来源、受测副本与SHA。`logs/frozen-input-before.json` 和最终身份日志用于核对原候选、closure证据及整个 dev 树没有变化。

构建只使用已恢复的 .NET SDK8.0.425，先 `flock .sdk-owner.lock` 并确认不存在dotnet进程，禁用共享编译/并行编译，offline NuGet无包源。构建对象只有新的小模块与既有纯核测试，不构建FullHost/client；无安装、上传、网络发布。实际命令、退出与结果在候选根的构建日志中；测试结束释放SDK。

该候选不恢复无用恒成功stub0x5330b2、不做业务枚举命名、不证明完整 owner/getter生命周期或网络送达。仍是两条可独立审查的原函数正常域纯核。
