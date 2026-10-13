# Slot7 隔离实作源码独立复核

审查范围：`gs-slot7-caller-core-candidate-20261013/overlay/server/GS/Slot7RelationCaller/Recovered_Slot7RelationCaller.cs` 与独立测试出口。未操作SDK、原GS、Git、Library或production写入；冻结readiness/source/oracle保持原hash。

## 源码结论

正常、有效、稳定、串行逻辑状态域内未见阻断性语义错误。原红黑树节点布局/分配器/全部物理读次数不在此实现声称的等价范围。

- NameIndex以NUL前缀原字节的Hex字符串作无损唯一键，采用Ordinal equality；不是wire hash，也不对名称字节casefold。`ToLowerInvariant()`只作用于诊断用hex文本，不改变名字身份。
- `ResolveRecordByName`确实查表、取signed index、先负数拒绝、再signed pool limit拒绝、再读pool nullable handle，没有预计算关系getter。pool合法index但缺实际数组存储时抛异常是NEW保护。
- nullable ulong仅作为opaque record identity；同handle走返回4分支，不以名称hash、pool索引、record字段或业务枚举代替指针身份。Host到此handle映射未声称恢复。
- `PairKey`在显式unchecked域中按int32比较两uint输入，再uint32左移16加法；没有low16 mask，也没有以OR替加法。项目checked开启不改变本公式。
- `EvaluateRelation`读取真实record+0x0c字段；在uint-key map内查override。expiry=0跳过clock；非零expiry重读后按long比较。到期真实`Remove(key)`先于读取左record+0x78 fallback，且在caller cache判同之前发生。负/零结果不在evaluator擅自修改。
- `HashNameBytes`明确sbyte转换、uint32环绕、unsigned阈值0x8000000b、单次减法、乘-17、末尾XOR；NUL后不参与。高位字节、第一NUL、碰撞区分受冻结向量覆盖。
- `CheckSlot7`owner/link/sender门按源顺序短路；Entries按存储序遍历，每轮读Count；负cache跳过；左lookup缺失仍查右；只在两个record均非空时求值，缺失或zero统一1。
- cache先完整写入，packet逐项即时编码0x88/+1左hash/+5右hash/+9此时重读cache，再真正重读sender/owner/link，发送正常返回码只诊断不参与逻辑。caller不写slot/pending，也没有五项上限或延迟批发。
- 全生产模块不引用Host、Godot、socket、SDK包装、NEW32/36或原ELF。实际sender仍由外部边界提供，没有伪造网络送达。

## 测试出口盲点修复

审查指出两点：After最初克隆Input名称、只枚举初始override keys，可能遮蔽错误构造的名称或意外插入的关系节点。作者已增加：

1. constructor实际64B左右name storage逐字节匹配输入构造；
2. After断言不存在意外新增key；
3. actual额外输出全部真实override row、真实name storage。

审查方`verify_actual.py`独立消费上述真实字段，与冻结输入/预期比对，未把诊断observer自报结果当唯一证据；还独立核192个真实sender状态快照与所有route读取调用。

## NEW保护与表达差异

- 管理对象null参数、无NUL哈希输入、无NUL/过长entry输入、重复NUL前缀名称索引、合法逻辑index却无物理pool存储：NEW托管异常/参数保护，非原GS已证安全拒绝。
- name64初始化/拷贝由托管数组实现，API要求显式NUL且输入<=64B；不复刻原strcpy越界、未初始化tail或损坏内存。
- 原树/指针由有效逻辑容器和opaque handle表达；字节查找相等、key计算、删除顺序可等价，不承诺树旋转、malloc地址、节点探测次数。
- Optional observer只诊断，不提供关系、hash、编码或状态计算。正常域要求observer不重入、不改状态、正常返回。测试中的observer变更cache/expiry/fallback、route换owner以及抛sender异常被明确标为NEW诊断/异常政策刻画，不扩大为原GS任意异常/重入等价。
- 原NPC形参只保存未读，新API省略它。完整原订阅/record生产者、时钟生产者/单位、真实sender/编码/GS↔client翻译仍未恢复。

## 冻结证据使用说明

正式完整反汇编以`EVIDENCE.json.ranges`的31段为准。冻结包另有早期`record_getters.asm`/`record_type_getter.asm`辅助截取，其中前者末尾进入下一函数；两文件hash固定但不计入31段完整源闭合。正式getter依据为`record_default_relation.asm`与`record_key_field.asm`。审查不改冻结包，也不将这些辅助尾片当作完整函数证据。

56个编译语义负例、6个目标fixture故障及最终还原actual已全部完成。最终综合结果见FINAL_REVIEW_RESULT.json与INDEPENDENT_REVIEW.md。
