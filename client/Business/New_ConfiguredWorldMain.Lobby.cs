using Godot;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewNamedLobbyWireClient? lobbyWire;
 private NewCharacterDirectoryRow? lobbyAdmittedCharacter;
 // Only a fully admitted same-transport selection with the real ordinary-life identity.
 // A local Join.CharacterName, unjoined selection or refreshed directory is not a name source.
 private NewCharacterDirectoryRow? CurrentLobbyCharacter=>LobbyCurrent&&lobbyWire?.EnteredWorld==true&&lobbyAdmittedCharacter is{} row&&ordinaryLifeCharacter==row.CharacterId?row:null;
 private string? CurrentLobbyCharacterName=>CurrentLobbyCharacter?.Name;
 private string OrdinaryHeroDisplayName=>CurrentLobbyCharacterName??"新侠客";
 private NewSourceCareerCreationView lobbyCreator=null!;
 private NewSourceRoleSelectionView lobbySelector=null!;
 private HFlowContainer lobbyActions=null!;
 private Button lobbyCreate=null!,lobbySelect=null!,lobbyList=null!,lobbyOutcome=null!;
 private object? lobbyLease;private GameConnection? lobbyTransport;private int lobbyGeneration,lobbyReceiveGeneration;
 private NewNamedLobbyHandoff? lobbyJoining;private bool lobbyResourceFault;
 private readonly Dictionary<long,long> lobbyFlights=[];
 private bool LobbyCurrent=>!gracefulExitStarted&&options?.OrdinaryLobbyEnabled==true&&lobbyLease is not null&&ReferenceEquals(connection,lobbyTransport)&&generation==lobbyGeneration&&connection.Connected&&connection.IsReceiveGeneration(lobbyReceiveGeneration)&&!exiting;
 private void CreateLobbyViews(CanvasLayer canvas)
 {
  lobbyCreator=new(){Name="OrdinaryLobbyCreator",ZIndex=3800};lobbySelector=new(){Name="OrdinaryLobbySelector",ZIndex=3800};canvas.AddChild(lobbyCreator);canvas.AddChild(lobbySelector);
  lobbyActions=new(){Name="OrdinaryLobbyActions",ZIndex=3900,Visible=false,Position=new(12,12)};canvas.AddChild(lobbyActions);
  Button Add(string name,string text,Action action){var b=new Button{Name=name,Text=text,Theme=Ui.MakeTheme()};lobbyActions.AddChild(b);b.Pressed+=()=>{if(LobbyCurrent&&lobbyWire?.IsAuthenticated==true&&lobbyJoining is null){lobbyResourceFault=false;action();RefreshLobby();}};return b;}
  lobbySelect=Add("OrdinaryLobbyShowRoles","角色列表",()=>lobbyWire!.State.ShowSelector());
  lobbyCreate=Add("OrdinaryLobbyShowCreate","创建新角色",()=>lobbyWire!.State.ShowCreator());
  lobbyList=Add("OrdinaryLobbyRefresh","刷新目录",()=>lobbyWire!.State.RequestList());
  lobbyOutcome=Add("OrdinaryLobbyOutcome","核对未决创建",()=>lobbyWire!.State.RequestOutcome());
 }
 private void BeginLobby(GameConnection transport,int own,string managementCredential)
 {
  if(options?.OrdinaryLobbyEnabled!=true||defaultComposite is null||!options.ManualLevelEnabled||!options.All31CombatEnabled)throw new InvalidDataException("lobby_normal_composite_required");
  lobbyWire??=new NewNamedLobbyWireClient(QueueLobbyPacket);
  var receive=transport.CaptureReceiveLease();if(!receive.CanDrain)throw new IOException("lobby_transport_not_ready");
  lobbyTransport=transport;lobbyGeneration=own;lobbyReceiveGeneration=receive.Generation;lobbyLease=new object();lobbyJoining=null;lobbyResourceFault=false;lobbyFlights.Clear();
  lobbyWire.Authenticate(lobbyLease,managementCredential);if(!LobbyCurrent)return;status.Text="正在核验本机角色目录；目录凭据不会用于世界 Join。";RefreshLobby();
 }
 private void QueueLobbyPacket(object lease,NewCharacterLobbyRequest request)
 {
  if(!LobbyCurrent||!ReferenceEquals(lease,lobbyLease))throw new InvalidOperationException("lobby_send_owner");
  lobbyFlights.Add(request.RequestId,combatClock.GetTimestamp());
  _=SendLobbyObserved(lobbyTransport!,lobbyGeneration,lobbyReceiveGeneration,lease,NewOrdinaryCharacterLobbyProtocol.Request,JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json));
 }
 private async Task SendLobbyObserved(GameConnection transport,int own,int receiveGeneration,object lease,ushort opcode,byte[] bytes)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  int outcome=-1;
  try
  {
   await transport.SendPacketObservedAsync(new Packet(opcode,bytes),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(!ReferenceEquals(lobbyLease,lease)||own!=generation||!ReferenceEquals(transport,connection)||exiting)return;
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.Connected||!transport.IsReceiveGeneration(receiveGeneration))throw new IOException("lobby_socket_write_unconfirmed");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(ReferenceEquals(lobbyLease,lease)&&own==generation&&ReferenceEquals(transport,connection)&&!exiting)Fail("角色操作发送未确认；未决操作不会自动重发："+e.Message);}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendLobbyObserved_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void ReceiveLobbyOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)
  {
   if(options?.OrdinaryLobbyEnabled==true&&lobbyWire?.EnteredWorld!=true&&!(lobbyJoining is not null&&packet.Opcode==NewConfiguredWorldContract.JoinResult))throw new InvalidDataException("lobby_world_packet_before_selection_join");
   ReceiveRecordedQuestJournalOrOther(captured,packet);return;
  }
  if(!LobbyCurrent||lobbyWire is null||lobbyLease is null||!ReferenceEquals(captured.Transport,lobbyTransport)||captured.LocalGeneration!=lobbyGeneration||captured.ReceiveGeneration!=lobbyReceiveGeneration||lobbyJoining is not null)throw new InvalidDataException("lobby_reply_owner");
  var result=NewOrdinaryCharacterLobbyProtocol.DecodeResult(packet.Payload);
  var disposition=lobbyWire.AdmitWithDisposition(lobbyLease,packet.Payload);
  if(disposition==NewNamedLobbyReplyDisposition.Ignored)return;
  lobbyFlights.Remove(result.RequestId);
  foreach(long retired in lobbyWire.TakeRetiredReadonlyTimeouts(lobbyLease))lobbyFlights.Remove(retired);
  if(disposition==NewNamedLobbyReplyDisposition.RetiredReadonly)return;
  status.Text=result.Accepted?"角色目录："+result.Code:"角色操作未完成："+result.Code;
  if(!lobbyWire.IsAuthenticated){Fail("角色目录会话已结束；未决创建须重连后核对同一操作。");return;}
  if(lobbyWire.State.NeedsListing&&lobbyWire.State.PendingRead is null)lobbyWire.State.RequestList();
  if(lobbyWire.AwaitingGameplay is{} handoff)BeginLobbyGameplay(handoff);
  RefreshLobby();
 }
 private void BeginLobbyGameplay(NewNamedLobbyHandoff handoff)
 {
  if(!LobbyCurrent||lobbyWire is null||lobbyLease is null||lobbyJoining is not null)throw new InvalidDataException("lobby_gameplay_handoff_owner");
  var activeOptions=options??throw new InvalidDataException("lobby_options_retired");
  if(activeOptions.Default1267 is{} intended&&!NewDefault1267Agreement.Shape(intended))throw new InvalidDataException("default1267_client_agreement_shape");
  var normal=new NewConfiguredWorldJoinRequest(1,NewConfiguredWorldContract.Profile,"local","新侠客",catalogHash,"",npcSource?.IdentitySha256,activeOptions.QuestPolicy is null?null:NewConfiguredQuest1201Protocol.PolicySha256,AnyCombat?ExpectedCombatMode:null,AnyCombat?ExpectedCombatRegistry:null,activeOptions.GuideEnabled?NewConfiguredGuide1203Protocol.Mode:null,activeOptions.GuideEnabled?NewConfiguredGuide1203Protocol.PolicyId:null,activeOptions.ManualLevelEnabled?NewConfiguredManualLevelProtocol.Mode:null){TravelResultMode=RequestedTravelResultMode,Default1267=activeOptions.Default1267,KillExperience=activeOptions.KillExperience,ObservedPreparedStrikeMode=RequestedObservedPreparedStrikeMode,RecordedQuestLogMode=RequestedRecordedQuestLogMode,TrainingEquipmentMode=RequestedTrainingEquipmentMode,OrdinaryWarningMode=RequestedOrdinaryWarningMode,OrdinaryMotionMode=BeginOrdinaryMotionRequest(),DefaultGenericBindingIdentity=DefaultGenericOwnedIdentity,InventoryReadMode=activeOptions.InventoryReadEnabled?NewConfiguredInventoryRead.Mode:null,GenericTalkMode=activeOptions.KillTaskEnabled?NewConfiguredKillTask.Mode:SourceTalkFamilyEnabled?NewConfiguredTalkFamily.Mode:activeOptions.GenericTalkEnabled?NewGenericTalk1204Protocol.Mode:null,GenericTalkBindingIdentity=activeOptions.KillTaskEnabled?killTaskInput?.Composite.Identity:SourceTalkFamilyEnabled?talkFamilyBinding?.Identity:genericTalkBinding?.Identity,PlayerHealthMode=activeOptions.PlayerHealthEnabled?ExpectedPlayerHealthMode:null,PlayerHealthTransferEnabled=PlayerHealthTransferRequested?true:null,NpcStatusMode=activeOptions.NpcStatusEnabled?NewNpcQuestStatusProtocol.Profile:null,FieldAiMode=activeOptions.FieldAiEnabled?(activeOptions.FieldAiV4Enabled?NewConfiguredMapScopedFieldPresentation.Mode:activeOptions.FieldAiV3Enabled?NewConfiguredFieldPresentationV3.Mode:activeOptions.FieldAiV2Enabled?NewConfiguredFieldPresentationV2.Mode:NewConfiguredFieldAiProtocol.Mode):null,FieldAiPolicyIdentity=activeOptions.FieldAiV4Enabled?fieldAiV4Bundle!.Identity:activeOptions.FieldAiV3Enabled?fieldAiV3Policy!.Identity:activeOptions.FieldAiV2Enabled?fieldAiV2Policy!.Identity:null};
  var request=lobbyWire.ConsumeGameplayJoin(lobbyLease,handoff,normal)??throw new InvalidDataException("lobby_gameplay_handoff_consumed");
  lobbyJoining=handoff;lobbyFlights[0]=combatClock.GetTimestamp();
  status.Text="已选中真实角色 "+handoff.Character.Name+"；正在核验世界入场。";
  _=SendLobbyObserved(lobbyTransport!,lobbyGeneration,lobbyReceiveGeneration,lobbyLease,NewConfiguredWorldContract.JoinRequest,JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json));
 }
 // Called only AFTER every existing normal Join validator, All31 identity, full position
 // admission and Guide/Manual authentication have succeeded synchronously.
 private void CompleteLobbyJoin(NewConfiguredWorldJoinResult admitted)
 {
  if(options?.OrdinaryLobbyEnabled!=true)return;
  if(!LobbyCurrent||lobbyWire is null||lobbyLease is null||lobbyJoining is null||!lobbyWire.ObserveAdmittedGameplayJoin(lobbyLease,lobbyJoining,admitted))throw new InvalidDataException("lobby_actual_join_not_admitted");
  lobbyAdmittedCharacter=lobbyJoining.Character;
  worldMap.BindPersistentNoteOwner(new WorldMapNoteOwner(WorldMapNoteDocumentCodec.Mode,
   lobbyJoining.Request.DirectoryId,lobbyJoining.Character.SlotId,lobbyJoining.Character.CharacterId));
  lobbyFlights.Clear();lobbyJoining=null;lobbyCreator.Clear();lobbySelector.Clear();lobbyActions.Hide();
 }
 private void RefreshLobby()
 {
  if(lobbyActions is null)return;
  bool visible=LobbyCurrent&&lobbyWire?.IsAuthenticated==true&&!lobbyWire.EnteredWorld;
  lobbyActions.Visible=visible;
  if(LobbyCurrent&&lobbyFlights.Values.Any(t=>combatClock.GetElapsedTime(t,combatClock.GetTimestamp()).TotalSeconds>30)){Fail("角色目录响应超时；未决操作保持锁定，请显式重连核对。");return;}
  if(!visible){lobbyCreator.Clear();lobbySelector.Clear();return;}
  var state=lobbyWire!.State;bool handoff=lobbyJoining is not null;
  lobbyCreate.Disabled=handoff;lobbySelect.Disabled=handoff;lobbyList.Disabled=handoff||state.PendingRead is not null;lobbyOutcome.Disabled=handoff||state.PendingRead is not null||state.PendingMutation?.Action!=NewNamedLobbyAction.Create;
  if(lobbyResourceFault)return;
  try{lobbyCreator.Show(state.Creator);lobbySelector.Show(state.Selector);}
  catch(Exception e)when(e is NewSourceCareerCreationResourceException or NewSourceRoleSelectionResourceException)
  {lobbyResourceFault=true;lobbyCreator.Clear();lobbySelector.Clear();status.Text="原版角色窗口资源加载失败，可修复后重新打开；未决操作未取消。";}
 }
 private void RetireLobby()
 {
  worldMap?.BindPersistentNoteOwner(null);
  travelResults.Retire();RetireOrdinaryWarningSession();
  if(lobbyLease is not null)lobbyWire?.Disconnect(lobbyLease);
  lobbyAdmittedCharacter=null;lobbyLease=null;lobbyTransport=null;lobbyJoining=null;lobbyFlights.Clear();
  lobbyCreator?.Clear();lobbySelector?.Clear();lobbyActions?.Hide();
 }
}
