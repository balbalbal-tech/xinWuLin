# Slot4 源码契约独立静态复核

复核时间：2026-10-13 UTC。范围：本目录 CONTRACT.json、verify_static.py、九份 asm，以及原 gs-sync-static-20261013/SO2GameSvrD.unpacked.elf。

## 结论

没有发现所列核心 slot4 行为被解释错。源字节、完整函数边界、31 个 caller direct call、九项顺序、signed WORD 比较、复合属性、helper、partial reset 的核心结论一致。首次复核发现的两个契约/验收边界已由主任务修复，最终复验通过；它们从未推翻已经正确恢复的源行为。以下保留首次发现与修复记录。

只执行了 Python 静态验证器、readelf、objdump 和只读分析脚本；没有执行、加载执行或仿真原 ELF，没有 SDK / production / 上传操作。唯一新增交付文件为本报告。

首次复核版本（修复前）：

- ELF SHA-256：ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf
- CONTRACT.json SHA-256：76c90aa3254bb03e19c3ecb3164db6d04f46687c50e5ab6b2de87b97eb6035ce
- verify_static.py SHA-256：5ad7af60023584c3ffb20aa7d8ae79fa5057bb5d95be1fae8ea6265a27adfc2b

## 首次发现与修复状态

### 1. [已修复] 正常域缺少条件性 owner/global/pool 内存前提

CONTRACT.normal_domain 当前只写 valid readable NPC/checker、count 0..5、序列化调用及 helper 内不受外部修改。该定义不足以保证完整 caller 能正常完成：

- 0x530602 必定调用 flag getter，直接读取 NPC+0x138；没有 NPC null guard。
- flag 为真时，0x530617 调用 resolver。resolver 在 0x5ffba7 再读 flag。
- 第二次 flag 为真时，0x5ffbbf 读取 GOT/global，0x5ffbc6 解引用 global+0x12a9e0；这些访问即使 owner 最终不使用也不会省略。
- pool resolver 0x4d4f3c：index<0 返回 null；否则先读 pool+8。index>=signed capacity 返回 null；合法 index 再读 pool[0] 中的 pointer table，并返回 table[index]。没有 pool/table null guard。返回 owner 为 null 不会阻止后续九项。

建议把 normal_domain 补成：checker 需要相应可写存储；当两次 flag 判断进入 owner lookup 时，global 及实际访问到的 pool/table 存储必须有效；允许 owner resolver 返回 null，并明确该返回值不控制阶段执行。可增加 pool resolver 的 signed bounds 及 pointer-table 语义字段。owner_prelude.affects_stages=false 仅表示 owner 值不改变九项分支，不能解释成前置调用无内存依赖或不会 fault。

### 2. [已修复所报告关键缺口] 验证器确认了源证据，但没有验证完整 CONTRACT 声明的自洽性

verify_static.py:137–160 主要读取并验证 stages 的部分字段；:161 起以硬编码 anchors 验证源指令。很多宣称恢复出的 CONTRACT 字段没有参与断言，包括 npc_null_guard、composite.shift、helper.count_signed/success_return，以及 reset.partial 文本。这不是现有契约值错误，但未来契约修改可能通过同一 PASS。

已做纯内存 mutation probe，同时把以下 CONTRACT 内容改错：

- npc_null_guard = true
- helper.count_signed = false
- helper.success_return = 0
- composite.shift = 7
- reset.partial = "clears +0x104"

不写任何原交付文件，通过 mock Path.read_text 只替换内存读入值，重跑 main() 仍得到 PASS。

另一个同类缺口：:147 的 zip 未检查 call-site 列表长度；长度不足会静默略过缺失 site 的关联检查。全 caller call list 本身仍有独立验证，但 CONTRACT 的逐阶段 mapping 不一定完整。

建议：验证关键 CONTRACT 语义字段与 anchors/派生值一致；检查 compare/value call-site 列表长度；对 entry/end、helper target、owner-prelude、reset、完整 normal-domain 前提建立稳定结构化字段。保留现有“selected semantic anchors, not an automated proof”的范围声明，不应把 PASS 升格成完整解释或 production 行为证明。

## 逐项确认

