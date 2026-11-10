using System.Runtime.CompilerServices;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Explicit opt-in Guide1206 adapter around the source/scope/page/CAS validator.
// No Main/default registration: paired feature gate is disabled unless explicit.
// No authority, capability, reward or raw owner is created by the renderer.
internal sealed record NewGuide1206DialogueDisplay(object Owner,long Revision,uint QuestId,string Title,NewGuide1206Page Page,bool Waiting)
{
 internal string PlayerDisplayName{get;init;}="PlayerName";
 internal string NpcDisplayName{get;init;}="NpcName";
}
internal sealed class NewGuide1206ClientCoordinator:INewSourceTaskFormAdapter
{
 private sealed record Issued(long RequestId);
 private readonly Func<NewGuide1206ClientContext?> current;
 private readonly Func<uint,NewConfiguredEntityState?> actor;
 private readonly Action<NewGuide1206Request> send;
 private readonly NewGuide1206ClientState state;
 private readonly HashSet<long> definitive=[];
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> displayRequests=new();
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,object> definitelyNotSent=new();
 private NewGuide1206ClientContext? opened,boundOwner;
 private NewConfiguredEntityState? target;
 private object displayOwner=new();private long displayRevision;
 private NewGuide1206Page? retainedPage;
 private NewSourceTaskFormSnapshot? inspectOrigin,readRetry;
 internal event Action? Changed;
 internal event Action<NewSourceTaskTrackerSnapshot,NewConfiguredEntityState>? InspectionConfirmed;
 internal event Action<uint>? TrackerRetired,TrackerReadRetired;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 internal NewGuide1206DialogueDisplay? Dialogue{get;private set;}
 internal bool IsOpen=>state.IsOpen||readRetry is not null;
 internal bool OutcomeUnknown{get;private set;}
 internal string Notice{get;private set;}="";
 internal NewGuide1206ClientCoordinator(Func<NewGuide1206ClientContext?> context,Func<uint,NewConfiguredEntityState?> getActor,Action<NewGuide1206Request> sender,Func<long>? monotonicMilliseconds=null)
 {current=context;actor=getActor;send=sender;state=new(context,getActor,monotonicMilliseconds);}
 // Main calls only when loading a genuinely new connection's owned source closure.
 internal void Bind(NewGuide1206BindingInput? source,bool explicitlyEnabled=false,string? pairedIdentity=null)
 {
  var next=current();
  // A same-owner rebind is not evidence that an unresolved mutation failed.
  if(OutcomeUnknown&&(boundOwner is not{} previous||next is not{} now||(ReferenceEquals(previous.Transport,now.Transport)&&previous.TransportGeneration==now.TransportGeneration&&previous.CharacterId==now.CharacterId&&previous.ConnectionGeneration==now.ConnectionGeneration))){state.Retire();Current=null;Dialogue=null;Changed?.Invoke();return;}
  boundOwner=next;state.Bind(source,explicitlyEnabled,pairedIdentity);opened=null;target=null;displayOwner=new();definitive.Clear();displayRequests=new();definitelyNotSent=new();OutcomeUnknown=false;Notice="";Current=null;Dialogue=null;retainedPage=null;inspectOrigin=readRetry=null;Changed?.Invoke();}
 internal void Activate(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknown){Notice="任务操作结果未确认；请显式重连读取真实存档，不重复提交。";Changed?.Invoke();return;}
  if(!NewReviewedGuideTaskPolicy.IsGuide(questId))throw new InvalidDataException("reviewed_guide_only");
  Close(false);if(OutcomeUnknown){Changed?.Invoke();return;}var context=current();var request=state.Inspect(questId,selected);
  if(request is null){Notice="当前角色、地图入场或来源NPC尚未准入。";Changed?.Invoke();return;}
  boundOwner??=context;opened=context;target=selected;Notice="仅核验任务条件；尚未接取或发奖。";Refresh();Send(request);
 }
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&CurrentOwner();
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>displayRequests.TryGetValue(snapshot,out var issued)?definitive.Contains(issued.RequestId):definitelyNotSent.TryGetValue(snapshot,out _);
 private bool CurrentOwner()=>IsOpen&&ContactCurrent();
 private bool ContactCurrent()=>ContactCurrent(out _);
 private bool ContactCurrent(out NewGuide1206ClientContext? context)
 {
  context=null;
  if(OutcomeUnknown||opened is not{} before||target is not{} source||current() is not{} now||!now.CanInteract||
   !ReferenceEquals(now.Transport,before.Transport)||now.TransportGeneration!=before.TransportGeneration||now.CharacterId!=before.CharacterId||now.ConnectionGeneration!=before.ConnectionGeneration||now.Position!=before.Position)return false;
  bool valid=actor(source.Entity.EntityId) is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
  if(valid)context=now;return valid;
 }
 // Display-only projection after the existing contact and source/page validators.
 private NewGuide1206DialogueDisplay DescribeDialogue(NewGuide1206DisplayDefinition definition,NewGuide1206Page page,bool waiting)
 {
  var value=new NewGuide1206DialogueDisplay(displayOwner,++displayRevision,definition.QuestId,definition.Title,page,waiting);
  if(definition.QuestId is not(1206 or 1209)||!IsOpen||!ContactCurrent(out var context))return value;
  static string Safe(string? name,string fallback,int maximum)=>string.IsNullOrWhiteSpace(name)||name.Length>maximum||name.Any(char.IsControl)?fallback:name;
  return value with{PlayerDisplayName=Safe(context?.PlayerDisplayName,"PlayerName",64),NpcDisplayName=Safe(definition.Publisher.Name,"NpcName",256)};
 }
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!snapshot.CanExecute||state.Pending is not null||snapshot.Action!=action)return;
  if(action==NewSourceTaskFormAction.Inspect)
  {
   // A readonly retry is a new explicit server inspection, never an execution
   // inferred from the old phase or a replacement for an unresolved mutation.
   var selected=target;if(selected is null)return;inspectOrigin=snapshot;readRetry=null;
   var inspect=state.Inspect(snapshot.QuestId,selected);
   if(inspect is null){KnownNotSent(snapshot);Close(false);return;}
   definitelyNotSent.Remove(snapshot);displayRequests.Add(snapshot,new(inspect.RequestId));
   Notice="正在重新核验当前NPC；不自动接取、确认对白、提交或发奖。";Refresh();Send(inspect);return;
  }
  string expected=action switch{NewSourceTaskFormAction.Accept=>"Accept",NewSourceTaskFormAction.Submit=>"Submit",_=>""};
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
 internal bool IsDialogueCurrent(NewGuide1206DialogueDisplay display)=>ReferenceEquals(Dialogue,display)&&CurrentOwner();
 internal void Acknowledge(NewGuide1206DialogueDisplay display)
 {
  if(!IsDialogueCurrent(display)||display.Waiting||state.Pending is not null||!ReferenceEquals(state.Page,display.Page))return;
  var request=state.Acknowledge();if(request is null)return;retainedPage=display.Page;Refresh();Send(request);
 }
 internal void Receive(NewGuide1206Reply reply)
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
   if(!uncertain&&issued.Operation==NewGuide1206Operation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{Phase:"Active" or "Ready"} confirmed&&state.Definition is{} d&&CurrentOwner()&&target is{} npc)
    InspectionConfirmed?.Invoke(new(displayOwner,displayRevision,d.QuestId,confirmed.Phase,d.Title,FormattableString.Invariant($"点击仅回访NPC：{npc.Entity.Name}\n非地点导航，不自动接取或提交。\n上次核验 {confirmed.Phase}，条件进度 {confirmed.Progress}/1。任务地点：地图 {d.Target.MapId}，来源地点 {d.Target.LandmarkId}，源坐标 X={d.Target.X:R} / Z={d.Target.Z:R}。{(confirmed.Phase=="Active"?"请自行前往任务地点，到达仍由服务器核验。":$"上次核验已就绪；请到来源提交NPC：{d.Verifier.Name} 显式核验并提交。")}回访仅重新读取真实进度。")){DefinitionSourceSha256=d.SourceSha256},npc);
   if(!uncertain&&issued.Operation==NewGuide1206Operation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{} observed&&observed.Phase is not("Active" or "Ready"))TrackerRetired?.Invoke(observed.QuestId);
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
  if(pending is{Operation:NewGuide1206Operation.Inspect}){definitive.Add(pending.RequestId);TrackerReadRetired?.Invoke(pending.QuestId);}
  if(pending is not null&&Mutating(pending)){LockUnknown("已关闭任务窗口，之前操作结果仍未确认；请重连核对。");state.Retire();Refresh();return;}
  var cancel=notifyServer?state.Close():null;if(!notifyServer)state.Retire();retainedPage=null;Refresh();if(cancel is not null)Send(cancel);
 }
 // An unused capability has no uncertain write to settle. Preserve only an
 // explicit fresh read at the same still-live contact after its lease expires.
 // Never recycle its token/root, manufacture a receipt, or recover an issued page.
 private bool OfferExpiredActionRead(NewSourceTaskFormSnapshot snapshot)
 {
  if(state.IsOpen||state.OutcomeUnknownLocked||OutcomeUnknown||!ContactCurrent()||!ReferenceEquals(Current,snapshot)||
     snapshot.Waiting||snapshot.OutcomeUnknown||!snapshot.CanExecute||
     snapshot.Action is not(NewSourceTaskFormAction.Accept or NewSourceTaskFormAction.Submit)||
     displayRequests.TryGetValue(snapshot,out _))return false;
  KnownNotSent(snapshot);
  Notice="任务操作许可已过期，尚未发送操作；请重新核验当前NPC。";
  readRetry=snapshot with{DisplayRevision=++displayRevision,
   ConditionText=Notice+"\n上次资格与进度已过期；只有新回复才能提供新的操作许可。",
   KnownRewardText="重新核验仅发送读取；不接取、不确认对白、不提交、不发奖。",
   Action=NewSourceTaskFormAction.Inspect,CanExecute=true,Waiting=false,OutcomeUnknown=false};
  retainedPage=null;inspectOrigin=null;TrackerReadRetired?.Invoke(snapshot.QuestId);return true;
 }
 private void ReadTerminated(NewGuide1206Request request,string message)
 {
  // This proof is valid only for this exact readonly request. It cannot settle
  // any Execute/ACK display or erase OutcomeUnknown carried by the owner.
  if(request.Operation!=NewGuide1206Operation.Inspect)throw new InvalidOperationException("normal_reinspect_not_readonly");
  definitive.Add(request.RequestId);Notice=message;TrackerReadRetired?.Invoke(request.QuestId);
  if(!OutcomeUnknown&&ContactCurrent()&&inspectOrigin is{} source)
   readRetry=source with{DisplayRevision=++displayRevision,ConditionText=message+"\n上次读取已退休；当前任务资格和进度须由新回复确认。",KnownRewardText="重新核验仅发送读取；不接取、不确认对白、不提交、不发奖。",Action=NewSourceTaskFormAction.Inspect,CanExecute=true,Waiting=false,OutcomeUnknown=false};
  else readRetry=null;
 }
 private void LockUnknown(string message){OutcomeUnknown=true;Notice=message;}
 private static bool Mutating(NewGuide1206Request r)=>r.Operation is NewGuide1206Operation.Execute or NewGuide1206Operation.Acknowledge;
 private void Send(NewGuide1206Request request)
 {try{send(request);}catch{SendFailed(request.RequestId);throw;}}
 private void Refresh()
 {
  Current=null;Dialogue=null;
  if(readRetry is{} retry&&!OutcomeUnknown&&ContactCurrent()){Current=retry;Changed?.Invoke();return;}
  if(!state.IsOpen||state.Definition is not{} d||OutcomeUnknown){Changed?.Invoke();return;}
  if(state.Page is{} page)
  {retainedPage=page;Dialogue=DescribeDialogue(d,page,false);Changed?.Invoke();return;}
  if(state.Pending is{Operation:NewGuide1206Operation.Acknowledge}&&retainedPage is{} waitingPage)
  {Dialogue=DescribeDialogue(d,waitingPage,true);Changed?.Invoke();return;}
  var presentation=state.Presentation();if(!state.IsOpen){Changed?.Invoke();return;}
  bool waiting=state.Pending is{} pending&&Mutating(pending);
  NewSourceTaskFormAction? action=state.Capability?.Action switch{"Accept"=>NewSourceTaskFormAction.Accept,"Submit"=>NewSourceTaskFormAction.Submit,_=>null};
  string condition=FormattableString.Invariant($"来源NPC：{d.Publisher.Name} → {d.Verifier.Name}\n来源接取对白：{d.BeforePages.Length}页；资格仍由服务端核验。\n任务地点：地图 {d.Target.MapId}，来源地点 {d.Target.LandmarkId}，源坐标 X={d.Target.X:R} / Z={d.Target.Z:R}。\n{(state.Snapshot?.Phase switch {"Active"=>"请自行前往任务地点，到达仍由服务器核验。","Ready"=>$"上次核验已就绪；请到来源提交NPC：{d.Verifier.Name} 显式核验并提交。","Completed"=>"任务已由服务器确认完成；不会重复提交或发奖。",_=>"尚未确认接取；接取后需自行前往任务地点。"})}\n追踪行点击仅回访上次核验NPC，不是任务地点导航，不自动接取或提交。\n")+(state.Snapshot is{} s?$"服务端任务状态：{s.Phase}；当前条件进度 {s.Progress}/1":"正在读取真实角色与NPC的任务状态；尚未执行。");
  if(state.Pending is{Operation:NewGuide1206Operation.Execute,Action:"Submit"})
   condition="正在等待提交结果：任务完成和奖励入账尚未确认。\n下方经验为上次确认值；不会自动重试。\n\n"+condition;
  string reward=$"来源奖励经验：{d.Experience}（仅提交并获持久化回执才入账）"+(state.Snapshot is{} snap?$"\n同根任务累计已得：{snap.GenericExperience}；同根当前可用：{snap.RootExperience}":"");
  bool inspect=action is null&&state.Snapshot is not null&&state.Pending is null&&state.Page is null&&!OutcomeUnknown&&ContactCurrent();
  if(inspect){action=NewSourceTaskFormAction.Inspect;condition+="\n可显式重新核验当前NPC；本按钮仅发送读取，不自动执行任务。";}
  Current=new(displayOwner,++displayRevision,d.QuestId,d.Title,condition,reward,null,action,(inspect||presentation.CanExecute)&&!waiting&&!OutcomeUnknown,waiting,OutcomeUnknown);
  if(state.Pending is{Operation:NewGuide1206Operation.Inspect}&&inspectOrigin is null)inspectOrigin=Current;
  if(waiting&&state.Pending is{} request)displayRequests.Add(Current,new(request.RequestId));Changed?.Invoke();
 }
}
