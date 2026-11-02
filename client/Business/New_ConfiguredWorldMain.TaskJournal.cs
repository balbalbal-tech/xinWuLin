using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 readonly NewRecordedQuestJournalClientState recordedQuestLog=new();
 NewRecordedQuestJournalView? recordedQuestLogView;
 bool recordedQuestLogNegotiated;
 bool RecordedQuestJournalOpen=>recordedQuestLog.IsOpen;
 string? RequestedRecordedQuestLogMode=>options is{OrdinaryLobbyEnabled:true,ManualLevelEnabled:true,All31CombatEnabled:true,FieldAiEnabled:false}&&defaultGuide1206Binding is not null?NewRecordedQuestLogProtocol.Mode:null;
 NewRecordedQuestJournalContext? RecordedQuestJournalContext
 {
  get
  {
   if(!recordedQuestLogNegotiated||!defaultGenericNegotiated||defaultGuide1206Binding is null||exiting||!connection.Connected||!ready||!combatJoined||travelSent||position is not{} p||mountedEpoch!=p.MapEpoch||!OrdinaryLifeWorldCurrent||!ordinaryLife.WorldAdmitted||!ordinaryLife.CanAct||ordinaryLife.State is not{} life||!LobbyCurrent||lobbyWire?.EnteredWorld!=true||lobbyAdmittedCharacter is not{} character||character.CharacterId!=ordinaryLifeCharacter||life.Scope.CharacterId!=character.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration||guideServerGeneration<=0)return null;
   var lease=connection.CaptureReceiveLease();return lease.CanDrain?new(connection,generation,lease.Generation,new(character.CharacterId,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision,life.LifeSequence)):null;
  }
 }
 IEnumerable<NewRecordedQuestJournalDefinition> RecordedQuestJournalDefinitions()=>
  defaultGuide1206Binding!.FourTaskPresentation.TalkInput.Definitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256))
  .Concat(defaultGuide1206Binding.FourTaskPresentation.KillDefinitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256)))
  .Concat(defaultGuide1206Binding.GuideDefinitions.Select(x=>new NewRecordedQuestJournalDefinition(x.QuestId,x.Title,x.SourceSha256)));
 void AdmitRecordedQuestJournalJoin(NewConfiguredWorldJoinResult join)
 {
  string? expected=RequestedRecordedQuestLogMode;
  if(join.RecordedQuestLogMode!=expected||expected is not null&&!defaultGenericNegotiated)throw new InvalidDataException("recorded_quest_journal_join_mode");
  RetireRecordedQuestJournalSession();recordedQuestLogNegotiated=expected is not null;
 }
 void OpenRecordedQuestJournal()
 {
  CancelRecordedTaskNavigation();
  if(!SourceHudVisible||RecordedQuestJournalContext is not{} owner)return;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();pendingPortal=null;CloseNpc();worldMap.Close();
  recordedQuestLog.Activate(owner,NewRecordedQuestLogProtocol.Mode,defaultGuide1206Binding!.DeploymentIdentity,RecordedQuestJournalDefinitions());
  try
  {
   if(recordedQuestLogView is null){recordedQuestLogView=new(){Name="ConfiguredRecordedQuestJournal",ZIndex=3900};characterCanvas!.AddChild(recordedQuestLogView);}
   long view=recordedQuestLog.ViewGeneration;
   recordedQuestLogView.Open(()=>recordedQuestLog.IsOpen&&view==recordedQuestLog.ViewGeneration&&recordedQuestLog.Observe(RecordedQuestJournalContext),recordedQuestLog.Title,ReadRecordedQuestJournal,()=>CloseRecordedQuestJournal(),CanNavigateRecordedTask,StartRecordedTaskNavigation);
  }
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException){CloseRecordedQuestJournal();status.Text="任务日志资源未就绪，世界保留："+e.Message;return;}
  ReadRecordedQuestJournal();
 }
 void ReadRecordedQuestJournal()
 {
  CancelRecordedTaskNavigation();
  if(RecordedQuestJournalContext is{} current&&recordedQuestLog.Read(current) is{} request){RefreshRecordedQuestJournal();_=SendRecordedQuestJournal(current,request);}
 }
 async Task SendRecordedQuestJournal(NewRecordedQuestJournalContext owner,NewRecordedQuestLogRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  try
  {
   if(!ReferenceEquals(owner.Transport,connection)||owner.LocalGeneration!=generation||!connection.IsReceiveGeneration((int)owner.ReceiveGeneration))return;
   int outcome=-1;var transport=connection;
   await transport.SendPacketObservedAsync(new Packet(NewRecordedQuestLogProtocol.Request,NewRecordedQuestLogProtocol.EncodeRequest(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted){if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_journal_write_not_confirmed");recordedQuestLog.Failed(request.RequestId);RefreshRecordedQuestJournal();}
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_taskjournal_send_failed:"+e.GetType().Name);recordedQuestLog.Failed(request.RequestId);RefreshRecordedQuestJournal();}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendRecordedQuestJournal_failed:"+gracefulError.GetType().Name);throw;}
 }
 void CloseRecordedQuestJournal(bool cancelNavigation=true){if(cancelNavigation)CancelRecordedTaskNavigation();recordedQuestLog.Close();recordedQuestLogView?.Retire();}
 void RetireRecordedQuestJournalSession(){CancelRecordedTaskNavigation();recordedQuestLog.Invalidate();recordedQuestLogView?.Retire();recordedQuestLogNegotiated=false;}
 void RefreshRecordedQuestJournal()
 {
  recordedQuestLog.Tick(RecordedQuestJournalContext);
  if(!recordedQuestLog.IsOpen){recordedQuestLogView?.Retire();return;}
  if(recordedQuestLog.Status is "Unavailable" or "TimedOut")
  {string code=recordedQuestLog.Code;CloseRecordedQuestJournal();status.Text="任务日志读取未确认，已关闭本页；请稍后显式重开。"+code;return;}
  try{recordedQuestLogView?.Present(recordedQuestLog.Status,recordedQuestLog.Display(RecordedQuestJournalContext),!recordedQuestLog.Pending&&RecordedQuestJournalContext is not null);}
  catch(Exception e)when(e is IOException or InvalidDataException or System.Text.Json.JsonException){CloseRecordedQuestJournal();status.Text="任务日志资源未就绪，世界保留："+e.Message;}
 }
 void ReceiveRecordedQuestJournalOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewRecordedQuestLogProtocol.Reply){ReceiveMotionInventoryOrOther(captured,packet);return;}
  if(!recordedQuestLogNegotiated)throw new InvalidDataException("recorded_quest_journal_reply_not_negotiated");
  var lease=connection.CaptureReceiveLease();recordedQuestLog.Receive(new(captured.Transport,captured.LocalGeneration,captured.ReceiveGeneration),RecordedQuestJournalContext,connection.Connected&&lease.CanDrain&&connection.IsReceiveGeneration(captured.ReceiveGeneration),packet.Payload);RefreshRecordedQuestJournal();
 }
}
