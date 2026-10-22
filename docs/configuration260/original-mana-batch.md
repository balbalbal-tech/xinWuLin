# 已支持技能的原GS耗蓝批量链

基线暂为259候选，正式commit待发布方绑定。权威是balbalbal-tech/gs@5988037fa7f800370581c30c23d3b12a37655a9c的完整服务端Lua，不使用worlddb截取字段代替服务器规则。

本批统一来源清单覆盖现有18个付费根；首组9个（2359/2360/24/27/25/28/31/116/722）经同一bounded-mp-l1-v1只读Lua成本解析器导出，不再按技能写switch。18条来源清单不含成本数值；每个可定位脚本记录原GS path、Git blob、SHA256、长度，helper同样固定。原Lua读取使用既有受限桥2MiB/100000指令预算，只查询L1 SKILL_LEVEL_COST_ATTRIB，任何其他host操作、非MP/重复/缺成本/未知include均拒绝。

实际生产消费者链：原字节验证→原Lua成本→ExportSkillManaDefinitions→ordinary-skill-mana.generated.json→既有sealed ConfiguredSkillManaDebit生成表。Host完整定义作为兼容一致性检查，不替代本批原成本；不一致时明确拒绝生成，而非自动放宽存档/技能定义。NEW时机、装备、协议和冻结摘要未改。没有新增技能或运行期JSON授权。

另外9项在source-report显式列legacy fallback。current-batch-not-validated表示已有原文件映射但本轮尚未验证该族的提取路径；local-source-path-not-yet-mapped表示未完成本地原脚本定位。二者都不是“原GS不支持”。保留其现有Host成本，不声称这些已接原来源，未来依证据逐批缩小fallback。

工具仍为python3 tools/update_skill_mana.py --dotnet /path/to/dotnet，--check同时检查生产投影、生成C#及supported/unsupported报告，不能静默丢失未覆盖技能。

tests/OriginalManaBatch/run_tests.py运行来源负测与真实传播：隔离允许Lua fixture成本从2改9，经相同解析器与生成器编译实际生产sealed token类，Require读取9并拒绝旧2；不修改生产固定SHA或原成本，也不增加技能分支。冻结定义漂移仍被生产检查拒绝。这是成本通路验证，不是完整伤害/世界/客户端施法验证。

## 复核后的准确边界

本批是“原来源批量核验与生成增量”，尚未消除 Host 的第二份成本事实。ExportSkillManaDefinitions/Program.cs 对原成本与 Host 定义逐项比较，成本漂移时拒绝；demo 同样比较。不能把这一兼容冻结限制称为原 GS 的限制，也不能声称修改原配置就能自动改动生产 Host。

上述传播 fixture 仅证明 Lua 解析器→token 生成器→实际 sealed token 类的成本传播。它没有调用完整 update_skill_mana.py/ExportSkillManaDefinitions 链，没有证明 Host 定义、shared 准入、存档或客户端随新成本更新。全部 18 个生产成本未变时的 Host/169 来源/125 生命周期/113 registry 回归通过，与“允许修改成本的端到端通过”是不同结论；后者本批未实现。

## 具体约束与后续 cost-only v2 计划

- ActiveSkills/BladeRootCombatDefinitions.cs 的历史 Catalog9..43 共享 Create/WithRequirement，成本参与配置摘要，不能把这些构造器整体替换成当前可变成本；Catalog44 也应在迁移时新增冻结快照。
- shared/MobileBladeRootAdmissionShapes.cs 的 Rows、Matches、RequirementFor 与 MobileLuohanRootProtocol.cs 的 IsRequirementValid 共同锁定旧成本及要求，单独改 ManaCost 会被拒绝。
- BusinessStore.MobileTumoDemo.cs 的 RequireDefinition/DefinitionFor 按身份及摘要解读旧收据；同 ID 原地换摘要会令旧查找选中新记录，不能以新成本解释旧收据。
- BusinessStore.MobileBladeRootCombat.cs 的历史 witness 绑定旧定义摘要。需独立保留旧解释，并让新 receipt 带明确新身份/摘要。
- BladeActionDefinitions.cs、MobileBladeActionProtocol.cs、BusinessServer.MobileTumoDemo.cs 的 MP1 demo 域，以及 RootWeaponSourceConfig/RootWeaponCombatArithmetic 的 MP3 武器域，不属于下一步七刀根 v2 范围。

后续独立候选 261：限定原有 2359/2360/24/27/25/28/31 七刀根，先用不依赖 Host 的固定来源解析工具导出一个共享生成成本域，再编译 Host 当前定义、shared 准入与客户端校验，最后导出 debit。旧 catalog、旧摘要及旧 receipt 解释保持独立，新 current catalog/definition identity 和成本域摘要显式区分 v2。不能只在 exporter 删除成本比较，也不能依靠运行期 JSON 任意构造授权。实际生产数值仍保持原值。

验收必须实际运行完整工具：隔离复制来源及更新测试 pin，将一条原 Lua 成本从 2 改为 9，生成→Host 定义→shared 准入→debit→真实 prepare/commit/apply 消费同一 9；旧 v1 收据仍以原 2 解读，重放不重复扣费，客户端成本检查同源。非法/重复/缺失来源、源摘要漂移、错版本/错成本/篡改摘要拒绝。完整旧 catalog 黄金值、旧存档/收据、demo MP1、武器 MP3 与其他 11 个成本域不变。此计划尚未在 260 实施。
