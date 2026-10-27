# NEW 全31图战斗 Host / Shared（独立模式）

基线是已验收 Guide1203 Host `f1e0bf39df634e39991501f8e49d8240b32243af1bc6e7b0f22508ba98743e2a`。本包新增实际 Host/Shared 分支，**不修改旧只读31图、Quest1201、Combat1202、Guide1203 的模式或存档**。没有运行9007或引擎，没有宣称 Windows 或原GS/AI/动态生成恢复。客户端另由 `new-world-all31-combat-client-20261026` 提供，最终物理集成由独立 lane 完成。

## 精确依赖与生产目标

- All31 registry package manifest `3a18f9e39b91ae3348e1fc7e163daf8a0cf3053b10c524d8b2ebeb1aa6ee7224`，内容SHA `a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990`。
- **生产文件：`config/new-configured-world/all31-monster-registry.v1.json`**，本包 `overlay/` 有同名实际文件。
- Core manifest `c4b4a020b402a2f0fb2c995bd6e37c5b539dbc16b4c0863343918ddb6eb0dd90`；assembly `All31Combat`。
- Store manifest `97815c2dbe4c079822996616b9dcdee0ca8928ec359b47bb307eee680f509120`；assembly `All31CombatAggregate`，namespace `XinWuLin.All31Combat.Persistence`。
- 完整当前31图配置SHA `b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8`；population decodedSHA `0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816`；两个身份由新Save严格检查，并要求全部31图资源/导航可用，不静默降为部分图。
- NPC source identity `320e81ce58726da1cf4b718ab3a8e5444aaa072380bfa288cc6ede4c60120b10`；1201 policy `84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7`。

31图精确为原29原生导航图 +168/170明确NEW point-road。没有把189配置条目或6097源Monster行当作原GS动态生成全集。6088固定战斗候选，仅 `SourceJoinCombat && !SourceUndead`；9不死/不参战源实体仍显示只读、不生成战斗HP；11个源Respawn=false永不自动复活。12个零候选图合法（源零怪图11，加只读实体所在map67）。每图完整子集hash与候选数可见冻结core的 `evidence/tests.json/mapScopes`。

## CLI 与存档（供启动器使用，不改启动器）

必须显式传入以下组合，所有输入/资源/存档路径用绝对路径：

```
--configured-world-profile new-configured-world-v1
--configured-world-all31-combat NEW-all31-source-gated-combat-quest1201-1203-v1
--configured-world-all31-registry <root>/config/new-configured-world/all31-monster-registry.v1.json
--configured-world-navigation NEW-map168-map170-point-agent-isolated-test-v1
--configured-world-config <root>/config/new-configured-world/maps.v1.json
--configured-world-assets <complete-client-resource-root>
--configured-world-population <root>/config/new-configured-world/population.packed.v1.json
--configured-world-npc-source <root>/config/new-configured-world/npc-readonly-source.v1.json.gz
--configured-world-quest-execution NEW-worlddb-quest1201-execution-v1
--configured-world-quest-policy <root>/config/new-configured-world/quest1201-new-policy.v1.json
--configured-world-start-map 1
--data-dir <root>/runtime/saves-new-world-all31-combat-v1
--port <explicit-port>
```

示例的 `maps.v1.json` 必须是上述b4b精确内容。开发测试使用 `experimental-road170-profile-integration-20261026/overlay/config/configured-world/maps.NEW168-170.v1.json`，不是旧29图文件。其余生产配置具体复制目标由启动器/物理包保持原约定，内容pin必须一致。

StartMap 不限1；31图内其他起点可用，实际TCP已测试36（930行）与168（0行）。未指定时沿用配置Host默认起点选择，不隐含跳到任务NPC。新mode内部自动启用同一个aggregate里的任务1201/1202/1203，不得同时传旧 `--configured-world-combat` 或 `--configured-world-guide`。Root launcher 的 `-All31Combat` 应与 NativeOnly/Combat1202/Guide1203/SourceMotion 显式互斥、隐含Quest1201；本包不改root launcher。

独立save文件：
- `all31combat-world.profile.json`
- `all31combat.access-token`（只供本地认证，不打入日志/manifest）
- `all31combat-world.lease`
- `aggregate/`（schema4，新多图content-addressed store）

只允许空目录创建或同profile原目录恢复。拒绝外来文件、错pin、旧profile、符号链接与不完整存档，不迁移、不重置、不删除旧数据。所有地图共用这个真实aggregate；不是每图新人物或另一个XP文件。

## 原子跨图与明确NEW规则

