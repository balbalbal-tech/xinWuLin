# slot1..6 原位 448 B caller 独立验收，2026-10-13

## 结论

**PASS：六个 additive caller 入口在声明的正常域通过 source-first 独立验证。** 全部 cache、五个物理 pair 和 `+0x1bc` BYTE count 使用同一 448 B backing；每一次真实 raw-source read 都能观察此前已提交的状态。原有六 caller API 保留、复测并核实际方法身份。

本轮的核心结果不是再次证明最终值相同：两个真实编译的延迟 copyback mutant 在所有选定病例中最终 448 B 都正确，却被下一次真实 source read 时的完整快照分别杀死 124 / 135 次。

本审阅只运行 Python 静态检查、独立数学模型和已记录 actual 比较，没有运行原 GS、指令仿真、SDK 或托管 production。托管编译/执行由实现方串行完成。没有操作 Host、NEW、Git 或 Library。

## 1. source-first 与可审计的 fixture 修订

- 原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。
- 先读组合就绪报告、六槽 CONTRACT/asm、六份原独立 oracle；六模型全部匹配其原 freeze。独立重算 3,045 个旧单调用病例。
- 六 readiness 目录中的 **4,047 条 asm、17,011 B**，逐条从该 ELF 的 PT_LOAD 地址映射核实际字节；未执行机器指令。
- v1 于 **19:33:15 UTC** 冻结，明确 `production_read_before_freeze=false`。
- 随后在独立 fixture 域自检时发现：12 个 slot5 repeat/reset 延伸在 stage4 遇到空 owner，应该放入 NEW 文件；另 1 个 full-reset 延伸触及旧输入中专为“不能二读”设置的 `POISON`，该 counterfactual 延伸没有 raw 来源。
- v2 于 **19:34:50 UTC** 完成。此时已经开始只读新 C#，因此 FREEZE 如实标 `production_read_before_freeze=true`；**尚未查看 production actual，不曾按 actual 改 expected**。12 行只改分类；1 行只排除生成的延伸，原单病例保留。每个保留病例的 raw 输入和全部 expected 快照不变。
- `FREEZE_v1.json`、`build_oracle_v1.py`、`v1_fixtures/`保留完整旧版本；四个 v1 gzip 已重新产生并证明 compressed/raw 双 hash 与原 freeze 全同。`REVISION_DIFF.json`逐条列出 13 个 ID、处理和原 stop 情况，`COVERAGE.json`列出所有其它旧 alias/非法 named-port 场景排除原因，没有静默丢病例。

最终四个 fixture 都是 gzip mtime=0，输入与 expected 分离。正常输入 235,456 B、expected 2,758,923 B；NEW 输入 219,848 B、expected 1,152,181 B。详细 compressed/raw 双 hash 在 `FREEZE.json`；raw 大约 503 MB，只在内存/streaming 中读取，没有落地大展开文件。

## 2. source adapter 与观察点

公开入口：`Recovered_InplaceAttributeCallers.Recovered_RunSlot1..6(Span<byte>, ulong npc, IRecovered_CheckerRawMemory)`。端口提供精确 `Read8/Read16/Read32/Read64`；本六槽实际使用 16/32/64 位，未伪造 BYTE source read。

输入只提供原始地址、读取位宽和 raw bits。owner 必须由真实 flag/index/GOT/global-pool/count/array/entry 链解析；没有注入预计算 owner 结果、折算值、helper 返回或 final state。slot1 原旧抽象缺的三类读取已在 source oracle 中显式补齐：

1. `GOT[0x1e8e4c8]` 与 `global+0x12a9e0` 都在 leaf 的负 index gate 之前。
2. signed index 非负且小于 signed count 后才读 pool 首 QWORD 和 `array+8*index`。
3. 保留解析出的 owner identity，后续 owner 字段不重新解析、不改读 checker bound-owner。

已核每槽细节：

