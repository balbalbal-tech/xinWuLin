# 1267服务器准入与客户端字段映射

固定官方main：2eaff90673626d1133272a5ad2ec14221361cbeb。仅源级查证，没有Host/SDK/存档执行、迁移或生产修改。各文件blob与正式行链接见evidence.json。这里“支持”表示当前源码允许的组合，不表示完整玩家路径已运行。

## 重要修正：1267仅支持角色目录选择后的gameplay join

Host.Serve164–178明确：Default1267Selection存在、与真实manualSave匹配、selection不为空、join.Default1267精确等于HostSession.Agreement，才成立default1267Negotiated。直连token join没有selection，即使填正确agreement仍返回default1267_explicit_selected_identity_required。因此前一桥接计划的“两个join都填agreement”应收窄：**只实现角色目录handoff支持1267；直连路径保持拒绝1267的负对照，不开放直连22。** 不改写原历史计划或推断全库绝无其他宿主。

LobbyHost83–101先directory.Select/OpenGameplay，在同一stream创建SelectionAuthorization，返回selected_awaiting_gameplay_join，然后ServeSelected。SelectionAuthorization.Consume要求同save对象、同stream、准确SelectionId、AccessToken空串、15秒以内、未消费。目录管理token不是gameplay root token；不能复用旧schema18凭据或在新连接重放selection。

## 受支持组合清单

### S22-A：最小显式角色目录22

在一套有效configured-world参数基础上，满足下列全部选项：

- --configured-world-quest-execution NEW-worlddb-quest1201-execution-v1，并提供绝对路径quest-policy及npc-source。
- --configured-world-all31-combat NEW-all31-source-gated-combat-quest1201-1203-v1，并提供绝对路径all31-registry。
- --configured-world-manual-level NEW-all31-manual-level-durable-v1。
- --configured-world-character-directory NEW-ordinary-training-careers-lobby-v2。
- --configured-world-default1267 NEW-default-world-guide1267-same-owner-v1。
- --configured-world-default1267-deployment <已审核1267 deployment绝对路径>。
- 原有--configured-world-profile、config/assets/population/data-dir绝对路径及有效port照常必需，地图资源/精确All31等既有门不能省略。

Entry.Parse43–79依赖链是quest execution→all31→manual→characterDirectory→1267。仅放Mode或仅放Deployment会进入1267选择，但另一项缺失仍失败；重复、未知、空参数在35行失败。服务器只接受1267 Mode+Deployment，不接受客户端Manifest/Binding两个CLI选项。

该分支自动使用Default1267CharacterWorldRootFactory与schema22训练装备根，**不是关闭装备的1267-only根**。Host213–215还要求正确TrainingEquipmentMode以及DefaultGenericBindingIdentity。没有这些字段的join即使1267 agreement正确也会失败。

### S22-B：上述组合加既有可选门

可选InventoryRead、NpcStatus在Parse中仅要求manual及各自正确mode；join仍需服务器对应开关和正确mode。可选OrdinaryProximity需characterDirectory/manual、非field/generic/playerHealth及正确profile；它不被1267专属条件排斥。它们是条件允许，不是本轮实测。客户端OrdinaryMotion、RecordedQuestLog等仍分别受Host各自协商门约束，不由1267自动授权。

### 明确不支持

- 1267 + prepared-strike 或 observed-prepared-strike：Entry79拒绝；observed运行协商另要求schema14（Host227–228），不得让22沿用14观察式攻击开关。
- 1267 +任一field配置、generic-talk/family/kill专用启动、playerHealth field配置、sourceContracts选择：Entry79拒绝。这里generic指显式generic启动选项，**不排斥22内部必须绑定的普通1204–1209任务源**。
- 无characterDirectory、无manual/all31/quest依赖、旧14/18根混用、直连root token、错manifest/binding/selection、缺训练装备mode：失败关闭，不降级到14。
- Combat1202/Guide1203专用模式不能与required All31组合（Entry50–54）。

## 训练根与存档边界

Entry22选择独立子目录ordinary-default1267-schema22-v1，旧默认训练目录不迁移。Factory24把schema/profile/manifest/selection及来源加入factory identity；Create27–32要求1级、0经验、HP100、空背包、无装备操作、Reviewed partition revision0。Default1267Fresh.Create21–24拒绝已存在目标目录；合法已有同身份22根另有Inspect/Open路径，因此“fresh only”不是禁止以后打开自己合法的22根，而是禁止以旧14/18根转换进入。

