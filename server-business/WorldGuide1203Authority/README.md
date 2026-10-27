# 移动期间只读查询修订

本版保留5a51d296旧namespaced包全部22文件不动；只解决实际Host移动时后台Read错误要求插值pose与持久world完全相等的问题。

**Read/Cancel专用无写路径**：认证角色、连接、MapType、请求epoch/worldRevision仍需匹配当前Host。live XYZ必须有限。store角色/map/epoch精确一致，storedWorldRevision必须正数且不大于liveRevision；允许同commandRevision不同插值pose或live新command尚未持久化。返回的是已持久化任务View，不代表确认当前插值pose已落盘。Read不调用Cancel，不退任何能力；Cancel只退1203 transient授权。不写world/quest/XP、不发Prompt/Receipt，不停止路径、不提升每帧worldRevision。

Open/Confirm仍要求完整store.Position==livePosition且原精确范围/能力CAS全部不变；Host在Open/Confirm才停步/同步位置和退其他交互。只读失败可能清本session1203能力，但绝不触及1201/1202能力。

新增16个实际store断言：同revision插值/较新livecommand允许、NaN/未来storedrev/错owner/map/epoch拒绝、Read/Cancel持久字节不变、旧1202真实submitcap仍可成功交付+200、Read不退1203cap、Open仍严格位置一致。旧120项全部重跑，共136 PASS，生产布局同136 PASS、编译0/0。旧并存10项为继承证据（底层assembly/ref没变），不谎称本轮重跑。真实Host/引擎回归由Host/root另行完成。

以下为继承的组件契约；原纯结构revision说明仅描述上一版本历史，当前位置规则以本节为准。

# 纯结构并存revision

保留原94caabf3 authority全部14文件不变。本版仅替换aggregate namespace/project reference、赋予唯一assembly名，不改变业务/schema/来源/能力语义；逐文件确定性替换证明见evidence/structural-revision.json。原120检查及生产布局检查重跑，新添10项旧新assembly共同加载与存档隔离验证。

# NEW 1203 authority session：实际同aggregate、独立组件、未接Host

## 结果与范围

已连接 `new-world-quest1203-aggregate-namespaced-20261026` 的真实 `FreshCombatQuestStore / IGuideQuestAggregate`，不再接受 `Completed1202(Guid)`摘要作为前置。实际store从自己的完整1202完成回执和持久化链判断前置，再存1203实际回执引用。三动作 Accept / Explore / Submit 的短期能力均由store唯一持有；本层随机网络token只映射该不可构造/不可反序列化的opaque授权对象。没有第二套策略能力、XP文件或任务存档。

**136项检查通过，真实磁盘链完成1201→1202→1203，总经验70→270→920。** 全部7个Submit持久化故障点下不返回成功/奖励回执，重新打开后Completed和650奖励保持同事务。另以真实AfterCommitPublish回调改变NPC generation，已提交磁盘事实保留，但当前连接不再返回成功回执且fault closed。

仍然：**未修改冻结1202 Host/Main/Shared、未注册线上opcode、未运行引擎/UI**。原44文件来源包 `completionAdmission=false`声明保持不变。新的服务器规则是明确NEW的人工地点探索确认，**不是恢复原GS363、原上山剧情或击败辽国援手的原事件**。

## 服务器接线（未来新Host模式）

`GuideSession`每个认证连接独立实例，构造时绑定characterId + 正数connectionGeneration + 当前store opaque `AggregateLease`。只传Host自己取得的参数，网络请求不能提供认证标记、位置、NPC、租约或store。

- 注入的 `hostGate` **必须是实际接受移动、更新位置、切图、NPC生命周期、连接撤销所使用的同一个锁**。整个Handle同步持锁调用实际store Prepare/Confirm；不能在外层发起异步Commit后提前解锁。
- `context()`只返回当前已认证角色、服务器存活状态、当前mapType=1和真实QuestWorldPosition。Open/Confirm位置应已写入同aggregate；Read/Cancel遵循上面的无写、有限livepose和单调revision规则。
- `lookupNpc(entity)`只读取实际Host当前source roster；本层重新验证角色Npc、creature_spawn表、源spawn/prototype、binary row hash、地图epoch、generation、alive，不能从客户端记录生成。
- 实际发布NPC13420：entity100013420/prototype1002，binarySHA `4afaf8687a00c1e56a65e732041631b229408b7b9f2c679ef1b576b7122b2fa4`，XYZ=(-26.689899444580078,0,-26.454599380493164)。
- Guide2：固定地图1/type1，XYZ=(-34.79999923706055,0,-10.699999809265137)，是landmark不是NPC；请求targetEntity=0。Prompt带canonical decoded landmark SHA `8f7197ba348f5c177b03ab9de23fe63352c2b8759747f6368c93d24462313682`，与原binary row SHA明确不同。
- 实际交付NPC13548：entity100013548/prototype1067，binarySHA `67b43b9122fb5dc96479ac8d2cf5a0bc1ae2c7ff412d29c4f8134e122554dc94`，XYZ=(-27.14739990234375,0,0.3445959985256195)。
- 三位置均用服务器三维距离≤1.5；store独立再验证。Accept/Explore无XP，Submit才原源固定650。
- accepted movement、另读NPC、关闭/返回、打开世界地图之前调用 `Invalidate()`；断线 `Dispose()`。即使漏调用，确认时完整context、epoch/worldrevision、NPC观测和aggregate fence不一致仍拒绝，但必须有显式关闭取消接线。
- 重新认证须创建新连接generation、新store租约和新GuideSession，并Dispose旧session；不要重用旧instance。旧网络token绝不反序列化恢复。单调RequestId可跨重连延续，session内部highest拒绝重复/回退。
- Confirm前后都核对context和sourceNPC。未知磁盘结果、坏作用域、回调变化、未预料异常清能力并fault closed；重新打开存档验证真实结果后才创建新session。Known conflict可以重新Open，但旧能力一律消耗。

