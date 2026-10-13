# Slot1 0x52fc68 candidate：独立限域审查

## 结论

**PASS：完整七项 slot1 隔离 caller 在已声明的有效、串行、count 0..5 输入域内，与本次原 ELF 静态契约一致。未发现需要修改生产代码的偏差。** 此结论不代表真实 Host/NEW 身份接线、native 并发或异常语义、网络发送、整服兼容性已经完成。

审查对象：`gs-slot1-caller-core-candidate-20261013/overlay/server/GS/Slot1AttributeCaller/Recovered_Slot1AttributeCaller.cs`，8203 B，SHA256：

`351b5727267c4a8507f007dcecf37e7086a6c79884113113c94e6f7c17045ec3`

审查过程只读候选 C#、原 ELF/asm、已冻结 helpers 和实施者运行日志；审查者没有运行 SDK、原 GS 或其仿真，也没有修改生产或测试代码。下述动态结论来自实施者已运行的 managed tests 及其实际记录，再由独立 Python 核对；不是审查者重复运行 SDK 的声明。

## 1. 独立 oracle 与实际结果

完整 source oracle 在读取新生产 C# **之前**已冻结，时间 `2026-10-13T17:21:57.655017+00:00`：

- `oracle/source_scenarios.json`：185 场景，177 个有效域注入源场景、8 个明确的 test-only cache 顺序探针；1596 个真实读取端口事件期望。
- Fixture SHA256 `c0501047f80db41ccc38fd8ca659814b637a7578f108ded0afbf92ff8fc5478f`。
- 生成器 SHA256 `a81fe23525d4af57b935e40a852af47da4e5cc36cd75b10f82e945dc6498d5ab`。
- `ORACLE_MANIFEST.json` SHA256 `4f99ae631d0d5e3802297a2e9b24f8307af1bab761be7e2679e55e29db631098`。
- 审查时重新核对全部 7 个冻结文件与 13 个源输入均未变化，并重新运行静态源码与确定性 oracle 验证：7 段、2308 B、84 条源指令锚点通过。

`FrozenOracle.cs` 的实际事件由真实 NPC / pool / owner 接口调用产生；实际对象仅消费 input streams，未从 expected.observable_reads 或 source_internal_trace 取实际观察值。每次回调快照使用真实 cache 数组、五个真实 pair struct、真实 ref count，再与初始模板的非映射字节组合为 448 B。不得把模板中这些未映射字节的保留描述为 caller 曾经触碰完整 native checker。

审查脚本 `implementation-review/verify_actual_results.py` 对 `logs/actual-slot1-results.json` 独立逐条复核：

- 185 场景 ID 无缺漏或重复。
- 1596 次实际 port/index/ordinal/raw32/raw64/signed-value/presence 全部与 frozen oracle 相等。
- 每个真实回调前的 448 B 状态、8 组注入操作后的状态、185 个最终 448 B 状态，逐字节及 SHA256 比较通过；cache、全部物理 pair、count 和 consumed key/count 均通过。
- 无内部 helper/cache-load/store 标签伪装成 actual。`source_internal_trace` 未被 runner 填进实际事件。
- fixture runner 使用必需普通方法，固定要求 185 场景；三个 JSON 文件均必须存在。空 fixture 和缺失 fixture 会失败。
- FixturePorts 中固定 owner A 的抽象不会单独证明复杂身份接线；额外 `injection-retains-owner-identity` 使用 distinct owner A/B，在后续 getter 时替换 pool entry，确认已解析 A 被保留、B 不被读。

实施日志 `build-and-test-01.log` 与变异恢复后的最终日志均报告 **261 cases / 229698 assertions，0 warnings / 0 errors**。261 包含 source oracle、数值与重访测试、test-only 顺序探针和 21 个 NEW 边界，不把全部 261 项都称为原 GS 等价场景。九个可编译语义变异全部被拒；三个缺 fixture 与一个空 fixture 负测也被拒。另有四项源码见证负测（copy-back 桥、丢失组合短路、缺 little-endian guard、误报 bool）被静态验证器拒绝；这四项没有被冒称 SDK 动态测试。最后恢复的生产 SHA 与上方一致。

## 2. 逐项源契约核对

|项目|源依据|候选核对|
|---|---|---|
|入口 / owner|0x52fc79..0x52fca8；0x5ffb94；0x4d4f3c|L53 在 NEW guard 前 null-NPC return；L57 与 L139 为独立两次 flag&0x200；signed index<0 先于 pool count；index0 可用；null entry 只跳 owner 项；owner 身份保留|
|64 位三 pair|0x52fcb5..0x52fce3；0x53326c|L60 先取 full64 cache，再第一次 source；判异后 L63 重读；L66 对原始 cache span 建 ref，L67 复用三 pair helper，无局部 copy-back|
|HP / mana|0x52fcf9..0x52fda5|L71..84 full32 cache/source 比较，判异重读，分别 0x13 和 0x17；无预先容量短路|
|owner DWORD|0x52fdc2..0x52fdec|L87..95 使用同一个已解析 owner，先 cache，再 source，异则重读；cache full32、wire low16|
|组合量|0x52fe10..0x52fea9|L99..107 attr4→attr3 各一次、先算后读 cache；signed BYTE 比较；`||` 保留首项不等即不读第二 cache 的源码短路；组合用 ADD|
|末尾 WORD|0x52febf..0x52ff6f|L110..124 signed WORD 扩展后与 full DWORD 比较；未把来源先截窄；判异再次读；0x40 与 0x41 全部实现|
|返回 / 容量|前六 helper 后的 conditional branch；0x52ff74..0x52ff93|前六 helper 正常返回0后立刻结束并保留前缀；第七 helper 正常返回后两种码都结束；API 为 void，不解释 native 遗留 RAX 为 bool|

