using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Client.World;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private sealed record WarningOwner(int Local,GameConnection Transport,int Receive,NewOrdinaryPlayerLifeScope Scope);
 private sealed class WarningHeld(WarningOwner owner,NewOrdinaryWarningIdentity identity,ActorView actor,ActorView hero)
 {
  internal readonly WarningOwner Owner=owner;
  internal readonly NewOrdinaryWarningIdentity Identity=identity;
  internal readonly ActorView Actor=actor,Hero=hero;
  internal readonly CancellationTokenSource AckCancellation=new();
 }
 private readonly NewWarningSequenceGate warningSequences=new();
 private WarningOwner? warningOwner;
 private WarningHeld? warningHeld;
 private NewWarningCanvas? warningCanvas;
 private bool warningNegotiated;
 private Task<bool> warningCancelTail=Task.FromResult(true);
 private string? RequestedOrdinaryWarningMode=>options?.OrdinaryWarningEnabled==true&&options.ManualLevelEnabled&&options.All31CombatEnabled&&!options.FieldAiEnabled?NewConfiguredOrdinaryWarningProtocol.Mode:null;
 private void AdmitOrdinaryWarningJoin(NewConfiguredWorldJoinResult join)
 {
  RetireOrdinaryWarningSession();warningCancelTail=Task.FromResult(true);
  if(join.OrdinaryWarningMode!=RequestedOrdinaryWarningMode)throw new InvalidDataException("ordinary_warning_negotiation");
  warningNegotiated=join.OrdinaryWarningMode==NewConfiguredOrdinaryWarningProtocol.Mode;
 }
 private static NewWarningKey WarningKey(NewOrdinaryWarningIdentity i)=>new(i.WarningSequence,i.AttackerEntityId,i.AttackerGeneration,
  i.Scope.CharacterId,i.LifeSequence,i.Scope.InstanceId+":"+i.Scope.MapEpoch,i.Scope.MapId);
 private bool WarningTransportCurrent(WarningOwner own)=>!gracefulExitStarted&&!exiting&&own.Local==generation&&ReferenceEquals(own.Transport,connection)&&
  connection.Connected&&connection.IsReceiveGeneration(own.Receive);
 private WarningOwner? CurrentWarningOwner()
 {
  if(!warningNegotiated||!OrdinaryLifeOwnerCurrent||ordinaryLife.State is not{} life)return null;
  var receive=connection.CaptureReceiveLease();
  if(warningOwner is{} own&&own.Local==generation&&ReferenceEquals(own.Transport,connection)&&own.Receive==receive.Generation&&own.Scope==life.Scope)return own;
  RetireOrdinaryWarning();warningOwner=new(generation,connection,receive.Generation,life.Scope);warningSequences.SetOwner(warningOwner);return warningOwner;
 }
 private void AcceptOrdinaryWarning(NewOrdinaryWarningState state)
 {
  if(CurrentWarningOwner() is not{} own||state.Identity.Scope!=own.Scope)return;
  var key=WarningKey(state.Identity);
  if(state.Phase=="End")
  {if(warningSequences.End(own,key))RetireOrdinaryWarning(sendCancel:false);return;}
  if(state.Phase!="Start")throw new InvalidDataException("ordinary_warning_phase");
  var previous=warningSequences.Active;
  if(!warningSequences.Start(own,key,checked((long)FieldAiNow+15000)))return;
  if(previous==key)return;
  if(ordinaryLife.State is not{Hp:>0} life||life.LifeSequence!=state.Identity.LifeSequence||!OrdinaryLifeWorldCurrent||
   !ordinaryLife.CanAct||position is null||state.WorldRevision>position.Revision||travelSent||hero is null||hero.Dead||!all31Client.Published.TryGetValue(state.Identity.AttackerEntityId,out var hp)||
   hp.Generation!=state.Identity.AttackerGeneration||hp.Hp<=0||presentation?.ResolveOrdinaryWarningActor(own.Scope.MapEpoch,hp) is not{} actor){RetireOrdinaryWarning();return;}
  RetireOrdinaryWarning(retireSequence:false);
  var held=new WarningHeld(own,state.Identity,actor,hero);warningHeld=held;
  if(warningCanvas is null){warningCanvas=new();AddChild(warningCanvas);}
  warningCanvas.Begin(()=>WarningEligible(held),()=>_=SendWarningAck(held),()=>{if(ReferenceEquals(warningHeld,held))RetireOrdinaryWarning();});
 }
 private bool WarningEligible(WarningHeld held)
 {
  return ReferenceEquals(warningHeld,held)&&ReferenceEquals(warningOwner,held.Owner)&&WarningTransportCurrent(held.Owner)&&
   warningSequences.Active==WarningKey(held.Identity)&&FieldAiNow<warningSequences.Deadline&&
   !travelSent&&OrdinaryLifeWorldCurrent&&ordinaryLife.CanAct&&ordinaryLife.State is{Hp:>0} life&&
   life.Scope==held.Identity.Scope&&life.LifeSequence==held.Identity.LifeSequence&&
   ReferenceEquals(hero,held.Hero)&&GodotObject.IsInstanceValid(held.Hero)&&!held.Hero.Dead&&held.Hero.IsVisibleInTree()&&
   all31Client.Published.TryGetValue(held.Identity.AttackerEntityId,out var hp)&&hp.Hp>0&&hp.Generation==held.Identity.AttackerGeneration&&
   ReferenceEquals(presentation?.ResolveOrdinaryWarningActor(held.Owner.Scope.MapEpoch,hp),held.Actor);
 }
 private async Task SendWarningAck(WarningHeld held)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  if(!WarningEligible(held))return;
  // Scope token cancels an ACK waiting for SendLock. A write already begun cannot
  // be retracted; the later exact cancellation and server final check own that race.
  var request=new NewOrdinaryWarningRequest(1,NewConfiguredOrdinaryWarningProtocol.Mode,held.Identity,"RenderAdmitted");
  int outcome=-1;
  await held.Owner.Transport.SendPacketObservedAsync(new Packet(NewConfiguredOrdinaryWarningProtocol.Request,WireJson.Encode(request)),
   held.AckCancellation.Token,x=>Interlocked.Exchange(ref outcome,(int)x));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted&&ReferenceEquals(warningHeld,held))
  {if(gracefulExitStarted)RecordGracefulApplicationFault("admitted_warning_ack_write_not_confirmed");else RetireOrdinaryWarning();}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendWarningAck_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void RetireOrdinaryWarning(bool sendCancel=true,bool retireSequence=true)
 {
  var held=warningHeld;warningHeld=null;
  if(retireSequence)warningSequences.Retire();
  if(held is not null)
  {
   held.AckCancellation.Cancel(); // Intentionally not disposed while an asynchronous sender may still register.
   if(sendCancel)warningCancelTail=SendWarningCancelAfter(warningCancelTail,held);
  }
  warningCanvas?.Retire();
 }
 private async Task<bool> SendWarningCancelAfter(Task<bool> prior,WarningHeld held)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  bool priorCompleted=await prior;
  if(!priorCompleted){if(gracefulExitStarted)RecordGracefulApplicationFault("prior_warning_cancel_not_confirmed");return false;}
  if(!WarningTransportCurrent(held.Owner)){if(gracefulExitStarted)RecordGracefulApplicationFault("pending_warning_cancel_not_dispatched_before_close");return false;}
  var request=new NewOrdinaryWarningRequest(1,NewConfiguredOrdinaryWarningProtocol.Mode,held.Identity,"VisibilityCancel");int outcome=-1;
  await held.Owner.Transport.SendPacketObservedAsync(new Packet(NewConfiguredOrdinaryWarningProtocol.Request,WireJson.Encode(request)),CancellationToken.None,
   x=>Interlocked.Exchange(ref outcome,(int)x));
  if(gracefulExitStarted&&Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted)RecordGracefulApplicationFault("admitted_warning_cancel_write_not_confirmed");
  return Volatile.Read(ref outcome)==(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted&&WarningTransportCurrent(held.Owner);
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendWarningCancelAfter_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void RetireOrdinaryWarningSession()
 {RetireOrdinaryWarning();warningNegotiated=false;warningOwner=null;warningSequences.SetOwner(null);}
 private void TickOrdinaryWarning()
 {
  if(warningHeld is{} held&&!WarningEligible(held))RetireOrdinaryWarning();
  warningCanvas?.RefreshEligibility();
 }
 private async Task SendWarningFencedTravel(NewConfiguredWorldTravelRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  // Captured cancellation completion, not SemaphoreSlim waiter ordering, is the fence.
  var pending=warningCancelTail;var transport=connection;int own=generation,receive=transport.CaptureReceiveLease().Generation;
  // BeginLifeTravel has already started the original transaction. Cancellation retires
  // navigation continuation, not this original warning-fenced Travel transaction.
  long navigation=taskNavigation.Active?taskNavigation.Generation:0;
  void RetireNavigation(){if(navigation!=0&&taskNavigation.Generation==navigation)CancelRecordedTaskNavigation();}
  if(navigation!=0&&!taskNavigation.BeginTravel(request))RetireNavigation();
  bool cancelled=await pending;
  if(gracefulExitStarted){RecordGracefulApplicationFault("pending_travel_not_dispatched_before_close");return;} // No new travel transaction after the writer fence.
  if(exiting||own!=generation||!ReferenceEquals(transport,connection)||!transport.Connected||!transport.IsReceiveGeneration(receive)||
   !travelSent||position is not{} p||p.MapEpoch!=request.MapEpoch||p.Revision!=request.Revision){RetireNavigation();return;}
  if(!cancelled){Fail("NEW预警取消写入未确认；传送未发送，请显式重连");return;}
  // BeginOrdinaryPlayerLifeTravel has already made CanAct false; do not require it here.
  if(navigation!=0&&taskNavigation.Generation==navigation&&taskNavigation.Active)
  {
   // No await within this check: retirement cannot affect a later user intent.
   if(TaskNavigationLifecycle is not{} current||!taskNavigation.Tick(current)||!taskNavigation.Dispatch(request))CancelRecordedTaskNavigation();
  }
  // SendAsync completion is NOT a socket-write receipt. Only the exact new
  // admitted Position/epoch can advance this continuation; no resend is scheduled.
  ObserveReadOnlyItineraryDispatch(request); // Observation only: the original send is unchanged.
  try{await SendTravelResultOrLegacy(transport,own,receive,request,RetireNavigation);}
  catch{RetireNavigation();throw;}
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendWarningFencedTravel_failed:"+gracefulError.GetType().Name);throw;}
 }
}
