# Indexed helpers：独立原字节复核与 oracle

2026-10-13。此复核只读原 ELF、既有静态契约和反汇编；生成过程中未读取候选 C#，未执行 GS、未做指令仿真、未使用 SDK，也未上传原文件。这里只验证原静态证据与独立 fixtures，不把它称为 C# 运行等价或客户端互通测试。

## 1. 来源与自足性

- 来源：`balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c` 的 `SO2GameSvrD.unpacked.elf`。
- 固定 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 上游只读参考：属性 helper 闭合材料的 `REPORT.md`、`CONTRACT.json`、`EVIDENCE.json` 及四份完整 asm。前三份文档的文件 hash 已记入 `SOURCE_MAP.json`；四份 asm 对应的函数源码 bytes、源码 hash 与逐条指令已内嵌并核对，不是 asm 文本文件 hash。上述上游文件不是本候选复算的依赖。
- 本候选 `SOURCE_MAP.json` 内嵌完整连续源 bytes、逐条规范化指令、函数 hash、所有直接 E8 调用、两个 helper 的全部跳转/return、关键 RIP 源 bytes、原数据 bytes、GOT relocation/symbol bytes、19 个 helper 调用点及正常索引。
- 复算必须重新读取匹配 ELF，并调用 GNU `objdump` 重新反汇编，再逐条比较地址、源字节、指令和连续覆盖。不是只比已经保存的 asm 文件或自写 C#。
- 可复算所需文件只有本候选的 source map、verifier、两份 TSV，加用户已有的匹配 ELF、Python 3 和 GNU objdump。没有旧候选目录依赖，也不读任何 C#。

## 2. 完整主范围

|用途|范围（右端不含）|源字节|指令数|SHA256|
|---|---|---:|---:|---|
|selector helper|5330c8..5331aa|226|60|cde6f06ad461dbcb90d886b79e3ec9696301f9b5cb2d9beb4683b2d43ba89138|
|broadcast helper|5331aa..53326c|194|50|0ab9a509ad47de50ecb0ad6efda59a36950ee3186f07e079ede829390f8d7e1f|
|selector caller|5317d4..5318cd|249|70|3a703bb738bcf4547ff24c3a7f0db07238842c065c1df2e9884b4031803a3011|
|broadcast caller|5318ce..531ff5|1831|502|d165bfc279b5590e9dabb16308a9e1c40f7736c18be8b6bcb570807fbf29fe73|

共 2500 B、682 条指令。四份上游 asm 与本次直接从 ELF 获取的全部指令/bytes 逐项一致。caller 的完整字节覆盖不等于移植 caller：本片不恢复 getter/owner 生命周期、去重比较、检查顺序推进、调用者副作用或网络发送。

另内嵌两个只用作黄金包依据的完整原函数：`64c262..64c3ff`（413 B、103 条指令）与 `52f964..52fab1`（333 B、77 条指令）。其 guard、目标选择与发送代码仅保留静态证据，不由本 indexed helper 片移植。

## 3. 5330c8：全部正常分支

1. `5330da/e1/e3` 读 `checker+1bc` 物理 BYTE，`cmp al,4; jle 5330ef` 为有符号比较。正常 count 0..4 继续，5 返回 0；拒绝路径 `5330e5/ea` 直接到尾部。
2. `5330f2` 读 `1e955a8` 默认值 `72`。`5330fa` 执行完整 DWORD `sub ecx,eax`，结果为低 32 位差值；`533101/105` 对结果执行 signed 负值拒绝。
3. `533107` 读 `1e955ac` 默认值 10；`53310d/110` 以 signed `jle` 接受相等。因此原 helper 的接受域是 index 0..10、selector 72..7c，共 11 项。超界经 `533112/117` 返回 0。
4. 成功路径按顺序写 WORD cache `+168+2*i`（`533128/12b/132`），写 pending type `+1a8+4*count`（`53315b`），写 pending value `+1aa+4*count`（`533186`），物理 BYTE count 加 1（`53319d`），返回 1（`5331a3`）。type 取完整 selector 的低 WORD；cache/value 均取 value32 的低 WORD。
5. 该 helper 共 5 条跳转和 1 条 ret，全部在 source map 内列出。两种正常拒绝均在所有 object 写入之前；成功不比较新旧值，不清空其余物理槽。

高位 selector 不能先截成 WORD 再分派。这里只使用原完整 DWORD 的差值及 signed 检查。`selector=7c` 的第 11 项写 `+17c`，与 broadcast[0] 精确重叠，必须保留。

### caller 的更窄正常域

`53181d` 初始化 i=0，`5318ab` 加 1，`5318af/b5/b8` 从 `1e955bc=10` 取得上界并执行 signed `setl`，故当前原初值只调用 i=0..9。`1e955b8=72` 构造 selector，`1e955b4=191` 构造 getter selector；`53189d` 唯一直接调用 `5330c8`。getter/去重仍在 caller，本片没有把它们移入 helper。11 行 oracle 的最后一行是 helper 接受边界，并非声称 caller 会常规产生它。

## 4. 5331aa：无 index 检查及写入先后

