# NEW quest1201 纯状态模型 v1

**隔离、可复用 C#/.NET 8 模型；不是已接入 Host 的任务功能，不是原服务器语义恢复。**

固定 `quest1201-new-policy.v1.json` SHA256：
`84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7`。
`PinnedPolicy.Load` 对完整输入字节强 pin；改空白、换任务或泛化其他规则均拒绝。

验证：104 项 console 检查通过，build 0 warnings/0 errors。完整结果见 `results/tests.json`。
无 NuGet 包；`NuGet.Config` 清空源。

```bash
DOTNET=/path/to/dotnet ./run-tests.sh ../config/quest1201-new-policy.v1.json
```

脚本仅编译纯模型/console tests，读取固定配置并写本目录 QA 结果；不启动引擎/Host、不联网、不读 token/真实存档。
`build-artifacts/` 全部为临时 SDK home/bin/obj，**禁止进入源码发表或恢复备份包**。没有删除它们。

## 已实现的唯一 NEW 流程

```
NotAccepted --Accept(publisher spawn13154)--> Active
Active      --trusted Talk(verifier spawn13420, prototype1002,
                         conditionIndex0, dialogueGroup1201200)--> Ready
Ready       --Submit(verifier)--> Completed + 70 Exp
```

- 初始显式 test seed：新侠客，level1/career enum1/sect0，XP0，空库存；不是从 configured save 合成属性。
- career 判断采用固定 NEW `(2U & (1U << careerEnum)) != 0`；level≥1，源 maxLevel0 按 NEW 无上限处理。
- questionId0按冻结 NEW 规则禁用问答、忽略源 option1；源 chance0/isExtra=false 只在此候选中按 NEW 固定70 Exp一次。
- 不升级 level、不取消、不重复、不运行脚本、不增删任何库存条目；取消费用等源字段不因此被宣称恢复。
- 经验 `checked long`，溢出拒绝整个 proposal；没有编造玩法经验上限。
- Accept/Submit 使用**当时服务端完整正数量库存快照**。4096指不同字典 key 的结构上限，不是原版格数/负重；Count≥4096拒绝。未知/空白/控制字符 key、非正 int 数量、超结构上限快照均拒绝。
- 实际库存不来自初始 seed，也不会被 seed 覆盖。`State.Genesis.Inventory` 仅是测试历史起点；当前库存只取 `TrustedWorldContext.Inventory`。
- 严格匹配固定 map1、当前服务端 epoch/generation、NPC entity/spawn/prototype/sourceRecordSha256和固定源NPC坐标，服务端玩家坐标 XZ距离≤1.5；非有限坐标拒绝。这里的服务器范围门禁是 NEW 规则，不冒称原版服务端检查。

## 可信边界：Talk 不是菜单点击

`Request` 的 Talk 必须是**未来 Host 已认证且已验证对白完成的一次事件**。模型只消费这一可信完成事件，并核固定 condition0/group1201200及当前接触身份/距离。

模型本轮**没有**实际对白 UI、播放完成检测、delivery nonce、capability token、权限签名、网络 handler 或账户绑定。固定 group/index 不能证明对白真的播放完。原客户端正常翻完对白才发送161，普通关闭不发送；未来 adapter 必须验证来源对白组、一次delivery、当前接触、取消/重复回调和会话身份，才可调用 Talk。只读菜单仍不得执行任务。

`ParseRequest` 只做严格结构解析，**不是认证/授权器**；未知字段、重复字段、缺必填字段、非字符串/未知 action 等拒绝。`Apply` 还拒绝未知 schema、其他 quest、错误phase、旧revision、op ID重用改payload、错误身份/距离/epoch/generation、资格/容量不符。

## API 与不可变 proposal

Namespace：`XinWuLin.NewQuest1201`，主文件 `src/QuestModel.cs`。

```csharp
var policy = PinnedPolicy.Load(pinnedJsonBytes);
var current = QuestModel.CreateFreshSeed(policy); // fresh isolated schema only
var outcome = QuestModel.Apply(policy, current, trustedRequest, trustedContext);
```

