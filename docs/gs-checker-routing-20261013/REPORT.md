# 当前正式入口：slot0 lossless 分片兼容修复，2026-10-13

本追加仅修复已经发布的 slot0 fixture 由单文件改为分片后的依赖包装。生产/测试 C#、原 source 输入和 expected、历史 proof 及历史脚本全部原样保留。旧包 262 文件中仅本 REPORT 追加说明，其余 261 文件字节不变；新代码和本次证据均为新增。

## 当前同仓库重现方式

在合并 routing 与既有前置的同一仓库根目录执行，SDK_ROOT 指向已锁定的 .NET 8.0.425，OUT 必须是仓库外不存在的新目录。并行协作环境应将 GS_SDK_LOCK_ROOT 指向大家共同使用的锁目录。入口不接受旧 workspace candidate fallback。

```sh
export PYTHONDONTWRITEBYTECODE=1
python3 docs/gs-checker-routing-20261013/compat_reproduce.py --root "$PWD" --sdk "$SDK_ROOT" --out "$OUT"
python3 docs/gs-checker-routing-20261013/compat_negative_checks.py --root "$PWD" --sdk "$SDK_ROOT" --out "$OUT"
python3 docs/gs-checker-routing-20261013/compat_reproduce.py --root "$PWD" --sdk "$SDK_ROOT" --out "$OUT"
python3 docs/gs-checker-routing-20261013/compat_verify.py --repo "$PWD" --sdk "$SDK_ROOT" --out "$VERIFY_OUT"
python3 docs/gs-checker-routing-20261013/compat_tests.py --repo "$PWD" --out "$PYTHON_TEST_OUT"
```

VERIFY_OUT 和 PYTHON_TEST_OUT 也各自使用仓库外的新目录。compat_verify 只读 SDK 身份，不运行它；可省略 --sdk，并明确报告未重新 hash SDK。compat_tests 完全不使用 SDK，并在新的私有测试副本内执行分片故障、输出路径安全、原 5 项便携故障和 source-only 生成校验。测试与 runtime 目录由调用者保留；工具不执行删除清理。

COMPAT_DEPENDENCIES.json 严格固定当前同仓库的 42 条文件：旧 39 项去掉缺失的大 gzip，加入 slot0 已发布的 descriptor、part000、part001 和精确 decoder。全部文件身份校验成功后，复用该原样 decoder 严格核分片、整体 gzip 和 decoded bytes/hash；oracle 与 chain 两份均校验。仅在自有 runtime 内创建新的私有 fixture view，物化原 gzip，再逐项核原 39 条逻辑身份，供未修改的 slot0 loader 使用。输出与仓库必须互不包含，拒绝符号链接和无所有权目录，不复用旧物化缓存。缺片/坏片/缺 decoder/坏 descriptor 在接触 SDK 前失败，即使曾有健康的 runtime。

本次最终完整重跑：routing 133 cases / 1514 reads / 35 direct / 13 AOI、NEW guards 17、下文列出的原六个旧 suite，全部 PASS；18 个 mutant 均实际编译后被语义用例杀死；4 fixture 故障均拒绝。之后再次恢复原实现、重编全部模块并完整重跑。16 个产出 DLL 与历史 proof 逐字节相同，routing actual SHA256 仍为 05295c113df63cd0d091dfde675463f428a168f0ed88ca5504e7d1a993ea578c。

本次另行运行原 5 项便携故障、4 项分片前置故障、10 项输出/ownership/warm-cache 安全检查；source-only 生成器生成的 3 份 gzip 与旧冻结逐字节相同，389 checks PASS。未运行标准 csproj/MSBuild 构建；本次继续使用原显式离线 Roslyn 路径，不涉及 restore、NuGet、网络、GS 原 ELF 执行/仿真或 Host/NEW32/36。SDK 已释放。

COMPAT_VERIFICATION_RESULT.json 与 compat-evidence/ 记录本次运行。RUNTIME_IDENTITY.json 将本次的 16 个相同 DLL 和 145 项相同实际记录绑定至原 proof，避免重复存储；路径相关的新编译收据、response files、日志另行保留。旧独立审查结果仍是历史证据，不被冒充为对新包装的独立审查。

