using System.Collections.Immutable;
using Jianxia2.Client.Business;
using Jianxia2.Client.Business.Inventory;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
// Doubles: no Godot nodes, socket, persisted store, Host, combat or actual world admission.
internal sealed record FakeReceive(int Generation,bool CanDrain);
internal sealed class FakeConnection {internal int Reader=1;internal bool Connected=true,Drain=true;internal FakeReceive CaptureReceiveLease()=>new(Reader,Drain);internal bool IsReceiveGeneration(int n)=>Reader==n;}
internal sealed record FakePosition(uint ClientMapId,long MapEpoch,long Revision);
internal sealed record FakeLifeScope(string CharacterId,long ConnectionGeneration);
internal sealed record FakeLifeState(FakeLifeScope Scope,long LifeSequence);
internal sealed class FakeLife {internal bool CanAct=true,WorldAdmitted=true;internal FakeLifeState? State=new(new("navigation-owner",11),41);}
internal sealed record FakeCharacter(string CharacterId);
internal sealed record FakeLobby(bool EnteredWorld);
internal sealed record FakeManualScope(string CharacterId);
internal sealed record FakeManualState(FakeManualScope Scope);
internal sealed class FakeModal {internal bool IsOpen;internal void Close()=>IsOpen=false;}
internal sealed class FakeManual {internal bool IsOpen;internal int Refreshes;internal FakeManualState? DisplayState=new(new("navigation-owner"));internal void RequestRefresh()=>Refreshes++;}
internal sealed class FakeAll31 {internal bool HasPublished=true;}
internal sealed class FakeOptions {internal bool InventoryReadEnabled=true;}
internal sealed class FakeStatus {internal string Text="";}
internal sealed class FakeCanvas {internal void AddChild(object value){} }
internal sealed record FakeEntity(uint EntityId);
internal sealed record FakeRosterEntry(bool Alive,long Generation,FakeEntity Entity);
internal sealed record NewKillTaskInboundLease(FakeConnection Transport,int LocalGeneration,int ReceiveGeneration);
internal sealed class FakeEquipmentView
{
 internal string Name="";internal bool Visible,CanReturn,CanRead,CanConfirm;internal Action? Back,Read,Confirm,Close;internal Action<NewTrainingEquipmentAction>? Prepare;
 internal void Retire(){Visible=false;CanReturn=false;Back=Read=Confirm=Close=null;Prepare=null;}
 internal void Present(bool visible,long generation,string status,NewTrainingEquipmentSnapshot? snapshot,bool canRead,bool canClaim,bool canEquip,bool canUnequip,bool canConfirm,NewTrainingEquipmentAction action,Action read,Action<NewTrainingEquipmentAction> prepare,Action confirm,Action close,bool canReturn,Action goBack)
 {if(!visible){Retire();return;}Visible=true;CanRead=canRead;CanConfirm=canConfirm;CanReturn=canReturn;Back=goBack;Read=read;Prepare=prepare;Confirm=confirm;Close=close;}
}
internal sealed class FakeDetail {internal bool Visible=true;internal bool IsVisibleInTree()=>Visible;}
internal partial class FakeInventoryView
{
 private readonly NewConfiguredInventoryReadClientState state;private readonly Func<NewInventoryClientOwner?> current;
 private readonly Func<bool> trainingEnabled,trainingOutcomeUnknown;private readonly Func<NewTrainingEquipmentSnapshot?> trainingSnapshot;
 private readonly Action trainingOpen,close;private readonly Func<string> trainingReadBlock;private readonly Action trainingReadRefresh;
 private bool trainingEntryNotice;private bool TrainingOutcomeBlocked=>trainingEntryNotice||trainingOutcomeUnknown();
 internal bool Visible;private int page,detailPage;private long detailGeneration;
 private FakeDetail? detail;private NewInventoryClientOwner? detailOwner;private NewInventoryReadSnapshot? detailSnapshot;
 internal FakeInventoryView(NewConfiguredInventoryReadClientState s,Func<NewInventoryClientOwner?> c,Action closed,Func<bool> enabled,Func<NewTrainingEquipmentSnapshot?> gear,Action open,Func<bool> unknown,Func<string> block,Action refresh)
 {state=s;current=c;close=closed;trainingEnabled=enabled;trainingSnapshot=gear;trainingOpen=open;trainingOutcomeUnknown=unknown;trainingReadBlock=block;trainingReadRefresh=refresh;}
 internal bool IsVisibleInTree()=>Visible;
 internal void Open(){trainingEntryNotice=false;page=0;Render();}
 internal void Hide()=>Visible=false;
 internal void Render(){Visible=state.IsOpen;if(!Visible)ClearDetailRows();if(trainingOutcomeUnknown())trainingEntryNotice=true;}
 internal void ShowTrainingOutcomeUnknown(){trainingEntryNotice=true;Render();}
 private void ReleaseIcons(){} // No resource/texture behavior claimed.
 private void ClearDetailRows()=>CloseDetail();
 // Explicit UI lifecycle double: mirrors business retirement fields, no focus/tree/texture proof.
 private void CloseDetail(){detailGeneration=checked(detailGeneration+1);detailSnapshot=null;detailOwner=null;detailPage=-1;detail=null;}
 internal Action OpenDetail(){CloseDetail();detailOwner=current();detailSnapshot=state.Display(detailOwner);detailPage=page;detail=new();return DetailCallback(NewTrainingEquipmentProtocol.RawKey);}
 internal bool DetailOpen=>detail is not null;
 internal void MutateDetail(int boundary){switch(boundary){case 0:detailGeneration++;break;case 1:page++;break;case 2:detailSnapshot=detailSnapshot! with{};break;case 3:detailOwner=detailOwner! with{LocalGeneration=99};break;case 4:detail!.Visible=false;break;case 5:Visible=false;break;case 6:detail=null;break;}}
}
internal partial class NavigationController
{
 internal readonly FakeClock Clock=new();private readonly NewTrainingEquipmentClientState trainingEquipment;
 private readonly NewConfiguredInventoryReadClientState inventoryState;
 private FakeConnection connection=new();private int generation=1;
 private FakeLife ordinaryLife=new();private bool trainingEquipmentNegotiated=true,trainingEquipmentAuthenticated=true,trainingEquipmentUnknownNotified;
 private bool exiting,ready=true,combatJoined=true,travelSent,OrdinaryLifeWorldCurrent=true,LobbyCurrent=true;
 private long mountedEpoch=21,guideServerGeneration=11;private string ordinaryLifeCharacter="navigation-owner";
 private FakePosition? position=new(25,21,31);private FakeLobby? lobbyWire=new(true);private FakeCharacter? lobbyAdmittedCharacter=new("navigation-owner");
 private FakeManual manualLevel=new();private FakeAll31 all31Client=new();private FakeOptions? options=new();
 private FakeModal worldMap=new(),npcView=new(),questClient=new(),quest1202=new(),guide1203=new();
 private bool CharacterOpen,RecordedQuestJournalOpen,GenericTalkOpen,gracefulExitStarted;
 private long? commandRevision;private object? queuedMove,pendingPortal;
 private long? trainingEquipmentNpcGeneration;private readonly List<FakeRosterEntry> roster=[];
 private readonly FakeStatus status=new();private FakeEquipmentView? trainingEquipmentView;
 private bool inventoryNegotiated=true;private long inventoryWindowGeneration;
 private FakeInventoryView? inventoryView;private readonly FakeCanvas inventoryCanvas=new();
 private bool TrainingEquipmentOpen=>trainingEquipment.IsOpen;private bool InventoryOpen=>inventoryState.IsOpen;
 private bool OrdinaryPlayerLifeAllowsAction=>ordinaryLife.CanAct;
 private void CancelClickAttack(){}private void CancelNpcApproach(){}private void ClearBasicAttackSelection(){}private void CloseNpc()=>npcView.Close();
 private bool TrainingClaimContact()=>false; // This driver does not authorize/acquire the NPC item.
 private void RefreshTrainingEquipmentAppearance(NewTrainingEquipmentClientContext? c){} // Rendering not tested.
 internal readonly List<NewTrainingEquipmentRequest> GearRequests=[];internal readonly List<NewInventoryReadRequest> BagRequests=[];
 internal readonly List<string> Order=[];
 private void SendTrainingEquipment(NewTrainingEquipmentRequest q)
 {GearRequests.Add(NewTrainingEquipmentProtocol.DecodeRequest(NewTrainingEquipmentProtocol.EncodeRequest(q)));Order.Add("gear:"+q.Operation);}
 // Explicit transport-send double: production reducer + real codec; async socket/cancellation/graceful-send paths excluded.
 private Task RefreshInventoryRequest()
 {
  if(InventoryOpen&&InventoryOwner is{} owner&&inventoryState.Refresh(owner) is{} q){BagRequests.Add(NewConfiguredInventoryRead.DecodeRequest(NewConfiguredInventoryRead.EncodeRequest(q)));Order.Add("bag:Read");}return Task.CompletedTask;
 }
 private void EnsureInventoryView()
 {
  inventoryView??=new(inventoryState,()=>InventoryOwner,()=>{inventoryWindowGeneration++;Order.Add("bag:Closed");status.Text="closed";},()=>trainingEquipmentNegotiated,
   ()=>trainingEquipment.OutcomeUnknown||trainingEquipment.Faulted||trainingEquipment.MutationPending?null:trainingEquipment.Display(TrainingEquipmentContext),OpenTrainingEquipmentFromInventory,()=>trainingEquipment.OutcomeUnknown,TrainingInventoryReadBlock,RefreshTrainingInventoryExplicit);
 }
 private void ReceiveKillTaskOrOrdinary(NewKillTaskInboundLease captured,Packet packet)=>throw new InvalidDataException("unexpected_opcode");
 internal NavigationController(){trainingEquipment=new(Clock);inventoryState=new(Clock);trainingEquipment.Authenticate(TrainingEquipmentContext!,NewTrainingEquipmentProtocol.PolicySha256);}
 internal NewTrainingEquipmentClientState Gear=>trainingEquipment;internal NewConfiguredInventoryReadClientState Bag=>inventoryState;
 internal FakeEquipmentView View=>trainingEquipmentView!;internal FakeInventoryView BagView=>inventoryView!;
 internal NewTrainingEquipmentClientContext? Context=>TrainingEquipmentContext;internal NewInventoryClientOwner? Owner=>InventoryOwner;
 internal NewKillTaskInboundLease Lease=>new(connection,generation,connection.Reader);
 internal void OpenBag()=>OpenInventory();internal void OpenGear()=>OpenTrainingEquipment();internal void DirectBagAction()=>OpenTrainingEquipmentFromInventory();
 internal void Refresh(){RefreshTrainingEquipment();RefreshInventory();}
 internal void CloseGear()=>CloseTrainingEquipment();internal void ExplicitRefresh()=>RefreshTrainingInventoryExplicit();
 internal void DeliverGear(NewTrainingEquipmentReply r,NewKillTaskInboundLease? lease=null)=>ReceiveTrainingEquipmentOrOther(lease??Lease,new Packet(NewTrainingEquipmentProtocol.Reply,NewTrainingEquipmentProtocol.EncodeReply(r)));
 internal void DeliverBag(NewInventoryReadReply r,NewKillTaskInboundLease? lease=null)=>DeliverRaw(NewConfiguredInventoryRead.EncodeReply(r),lease);
 internal void DeliverRaw(byte[] body,NewKillTaskInboundLease? lease=null)=>ReceiveInventoryOrOther(lease??Lease,new Packet(NewConfiguredInventoryRead.Reply,body));
 internal void AdvanceWorld(long n){position=position! with{Revision=n};}
 internal void Boundary(int kind)
 {
  switch(kind){case 0:connection=new();break;case 1:generation++;break;case 2:connection.Reader++;break;
   case 3:lobbyAdmittedCharacter=new("other");manualLevel.DisplayState=new(new("other"));break;
   case 4:guideServerGeneration++;break;case 5:position=position! with{ClientMapId=3};break;
   case 6:position=position! with{MapEpoch=22};mountedEpoch=22;break;
   case 7:ordinaryLife.CanAct=false;break;case 8:connection.Connected=false;break;
   case 9:ordinaryLife.State=ordinaryLife.State! with{LifeSequence=42};break;default:throw new Exception("boundary");}
 }
 internal static ImmutableArray<NewInventoryReadRow> Rows(int quantity=1)=>[new(NewTrainingEquipmentProtocol.RawKey,quantity)];
 internal NewTrainingEquipmentSnapshot Snapshot(bool equipped=false,long revision=7,char root='c',char receipt='b')=>new(Context!.Owner,14,NewTrainingEquipmentProtocol.StorageProfile,NewTrainingEquipmentProtocol.PolicySha256,revision,Checks.H(root),NewConfiguredInventoryRead.InventorySha256(Rows()),NewTrainingEquipmentProtocol.RawKey,NewTrainingEquipmentProtocol.DisplayItemType,1,true,equipped,Checks.H('f'),Checks.H(receipt),NewTrainingEquipmentProtocol.DamagePolicySha256,equipped?43:25,equipped?43:25,equipped?61:25);
 internal NewTrainingEquipmentReply GearReply(NewTrainingEquipmentRequest q,string code="state",NewTrainingEquipmentSnapshot? snapshot=null,NewTrainingEquipmentPrompt? prompt=null)=>new(1,q.Mode,q.RequestId,true,code,snapshot??Snapshot(),prompt);
 internal NewInventoryReadReply[] BagReplies(NewInventoryReadRequest q,long revision=7,char root='c',long? world=null,ImmutableArray<NewInventoryReadRow>? rows=null)
 {
  var all=rows??Rows();var o=q.Owner;var scope=new NewInventoryReadScope(o.CharacterId,o.ConnectionGeneration,o.MapId,o.MapEpoch,world??o.WorldRevision,revision,Checks.H(root),NewConfiguredInventoryRead.InventorySha256(all));int count=NewConfiguredInventoryRead.PageCount(all.Length);
  return Enumerable.Range(0,count).Select(i=>new NewInventoryReadReply(1,q.Mode,q.RequestId,q.Owner,"Page","ok",scope,new(all.Length,i,count,all.Skip(i*64).Take(64).ToImmutableArray()))).ToArray();
 }
 internal void SettleBag(long revision=7,char root='c'){foreach(var r in BagReplies(BagRequests.Last(),revision,root))DeliverBag(r);}
 internal void SettleGear(bool equipped=false,long revision=7,char root='c',char receipt='b')=>DeliverGear(GearReply(GearRequests.Last(),snapshot:Snapshot(equipped,revision,root,receipt)));
 internal void ReadyGear(bool equipped=false){OpenBag();SettleBag();BagView.BagCallback()();SettleGear(equipped);}
 internal NewTrainingEquipmentRequest Prepare(NewTrainingEquipmentAction action){View.Prepare!(action);return GearRequests.Last();}
 internal NewTrainingEquipmentRequest Prompt(NewTrainingEquipmentAction action){var q=Prepare(action);DeliverGear(GearReply(q,"prepared",Gear.Last,new(Guid.Parse("12345678-1234-5678-9abc-def012345678"),action,10000,NewTrainingEquipmentProtocol.Notice)));return q;}
 internal NewTrainingEquipmentRequest Confirm(NewTrainingEquipmentAction action){Prompt(action);View.Confirm!();return GearRequests.Last();}
 internal NewTrainingInventoryRootReadout? Readout()=>NewTrainingInventoryRootReadout.Join(Bag.Status,Bag.Display(Owner),Gear.Display(Context),NewTrainingEquipmentProtocol.RawKey,Gear.OutcomeUnknown,Gear.Faulted,Gear.MutationPending);
}
