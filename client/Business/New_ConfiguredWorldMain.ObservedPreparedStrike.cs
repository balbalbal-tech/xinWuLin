using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Explicit schema14 NEW v2. No original learning/MP/qi/skill701 or schema22/23 admission.
public partial class NewConfiguredWorldMain
{
 private readonly NewObservedPreparedStrikeClientState observedPreparedClient=new();
 private object? observedPreparedTransport;
 private int observedPreparedGeneration;
 private double observedPreparedWaitAt;
 private bool observedPreparedWaiting;
 private string? RequestedObservedPreparedStrikeMode=>NewObservedPreparedStrikeClientState.RequestedMode(
  options?.ObservedPreparedStrikeEnabled==true,options?.PreparedStrikeEnabled==true);
 private void AdmitObservedPreparedStrikeJoin(NewConfiguredWorldJoinResult join)
 {
  NewObservedPreparedStrikeClientState.ValidateJoinCapabilities(options?.ObservedPreparedStrikeEnabled==true,
   options?.PreparedStrikeEnabled==true,join);
  observedPreparedTransport=options?.ObservedPreparedStrikeEnabled==true?connection:null;
  observedPreparedGeneration=options?.ObservedPreparedStrikeEnabled==true?generation:0;
 }
 private NewObservedPreparedStrikeClientOwner? ObservedPreparedOwner
 {
  get
  {
   if(gracefulExitStarted||exiting||options is not{ObservedPreparedStrikeEnabled:true,PreparedStrikeEnabled:false}||
    !ReferenceEquals(observedPreparedTransport,connection)||observedPreparedGeneration!=generation||
    !OrdinaryLifeWorldCurrent||ordinaryLife.State is not{} life||
    all31Scope is null||position is null)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   return new(connection,generation,lease.Generation,new(ordinaryLifeCharacter,ordinaryLifeServerGeneration,
    position.ClientMapId,position.MapEpoch,all31Client.InstanceId,life.LifeSequence));
  }
 }
 private void TickObservedPreparedStrike()
 {
  if(gracefulExitStarted||exiting||options?.ObservedPreparedStrikeEnabled!=true)return;
  if(ObservedPreparedOwner is not{} current)
  {
   if(observedPreparedClient.Enabled&&observedPreparedClient.Busy)
   {observedPreparedClient.MarkUnconfirmed();Fail("NEW观察式准备攻击所属范围失效；结果待核对，不自动重发");}
   else if(observedPreparedClient.Enabled)RetireObservedPreparedStrike();
   return;
  }
  if(observedPreparedClient.Enabled&&!observedPreparedClient.Matches(current))
  {observedPreparedClient.MarkUnconfirmed();Fail("NEW观察式准备攻击生命/连接已变化；请显式重连核对");return;}
  if(!observedPreparedClient.Enabled&&observedPreparedClient.Code=="retired"&&all31Client.Ready&&OrdinaryPlayerLifeAllowsAction)
  {SendObservedPrepared(observedPreparedClient.Open(current,true),current);return;}
  RejectObservedPreparedDeadline();
 }
 // Processing-time hard deadline. A timed-out write is uncertain, never relabeled as unexecuted.
 // Every business ingress checks before changing state or refreshing the wait timestamp.
 private bool RejectObservedPreparedDeadline()
 {
  if(!observedPreparedWaiting||!observedPreparedClient.Busy||
   !NewObservedPreparedStrikeClientState.ResponseExpired(FieldAiNow,observedPreparedWaitAt))return false;
  observedPreparedClient.MarkUnconfirmed();
  Fail("NEW观察式准备攻击响应超时，执行结果未确认；不会重发，请显式重连核对");return true;
 }
 private async void SendObservedPrepared(NewObservedPreparedStrikeRouteRequest request,NewObservedPreparedStrikeClientOwner current)
 {
  using var callback=TrackGracefulBusinessCallback();
  try
  {
   RequireGracefulBusinessOpen();
   if(!observedPreparedClient.Matches(current)||current.Transport is not GameConnection transport||
    !ReferenceEquals(transport,connection)||current.Generation!=generation)throw new InvalidDataException("observed_prepared_send_owner");
   if(RejectObservedPreparedDeadline())return;
   var bytes=NewConfiguredObservedPreparedStrikeRouteProtocol.Encode(request);
   observedPreparedWaitAt=FieldAiNow;observedPreparedWaiting=true;
   GameConnection.BinaryWriteOutcome? outcome=null;
   await transport.SendPacketObservedAsync(new Packet(NewConfiguredObservedPreparedStrikeRouteProtocol.Request,bytes),
    System.Threading.CancellationToken.None,value=>outcome=value);
   if(observedPreparedClient.Matches(current)&&RejectObservedPreparedDeadline())return;
   // Never use a replacement connection, and never treat a swallowed I/O failure as a successful write.
   if(observedPreparedClient.Matches(current)&&outcome!=GameConnection.BinaryWriteOutcome.SocketWriteCompleted)
   {observedPreparedClient.MarkUnconfirmed();Fail("NEW观察式准备攻击写入未确认；不会自动重试");}
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)||e is OperationCanceledException)
  {
   if(observedPreparedClient.Matches(current))
   {observedPreparedClient.MarkUnconfirmed();Fail("NEW观察式准备攻击发送未确认："+e.GetType().Name);}
  }
 }
 private bool HandleObservedPreparedStrikeShortcut(InputEvent input)
 {
  if(gracefulExitStarted||exiting||options?.ObservedPreparedStrikeEnabled!=true||!OrdinaryPlayerLifeAllowsAction||
   input is not InputEventKey{Pressed:true,Echo:false} key||key.Keycode is not(Key.Key2 or Key.Key3)||
   key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||
   GetViewport().GuiGetFocusOwner() is not null||BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true)return false;
  if(ObservedPreparedOwner is not{} current||!observedPreparedClient.Matches(current)||!observedPreparedClient.Opened)return false;
  if(RejectObservedPreparedDeadline()){GetViewport().SetInputAsHandled();return true;}
  try
  {
   if(key.Keycode==Key.Key3)
   {
    var cancel=observedPreparedClient.Cancel(current);
    if(cancel is not null)
    {
     SendObservedPrepared(cancel,current);
     // Send is async void: synchronous rejection must retain its failure diagnostic.
     // AwaitingCancel is set only while that operation has a pending request.
     if(ObservedPreparedOwner==current&&observedPreparedClient.Matches(current)&&!observedPreparedClient.Unknown&&
      observedPreparedClient.Busy&&observedPreparedClient.Code=="AwaitingCancel")
      status.Text="NEW观察式准备攻击：取消已请求，等待服务器确认";
    }
    else status.Text=observedPreparedClient.Unknown?"结果未确认，不能重发或取消；请重连核对":"本次没有发送取消；若准备ACK未到，请等确认后再按3";
   }
   else if(!observedPreparedClient.Busy&&!preparedClient.Busy&&TryResolveBasicAttackTarget(out uint entity)&&
    BasicAttackInputAllowed(entity)&&all31Scope is{} scope&&position is{} p&&
    RuntimeAttackPose(entity,out long? pose)&&pose is >0)
   {
    var reservation=all31Client.TryAttack(scope,entity,p.Revision,true);
    if(reservation is not null)
    {
     var request=observedPreparedClient.Prepare(current,reservation with{RuntimePoseRevision=pose});
     CancelClickAttack();combatPendingAt=combatClock.GetTimestamp();SendObservedPrepared(request,current);
     // Same synchronous call turn: no progress may replace a Send failure or a completed receipt.
     if(ObservedPreparedOwner==current&&observedPreparedClient.Matches(current)&&!observedPreparedClient.Unknown&&
      observedPreparedClient.Busy&&observedPreparedClient.Code=="AwaitingPrepare")
      status.Text="NEW观察式准备攻击：300ms准备，3请求取消；零资源临时规则，非原版技能701";
    }
   }
  }
  catch(Exception e)when(NewConfiguredWorldClientInputs.IsRecoverable(e)||e is OperationCanceledException)
  {observedPreparedClient.MarkUnconfirmed();Fail("NEW观察式准备攻击本地请求未确认："+e.GetType().Name);}
  GetViewport().SetInputAsHandled();return true;
 }
 private void AcceptObservedPreparedStrike(NewObservedPreparedStrikeRouteReply reply)
 {
  if(options?.ObservedPreparedStrikeEnabled!=true)throw new InvalidDataException("observed_prepared_reply_without_explicit_mode");
  if(ObservedPreparedOwner is not{} current)return;
  // _Process drains packets BEFORE Tick: Receive must fence expired Open/terminal grants itself.
  if(RejectObservedPreparedDeadline())return;
  // The same authenticated life may be dead. Accept only its terminal receipt; never a new action.
  if(!OrdinaryPlayerLifeAllowsAction&&reply.State is not{Phase:"Committed" or "Rejected" or "Cancelled" or "OutcomeUnknown"})return;
  bool wasOpened=observedPreparedClient.Opened,wasEnabled=observedPreparedClient.Enabled;
  var state=observedPreparedClient.Accept(current,reply);
  if(!observedPreparedClient.Busy)observedPreparedWaiting=false;
  if(state is null)
  {
   if((!wasOpened&&observedPreparedClient.Opened)||(wasEnabled&&!observedPreparedClient.Enabled))
    status.Text=observedPreparedClient.Opened?"NEW观察式准备攻击已协商：T选目标，2准备，3请求取消；非原版技能":observedPreparedClient.Code;
   return;
  }
  if(state.Phase=="Cancelled")
  {
   if(all31Scope is null||!all31Client.CancelPreparedReservation(all31Scope,state.AttackSequence))
    throw new InvalidDataException("observed_prepared_cancel_reservation");
  }
  else if(state.AttackResult is{} result)AcceptAll31Result(result);
  status.Text="NEW观察式准备攻击："+state.Code+"；伤害与HP仅以完整服务器状态为准";
 }
 private void RetireObservedPreparedStrike(){observedPreparedClient.Retire();observedPreparedWaitAt=0;observedPreparedWaiting=false;}
}