`Read`只给当前实际状态，不发能力，不写任务，也不发奖励回执。打开Prompt只Prepare能力；到达、开UI、旧363、历史Completed状态都不自动Confirm。

## Typed wire方案

独立建议范围63022–63027（与Host lane确认旧模式仅占到63021；最终由root的新模式统一注册）：

- 63022：GuideRequest；63023：GuideReply（含Prompt或当前提交Receipt）；63024：保留给只读State发布；63025–27未使用。
- **不是原363，不能把旧363/到达回调接到Confirm。** 本包只提供请求二进制codec及强类型响应DTO；没有声称现有Shared已支持响应字节编码。
- 请求精确46字节：int64LE RequestId / MapEpoch / WorldRevision，byte Operation，byte Action，uint32LE TargetEntityId，16-byte .NET Guid布局 Token。
- Operation：Read0、Open1、Confirm2、Cancel3。Action：Accept0、Explore1、Submit2。
- Read/Cancel强制ActionAccept、target0、emptyGuid；Open要求emptyGuid；Confirm要求非空Guid。Accept/Submit固定目标100013420/100013548，Explore固定0。所有序列/fence正数、无尾部或缩短字节、不接受未知enum。
- 客户端只允许提交意图，不含位置、进度、经验、sourceSHA、完成标记或客户端时间。

Prompt包含action、随机token、target、**必须显示的NEW中文说明及按钮文案**、TTL10000ms、typed sourceTargetId/hash/hashDomain、epoch/worldrevision/connectionGeneration。来源哈希不是网络授权参数，只用于客户端作用域和展示核对。

GuideReply.View是只读历史状态，可包含已经存在的eventId参考；**Receipt只在本次当前Confirm确定提交后返回**。Receipt.EventId实际取持久store字段：Accept=QuestInstance、Explore=ExplorationEvent、Submit=RewardReceipt.EventId；并非客户端展示生成ID。Submit receipt delta650，其余0。Read、Open、Cancel、未知提交、重复确认都无Receipt，UI不得按历史TotalExperience/SubmissionEvent播650奖励。

## 依赖与发布布局

推荐目录 `server-business/WorldGuide1203Authority`。Adapter.csproj生产布局引用 `../../WorldCombatQuestAggregate1203/store/CombatQuestAggregate1203.csproj`，开发布局引用独立1203包；允许显式GuideAggregateProjectPath。

此revision将新aggregate唯一命名为CombatQuestAggregate1203、namespace XinWuLin.NewWorldGuide1203.Aggregate，authority assembly为GuideAuthority1203。**新旧组件现在可在同一Host artifact并存**，已有同进程共同引用/加载/各自创建存档/互拒错误profile测试10项通过。新schema2 profile仍必须单独fresh存档；不迁移/覆盖旧1202存档，也不禁用旧模式。冻结core v2仍为manifest e98af99a，原来源3acd5c21、NEW纯模型8ba5a44e不改。

## 复现与验证边界

```
dotnet build new-world-quest1203-authority-readonly-20261026/tests/Tests.csproj --configfile new-world-quest1203-authority-readonly-20261026/NuGet.Config
dotnet new-world-quest1203-authority-readonly-20261026/build-artifacts/bin/Tests/Debug/net8.0/GuideAuthority1203.Tests.dll \
 new-world-quest-execution-source-20261026/config/quest1201-new-policy.v1.json \
 new-world-combat-restore-20261026/config/monster1087-registry.v1.json /tmp/guide1203-authority-replay
```

测试使用真实新store、真实原前置任务提案、真实NEW combat四击死亡和三只击杀回执；测试几何adapter允许命中是夹具，不声称当前真实引擎地图导航验证。所有1203动作由实际session→store完成，没有手工植入1202完成GUID。覆盖46字节逐段截断、形状/enum/来源NPC拒绝、取消/替换/错token/10秒过期、移动、NPC generation、断线/重连、重复请求和原子磁盘故障。真实Host锁集成、响应编码、Windows、GPU和客户端UI仍为后续门槛。
