# GS slot7 关系同步：独立逻辑就绪性

## 结论

**可实施独立的 slot7 caller + 名称查 record + 两 record 求值 + 名称 hash；不能据此宣称完整游戏关系系统或 GS↔client 接线恢复。** 本轮已经追入求值本体及两个有序容器，关系值不需要、也不允许以占位 getter/stub 代替。最小实现的输入必须是明确的 record/name-index/pool/override/clock 状态；完整状态生产者、订阅生命周期及真实网络适配仍是未闭合边界。

重要修正：`0x96a358` 会在读取关系时**删除到期 override**，因此不是无副作用 getter。即使得到的关系与 cache 相同而不发包，删除仍已发生。slot7 既不写 pending pair，也不限制每次最多五个关系包。

所有证据均来自原 ELF 静态字节，未执行或仿真 GS，没有 production、SDK、Host、NEW32/36、Git 或 Library 操作。工作输出仅在本目录。ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。

31 段局部反汇编共 3,833 字节、1,197 条指令；100 个调用点、59 个关键见证及 9 份旧来源已逐字节核验。最近符号加偏移只作 objdump 显示，不能当作相关函数的真实业务名称。

## 1. 正常域与入口资格

- `rdi=checker`，`rsi=NPC`。caller `0x53159a..0x5317c5` 保存 NPC 参数但从未使用它，不读取 NPC 身份、player flag、NPCID、坐标或属性。
- `checker` 必须有效；本 caller 在 `0x5315b9` 明确检查 `checker+0x1a0` owner 是否为空。空则正常返回。这个 null guard 与外层 scheduler 入口不同，不能互相套用。
- owner 非空后在 `0x5315ca/5d2` 读 signed32 `owner+0x2fc`，小于零即返回。
- link 非负后在 `0x5315d8..5e9` 检查全局 sender `global+0x130b20`；为空即返回。
- 三个 gate 顺序严格是 owner → link → sender。前一 gate 失败不进入后一读取，不初始化 iterator，不查 record，不改 cache/override，不发包。
- `global` 经 GOT `0x1e8e4c8` 的 `R_X86_64_GLOB_DAT g_GlobalVariable` 得到，符号 VA `0x1f67ea0`；不是把 GOT 槽字节误当作最终对象地址。
- 正常状态要求全局对象、有效 owner、sender、entry 容器、name-index、pool、records 和 override map 在本次串行调用期间有效，无并发、重入、悬空指针或结构篡改。源在发送前重读 owner/link/sender，但**没有再次判空/判负**。因此不能把任意 callback 期间撤销 owner/sender 也承诺为安全域。

## 2. entry 容器、读取及完整迭代次序

`checker+0x150` 是三指针连续存储容器：begin、finish、capacity_end 分别位于 `+0x150/+0x158/+0x160`。slot7 只用 begin/finish，不用 capacity。iterator `0x539342` 每次加 `0x84`，entry 布局是：

|entry 偏移|来源已证含义|
|---|---|
|+0x00..+0x3f|左 NUL 终止名称存储，64 B|
|+0x40..+0x7f|右 NUL 终止名称存储，64 B|
|+0x80..+0x83|signed32 关系 cache|

名称性质来自 `0x5391ba` 的两次 `strcpy` 与现有注册/注销入口的 `strcmp`，不是从两个 32 位 wire 字段猜出的业务名。constructor **没有长度检查**；安全正常域要求每个名称至多 63 个非 NUL 字节，再跟 NUL。hash 与 strcmp 本体都无 64 B 截断。NEW 若拒绝过长/无 NUL 输入，是应明确记录的边界保护，不能声称原码已安全拒绝。

来源复用：构造/reset 已证 begin/finish/capacity 初始化和 reset 仅 `finish=begin`；旧字节、分配区保留。注册 `0x5312c8` 对有序名称对判重，命中置 cache=0，否则构造并 append；注销 `0x5314a4` 找到有序对后置 cache=-1，不移除 entry。本轮仅以它们确认名称、cache 标记和容器语义，不声称订阅上游触发条件完整恢复。

每次 slot7：

