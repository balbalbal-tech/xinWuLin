# Quest1201 authority + source-dialogue nonce adapter

独立 C#/.NET8 authority；仅冻结 NEW quest1201。**没有接 Host/Main/旧存档，没有 mint UI capability，没有实际引擎呈现证明。**

- 固定 policy SHA256：`84efbffc911021c21bb663d14679bfa3ed72e1648a9c1941c733b285db9b9bb7`。
- 只引用本新包 `storage/QuestStore.csproj → model/Quest1201FrozenModel.csproj`；不改或复制重写旧模型。
- `results/tests.json`：**68/68 PASS**，含64项纯/fake fenced-store和4组真实 `FreshQuestStateStore` 文件系统接缝；build 0 warnings/0 errors。
- `filesystem-fixtures/` 是自建测试fresh目录，全部保留、不得加入发表/备份pack；没有读取真实角色存档/账号/token。

## 服务边界与硬门禁

`QuestAuthority(policy, scopedFreshStore, ITrustedAuthorityBoundary, optionalTimeProvider)` 绑定一个 fresh character store。

`ITrustedAuthorityBoundary.WithCurrent(TransportHandle, targetEntityId, callback)` 必须：
1. 从真实transport认证状态解析SessionId、CharacterId、ConnectionGeneration；客户端不得传入 `TrustedAuthorityContext`。
2. 锁定或以等价原子机制保持auth+当前世界/epoch/entity-generation fence，**直到callback内store CAS结束**。两次不带锁读取不能冒充此机制；实际Host不能提供时应unsupported。
3. 当前可信 `QuestWorldPosition(MapId,MapEpoch,Revision,X,Y,Z)` 与 store快照Position精确一致。Host必要时先在同一fence内通过 `TrustedUpdateWorld` 同步可信位置/库存；不能用客户端位置参数同步。
4. 角色绑定 `snapshot.CharacterId`，源NPC身份/来源/代际、map1、XZ距离≤1.5、journal revision/checkpoint、当前完整库存仍由adapter/model重复检查。

`ApplyIntent` **只接受Accept/Submit**；任意客户端Talk直接返回 `ClientTalkForbidden`。未知schema/quest/policy、旧fence、错误角色/来源/距离/状态全部fail-closed。

当前authority不mint Accept/Submit action capability。实际transport层必须独立提供新的一次性动作凭证和来源认证，绑定session/character/action/policy/quest revision+checkpoint/mapEpoch/entity/prototype/generation；**旧只读preview token绝不升级为执行凭证**。UI不能凭phase解禁。

## Talk唯一完成路径

1. `BeginTalk`：仅Active状态且精确verifier spawn13420/prototype1002/sourceRecordHash/当前接触通过时，发送固定源group1201200的**唯一一页**，不改progress/XP/存档。
2. 回包 `DialoguePage.Scope` 带请求RequestId、角色/连接代际、map/epoch、NPC完整来源与generation、quest revision/checkpoint供future Main关联。只允许已验证的新authority响应进入执行View，不得把只读preview换个DTO就用。
3. nonce为32随机字节base64url；server仅存SHA256，绑定session/character/connection、policy、quest revision/checkpoint、mapEpoch、NPC完整身份/来源/代际/源位置、group1201200、page0和源文本SHA。该状态只在内存；不写入quest存档、不输出nonce到QA日志。
4. NEW显式传输规则：有效期30秒（server单调时钟，30秒边界即过期），每service最多128个pending；同连接新Begin注销其旧delivery；服务重启全部失效。它们不是恢复出的原版服务端参数。
5. `AcknowledgeLastPage(schemaVersion1, deliveryId, pageIndex0, completionNonce)` 再进auth/world fence，核binding、当前journal与接触；正确归属的nonce先消费，再生成server operationId=`talk_<deliveryId>`、固定condition0/group1201200的纯模型Talk并执行store双CAS。
6. 错nonce/跨session不消费合法挑战；合法nonce但错页、过期、世界/journal变化、距离失败、CAS失败都不再复用。重复Ack拒绝，而不是再次执行。

