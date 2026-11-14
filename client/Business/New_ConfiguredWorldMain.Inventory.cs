using Godot;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewConfiguredInventoryReadClientState inventoryState=new();
 private NewConfiguredSourceInventoryView? inventoryView;
 private bool inventoryNegotiated;
 private long inventoryWindowGeneration;
 private CanvasLayer inventoryCanvas=null!;
 private bool InventoryOpen=>inventoryState.IsOpen;
 private NewInventoryClientOwner? InventoryOwner
 {
  get
  {
   if(!OrdinaryPlayerLifeAllowsAction||!inventoryNegotiated||options?.InventoryReadEnabled!=true||!connection.Connected||!ready||!combatJoined||guideServerGeneration<=0||position is not{} p||mountedEpoch!=p.MapEpoch||travelSent||!all31Client.HasPublished||manualLevel.DisplayState?.Scope.CharacterId is not{} character)return null;
   if((options.Default1267 is not null||options.KillExperience is not null)&&(!LobbyCurrent||lobbyWire?.EnteredWorld!=true||character!=lobbyAdmittedCharacter?.CharacterId))return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   // Character comes from same-owner validated Manual state, not this read reply.
   return new(connection,generation,lease.Generation,new(character,guideServerGeneration,p.ClientMapId,p.MapEpoch,p.Revision));
  }
 }
 private void CreateInventoryView(CanvasLayer canvas){inventoryCanvas=canvas;}
 private void EnsureInventoryView()
 {
  if(inventoryView is not null)return;
  inventoryView=new(){Name="ConfiguredSourceInventory",ZIndex=3900};inventoryCanvas.AddChild(inventoryView);
  inventoryView.Configure(inventoryState,()=>InventoryOwner,()=>{_ = RefreshInventoryRequest();},()=>{inventoryWindowGeneration=checked(inventoryWindowGeneration+1);status.Text="已关闭只读背包；不会恢复先前追击意图。";});
  inventoryView.ConfigureTraining(()=>trainingEquipmentNegotiated,()=>trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted||trainingEquipment.MutationPending?null:trainingEquipment.Display(TrainingEquipmentContext),OpenTrainingEquipmentFromInventory,()=>trainingEquipment.OutcomeUnknown,()=>TrainingEquipmentContext?.Default1267,()=>TrainingEquipmentContext?.KillExperience);
  inventoryView.ConfigureTrainingAcquisitionGuide(TrainingInventoryAcquisitionGuide);
  inventoryView.ConfigureTrainingReadRefresh(TrainingInventoryReadBlock,RefreshTrainingInventoryExplicit);
  inventoryView.ConfigureLevelReadout((owner,key)=>NewInventoryLevelReadout.Describe(owner,CurrentCharacterSnapshot,key));
 }
 private string TrainingInventoryAcquisitionGuide()
 {
  if(!trainingEquipmentNegotiated||!trainingEquipmentAuthenticated||trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted||trainingEquipment.Pending||trainingEquipment.MutationPending||InventoryOwner is not{} owner||TrainingEquipmentContext is not{} c||populationInfo is null||configuration is null)return "";
  if(!ReferenceEquals(owner.Transport,c.Transport)||owner.LocalGeneration!=c.LocalGeneration||owner.ReceiveGeneration!=c.ReceiveGeneration||owner.Source.CharacterId!=c.Owner.CharacterId||owner.Source.ConnectionGeneration!=c.Owner.Connection||owner.Source.MapId!=c.Owner.Map||owner.Source.MapEpoch!=c.Owner.Epoch||owner.Source.WorldRevision!=c.Owner.WorldRevision)return "";
  return NewTrainingInventoryAcquisitionGuide.Describe(inventoryState.Status,inventoryState.Display(owner),populationInfo.Configuration.Entities,configuration.Maps.SingleOrDefault(x=>x.ClientMapId==NewTrainingEquipmentProtocol.TrainingNpcMap)?.DisplayName,false);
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
 private void AdmitInventoryJoin(NewConfiguredWorldJoinResult join)
 {
  string? expected=options?.InventoryReadEnabled==true?NewConfiguredInventoryRead.Mode:null;
  if(join.InventoryReadMode!=expected)throw new InvalidDataException("inventory_join_mode_mismatch");
  inventoryNegotiated=expected is not null;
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
 private async Task RefreshInventoryRequest()
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(RejectGracefulBusinessEntry())return;
  if(!InventoryOpen||InventoryOwner is not{} owner)return;
  var request=inventoryState.Refresh(owner);if(request is null)return;
  var transport=connection;var receive=transport.CaptureReceiveLease();int own=generation,outcome=-1;long window=inventoryWindowGeneration;
  try
  {
   await transport.SendPacketObservedAsync(new Packet(NewConfiguredInventoryRead.Request,NewConfiguredInventoryRead.EncodeRequest(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
   if(!ReferenceEquals(transport,connection)||own!=generation||window!=inventoryWindowGeneration||inventoryState.PendingRequestId!=request.RequestId||!InventoryOpen||!transport.IsReceiveGeneration(receive.Generation))return;
   if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||!transport.Connected)throw new IOException("inventory_read_write_not_confirmed");
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_inventory_send_failed:"+e.GetType().Name);if(ReferenceEquals(transport,connection)&&own==generation&&window==inventoryWindowGeneration&&inventoryState.PendingRequestId==request.RequestId&&InventoryOpen){RetireInventory();status.Text="库存读取未完成，请显式重新打开："+e.Message;}}
  finally{if(ReferenceEquals(transport,connection)&&own==generation&&window==inventoryWindowGeneration&&inventoryState.PendingRequestId==request.RequestId&&InventoryOpen)inventoryView?.Render();}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_RefreshInventoryRequest_failed:"+gracefulError.GetType().Name);throw;}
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
 }
}
