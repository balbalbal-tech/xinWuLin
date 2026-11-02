using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewKillTaskClientView killTaskView=null!;
 private NewKillTaskClientOwnedInput? killTaskInput;
 private NewKillTaskAdmissionOwner? killTaskOpenedOwner;
 private bool SourceTalkFamilyEnabled=>options?.TalkFamilyEnabled==true||options?.KillTaskEnabled==true;
 private NewKillTaskAdmissionOwner? KillTaskOwner
 {get{if(position is not{} p)return null;var lease=connection.CaptureReceiveLease();return new(connection,generation,lease.Generation,p.ClientMapId,p.MapEpoch);}}
 private NewKillTaskClientContext? KillTaskContext
 {
  get
  {
   if(options?.KillTaskEnabled!=true||killTaskInput is null||!connection.Connected||!combatJoined||guideServerGeneration<=0||position is not{} p||manualLevel.AuthenticatedCharacterId is not{} character)return null;
   bool allowed=TalkFamilyWorldAdmitted&&!travelSent&&p.ClientMapId==1&&PlayerHealthAllowsAction&&commandRevision is null&&queuedMove is null&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&genericTalk?.IsOpen!=true&&talkFamilyView?.IsOpen!=true;
   var lease=connection.CaptureReceiveLease();return new(connection,lease.Generation,character,guideServerGeneration,p,allowed&&lease.CanDrain);
  }
 }
 private void CreateKillTask(CanvasLayer canvas)
 {killTaskView=new(){ZIndex=1300};canvas.AddChild(killTaskView);killTaskView.Configure(request=>GuardBusinessSend(()=>SendKillTaskRequest(request)),()=>KillTaskContext,id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),message=>status.Text=message,id=>killTaskInput?.Preview(id)??"");}
 private void BindKillTask(NewKillTaskBindingInput? input)
 {ClearKillTaskContact(false);killTaskInput=input is null?null:new(input);killTaskView.Bind(killTaskInput?.Kill);}
 private void ClearKillTaskContact(bool notify)
 {killTaskView?.Invalidate(notify);killTaskOpenedOwner=null;}
 private void AdmitKillTaskJoin(NewConfiguredWorldJoinResult join)
 {if(options?.KillTaskEnabled!=true||killTaskInput is null||join.GenericTalkMode!=NewConfiguredKillTask.Mode||join.GenericTalkBindingIdentity!=killTaskInput.Composite.Identity||join.Position?.ClientMapId!=1)throw new InvalidDataException("kill_task_join_source_binding");}
 private void ReceiveKillTaskOrOrdinary(NewKillTaskInboundLease captured,Packet packet)
 {
  if(packet.Opcode!=NewConfiguredKillTaskTransport.Reply){Receive(packet);return;}
  if(defaultGenericNegotiated){ReceiveDefaultKill(captured,packet);return;}
  if(options?.KillTaskEnabled!=true)throw new InvalidDataException("kill_task_not_negotiated");
  if(KillTaskOwner is not{} current||!killTaskView.IsOpen)return;
  var lease=connection.CaptureReceiveLease();
  if(NewKillTaskClientInbound.Deliver(captured,current,killTaskOpenedOwner,connection.Connected,lease.CanDrain&&connection.IsReceiveGeneration(captured.ReceiveGeneration),packet.Payload,reply=>{killTaskView.Receive(reply);return true;}))manualLevel.RequestRefresh();
 }
 private async Task SendKillTaskRequest(NewKillTaskRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  var transport=connection;var lease=transport.CaptureReceiveLease();int own=generation,outcome=-1;
  await transport.SendPacketObservedAsync(new Packet(NewConfiguredKillTaskTransport.Request,WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||own!=generation||!ReferenceEquals(transport,connection)||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)throw new IOException("kill_task_write_not_confirmed_no_retry");
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendKillTaskRequest_failed:"+gracefulError.GetType().Name);throw;}
 }
 private bool TryOpenKillTaskChoice(string key)
 {
  if(options?.KillTaskEnabled!=true||killTaskInput is null||npcClient.Menu is not{} menu||position is not{} p)return false;
  var target=roster.SingleOrDefault(x=>x.Entity.EntityId==menu.EntityId&&x.Entity.IsNpc&&x.Alive);
  if(target is null)return false;
  var selected=NewKillTaskClientAdmission.SelectSource(killTaskInput.Kill,key,target,p.ClientMapId);if(selected is null)return false;
  if(manualLevel.AuthenticatedCharacterId is null||!HasTalkFamilyRosterAck||!all31Client.HasPublished||!all31Client.Ready){manualLevel.RequestRefresh();status.Text="等待真实角色、同根经验和完整入场；未发送击杀任务请求。";return true;}
  CloseNpc();worldMap.Close();killTaskOpenedOwner=KillTaskOwner;killTaskView.Activate(selected.QuestId,selected.Source);if(!killTaskView.IsOpen)killTaskOpenedOwner=null;return true;
 }
}
