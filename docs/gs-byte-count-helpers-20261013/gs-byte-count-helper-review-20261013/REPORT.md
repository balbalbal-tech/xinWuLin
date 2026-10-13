# 原位 BYTE count helpers 独立验收，2026-10-13

## 结论

**PASS：七个 additive 448 B Span helper 入口在本阶段的正常域通过独立验证。** 六个 Scalar helper 的全部 59 个 selector，以及 `0x53326c` 三 pair helper，直接使用同一 checker 的 `+0x1bc` BYTE count；没有借用 int32、修改尾部 padding 或延迟 copyback。旧入口保持。

这是原 ELF 静态 source-derived helper 验证，不是原 C++ 源文件重获、原 GS 执行/仿真，也不是 caller、调度器、Host、AOI、socket 或客户端网络接线完成。本审阅未占用 SDK，未编辑 production/Host/NEW/Git/Library；实际托管编译/运行由实现方串行执行，审阅者独立核 source、fixture、actual、真实 PE/IL 和 mutation 证据。

## 1. source-first freeze

- 原 `gs-attribute-helper-closure-20261013/source` 路径不存在；实际输入为 `helpers/CONTRACT.json`、`helpers/EVIDENCE.json`、六个 `helpers/asm/*.asm`，加已有 `53326c.asm`。
- 先读组合就绪报告第 4 节，再从冻结 source proof 手抄数学映射/宽度/阈值/写序。未读取新 production 前，于 **2026-10-13 19:10:05 UTC** 冻结 oracle，见 `FREEZE.json`。
- 原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 原 proof 只读复算：17 个函数范围、12,526 B、277 张表入口、59 case、201 witness、77 call-site 均 PASS。额外直接从 ELF 对七个 helper 的 asm 字节逐条核验；没有执行这些机器指令。
- `build_oracle.py` 的数学模型独立于生产 C#；`SOURCE_CONTRACT.json` 保存精确输入身份、59 个映射和静态提交契约。

Fixture：`oracle.jsonl.gz`，gzip mtime=0，454,918 B；解压后 43,413,112 B。

- gzip SHA256：`0c93cb4454fdf778a817f32a69c40d5794716cd0683225c993b8509989ae0c10`
- raw SHA256：`cb8440e428e73b5185e989548590f2cd7c3ae3e9b0915fc9e3ceaf8d730be7ae`

## 2. 动态最终状态证明

`ACTUAL_REVIEW.json`：**20,016 cases / 22,200 实际 helper calls / 7,412 成功 append**；逐调用检查 int return 和全部 448 B，累计比较 **9,945,600 B**，全部一致。

覆盖：

- 六 helper 全 59 selector × count 0..5 × 12 种 32-bit 值 × 两个完整非零 sentinel pattern；含 0、低 BYTE/WORD 边界、正负符号位、0xffffffff。
- 三 pair × count 0..5 × 17 种 64-bit 值；含高 16-bit 仅变 cache、不入 wire 的反例。
- 所有 0..255 未知 selector，signed32 两端/负数及有效 selector 的高 WORD 别名；拒绝时全部状态不变。
- 严格双 pair `5-count>2`，严格三 pair `5-count>3`；前者拒绝 count3，后者拒绝 count2。
- QWORD sign-extension、DWORD/WORD/cache split BYTE、特例 type1d→1c、乱序 cache86..8a。
- stale 五物理 pair 保持、所有 gap/table/owner/relation/padding sentinel 保持、重复同值仍追加、容量饱和、多 helper 共用同一 backing、已有 cache/pair 恰好等值。

Runner Input DTO **没有 expected/stores 字段**；每个 case 只从 initialHex 建一份 byte[]，后续真实 overload 连续使用该 array。actual 由真实返回值和实际 byte[]生成。独立 comparator 核输入 freeze/双 hash、全部 ID、步数和 full-view bytes，不以 PASS 文本代替实际比对。

最终 actual gzip SHA256：`a34b8a3411b466e4e1ec99a65a5131352e7c0237ad3d0ed384ace558490c332b`；raw SHA256：`9eebb962f7aa5aa51ca7a11ee2e77e777c55beb5b85720dbc471abb2b9bad732`。

## 3. 写序是独立静态 IL 证明，不是动态 store trace

正常 helper 无可观察内部 store 的 external callback。本阶段未加 mutable observer，不将 expected stores 冒充 actual trace。`expected.stores` 仅为原 source 的逻辑契约。

`IL_REVIEW.json` 和纯 Python `pe_methods.py` / `verify_il.py`：

1. 直接解析实际 PE/CLI Module/MethodDef，核 SHA/MVID 和 20 个原始 method body hash。
2. 从实际 method 字节核每条 opcode、offset、立即数、branch/switch target 和完整字节覆盖。member/string token 名称由已审的 deterministic Reflection dumper 解析；token 字节仍受原始 body hash 绑定。
3. 静态遍历无环 CFG，检查 cache/pair/BYTE-store effect 顺序；对两个 pair primitive 做符号栈表达式分析，证明地址依次为 `+1a8+4*readBYTE(1bc)`、`+1aa+4*readBYTE(1bc)`，最后 `+1bc=low8(readBYTE(1bc)+1)`，物理 count store 为 `stind.i1`。
4. 六个 public entry 的全部 59 组实际 IL Mapping 构造常量与冻结 source 对应；private core 只接收四个定义的 CacheKind 或 Offset=0 的默认拒绝。CFG 中不可达的损坏 enum 默认路径单列，不误称实际 source 分支。
5. 新路径无 legacy ref-int 调用、复制型写入、外部 observer/callback 或其它未知写入 primitive。

