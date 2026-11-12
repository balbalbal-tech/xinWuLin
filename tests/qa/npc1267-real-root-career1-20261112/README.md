# NPC1267：职业1真实 Store 纵切测试源码

## 交付与复现前置

本目录保存实际通过的 **7 份 C# 原字节源码**、显式编译项目、已发布生产依赖清单及正式结果。程序集名为 `Npc1267RealRootChecks`。不复制生产实现，不修改任何默认玩法入口。

**这不是 clone 后可直接运行的独立入口。** 项目是 requires generated manifest/reference closure 的构建适配器，尚未执行 MSBuild。完整身份材料和外层监督器不在本批交付中；不要把旧的通过结果用于新的输出或移植，也不要删除 `ClosureIdentity` 调用来获得表面通过。本目录不提供裸 `dotnet run` 命令。

7 源在已接受实验中通过 direct-csc 编译、PE/PDB/嵌入源核验，并在同一进程先核加载身份再执行职业1 Store 链。新 `.csproj` 仅静态检查过 XML 与显式项目项，其 MSBuild 默认导入、分析器、输出复制、重定位后的 PDB 路径和实际运行均未验证。

## 生产依赖已在仓库，缺项是构建材料

`dependency-contract.json` 固定生产基线 `73b14aa101115cb82ba362a9a6d5040d4ef559ee`。官方 Git blob/大小与实际输入逐项相符：348 份生产 C#、14 个公开资源和 7 个外部输入。没有未发布的生产源码依赖。外部输入与资源有一项重叠，不能简单相加成独立文件数。

依赖是 9 个 Store/core 库与完整 Shared269，共 10 库。其实际 PDB 文档为 368 份：348 生产源、20 语义生成源；九库还含 97 份私有源码资源，Shared 含 271 份嵌入源及 11 个公开资源。私有源码资源用于身份校验，不是新增玩法代码。

下一份独立 producer 必须提供以下材料，本批不偷偷扩大范围：

1. 按依赖清单链接仓库生产字节，生成那 20 份精确语义源，构建 10 对 DLL/PDB 和对应资源/源码证明。普通 ProjectReference 的默认生成源、资源或分析器输出不自动等价。
2. 构建前提供依赖身份清单及 7 输入的绝对路径清单。项目要求设置 `Npc1267ReferenceDirectory`、`Npc1267DependencyManifest`、`Npc1267InputsManifest`；任一清单缺失或任一依赖 DLL/PDB 缺失都会在 `PrepareForBuild` 前明确报错。该目标只检查前置材料存在，不能代替内容/身份验证。
3. 编译后读取新入口和依赖的实际 PE/PDB，生成本次完整身份清单。它须包含 runtime/corelib、精确 Win32 框架依赖、11 个程序集、各自真实路径/哈希、368＋7 文档、私有源码资源/嵌入源、14 公开资源及 content 项。`ClosureIdentity.cs` 是运行时字段与身份约束的实际实现。不同位置重建的 PE/PDB 或 source-document 路径可能改变，不能照抄历史 DLL/PDB 哈希或 PASS。
4. 使用受限、串行的外层监督器核完整树文件类型、实际资源预算、最终稳定收据、进程清退及外层终态。单独运行 C# `Budget` 不能取代这些检查。

`inputs.lock.json` 中路径相对仓库根；它本身不是 `Inputs.Load` 的运行清单。producer 只能把匹配 hash/大小的 7 份真实输入转换成规范绝对路径，不能替换、截短或注入 XP。输入约 8.6 MB，引用仓库原文件，不打包复制。不要对固定源文件进行换行转换。

工具链前置为已核验的 .NET SDK 8.0.428 / runtime 8.0.34。身份校验中特定 Win32 引用及 CoreLib 哈希固定，本结果不承诺其他操作系统、runtime patch 或默认安装布局可用。缺失或变化应停止，不改检查来放行。

## 入口契约与运行预算

实际 `Program` 接受 `--verify-only <identity-manifest> <fresh-identity-output>`，或 `--run-one-career <identity-manifest> <fresh-identity-output> <inputs-manifest> <fresh-scenario-parent> <career>`。参数格式记录用于实现下一 producer，不代表当前目录已提供可运行的全部材料。

本次只执行职业 **1**。源码保留职业2/3分支，但它们未执行，也未被本次结果验收。不得将职业参数扩成循环。源码中 14 处 `WithWorld` 不是 14 处全动态覆盖，3 处 Generic 调用仅属职业2/3。

实际编译窗口为 60 秒（一次 csc ≤30 秒、一次身份加载 ≤30 秒），GC256 MiB、单进程 RSS512 MiB、进程组含监督器640 MiB，观测22 MiB停止、24 MiB终态，编译/身份日志64/128 KiB。职业1运行是独立单进程窗口 ≤60 秒，GC512 MiB，单进程/进程组含监督器 RSS768 MiB，日志1 MiB；总量观测15 MiB停止/16 MiB终态，primary ≤12 MiB、≤22 commits、单业务文件 ≤256 KiB、overhead ≤2 MiB。依赖与编译产物置于单独已核构建目录。

这些是观测/停止阈值，不是内核 quota 或写前硬保证。复现需保留已知不足、权限/I/O/解析/计量错误停止、失败保全、串行锁和不自动重试；不能为本源码绕过生产 Store 锁或防重入检查。

C# `Inventory` 对独占 lease 只记录存在、非目录/非 reparse、长度0、属性及创建/写入时间；这不是 Unix regular、内容、inode 或句柄证明。必须由外层 lstat 全树 regular-file 门补齐，且最终稳定收据写完后再次核全部业务预算。其余业务文件完整读字节并 hash，读取错误不忽略。

## 已接受结果及剩余边界

`tested-result.json` 保存真实60项检查、15个commit/state身份、两张升级收据、4条1267事务及唯一650收据。数值结果为等级3、earned720、spent30、available690；随机角色/操作/实例标识和本次根 hash 是这次运行身份，不是未来运行必须复现的固定值。

认证、接触、坐标推进和时钟是明确的测试适配器。坐标来自真实固定目录，移动通过真实 Store API 提交，但不是玩家导航。任务提交没有直接灌 XP 或构造奖励收据。world 回调只读操作外捕获的实际不可变投影，生产 owner/projection/root-CAS/防重入仍有效。

同根 cold 阶段只做历史、账本、收据和业务字节读取校验；未重新绑定冷 owner，也未继续变更。没有 Host/Main/Godot/网络、1267四页共用10秒、完整客户端、其他职业或原版概率规则证明。14源客户端接线候选不属于本批。

正式 QA：[职业1真实存储链](../../../docs/qa/npc1267-real-root-career1-20261112.md)。