每图独立snapshot含完整源身份、map/runtime/epoch、全registry SHA、完整地图子集SHA、instance/HP/generation。进入未知图用Genesis，返回用Restore/Resume，严格新epoch且保留HP/代数。`PrepareMapEntry`生成owned journal，临时目标context仅用于该次Genesis/Resume原子CAS；持久确认后才更新Host current并发State/Roster/Health，旧map journal与core退休。

逻辑时钟明确NEW：不活跃/离线图暂停，从最后**已提交**ObservedAt继续，离图前未提交的空闲时间也可保守丢失；不墙钟补算、不早复活。HP100、伤害25、XZ距离1.5、每图owner冷却750ms、源true死亡30秒复活，静态目标无AI/反击/原版平衡承诺。真实geometry始终调用当前catalog.ContainsSegment，原生图走原生导航，168/170走已标注的NEW point-road几何，不假造碰撞。

未知磁盘结果会关闭当前会话而不发成功回执或目标地图状态。**连接失败不代表事务未提交**：重连只能信任恢复后的完整磁盘before/after。真实Host测试对Genesis与Resume各7个真实disk fault hook验证这一点；测试专用reflection仅选择已有fault hook，没有增加生产调试接口或假journal。

## 任务与自动只读查询

- 1201原来源NPC对话/nonce → NEW70，1202仅map1/source1087实际死亡三次→提交NEW200，1203明确NEW Guide2人工确认→提交650；奖励和死亡消费全在同一aggregate，完整链总920。
- 三个任务的执行都限定source map1；其他图仍可NPC只读互动/旅行，不把普通NPC或地图到达当任务完成。
- Guide Read/Cancel 不清移动队列、不flush位置、不退NPC/1201/1202能力。外图普通Read返回 `world_or_owner` 无View/cap/receipt，不断线；客户端外图不自动发任务Read。格式错误的Read/Cancel含NPC目标不能被codec承认为只读有效请求。
- 1202 Progress 不flush/不清移动，不发历史RewardReceipt或能力；新mode下63021真实标识新mode/a679，不冒用旧9cce。
- 返回map1时重建1201实际会话，撤销离图旧能力；Guide连接代数取真实store connection generation，不与map epoch混淆。

## 新typed协议（旧63001–24不改，25–27继续保留）

Root批准：63028 `NewConfiguredAll31Attack`；63029 `NewConfiguredAll31HealthPage`；63030 `NewConfiguredAll31AttackResult`。定义在 `overlay/shared/New_ConfiguredAll31CombatProtocol.cs`。

每页32行，最多30页，map36为930行/30页。空候选图严格1页/0行；仍必须验证map/runtime/epoch/instance/registry/subset/checkpoint/完整snapshot hash。hash计算是 `NewConfiguredAll31CombatProtocol.Hash(NewConfiguredAll31HealthSnapshot)` 的Web JSON SHA256，覆盖完整按EntityId排序的行集合，不是单页hash。LifeId是字符串 `instance:entity:generation`，不是旧long。

WorldRevision是该次快照的完整围栏，不应强求等于后续移动最新revision。相同CombatRevision可在更晚world revision重发，但instance/checkpoint/每行内容必须完全相同。旧map/epoch页丢弃，当前scope矛盾hash不得发布。JoinResult新增可选 `All31CombatInstanceId`、`All31MapSubsetSha256`，旧模式不发这些字段。旅行后按新地图epoch重新绑定完整页，不把旧地图HP带入新图。

## 构建、验证和边界

`build/prepare_server.py` 从精确f1e0实际项目构建输入生成本包Shared/Host显式编译项目；实际输入/pins在 `source-inputs.json`。先编Shared、再Host，Release .NET8，使用离线NuGet.Config。独立物理集成可复制已固定依赖DLL到本地后重新编译Shared/Host/Client，避免写回旧包；应另记录新物理编译hash/PDB/资源闭包。

证据仅真实TCP/Host及真实Linux磁盘；引擎、Windows执行、用户本机验收均NOT_RUN。初始76检查脚本误把Travel/Rejected63004/63005反写，修测试后通过，未因此放宽生产代码。完整结果和当前实际artifact SHA在manifest及 `results/summary.json`。旧readonly31和standalone1201的本包兼容测试是实际启动/Join/roster smoke，不冒称完整任务UI通过；旧1202/1203则重跑完整TCP任务与restart。

不会将测试存档、token或活capability包含进可发布manifest。`results/client-fixtures` 是真实安全health/无能力任务样本，供独立客户端分页与任务校验重放。
