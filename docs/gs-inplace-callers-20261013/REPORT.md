# GS slot1..6 原位 caller，2026-10-13

## 交付边界

新增两个 production 文件，旧六 caller、全部旧方法和依赖源文件不变：

- `IRecovered_CheckerRawMemory`：opaque `ulong` 地址的真实 `Read8/16/32/64` 同步读取接口。
- `Recovered_InplaceAttributeCallers`：六个独立 `Recovered_RunSlot1..6(Span<byte> checker, ulong npcAddress, IRecovered_CheckerRawMemory memory)` 入口。

六入口接受同一完整448B backing；cache、五个physical pair、`+1bc` BYTE count直接借用，没有局部count32、snapshot预取、整槽copyback或observer写入。每次真实raw read可观测此前helper已提交的完整checker。slot1 QWORD实际调用新ThreePair的64-bit原位版本，不经过Scalar32替代。`+1bd..1bf`哨兵与所有非目标字节保留。

共同owner resolver实际执行第二次flag读取、signed owner index、GOT QWORD、pool pointer QWORD、negative gate、signed pool count、array QWORD及entry QWORD。负index仍先读GOT/pool-pointer。没有预解析owner成功值。slot1保留owner只用于自己的字段；slot2..4仍执行无用结果的真实链；slot5无整体owner-null退出；slot6 owner-null原本即整体return。

不包含十槽dispatcher、0x34路由、关系binding、Host、NEW32/36、原GS运行/仿真、Git或Library操作。这里只闭合原位六caller与已封BYTE-helper的隔离组合。

## 正常域与NEW边界

- 完整448B、count0..5、同步串行、稳定身份；source port不得修改checker或重入。
- 每个实际解引用的对象base非零、可读，地址加法不溢出；这些token不作为托管指针解引用。
- slot1..3 NPC=0保留原早退，先于所有checker/port验证；slot4..6 NPC=0不成为成功return。
- 零base的NEW异常在真正到达读取时触发，避免provider把0+offset误认作合法对象。slot5 owner=0只在stage4读取时抛出，保存此前成功prefix。非法shape/count、missing port、零base、溢出及受控source-fault均是NEW行为，不宣称等价原C++异常或UB。
- 测试中的drain仅外部count-only清零；full/partial reset调用既有真实reset核，不宣称完成scheduler或packet路径。

## 验证结果

独立source模型先冻结v1，读取production前完成原六模型与原freeze核对、4,047条原汇编/17,011B静态ELF核验。v2在已开始只读production审阅后完成纯source自检分类修订：12个owner-null链接延伸移入NEW，1个触及旧POISON标记的reset延伸排除，原case保留。没有读取actual来修改expected，且v2早于首次SDK运行。v1及精确revision diff均保留，不把v2误称为“完全未读production”。

最终独立完整448B和真实raw-read顺序比较：

- source：8,810场景、29,457步、238,945次raw读取，全部PASS
- NEW：15,418场景、15,460步、120,313次raw读取，全部PASS
- 包含0..5容量、逐stage脏值、必要重读/不重读、移动值、signed cache、slot1量化/64位、slot4 ADD复合、slot6独立半读取、同state重复、count-only drain、真实两种reset、六caller共享backing
- 旧六API全部复跑；独立审阅3,593 source calls/42,948 source reads，完整旧actual结构与已验原报告一致；slot3另有196,608 exhaustive WORD cases
- 52个旧static methods解码IL全部不变，仅规范化两个本次assembly自名；既有20个helper methods另与上一批实际DLL绑定核验，新11methods实际绑定59个原位helper call
- 整view及局部count32延迟copyback负例的最终状态均完全相同，分别由124/135条中间读取快照检出，避免只比较最终值的弱化验证
- 12个真实编译语义mutants全部KILLED：整view延迟copyback、局部count32延迟copyback、提前capacity门、负index省GOT、QWORD误用scalar、WORD扩为DWORD、ADD→OR、省复合重读、slot5早owner空return/属性多读、slot6共用packed snapshot/空owner仍读tail
- 5个fail-closed输入负例全部exit1：missing、错误hash、空fixture、重复ID、未知operation
- 恢复production后全量旧/新复跑PASS；最后一遍使用正式同一复现脚本自动校freeze、比较actual及旧IL

最终production DLL SHA256：`544dcfbb473dde1d22fbada5d048603094ce5692ee9c1b899bf0d1ee04a29194`。

## 构建与复现

实际执行SDK8.0.425的本地Roslyn csc.dll，显式163个net8.0/8.0.31 references、`/noconfig /nostdlib+ /checked+ /optimize+ /deterministic+`，人工runtimeconfig与implicit usings；全程flock且无其他dotnet，未调用restore、NuGet或MSBuild。

**标准csproj构建未验证。** 两个csproj只提供既有项目布局下的声明，不把direct CSC结果写成标准project build PASS。

在已具备旧六caller、BYTE helpers和reset/attribute基础核的完整源码树，执行：

`python docs/gs-inplace-callers-20261013/reproduce.py --root <源码根> --sdk <dotnet-8.0.425目录> --out <输出目录>`

研究workspace也可使用同一脚本，添加`--overlay <本批overlay> --fixtures <独立oracle目录>`。`DEPENDENCIES.json`同时固定正常repo路径与研究路径fallback；所有67项依赖和source/ref/命令都有精确hash。大旧fixture直接读原文件；slot1/2少数硬编码filename使用只读hardlink，因此输出目录须与这些fixtures位于同一filesystem；旧candidate没有写入。

再运行同目录`run_mutants.py`（相同root/sdk/out，加overlay/fixtures）可重做12个compiled mutants并finally恢复全量测试；`run_failclosed.py`重做5个输入负例。

仅验证归档可执行：`python docs/gs-inplace-callers-20261013/verify_archive.py --out <空目录>`。它流式核gzip双hash、独立fullview actual、真实PE/IL绑定、旧方法与12个mutant；只展开小PE/IL，绝不把大fixture/actual展开落盘。归档核验已实际PASS：全部gzip资产双hash、source/NEW独立比较、63+52个真实PE方法体绑定与12个compiled mutants。归档不复制SDK、原ELF、旧大payload或其他阶段production。独立模型再生成/历史全依赖身份审计脚本保留研究provenance路径，需原证据workspace；正常fixture replay及归档核验无需重建那些模型。

独立最终验收见`independent/VERIFICATION_RESULT.json`与`independent/REPORT.md`，五项审查全部PASS。完整新路径快照共201,182,464B逐字节比较。独立review原始MANIFEST作为来源清单保留；包内选择/压缩映射见`PROVENANCE_SELECTION.json`，省去重复的v1大gzip，仅保留v1 freeze、模型与精确revision diff。前批helper实际DLL从正式V132备份ZIP精确entry恢复并核原SHA，记录见`independent/HELPER_ARCHIVE_RECOVERY.json`。