- 全部控制流仅容量条件 `5331c5 jle 5331d1`、容量拒绝后的 `5331cc jmp 53326a` 和最终 ret。不存在 index 范围检查。
- `esi` 是 signed32 index。`5331dd` 符号扩展后，`5331e7` 先写 WORD `+17c+2*i`。
- 之后才在 `533200` 读取 GOT，`533207` 符号扩展 index，`53320a` 读取 `DWORD table[i]`。type 只存低 WORD。再写 value 的低 WORD、count 加 1、返回 1。
- 原实现的越界 index 可能先破坏 cache 再访问无效表，不能说越界会安全返回 0，也不能声称失败不改状态。
- NEW 只支持 0..17 是明确的工程安全边界。原物理 count 的 `80..ff` 为负 signed BYTE，也可能进入负 pending 索引；NEW 对损坏 count 的安全拒绝同样不是原版原样行为。

原 caller `5318ce` 的 18 个直接 helper 调用均从紧邻的 `mov esi,imm32` 解出，顺序为：

`0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17`。

前 17 个调用会测试返回值并条件退出；最后 index17 的 `531fad` 调用之后虽保留 `test/sete/test`，但 `531fb9` 是无条件 `jmp 531fec` 到 epilogue。这不是第 18 个失败条件分支。完整 caller 已核，但其 getter、比较和遍历逻辑未移植。

## 5. 原 table、GOT 与默认值

`1e95560` 的 72 B 是 18 个 little-endian DWORD，按原索引顺序：

`1e,1f,2c,20,21,22,23,50,3c,54,55,45,52,64,66,67,80,81`。

表 SHA256：`fcb04718a1c68f623ffce9d3f809e585022963b3699487e5fd3d40e3d007ee1f`。

GOT `1e8d988` 文件中为零 QWORD，不能直接当作运行指针。其 SHT_RELA 项位于文件 offset `469b8`，kind=6（`R_X86_64_GLOB_DAT`），addend=0；符号项位于文件 offset `db70`，符号 `_ZN16KPlayerSyncCheck13ms_eSyncTypesE` 的 value=`1e95560`、size=72。verifier 实际解析 relocation、关联 symbol/string 表，确认这条指向关系。

另逐字节核查初值：helper `1e955a8=72`、`1e955ac=10`；caller `1e955b4=191`、`1e955b8=72`、`1e955bc=10`。这些是已钉住 ELF 的初值，不是证明运行时永不修改它们。

## 6. 独立测试 oracle 和黄金包

`tests/GsIndexedAttributeHelpers/oracle.tsv` 为 header 加 29 行。列为 `function,input,cache_offset,wire_type`，数字均裸十六进制，input 固定 8 位 raw32。11 行来自 selector helper 的原边界/地址表达式，18 行来自原 table 与 broadcast cache 地址表达式。它们不来自候选类常量、候选 switch 或候选 helper 的返回结果。

测试应以该文件映射构造预期 cache offset/type，再单独验证低16 value、count、完整原始 checker 状态、失败不变性；不能把候选函数再调用一次作为预期结果。本静态 verifier 不读取或调用测试/C#。

`goldens.tsv` 只有 header 与两个 fixture，名称固定为 `ordinary`、`cached18`：

- ordinary：ID `12345678`，依次 `(72,beef),(7c,1234),(2c,face),(50,8001),(3c,ffff)`。共 29 B，opcode=34，u32LE lengthMinus1=28，u32LE ID，随后各 pair 的 u16LE type/value。
- cached18：初值 `word[i]=9000+i`，改 index0=1234、index2=face、index7=8001、index8=ffff。按原 table 索引顺序发 18 对，共 81 B，lengthMinus1=80。index0 的1234也明确覆盖 selector7c 写 `+17c` 的组合情形。

普通包来源 `64c296..29e` 的长度算式 `((N-1)<<2)+13`，`64c2be/cd/e3/ea` 的 opcode、长度、ID 和 pair 起点，及 `64c312/337` 的 WORD 写入。cached18 来源 `52f9eb/f2` 的34/80常量、`52fa09/10` 的 ID/pair 起点、`52fa24..5c` 的原 table/cache 配对，以及 `52fa68/6c` 的 i<=17。这是独立字段序列化，不是 GS 仿真，也不构造外层 transport frame。

Fixture SHA256：

- oracle.tsv：`5af96eb4020857b6d2c7b46caa0f253cc7766be677b418aa84abd3ad54ada209`
- goldens.tsv：`744ac523682e695fde05b08aef648702b063df68b46ba02fd8e2bdb6be966816`

## 7. 实际验证与边界

执行：`python3 docs/gs-indexed-attribute-core-20261013/verify_evidence.py --elf /path/to/SO2GameSvrD.unpacked.elf`。

本轮实测 PASS：四个主函数 2500 B、两个包参考函数 746 B、862 条完整指令、9 个 helper 跳转/return、96 条额外语义见证、19 个 caller→helper 调用点、18 个表 DWORD、29 行 oracle、29/81 B 黄金包。

另把仅这份 verifier、source map、两份 TSV 复制到临时隔离目录，cwd 设置为 `/`，只给原 ELF 绝对路径，复算 PASS。分别破坏 oracle cache offset、golden 长度字节、source map 的一条指令，以及提供错误 ELF 时，四种情况均被拒绝。恢复后再复算 PASS。临时测试副本已清理，没有修改交付的 oracle/golden。

结论边界：静态语义审阅与独立 fixtures 可以支撑移植复核，不能单凭其通过证明候选 C# 行为等价。C# 编译、状态回归、原客户端互通、抓包、网络 ACK、owner/getter 副作用、并发/坏内存输入和完整 caller 生产链路均不是本复核的实测结果。
