using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewTrainingEquipmentClientState trainingEquipment=new();
 private NewTrainingEquipmentView? trainingEquipmentView;
 private NewKillExperienceAgreement? admittedKillExperience;
 private bool trainingEquipmentNegotiated,trainingEquipmentAuthenticated;
 private long? trainingEquipmentNpcGeneration;
 private bool trainingEquipmentUnknownNotified;
 private bool TrainingEquipmentOpen=>trainingEquipment.IsOpen;
 private string? RequestedTrainingEquipmentMode=>options is{OrdinaryLobbyEnabled:true,ManualLevelEnabled:true,All31CombatEnabled:true,FieldAiEnabled:false}?NewTrainingEquipmentProtocol.ModeFor(options.Default1267,options.KillExperience):null;
 // Death blocks actions, not correlation with an already issued request.
 // This reply owner is never used to issue a new write or expose inventory.
 private NewTrainingEquipmentClientContext? TrainingEquipmentContext=>
  !ordinaryLife.CanAct?null:TrainingEquipmentReplyContext;
 private NewTrainingEquipmentClientContext? TrainingEquipmentReplyContext
 {
  get
  {
   if(!trainingEquipmentNegotiated||exiting||!connection.Connected||!ready||!combatJoined||travelSent||mountedEpoch!=position?.MapEpoch||position is not{} p||!OrdinaryLifeWorldCurrent||!ordinaryLife.WorldAdmitted||ordinaryLife.State is not{} life||!LobbyCurrent||lobbyWire?.EnteredWorld!=true||lobbyAdmittedCharacter is not{} character||character.CharacterId!=ordinaryLifeCharacter||life.Scope.CharacterId!=character.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration||guideServerGeneration<=0)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   return new(connection,generation,lease.Generation,new(character.CharacterId,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision,life.LifeSequence)){Default1267=admittedDefault1267,KillExperience=admittedKillExperience};
  }
 }
 private void AdmitTrainingEquipmentJoin(NewConfiguredWorldJoinResult join)
 {
  if(join.KillExperience!=options?.KillExperience||join.KillExperience is not null&&(!NewKillExperienceAgreement.Shape(join.KillExperience)||admittedDefault1267 is not null||!LobbyCurrent||lobbyJoining is null))throw new InvalidDataException("kill_experience_selected_join_contract");
  admittedKillExperience=join.KillExperience;
  string expected=NewTrainingEquipmentProtocol.ModeFor(admittedDefault1267,admittedKillExperience);
  if(join.TrainingEquipmentMode is not null&&(RequestedTrainingEquipmentMode!=expected||join.TrainingEquipmentMode!=expected||!defaultGenericNegotiated)||(admittedDefault1267 is not null||admittedKillExperience is not null)&&join.TrainingEquipmentMode!=expected)throw new InvalidDataException("training_equipment_join_mode");
  trainingEquipment.Invalidate();trainingEquipmentAuthenticated=false;trainingEquipmentNegotiated=join.TrainingEquipmentMode==expected;
 }
 private bool TrainingClaimContact()
 {
  if(TrainingEquipmentContext is not{} c||c.Owner.Map!=NewTrainingEquipmentProtocol.TrainingNpcMap||commandRevision is not null||queuedMove is not null||position is not{} p)return false;
  var n=roster.SingleOrDefault(x=>x.Alive&&x.Entity.IsNpc&&x.Entity.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity&&x.Entity.SourceId==NewTrainingEquipmentProtocol.TrainingNpcSpawn&&x.Entity.PrototypeId==NewTrainingEquipmentProtocol.TrainingNpcPrototype&&x.Entity.ClientMapId==NewTrainingEquipmentProtocol.TrainingNpcMap&&x.Entity.SourceRecordSha256==NewTrainingEquipmentProtocol.TrainingNpcSourceRowSha256&&x.Entity.SourceTable=="creature_spawn");
  if(n is null)return false;double dx=p.X-n.Entity.X,dz=p.Z-n.Entity.Z;return double.IsFinite(dx)&&double.IsFinite(dz)&&dx*dx+dz*dz<=NewTrainingEquipmentProtocol.TrainingNpcContactDistance*NewTrainingEquipmentProtocol.TrainingNpcContactDistance;
 }
 private void RequestTrainingInventoryRead()
 {
  if(!InventoryOpen||inventoryState.Status!="Confirmed"||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated)return;
  if(trainingEquipment.ReadBackground(c) is{} request)SendTrainingEquipment(request);
 }
 private void OpenTrainingEquipmentFromInventory()
 {
  if(!InventoryOpen||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated)return;
  if(trainingEquipment.OutcomeUnknown)
  {
   status.Text="训练装备提交结果未知：本会话已锁定。请使用重新连接后读取最终存档，不要重复领取或装备。";
   inventoryView?.ShowTrainingOutcomeUnknown();return;
  }
  if(trainingEquipment.MutationPending||trainingEquipment.Faulted||commandRevision is not null||queuedMove is not null||inventoryState.Display(InventoryOwner) is not{} bag||!NewTrainingEquipmentInventoryEntry.CanOpen(inventoryState.Status,bag)||bag.Scope.CharacterId!=c.Owner.CharacterId||bag.Scope.ConnectionGeneration!=c.Owner.Connection||bag.Scope.MapId!=c.Owner.Map||bag.Scope.MapEpoch!=c.Owner.Epoch||bag.Scope.WorldRevision>c.Owner.WorldRevision)return;
  inventoryView!.Close();OpenTrainingEquipment();
 }
 private void OpenTrainingEquipment(long? sourceNpcGeneration=null)
 {
  if(!SourceHudVisible||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated||trainingEquipment.OutcomeUnknown||commandRevision is not null||queuedMove is not null)return;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();pendingPortal=null;CloseNpc();worldMap.Close();
  trainingEquipmentNpcGeneration=sourceNpcGeneration;
  var request=trainingEquipment.Open(c);if(request is null)return;
  if(trainingEquipmentView is null){trainingEquipmentView=new(){Name="ConfiguredTrainingEquipment"};inventoryCanvas.AddChild(trainingEquipmentView);}
  RefreshTrainingEquipment();SendTrainingEquipment(request);
 }
 // A deliberate return, never a shortcut around unknown-result or preparation locks.
 private bool CanReturnTrainingEquipmentToInventory(NewTrainingEquipmentClientContext? c)
 {
  if(c is null||!trainingEquipment.CanReturnToInventory(c)||TrainingEquipmentContext!=c||InventoryOwner is not{} owner||
   InventoryOpen||CharacterOpen||RecordedQuestJournalOpen||worldMap.IsOpen||npcView.IsOpen||manualLevel.IsOpen||questClient.IsOpen||quest1202.IsOpen||guide1203.IsOpen||GenericTalkOpen||commandRevision is not null||queuedMove is not null)return false;
  return owner.Source.CharacterId==c.Owner.CharacterId&&owner.Source.ConnectionGeneration==c.Owner.Connection&&owner.Source.MapId==c.Owner.Map&&owner.Source.MapEpoch==c.Owner.Epoch&&owner.Source.WorldRevision==c.Owner.WorldRevision;
 }
 private void ReturnTrainingEquipmentToInventory()
 {
  if(!CanReturnTrainingEquipmentToInventory(TrainingEquipmentContext))return;
  // Preserve existing Cancel semantics, then explicit OpenInventory performs a fresh read.
  CloseTrainingEquipment();OpenInventory();
 }
 private void CloseTrainingEquipment(bool notify=true)
 {
  trainingEquipmentNpcGeneration=null;var request=trainingEquipment.Close(TrainingEquipmentContext,notify);trainingEquipmentView?.Retire();if(request is not null)SendTrainingEquipment(request);
 }
 private void RetireTrainingEquipmentSession()
 {RetireTrainingEquipmentAppearance("session_retired");trainingAppearance.Bind(null,null,true,false,trainingEquipment.VerifiedSnapshot?.Sequence??0);trainingEquipment.Invalidate();trainingEquipmentView?.Retire();trainingEquipmentAuthenticated=false;trainingEquipmentNegotiated=false;trainingEquipmentUnknownNotified=false;admittedDefault1267=null;admittedKillExperience=null;}
 private void RefreshTrainingEquipment()
 {
  var c=TrainingEquipmentContext;
  if(trainingEquipmentNegotiated&&!trainingEquipmentAuthenticated&&c is not null){trainingEquipment.Authenticate(c,NewTrainingEquipmentProtocol.PolicySha256);trainingEquipmentAuthenticated=true;}
  if(trainingEquipment.IsOpen&&trainingEquipmentNpcGeneration is{} npcGeneration&&!roster.Any(n=>n.Alive&&n.Generation==npcGeneration&&n.Entity.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity))CloseTrainingEquipment();
  trainingEquipment.Tick(c);RefreshTrainingEquipmentAppearance(c);
  if(trainingEquipment.OutcomeUnknown&&!trainingEquipmentUnknownNotified){trainingEquipmentUnknownNotified=true;status.Text="训练装备提交结果未知：本会话已锁定。请使用重新连接后读取最终存档，不要重复领取或装备。";}
  if(trainingEquipmentView is null)return;
  long own=trainingEquipment.ViewGeneration;
  bool Current()=>own==trainingEquipment.ViewGeneration&&trainingEquipment.IsOpen&&TrainingEquipmentContext is{} now&&now==c;
  trainingEquipmentView.Present(trainingEquipment.IsOpen,own,trainingEquipment.Status,trainingEquipment.Display(c),c is not null&&!trainingEquipment.Pending&&!trainingEquipment.OutcomeUnknown,
   trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Claim,TrainingClaimContact()),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Equip,false),trainingEquipment.CanPrepare(c,NewTrainingEquipmentAction.Unequip,false),trainingEquipment.CanConfirm(c),trainingEquipment.PromptAction,
   ()=>{if(Current()&&c is not null&&trainingEquipment.Read(c) is{} request)SendTrainingEquipment(request);},
   action=>{if(Current()&&c is not null&&trainingEquipment.Prepare(c,action,TrainingClaimContact(),NewTrainingEquipmentProtocol.TrainingNpcEntity) is{} request)SendTrainingEquipment(request);},
   ()=>{if(Current()&&c is not null&&trainingEquipment.Confirm(c,own) is{} request)SendTrainingEquipment(request);},()=>{if(Current())CloseTrainingEquipment();},CanReturnTrainingEquipmentToInventory(c),()=>{if(Current())ReturnTrainingEquipmentToInventory();});
 }
 private async void SendTrainingEquipment(NewTrainingEquipmentRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  var transport=connection;int local=generation;var receive=transport.CaptureReceiveLease();int outcome=-1;
  try
  {
   await transport.SendPacketObservedAsync(new Packet(NewTrainingEquipmentProtocol.Request,NewTrainingEquipmentProtocol.EncodeRequest(request,admittedDefault1267,admittedKillExperience)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(!ReferenceEquals(transport,connection)||local!=generation||!connection.IsReceiveGeneration(receive.Generation))return;
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.Connected)throw new IOException("training_equipment_write_unknown");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_trainingequipment_send_failed:"+e.GetType().Name);if(ReferenceEquals(transport,connection)&&local==generation){bool affected=trainingEquipment.TransportFailed(request.RequestId);if(affected&&connection.IsReceiveGeneration(receive.Generation)){trainingEquipmentView?.Retire();status.Text=NewTrainingSendFailureNotice.Describe(trainingEquipment.OutcomeUnknown);}}}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendTrainingEquipment_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void ReceiveTrainingEquipmentOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewTrainingEquipmentProtocol.Reply){ReceiveInventoryOrOther(captured,packet);return;}
  if(!trainingEquipmentNegotiated)throw new InvalidDataException("training_equipment_reply_not_negotiated");
  if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||!connection.IsReceiveGeneration(captured.ReceiveGeneration))return;
  var reply=NewTrainingEquipmentProtocol.DecodeReply(packet.Payload,admittedDefault1267,admittedKillExperience);trainingEquipment.Receive(reply,TrainingEquipmentReplyContext,out bool acceptedCommit);RefreshTrainingEquipment();
  if(acceptedCommit)manualLevel.RequestRefresh();
 }
}
