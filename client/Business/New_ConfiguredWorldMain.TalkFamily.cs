using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

public partial class NewConfiguredWorldMain
{
 private NewTalkFamilyClientView talkFamilyView=null!;
 private NewTalkFamilyBindingInput? talkFamilyBinding;
 private (int Generation,GameConnection Transport,long Epoch,int ReceiveGeneration)? talkFamilyAck;
 private bool HasTalkFamilyRosterAck=>talkFamilyAck is{} a&&a.Generation==generation&&ReferenceEquals(a.Transport,connection)&&connection.IsReceiveGeneration(a.ReceiveGeneration)&&position?.MapEpoch==a.Epoch;
 // Mount/display ready is not an entry ACK. Only this family's world inputs wait for the
 // current written final ACK plus complete authoritative health (server-side entry observed).
 private bool TalkFamilyWorldAdmitted=>!SourceTalkFamilyEnabled||ready&&HasTalkFamilyRosterAck&&position is{} p&&all31Scope is{} scope&&scope.ConnectionGeneration==generation&&scope.MapId==p.ClientMapId&&scope.MapEpoch==p.MapEpoch&&all31Client.HasPublished&&all31Client.Ready;
 private void ClearTalkFamilyEntry(){talkFamilyAck=null;talkFamilyView?.Invalidate(false);}
 private void CompleteTalkFamilyRosterAck(int own,GameConnection transport,long epoch,int receiveGeneration)
 {
  if(SourceTalkFamilyEnabled&&own==generation&&ReferenceEquals(transport,connection)&&transport.Connected&&transport.IsReceiveGeneration(receiveGeneration)&&position?.MapEpoch==epoch)
   talkFamilyAck=(own,transport,epoch,receiveGeneration);
 }
 private NewTalkFamilyClientContext? TalkFamilyContext
 {
  get
  {
   if(!SourceTalkFamilyEnabled||talkFamilyBinding is null||!connection.Connected||!combatJoined||guideServerGeneration<=0||position is not{} p||manualLevel.AuthenticatedCharacterId is not{} character)return null;
   bool admitted=TalkFamilyWorldAdmitted&&!travelSent&&p.ClientMapId==1;
   bool canInteract=admitted&&PlayerHealthAllowsAction&&commandRevision is null&&queuedMove is null&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&genericTalk?.IsOpen!=true&&killTaskView?.IsOpen!=true;
   var lease=connection.CaptureReceiveLease();
   return new(connection,lease.Generation,character,guideServerGeneration,p,canInteract&&lease.CanDrain);
  }
 }
 private void CreateTalkFamily(CanvasLayer canvas)
 {
  // Keep this modal above the existing Manual HUD (Z=900); ordinary UI remains unchanged.
  talkFamilyView=new(){ZIndex=1300};canvas.AddChild(talkFamilyView);
  talkFamilyView.Configure(request=>GuardBusinessSend(()=>SendTalkFamilyRequest(request)),()=>TalkFamilyContext,
   id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),message=>status.Text=message);
 }
 private async Task SendTalkFamilyRequest(NewTalkFamilyRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  var transport=connection;var lease=transport.CaptureReceiveLease();int own=generation,outcome=-1;
  await transport.SendPacketObservedAsync(new Jianxia2.Shared.Packet(NewConfiguredTalkFamily.Request,Jianxia2.Shared.WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||own!=generation||!ReferenceEquals(transport,connection)||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)
   throw new IOException("talk_family_write_not_confirmed_no_retry");
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendTalkFamilyRequest_failed:"+gracefulError.GetType().Name);throw;}
 }
 private void BindTalkFamily(NewTalkFamilyBindingInput? binding){ClearTalkFamilyEntry();talkFamilyBinding=binding;talkFamilyView.Bind(binding);}
 private void AdmitTalkFamilyJoin(NewConfiguredWorldJoinResult join)
 {
  if(!SourceTalkFamilyEnabled||talkFamilyBinding is null||join.GenericTalkMode!=NewConfiguredTalkFamily.Mode||join.GenericTalkBindingIdentity!=talkFamilyBinding.Identity||join.Position?.ClientMapId!=1)
   throw new InvalidDataException("talk_family_join_source_binding");
 }
 private void ValidateTalkFamilyRoster(NewConfiguredWorldRosterPage page)
 {
  if(!SourceTalkFamilyEnabled)return;
  if(position?.ClientMapId!=1||page.Portals.Length!=0||page.Page==0&&(page.PlayableMapIds.Length!=1||page.PlayableMapIds[0]!=1))throw new InvalidDataException("talk_family_roster_map1_no_travel");
 }
 private bool TryOpenTalkFamilyChoice(string key)
 {
  if(!SourceTalkFamilyEnabled||talkFamilyBinding is null||npcClient.Menu is not{} menu)return false;
  foreach(var definition in talkFamilyBinding.Definitions)
  {
   bool publisher=key==$"quest:{definition.QuestId}:publisher";
   if(!publisher&&key!=$"quest:{definition.QuestId}:verifier")continue;
   var source=publisher?definition.Publisher:definition.Verifier;
   var target=roster.SingleOrDefault(x=>x.Entity.EntityId==menu.EntityId&&x.Entity.IsNpc&&x.Alive);
   if(target is null||target.Entity.EntityId!=source.EntityId){status.Text="来源任务/NPC不匹配；没有发送任务请求。";return true;}
   // Source menu inspection grants no task capability. Require a separately authenticated,
   // current-scope same-root owner and real entry/health before asking the server to Inspect.
   if(manualLevel.AuthenticatedCharacterId is null||!HasTalkFamilyRosterAck||!all31Client.HasPublished||!all31Client.Ready)
   {manualLevel.RequestRefresh();status.Text="等待当前范围的真实角色/经验存档与完整入场，请稍后重新选择来源任务。";return true;}
   CloseNpc();worldMap.Close();talkFamilyView.Activate(definition.QuestId,target);return true;
  }
  return false;
 }
}
