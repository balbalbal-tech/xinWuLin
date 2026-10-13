# Slot7 production 独立审查

结论：**PASS，可封存隔离核心。** 结论仅覆盖有效、稳定、串行逻辑状态域；完整上游关系系统、Host、NEW32/36、真实网络与GS↔client翻译仍未恢复。

## 实际核验

- 人工逐段核生产 `Recovered_Slot7RelationCaller.cs` 与冻结source契约，确认真实名称lookup/pool/evaluator/override删除/hash/13B编码，不依赖预计算关系stub。
- 审查方独立Python程序读取实际C#输出，逐案对被冻结静态oracle：219场景、401次调用、1,280名称hash和121组合key向量全部匹配；冻结source 52文件hash全部保持不变。
- 另核192个真实sender瞬间观察：当前cache已提交、后续entry尚未提前提交、override删除可见、slot/pending保留；真实route调用序列、完整64B名字存储和全部实际override rows全部匹配。
- C#最终输出：12个额外探针、7个NEW guard、3,005个断言；两项目最终编译0警告/0错误，离线assets无package source、无package依赖。
- 56个编译成功的语义负例（48主组+8环绕/顺序组）全部拒绝；审查方逐项交叉核build成功、test失败、首条错误和mutated source hash。生产源码恢复后与正式overlay逐字节一致，最终实际输出再次独立复核PASS。
- 六个冻结fixture故障（scenarios与expected各missing/empty/truncated）均拒绝；健康同构真实副本先完整PASS，每条失败明确命中预期目标。
- 审查方actual-output校验器另拒绝10种输出破坏，包括尾项遗漏、重复ID、错误packet、真实sender cache/route错误、向量遗漏/错误、丢erase、隐藏新增override、隐藏真实name损坏。

## 关键约束保留

1. hash为signed8参与uint32环绕、unsigned阈值单减、乘-17、XOR；NUL字节终止。不同名字的相同hash不能合并身份。
2. pair按signed32排序，uint32左移加法，不mask16、不用OR；溢出环绕在checked项目中也由显式unchecked保留。
3. 同record opaque identity先返回4，跳过override；缺record/零求值由caller归一1；非零负结果本次缓存/发包，下一次因负cache跳过。
4. expiry=0不读clock，非零expiry重读、signed64严格`>`；到期先删除再读左fallback，即使最终无packet删除仍保留。
5. 两边lookup顺序保持，左miss仍查右；owner/link/sender门、发送前sender/owner/link重读、ordered entry即时提交/发送、无五项包数限制保持。
6. 0x88精确13B：opcode+两个名称hash+cache再读取值；cache先写，正常sender返回码不控制回滚、重试或停止。slot/pending不写。

## 审查发现与修复

- 初版测试After以原Input名字和原override key集合序列化，可能遮蔽错误构造名或新增node。已修为实际64B构造核验、禁止额外key断言，并输出全实际name/override状态；独立校验器已直接复核这些字段。
- 初版fixture坏样本用symlink复用未改文件，六条错误均停在无关CONTRACT.json，不能证明目标fixture拒绝。审查拦截该假阳性；最终改真实字节副本，健康控制先PASS，六项错误逐条命中目标路径。初次结果不计入最终PASS。
- 冻结来源中的两份历史辅助asm不计入EVIDENCE.json的31正式完整范围，细节见SOURCE_REVIEW.md；未修改冻结证据以迎合production。

## NEW差异和边界

详见SOURCE_REVIEW.md。托管null/无NUL/长度/重复名/物理pool保护是NEW措施；托管容器、opaque identity替代有效原树/指针，是逻辑等价而非原内存布局/allocator等价。Observer仅诊断，不能提供关系/hash/packet；修改cache、expiry、finish或route的诊断探针，以及抛sender异常，都明确在稳定正常域之外，不是任意原GS重入/异常安全证明。

审查员没有运行SDK、原ELF或指令仿真，没有修改production/Host/NEW32/36，没有Git或Library操作。SDK编译与执行由唯一获分配SDK的实施worker完成；本审查独立检查其真实产物、日志与源码。

## 最终身份

- Production CS SHA256：`a8782d1d986c8286a054d54aec4e745e71a658da9e4db788ecbeffd78c0ffa5d`
- 冻结readiness MANIFEST SHA256：`8558b92edbcfa19c5b41acff81f1bbb57fea8a33d4b3d930c14d161f15c0881b`
- 实际输出gzip SHA256：`0efc2bd73abcc95041a3ce4efb2123a29c955294e99d3aa4772737e694179e9c`
- 实际输出展开SHA256：`fa3170a655d0bd7f730ff88d36ae5b13a4aaffed410448592f9ffa705a9bd883`

独立复算可运行review/verify_actual.py，传`--source-directory`指向同一docs下source，`--actual`指向本包实际输出gzip。该程序无需SDK，也不运行原GS。