1. gates 全过，读取 begin 一次。
2. 在每轮条件处重新读 finish；比较 iterator != finish（不是 `<`，也没有计数上限）。正常空容器可 begin=finish=null。
3. 读取 entry+0x80；只处理 signed32 非负项。所有高位为 1 的 cache 值都跳过，不查名称、不求值、不发包。
4. 先调用 `lookup(global+0x172cf0, entry+0)`，再调用 `lookup(..., entry+0x40)`。**左 lookup 返回 null 也仍进行右 lookup**。
5. 两指针均非空才调用 `evaluate(global+0x1a2fb0, leftRecord, rightRecord)`。任一缺失，或 evaluate 返回 raw32 零，最终值统一为 1。任意非零值原样保留，不做枚举检查、符号钳制或 mask。
6. 再次读取 cache，比较完整 32 位值。相等只跳过 cache/packet/send；求值阶段已发生的 override erase 不回滚。
7. 不等则先写 cache，再逐字段构造并立即发 13 B 0x88，见第 5 节。
8. sender 正常返回后、或本 entry 未发包，iterator +=132；返回第 2 步。不是排序后的键序、不是按变化数量的批次，没有五项容量门或 slot 内断点游标。

负关系输出特别重要：若 evaluate 得到 `0x80000000..0xffffffff`，本轮原样 cache/发送；下一次访问时该 entry 的负 cache gate 会跳过它。不能擅自归一成 1、过滤负关系或持续重算负项。

## 3. 名称到 record：`0x96324c`

本轮已追入整个 find/比较/pool 链；无需以 `ResolveRecord` 黑盒解释关键语义。

- record manager = global+0x172cf0。
- manager+0x28 是 name-index RB tree。key 是 NUL 终止 `char*` 指向的字节内容，mapped value 是 signed32 pool index；node payload 位于 node+0x20，index 为 payload+8。
- comparator `0x96921e` 调 `strcmp(left,right)`，结果 `>0` 为 true。因此树是反向字节字典序，不是指针排序、hash 排序、语言排序或忽略大小写。strcmp 比较按 unsigned 字节；**这个符号性与 hash 使用 signed 字节不同**。
- find `0x969a72` / lower_bound `0x969ebc` 在有效树上取得内容相等的 entry，未命中返回 end。记录 name-index 根 `tree+0x10`、header/end `tree+8`、left `node+0x10`、right `node+0x18`，没有神秘外部比较器。
- 未找到返回 null。找到则读 mapped index，进入 `0x96322a → 0x9693c0`：先 `index<0` 返回 null；否则读 signed32 manager+8 的 pool limit，`index>=limit` 返回 null；合法则从 `*(manager+0)+8*index` 读 record 指针，结果本身也可 null。
- 上述 lookup 不写状态。name-index 内没有关系值，wire hash 也没有用于此 lookup。NEW 不能用 hash32 作为唯一名称身份，否则碰撞会改变查找。
- 正常逻辑模型可用“按完整 NUL 前缀字节相等的唯一键 map + index→opaque record handle pool”表示，勿把名表 index 当 record+0x0c 字段或 wire key。

## 4. 两 record 求值：`0x96a358`

本体 312 B (`0x96a358..0x96a48f`) 已完整闭合到所调用的普通 record 字段 getter、有序表查找及 erase。它不是完整游戏关系状态生产算法。

1. 返回值初始为 0。任一 record=null 返回 0；slot7 自己只在二者均非空时调用，但独立 evaluator 本体有此 null 分支。
2. 两个 record **指针相同**立即返回 4。不是比较名称、pool index 或 record+0x0c 相等，也不查 override、更不清理到期项。
3. 按顺序读左、右 record 的 DWORD +0x0c（getter `0x4b9edc`），保留完整 raw32。`0x96a6e6` 使用 signed32 比较选 max/min，然后计算：

   `key = uint32((uint32(signedMax) << 16) + uint32(signedMin))`

   加法和左移均按 32 位环绕。**没有先把两个字段 mask 成16位**；字段的实际业务取值范围未恢复。正常数学契约可以覆盖全部 raw32 位模式，但不声称全部都是合法游戏配置。例 `(0,65536)` 与 `(0,0)` 均形成 key=0；不同 record 不因这个碰撞变成“同指针”。