### UI来源契约：不冒称像素/人已读完

server只能证明“自己发过精确源页，并收到正确顺序的一次ack”；**不能证明客户端真的渲染了页、真人读过正文，或engine完成门禁已经恢复**。

未来客户端应只从独立条件对白View的正常最后页按钮发送typed Ack，并同时满足：
- authority响应来自已认证的新执行通道，RequestId与当前请求相符；完整Scope/当前UI generation/epoch/checkpoint均相符；未过期；
- 当前面板真实挂载、可见、非disabled/pending；至少一帧可见检查；
- source group1201200、dialogue1201200、pageIndex0/pageCount1、原文本SHA全部匹配；
- 正常最后页Pressed只发一次，不能由打开/收到响应/自动刷新/失焦/refocus/关闭/Back触发；
- 普通Close/Back/Escape/失焦/换图仅Dismiss，销毁本地nonce，并发Cancel，**不发Ack**。

`CancelDelivery(schemaVersion1, deliveryId)` 在同一auth连接注销pending，不改quest。只有返回Cancelled才能声称server已撤销；取消包丢失/断线时，客户端仍须永久忘掉旧nonce，不能声称server收到了取消。

可信auth/world生命周期必须调用 `OnDisconnected(sessionId, connectionGeneration)` / `OnWorldInvalidated(...)`；连接失效、切图/epoch变化、NPC卸载/代际变化不应等待客户端Cancel才注销。boundary本身还必须独立拒绝断线handle。

## 存储提交与故障语义

- `IQuestStateStore.CommitQuest` 核当前store revision+aggregateSHA，以及proposal的quest checkpoint和完整inventorySHA；仅替换Quest，Name/Position/Inventory不变。
- 成功UI只可依据真正Commit返回的已验证snapshot。authority的 `CommitSummary.PersistenceAcknowledged=true` 仅由成功commit或异常后精确readback确认产生；它仍不是网络capability。
- `QuestStoreConflictException`：CAS在新commit发布前失败，拒绝。已消耗nonce不得恢复。
- `QuestStoreFaultedException` / I/O异常：**可能已durable**，不能说“失败所以没奖励/已回滚”。真正store fault-latch使Read也失败，此时返回 `CommitOutcomeUnknown`，没有成功CommitSummary。
- 必须Dispose/Open重验immutable commit链，再在认证作用域读取最新snapshot和operation receipt。若提交已落盘就确认既有70Exp，不能重新发奖。重建service会自动失效旧nonce。

### Accept/Submit网络重试是严格当前fence语义

本adapter故意先检查当前revision/checkpoint：旧已提交request重试为StaleJournal；换成新fence又复用旧OperationId会被模型判ReplayConflict。不能承诺幂等“成功重发回执”。`AuthorityStatus.Replayed` 仅防御性处理底层模型返回，不是当前正常wire重试保证。

故障恢复应认证读取最新状态/查已保存operation receipt，而非盲重试旧命令。nonce Ack任何重复都拒绝。

## 运行测试与留存

```bash
DOTNET=/path/to/dotnet ./run-tests.sh /path/to/quest1201-new-policy.v1.json
```

脚本用整个包的 `build-artifacts/build.lock` 串行构建，避免并行model/storage obj竞态。仅本authority测试项目编译；源码目录互不改写。

真实FS接缝覆盖：
- Create fresh→fenced Accept→TrustedUpdateWorld到verifier→精确源页→最后页Ack→Submit→Dispose/Open，单70Exp；
- 跨session/Cancel/WorldInvalidate拒绝且quest不变；
- 合法Ready后当前库存4096项，Submit拒绝且回读XP0；
- AfterCommitPublish注入I/O异常→Unknown+fault latch→重开发现原submit receipt和70，旧/新重试均拒绝且仍70。

本suite未做进程kill/断电证明；parent独立storage suite负责崩溃点/进程恢复测试。本suite无engine、无Lua、无真实账户、无GPU/输入呈现测试。后续Host集成结果应单列，不能用这里的PASS替代。