## 以下为原封存报告，命令及前置说明仅为历史记录

下文 reproduce.py、negative_checks.py、verify_package.py 及 DEPENDENCIES.json 保留原字节以维护旧 proof 身份；它们原先依赖单体 slot0 gzip，不能直接视为当前分片仓库入口。当前仓库应使用上面的 compat 入口；compat_verify 在严格验证后构造全新私有归档命名空间，再调用原不可变 verifier。历史标准构建、独立审查及范围声明保持原义。

# GS checker 外层与 0x34 真实 source adapters，2026-10-13

## 结果

本轮在独立 `CheckerRouting` 模块实现并验证了外层 bound-owner/NPC 解析、whole owner resolver、真实 slot9 caller adapter、普通 pending 0x34 构包/self 路由，以及共享 raw-memory → slot0 接口桥。**没有实现十槽总 dispatcher，也没有实现 AOI fanout、modifier 绑定或最终网络发送。** 原 GS/ELF 没有执行或仿真；Host、NEW32/36、既有 candidate 生产源、Git/Library 内容未修改。

生产文件：`server/GS/CheckerRouting/Recovered_CheckerRoutingSource.cs`，SHA256 `b5d8ac5ed6e31c61e9dead60d0c21a8189b8c0c7f89b69a0548dc023fb732535`。

模块最终 DLL：`GsFoundation.CheckerRouting.dll`，SHA256 `a790bf3b3369a39967d3a33872628bd40207adf192024fac29048066485bbba1`。这是已验证的独立托管候选，不是游戏现网交付证明。

## 实现与原读取顺序

- `Recovered_ReadCheckerOwnerLink`：直接借用448 B中的+1a0，随后原位请求owner+2fc DWORD；实际负值 early return仍由已有真实drain实现。
- `Recovered_ResolveCheckerNpc`：独立重读+1a0，依次owner+178 DWORD、GlobalVariable GOT、global+12a9e8 QWORD、真实signed pool leaf。negative index仍先读GOT/pool pointer；index0合法；pool count按signed32。
- `Recovered_ResolveOwner5ffb94`：自行重新读取player mask0x200，再按原index/GOT/global/pool链求owner。没有预解析owner输入、cached flag捷径或固定null结果。
- `Recovered_RunSlot9`：实际调用未修改的 `Recovered_Slot9AttributeCaller`，从同一个raw provider提供fresh flag/whole resolver/full DWORD attribute。dirty二读与helper的原位BYTE count提交由原caller/helper执行，不由测试注入append结果。
- `Recovered_Dispatch34FromChecker`：每次先读 `GOT[0x1e8c9e8]`，仅计算+0x2950形成command this，再进入builder。self或后续被过滤的self同样保留此读。此项是本轮精确核查新增的caller侧读取，不能构造时缓存。
- `Recovered_BuildAndRoute34`：读same NPC+8 raw DWORD ID；顺序复制borrowed active pairs给现有真实 `Recovered_S2C34Encoder.Recovered_EncodePending`；完整包建好后才进入路由。没有复制checker后末尾copyback。
- self精确保留三次flag、两次whole owner resolve；firstOwner+178仅判零（负值通过）；先捕获GlobalVariable+130b20 sender，再解析第二owner；第二owner无空返回分支，second link无负数过滤。边界立即按捕获的sender identity及第二owner的signed link调用。
- AOI直接到显式 **whole64844a** 外部边界，携带command this/same NPC/可变packet/length/budget100，不加self资格读取。不恢复其内部收件人或modifier。
- `Recovered_Slot0RawMemoryAdapter` 逐调用直接转发BYTE/DWORD/QWORD，不预读或snapshot。其provider与slot1..6/routing共用 `IRecovered_CheckerRawMemory`。

raw接口唯一type owner为 `GsFoundation.InplaceAttributeCallers.dll`。显式Roslyn按真实模块分别编译，routing仅引用该接口，没有source-link再定义一份。实际reflection及PE身份核验见proof；未用“大一统测试程序集”隐藏类型冲突。

## 独立源证据与actual

