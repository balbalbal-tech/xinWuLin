# 严格批次来源与有限21纯测试

本项目读取实际文件字节，先验证固定SHA、重复键/未知字段、整数和预算、技能资格、等级/槽/目标、装备与显式路线，再由有限策略准入。manifest不提供任意资源路径、URL或执行入口。来源目录1245项，其中136项属于当前NEW主动单impact代理。本轮有限能力21项，仅相对原18新增136/2314/2315。

本次实际纯415项通过；完整新Client的b663剑气manifest零业务变更准入和后续真实750项游戏检查分别记录于docs/combat-test-wudang-qi-live-20261011。纯测试不启动Godot、Host或业务mutation。

## 仓库根目录复现

使用.NET8，先显式build，再禁止隐式重编运行：

    dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --no-build --project tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj -- tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json tests/CombatTestSkillBatchManifest/manifests/wudang-sword-three.json tests/CombatTestSkillBatchManifest/manifests/wudang-qi-three.json

该已发布NuGet配置为112字节，与本轮实际clear配置逐字相同。五个参数依次是public source index、COVERAGE.json、物品目录、原ab066武当manifest、新b663剑气manifest。两份manifest分别经真实LoadFiles读取；各四buffer身份及末尾VerifyFrozen均被核验。不要用旧私有COVERAGE_INDEX替代public sidecar，也不要格式化raw SHA绑定的JSON。

stdout应有415条有序PASS SKILL_BATCH_MANIFEST标签和一个完整JSON终态。保留严格解析与原批次负例；真实旧finite18策略必须拒绝三个新增根技能和完整新manifest。新Registered21和Sword9只增三项，Sabre11逐值不变；其余115项可解析源代理仍不开放运行。子261/2317–2320由严格loader拒绝，效果行2472–2475由有限策略拒绝。BaselineFinite15Strategy.cs和新增BaselineFinite18Strategy.cs均是旧策略类名重命名的测试副本，只进pure项目，不进入Client编译。

## 实际场输入

场景：res://QA/CombatTestSkillBatchLiveProbe.tscn。

- COMBAT_TEST_BATCH_MANIFEST：上述wudang-qi-three.json
- COMBAT_TEST_BATCH_COVERAGE_INDEX：上述BATCH_SOURCE_INDEX.json
- COMBAT_TEST_BATCH_COVERAGE_DATA：上述COVERAGE.json
- COMBAT_TEST_BATCH_ITEM_CATALOG：上述catalog.json
- COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT：新的独立结果目录
- COMBAT_TEST_BATCH_VALIDATE_ONLY=1：仅准入，控制器尚未创建，业务变更0

真实运行还需完整普通Host启动/输出配置、全新隔离存档和全部原证据守卫。真实场使用默认剑none、白灰黑三兔、三个实际单次施放、9条CombatTest和3条Move。九buffer、实际前后PE/PDB与自然退出均须验证，不能将准入结果视为真实场结果。新runtimeSupportedSkillIds必须精确21；旧DLL消费合同不能套在新DLL上。

本批仅扩QA有限策略，普通Client/Host生产逻辑和既有136代理规则保持。原弹道、派生链和动作FX未接；各组件与历史结果分开计数。
