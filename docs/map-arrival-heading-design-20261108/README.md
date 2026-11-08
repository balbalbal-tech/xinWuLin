# 到达朝向恢复：未实施的最小设计

基线 b40e2c87871573553ad2340f415fc12a3b67d7a2。仅只读追踪；无生产改动、协议修改、存档迁移或地图准入改变。旧focus草稿不动。

## 精确消费链

1. derive_population.py:70 将 teleport_point 的 map_id/Id/x/z/map_type 投影为目的字段，不投影 o/y/r/trait。入口 heading 来自 staticobject_spawn.o，不能代替目的 o。
2. New_ConfiguredWorldEntry.cs:94–96 把上述投影传入 NewConfiguredPortal。合约没有目的朝向。
3. New_ConfiguredWorldTravel.cs:Prepare 产生 After=Position(targetMap,runtimeMap,epoch+1,revision+1,targetX,targetZ)。proposal暂有原Portal身份，但After没有它。
4. New_ConfiguredWorldHost.cs:507–542 验证并提交，发送State、Roster等；State():358只发送NewConfiguredWorldState(current)。不是专用Travel成功回执，不能把任意epoch改变视为某一门户成功。
5. 普通All31保存经New_ConfiguredAll31WorldSave.Commit:54–57调用NewConfiguredQuest1201Save.Stored:22，转换成QuestWorldPosition(map,epoch,revision,x,0,z)。World:21反向读取也无朝向。独立New_ConfiguredWorldSave则保存同一无朝向Position。重连Host:219提升epoch/revision后重新发状态，原Portal身份已不存在。
6. 客户端AcceptPosition:232–257验证状态；epoch变更立即清pendingPortal/travelSent，ClearWorld撤销旧实体/运动所有者并销毁Hero。Roster收齐才Mount。
7. Mount:303–328创建新Actor，初始化、配置运动、snap位置后展示，没有到达朝向调用。此处是可插入一次性姿态的生命周期位置，但当前没有可信输入。
8. ActorView.SetSourceHeading:142–148已有来源角度适配：SourceHeadingDegrees=degrees，_heading=_desiredHeading=-Mathf.DegToRad(degrees)，同时写Facing.Rotation。必须调用该既有方法，不另猜轴或弧度。其后运动可自然接管朝向。DisplayHeadingRadians只是实际显示读数，不能反向当服务器依据。

## 不改wire的范围与不足

普通入口当前没有可完整恢复的现成接点。另有下文说明的受限FieldAiV4健康转移receipt例外。客户端populationInfo既没有arrival.o，又明确只用于地图信息，不是命令依据。目标地图当前roster描述入口而非此次到达点；同图可能多点。缓存pendingPortal加本地侧表最多构成新的“本次本地发起后一次性显示”策略，无法可靠覆盖取消、拒绝、其他跨图、断线恢复、重复State及重连，不能称原版恢复。不能用当前坐标或最近门户匹配来源身份。

## 最小跨层方案（待实现/未批准为新协议）

A. 来源层独立提供经固定worlddb/reader身份校验的到达点记录：pointId、mapId/mapType、x/y/z、原始o、r、trait及来源hash。保留未知语义；r/trait不得转为准入规则。保持PortalContactRadius和Allowed/Playable不变。
B. 服务器只在已批准Travel proposal成功提交后产生版本化ArrivalPose receipt，绑定authenticated connection owner、map/runtimeMap、epoch、提交revision、portal key、pointId、source身份和sourceHeadingDegrees。客户端不能自带heading影响服务器。重复状态不能重复重置朝向。
C. 通过显式协商的新可选能力/消息传递receipt。现行Json UnmappedMemberHandling.Disallow，不可假设直接增加字段对旧端向后兼容。未经能力协商的旧端保持原策略。
D. 客户端缓存匹配当前连接/epoch/revision的receipt，Roster完成后在新Actor初始snap后、首次可见前调用SetSourceHeading一次。清理/断线/新epoch使旧receipt失效；运动及技能原有所有权不得被延迟receipt覆盖。
E. 若承诺重连仍保留此次到达姿态，必须定义版本化原子持久化字段和失效规则：完成移动后不能重新应用陈旧到达朝向。若只承诺在线转图初始化，则明确不持久化、不声称重连朝向恢复。不能以NEW全局默认270°代替。

## 最小验证闭包