- slot1：NPC null 原早退；完整 QWORD 比较/cache、三 pair；HP/mana dirty 二读；attr4→attr3各一次，11999 加法回绕和向零除12000，组合使用加法；signed BYTE/WORD 对 full32 的复发。
- slot2：八项 full32 cache、各自 dirty 二读；owner 结果不用，读取链仍保留；count 已满也先按源读取。
- slot3：DWORD 与 WORD 来源不互换；WORD 真实读取宽度和 caller sign extension；八项独立重读。
- slot4：signed WORD 对 full32；`9e<<8 + 9d` 32位回绕，判异后重读整组，不 mask、OR 或二次判同；没有 source null-NPC 成功门。
- slot5：属性一读保留；只有 owner 字段 dirty 二读。空 owner 到第四阶段才触及，前三阶段已提交 prefix 保留。
- slot6：空 owner 原 whole-slot return；6828/682c 两半分开读取、dirty 再读；signed /60 只有 32000 上限，最后属性一读；特例 1d→1c wire 顺序及 full32 cache/low16 单 pair。

Runner DTO 根本没有 expected 字段。每行只建立一次实际 byte[]；多 step 持续借用同一数组。raw-port 回调第一步从该实际 backing 拷出快照；每个调用前后也取完整视图，未从 expected 拼事件。未知/多余/缺失 tape read 单列为 mismatch，不能冒充正常 return 或 read fault。

## 3. 最终实际结果

`SOURCE_ACTUAL_REVIEW.json`：

- **8,810 正常病例 / 29,457 step / 20,642 真 caller 调用 / 238,945 真 source read**。
- 2,939 次外部 count-only drain 边界；2,938 次真实 partial reset 与 2,938 次真实 full reset。
- 每个正常 seed 的连续重复、drain 后再次访问、partial/full reset 链；另六条六槽共享 backing 的跨槽多轮序列。
- 所有 source read 前完整 448 B、每 step 前后完整状态、最终完整状态完全一致，比较 133,440,832 B 快照。

`NEW_GUARDS_ACTUAL_REVIEW.json`：

- **15,418 病例 / 15,460 step / 120,313 真 source read**。
- 15,295 个 reached-raw-read 异常截点，观察并保存真实已提交 prefix；99 个 guard 触发 step。
- 覆盖长短/空 view、count 6/127/128/255、missing memory port、1..3 原 NPC null 先于 NEW 验证、4..6 null NPC、slot5 stage4 null-owner 与 linked prefix。
- 比较 67,741,632 B 快照，全部一致。fault 是托管测试边界异常，不称为原 C++ 异常/非法指针 ABI。

合计比较 **201,182,464 B** 完整快照。20 B stale pending、`+1bd..1bf` padding、method table、slot、owner、vector header 和非目标 cache 均属于完整字节断言，不能被略去。helpers 内部没有 source 回调，其内部 cache/pair/BYTE 写序沿用前轮真实 PE/IL 的独立证明，本轮不伪报逐 machine-store 动态 trace。

## 4. 编译身份、helper 依赖和旧 API

`BUILD_IDENTITY_REVIEW.json`独立核过最终 9 条真实编译命令、163 个本地 framework reference、67 个 dependency 文件、每个源码/response/output hash、7 个 net8 runtimeconfig。使用显式 `/nostdlib+ /langversion:12 /nullable:enable /warnaserror+ /checked+ /optimize+ /deterministic+`。

**本阶段只证纯本地 Roslyn csc direct compile。标准 csproj/MSBuild/restore 未验。** 前轮 NuGet 路线被拒绝；此轮没有重试网络恢复，也不能把本地编译成功说成标准项目路线成功。

实际 PE/CLI MethodDef 检查：

- 新 11 个方法每条 offset/opcode/immediate/branch 与原始 method 字节绑定；59 处 helper call 都调用新的三参数 Span overload，无旧 ref-int caller 路径、ToArray/CopyTo、直接 state store 或未知写 primitive。
- 既有 **52 个 static 方法**在 baseline/candidate 间一致，只规范化实际 self-assembly 名称；没有把 opcode、offset、常数或目标方法差异忽略。
- 本次合并编译中的 **20 个 helper 方法**与已独立通过的 byte-helper 实际 DLL 完全一致（同样只规范化实际程序集身份）。helper source hash 也与已封版本一致。
- final C# SHA、每个 DLL/MVID 和完整调用目标都在机器可核报告中。

