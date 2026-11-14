using System.Runtime.CompilerServices;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Normal-profile adapter around the existing source/scope/page/CAS validator.
// No authority, capability, reward or raw owner is created by the renderer.
internal sealed record NewDefaultGenericDialogueDisplay(object Owner,long Revision,uint QuestId,string Title,NewTalkFamilyPage Page,bool Waiting)
{
 internal string PlayerDisplayName{get;init;}="PlayerName";
}
internal sealed class NewDefaultGenericClientCoordinator:INewSourceTaskFormAdapter,INewSourceTaskContinuationDisplay
{
 private sealed record Issued(long RequestId);
 private readonly Func<NewTalkFamilyClientContext?> current;
 private readonly Func<uint,NewConfiguredEntityState?> actor;
 private readonly Action<NewTalkFamilyRequest> send;
 private readonly NewTalkFamilyClientState state;
 private readonly HashSet<long> definitive=[];
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> displayRequests=new();
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,object> definitelyNotSent=new();
 private NewTalkFamilyClientContext? opened;
 private NewConfiguredEntityState? target;
 private object displayOwner=new();private long displayRevision;
 private NewTalkFamilyPage? retainedPage;
 private NewSourceTaskFormSnapshot? inspectOrigin,readRetry;
 private Func<uint,NewConfiguredEntityState,bool>? continuationAllowed;
 private Action<uint,NewConfiguredEntityState>? continuationOpen;
 private NewSourceTaskFormSnapshot? continuationSnapshot;
 internal void ConfigureContinuation(Func<uint,NewConfiguredEntityState,bool> allowed,Action<uint,NewConfiguredEntityState> open)
 {continuationAllowed=allowed;continuationOpen=open;}
 public bool IsContinuation(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(snapshot,continuationSnapshot);
 private bool ContinuationCurrent(NewSourceTaskFormSnapshot snapshot)=>IsCurrent(snapshot)&&IsContinuation(snapshot)&&
  state.Snapshot is{Phase:"Completed"} completed&&completed.QuestId==snapshot.QuestId&&state.Pending is null&&state.Page is null&&
  target is{} npc&&continuationOpen is not null&&continuationAllowed?.Invoke(snapshot.QuestId,npc)==true;
 private IReadOnlyDictionary<uint,string> sourcePreludes=new Dictionary<uint,string>();
 internal event Action? Changed;
 internal event Action<NewSourceTaskTrackerSnapshot,NewConfiguredEntityState>? InspectionConfirmed;
 internal event Action<uint>? TrackerRetired,TrackerReadRetired;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 internal NewDefaultGenericDialogueDisplay? Dialogue{get;private set;}
 internal bool IsOpen=>state.IsOpen||readRetry is not null;
 internal bool OutcomeUnknown{get;private set;}
 internal string Notice{get;private set;}="";
 internal NewDefaultGenericClientCoordinator(Func<NewTalkFamilyClientContext?> context,Func<uint,NewConfiguredEntityState?> getActor,Action<NewTalkFamilyRequest> sender,Func<long>? monotonicMilliseconds=null)
 {current=context;actor=getActor;send=sender;state=new(context,getActor,monotonicMilliseconds);}
 // Main calls only when loading a genuinely new connection's owned source closure.
 internal void Bind(NewTalkFamilyBindingInput? source)
 {var previews=SourcePreludes(source);state.Bind(source);sourcePreludes=previews;opened=null;target=null;displayOwner=new();definitive.Clear();displayRequests=new();definitelyNotSent=new();OutcomeUnknown=false;Notice="";Current=null;Dialogue=null;retainedPage=null;inspectOrigin=readRetry=null;Changed?.Invoke();}
 // Optional readonly acceptance text, distinct from the condition pages/ACKs.
 // The owned NPC catalog has already checked text hashes and source identities.
 // Only complete normal four-page source groups for this supported pair are shown.
 private static IReadOnlyDictionary<uint,string> SourcePreludes(NewTalkFamilyBindingInput? source)
 {
  var result=new Dictionary<uint,string>();if(source is null)return result;
  using var npc=System.Text.Json.JsonDocument.Parse(source.NpcJson);
  using var packet=System.Text.Json.JsonDocument.Parse(source.SourcePacketJson);
  foreach(var definition in source.Definitions.Where(d=>d.QuestId is 1204 or 1207))
  {
   var row=npc.RootElement.GetProperty("npcs").EnumerateArray().Single(n=>n.GetProperty("entityId").GetUInt32()==definition.Publisher.EntityId);
   var choice=row.GetProperty("choices").EnumerateArray().Single(c=>c.GetProperty("key").GetString()==$"quest:{definition.QuestId}:publisher");
   uint group=choice.GetProperty("sourceFields").GetProperty("questBeforeDialogues")[0].GetUInt32();
   var original=packet.RootElement.GetProperty("entries").EnumerateArray().Single(e=>e.GetProperty("questId").GetUInt32()==definition.QuestId);
   var packetGroup=original.GetProperty("beforeDialogueGroup");
   if(group==0||packetGroup.ValueKind!=System.Text.Json.JsonValueKind.Number||!packetGroup.TryGetUInt32(out uint packetGroupId)||packetGroupId!=group)continue;
   var groups=choice.GetProperty("dialogueGroups").EnumerateArray().Where(g=>g.GetProperty("timing").GetString()=="before"&&g.GetProperty("phase").GetString()=="Accept"&&g.GetProperty("index").GetInt32()==0&&g.GetProperty("groupId").GetUInt32()==group&&g.GetProperty("status").GetString()=="PRESENT").ToArray();
   if(groups.Length!=1)continue;var lines=groups[0].GetProperty("lines").EnumerateArray().ToArray();
   if(lines.Length!=4||lines.Where((line,i)=>line.GetProperty("dialogueId").GetUInt32()!=group+(uint)i||line.GetProperty("type").GetInt32()!=0||line.GetProperty("who").GetInt32()!=0||line.GetProperty("keep").GetInt32()!=0||line.GetProperty("param").GetInt32()!=0||line.GetProperty("text").ValueKind!=System.Text.Json.JsonValueKind.String).Any())continue;
   string text="来源接取前言（仅预览，不推进任务）\n"+string.Join("\n\n",lines.Select((line,i)=>$"{i+1}/{lines.Length}  {line.GetProperty("text").GetString()}"));
   // Missing/oversized optional source never becomes invented or truncated text.
   if(text.Length<=6000)result.Add(definition.QuestId,text);
  }
  return result;
 }
 internal void Activate(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknown){Notice="任务操作结果未确认；请显式重连读取真实存档，不重复提交。";Changed?.Invoke();return;}
  if(questId is 1201 or 1202 or 1203)throw new InvalidDataException("normal_generic_reserved_typed_authority");
  Close(false);if(OutcomeUnknown){Changed?.Invoke();return;}var context=current();var request=state.Inspect(questId,selected);
  if(request is null){Notice="当前角色、地图入场或来源NPC尚未准入。";Changed?.Invoke();return;}
  opened=context;target=selected;Notice="仅核验任务条件；尚未接取或发奖。";Refresh();Send(request);
 }
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&CurrentOwner();
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>displayRequests.TryGetValue(snapshot,out var issued)?definitive.Contains(issued.RequestId):definitelyNotSent.TryGetValue(snapshot,out _);
 private bool CurrentOwner()=>IsOpen&&ContactCurrent();
 private bool ContactCurrent()=>ContactCurrent(out _);
 private bool ContactCurrent(out NewTalkFamilyClientContext? context)
 {
  context=null;
  if(OutcomeUnknown||opened is not{} before||target is not{} source||current() is not{} now||!now.CanInteract||
   !ReferenceEquals(now.Transport,before.Transport)||now.TransportGeneration!=before.TransportGeneration||now.CharacterId!=before.CharacterId||now.ConnectionGeneration!=before.ConnectionGeneration||now.Position!=before.Position)return false;
  bool valid=actor(source.Entity.EntityId) is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
  if(valid)context=now;return valid;
 }
 private string DialoguePlayerName(uint quest)
 {
  if(quest is not(1204 or 1207)||!IsOpen||!ContactCurrent(out var context)||context?.PlayerDisplayName is not{} name||string.IsNullOrWhiteSpace(name)||name.Length>64||name.Any(char.IsControl))return "PlayerName";
  return name;
 }
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!snapshot.CanExecute||state.Pending is not null||snapshot.Action!=action)return;
  if(action==NewSourceTaskFormAction.Inspect)
  {
   if(IsContinuation(snapshot))
   {
    // Exact current completed page only. No old capability or task mutation.
    // Recheck before handing the explicit click to Main's readonly NPC router.
    if(!ContinuationCurrent(snapshot)||target is not{} npc)return;
    KnownNotSent(snapshot);continuationOpen!(snapshot.QuestId,npc);return;
   }

   // A readonly retry is a new explicit server inspection, never an execution
   // inferred from the old phase or a replacement for an unresolved mutation.
   var selected=target;if(selected is null)return;inspectOrigin=snapshot;readRetry=null;
   var inspect=state.Inspect(snapshot.QuestId,selected);
   if(inspect is null){KnownNotSent(snapshot);Close(false);return;}
   definitelyNotSent.Remove(snapshot);displayRequests.Add(snapshot,new(inspect.RequestId));
   Notice="正在重新核验当前NPC；不自动接取、确认对白、提交或发奖。";Refresh();Send(inspect);return;
  }
  string expected=action switch{NewSourceTaskFormAction.Accept=>"Accept",NewSourceTaskFormAction.Submit=>"Submit",NewSourceTaskFormAction.BeginTalk=>"Talk",_=>""};
  if(state.Capability?.Action!=expected)return;
  var request=state.Execute();if(request is null){KnownNotSent(snapshot);if(!OfferExpiredActionRead(snapshot))Close(false);else Refresh();return;}
  definitelyNotSent.Remove(snapshot);displayRequests.Add(snapshot,new(request.RequestId));Refresh();Send(request);
 }
 private void KnownNotSent(NewSourceTaskFormSnapshot snapshot)
 {
  // This exact adapter never created/sent a request for this presentation.
  // Do not overwrite any earlier issued request's uncertain outcome.
  if(ReferenceEquals(Current,snapshot)&&ReferenceEquals(snapshot.DisplayOwner,displayOwner)&&!displayRequests.TryGetValue(snapshot,out _))definitelyNotSent.GetValue(snapshot,_=>new());
 }
 public void Dismiss(NewSourceTaskFormSnapshot snapshot){if(IsCurrent(snapshot))Close();}
 internal bool IsDialogueCurrent(NewDefaultGenericDialogueDisplay display)=>ReferenceEquals(Dialogue,display)&&CurrentOwner();
 internal void Acknowledge(NewDefaultGenericDialogueDisplay display)
 {
  if(!IsDialogueCurrent(display)||display.Waiting||state.Pending is not null||!ReferenceEquals(state.Page,display.Page))return;
  var request=state.Acknowledge();if(request is null)return;retainedPage=display.Page;Refresh();Send(request);
 }
 internal void Receive(NewTalkFamilyReply reply)
 {
  if(state.Pending is not{} issued||issued.RequestId!=reply.RequestId)return;
  bool mutation=Mutating(issued);
  try
  {
   if(!state.Receive(reply)){if(mutation)LockUnknown("任务回复已过期，操作结果未确认；请重连核对。 ");else ReadTerminated(issued,"读取回复已过期；可显式重新核验当前NPC。");Refresh();return;}
   bool uncertain=reply.Status=="Rejected"&&(reply.Code.Contains("unknown",StringComparison.OrdinalIgnoreCase)||reply.Code.Contains("locked",StringComparison.OrdinalIgnoreCase));
   if(uncertain)LockUnknown("任务操作结果未确认；不能自动重试，请显式重连核对。");
   else
   {
    // Source/scope/operation/root CAS/receipt/page validation above succeeded.
    definitive.Add(issued.RequestId);
    Notice=reply.Status=="Rejected"?"任务条件未获准："+reply.Code:reply.Status=="Committed"?"服务端已确认持久化；下一操作仍需主动核验当前NPC。":"来源任务已由服务端核验；按钮仍仅代表当前能力。";
   }
   if(!mutation&&!uncertain&&!state.IsOpen)ReadTerminated(issued,"任务读取未获准："+reply.Code+"；可显式重新核验，不执行任务。");
   else {readRetry=null;inspectOrigin=null;}
   retainedPage=reply.Page;Refresh();
   // Export only after the actual typed reducer admitted the exact Inspect. Never
   // treat HP/death, rendering, an unsolicited packet or a mutation as a fresh read.
   if(!uncertain&&issued.Operation==NewTalkFamilyOperation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{Phase:"Active" or "Ready"} confirmed&&state.Definition is{} d&&CurrentOwner()&&target is{} npc)
    InspectionConfirmed?.Invoke(new(displayOwner,displayRevision,d.QuestId,confirmed.Phase,d.Title,$"来源对话：{d.Verifier.Name}；已确认状态 {confirmed.Phase}，条件进度 {confirmed.Progress}。"),npc);
   if(!uncertain&&issued.Operation==NewTalkFamilyOperation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{} observed&&observed.Phase is not("Active" or "Ready"))TrackerRetired?.Invoke(observed.QuestId);
   if(!uncertain&&reply.Status=="Committed"&&state.Snapshot is{Phase:"Completed"} completed)TrackerRetired?.Invoke(completed.QuestId);
  }
  catch{if(mutation)LockUnknown("任务回复校验失败，操作结果未知。");Current=null;Dialogue=null;readRetry=inspectOrigin=null;throw;}
 }
 internal void SendFailed(long requestId)
 {
  if(state.Pending is not{} issued||issued.RequestId!=requestId)return;
  if(Mutating(issued))LockUnknown("任务发送结果未确认；请显式重连核对，不自动重试。");
  state.SendFailed(requestId);if(!Mutating(issued))ReadTerminated(issued,"任务读取发送失败；可显式重新核验当前NPC。");Refresh();
 }
 internal void Tick()
 {
  if(readRetry is not null){if(!ContactCurrent()){readRetry=null;Refresh();}return;}
  if(!state.IsOpen)return;var before=state.Pending;var unusedAction=before is null&&state.Capability is not null?Current:null;state.Tick();
  if(state.IsOpen&&CurrentOwner())return;
  if(unusedAction is not null&&OfferExpiredActionRead(unusedAction)){Refresh();return;}
  if(before is not null&&Mutating(before))LockUnknown("角色/地图范围变化或任务超时，执行结果未确认；请重连核对。");
  state.Retire();if(before is not null&&!Mutating(before))ReadTerminated(before,"读取范围变化或超时；当前NPC仍有效时可显式重新核验。");Refresh();
 }
 internal void Close(bool notifyServer=true)
 {
  var pending=state.Pending;readRetry=null;inspectOrigin=null;
  if(pending is{Operation:NewTalkFamilyOperation.Inspect}){definitive.Add(pending.RequestId);TrackerReadRetired?.Invoke(pending.QuestId);}
  if(pending is not null&&Mutating(pending)){LockUnknown("已关闭任务窗口，之前操作结果仍未确认；请重连核对。");state.Retire();Refresh();return;}
  var cancel=notifyServer?state.Close():null;if(!notifyServer)state.Retire();retainedPage=null;Refresh();if(cancel is not null)Send(cancel);
 }
 // An unused capability has no uncertain write to settle. Preserve only an
 // explicit fresh read at the same still-live contact after its lease expires.
 // Never recycle its token/root, manufacture a receipt, or recover an issued page.
 private bool OfferExpiredActionRead(NewSourceTaskFormSnapshot snapshot)
 {
  if(state.IsOpen||OutcomeUnknown||!ContactCurrent()||!ReferenceEquals(Current,snapshot)||
     snapshot.Waiting||snapshot.OutcomeUnknown||!snapshot.CanExecute||
     snapshot.Action is not(NewSourceTaskFormAction.Accept or NewSourceTaskFormAction.Submit or NewSourceTaskFormAction.BeginTalk)||
     displayRequests.TryGetValue(snapshot,out _))return false;
  KnownNotSent(snapshot);
  Notice="任务操作许可已过期，尚未发送操作；请重新核验当前NPC。";
  readRetry=snapshot with{DisplayRevision=++displayRevision,
   ConditionText=Notice+"\n上次资格与进度已过期；只有新回复才能提供新的操作许可。",
   KnownRewardText="重新核验仅发送读取；不接取、不确认对白、不提交、不发奖。",
   Action=NewSourceTaskFormAction.Inspect,CanExecute=true,Waiting=false,OutcomeUnknown=false};
  retainedPage=null;inspectOrigin=null;TrackerReadRetired?.Invoke(snapshot.QuestId);return true;
 }
 private void ReadTerminated(NewTalkFamilyRequest request,string message)
 {
  // This proof is valid only for this exact readonly request. It cannot settle
  // any Execute/ACK display or erase OutcomeUnknown carried by the owner.
  if(request.Operation!=NewTalkFamilyOperation.Inspect)throw new InvalidOperationException("normal_reinspect_not_readonly");
  definitive.Add(request.RequestId);Notice=message;TrackerReadRetired?.Invoke(request.QuestId);
  if(!OutcomeUnknown&&ContactCurrent()&&inspectOrigin is{} source)
   readRetry=source with{DisplayRevision=++displayRevision,ConditionText=message+"\n上次读取已退休；当前任务资格和进度须由新回复确认。",KnownRewardText="重新核验仅发送读取；不接取、不确认对白、不提交、不发奖。",Action=NewSourceTaskFormAction.Inspect,CanExecute=true,Waiting=false,OutcomeUnknown=false};
  else readRetry=null;
 }
 private void LockUnknown(string message){OutcomeUnknown=true;Notice=message;}
 private static bool Mutating(NewTalkFamilyRequest r)=>r.Operation is NewTalkFamilyOperation.Execute or NewTalkFamilyOperation.Acknowledge;
 private void Send(NewTalkFamilyRequest request)
 {try{send(request);}catch{SendFailed(request.RequestId);throw;}}
 private static string SourceConditionComparison(NewTalkFamilyDisplayDefinition definition,NewTalkFamilySnapshot? confirmed)
 {
  string maximum=definition.MaximumLevel==0?"0（NEW规则不设上限）":definition.MaximumLevel.ToString(System.Globalization.CultureInfo.InvariantCulture);
  string source=FormattableString.Invariant($"已绑定来源条件（任务 {definition.QuestId}）：\n等级下限原值：{definition.MinimumLevel}；等级上限原值：{maximum}。\n职业原始位掩码：{definition.CareerMask}（不解释为原版职业脚本）。");
  string observed=confirmed is not null
   ?FormattableString.Invariant($"上次服务端确认角色：等级 {confirmed.Level}；职业编号 {confirmed.Career}。不是实时角色状态。")
   :"尚无本次核验确认的角色等级/职业；正在读取，不使用旧窗口的角色值。";
  return source+"\n"+observed+"\n仅作来源与已确认记录对照，不判断现在是否能接取、确认对白或提交；仍需当前服务端能力。";
 }
 private void Refresh()
 {
  Current=null;Dialogue=null;continuationSnapshot=null;
  if(readRetry is{} retry&&!OutcomeUnknown&&ContactCurrent()){Current=retry;Changed?.Invoke();return;}
  if(!state.IsOpen||state.Definition is not{} d||OutcomeUnknown){Changed?.Invoke();return;}
  if(state.Page is{} page)
  {retainedPage=page;Dialogue=new(displayOwner,++displayRevision,d.QuestId,d.Title,page,false){PlayerDisplayName=DialoguePlayerName(d.QuestId)};Changed?.Invoke();return;}
  if(state.Pending is{Operation:NewTalkFamilyOperation.Acknowledge}&&retainedPage is{} waitingPage)
  {Dialogue=new(displayOwner,++displayRevision,d.QuestId,d.Title,waitingPage,true){PlayerDisplayName=DialoguePlayerName(d.QuestId)};Changed?.Invoke();return;}
  var presentation=state.Presentation();if(!state.IsOpen){Changed?.Invoke();return;}
  bool waiting=state.Pending is{} pending&&Mutating(pending);
  NewSourceTaskFormAction? action=state.Capability?.Action switch{"Accept"=>NewSourceTaskFormAction.Accept,"Submit"=>NewSourceTaskFormAction.Submit,"Talk"=>NewSourceTaskFormAction.BeginTalk,_=>null};
  string condition=$"来源NPC：{d.Publisher.Name} → {d.Verifier.Name}\n来源条件对白：{d.Pages.Length}页；资格仍由服务端核验。\n"+(state.Snapshot is{} s?$"服务端任务状态：{s.Phase}；当前条件进度 {s.Progress}/1":"正在读取真实角色与NPC的任务状态；尚未执行。");
  condition+="\n\n"+SourceConditionComparison(d,state.Snapshot);
  if(state.Pending is{Operation:NewTalkFamilyOperation.Execute,Action:"Submit"})
   condition="正在等待提交结果：任务完成和奖励入账尚未确认。\n下方经验为上次确认值；不会自动重试。\n\n"+condition;
  if(sourcePreludes.TryGetValue(d.QuestId,out string? prelude))condition+="\n\n"+prelude;
  string reward=$"来源奖励经验：{d.SourceExperience}（仅提交并获持久化回执才入账）"+(state.Snapshot is{} snap?$"\n同根任务累计已得：{snap.GenericExperience}；同根当前可用：{snap.RootExperience}":"");
  bool inspect=action is null&&state.Snapshot is not null&&state.Pending is null&&state.Page is null&&!OutcomeUnknown&&ContactCurrent();
  if(inspect){action=NewSourceTaskFormAction.Inspect;condition+="\n可显式重新核验当前NPC；本按钮仅发送读取，不自动执行任务。";}
  Current=new(displayOwner,++displayRevision,d.QuestId,d.Title,condition,reward,null,action,(inspect||presentation.CanExecute)&&!waiting&&!OutcomeUnknown,waiting,OutcomeUnknown);
  if(inspect&&state.Snapshot is{Phase:"Completed"}&&target is{} nextNpc&&continuationOpen is not null&&continuationAllowed?.Invoke(d.QuestId,nextNpc)==true)
  {
   Current=Current with{ConditionText=condition+"\n可查看此NPC的后续任务菜单；需再次核验并手动接取，不会自动接取。"};
   continuationSnapshot=Current;
  }
  if(state.Pending is{Operation:NewTalkFamilyOperation.Inspect}&&inspectOrigin is null)inspectOrigin=Current;
  if(waiting&&state.Pending is{} request)displayRequests.Add(Current,new(request.RequestId));Changed?.Invoke();
 }
}