1. 完整 caller 是 [0x5305e0,0x530a03)，捕获额外 0x530a03 NOP 到 0x530a04；符号大小 1059 与 FDE 一致。
2. owner local [rbp-0x18] 只有 0x5305f3 清零与 0x53061c 保存两次写入，没有读取；九项取值仍使用原 NPC。
3. 顺序为 selector 34/35/36/37/38/3d/3e/3f/4f，对应 index 12/13/14/15/16/(9e,9d)/1b/1a/e4，cache +f4/+f6/+f8/+fa/+fc/+fe/+100/+102/+104。
4. 九处 cache 都是 WORD load 后 movsx ebx,ax，以 sign-extended 32-bit 模式与 getter raw32 比较。没有低 16 位比较、unsigned WORD 比较或 clamp。
5. 每项 mismatch 都再次调用 getter，第二次结果才送 helper；composite 的比较轮与提交轮分别按 9e 再 9d 读取，分别做 32-bit SHL 8 与 LEA 加法，保留 wrap32。没有 byte mask，也不是 OR。
6. Getter 0x4d483a 使用 sign-extended 32-bit index，读取 [NPC+0x1c0+index*4] 的 DWORD，无 bounds check。
7. helper 0x5329b2 先比较 count 的 AL 与 4，使用 signed JLE。正常 count 0..4 接受，5 拒绝；raw 5..127 拒绝，raw 128..255 被当负数接受，负数域可能写到 pending 之前，不能当成正常容量行为。
8. 有效 selector 的 helper 成功写序是 cache low16 → pending type16 → pending value16 → byte count+1 → 返回 EAX=1。pending 起点 +0x1a8，元素四字节，五项到 +0x1bb。count+0x1bc 对 type/value/increment 分别重新读取；正常域下序列化前提足以固定其值。
9. capacity 失败与无效 selector 均返回 EAX=0，不修改 checker cache/pending/count。这里“不写”指 checker 状态，非否认函数栈写。
10. 阶段 1–8 helper 返回 0 即转公共 epilogue，保留此前成功写入；无 rollback。阶段 9 的 test/sete/test 后无条件跳 epilogue，不应从残留 RAX 推导统一 bool return。
11. 满 count 不会在 slot 入口提前退出：仍执行 owner prelude，并比较每个可达阶段；首次 mismatch 仍完成提交轮 getter，再由 helper 拒绝。相等阶段继续，helper 未被调用。
12. full reset 明确清九个 WORD；partial reset 清前八个 WORD，+0x104 未被任何更宽写入覆盖。partial 全函数没有调用，其所有写入均已检查，+0xa0、+0x1bc 和 pending pairs 也保持。

## 已运行验证

- python3 -B gs-slot4-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream：PASS。
- 从原 ELF 重新运行 objdump，逐条比较九个完整范围的 instruction address、bytes 和反汇编文本，忽略输入文件路径头：九个范围全匹配。
- 只在内存改变上述五个错误 CONTRACT 字段的否定探针：仍 PASS，确认发现 2 的覆盖边界。

补充 owner 条件域与关键 CONTRACT 一致性断言后，已重跑静态验证及否定探针，详见下面最终复验。没有改动原 ELF 或运行其代码。

## 最终复验：2026-10-13 17:51 UTC

最终版本：

- CONTRACT.json SHA-256：1dbf4e4b1a6efe9d81b9bbc3978d526d2f12fdaff74e34364908db1112f772b9
- verify_static.py SHA-256：81aad4ebccb06e1b0c86243bd199a872cc55e8f7096b3c08b941e349c1643ab0

修复核验：

1. normal_domain 已加入实际触达的 global/pool/selected entry array 可读条件；REPORT 对 signed index/count、条件访问及 owner null 的不影响阶段行为有完整说明。正常执行仍天然要求 helper 的目标 checker 字段可写。
2. validate_contract_metadata 已固定核对 owner/composite/helper/getter/reset 的关键元数据，以及入口/边界/npc_null_guard 等；逐阶段增加顺序、helper 目标、重读、写序、表达式断言。
3. 两轮 call-site 列表都在 zip 前检查长度。
4. --verify-upstream 再次 PASS。
5. 分别对先前五个错误字段做独立纯内存否定探针，五项全部被 AssertionError 拒绝；compare 和 value 的 call-site 列表分别截为空，两项也全部被拒绝。磁盘交付文件没有被探针改动。
6. REPORT 的 reset 地址和复合算术进制表达已修正；未发现新的实质语义错误。
7. 附加检查 ARITHMETIC_GOLDENS.json：12 项用独立整数乘法、模 2^32、low16 与符号扩展数学复算全部一致；SOURCE_SCENARIOS.json 实际为 215 项，与自报 count 一致。ORACLE_DESIGN 明确仅设计/输入计划，未把它们宣称为实现 oracle 或 production 运行通过。未逐项执行 215 项，因为尚无候选实现与可执行期望 trace。

最终结论：本次静态源契约复核没有未解决的实质错误。该结论仍严格限于源恢复、关键声明一致性和数学复算，不等于运行、仿真、production oracle 或 Host/NEW 集成验收。