HostSession.Scope48–52对已恢复Reviewed revision>0但未attached、retiredAttachment、死亡/life变化等给ReadOnly；不能承诺重连自动恢复可写任务。Ready所需root由服务器返回，客户端不得补造。

## Mode / Manifest / Binding准确映射

客户端拟解析的三个参数：

- --configured-world-default1267 → agreement.Mode，固定NEW-default-world-guide1267-same-owner-v1。
- --configured-world-default1267-manifest → agreement.ManifestIdentity，必须等于FreshCombatQuestStore.Default1267Manifest。
- --configured-world-default1267-binding → agreement.BindingIdentity，必须等于本次实际NewDefault1267WorldSelection.Identity。

Agreement其余字段固定Version1、Schema22、Profile NEW-default-world-training-guide1267-fresh-v1。这三个参数是后续客户端桥接所需映射，**当前官方Client LaunchOptions尚未消费它们**。服务器CLI不能直接接收Manifest/Binding；服务器通过审核源构造，Entry127可输出自己的manifest/binding供受控启动配对。禁止复制旧日志身份到另一组来源或相信客户端传入selector。

Manifest不是任意64hex或文件SHA：Default1267Fresh14按schema/profile、creation、普通/Reviewed deployment、奖励政策、650、交易上限、训练政策、owner/migration/restore声明计算Policy.Hash。Binding也不是单独Reviewed绑定：WorldSelection13–21核普通1204–1209与Guide1206/1209精确源、Reviewed deployment，然后组合Normal.Identity、Reviewed.Identity、两个deployment、manifest及授权/迁移域计算SHA256。普通DefaultGenericBindingIdentity需另传normal.Identity，不能用1267 Binding替代。

共享JoinRequest.Default1267携带上述agreement；HostSession20构造的agreement必须记录相等。JoinResult.Default1267及WorldState.Default1267返回RootScope，其中Negotiation额外包含真实CharacterId、ConnectionGeneration、MapEpoch。Admit仅以认证Host提供的AwaitingRosterAck开始；Ready需完成实际roster，非Ready不应携带伪造root。

训练装备联动：NewTrainingEquipmentProtocol.ModeFor(agreement)为NEW-default1267-training-equipment-same-owner-v1，而不是默认14 Mode。SchemaFor/ProfileFor随agreement切22；装备请求/回复/snapshot还须携带相同Default1267，默认无agreement解码器会拒绝default1267扩展。Main桥接必须把agreement贯穿装备和manual客户端，不能仅给任务报文。manual.AuthenticateTrainingEquipment已有可选agreement，应仅在22已认证分支传入。

## 实施前的失败关闭验收

1. 服务器Parse：覆盖S22-A、各可选独立开关；对缺Mode/Deployment、wrong mode、相对路径、prepared/observed/field/generic/playerHealth/sourceContracts逐项拒绝。只测试解析，不创建目录。
2. 身份构造：使用精确普通/Reviewed源生成manifest/binding，任一来源变化或wrong ordinary deployment应拒绝；不得手写“相似”identity。
3. 同stream选角join：准确agreement、DefaultGenericBindingIdentity、训练mode、manual/guide/combat等既有字段一致才通过；直连、换stream、空/旧SelectionId、非空AccessToken、过期和二次消费必须拒绝。
4. 22结果解释：校验RootScope及equipment/manual三个协议的同agreement，任何一侧14/22串用拒绝。观察式prepared-strike必须关闭，不得静默降级。
5. 冷恢复/死亡/移动：保留ReadOnly/Moving/AwaitingRosterAck门，不能把目录选中或join成功当可提交；本轮没有跑这些用例。

## 当前启动脚本限制

正式Start-ConfiguredWorld.ps1没有1267参数/转发，现成脚本不能据此宣称支持完整22客户端启动。先在独立源码候选中实现明确的客户端解析及受控服务器参数传递，验证以上组合后再安排运行。启动脚本的道路选择、角色目录路径、旧证据/恢复412文件保持原样，本次不修改。