`source/`保留独立worker冻结的全部原始小型asm、contract、spec、生成器、source inputs/expected gzip与冻结清单，不复制大ELF。源冻结以前未查看候选实现。11个asm、459条机器字节行、1701 B、2个GOT relocation、5项slot9默认globals均由原ELF只读核验。

- 输入 `source.inputs.jsonl.gz`：133例，SHA256 `d91de126c4ae3cdf051ca597ad58946ff9a0faa175f0632eefedf6aa5363c7db`。
- expected `source.expected.jsonl.gz`：SHA256 `4942f20d683bb460d9ec21fd29572105a37a84c887d622c9098f83315d609a91`。
- actual `source.actual.jsonl.gz`：SHA256 `05295c113df63cd0d091dfde675463f428a168f0ed88ca5504e7d1a993ea578c`。
- 107 stable、13 read-tape probes、13 NEW边界分开标记；133例全部逐事件、完整448 B、最终控制结果及实际边界packet全等。
- 共1514次实际raw reads、35次direct边界、13次whole AOI边界。filtered packet私有buffer不伪造为可观察actual事件；已有encoder的字节golden另行真实执行。

actual recorder只接收输入raw bytes和显式变化/故障tape。输入中出现expected字段即拒绝。它记录生产实际请求的地址、宽度、raw返回值及当时完整checker；不预计算owner、不根据expected决定read结果、不伪拼helper/encoder事件。独立Python comparator在执行后比较。

`tick_empty8`仅使用有原空体证据的slot8；`tick_slot9`真正执行现有slot9，然后已有drain推进、wrap0、构包及count-only clear。没有把slot0..7替成任意no-op冒充十槽组合。

## 测试与失败检测

完全离线、显式Roslyn csc、`/nostdlib+ /checked+ /nullable:enable /warnaserror+ /deterministic+`，使用锁定的net8.0 reference DLL。SDK 8.0.425/runtime8.0.31；每段持有 `.sdk-owner.lock`，检查无其它dotnet，串行运行。没有NuGet、restore、MSBuild或原GS运行。**标准csproj构建未验证。**

最终恢复后完整重测：

| Suite | 最终结果 |
|---|---|
| 新routing oracle | 133例；1514 raw reads；35 direct；13 AOI，PASS |
| NEW guards/raw bridge | 17项，PASS |
| AttributePackets | 14组；1,179,894断言，PASS |
| IndexedAttributeHelpers | 7组；76,559,389断言，PASS |
| CacheReset | 8组；17,588,317断言，PASS |
| CheckerDrain | 697例；11,106断言；232源oracle+10 NEW，PASS |
| Slot0 | 1093单例；1115真实caller invocation；57,587 reads；15 NEW；348,237断言，PASS |
| Slot9 | 3329例；1,778,332断言；12独立oracle，PASS |

18个语义mutant都实际编译成功，再由各自预定独立case杀死，覆盖mask、pool signed/index0、negative-index GOT时序、bound owner重读、slot9 whole resolver假null、firstOwner非正门、secondOwner复用/错误link/空门、sender捕获时序、负link过滤、GF预捕获、rawID、pairs提前snapshot、self gate前置、AOI self gate、budget。不是把编译错误算作语义检出。具体每项目标、actual/expected及编译receipt见 `proof/negative-results.json` 和 `proof/mutants/`。

缺失、被篡改、空、重复ID fixture均按预定故障特征拒绝。开发时第一次“空fixture”生成器误写了一个换行，导致JSON parser先拒绝；修正为空内容后四项完整重跑并通过。生产未因此修改。随后恢复原生产DLL，并重新编译全部相关模块、重跑所有上列suite，最终actual与首轮相同。

原模块没有修改；每次编译前重新核对 `DEPENDENCIES.json` 内39个前置源/测试/fixture身份。slot1..6本轮没有改动，其既有全套报告不是本轮重新执行的结果。这里没有据此宣称新的十槽组合覆盖。

## 支持域与NEW边界

正常等价域是有效可读raw对象、初始化448 B、原默认globals、串行同步、无重入/并发/alias写、正常外部返回。只读provider可观察实时已提交checker。read-tape中修改checker、改变source返回与注入throw都是显式instrumentation，不宣称原native并发/异常ABI。