`LEGACY_API_REVIEW.json`对六旧 runner 最后复跑结果逐项独立核 frozen expected：**3,593 caller 调用、42,948 raw-source 事件**，包括旧 alias 顺序探针、linked/reset 场景。slot1/2保留完整事件视图，其余采用原 runner 的 compact digest，审阅者从完整 frozen expected 重算。六份完整报告也与此前独立验收的旧 actual 结构完全相同。slot3原 196,608 WORD 穷举/11 IL checks 与全部六旧额外断言亦实际重跑。

最终 caller DLL：

- SHA256 `544dcfbb473dde1d22fbada5d048603094ce5692ee9c1b899bf0d1ee04a29194`
- MVID `c2a3f9f6-b5de-4cdb-a251-c320a39a9a24`

helper 最初已从 `logs/production.dll`核验。期间已批准的精确可逆去重移除了该 raw 副本；最终复查依据 V132 recovery manifest 从正式 ZIP 精确 entry 解码到本 review 的 19,968 B 小副本。SHA仍为 `61a2d69020acff890341e5ac29c6005f2af11d5b7252c2beed31ecca35939a3a`，且与保留的正式 DLL.gz完全相同。见 `HELPER_ARCHIVE_RECOVERY.json`；没有重新编译替代证据。

## 5. 真实编译负例与 fail-closed

`NEGATIVE_REVIEW.json`独立核 12 份真实 mutant source、补丁、DLL/MVID、变动的实际方法体、编译源/输出 hash、原 frozen 行的精确子集、真正 actual 结果。全部杀死：

|负例|分叉病例|仅最终状态能否发现|
|---|---:|---|
|整个 448 B 到 slot 尾才 copyback|124|不能；191 case final 全同|
|独立 int32 count 到 slot 尾才 copyback|135|不能；207 case final 全同|
|count5 在入口直接退|18|不能|
|负 index 提前跳过 GOT/poolptr|2|不能|
|slot1 QWORD 错用 scalar helper|8|能|
|slot3 WORD load 扩成 DWORD|180|部分能|
|slot4 加法换 OR|4|部分能|
|slot4 略去整组 reread|65|部分能|
|slot5 whole-slot null-owner return|18|部分能|
|slot5 属性擅自二读|23|部分能|
|slot6 packed 两半共用 snapshot|217|部分能|
|slot6 null-owner 仍读末尾 attr|12|不能|

mutant 共用 response pathname 后被最终编译覆盖。本审阅没有把最终 rsp 冒充旧输入：依据各 mutant 已记录 sources/options 重建 rsp，并要求其 bytes/SHA 与当时 capture 完全一致，保存于 `reconstructed_mutant_response_files/`。

五个运行器故障负例：missing、hash mismatch、empty、duplicate、unknown op，均非零退出且核真正错误原因。missing 的 exact target 用 lstat确认不存在、无 dangling symlink；其余输入是确切 regular file。未以 symlink 失败制造测试通过。

mutants 后真实 production 已恢复，六旧 suite、两新完整 suite、IL dump 和身份检查均再次执行；最终 stable actual 两文件的 compressed/raw hash已重新核过。

## 6. 边界与下一步

本结果是隔离的六 caller 原位路径，不是十槽 dispatcher、slot0/7/9 adapter、slot7 relation binding、外层 scheduler、发送路由或真实客户端接线完成。count-only drain 是明确测试边界，不冒称完整 drain 流程；reset则调用真实已封核。

正常域要求 exact448 B、count0..5、稳定可读 source 对象、同步串行、无重入/并发/alias写入。NEW null-base/address-overflow保护不属于原 native 安全保证；本轮没有穷举每一种损坏指针/溢出组合。source flags/index/null gate允许的早退按原保留。

没有新增玩法解释、单位/业务枚举、未知属性映射或接线假设。后续组合可复用本路径，但仍须对完整外层时序、slot7 persistent arena、0x34/0x88及最终发送边界另做独立验证。
