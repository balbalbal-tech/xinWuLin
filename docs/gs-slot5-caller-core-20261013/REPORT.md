# GS slot5 caller 0x530a04 隔离核

## 结果

PASS：309独立基础用例、9串接/reset场景的24次调用，共333次实际caller调用；16个NEW guard用例；3008检查。25个行为突变全部被测试杀死，另4个缺失/空fixture均拒绝；恢复原实现后完整333次调用再次通过。既有三核回归通过：scalar helper 14,079,507调用/50,094,729断言，AttributePackets 1,179,894断言，CacheReset 17,588,317断言。所有构建最终0警告/0错误，8个asset文件source空、外部package0。

## 范围

实现完整18项消费端：17个attribute raw32单读后读取cache，dirty复用原值；第4项先cache32，再owner DWORD，dirty才二读同一个owner并发第二值。全部直接复用既有helper532b2e，未复制或改写helper。新类只返回void，不制造原caller成功bool。

此提交仅新增Slot5AttributeCaller、其测试及证据文档。无Host接线、scheduler、pending drain、发送或GS↔Unity翻译；未改NEW32/36；未执行、加载或仿真原GS。属性生产点、NPC/owner身份和生命周期仍为集成待证边界。

## 精确保留

- 16个WORD cache按signed16扩到raw32比较，保留非规范raw32稳定重发行为。
- selector44完整DWORD cache，但只发一个低16 pair。
- owner selector47完整DWORD cache，高16/type46在前、低16/type47在后。count3即拒，拒前owner第二读已发生。
- count5并非caller入口失败。相等项继续扫描；任一dirty helper拒绝立即停止后续source读取，保留成功前缀及旧pending尾部。
- outer flag与resolver flag分别读取；negative index前仍读取global及pool指针；index0合法；pool count按signed32判断。
- full reset清18项，partial reset不清任何slot5项。测试通过既有reset API，在实际前一轮输出状态上串接，不从中间预期重建实际状态。

## NEW安全域及端口

storage严格复用已发布helper形状：+0xa8开始0xa4字节cache，5个physical pending pair，独立int count 0..5；三个storage不允许别名。形状/范围/alias检查是NEW安全边界，不代表原GS异常域行为。

入口不检查NPC或owner是否为空。缺失NPC在第一次flag实际调用处产生托管NullReferenceException。owner从0起，只有实际抵达第4项、读取cache之后才由NEW保护拒绝null owner。此前第1..3项仍可能成功写入或因容量失败返回；所有前缀保留。负signed-byte count不在安全模型域。非零但不可读的opaque handle由真实读取端口在对应实际load处报告。

IRecovered_Slot5OwnerMemory逐一对应原始内存读取；ReadOwnerDword92a90不是发现的native callback，也不证明Host有可用owner绑定。生产实现无测试observer、helper事件回调或snapshot预读。

## 验证方法

独立oracle在读取此production之前冻结；其手抄stage表与源bytes/汇编核验独立于实现。C# recorder仅在生产实际调用的读取端口记录事件，比较每个实参、读取顺序、ordinal、raw位型及读取之前的全checker state SHA256；每个调用结束完整448字节在内存中逐字节比对。source hook测试17项source先于cache及owner cache先于source，hook仅测试故障注入，不宣称支持重入/并发。

内部helper尝试、分支标签、原生单条store时序及诊断stop_stage只属于参考/静态证据，没有伪造为生产实际事件。复用helper的逻辑write order有静态证据；普通托管赋值不宣称可观察的原生指令粒度。

正式结果和计数见VERIFICATION_RESULT.json；精确测试输入见TESTED_INPUT_IDENTITY.json，复用核身份见REUSE_IDENTITY.json。每个变体build原始日志仅本地保存，以RAW_RESULT_INDEX.json的大小/hash索引复核，不进入正式发布文件。

## 复现

在已有旧AttributePackets、ScalarPairAttributeHelpers、CacheReset核的仓库中应用overlay。已安装SDK8.0.425并获得共享SDK所有权后运行本目录reproduce.py，明确传入--repo、--sdk、--lock、--logs。脚本先flock并拒绝已有dotnet进程，空NuGet source、外部package0，离线构建运行slot5及三旧核套件。无需原GS ELF执行。

源静态重放：python3 source/verify_static.py --elf <已有SO2GameSvrD.unpacked.elf>；原工作区readiness目录的脚本另以--verify-upstream验证过INPUTS.json所列上游文件；归档副本不重定位这些原始工作区路径。

独立oracle重放：python3 source/oracle/build_fixtures.py；python3 source/oracle/build_linked_fixtures.py。默认只比较已冻bytes，不能用--write消除实现失败。

可移植命令入口reproduce.py与negative_tests.py已完成Python语法检查；本轮实际执行的是候选根目录run-tests-local.sh及run-negative-tests.py，原始日志被hash索引。negative_tests.py使用--repo、--sdk、--work、--lock，在全新work副本做突变，不修改传入仓库。该可移植包装入口本轮未另跑一遍，避免重复占用共享SDK；其不构成额外通过声明。