checker shape、NPC handle非零、required ports、普通builder count1..5/pair shape/route，以及checked地址溢出属于NEW托管保护。对象可读性由raw provider负责。secondOwner为0时仍请求opaque `0x2fc`，fixture provider再报NEW unmapped；这不表示原null解引用安全，也不表示低地址映射会使null对象合法。没有catch/finally补清count、rollback、retry或把sender 0/-1解释成失败。

encoder复用声明最终包字节、外部source-read序与checker状态等价；不声明原栈上opcode/header每条私有store时刻。源支持的是owned临时packet的合法复制，而不是共享checker状态延迟提交。

## 仓库内复现

将本overlay应用到具有所有锁定前置模块的同一仓库，SDK是外部可选路径：

```
python3 docs/gs-checker-routing-20261013/reproduce.py \
  --root "$PWD" --sdk "$DOTNET_SDK_ROOT" --out /tmp/gs-checker-routing-build
python3 docs/gs-checker-routing-20261013/negative_checks.py \
  --root "$PWD" --sdk "$DOTNET_SDK_ROOT" --out /tmp/gs-checker-routing-build
python3 docs/gs-checker-routing-20261013/reproduce.py \
  --root "$PWD" --sdk "$DOTNET_SDK_ROOT" --out /tmp/gs-checker-routing-build
```

脚本优先解析repo相对 `server/`、`tests/`、`docs/`路径；仅本地开发时才选择manifest中的锁定candidate相对fallback。没有对外部scratch目录、未打包oracle或大展开文件的依赖。前置latest BYTE helpers及inplace模块必须满足列出的hash，不假设其已经在远端main。SDK各文件hash也锁定，缺任何前置立即失败；不隐式下载或restore。

source原始静态ELF核验记录保留原工作目录相对来源，这是证据归档；常规构建/所有测试不需要原ELF。既有源核验脚本按其原输入布局存档，未修改冻结脚本假装原ELF是本包内容。

## 下一组合边界

后续仍需真正十槽dispatcher、持久relation arena/header绑定及跨槽多轮组合验证。全slot caller与本文routing可共用同一raw provider和同一个448 B。AOI whole边界、captured direct sender与上游raw对象供给仍由明确外部实现负责；不能因此声称socket/client、GS↔jian2Code、Host或完整原版玩法已恢复。

## 追加独立审阅与repo布局复验

独立source作者冻结oracle后直接核最终源码、真实actual、16条编译命令、163个framework refs及PE23个MethodDef，结论PASS；没有用comparator的PASS替代独立expected比较。原review与source冻结分开保存于 `independent-review/`。

之后从新的canonical `server/tests/docs`布局再次实际执行本包reproduce脚本及全部suite；40个编译source路径均来自repo布局，无candidate fallback。最终routing DLL与actual SHA256仍与首轮完全一致。复验通过后共享SDK锁已释放。详见 `ARCHIVE_RECHECK.json` 与 `proof/archive-recheck/`。

归档证据的便携复核入口为本目录 `verify_package.py`，已在canonical repo布局实际执行PASS：

```
PYTHONDONTWRITEBYTECODE=1 python3 docs/gs-checker-routing-20261013/verify_package.py \
  --repo "$PWD" --sdk "$DOTNET_SDK_ROOT"
```

它只读文件与PE，不运行SDK/候选；核全部39项repo前置、16份编译收据的source/ref/output/rsp、source/review冻结清单、独立expected对actual、PE方法及唯一interface owner、18mutants/4failclosed。省略 `--sdk` 时明确只跳过SDK/framework文件重新hash，不把该项标成PASS。`PACKAGE_RECHECK.json`记录本次实际以SDK文件只读核hash的结果。

`independent-review/verify_candidate.py`保留原现场审查入口和原绝对build路径作为未改的provenance；不要求调用它、恢复原scratch布局或复制其外部历史parser。仓库用户应使用上述便携入口，其中需要的独立PE reader已随包保存。独立审查的原结果不因构建者补的便携重验而被重写或替代。
