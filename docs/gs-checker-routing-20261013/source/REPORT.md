# GS checker 外层与 0x34 路由：独立源契约和 oracle

## 结论与交付

**已闭合所需外层读取、whole owner resolver、原 0x34 构包/路由及 slot9 raw adapter 的源契约。可直接按本目录冻结输入做隔离实现和差分验证。** 本目录在冻结前没有读取候选 routing implementation、没有运行 SDK/原 ELF/CPU 仿真、没有修改生产文件或上传。这里的 PASS 是静态证据及独立 oracle 自检，不能替代真实候选执行。

- 原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 11 个最小原汇编片段，459 条机器字节行、1701 B，全部逐字节核对原 ELF，另核验 2 个 GOT relocation 与 5 项 slot9 默认全局值。
- 133 个完整 raw-memory 病例：107 稳定正常、13 变化 read-tape、13 NEW 边界。所有类别分开标记。
- 每次实际 raw-memory read 及 direct/AOI 边界都有完整 448 B checker 快照；最终也完整比较 448 B。
- `verify_oracle.py`：389 个检查通过，其中 44 个是手写的关键源路径、读取顺序或 packet 字节断言，其余是冻结重算、完整快照与只读约束。
- 最小接口/精确步骤在 `CONTRACT.json`，输入/actual 事件格式在 `FORMAT.md`。

## 1. 外层 checker 的精确读取

1. 直接从同一个 checker span 读 QWORD `+0x1a0`，向 raw port 请求 DWORD `owner+0x2fc`。按 signed32 判负；负时所有状态原样返回，pending 也保留。
2. 非负后重新从 checker 读 `+0x1a0`，再读 DWORD `freshOwner+0x178`；不能复用上一步 owner。
3. 读 QWORD `GOT[0x1e8e4c8]`，读 QWORD `[globalVariable+0x12a9e8]`，然后才进入 NPC pool leaf `0x4bb42e`。
4. leaf 先判 signed index<0；非负才读 signed DWORD `pool+8`；若 count<=index 返回空。否则依次读 `QWORD[pool]`、`QWORD[table+8*index]`。index0 允许；结果允许空。
5. NPC 为空时不调用 slot，不推进，也不清已有 count。有效 NPC identity 保留给本次 caller 和 builder。

`outer_rereads_bound_owner` 是显式变化探针：第一次 owner.link read 之后改变 checker owner，第二次解析必须选择不同 owner/NPC。它不是稳定正常域的一部分。正常域使用无副作用 raw-memory provider。

新增的重要完整性细节：checker 在 `0x52f90f` 每次读 `QWORD[GOT 0x1e8c9e8]`，`0x52f916` 以 LEA 加 `0x2950` 形成 command this，然后才进入 builder。self、后续会被过滤的 self、AOI 都会先发生此读。不能在 adapter 构造时抓取 this 或用 `globalVariable+...` 替代。

两个 GOT relocation 已静态核验：`1e8c9e8 -> g_GlobalFunction`，symbol value `0x210aec0`；`1e8e4c8 -> g_GlobalVariable`，symbol value `0x1f67ea0`；均 type6/addend0。这些只证明源链接身份，运行时仍必须逐次读取由 raw provider 提供的 pointer，不能把 symbol value 写死成所有对象身份。

## 2. 原 0x34 的构包和 self/AOI 分支

- count 在普通 drain 支持域为1..5；长度 `9+4*count`。opcode `0x34`、DWORD length−1、DWORD raw NPC ID、ordered `(type16,value16)`。
- 先读 `DWORD[N+8]`，再按原顺序复制活动 pairs。raw ID 不是 pool index，不做符号归一化、Host/client 翻译或去重。fixture 包含五项 full pairs、重复 type、0/0xffff/0x8000 值及各边界 DWORD ID。
- 构包在任何 self 资格判断之前；adapter 本身不推进 slot、不清 BYTE count、不碰 cache/剩余 pairs/padding。构包临时复制合法，不能把它和 caller state 延后 copyback 混淆。
- AOI 直接调用 **whole** `0x64844a(commandThis,sameNpc,mutablePacket,length,100)` 外部边界。无 self flag/owner/sender 读取。fixture 可以在此边界改 packet，并验证 checker 不被 alias 修改；不产生任何已恢复收件人列表。
- self：读 flag mask0x200；再执行 whole5ffb94，后者自行再读 flag。第一次 owner 为空则返；第一次 owner+178 **恰等于0** 才返，负值仍通过。
- 接着先读 fresh globalVariable、捕获 `global+0x130b20` sender，再做第二次 whole5ffb94。成功路径共3次 flag、2次 owner resolver。第二次 owner 不判空，第二次 owner+2fc 不判负；使用先前 sender 与本次 signed link 调用外部 direct 边界。
- sender 正常返回0或−1都不表示 drain 失败。真实正常 scheduler 随后仅清 `+0x1bc`；过滤不发送也仍正常清 count。provider/boundary 的 NEW throw 则只保留已发生前缀，不补 finally/rollback。