没有给 count5 加“无事可做”早退。它仍执行 owner 与来源读取，判异后才由原 helper 拒绝。三个/两个/一个 pair 的正常接受 count 分别为 0..1、0..2、0..4。失败项保持原 cache/pairs/count，先前成功项不回滚。测试也保留原来的可能饥饿：每访从 QWORD 起，连续新 QWORD 可使后续 HP 双 pair 每次都被 strict spare 规则挡住，没有发明公平轮转。

`Recovered_Quantize12000` 的 `unchecked((int)(rawValue+11999u))/12000` 先 32 位回绕、再向零整除，符合源有符号乘法/移位式。全 signed32 等价已有源证明：`0x057619f1*12000=2^40+224`，误差小于最小非零余数步长。200000 随机值测试只是补充，并非该全域证明的替代。组合 `(q4<<8)+q3` 保留负低项借位；窄 cache 导致的重复追加不被“正常化”。

## 3. Helper 复用与写入顺序的证明边界

11 个 helper/项目/旧测试依赖的实际副本，已逐文件对照其原候选 MANIFEST 与源文件验证一致。三 pair helper仍为 SHA `679cfc5eac9df868935de38be1a194f5f60047a819de37d98d2773af54c18900`；scalar helper仍为 SHA `ce7c0340bd2ea66307c73fc12a5f2dce14f8843578eb1e33b82ada38b88e7574`。

三 pair 采用 little-endian 原 span 的直接 ref，保留 helper 的逻辑顺序“full cache→pair/count→pair/count→pair/count”。双 pair helper仍为“high pair/count→cache→low pair/count”；单 pair为“cache→pair/count”；combo cache仍先 +bc 后 +bd。没有重新实现 helper 或把 0x531ff6/0x0f 的旧双 pair 误接为 QWORD 三 pair。

这里的内部写入顺序由 C# 源码、ref 参数传递和未变 helper 支撑。真实读取回调能观测 helper 正常返回后的整体状态，不能动态观测 helper 内部每一个机器 store；本次没有为测试加 observer，也没有声称已证明 JIT WORD 粒度、原生寄存器状态、跨线程排序或 native 原子性。组合第二 cache load 的短路同样由源码语义静态核对，不捏造动态 load 事件。

## 4. NEW 边界和仍未闭合的接线

- count/storage/alias/platform guards、可达时 null pool 异常均为 NEW managed 政策。little-endian 当前环境中的非对齐 8 B 视图有实际测试；big-endian guard 只有静态检查，未在异构机器执行。
- source callback 抛异常时，本实现传播原异常并保留已完成前缀；这只是 NEW 注入边界测试。不能据此声称原 GS C++ 异常、非法地址、线程故障或非返回路径行为等价。
- 8 个冻结 alias 探针和额外注入测试刻意在回调里改 cache/owner entry，只用于辨认语言级读取顺序或身份保持，不扩张为 supported normal-domain 并发/重入契约。
- 源层 getter 地址、顺序、值宽度、owner signed pool lookup 已闭合；真实 NEW 的 NPC / owner / pool 身份来源、GS↔jian2Code 翻译、属性数组映射与有效存储所有权仍未接线。接口为显式注入原始读取，测试数据不冒充真实业务 getter。
- 本候选不推进 slot、不清 pending、不编码、不发送。scheduler/drain、socket flush 和真实调用接入仍应各自有证据。

## 5. 可复核材料与范围

- 审查哈希、实际 trace/state 比较及依赖一致性结果：`implementation-review/VERIFICATION_RESULT.json`。
- 只读复核脚本：`implementation-review/verify_actual_results.py`。
- 对照源码：`REPORT.md`、`CONTRACT.json`、`SOURCE_ANCHORS.json` 与 `asm/`。
- 原 source oracle 保持冻结；本 review 和复核输出置于 oracle 目录外。

候选 overlay 的 9 个生产/测试/fixture 文件与实际 verification-tree 文件完全一致；六个 assets 文件的 package source 均为空/缺省空，package count 为0，只有本地 project/BCL。此项证明所检查的离线输入，不把它扩大成对 SDK 历史或外部网络的未记录声明。

证据打包问题已收尾：`evidence/oracle/` 的冻结 8 文件已逐字节对照原件通过，原 manifest 完整可核验。为适应发布目录的路径，另存 `verify_oracle_relocated.py`；审查者核对它仅增加输入路径参数，并在该发布目录运行静态/确定性 oracle 验证通过。原始 verifier/生成器/fixture 均保留冻结字节。无待修复的审查阻断项。
