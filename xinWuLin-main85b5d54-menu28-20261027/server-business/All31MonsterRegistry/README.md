# 全31图 Monster 源身份注册表（未接Host）

## 已确认的分母，不等于可击杀数量

固定 WorldDB `53a80b38…c4bb7`、已保留population decoded `0cc8f13d…f9816` 与当前31图配置 `b4b755eb…64a8`，重解原二进制表并逐行核对：

- **6097个源投影Monster、64个prototype**；不是全部原GS动态生成量，也不是可击杀6097。
- 排除**748源NPC、78源Portal**；另有**31个NEW旅行guide**，不能把这些guide计入原NPC分母。
- 当前31图是原29张native图 + **168/170显式NEW point-road**。两图配置availability仍为SourceReferenceConversionFailed，不能把point-road写成原native导航恢复；两图源NPC/Monster/Portal均0。
- 11张零源Monster图：2、12、22、25、29、33、38、71、107、168、170。零行不证明原GS地图没有动态怪物；正常地图渲染/NPC/传送与零怪并不冲突。
- 最大单图map36为**930目标**，32行分页需**30页**，不能沿用map1的7页上限。逐图分母和预算见 `MAP-BUDGETS.md`、`evidence/coverage-and-policy-groups.json`。

## 下一阶段默认保守分组

|来源标志组|实体数|prototype数|地图分布|下一NEW建议|
|---|---:|---:|---|---|
|isJoinCombat=false|1|1|67:1|不准攻击|
|isUndead=true|9|9|1:8，67:1|不准固定击杀，等待原动态机制或明确限定NEW政策|
|上述两组交集|1|1|67:1|只排除一次|
|排除上述两组后的固定击杀候选|6088|55|完整分布见JSON|仅候选，仍无HP/伤害/奖励授权|
|isRespawn=false|11|3|1:9，3:1，105:1|不得套用30秒自动复活|

map67源Monster为spawn46351/prototype4316/model1653，isJoinCombat=false且isUndead=true；仍应按原投影显示，但不能因“Monster”标签就获得攻击资格。map1源218个Monster，排除8个undead后恰好210个1087，与旧隔离核心分母一致。候选为0的图因此是12张（多map67），与11张**源**零怪图要区别。

**本注册表combatPolicyBound=false。没有赋值或伪装原HP、伤害、AI、掉落、XP。** 后续若使用固定NEW HP100/damage25等，必须另立经审计玩法策略并遵守上述保守限制，不修改已验收1202/1203 profile。sourceRespawn=true也不是原版30秒证明；只是允许未来单独明确NEW调度政策的源标志。

## 源身份和哈希域

`config/registry.v1.json`：7,512,328 bytes，SHA256 **a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990**。

每条保留 map/sourceMapType/runtimeMap、entity/spawn/prototype/model、XYZ/朝向、role/table、原生成条件字段及原proto flags：

- `binarySpawnRowSha256`：**原creature_spawn二进制序列化单行切片SHA**，精确等于population.SourceRecordSha256；不是投影合并对象hash。
- `canonicalDecodedSpawnSha256`：原完整解码spawn行、sorted keys UTF8 canonical JSON SHA；与binary域不可混用。
- `binaryPrototypeRowSha256` / `canonicalDecodedPrototypeSha256`：对应完整char_prototype单行的两个独立域。
- 原modelId作为身份保留；将来无赖占位网格是展示策略，不能改变prototype/源model身份或决定击杀资格。
- RuntimeMapId=1000000+clientMapId是**NEW命名空间**，不是原GS地图配对。

生成器从WorldDB再次读取所有原spawn/prototype，核对6097集合与独立按原charElite/charRace分类导出的Monster集合完全一致；不仅对着目标总数凑齐。NPC/portal采用现有已固定投影分类政策，不冒充原服务器阵营/敌对逻辑。源staticobject_spawn201/prototype1087为Portal，永不进入creature_spawn Monster集合。

## 数量/生成条件审计

