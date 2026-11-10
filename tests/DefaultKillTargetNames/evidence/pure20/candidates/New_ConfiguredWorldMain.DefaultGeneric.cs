using Godot;
using Jianxia2.Client.Networking;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public partial class NewConfiguredWorldMain
{
 private NewDefaultGenericClientView defaultGenericView=null!;
 private NewTalkFamilyBindingInput? defaultGenericBinding;
 private bool defaultGenericNegotiated;
 private IReadOnlySet<uint>? DefaultGenericInspectionIds=>defaultGenericNegotiated&&defaultGenericBinding is{} binding
  ?binding.Definitions.Where(d=>d.QuestId is not(1201 or 1202 or 1203)).Select(d=>d.QuestId).Concat(defaultComposite?.Kill.Definitions.Select(d=>d.QuestId)??Enumerable.Empty<uint>()).Concat(defaultGuide1206Binding?.GuideDefinitions.Select(d=>d.QuestId)??Enumerable.Empty<uint>()).ToHashSet():null;
 private NewTalkFamilyClientContext? DefaultGenericContext
 {
  get
  {
   if(!defaultGenericNegotiated||defaultGenericBinding is null||!connection.Connected||!combatJoined||guideServerGeneration<=0||position is not{} p||
    !OrdinaryLifeWorldCurrent||ordinaryLife.State is not{} life||manualLevel.AuthenticatedCharacterId is not{} character||character!=life.Scope.CharacterId||life.Scope.ConnectionGeneration!=guideServerGeneration)return null;
   var lease=connection.CaptureReceiveLease();
   bool allowed=!DefaultGenericMutationUnknown&&lease.CanDrain&&ready&&mountedEpoch==p.MapEpoch&&!travelSent&&ordinaryLife.CanAct&&all31Client.HasPublished&&all31Client.Ready&&
    all31Scope?.ConnectionGeneration==generation&&all31Scope.MapId==p.ClientMapId&&all31Scope.MapEpoch==p.MapEpoch&&commandRevision is null&&queuedMove is null&&
    !RecordedQuestJournalOpen&&!TrainingEquipmentOpen&&!CharacterOpen&&!worldMap.IsOpen&&!npcView.IsOpen&&npcClient.Pending is null&&!questClient.IsOpen&&!quest1202.IsOpen&&!guide1203.IsOpen&&!manualLevel.IsOpen&&
    genericTalk?.IsOpen!=true&&talkFamilyView?.IsOpen!=true&&killTaskView?.IsOpen!=true;
   return new(connection,lease.Generation,character,guideServerGeneration,p,allowed)
   {PlayerDisplayName=CurrentLobbyCharacter is{} named&&named.CharacterId==character?named.Name:null};
  }
 }
 private void CreateDefaultGeneric(CanvasLayer canvas)
 {
  defaultGenericView=new();canvas.AddChild(defaultGenericView);
  defaultGenericView.Configure(request=>GuardBusinessSend(()=>SendDefaultGeneric(request)),()=>DefaultGenericContext,id=>roster.SingleOrDefault(x=>x.Entity.EntityId==id&&x.Entity.IsNpc),message=>status.Text=message);CreateDefaultKill(canvas);CreateDefaultGuide1206(canvas);CreateTaskTracker(canvas);
  defaultGenericView.ConfigureContinuation(DefaultTaskContinuationCurrent,OpenDefaultTaskContinuation);
 }
 private void BindDefaultGeneric(NewKillTaskBindingInput? input,NewGuide1206BindingInput? guideInput)
 {if(guideInput is not null&&guideInput.FourTaskPresentation.Identity!=input?.Identity)throw new InvalidDataException("default_guide1206_projection_identity");BindDefaultGuide1206(guideInput);RetireTaskTracker();defaultGenericNegotiated=false;defaultComposite=input is null?null:new(input);defaultGenericBinding=defaultComposite?.Talk;defaultGenericView.Bind(defaultGenericBinding);defaultKillOpenedOwner=null;defaultKillView.Bind(defaultComposite?.Kill,input is null?null:NewKillTaskTargetNames.From(populationInfo?.Configuration.Entities));}
 private void AdmitDefaultGenericJoin(NewConfiguredWorldJoinResult join)
 {
  string expected=DefaultGenericOwnedIdentity??"";
  if((join.DefaultGenericBindingIdentity??"")!=expected||expected.Length>0&&(join.GenericTalkMode is not null||join.GenericTalkBindingIdentity is not null||options?.FieldAiEnabled==true||options?.PlayerHealthEnabled==true))throw new InvalidDataException("normal_generic_join_binding");
  defaultGenericNegotiated=expected.Length>0;
 }
 private async Task SendDefaultGeneric(NewTalkFamilyRequest request)
 {
  using var gracefulCallback=TrackGracefulBusinessCallback();
  try
  {
  RequireGracefulBusinessOpen();
  if(!defaultGenericNegotiated||defaultGenericBinding is null||request.BindingIdentity!=defaultGenericBinding.Identity)throw new InvalidOperationException("normal_generic_not_negotiated");
  var transport=connection;var lease=transport.CaptureReceiveLease();int own=generation,outcome=-1;
  await transport.SendPacketObservedAsync(new Jianxia2.Shared.Packet(NewConfiguredTalkFamily.Request,Jianxia2.Shared.WireJson.Encode(request)),CancellationToken.None,value=>Interlocked.Exchange(ref outcome,(int)value));
  if(Volatile.Read(ref outcome)!=(int)GameConnection.BinaryWriteOutcome.SocketWriteCompleted||own!=generation||!ReferenceEquals(transport,connection)||!transport.IsReceiveGeneration(lease.Generation)||!transport.Connected)
   throw new IOException("normal_generic_write_outcome_not_confirmed");
   }
  catch(Exception gracefulError)
  {if(gracefulExitStarted)RecordGracefulApplicationFault("callback_SendDefaultGeneric_failed:"+gracefulError.GetType().Name);throw;}
 }
 private bool TryOpenDefaultGenericChoice(string key)
 {
  if(!defaultGenericNegotiated||defaultGenericBinding is null||npcClient.Menu is not{} menu)return false;
  if(TryOpenDefaultGuide1206Choice(key,menu)||TryOpenDefaultKillChoice(key,menu))return true;
  foreach(var definition in defaultGenericBinding.Definitions)
  {
   if(definition.QuestId is 1201 or 1202 or 1203)continue; // Existing typed authorities/rewards remain unique.
   bool publisher=key==$"quest:{definition.QuestId}:publisher";if(!publisher&&key!=$"quest:{definition.QuestId}:verifier")continue;
   if(BlockDefaultGenericUnknown())return true;
   var source=publisher?definition.Publisher:definition.Verifier;
   var target=roster.SingleOrDefault(x=>x.Entity.EntityId==menu.EntityId&&x.Alive&&x.Entity.IsNpc);
   if(target is null||target.Entity.EntityId!=source.EntityId){status.Text="来源任务/NPC不匹配；未发送任务请求。";return true;}
   if(!OrdinaryLifeWorldCurrent||!ordinaryLife.CanAct||manualLevel.AuthenticatedCharacterId is null)
   {manualLevel.RequestRefresh();status.Text="等待真实角色存档、生命状态与完整入场确认；请稍后重新核验NPC。";return true;}
   CloseNpc();worldMap.Close();defaultGenericView.Activate(definition.QuestId,target);return true;
  }
  return false;
 }
}
