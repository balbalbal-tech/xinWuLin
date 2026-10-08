# 两次默认服务端编译边界验收

本目录保留技能、女性流程和城市流程合并后重新执行的默认服务端边界结果。基线仓库中的 `tests/ServerBuildBoundaries` 保留更早一次独立候选验收。

两次运行的源码闭包不同：早期枚举41个编译项，后一次枚举212个；应用同一边界修正后都只保留17份服务端顶层源码。实际DLL、执行目录和耗时也不同。因此两套报告分开归档，不能用后来报告覆盖早期记录或混称同一次运行。

以下每个文件的原执行路径为 `tests/ServerBuildBoundaries/<文件名>`；本次归档路径为 `tests/MergedGameplayHost/evidence/default-boundary-rerun/<文件名>`。文件内容逐字节保留原样，内部记录的执行路径不是归档后的相对路径：

- boundary-result.json
- business-host-test-build.command.json
- business-host-tests.command.json
- cli-demo-smoke.command.json
- default-server-build.command.json
- entry-result.json
- verification-summary.json

原路径、新路径及两次文件SHA256的完整对应关系见增量包根目录 `SOURCE_CONFLICT_RESOLUTION.json` 的 `unchangedStage04ArchiveMapping`。源码 `server/Jianxia2.Server.csproj` 的固定边界已存在于本包要求的基线中，本次不重复覆盖。

这些记录属于历史合并验收。包含任务273和最新客户端恢复修正的最终验收，以仓库根 `TRAINING_SKILLS_VALIDATION.json` 为准。