- `QuestState` 只读；其 profile、库存字典、receipt集合不可变。成功返回新 State，拒绝保留原 State 引用和原序列化字节。
- `ApplyResult.Success` = **校验成功并生成 proposal**，绝不是落盘/Host成功确认。
- `Request` 必填：SchemaVersion1、QuestId1201、Action、OperationId、ExpectedRevision、MapId1、Epoch、Generation、EntityId、SpawnId、PrototypeId、SourceRecordSha256、ConditionIndex、DialogueGroupId。Talk要求0/1201200；其余操作要求-1/0。
- `TrustedWorldContext`：服务端当前 MapId/Epoch/Generation、PlayerPosition、固定 NpcIdentity、完整 `ImmutableSortedDictionary<string,int>` 库存快照；**不得直接从客户端 JSON 构造**。
- 成功 proposal 返回 `ExpectedCheckpointSha256` **和** `ExpectedInventorySha256`。未来持久化必须同时 CAS 验证当前 journal checkpoint 与当前库存完整哈希，再在单次原子提交中写 XP、phase、revision、receipt。若任一不匹配或写入失败，不发布 proposal、不更新内存current、不确认操作成功。
- 模型不写文件。测试中的 CAS/写入失败只是内存模拟，真实事务/CAS适配器尚未实现。
- `CreateIsolatedFixture` 仅给逆向测试/本模型历史恢复准备可信初始角色，不能暴露给客户端，也不是旧存档迁移入口。

## 重放与当前世界

operationId限制为1..96位ASCII字母数字/下划线/连字符，绑定全部Request的规范序列化哈希。

- 完全同op同payload重放可返回 `WasReplay=true`、原receipt和**当前**State，不能把Completed回滚到当时Active，也不再发70Exp/递增revision。
- 当前世界/库存结构仍先验证；旧epoch/generation的重放也拒绝。
- 同op改payload拒绝。Completed再用新op Submit拒绝。
- `WasReplay=true` 是只读返回；未来Host不要再次提交receipt或奖励。

## 快照、receipt链、防篡改限度

`Serialize` 返回纯字节；`Restore(policy, bytes, expectedCheckpointSha256)` 不做任何I/O。

每条receipt保留 Request、当时可信上下文（含完整库存）、库存digest/count/容量判断依据、前checkpoint、前receipt hash、变更前后phase、XP delta、后content hash。恢复时从Genesis重演最多3条操作，再逐字段/字节验证receipt、最终XP/phase/revision/checkpoint。JSON重复/未知/缺必填字段不接受；库存按Ordinal顺序规范序列化。

### 有界恢复预算（NEW格式规则，不是原背包容量）

Request最多16 KiB；snapshot最多16 MiB。每key上限128个UTF-16 code unit，合法字符最坏JSON转义每unit6字节；每条再含引号/冒号/逗号及最多10位正int数量，即≤782字节。snapshot最多Genesis+3个receipt context四份库存：`4 × 4096 × 782 = 12,812,288 B`，另留32 KiB给本v1固定字段/角色名/3条receipt，仍小于16 MiB。`Apply` 在返回成功proposal前也序列化检查预算，不能成功提交后才发现不可恢复。

边界测试实际完整Accept→Talk→Submit→Serialize→Restore：4095个128-unit ASCII key产生2,330,430 B快照；4095个128-unit中文+有效代理对key、最大正int数量和长角色名产生12,814,031 B快照，均逐字节回读一致。孤立高/低代理字符拒绝，防止无效UTF-16被JSON替换后碰撞成重复key。未来若扩展字段或receipt数，必须重新推导预算并改schema，不可沿用本结论。

**普通SHA/hash-chain不是签名。** `expectedCheckpointSha256` 必须来自快照之外的可信CAS/存储锚，不能拿同一个未可信JSON里的hash自证。测试覆盖替换成另一条合法重算历史仍被原可信锚拒绝。持久化适配器负责防rollback和锚保护；没有秘钥、HMAC或服务端安全基础设施被假装实现。

## Fresh-only未来Host门禁（未实施）

真正接Host必须新建独立 **fresh quest-enabled save/schema**，版本化保存profile、XP、journal、receipts和可信锚。

- **不得**给既有 `NEW configured` 存档自动补 level/career/XP/journal。
- **不得**将旧存档、旧BusinessStore或“已有Inventory”静默迁移成此模型。
- 配置里的 `isolated-versioned-save-extension-no-silent-old-save-import` 在此严格解释为 **fresh-only**。
- 当前旧 configured save仅Name/Position/Inventory；本模型没有读取它，模拟旧shape恢复也明确拒绝。
- scene→population→任务互动的验收顺序不变；pure模型通过不等于场景人口/客户端任务可互动。
- UI如需展示，须另有只读ViewSnapshot + 真正服务器capability/expiry/Allow flags；**不能凭phase推导按钮授权**。本模型DTO不是服务器capability DTO。

## 测试覆盖与未覆盖

`results/tests.json`：正常3步/70Exp、copy-on-write、所有错误phase/任务/角色/版本、精确身份、范围边界/NaN/Infinity、旧epoch/generation、满当前库存提交、库存量变化CAS冲突、XP溢出、重复/改payload、未持久化重试、并发proposal CAS冲突、快照回读/篡改/rollback锚、未知JSON、fresh-only边界。

未运行：真实Host持久化、network/opcode、账户权限、存档迁移、对白UI完成回调、engine/headless、GPU、真实玩家交互。没有“任务已经可玩”的结论。
