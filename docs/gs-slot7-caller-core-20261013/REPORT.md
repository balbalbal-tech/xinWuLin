# GS slot7 独立关系同步核心

## 结论和范围

本交付在新的 `server/GS/Slot7RelationCaller` 内实现 slot7 同步 caller、真实名称查 record、完整关系求值/到期 override 删除、signed-byte 名称 hash 和 13B 0x88 编码。没有预计算关系 getter/stub。只新增独立项目及测试/证据；原源码、冻结 NEW32/36 与 Host 接线未改，未运行原 GS，未做 Git/Library 上传。

结论限于冻结来源定义的有效、稳定、串行逻辑状态和正常外部返回。它不是完整关系状态生产系统，也不是 GS↔client 网络互通或真实送达证明。

## 原源先冻结、再实现

- 就绪包 `source/MANIFEST.json` SHA256：`8558b92edbcfa19c5b41acff81f1bbb57fea8a33d4b3d930c14d161f15c0881b`。
- 原 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`；本包没有复制 ELF。
- 独立静态来源复核：31 正式完整范围、3,833B、1,197 指令、59 见证、100 调用点、9 份历史来源均逐源验证。
- source 中冻结保留的 `record_getters.asm` 和 `record_type_getter.asm` 是初查辅助截取，不属于 `EVIDENCE.json.ranges` 的 31 个正式完整范围；完整采用 `record_default_relation.asm` 和 `record_key_field.asm`。不修改历史包来掩盖此区别。
- Python source model、独立算术/最终状态参考、219 个场景、401 次调用、1,280 个 hash 和 121 个 pair-key 向量先于本生产代码冻结。C# 被测程序只消费冻结 JSON/gzip，运行时不调用 Python 模型。
- 正式压缩输出 gzip mtime=0；不在 manifest 纳入本地 build、obj、逐变体日志或解压临时产物。

## 生产行为

1. owner→signed32 link→sender 依次 gate；早退不会初始化遍历或查关系。NPC 参数在原 caller 未使用，因此此独立 API 不接收或读取 NPC。
2. 按 entry 原存储顺序遍历，每轮重读 finish。signed32 负 cache 跳过全部 lookup。缺左 record 仍查右 record。
3. 名称以第一 NUL 前的完整原始字节精确匹配，内部十六进制字符串仅是无碰撞字节表示，不是名称编码转换或 wire hash。name-index 映射到 signed32 pool index，再按负值/有符号上界检查取得 nullable opaque token。相同 token 表示相同 record identity；字段相等不合并。
4. evaluator 自己处理 null→0、同 identity→4、signed32 pair max/min 与 unchecked32 `(max<<16)+min`。无低16 mask；override 以完整 uint32 key 查找。expiry=0 不读 clock；否则重读 expiry，按 signed64 严格 `expiry>clock` 判断。过期时先实际删除该节点，再读左 record fallback。
5. caller 把缺 record 或关系 raw32=0 归一为1；其余完整 raw32 保留。负关系本轮写 cache/发包，下轮因负 cache gate 跳过。
6. 每个变化 entry 立即：cache提交→opcode→左hash/store→右hash/store→cache重读/store→sender重读→owner重读→link重读→同步sender→iterator推进。没有五包上限、预批、pending转换、ACK/回滚/补发。
7. sender 正常返回0/1/-1/33均忽略。异常探针仅证明没有发明catch/回滚政策，绝不提升为原异常/失效指针等价。
8. 名称 hash 使用 signed8、uint32 ring、unsigned `0x8000000b` 阈值单次减法、乘-17及最终XOR；name-index依然区分hash碰撞。
9. 编码为 `88 + leftHash:u32LE + rightHash:u32LE + cache:u32LE`，恰13B。独立 `Encode88` 提供同布局；caller显式逐字段store以保留源交错次序。
10. 原 std::map 树内存、节点旋转/分配器与native地址未重建。exact name lookup 与 uint32 override find/erase采用逻辑容器等价，符合冻结正常域。

## API 与工程差异

`Recovered_RecordStore` 只持名称索引、pool、records原字段，不能注入计算好的关系；`Recovered_RelationState` 提供真实可变override和原样signed64 clock；`Recovered_CheckerRelationState` 持entry及只作不变性验证的slot/pending物理字节。

`IRecovered_Slot7Route` 仅给按需owner/sender读取。可选 `INew_Slot7Observer` 是NEW诊断，不供应lookup、relation、hash或packet。正常观察器不得改变状态、重入或抛异常。测试另有实际route调用日志与sender瞬时cache/override/slot/pending快照，不把诊断自报事件单独当成功证据。

以下是NEW安全/表示保护，非原GS已有拒绝行为：

- managed参数非null、name-index唯一NUL前缀检查
- entry输入最多64B且包含NUL；复制成64B独立存储
- bounded span hash/name key缺NUL时拒绝，防止原始越界读取
- pool有效逻辑index缺实际managed数组项时拒绝
- managed字典缺record或route在发送前被撤销时的异常，不宣称匹配原fault
- opaque ulong token只是本模块身份标签；不声明它对应客户端ID或原指针数值

额外cache/expiry/route/finish动态改变探针明确位于正常稳定域之外，只用来区分真实读取次序；不宣称支持任意callback变异或并发。

## 验证方法

- 每个冻结场景独立运行全部epoch，逐项比完整trace、真实packet/link/length、cache、override删除、pending和slot；初始及最终全部64B name存储、name-index、pool、record fields、limit与clock另有不变性检查。实际override全表直接保存，不能靠只序列化初始keys隐藏新增节点。
- 1,280 hash、121 pair-key向量全量比较，无zip尾部截断；case ID唯一性与文件hash在测试开始验证。
- 真实sender检查当前entry先提交、未来entry未预提交；七条变化均能发送；正常返回0/1/-1/33不回滚、不停循环，不因相同状态重试。
- standalone nullable evaluator、13B encoder、真实到期erase及其先于fallback、expiry/cache重读、route重读、finish重读和异常传播探针。
- C#项目开启checked；hash/pair/sign reinterpret显式unchecked，防止依赖项目默认溢出设置。
- 所有语义变体必须成功编译，再由独立冻结或额外测试拒绝。主组覆盖符号、阈值、NUL、pair排序/mask/OR、名称碰撞身份、pool边界、identity、过期条件/删除、归一化、负cache、左右lookup、packet和sender策略。补组显式覆盖sum/multiply/pair丢环绕、预提交未来entry、截断override key、record读取顺序、gate实际读取顺序、finish只读一次。
- 缺失/空/截断两类冻结fixture测试先以同构真实bytes副本做健康PASS，再要求六项各自失败路径明确命中所改目标；随后恢复真实文件、恢复生产并完整重跑。初版symlink夹具曾因FileInfo长度检查先在无关文件失败，独立review指出后已修为真实副本；该初版结果不作为验收证据。负例结果计数和最终断言数以 `VERIFICATION_RESULT.json` 为准。

## 离线复现

需要已经存在的.NET SDK 8.0.425；不安装、不联网、不拉NuGet。`offline.NuGet.Config` 清空sources，实际project.assets中package_count=0；build使用`--no-restore`，禁用shared compiler和并行。

先设置 `DOTNET` 为已有dotnet绝对路径、`GS_SDK_LOCK`/`GS_SDK_OWNER`为共享锁/owner文件，然后运行 `bash docs/gs-slot7-caller-core-20261013/reproduce-tests.sh`。脚本取得flock并拒绝与任何现有dotnet并发。

语义负例必须另建一次性staging：`prepare-negative-staging.py --repository <仓库根> --staging <独立目录>`，设置 `GS_REPOSITORY_ROOT` 为staging执行上述正常脚本完成离线restore。随后设置 `GS_NEGATIVE_STAGING` 为staging、`GS_VERIFICATION_OUTPUT`为本地结果目录、`GS_SDK_LOCK_ROOT`为共享锁目录，依次运行 `reproduce-negative-tests.py`、`reproduce-order-wrap-negatives.py`。最后设置 `GS_REPOSITORY_ROOT`为staging执行 `verify-fixture-rejection.py`。三个脚本都序列化SDK、恢复生产并重跑真实suite。

## 仍需独立证据的上游和接线

record字段的全生产者/生命周期、name-index/pool复用、全部关系订阅上游、override写入者、clock单位/维护、owner/link与opaque identity映射、名称编码转换、真正sender安装/transport/client消费均未闭合。不触碰Host或冻结NEW32/36，不把此模块通过当成“原游戏关系系统完整恢复”。