已证逻辑序：

- 单 pair：cache → type WORD → value WORD → count BYTE。
- 双 pair：high type/value → count BYTE → cache → low type/value → count BYTE。
- 三 pair：full64 cache → 0a pair/count → 0e pair/count → 0f pair/count。
- split cache：`+bc=bits8..15` 先于 `+bd=bits0..7`；sign-extended cache 的 CIL 使用 `ldarg.1; conv.i8`，CIL int32 栈无需额外 conv.i4。

**不承诺** JIT 原生指令逐条布局、machine-store 粒度、原子性、跨线程可见性或 C++ ABI 完全等同。正常域要求稳定有效 448 B、count0..5、同步串行、无重入/别名改写。

## 4. 八个真实编译 mutant

`MUTANT_REVIEW.json` 是审阅者对实际独立保存 DLL/dump/actual 的重新核验，不只采用实现方汇总。

|mutant|动态最终值|静态 IL|结论|
|---|---|---|---|
|scalar count DWORD 覆盖 padding|FAIL|FAIL|杀死|
|three count DWORD 覆盖 padding|FAIL|FAIL|杀死|
|双 pair 放宽至 count3|FAIL|PASS|动态杀死|
|三 pair 放宽至 count2|FAIL|PASS|动态杀死|
|a8 zero-extension|FAIL|FAIL|杀死|
|split BYTE 值颠倒|FAIL|FAIL|杀死|
|selector 预截 low16|FAIL|PASS|动态杀死|
|只把 high-pair commit 移到 cache 后，容量 guard 保持原位|**PASS**|**FAIL**|独立写序杀死|

最后一个 mutant 的 22,200 步最终 return/448 B 完全相同，actual 双 hash 也同 baseline，但实际 IL 为 cache→highpair→lowpair，因写序违约被拒绝。这直接证明 final-byte 检查无法替代本阶段的静态写序证据。早期错误地连容量 guard 一起移动的草稿 mutant 不作为这项证据。

## 5. 编译、旧 API 与真实身份

完整 csproj restore/build 路线被 reviewer 因报告的 api.nuget.org 请求中断；本阶段不声称该路线成功，也不凭空推断请求来源。

经 root 同意，改用**纯本地 Roslyn `csc.dll` direct compile**：无 MSBuild/NuGet restore，`/noconfig`，显式 net8 ref pack。`BUILD_IDENTITY_REVIEW.json` 独立核过：

- 7 个真实 direct compile 命令、163 个本地 reference DLL 的 byte size/SHA、全部 source 和 response file、每个输出身份。
- `/nostdlib+ /langversion:12 /nullable:enable /warnaserror+ /checked+ /optimize+ /deterministic+`。
- 5 个手工 net8.0/Microsoft.NETCore.App 8.0.31 runtimeconfig。
- manual implicit usings 与已存在的 SDK baseline 生成结果一致；所有参与 source 无条件编译分支。
- 两份 production 旧 class 最后 closing brace 之前完整字节保留，分别 9,352/2,661 B；旧 9 个方法实际 IL 只规范化两个精确程序集名后完全一致。

最终 production DLL：`gs-byte-count-helpers-candidate-20261013/logs/production.dll`

- SHA256：`61a2d69020acff890341e5ac29c6005f2af11d5b7252c2beed31ecca35939a3a`
- MVID：`e29db0a0-4f3f-41e2-98ce-3a535683f2a1`
- Scalar C# SHA256：`dc9b234af5b241ba973adca59391fcd3a4cddcc77448dd9bdafb2f96ad79d02d`
- Three C# SHA256：`21c5dc66fe6046dcd0de2bcba88af7e6558d38b0b6ae91c561d1ef29a87c9df0`

mutation 后恢复并最终重跑四套旧回归，实际日志：

- Scalar：11 groups；14,079,507 helper calls；50,094,729 assertions。
- AttributePackets：14 groups；1,179,894 assertions。
- Indexed：7 groups；76,559,389 assertions。
- CacheReset：8 groups；17,588,317 assertions。

这些是已审的真实最终运行日志，来源 `logs/run-local-final.log`。新 runner 的 50,301 是**全部 runner assertions**，含 NEW guard/prefix 及 fixture hash/ID/shape 检查；stdout 将其统称 guard/prefix 不够精确，本报告不沿用该扩大解释。NEW坏长度0..480除448、坏count6..255、成功prefix后托管拒绝/外部test-read抛错均单列，不能当原 C++ 损坏内存/异常等价。

Missing fixture / wrong hash 均 exit1，未创建输出，见 `logs/fail-closed.json`。

## 6. 复核命令与剩余边界

只读，无 SDK：

- `python gs-byte-count-helper-review-20261013/verify_actual.py <actual.jsonl.gz>`
- `python gs-byte-count-helper-review-20261013/verify_il.py <production-il.json> [--assembly <materialized production.dll>]`
- `python gs-byte-count-helper-review-20261013/verify_build_identity.py`（原工作区完整来源路径）

原位 BYTE helper 缺口在本阶段已补齐。尚未由本报告证明：slot1..6 caller overload、真实 source memory adapter、persistent relation binding/ten-slot dispatch、0x34组合路径或任何网络接线。应以这些后续阶段各自的 source/实际测试验收，不从本报告外推。