第二 owner 为空探针会请求 raw address `0x2fc`，再由测试 provider 抛 `NEW_UNMAPPED_READ`。这是安全的托管边界诊断，不声称 native 空指针会安全抛异常。给这个地址映射数据也不使原 null 对象合法。

## 3. whole owner 与 slot9

whole5ffb94 精确链为 fresh `Read32(N+138)&0x200`，非零才 `Read32(N+13c)` → `Read64(GOT1e8e4c8)` → `Read64(global+12a9e0)` → whole4d4f3c。同 NPC pool leaf 一样，negative index 在 leaf 内才截断，所以仍必须保留先前 GOT/global-pool read。

slot9 adapter 要调用已经恢复的实际 caller/helper；oracle 独立按原5317d4/5330c8 source 建模，不注入“预算差异/append成功”。初始 flag 非零就完整调用 whole resolver，结果即使空也被忽略；随后默认 index0..9 的 cache signed16 对 full32 getter；dirty 必二读，包括 count5 拒绝前。每次成功立即提交 cache/pair/native BYTE，下一次真实 source read 的448 B里看得到 prefix。

slot9 的 getter base401、selector base114、loop10、helper base114/inclusive limit10 只承诺原 ELF 初始默认值快照，不声称 mutable runtime globals 不变。caller 不运行helper允许的第11项。

## 4. 可比较范围与排除项

`builder34` 是直接进入64c262（command是传入 this）；`dispatch34` 加上 checker caller 的 globalFunction GOT read。`outer_gate` 只走前门；`tick_empty8`/`tick_slot9` 才通过真实空槽8或默认槽9并推进/drain。**没有拿任意 slot0..7 的 no-op 或预算 patch 来假冒真实组合。** 所有槽的整轮组装应另做源派生 caller 的真正执行。

raw read trace不伪造 checker span read、私有临时 packet store 或 x86 machine-store事件。绑定 owner 的重新读取和 packet 复制相对顺序由分开的变化探针揭示。`reference_constructed_packets` 只是未必可观察的参考构包结果，未进入 candidate observable differential；真实 send/AOI boundary packet 则必须逐字节相等。复用既有 encoder 不宣称 header 私有写入与原栈逐store时点等价。

没有恢复：AOI遍历/收件人/modifier-table绑定、最终sender/socket/网络交付、client消费、GS↔client资源翻译、Host/NEW32/36、任意method-table/member-pointer ABI、原ELF运行或CPU仿真。用户没有匹配层资源，这里不猜翻译、不提出资源询问。

## 5. 冻结文件与复验

给 actual harness 的唯一输入：`source.inputs.jsonl.gz`，133行，SHA256 `d91de126c4ae3cdf051ca597ad58946ff9a0faa175f0632eefedf6aa5363c7db`。

事后比较预期：`source.expected.jsonl.gz`，133行，SHA256 `4942f20d683bb460d9ec21fd29572105a37a84c887d622c9098f83315d609a91`。

完整oracle：`oracle-fixtures.json.gz`，SHA256 `33a51d0ce26e7bffe25d0ff7497f907ea948d177d63cea4b20d7940b6b1a5d73`；解压 SHA256 `e762a991ffb1cdba5936cd086ac9f122e73a8f297786cd3c8287dabdceeb2915`。

独立 source spec：`spec_oracle.py`，SHA256 `0b04b505383f6a090960280793d53b0454bab8f6223c7d31db90c5d9ff3bf452`。

复验命令：

```
PYTHONDONTWRITEBYTECODE=1 python gs-checker-routing-readiness-20261013/verify_static.py
PYTHONDONTWRITEBYTECODE=1 python gs-checker-routing-readiness-20261013/verify_oracle.py
```

`EVIDENCE.json` 包含原输入精确hash及asm原始路径；`STATIC_VERIFICATION.json` 包含每片段精确地址区间、文件hash与源machine-byte hash；`ORACLE_FREEZE.json` / `SPLIT_FREEZE.json` 冻结fixture身份；`MANIFEST.json` 列本目录交付文件身份。整体仅小型gzip/asm/报告，不复制原ELF。
