# Authority DTO/调用合同 v1（字段冻结）

C#定义以 `QuestAuthority.cs` 为准；JSON采用camelCase，16KiB上限、未知/重复/缺必填字段拒绝、enum仅字符串。

## 公共输入

- `IntentFence`：`requestId`（1..96 ASCII字母数字/_/-）、`schemaVersion=1`、`policySha256`、`questId=1201`、`expectedQuestRevision`、`expectedQuestCheckpoint`、`mapId=1`、`mapEpoch`、`entityGeneration`、`targetEntityId`。
- `QuestIntent`：`fence: IntentFence`、`action: accept|submit`、`operationId`。Talk拒绝；不存在cancel/reward/Xp/clientPosition参数。
- `BeginTalk`直接使用IntentFence，不接受任意group/index。
- `LastPageAck`：`schemaVersion=1`、`deliveryId`（32小写hex）、`pageIndex=0`、`completionNonce`（43字符base64url）。没有client TalkCompleted/已渲染bool字段。
- `CancelDeliveryIntent`：`schemaVersion=1`、`deliveryId`。取消只撤销挑战，不改任务。

`TransportHandle.OpaqueServerConnectionHandle` 必须由传输层传入，而非从以上JSON取值。`TrustedAuthorityContext`与`IQuestStateStore`不属于客户端wire接口。

## BeginTalk输出

`DialoguePage`：
- `deliveryId`；`scope`；`questId1201`；固定`policySha256`；
- `sourceGroupId1201200`；`sourceDialogueId1201200`；`pageIndex0`；`pageCount1`；
- `sourceText`原正文，`sourceTextSha256=9bd866c7a0789892dd5635aba2156b65c4305200498ccab0825627de32042ced`；
- `playerDisplayName`、`npcDisplayName`用于受控占位符显示，不得改源文本/源SHA；
- `completionNonce`、`expiresAtUtc`；`enginePresentationVerified=false`。

`DeliveryScope`：`requestId`、`characterId`、`connectionGeneration`、`mapId`、`mapEpoch`、`entityGeneration`、`entityId`、`spawnId`、`prototypeId`、`sourceRecordSha256`、`questRevision`、`questCheckpoint`。

来源模板包含PlayerName/NpcName，View应将显示名按纯文本处理/转义，不能让名称形成任意UI markup。server绑定的是固定源文本SHA和角色quest checkpoint，不把客户端渲染文本当权威。

## AuthorityReply

`Status`：Rejected / PageIssued / Cancelled / Committed / Replayed / CommitOutcomeUnknown。
- `Page`仅PageIssued有值；completionNonce不落存档、不写日志/备份。
- `Commit`仅真正持久化确认或已验证readback才有值。其字段为CharacterId、StoreRevision、AggregateSha256、QuestRevision、Phase、Experience、QuestCheckpoint、CurrentReceiptSha256、RequestReceiptSha256、PersistenceAcknowledged、ReconciledAfterStoreError。
- CommitSummary不是capability/令牌，不得仅凭它启用动作。Auth/wire/action-capability仍归实际Host适配器。
- `Denial`与可选`ModelFailure`解释拒绝；Unknown不是“奖励未落盘”。不得仅按客户端缓存phase显示到账。

## trusted生命周期

- 同连接关闭/Back/失焦：CancelDelivery；客户端立即丢弃nonce，无确认重发。
- server disconnect/map epoch/entity generation invalidation：OnDisconnected/OnWorldInvalidated，均以可信SessionId+ConnectionGeneration调用。
- store fault后重开并重建service，旧delivery自然失效；只读核operation receipt来确认已提交结果。

## 证明范围

一次nonce证明source page issuance + bound acknowledgement顺序；不证明真实engine/GPU显示或人读完。接入前UI默认禁用，readonly预览凭证不允许转换使用。
