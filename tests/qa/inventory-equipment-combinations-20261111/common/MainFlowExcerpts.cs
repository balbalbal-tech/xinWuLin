using Jianxia2.Client.Networking;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
// Exact production method bodies; surrounding admission/UI/transport objects are explicit doubles.
namespace Jianxia2.Client.Business;
internal partial class NewConfiguredWorldMain
{
 private NewTrainingEquipmentClientContext? TrainingEquipmentContext=>
  !ordinaryLife.CanAct?null:TrainingEquipmentReplyContext;
 private NewTrainingEquipmentClientContext? TrainingEquipmentReplyContext
 {
  get
  {
   if(!trainingEquipmentNegotiated||exiting||!connection.Connected||!ready||!combatJoined||travelSent||mountedEpoch!=position?.MapEpoch||position is not{} p||!OrdinaryLifeWorldCurrent||!ordinaryLife.WorldAdmitted||ordinaryLife.State is not{} life||!LobbyCurrent||lobbyWire?.EnteredWorld!=true||lobbyAdmittedCharacter is not{} character||character.CharacterId!=ordinaryLifeCharacter||life.Scope.CharacterId!=character.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration||guideServerGeneration<=0)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   return new(connection,generation,lease.Generation,new(character.CharacterId,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision,life.LifeSequence));
  }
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
 private void ReceiveTrainingEquipmentOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewTrainingEquipmentProtocol.Reply){ReceiveInventoryOrOther(captured,packet);return;}
  if(!trainingEquipmentNegotiated)throw new InvalidDataException("training_equipment_reply_not_negotiated");
  if(!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||!connection.IsReceiveGeneration(captured.ReceiveGeneration))return;
  var reply=NewTrainingEquipmentProtocol.DecodeReply(packet.Payload);trainingEquipment.Receive(reply,TrainingEquipmentReplyContext);RefreshTrainingEquipment();
  if(reply.Accepted&&reply.Code=="committed")manualLevel.RequestRefresh();
 } private NewInventoryClientOwner? InventoryOwner
 {
  get
  {
   if(!OrdinaryPlayerLifeAllowsAction||!inventoryNegotiated||options?.InventoryReadEnabled!=true||!connection.Connected||!ready||!combatJoined||guideServerGeneration<=0||position is not{} p||mountedEpoch!=p.MapEpoch||travelSent||!all31Client.HasPublished||manualLevel.DisplayState?.Scope.CharacterId is not{} character)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   // Character comes from same-owner validated Manual state, not this read reply.
   return new(connection,generation,lease.Generation,new(character,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision));
  }
 }
 private string TrainingInventoryReadBlock()
 {
  if(!InventoryOpen||InventoryOwner is not{} owner||TrainingEquipmentContext is not{} c||!trainingEquipmentAuthenticated||!trainingEquipmentNegotiated)return "当前角色读取入口未就绪";
  if(!ReferenceEquals(owner.Transport,c.Transport)||owner.LocalGeneration!=c.LocalGeneration||owner.ReceiveGeneration!=c.ReceiveGeneration||owner.Source.CharacterId!=c.Owner.CharacterId||owner.Source.ConnectionGeneration!=c.Owner.Connection||owner.Source.MapId!=c.Owner.Map||owner.Source.MapEpoch!=c.Owner.Epoch||owner.Source.WorldRevision!=c.Owner.WorldRevision)return "角色身份已变化";
  if(trainingEquipment.OutcomeUnknown)return "结果未知，请重新连接核对；不会重试操作";
  if(trainingEquipment.Faulted)return "训练状态异常，请重新连接核对";
  if(trainingEquipment.Pending||trainingEquipment.MutationPending||inventoryState.Loading)return "读取或操作尚未结束，请等待结果";
  if(trainingEquipment.IsOpen)return "请先关闭训练装备页";
  return "";
 }
 private void RefreshTrainingInventoryExplicit()
 {
  if(TrainingInventoryReadBlock().Length!=0)return;
  _=RefreshInventoryRequest(); // Existing admitted Confirmed callback may issue one ReadBackground.
 }
 private void RetireInventory(){inventoryWindowGeneration=checked(inventoryWindowGeneration+1);inventoryState.Retire();inventoryView?.Hide();}
 private void RefreshInventory()
 {
  if(!InventoryOpen)return;
  string priorStatus=status.Text;
  try{inventoryState.Tick(InventoryOwner);PresentInventoryOwnerRetirement(true,priorStatus);}
  finally{inventoryView?.Render();}
 }
 private void PresentInventoryOwnerRetirement(bool wasOpen,string priorStatus)
 {
  if(!wasOpen||inventoryState.IsOpen||inventoryState.Status!="Unknown"||exiting||gracefulExitStarted||trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted||status.Text!=priorStatus)return;
  status.Text="角色或场景状态已变化，已关闭旧背包；请重新打开核对当前库存。";
 }
 private void OpenInventory()
 {
  if(!SourceHudVisible||InventoryOwner is not{} owner)return;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();queuedMove=null;pendingPortal=null;
  // An accepted server movement may finish: a read is not a stop/commit command.
  CloseNpc();worldMap.Close();EnsureInventoryView();inventoryWindowGeneration=checked(inventoryWindowGeneration+1);inventoryState.Activate(owner,NewConfiguredInventoryRead.Mode);inventoryView!.Open();_ =RefreshInventoryRequest();
 }
 private void ReceiveInventoryOrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewConfiguredInventoryRead.Reply){ReceiveKillTaskOrOrdinary(captured,packet);return;}
  if(!inventoryNegotiated||options?.InventoryReadEnabled!=true)throw new InvalidDataException("inventory_reply_not_negotiated");
  // Authentication of the actual captured reader precedes any body decode.
  bool wasOpen=InventoryOpen;string priorStatus=status.Text;
  var current=InventoryOwner;var lease=connection.CaptureReceiveLease();
  try{if(inventoryState.Receive(new(captured.Transport,captured.LocalGeneration,captured.ReceiveGeneration),current,connection.Connected&&lease.CanDrain&&connection.IsReceiveGeneration(captured.ReceiveGeneration),packet.Payload))RequestTrainingInventoryRead();}
  finally{PresentInventoryOwnerRetirement(wasOpen,priorStatus);inventoryView?.Render();}
 } private bool SourceHudVisible=>!RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!InventoryOpen&&!exiting&&connection.Connected&&ready&&position is{} p&&mountedEpoch==p.MapEpoch&&!travelSent&&
  !worldMap.IsOpen&&!npcView.IsOpen&&!manualLevel.IsOpen&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!GenericTalkOpen;
}
