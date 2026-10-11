# 严格批次来源与有限18纯测试

本项目读取四份真实字节输入，先验证固定SHA、重复键/未知字段、整数和预算、技能资格、等级/槽/目标、真实装备与显式路线，再由有限策略准入。manifest不提供任意资源路径、URL或执行入口。来源目录1245项，其中136项属于现行NEW主动根技能单impact代理；本轮有限能力为18项，仅新增128/129/130。

本次实际纯测试389项通过；新完整Client的ab066武当manifest零业务变更准入及后续真实696项游戏检查分别记录于docs/combat-test-wudang-sword-live-20261011。纯测试不启动Godot、Host或业务mutation。

## 仓库根目录复现

使用.NET8，先显式build，再禁止隐式重编运行：

    dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --no-build --project tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj -- tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json tests/CombatTestSkillBatchManifest/manifests/wudang-sword-three.json

该已发布NuGet配置为112字节，与本轮实际clear配置逐字相同。四个参数依次是public source index、COVERAGE.json、物品目录和实际manifest。不要用旧私有COVERAGE_INDEX替代public sidecar，也不要格式化raw SHA绑定的JSON。

stdout应有389条有序PASS SKILL_BATCH_MANIFEST标签和一个完整JSON终态。保留原严格解析测试；新增测试真实调用旧finite15策略，要求它拒绝三个新根技能及完整新manifest；新finite18只增三个ID，其余118个源代理仍不开放运行。子252/253/254被实际严格loader拒绝。BaselineFinite15Strategy.cs只是旧策略类名重命名的测试副本，不进入Client编译。

## 实际场输入

场景：res://QA/CombatTestSkillBatchLiveProbe.tscn。

- COMBAT_TEST_BATCH_MANIFEST：上述wudang-sword-three.json
- COMBAT_TEST_BATCH_COVERAGE_INDEX：上述BATCH_SOURCE_INDEX.json
- COMBAT_TEST_BATCH_COVERAGE_DATA：上述COVERAGE.json
- COMBAT_TEST_BATCH_ITEM_CATALOG：上述catalog.json
- COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT：新的独立结果目录
- COMBAT_TEST_BATCH_VALIDATE_ONLY=1：只准入，控制器尚未创建，业务变更0

真实运行还需完整原Host启动/输出配置、全新隔离存档与全部原证据守卫，不能仅把validate标志改为0就当验收完成。真实场使用默认剑none、三兔、三次实际施放、9条CombatTest和3条Move；同九buffer、前后PE/PDB及自然退出均要验证。新运行的runtimeSupportedSkillIds必须精确18；历史旧DLL的消费合同不能套在新DLL上。

原生组件、其他技能历史结果和本次纯389/实际696分开计数。本批仅扩QA策略，普通Client/Host生产逻辑和既有136代理规则不变。