原 `CreatureSpawn.LoadFromBuffer` 没有独立count/quantity字段。确有 flags(isRespawn/isPlaceholder)、level、round、map_type、idleType、wayPointId、stageIndex、trait。6097行的round/stageIndex/trait/idleType/wayPointId均0，placeholder全false；完整原行在 `config/source-support.json`，不是删除未知字段后误称原行为无条件。

原CharPrototype含 `isUndead/isLossless/isJoinCombat/isActivity/isClientInvisible/isOutCombatRevive`、charForce、aiScriptId、spawn/dead/play script引用、min/maxRespawnTime/deadDisappearTime等。64个prototype中59个aiScriptId非0、8个playScriptIds非空、spawn/dead脚本列表均空。本包只保存/统计，不执行原Lua/APK/GS/C#，不从这些引用猜出HP、时间单位或触发条件。

另恢复原客户端 `MapRandSpawn` schema：表名auto_map_rand_spawn，字段Id/npcId/lmIds/cycleType/strTimes。**本固定WorldDB索引没有该表**；源码存在并不等于有可用的全部动态生成记录。auto_map_special可解码，但当前31图对应行0。未导出的GS表、脚本生成、活动/波次、服务器动态条件和地图满额规则仍unknown。

因此当前**一行一实体是NEW preview-all-retained-rows投影政策**，不是原GS实体总量/动态生成算法复原；禁止将stage/trait为0解释为所有服务器生成条件都不存在。

## 可直接采用的严格loader

`src/All31Registry.csproj` → assembly `All31MonsterRegistry`，namespace `XinWuLin.All31SourceMonsters`。

```
var registry = All31Registry.LoadFile(absoluteRegistryPath);
var map36 = registry.ForMap(36); // ImmutableArray:930 source Monster rows
var budgets = registry.Budgets[36]; // maximumRuntimeTargets930, healthPagesAt32=30
var configuredSubset = registry.SelectMaps(new uint[]{1,3,168}); // subset of pinned31 only
```

- 8MiB输入上限、绝对普通文件、精确registrySHA、JSON深度/节点预算、重复属性/未知字段/非严格数值拒绝。
- 完整31图/6097行、唯一排序entity、source角色/table/runtime命名空间、4个哈希域、每图计数/排除分母/分页预算重新检查；返回不可变集合。
- 选择范围可配为31图的非空无重复子集；未知图/重复/超过31拒绝，读取0目标图返回空集合。
- 此loader不分配生命generation、不持有HP、不授权客户端damage/death，不自动生成或执行场景对象。旧map1 combat registry/core/Host完全未改。
- 零目标图health传输应显式发布空快照/clear，而不是等待不存在的数据页；`healthPagesAt32=0`只是行预算，不替Host设计协议。

## 重跑

```
python new-world-all31-combat-registry-20261026/tools/generate.py \
 --worlddb map-source-linkage-20261025/inputs/worlddb.bin \
 --population semantic-integration-20261025/src/config/new-configured-world/population.packed.v1.json \
 --maps new-world-all31-combat-registry-20261026/config/maps.source.json \
 --scope new-world-all31-combat-registry-20261026/config/scope.json --out /tmp/all31-replay
python new-world-all31-combat-registry-20261026/tools/validate_source.py
python -m unittest discover -s new-world-all31-combat-registry-20261026/tests -p test_source.py -v
dotnet build new-world-all31-combat-registry-20261026/tests/Tests.csproj --configfile new-world-all31-combat-registry-20261026/NuGet.Config
dotnet new-world-all31-combat-registry-20261026/build-artifacts/bin/Tests/Debug/net8.0/Tests.dll new-world-all31-combat-registry-20261026/config/registry.v1.json
```

127个C#loader断言通过（变更身份/哈希数据由精确pin拒绝）；15个Python测试方法及其逐字段负例子循环通过，独立对完整源support检验字段/哈希域而非只测试pin。6097源行、64原型完整语义核对通过；生成器重跑输出逐字节一致。无当前Host接线、引擎战斗或Windows/GPU验证声明。
