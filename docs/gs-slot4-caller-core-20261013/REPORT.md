# GS slot4 完整 caller 隔离核

## 范围

新增 `server/GS/Slot4AttributeCaller`，覆盖原 `0x5305e0` 的全部九项 caller，并直接调用未修改的 `Recovered_Append5329b2`。本候选没有修改旧核、Host、NEW32/36、scheduler、drain、sender、packet codec，也没有运行、加载执行或仿真原 GS；没有 Git 或 Library 上传。

本模块是独立的源行为恢复。NPC/owner 的每次原内存 load 映射为 NEW managed read-port 调用；这些接口不是原生 callback，也不是已经接入 Host 的 NPC、属性生产点或真实身份。64 位 global/pool/array/entry 值只作为不透明原始标识传递，不由本模块解引用。真实映射、存储可读性、生命期和调度/发送接线仍是后续集成缺口。

## 已实现行为

- 次序：12,13,14,15,16,(9e→9d),1b,1a,e4；selector 34,35,36,37,38,3d,3e,3f,4f。
- 九项先读取 signed16 cache，再与完整 raw32 来源比较；不截断来源、不改成 unsigned cache。非符号规范 raw32 会在每次有容量时稳定重发。
- 判异后重新读取来源，第二次返回旧 cache 值也仍追加。第6项比较与发值分别重读 9e→9d，执行 unchecked uint SHL8 + ADD，保留32位回绕，不mask、不OR、不clamp。
- 外层 flag 和 owner resolver 内层 flag 分别读取。内层非0时 index→global→pool pointer，然后才检查负index；合法索引继续 pool count→array→entry，索引0合法。owner结果即使为null也不gate九项，不能删除读取链。
- caller 不做容量预判。正常 count 0..4 每次单pair成功，count5由原helper拒绝；失败前发值重读已经执行，成功前缀保留，后项不再读取。最后项无论helper成功失败都结束。API为void，不宣称原函数有可靠bool语义。
- 不增加production observer或诊断callback。测试实际事件仅来自真正被调用的NEW读取端口，另比较完整448B checker视图的最终状态；原cache/helper内部事件只存在独立oracle的诊断模型，不伪称生产实测事件。

## NEW 工程保护和正常域

入口要求非null NPC。原slot4没有NPC null早退，NEW对null显式抛ArgumentNullException，在任何存储读取或写入之前拒绝；它不是原异常指针行为的恢复，也没有沿用slot1/2/3的静默null返回。

最小存储API与已发布scalar helper一致：精确0xa4字节cache窗口[+a8,+14c)、五个物理pending pair、单独int count 0..5。NEW长度/count/三组防alias保护在来源读取/状态写入之前执行。负count、count>5、overlap和非法长度的安全异常不是原异常域语义。原raw80..ff BYTE count在signed比较中可能被接受并造成负索引，绝不称其为原安全拒绝。

owner-memory端口只在两次flag都含0x200、并读过OwnerIndex后要求非null；负index也仍必须读取global/pool pointer。提前返回路径不要求此端口。其余必要内存/对象的有效性由adapter承担。本核的正常域要求串行访问，helper内部没有外部突变或重入。

## 复用及 reset 隔离边界

helper、raw pair/packet基础代码逐字节原样复用，依赖身份记录见 REUSE_IDENTITY.json。production不依赖CacheReset。

测试中的reset组合使用真实、未修改的 `Recovered_CheckerDataReset.Recovered_ResetNotify0eCache` 和 `Recovered_ResetDataState`，在actual完整checker视图上运行后再绑定原分块存储，绝不把oracle期望状态复制给production。partial reset保留+104，也保留slot/count/pending；full reset清九项cache并保留旧pending字节。两者都是外层显式步骤，不能归入caller行为。CacheReset自身只恢复已证明的DATA写集，不执行C++构造、关系容器分配/释放或原native生命期，不表示完整原reset函数及所有下游链条已被执行或仿真。

外部count-only drain仅将count置0，不清cache/pending，不推进slot，不发送数据。这是测试外层操作，非本caller的功能。

## 证据和验证

source/包含正式原ELF字节、函数边界、反汇编、CONTRACT、reset证据和独立静态复核。源ELF SHA256为 ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf。原完整caller为[5305e0,530a03)，捕获含结尾对齐NOP至530a04。

独立oracle在读取本候选production之前冻结，由source字节契约生成；完整冻结模型、输入、预期读取轨迹及状态保留在source/oracle。正常域与NEW guard分开验收，跨次调用共享actual storage。大fixture仅保留一个canonical source副本，verification-tree链接到该副本；测试结果保留每例摘要及完整结果文件哈希，避免不必要的大文件复制。

最终执行计数、offline assets、负变体检测、源码/测试/正式证据逐文件身份见 VERIFICATION_RESULT.json、TESTED_INPUT_IDENTITY.json 与候选根目录 MANIFEST.json。未完成的验证不会标记为通过。

复算命令（已安装SDK8.0.425、独占锁、离线空源）：

1. python3 prepare-verification.py
2. bash run-tests-local.sh
3. python3 run-negative-tests.py
4. python3 run-order-negatives.py
5. python3 overlay/docs/gs-slot4-caller-core-20261013/verify_candidate.py

run-tests-local.sh要求SDK锁可用且没有其他dotnet进程；不安装或下载工具，不恢复任何NuGet包。源证据校验可以独立执行source/verify_static.py --elf <原ELF路径>；原工作区另用 gs-slot4-readiness-20261013/verify_static.py --elf gs-sync-static-20261013/SO2GameSvrD.unpacked.elf --verify-upstream 检查上游证据身份（该选项依赖原readiness相邻目录，不能直接用于嵌套交付副本）。

## 本次实际验收

- SDK 8.0.425；4个Release小项目构建全部0 warning/0 error；8份assets均空sources，NuGet package count=0，仅使用现有net8 BCL。
- 355个单调用场景、84个双调用drain序列、2个三调用链、8个真实reset双调用序列，共545次源正常域caller调用；20项NEW保护；9355断言。
- 原样复用回归：scalar helper 11组/14,079,507次调用/50,094,729断言；packet基础核14组/1,179,894断言；CacheReset 8组/17,588,317断言。
- 语义负变体包含signed16误改unsigned、遗漏重读/第二值重比较、OR/byte mask/checked溢出、复合重算遗漏、cache读序、owner链剪枝/结果gate/负index提前短路、索引0及signed count边界、容量预判/成功前缀丢失、遗漏末项、null静默返回、防alias遗漏、partial reset错误清+104。另有独立真双向复合索引交换、尾部索引交换。
- 原始负测试日志中的历史标签 `swap-composite-read-order` 实际只把9e改成9d，属于重复索引；`sorted-tail-order` 实际只把1b改成1a，属于错误索引。它们不构成真正交换证据。真正双向交换由 `true-composite-read-order-swap` 和 `true-tail-read-order-swap` 单独构建/验证。
- 所有25个语义变体均须成功编译后被测试拒绝。4个fixture分别缺失与清空（8个fail-closed输入变体）均被拒绝；canonical source/oracle从未被变体改写。恢复production及真实CacheReset后再次全量通过caller测试。

以上数字只表示本隔离核及列明旧核回归结果，不表示原GS执行、全服复建完成、Host身份接线或客户端联调通过。