- 可先纯验证来源点Id115和163的原始o，与各自入口o区分，留存hash；不改生产packed配置身份。
- 协议：协商缺失、未知版本、非有限heading、错误源/目标/epoch/owner、重复和迟到receipt拒绝。
- 存储（如选择持久化）：提交失败无receipt、原子事务/重连、移动失效、旧档显式版本规则。
- 实际Client+Host/TCP：真实Travel成功、拒绝、取消、转图中断、重连、乱序Roster、连续门户、旧Actor销毁及新Actor首次显示、随后运动接管；确认真实Godot朝向而非scene double。
- 当前完整Client受阻，不能执行上述最终闭包；窄投影检查不能替代。

结论：有真实缺失字段和明确插入位置，但不存在仅在现有UI加一行且保持所有生命周期保证的完整修复。当前仅发布设计和来源投影准备，不发布为已实现功能。

## 成功回执与关联的逐模式核查（重要限定）

- 普通TravelRequest仅有MapEpoch、Revision、PortalKey，没有RequestId。Main发送前设置travelSent；普通State只有Position；Rejected只有Code/MapEpoch/Revision及可选NpcRequestId，后者不是Travel请求关联。服务器Travel分支确实执行准确proposal，但不会回显其PortalKey或pointId。不能把本地发送意图当持久化成功回执。
- 普通OrdinaryPlayerLife支路的BeginOrdinaryPlayerLifeTravel（Main.OrdinaryPlayerLife.cs:90–95）调用ordinaryLife.BeginTravel(generation,connection,receiveLease.Generation,targetMapId,position.Revision)，未传PortalKey。该机制能约束当前目标范围，不足以区分同一目标地图的多个入口。
- **现成准确身份receipt例外**：shared/New_ConfiguredPlayerHealthProtocol.cs:55的NewPlayerHealthTransferProof带PortalKey、PreviousScope、PreviousWorldRevision、DestinationScope、DestinationWorldRevision、Sequence和Bundle/MemberIdentity。仅PlayerHealthEnabled+FieldAiV4Enabled且成功协商transfer时启用，不能泛化到普通入口。
- client/Business/FieldAi/NewPlayerHealthClientState.Transfer.cs:56–65的AcceptTransfer对上述字段逐一匹配TransferIntent，并校验生命/健康连续性和传输所有者。此处验证成功后的PortalKey足以选定原先受验证Portal身份，未来可结合source-pinned到达点侧表恢复展示，不必为这一受限模式仅为PortalKey新造wire。
- 但该receipt没有TeleportPointId或heading。必须先提供与服务器population身份相同的源到达字段映射，并在已校验分支输出安全的已接受receipt对象，不能从未校验消息直接读PortalKey。
- Host:525先State/Roster/Health/Progress/State，然后才CompletePlayerTransfer并发送PlayerHealthMessage。现有Mount在Roster收齐即可发生，因此该receipt不是首次显示前保证存在的输入。若该模式要求“首帧即正确”，还需有界等待receipt且不改变健康世界准入的展示协调；迟到receipt不得覆写已发生的运动/技能朝向。
- AcceptTransfer成功清transferPending，仅返回带Transferred=true的更新；Main.AcceptPlayerHealth目前只更新等待时刻/健康显示，不传出portal身份。可新增内部类型保留已验证证明，但这仍需实际客户端事件验收，不是只改纯函数即可完成。
- 重连从save.Position重新开始并ResetTransfer，没有旧portal凭据。现成receipt解决不了持久朝向，若要求重连保持需另行定义存档语义。

因此设计C的新增能力只针对缺乏身份回执的普通模式或新增数据语义；受限FieldAiV4模式应优先复用既有已验证TransferProof，不应重复另造成功回执。

## 可复现来源准备

运行 tests/WorldMapArrivalHeadingSource/project.py <全新输出.json>，须使用现有共享runtime.lock和未修改run_bounded.py，60秒/2048MiB组/1024MiB进程。脚本仅从固定main对象读取，校验压缩及解压SHA256、尺寸和32MiB解压边界；输出两条精确来源绑定与消费链文件SHA256。它不读取Lua，也不运行Client/Host。

PortalKey来自正式Entry的NEW-source-portal:mapId:sourceId命名，必须同时保留map/spawn/prototype/point及数据身份，不能仅凭targetMap/坐标查找。两条样例只代表来源准备，未获得服务器成功回执，不可执行传送或改变Actor。

本次两次运行均34项检查通过、0.75秒，无guard触发，峰值分别79140/90368KiB；两份输出字节一致。46个实时远端cloud/map-*分支的提交均在本地对象库，目录与历史未见同到达朝向设计；另已核86个本地远端地图引用的生产投影/合约版本。没有合并这些分支。消费链文件身份见projection.json。完整Client、Godot输入/姿态、TCP及持久化迁移均未执行。
