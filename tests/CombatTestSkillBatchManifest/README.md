# 严格批次来源与有限27纯测试

从实际文件字节验证固定SHA、重复键/未知字段、整数和预算、技能资格、等级/槽/目标、装备和显式路线，再由有限策略准入。manifest不能提供任意资源路径、URL或执行入口。来源1245项，其中136项是当前NEW主动单impact代理；有限运行能力本轮由21扩为27，仅增加昆仑1020/1021/1024/2343/2344/2345。生产规则没有为测试修改。

纯456项已实际通过，完整新Client和昆仑两份manifest的零业务变更admission分别通过。基础三项后续真实972项游戏检查见docs/combat-test-kunlun-primary-live-20261011；进阶三项的真实结论须另场证据，不能从admission推定。

## 仓库根目录复现

使用.NET8，显式build后禁止隐式重编：

    dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --no-build --project tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj -- tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json tests/CombatTestSkillBatchManifest/manifests/wudang-sword-three.json tests/CombatTestSkillBatchManifest/manifests/wudang-qi-three.json tests/CombatTestSkillBatchManifest/manifests/kunlun-primary-three.json tests/CombatTestSkillBatchManifest/manifests/kunlun-advanced-three.json

已发布的112字节NuGet配置与本轮实际clear配置逐字相同。七个参数依次为public index、COVERAGE、物品目录、旧ab066、旧b663、新7f2010、新3ba09。四份manifest分别经LoadFiles读取，每份四buffer身份和结束时VerifyFrozen均被验证；不要重格式化这些raw SHA绑定JSON。

stdout应有456条有序PASS SKILL_BATCH_MANIFEST和一个完整JSON终态。Registered27、Sword15只新增六根，Sabre11逐值保持；旧finite21实际策略副本必须拒绝六根及两份完整新manifest。七个子效果1035/1036/1039/2346/2347/2348/2349严格拒绝，其余109项源代理未因可解析而开放。BaselineFinite15/18/21Strategy.cs均是旧策略仅改类名的纯测试副本，只进pure项目，不进入Client。

## 实际场输入

场景res://QA/CombatTestSkillBatchLiveProbe.tscn使用以下输入：

- COMBAT_TEST_BATCH_MANIFEST：kunlun-primary-three.json或kunlun-advanced-three.json，分别单独运行
- COMBAT_TEST_BATCH_COVERAGE_INDEX：BATCH_SOURCE_INDEX.json
- COMBAT_TEST_BATCH_COVERAGE_DATA：COVERAGE.json
- COMBAT_TEST_BATCH_ITEM_CATALOG：catalog.json
- COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT：新的独立输出目录
- COMBAT_TEST_BATCH_VALIDATE_ONLY=1：只做准入，控制器未创建，业务变更0

真实运行另需普通Host启动/输出配置、全新隔离存档和原证据守卫。每份manifest均默认剑none、白灰黑三兔、三个实际单次施放、9条CombatTest＋3条Move；实际Hit/Miss或未知结果不能通过重试改写。两场应同一实际producer、独立save、分别完成九buffer与前后PE/PDB、自然退出核验。runtimeSupportedSkillIds必须精确27。

原弹道、派生链、状态条件和动作FX不因本QA扩展而恢复；图标使用各自来源，不借其他技能资源。组件、各场实际和历史结果分开计数。
