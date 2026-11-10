using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewDefaultKillClientView defaultKillView=null!;
 private NewKillTaskClientOwnedInput? defaultComposite;
 private NewKillTaskAdmissionOwner? defaultKillOpenedOwner;
 // Same authenticated normal owner: switching typed windows cannot evade an
 // uncertain mutation in either reducer. Only Bind on a new connection resets it.
 private bool DefaultGenericMutationUnknown=>defaultGenericView?.OutcomeUnknown==true||defaultKillView?.OutcomeUnknown==true||defaultGuide1206View?.OutcomeUnknown==true;
 private bool BlockDefaultGenericUnknown()
 {if(!DefaultGenericMutationUnknown)return false;status.Text="同一角色的任务操作结果未确认；不能切换任务类型绕过，请显式重连核对。";return true;}
 private NewKillTaskClientContext? DefaultKillContext=>DefaultGenericContext is{} c?new(c.Transport,c.TransportGeneration,c.CharacterId,c.ConnectionGeneration,c.Position,c.CanInteract):null;
 private void CreateDefaultKill(CanvasLayer canvas)
 {defaultKillView=new();canvas.AddChild(defaultKillView);defaultKillView.Configure(request=>GuardBusinessSend(()=>SendDefaultKill(request)),()=>DefaultKillContext,id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),message=>status.Text=message);defaultKillView.ConfigureContinuation(DefaultKillContinuationCurrent,OpenDefaultKillContinuation);}
 private async Task SendDefaultKill(NewKillTaskRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  if(!defaultGenericNegotiated||defaultComposite is null||request.BindingIdentity!=defaultComposite.Composite.Identity)throw new InvalidOperationException("normal_kill_not_negotiated");
  var transport=connection;var lease=transport.CaptureReceiveLease();int own=generation,outcome=-1;
  await transport.SendPacketObservedAsync(new Packet(NewConfiguredKillTaskTransport.Request,WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||own!=generation||!ReferenceEquals(transport,connection)||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)throw new IOException("normal_kill_write_outcome_not_confirmed");
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendDefaultKill_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void ReceiveDefaultKill(NewKillTaskInboundLease captured,Packet packet)
 {
  if(defaultComposite is null)throw new InvalidDataException("normal_kill_binding_required");
  if(KillTaskOwner is not{} current||!defaultKillView.IsOpen)return;
  var lease=connection.CaptureReceiveLease();
  if(NewKillTaskClientInbound.Deliver(captured,current,defaultKillOpenedOwner,connection.Connected,lease.CanDrain&&connection.IsReceiveGeneration(captured.ReceiveGeneration),packet.Payload,reply=>{defaultKillView.Receive(reply);return true;}))manualLevel.RequestRefresh();
 }
 private bool TryOpenDefaultKillChoice(string key,NewConfiguredNpcReadResult menu)
 {
  if(defaultComposite is null||position is not{} p)return false;
  var target=roster.SingleOrDefault(x=>x.Entity.EntityId==menu.EntityId&&x.Alive&&x.Entity.IsNpc);if(target is null)return false;
  var selected=NewKillTaskClientAdmission.SelectSource(defaultComposite.Kill,key,target,p.ClientMapId);if(selected is null)return false;
  if(BlockDefaultGenericUnknown())return true;
  if(!OrdinaryLifeWorldCurrent||!ordinaryLife.CanAct||manualLevel.AuthenticatedCharacterId is null){manualLevel.RequestRefresh();status.Text="等待真实角色、生命状态与完整入场；未发送击杀任务请求。";return true;}
  CloseNpc();worldMap.Close();defaultKillOpenedOwner=KillTaskOwner;defaultKillView.Activate(selected.QuestId,selected.Source);if(!defaultKillView.IsOpen)defaultKillOpenedOwner=null;return true;
 }
}
