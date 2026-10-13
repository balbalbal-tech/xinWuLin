# GS slot6 caller 0x530fb6：隔离候选核

## 实测结论

414次caller调用全部通过：396正常域与18合成load-order probe；另20项NEW guard，共9038项assertions。四项目离线编译均0警告/0错误，既有helper、packet、reset回归通过。37个语义错误变体都编译成功并被拒绝；4缺失、4空、4截断fixture也全部被拒绝。最终恢复源码后重跑通过。

## 范围

此目录只新增完整九项 slot6 caller、NEW 显式只读端口、测试及对应原 GS 静态证据。按既有 storage API 原样引用 `Recovered_ScalarPairAttributeHelpers.Recovered_Append532e00`，不改旧 helper、reset 核、Host、NEW32/36、调度或发包链。没有执行或仿真原 GS，也没有 Git/Library 上传。

静态源输入 ELF SHA256：`ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf`。`source/REPORT.md`、`SOURCE_MAP.json`列出精确指令与字段对应关系。静态字节与手工契约不等于真实 NEW 实体、字段生产点、生命周期或 Host 接线已证明。

## 保存的源行为

- 按原 flag/index/global/pool/array 读取链解析 owner，第二次 flag 独立读取。负 index 仍先加载 global 与 pool；index0合法；pool count 有符号。
- owner-null 跳过全部九项，包含最后 NPC 属性18a。没有读取 checker+1a0 当 owner。
- 顺序固定为 1c、60、59、5a、5b、5c、61、69、70。前两项 cache先，后七项来源先。1–6/8判异后独立重读，不二次判等；7/9只读一次。
- owner+6828 与 getter0x4e291a 对应 owner+682c 的两半各自独立读取。此getter本体仅一次DWORD load，没有隐藏的下游调用或native callback。
- 61按signed32除60，向零截断，仅上限32000；负值不夹到0。59–5c用unsigned WORD cache，61/69用sign-extended WORD，1c/60/70用完整DWORD。
- 1c/60复用严格双pair容量规则：count0/1/2成功，count3即使物理剩两格也拒绝。无caller提前容量门槛，失败项必要重读已发生，已成功前缀保留，后续来源不读取。
- type70缓存完整DWORD，只追加低16位wire value；没有虚构高pair。
- 对外API为void，因为原caller没有统一、稳定的bool返回语义。最后helper返回值不被解释为caller成功值。

## NEW 边界

Cache是精确 `[+0xa8,+0x14c)` 的0xa4-byte窗口，pending为五个独立 `Recovered_RawAttributePair`，count为单独ref int且仅0..5。三者不重叠。null NPC、无效length/count/alias显式抛异常，形状检查发生在来源读取前；原码没有相应异常保护。缺失owner-memory port仅在resolver实际要读它时抛异常。

Port的方法对应原内存load，opaque64地址只用于NEW适配器的识别与参数校验；本模块不解引用地址，不捏造Host身份。端口不是“原GS native callback”。正常支持域要求串行访问、触达内存有效，port不重入、不突变checker。测试注入checker突变仅用于区分源码load顺序，不能据此声称支持原进程并发、JIT机器load精确时序或真实重入。

## 证据分层

1. 静态源：完整函数字节、FDE、call/GOT/relocation/switch表与语义锚点。helper内部写序、比较/分支地址及stop_reason仅源级诊断，未作为生产runtime事件输出。
2. 独立oracle：production读取前由独立源规格冻结，四个gzip fixture各自固定压缩及解压JSON hash。canonical fixture仅一份。
3. 实际测试：只记录生产调用的NEW NPC/owner-memory ports及每个调用点前后的完整448-byte测试state；每个事件、最终state和消耗次数在内存完整比对，输出compact排序事件hash与final-state hash。无production observer。
4. Reset组合：调用已闭合reset实现，复用真实actual输出作为下一次输入。full reset比完整448B写集并检查+146=2；partial保留九cache。count-only drain是显式外部测试边界，未伪称发包完成。
5. 语义负例：只在隔离staging替换错误实现，要求先编译成功再被同一冻结oracle拒绝；恢复原文件后再次通过。缺失/空/截断fixture均须fail-closed。

## 验证与复现

精确实测数量、SDK、离线依赖、编译/回归/负例及独立复核结果见 `VERIFICATION_RESULT.json`，精确源码与fixture身份见 `TESTED_INPUT_IDENTITY.json`。414次caller包括396次正常域调用及18次明确标记的合成load-order probe；后者不作为正常alias域等价或并发支持证据。未经记录为PASS的阶段不得当作已完成。

已交付基础工程中先设置DOTNET为现有8.0.425 SDK的可执行路径，再运行本目录 `reproduce-tests.sh`。它使用空NuGet sources、package_count=0、net8 BCL，不下载或安装软件；flock与无dotnet进程检查防止重叠。本候选工作区使用 `prepare-verification.py`原样拷贝既有依赖并链接canonical oracle，再由 `run-tests-local.sh`调用相同交付脚本；`run-negative-tests.py`复现隔离语义负例。

可复现的负例脚本也随文档交付：`prepare-negative-staging.py --output <源树外的新目录>`只拷贝所需文件；以GS_REPOSITORY_ROOT指向该staging、GS_VERIFICATION_OUTPUT指向独立输出目录运行`reproduce-tests.sh`，再以GS_NEGATIVE_STAGING、GS_VERIFICATION_OUTPUT、DOTNET及共同GS_SDK_LOCK_ROOT运行`reproduce-negative-tests.py`。负例脚本要求专用staging标识，不能修改交付源码树。原始逐变体日志只留本地，交付包含正式负例摘要和复现脚本。

负例名称`type1c-high-pair-order`和`type60-high-pair-order`具体是“把高pair type误写成低selector”的错误注入，会产生重复type；它们不是完整高低pair互换实验。高低pair原始次序由冻结逐字节state/port边界以及既有helper回归共同检查。

这里的结论最多是完整slot6正常域隔离核与显式NEW安全域验证，不是整个游戏运行等价或接线完成。
