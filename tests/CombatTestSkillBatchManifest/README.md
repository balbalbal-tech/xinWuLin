# 严格批次来源与有限31纯测试

从实际文件字节验证固定SHA、重复键/未知字段、整数和预算、技能资格、等级/槽/目标、装备和显式路线，再由有限策略准入。manifest不能提供任意资源路径、URL或执行入口。来源1245项，其中136项是当前NEW主动单impact代理；本轮有限能力27→31，只增加剑类1030/2410/2411/131。生产规则没有为测试修改。

纯504项已实际通过，完整新Client和两份新manifest的零业务变更admission分别通过。三原图根的后继真实708项游戏检查见docs/combat-test-sword-remaining-three-live-20261011；131的真实结论须另场证据。

## 仓库根目录复现

使用.NET8，显式build后禁止隐式重编：

    dotnet build tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj --configfile tests/CombatTestFeedbackNuGet.Config
    dotnet run --no-build --project tests/CombatTestSkillBatchManifest/CombatTestSkillBatchManifest.csproj -- tests/CombatTestSkillBatchManifest/BATCH_SOURCE_INDEX.json docs/combat-test-all-skills-coverage-20261011/COVERAGE.json server-business/Online/CombatTestItems/Resources/catalog.json tests/CombatTestSkillBatchManifest/manifests/wudang-sword-three.json tests/CombatTestSkillBatchManifest/manifests/wudang-qi-three.json tests/CombatTestSkillBatchManifest/manifests/kunlun-primary-three.json tests/CombatTestSkillBatchManifest/manifests/kunlun-advanced-three.json tests/CombatTestSkillBatchManifest/manifests/sword-remaining-three-own-icons.json tests/CombatTestSkillBatchManifest/manifests/sword131-generic-single.json

已发布112字节NuGet配置与本轮实际clear配置逐字相同。九个参数依次为public index、COVERAGE、物品目录、旧ab066、旧b663、旧7f2010、旧3ba09、新25a66、新dbf37。六manifest各经LoadFiles读取，四buffer身份与结束VerifyFrozen均验证；不要重格式化raw SHA绑定JSON。

stdout应有504条有序PASS SKILL_BATCH_MANIFEST和一个完整JSON终态。Registered31、Sword19只新增四根，Sabre11逐值保持；旧finite27实际策略副本必须拒绝四根及两份完整新manifest。派生255/1045/1051/2412/2413/2414与2472–2475效果子项严格拒绝。其余源代理未因可解析而自动开放。BaselineFinite15/18/21/27Strategy.cs是旧策略仅改类名的纯测试副本，只进pure，不进入Client。

131单独允许source显式null图键→admitted空字符串，必须标明generic及技能文字；专属图冒认、借图、非空generic键、和其他技能混组均拒。1030/2410/2411仍严格要求各自原图，三项不能借用131例外。

## 实际场输入

场景res://QA/CombatTestSkillBatchLiveProbe.tscn使用：

- COMBAT_TEST_BATCH_MANIFEST：sword-remaining-three-own-icons.json或sword131-generic-single.json，分别独立运行
- COMBAT_TEST_BATCH_COVERAGE_INDEX：BATCH_SOURCE_INDEX.json
- COMBAT_TEST_BATCH_COVERAGE_DATA：COVERAGE.json
- COMBAT_TEST_BATCH_ITEM_CATALOG：catalog.json
- COMBAT_TEST_SKILL_BATCH_LIVE_OUTPUT：新的独立输出目录
- COMBAT_TEST_BATCH_VALIDATE_ONLY=1：只做准入，控制器未创建，业务变更0

真实运行另需普通Host启动配置、新隔离存档和原证据守卫。三原图manifest默认剑none/白灰黑，9条CombatTest＋3条Move；131单技默认剑none/白兔，7条CombatTest＋1条Move，cast零基索引5、return6，四库存revision[5,5,6,7]。实际Hit/Miss或未知结果不能通过重试改写。两场同一实际producer、独立save，分别完成九buffer与前后PE/PDB和自然退出；runtimeSupportedSkillIds精确31。

原状态条件、派生链、弹道和动作FX未因本QA扩展恢复；通用图标只声明未对应，不能称原图还原。组件、各场实际和历史结果分别记录。

## Default loadout configuration identity revision

The active item catalog now contains explicit NEW five-slot default-selection data. Its item rows are unchanged. BATCH_SOURCE_INDEX.json, the client admission pins, and all 13 active manifests are revised atomically; six exact-buffer test goldens are recomputed from those bytes. Old hash mentions above identify historical validation, not the new buffers. Historical evidence reports are not rewritten.