4. relation manager = global+0x1a2fb0；manager 首 QWORD 是 signed64 clock-like 原始比较值（单位及更新源未证）。manager+8 是 override RB tree，key 按 uint32 `<` 比较（`0x45d3a8 setb`）。payload=node+0x20；key 在+0，value32在+8，expiry64在+0x10。
5. 未命中 override，读取**左** record+0x78 DWORD，原样返回（getter `0x95d242`）。虽然组合键对左右对称，默认回退是有方向的；反向两个 entry 的值可以不同。
6. 命中先读 expiry。expiry=0 时永久生效，**不读取 clock**。非零时再次读 expiry，然后读 manager 首 QWORD；有符号 64 位 `expiry>clock` 时生效。生效返回 override.value32，原样包括 0 或负位模式。
7. 若非零 expiry<=clock，先 `0x970560 → 0x97073a` erase 此节点，再读左 record+0x78 返回。erase 调标准库 `_Rb_tree_rebalance_for_erase`、销毁/释放返回节点，然后将 tree+0x28 节点数减1。value payload 的 destructor 最终为空；allocator 进入 `operator delete[] 0x13543c0`。这些是明确的库/分配器边界，本报告不重建红黑树旋转或 tcmalloc 内部。

不允许：把 expiry==clock 当有效；按 unsigned64 比期限；每次求值先清全表；同指针也强查 override；统一返回固定 camp value；缓存求值结果使第二个 entry 看不到第一个 entry 的 erase；遗漏 value=0 由 caller 再归一为1的层次。

## 5. 名称 hash、13 B 构包与发送

### 名称 hash `0xf566e9..0xf5676e`

从传入地址开始扫描到第一个 NUL，不 include NUL，不 casefold，不解码 Unicode/GBK，不截断为64。输入必须按原存储字节给出；本轮没有恢复 GS↔client 名称编码转换。

令 `h=0`；第 i 个非零字节（i从0开始）先转 signed8：

1. `s = uint32(h + int8(byte) * (i+1))`
2. 若 **unsigned** `s>=0x8000000b`，减 `0x8000000b` 一次；否则不减
3. `h = uint32(-17*s)`
4. 结束返回 `h XOR 0x12345678`

不能换成常规 signed 取模、逐步大整数模、unsigned-byte hash 或通用字符串 hash。空名称 hash 为 `0x12345678`。非NUL字节串 `01f0` 与 `0301` 同为 `0x92345584`，但 name-index 必须仍区分它们（oracle已覆盖）。正常 entry 名长度<=63，i不会溢出；hash原函数没有长度/空指针保护。

### 0x88 是 caller 栈上直接构造，没有另一 builder

|packet 偏移/宽度|精确写入|源地址|
|---|---|---|
|+0 / BYTE|0x88|0x5316fa|
|+1 / DWORD LE|hash(entry+0)|call 0x53170d，store 0x531712|
|+5 / DWORD LE|hash(entry+0x40)|call 0x531728，store 0x53172d|
|+9 / DWORD LE|**此时重读** entry+0x80|read 0x53173c，store 0x531742|

顺序是 `write cache @0x5316f4 → opcode → left hash/store → right hash/store → reread cache/store → reread sender → reread owner → reread link → sender(link,packet,13)`。13 B 每个字节均有明确 store；没有猜测 padding、3个DWORD业务枚举、包长头、NPCID、序号或revision。

发送点 `0x531772`：全局 sender 为 `global+0x130b20`，目标 link 为当时的 checker.owner+0x2fc。没有 AOI/self 分支，也没有独立 route selector；这里仅能命名为“按 checker owner link 的直接 sender 调用”。原 sender安装、通道聚合、socket flush、客户端消费与送达仍属外部链。

sender 的返回寄存器不被检查，下一指令直接进入 iterator 递增路径。返回 0、1、-1 或其他值，只要正常返回，本项 cache 不回滚、后续entry照常处理。没有 ACK、失败补发、待发pair或重试位。相同状态下下一轮cache相等便不重发；这不能提升为网络已送达保证。

抛异常、fault、非局部退出、进程终止、不返回不能归类为“返回失败”。源码没有本 caller 的 catch/finally/补偿；不得给异常自动清/回滚后仍宣称原语义。

## 6. 最小可信实作接口

建议独立模块包含以下真实逻辑（名称仅建议，不是原符号名）：

