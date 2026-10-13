# GS slot0 广播属性 caller 隔离核

分片重包状态与最终再验证见 `PACKAGING_REPORT.md` 和 `TRANSPORT_VERIFICATION.json`。以下原始验证/独立审查记录保留历史来源，不单独证明重包入口已通过新一轮 SDK 测试。

## 结论与边界

新增完整 `0x5318ce` 18 项 caller，位于 `server/GS/Slot0AttributeCaller`。它只修改传入的 448 B checker 数据视图，复用已恢复的 `0x5331aa` Indexed helper。没有修改旧 helper/reset/encoder，没有 Host 接线、调度、发送、源属性生产者映射或冻结 NEW32/36 改动；没有上传 Git/Library。

这是依据静态原证和独立数学规格实现的 managed 纯核。没有执行、解释运行或仿真原 ELF。已验证范围是指定正常内存域与独立规格的一致性，不能升级为原 GS 动态运行、网络送达、对象生命周期或 jian2Code 实体翻译正确性。

## 精确恢复的行为

- 真实检查顺序为 `0,1,3,2,4,5,6,8,7,9,10,11,12,13,14,15,16,17`。
- 仅 index0/16/17 比较 low16；其余比较 sx16(cache) 与完整 raw32。只有 index8/9/10/13 先 cache 后 source，判异后重新读取源，使用第二次值，不再次比较。其余先源后 cache，单次源计算。
- flags 从原字段完成全部条件打包：13 次独立 DWORD mask 读、一次 BYTE 等于 1 的判断、一次 DWORD 非零判断。它不是百分比，也不接受预先打包的 flags 作为未实现 getter。
- sx8、SHL 加 ADD、完整 32 位回绕和 12+4 位压缩按原式实现；不提前截 byte/nibble，不以 OR 替换可能进位的加法。
- owner 经两次独立 flag 读取和反向 player manager 查找形成，首次读取 owner 字段在第九个检查项 index7。manager 指针在叶函数的负 index 拒绝之前已经读取。checker 的 owner 字段不代替反向解析。
- 两个 VIP getter 独立从 `P+0x92aa0` 解析：首指针空返回 0，否则第二次指针读；首次 index 必须大于 0，随后再次读 index 并交给 NPC manager。第二次 index 为 0 可由 leaf 接受，负数拒绝；查到的 NPC 不替换成输入 N 或 P。
- 原入口 N 为 0 时最先返回，不读取 checker/count/source。count 0..5 是正常域；count5 仍继续比较，只有第一个不同项的 helper 拒绝才返回。四项条件性重读也发生在容量拒绝之前。
- 失败不回滚已写前缀，不去重、不提前批量取值、不清除旧物理 pending 槽。count4 的单 pair 追加可以成功；达到5后仍检查后续相等项。

## NEW managed 边界

唯一源输入为 `IRecovered_Slot0Memory.ReadByte/ReadUInt32/ReadUInt64(ulong address)`。每次调用对应真实原外部内存读取，地址仅是不透明 64 位身份。该模块不操作宿主内存指针，不提供诊断 observer，不接受18项输出表或业务 getter stub。

正常域要求串行、初始化的独占 checker、可读的实际解引用对象、合法 manager/array 元素、无源对象对 checker 的非法别名写入。地址计算必须指向有效且不回绕的正常对象区域。raw32 数值算术的回绕与指针的非法解引用是不同问题；本核不承诺对任意坏地址安全运行。

明确新增的保护：
1. 非空 N 路径先要求 checker 恰好448 B，raw count 为0..5；这是 shape/domain 校验，不是容量早退。
2. 非空 N 需要非空 managed read port。
3. 只有原来首次解引用 owner 的 index7 处才对 null owner 抛错；之前追加全部保留。原代码没有这个安全分支。
4. VIP 首次内部指针非空、第二次变空时，在原本解引用处抛错。这个不同步失效不是正常等价输入。

