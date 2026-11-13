using Godot;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private readonly NewPreparedStrikeClientState preparedClient=new();
 private double preparedWaitAt;
 private NewPreparedStrikeClientOwner? PreparedOwner
 {
  get
  {
   if(options?.PreparedStrikeEnabled!=true||!OrdinaryLifeWorldCurrent||!OrdinaryPlayerLifeAllowsAction||
    ordinaryLife.State is not{} life||all31Scope is null||position is null)return null;
   var lease=connection.CaptureReceiveLease();if(!lease.CanDrain)return null;
   return new(connection,generation,lease.Generation,new(ordinaryLifeCharacter,ordinaryLifeServerGeneration,position.ClientMapId,position.MapEpoch,all31Client.InstanceId,life.LifeSequence));
  }
 }
 private void TickPreparedStrike()
 {
  if(options?.PreparedStrikeEnabled!=true)return;
  if(PreparedOwner is not{} current)
  {if(preparedClient.Enabled&&preparedClient.Busy){preparedClient.MarkUnconfirmed();Fail("NEW准备攻击所属范围已失效；请显式重连核对，不自动重试");}return;}
  if(preparedClient.Enabled&&!preparedClient.Matches(current))
  {preparedClient.MarkUnconfirmed();Fail("NEW准备攻击所属生命/连接已变化；请显式重连");return;}
  if(!preparedClient.Enabled&&preparedClient.Code=="retired"&&all31Client.Ready)
  {SendPrepared(preparedClient.Open(current,true),current);return;}
  if(preparedClient.Busy&&FieldAiNow-preparedWaitAt>=30_000)
  {preparedClient.MarkUnconfirmed();Fail("NEW准备攻击响应未确认；不自动重试，请显式重连");}
 }
 private async void SendPrepared(NewPreparedStrikeRouteRequest request,NewPreparedStrikeClientOwner current)
 {
  preparedWaitAt=FieldAiNow;
  try{await connection.SendAsync(NewConfiguredPreparedStrikeRouteProtocol.Request,request);}
  catch(Exception e){if(preparedClient.Matches(current)){preparedClient.MarkUnconfirmed();Fail("NEW准备攻击写入未确认："+e.GetType().Name);}}
 }
 private bool HandlePreparedStrikeShortcut(InputEvent input)
 {
  if(options?.PreparedStrikeEnabled!=true||input is not InputEventKey{Pressed:true,Echo:false} key||
   key.Keycode is not(Key.Key2 or Key.Key3)||key.CtrlPressed||key.AltPressed||key.MetaPressed||key.ShiftPressed||
   GetViewport().GuiGetFocusOwner() is not null||BasicAttackModalOpen||sourceHud?.NavigationMenuOpen==true)return false;
  if(PreparedOwner is not{} current||!preparedClient.Matches(current)||!preparedClient.Opened)return false;
  if(key.Keycode==Key.Key3)
  {
   var cancel=preparedClient.Cancel(current);if(cancel is not null){SendPrepared(cancel,current);status.Text="NEW准备攻击：已请求取消，等待服务端确认";}
  }
  else if(!preparedClient.Busy&&TryResolveBasicAttackTarget(out uint entity)&&BasicAttackInputAllowed(entity)&&
   all31Scope is{} scope&&position is{} p&&RuntimeAttackPose(entity,out long? pose)&&pose is >0)
  {
   var reservation=all31Client.TryAttack(scope,entity,p.Revision,true);
   if(reservation is not null)
   {
    var request=preparedClient.Prepare(current,reservation with{RuntimePoseRevision=pose});
    CancelClickAttack();combatPendingAt=combatClock.GetTimestamp();SendPrepared(request,current);
    status.Text="NEW训练准备攻击：300ms准备，非原版技能；等待服务端，3请求取消";
   }
  }
  GetViewport().SetInputAsHandled();return true;
 }
 private void AcceptPreparedStrike(NewPreparedStrikeRouteReply reply)
 {
  if(options?.PreparedStrikeEnabled!=true)throw new InvalidDataException("prepared_reply_without_explicit_mode");
  if(PreparedOwner is not{} current)return;
  bool wasOpened=preparedClient.Opened,wasEnabled=preparedClient.Enabled;
  var state=preparedClient.Accept(current,reply);
  if(state is null)
  {
   if((!wasOpened&&preparedClient.Opened)||(wasEnabled&&!preparedClient.Enabled))
    status.Text=preparedClient.Opened?"NEW训练准备攻击已协商：2准备，3请求取消；非原版技能":preparedClient.Code;
   return;
  }
  if(state.Phase=="Cancelled")
  {
   if(all31Scope is null||!all31Client.CancelPreparedReservation(all31Scope,state.AttackSequence))throw new InvalidDataException("prepared_cancel_reservation");
  }
  else if(state.AttackResult is{} result)AcceptAll31Result(result);
  status.Text="NEW准备攻击："+state.Code+"；伤害仅以完整服务器状态为准";
 }
 private void RetirePreparedStrike(){preparedClient.Retire();preparedWaitAt=0;}
}