- `RelationEntry { LeftNameBytes[64], RightNameBytes[64], CachedRaw32 }`，按容器存储序保留；NUL前缀字节相等，保留左右。
- `RecordStore { NameIndex: exact byte-name→signed index, PoolLimitSigned32, Pool: index→nullable OpaqueRecordHandle, Records: handle→{KeyFieldRaw32,DefaultRelationRaw32} }`。同 handle 精确保留源指针 identity；不同 handle即使字段相等也不可合并。
- `RelationState { ClockSigned64, Overrides: uint32 key→{ValueRaw32,ExpirySigned64} }`。到期删除必须实际提交，不是测试桩回传一个标量关系。
- `CheckerRelationState { OptionalOwner, OrderedEntries }`，owner 至少含 signed32 link；slot/pending存在同一checker时此模块不改它们。
- `ResolveRecordByName`、`EvaluateRelation`、`HashNameBytes`、`Encode88` 都应实作本报告算法，不公开“给一个已经求好的关系值”作为唯一 API。
- 同步编排 `CheckSlot7(state, recordStore, relationState, senderBoundary)` 在真实顺序读取/比较/写入/发送；senderBoundary接受 link与精确13B，不向核心提供成功/ACK布尔值。若底层有返回码，adapter丢弃它。sender测试替身仅用于测试，真实Host接线继续缺证。

可以将 owner/sender 读取暴露成明确的按需边界，让测试证明先 gate 再遍历、发送前重读，不能预生成所有关系/所有 packet 后一次性发。普通安全域可冻结容器形状、名称和身份，不需要仿真原始指针或std::map节点；这是一份**逻辑状态等价**契约，不保证相同分配器、地址或每次树节点读取次数。

与已证 scheduler组合时：0x88逐项发送发生在当前slot7函数返回前；随后外层推进7→8，之后才按现有pending通用drain。slot7不修改count/pair，已有pending仍能被外层self drain。绝不能把它包装成任意pair列表，或推迟0x88到0x34之后。

## 7. 精确缺口与完成标准

可直接实施的边界：上述正常串行/稳定状态域内 caller、名称查record、完整求值分支/到期删除、名称hash、13B编码、sender正常返回后控制流。本轮不再将它们笼统列为未知。

仍未闭合的复杂上游和接线：

1. record+0x0c 与+0x78 的所有写入/初始化、真实业务名和有效enum域；record创建/销毁与pool复用、名称注册/重命名/删除如何保持一致。
2. override table 初始化、所有插入/替换/移除入口、clock字段的生产者/时间单位及更新节奏。不能凭此加入毫秒或帧率。
3. entry订阅/注销的全部上游、玩家/角色切换时订阅重建、`strcpy`上游长度约束与名称编码。现有reset/注册/注销局部证据不足以宣布全生命周期闭合。
4. NEW opaque handle与原record指针 identity、玩家owner/link、名字字节编码及实际sender的映射；原GS↔client翻译层仍缺证，不请求额外用户资源、不接Host/NEW32/36。
5. ABI损坏、非法容器、无NUL越界、并发/重入、异常/分配器失败/网络真实送达。公开API防护应单列NEW差异，不冒充原代码的拒绝分支。

后续实施完成应提供无Host测试：219场景全部匹配 cache/override/pending/slot/13B与关键操作序；覆盖sender正常0/1/其他、重复entry、先到期删表后下一entry读取、左miss仍右lookup、same identity绕过override、hash高位字节、signed32 pair排序与无16位mask、signed64 expiry边界。若只有一个注入预计算关系值的caller测试，不能算本契约完成。

## 8. 文件与核验

- `EVIDENCE.json`、`asm/`、`RELOCATIONS.txt`：31局部范围、源/asm哈希、100调用点、GOT与库符号。全部源调用均落入已捕获范围或明确边界：sender、allocator `0x13543c0`、异常展开`0x44b828`；PLT跳转另外归于命名库函数。
- `INPUTS.json`：旧slot7/0x88与helper/init输入精确hash。
- `CONTRACT.json`：机器可读的最小输入、算法、字段布局、允许状态效果和外部缺口。
- `verify_static.py`：只读逐源字节/指令覆盖/分支见证复核。
- `oracle/source_model.py`：本轮人工从静态指令导出的测试模型，包含实际lookup/evaluator/hash；不是GS执行/指令仿真，不可当生产模块。
- `oracle/scenarios.json`、`expected.json.gz`：219场景/401次调用、1,280名称hash向量、121 pair-key向量。gzip固定mtime=0；压缩32,604B，展开452,506B。双hash见 `ORACLE_MANIFEST.json`。
- `oracle/verify_oracle.py`：另写的算术/最终状态参考算法与source模型复核，并检查提交cache→hash→发送→iterator的序；1,620项参考检查PASS。这是静态衍生oracle，不是原GS动态差分或独立第三方评审。

复算（不运行原ELF）：

```
python3 gs-slot7-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf
python3 gs-slot7-readiness-20261013/oracle/verify_oracle.py
```