已发布 Indexed helper 的默认表快照保持不变。它在串行、非别名正常域中将原 count 重读折叠为局部值，类型表也是源 ELF 的已核默认表。caller 外部 port 因而不另行输出 helper 的 GOT/table 读；这不是宣称原 helper 没有这些读，也不证明原表永远不会被改写。逻辑写序与最终字节已覆盖，不声称 JIT 逐机器 store/并发语义一致。

## 独立验证

独立 worker 在读取 production 之前冻结两套 fixture，源码、生成器、contract、evidence、gzip 与展开内容都有 SHA256。`source/ORACLE_FREEZE.json` 与 `source/CHAIN_FREEZE.json` 保留原冻结记录；`verify_oracle.py --regenerate` 在临时小目录重生成确定性 gzip，并验证逐字节身份，不落盘展开 JSON。

- 主 fixture：1093 个 single-run，其中1058个正常域、35个明确隔离的 cache-mutation 读序仪器探针。
- 连续 fixture：7条链、40步、22次 caller 调用。测试携带上一步实际448 B状态，不用预期状态替换实际状态。
- 共1115次 fixture caller 调用、57587次实际 raw-port 读取。每次先比较读前完整448 B，再比较地址/宽度/值及事件顺序；末态再逐字节比较。完成这些内存比较后才写 compact actual 摘要。
- 链覆盖18项按5/5/5/3分批、signed-WORD/full-DWORD持续脏值及后项饥饿、partial reset保留count/pending、full reset后零源不强制发送、VIP低16比较和失败前缀、null N后继续有效调用。
- full/partial reset测试调用未改的既有 reset 核。drain仅是测试驱动写count0，不代表caller实现了调度或发送。
- 另有15个 managed 边界用例，包含原 null-NPC优先退出的反例保护、坏shape/count、空port、惰性owner保护与前缀、VIP第二指针失效以及count4成功后继续读尾部。其结果不标成不安全原程序行为。

首轮 caller 共348237项断言通过。四个旧核回归也通过：Indexed 76559389、ScalarPair 50094729、AttributePackets 1179894、CacheReset 17588317项断言。全部是 installed .NET8.0.425 离线 BCL，5个项目零警告/零错误；10份 assets 的 sources为空、package数0。

56个编译语义负例全部被拒绝；两套 fixture 各自的缺失、空内容、截断共6个 fail-closed负例全部被拒绝。最终身份与独立审查结果以 `VERIFICATION_RESULT.json` 为准。每个语义负例均先编译成功，再要求测试失败；不存在把编译失败冒充语义辨别的情况。原始变体log仅保留在本地 candidate，正式 overlay只保留必要结果、摘要和复现脚本。

## 原证与复现

- `SOURCE_MAP.json` 将18项映射到原地址、读序、表达式和本次实现行号。
- `source/` 保留完整 slot0静态契约、15函数证据、独立spec、两套canonical gzip的lossless传输数据及双hash冻结记录（主fixture有序两片）。
- 为保持原相对路径，仅附带邻接 `gs-attribute-helper-closure-20261013` 的两段caller/helper asm、INIT_CONTRACT及外层tick短证据，以及 `gs-network-contract-20261013` 的flags短asm。没有旧项目大树或源 ELF 副本。
- 旧代码与旧测试的逐文件身份见 `REUSE_IDENTITY.json`。overlay不包含旧 production副本；需应用到已具有这些闭合模块的仓库。
- 设置现有 SDK可执行文件 `DOTNET`、`GS_REPOSITORY_ROOT`、可写的 `GS_VERIFICATION_OUTPUT` 后运行 `reproduce-tests.sh`。脚本取得flock、确认没有其他dotnet进程、空sources restore，随后编译并运行新caller及四个旧核测试。不下载SDK或依赖。
- 负例仅对 `prepare-negative-staging.py` 创建的独立 staging执行 `reproduce-negative-tests.py`，不改正式代码。最终恢复源文件后重新构建并全量运行caller。
- `verify_candidate.py`核对精确文件manifest、源码/测试/原证身份与正式结果；静态源字节验证需要外部已有且hash匹配的 ELF，仅作为只读字节输入。
