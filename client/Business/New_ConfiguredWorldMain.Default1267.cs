using Godot;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Client.UI;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewDefault1267Agreement? admittedDefault1267;
 // Stage 2 safety stop. Do not remove until State/root/receive/menu/lifecycle closure
 // and its tests are implemented. Null intent preserves the existing route.
 private void RequireDefault1267BridgeComplete()
 {
  if(options?.Default1267 is not null)throw new InvalidDataException("default1267_client_bridge_not_enabled");
 }
 private void RequireDefault1267DirectJoinAllowed()
 {
  if(options?.Default1267 is not null)throw new InvalidDataException("default1267_client_selected_join_required");
 }
 private void AdmitDefault1267JoinIntent(NewConfiguredWorldJoinResult join)
 {
  var intent=options?.Default1267;
  if(intent is null)
  {
   if(join.Default1267 is not null)throw new InvalidDataException("default1267_unsolicited_join");
   admittedDefault1267=null;return;
  }
  var root=join.Default1267;
  if(options?.OrdinaryLobbyEnabled!=true||!LobbyCurrent||lobbyJoining is null||
     !NewDefault1267RootScope.Shape(root)||!intent.Matches(root!.Negotiation)||
     root.State!="AwaitingRosterAck"||join.Position is null||
     root.Negotiation.CharacterId!=lobbyJoining.Character.CharacterId||
     root.Negotiation.ConnectionGeneration!=join.GuideConnectionGeneration||
     root.Negotiation.MapEpoch!=join.Position.MapEpoch)
      throw new InvalidDataException("default1267_selected_join_root");
  admittedDefault1267=intent;
 }
 private readonly NewDefault1267ClientState default1267State=new(()=>System.Environment.TickCount64);
 private readonly NewDefault1267VerifiedStatus default1267VerifiedStatus=new();
 private NewDefault1267View? default1267View;
 private NewDefault1267VerifiedStatusView? default1267VerifiedStatusView;
 private NewConfiguredEntityState? default1267Target;
 private void CreateDefault1267View(CanvasLayer canvas)
 {
  default1267VerifiedStatusView=new(){Name="ConfiguredDefault1267VerifiedStatus"};canvas.AddChild(default1267VerifiedStatusView);
  default1267VerifiedStatusView.Configure(default1267VerifiedStatus);
  default1267View=new(){Name="ConfiguredDefault1267"};canvas.AddChild(default1267View);
  default1267View.Configure(default1267State,RequestDefault1267,CloseDefault1267);
 }
 private void CompleteDefault1267Join(NewConfiguredWorldJoinResult join)
 {
  if(admittedDefault1267 is not{} agreement)return;
  if(!LobbyCurrent||lobbyWire?.EnteredWorld!=true||lobbyAdmittedCharacter?.CharacterId!=join.Default1267?.Negotiation.CharacterId)
   throw new InvalidDataException("default1267_completed_lobby_owner");
  // AcceptPosition may ClearWorld; admit AFTER that and the real directory completion.
  default1267State.Admit(agreement,join.Default1267!);default1267VerifiedStatus.Admit(agreement,join.Default1267!);RefreshDefault1267();
 }
 private void ObserveDefault1267World(NewConfiguredWorldState worldState)
 {
  if(admittedDefault1267 is null)
  {if(worldState.Default1267 is not null)throw new InvalidDataException("default1267_unsolicited_state");return;}
  var root=worldState.Default1267;
  if(!NewDefault1267RootScope.Shape(root)||root!.Negotiation.CharacterId!=lobbyAdmittedCharacter?.CharacterId||
     root.Negotiation.ConnectionGeneration!=guideServerGeneration||root.Negotiation.MapEpoch!=worldState.Position.MapEpoch)
   throw new InvalidDataException("default1267_world_position_owner");
  // AcceptPosition first retires the prior map. Observe then installs the new Host scope.
  default1267State.Observe(root);default1267VerifiedStatus.Observe(root);RefreshDefault1267();
 }
 private bool Default1267WorldAllowsAction=>!gracefulExitStarted&&!exiting&&admittedDefault1267 is not null&&
  connection.Connected&&LobbyCurrent&&lobbyWire?.EnteredWorld==true&&ready&&combatJoined&&position is{} p&&
  mountedEpoch==p.MapEpoch&&!travelSent&&commandRevision is null&&queuedMove is null&&
  OrdinaryLifeWorldCurrent&&ordinaryLife.WorldAdmitted&&ordinaryLife.CanAct&&
  ordinaryLife.State is{} life&&life.Scope.CharacterId==lobbyAdmittedCharacter?.CharacterId&&
  life.Scope.ConnectionGeneration==guideServerGeneration&&manualLevel.AuthenticatedCharacterId==life.Scope.CharacterId;
 private bool Default1267Contact(NewConfiguredEntityState target)
 {
  if(!Default1267WorldAllowsAction||position is not{} p||npcSource is null||!target.Alive||!target.Entity.IsNpc||target.Entity.ClientMapId!=p.ClientMapId)return false;
  var matches=roster.Where(n=>n.Entity.EntityId==target.Entity.EntityId).ToArray();
  if(matches.Length!=1||!matches[0].Alive||matches[0].Generation!=target.Generation||matches[0].Entity!=target.Entity)return false;
  double dx=p.X-target.Entity.X,dz=p.Z-target.Entity.Z;
  return double.IsFinite(dx)&&double.IsFinite(dz)&&dx*dx+dz*dz<=NewConfiguredNpcReadProtocol.ContactDistance*NewConfiguredNpcReadProtocol.ContactDistance;
 }
 private bool TryOpenDefault1267Choice(string key)
 {
  if(admittedDefault1267 is null||key is not("quest:1267:publisher" or "quest:1267:verifier"))return false;
  if(!Default1267WorldAllowsAction||position is not{} p||npcSource is null||npcClient.Expire()||npcClient.Menu is not{} menu)return true;
  // Accepted menu already passed source.ValidateResultContent; revalidate retained content.
  npcSource.ValidateResultContent(menu);
  var target=NewDefault1267NpcMenuBinding.Match(menu,p,roster,key);
  if(target is null||!Default1267Contact(target)||default1267State.Pending is not null||default1267State.OutcomeUnknown)return true;
  CancelClickAttack();CancelNpcApproach();ClearBasicAttackSelection();pendingPortal=null;
  CloseNpc();worldMap.Close();
  if(default1267State.Open(target.Entity.EntityId,key.EndsWith(":publisher",StringComparison.Ordinal)))
  {default1267Target=target;RequestDefault1267("Inspect");}
  return true;
 }
 private void RequestDefault1267(string operation)
 {
  if(RejectGracefulBusinessEntry())return;
  if(default1267Target is not{} target||!Default1267Contact(target)){CloseDefault1267();return;}
  if(default1267State.Request(operation) is{} request)
  {
   if(operation is "BeginAccept" or "ExecuteAccept" or "ExecuteSubmit")default1267VerifiedStatus.MarkMutationPending();
   _=SendDefault1267(request);
  }
  RefreshDefault1267();
 }
 private async Task SendDefault1267(NewDefault1267Request request)
 {
  var transport=connection;int local=generation;var receive=transport.CaptureReceiveLease();
  try
  {
   await GuardBusinessSend(async()=>
   {
    if(!receive.CanDrain||!ReferenceEquals(default1267State.Pending?.Request,request)||admittedDefault1267 is null)
     throw new IOException("default1267_send_owner");
    int outcome=-1;
    await transport.SendPacketObservedAsync(new Packet(NewDefault1267Protocol.Request,JsonSerializer.SerializeToUtf8Bytes(request,NewConfiguredWorldContract.Json)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
    if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted)throw new IOException("default1267_write_unconfirmed");
   });
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e))
  {
   if(gracefulExitStarted){RecordGracefulApplicationFault("default1267_send_failed:"+e.GetType().Name);return;}
   if(ReferenceEquals(transport,connection)&&local==generation&&connection.IsReceiveGeneration(receive.Generation))
   {default1267State.SendFailed(request);RefreshDefault1267();}
  }
 }
 private void ReceiveDefault1267OrOther(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewDefault1267Protocol.Response){ReceiveLobbyOrOther(captured,packet);return;}
  if(gracefulExitStarted||exiting||!ReferenceEquals(captured.Transport,connection)||captured.LocalGeneration!=generation||!connection.IsReceiveGeneration(captured.ReceiveGeneration))return;
  if(admittedDefault1267 is null||!LobbyCurrent||lobbyWire?.EnteredWorld!=true)throw new InvalidDataException("default1267_reply_not_admitted");
  var previous=default1267State.Display;
  bool ledgerRefresh=default1267State.Receive(packet.Payload);
  if(ledgerRefresh)manualLevel.RequestRefresh();
  if(default1267State.OutcomeUnknown)default1267VerifiedStatus.ObserveUnknownOutcome();
  else if(!ReferenceEquals(previous,default1267State.Display))
  {
   if(default1267State.Display is{} reply)default1267VerifiedStatus.ObserveReply(reply);
   else default1267VerifiedStatus.InvalidateSnapshot();
  }
  else if(ledgerRefresh)default1267VerifiedStatus.InvalidateSnapshot();
  RefreshDefault1267(); // A successful reply does not itself Close or replay an action.
 }
 private void RefreshDefault1267()
 {
  if(gracefulExitStarted)return;
  default1267State.Expire();
  if(default1267State.OutcomeUnknown)default1267VerifiedStatus.ObserveUnknownOutcome();
  if(default1267State.IsOpen&&default1267Target is{} target&&!Default1267Contact(target))CloseDefault1267();
  default1267View?.Refresh();default1267VerifiedStatusView?.Refresh();if(default1267State.TakeNotice() is{} notice)status.Text=notice;
 }
 private void CloseDefault1267()
 {if(gracefulExitStarted)return;default1267State.Close();default1267Target=null;default1267View?.Refresh();}
 private void ClearDefault1267World()
 {if(gracefulExitStarted)return;default1267State.ClearWorldScope();default1267VerifiedStatus.ClearWorldScope();default1267Target=null;default1267View?.Refresh();default1267VerifiedStatusView?.Refresh();}
 private void RetireDefault1267Session()
 {if(gracefulExitStarted)return;default1267State.Retire();default1267VerifiedStatus.Retire();admittedDefault1267=null;default1267Target=null;default1267View?.Refresh();default1267VerifiedStatusView?.Refresh();}
}
