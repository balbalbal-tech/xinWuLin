using System.Runtime.CompilerServices;
using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Normal-profile adapter around the existing source/scope/page/CAS validator.
// No authority, capability, reward or raw owner is created by the renderer.
internal sealed class NewDefaultKillClientCoordinator:INewSourceTaskFormAdapter,INewSourceTaskContinuationDisplay
{
 private sealed record Issued(long RequestId);
 private readonly Func<NewKillTaskClientContext?> current;
 private readonly Func<uint,NewConfiguredEntityState?> actor;
 private readonly Action<NewKillTaskRequest> send;
 private readonly NewKillTaskClientState state;
 private readonly HashSet<long> definitive=[];
 private NewKillTaskTargetNames? targetNames;
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,Issued> displayRequests=new();
 private ConditionalWeakTable<NewSourceTaskFormSnapshot,object> definitelyNotSent=new();
 private NewKillTaskClientContext? opened;
 private NewConfiguredEntityState? target;
 private object displayOwner=new();private long displayRevision;
 private NewSourceTaskFormSnapshot? inspectOrigin,readRetry;
 private Func<uint,NewConfiguredEntityState,bool>? continuationAllowed;
 private Action<uint,NewConfiguredEntityState>? continuationOpen;
 private NewSourceTaskFormSnapshot? continuationSnapshot;
 internal void ConfigureContinuation(Func<uint,NewConfiguredEntityState,bool> allowed,Action<uint,NewConfiguredEntityState> open)
 {continuationAllowed=allowed;continuationOpen=open;}
 public bool IsContinuation(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(snapshot,continuationSnapshot);
 private bool ContinuationCurrent(NewSourceTaskFormSnapshot snapshot)=>IsCurrent(snapshot)&&IsContinuation(snapshot)&&
  state.Snapshot is{Phase:"Completed"} completed&&completed.QuestId==snapshot.QuestId&&state.Pending is null&&
  target is{} npc&&continuationOpen is not null&&continuationAllowed?.Invoke(snapshot.QuestId,npc)==true;
 internal event Action? Changed;
 internal event Action<NewSourceTaskTrackerSnapshot,NewConfiguredEntityState>? InspectionConfirmed;
 internal event Action<uint>? TrackerRetired,TrackerReadRetired;
 public NewSourceTaskFormSnapshot? Current{get;private set;}
 internal bool IsOpen=>state.IsOpen||readRetry is not null;
 internal bool OutcomeUnknown{get;private set;}
 internal string Notice{get;private set;}="";
 internal NewDefaultKillClientCoordinator(Func<NewKillTaskClientContext?> context,Func<uint,NewConfiguredEntityState?> getActor,Action<NewKillTaskRequest> sender,Func<long>? monotonicMilliseconds=null)
 {current=context;actor=getActor;send=sender;state=new(context,getActor,monotonicMilliseconds);}
 // Main calls only when loading a genuinely new connection's owned source closure.
 internal void Bind(NewKillTaskClientBinding? source,NewKillTaskTargetNames? names=null)
 {state.Bind(source);targetNames=source is null?null:names;opened=null;target=null;displayOwner=new();definitive.Clear();displayRequests=new();definitelyNotSent=new();OutcomeUnknown=false;Notice="";Current=null;inspectOrigin=readRetry=null;Changed?.Invoke();}
 internal void Activate(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknown){Notice="任务操作结果未确认；请显式重连读取真实存档，不重复提交。";Changed?.Invoke();return;}
  if(questId is 1201 or 1202 or 1203)throw new InvalidDataException("normal_kill_reserved_typed_authority");
  Close(false);if(OutcomeUnknown){Changed?.Invoke();return;}var context=current();var request=state.Inspect(questId,selected);
  if(request is null){Notice="当前角色、地图入场或来源NPC尚未准入。";Changed?.Invoke();return;}
  opened=context;target=selected;Notice="仅核验任务条件；尚未接取或发奖。";Refresh();Send(request);
 }
 public bool IsCurrent(NewSourceTaskFormSnapshot snapshot)=>ReferenceEquals(Current,snapshot)&&CurrentOwner();
 public bool HasDefinitiveOutcome(NewSourceTaskFormSnapshot snapshot)=>displayRequests.TryGetValue(snapshot,out var issued)?definitive.Contains(issued.RequestId):definitelyNotSent.TryGetValue(snapshot,out _);
 private bool CurrentOwner()=>IsOpen&&ContactCurrent();
 private bool ContactCurrent()
 {
  if(OutcomeUnknown||opened is not{} before||target is not{} source||current() is not{} now||!now.CanInteract||
   !ReferenceEquals(now.Transport,before.Transport)||now.TransportGeneration!=before.TransportGeneration||now.CharacterId!=before.CharacterId||now.ConnectionGeneration!=before.ConnectionGeneration||now.Position!=before.Position)return false;
  return actor(source.Entity.EntityId) is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
 }
 public void Request(NewSourceTaskFormSnapshot snapshot,NewSourceTaskFormAction action)
 {
  if(!IsCurrent(snapshot)||!snapshot.CanExecute||state.Pending is not null||snapshot.Action!=action)return;
  if(action==NewSourceTaskFormAction.Inspect)
  {
   if(IsContinuation(snapshot))
   {
    if(!ContinuationCurrent(snapshot)||target is not{} npc)return;
    KnownNotSent(snapshot);continuationOpen!(snapshot.QuestId,npc);return;
   }

   // A readonly retry is a new explicit server inspection, never an execution
   // inferred from the old phase or a replacement for an unresolved mutation.
   var selected=target;if(selected is null)return;inspectOrigin=snapshot;readRetry=null;
   // Preserve the Kill reducer's monotonic root/progress checks while a
   // validated snapshot remains open; only a retired read starts a fresh scope.
   var inspect=state.IsOpen&&state.Snapshot is not null?state.Refresh():state.Inspect(snapshot.QuestId,selected);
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
 internal void Receive(NewKillTaskReply reply)
 {
  if(state.Pending is not{} issued||issued.RequestId!=reply.RequestId)return;
  bool mutation=Mutating(issued);
  try
  {
   if(!state.Receive(reply)){if(mutation)LockUnknown("任务回复已过期，操作结果未确认；请重连核对。 ");else ReadTerminated(issued,"读取回复已过期；可显式重新核验当前NPC。");Refresh();return;}
   bool uncertain=state.OutcomeUnknownLocked||reply.Status=="Rejected"&&(reply.Code.Contains("unknown",StringComparison.OrdinalIgnoreCase)||reply.Code.Contains("locked",StringComparison.OrdinalIgnoreCase));
   if(uncertain)LockUnknown("任务操作结果未确认；不能自动重试，请显式重连核对。");
   else
   {
    // Source/scope/operation/root CAS/receipt/page validation above succeeded.
    definitive.Add(issued.RequestId);
    Notice=reply.Status=="Rejected"?"任务条件未获准："+reply.Code:reply.Status=="Committed"?"服务端已确认持久化；下一操作仍需主动核验当前NPC。":"来源任务已由服务端核验；按钮仍仅代表当前能力。";
   }
   if(!mutation&&!uncertain&&!state.IsOpen)ReadTerminated(issued,"任务读取未获准："+reply.Code+"；可显式重新核验，不执行任务。");
   else {readRetry=null;inspectOrigin=null;}
   Refresh();
   // Export only after the actual typed reducer admitted the exact Inspect. Never
   // treat HP/death, rendering, an unsolicited packet or a mutation as a fresh read.
   if(!uncertain&&issued.Operation==NewKillTaskOperation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{Phase:"Active" or "Ready"} confirmed&&state.Definition is{} d&&CurrentOwner()&&target is{} npc)
    InspectionConfirmed?.Invoke(new(displayOwner,displayRevision,d.QuestId,confirmed.Phase,d.Title,$"击败{TargetText(d.TargetPrototypeId)}：{confirmed.CreditedCount}/{confirmed.RequiredCount}；核验NPC：{d.Verifier.Name}。"),npc);
   if(!uncertain&&issued.Operation==NewKillTaskOperation.Inspect&&reply.Status is "Snapshot" or "Capability"&&state.Snapshot is{} observed&&observed.Phase is not("Active" or "Ready"))TrackerRetired?.Invoke(observed.QuestId);
   if(!uncertain&&reply.Status=="Committed"&&state.Snapshot is{Phase:"Completed"} completed)TrackerRetired?.Invoke(completed.QuestId);
  }
  catch{if(mutation)LockUnknown("任务回复校验失败，操作结果未知。");Current=null;readRetry=inspectOrigin=null;throw;}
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
  if(pending is{Operation:NewKillTaskOperation.Inspect}){definitive.Add(pending.RequestId);TrackerReadRetired?.Invoke(pending.QuestId);}
  if(pending is not null&&Mutating(pending)){LockUnknown("已关闭任务窗口，之前操作结果仍未确认；请重连核对。");state.Retire();Refresh();return;}
  var cancel=notifyServer?state.Close():null;if(!notifyServer)state.Retire();Refresh();if(cancel is not null)Send(cancel);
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
  inspectOrigin=null;TrackerReadRetired?.Invoke(snapshot.QuestId);return true;
 }
 private void ReadTerminated(NewKillTaskRequest request,string message)
 {
  // This proof is valid only for this exact readonly request. It cannot settle
  // any Execute/ACK display or erase OutcomeUnknown carried by the owner.
  if(request.Operation!=NewKillTaskOperation.Inspect)throw new InvalidOperationException("normal_reinspect_not_readonly");
  definitive.Add(request.RequestId);Notice=message;TrackerReadRetired?.Invoke(request.QuestId);
  if(!OutcomeUnknown&&ContactCurrent()&&inspectOrigin is{} source)
   readRetry=source with{DisplayRevision=++displayRevision,ConditionText=message+"\n上次读取已退休；当前任务资格和进度须由新回复确认。",KnownRewardText="重新核验仅发送读取；不接取、不确认对白、不提交、不发奖。",Action=NewSourceTaskFormAction.Inspect,CanExecute=true,Waiting=false,OutcomeUnknown=false};
  else readRetry=null;
 }
 private void LockUnknown(string message){OutcomeUnknown=true;Notice=message;}
 private static bool Mutating(NewKillTaskRequest r)=>r.Operation==NewKillTaskOperation.Execute;
 private void Send(NewKillTaskRequest request)
 {try{send(request);}catch{SendFailed(request.RequestId);throw;}}
 private string TargetText(uint prototype)=>targetNames?.Describe(target?.Entity.ClientMapId??0,prototype)??$"原型 {prototype}";
 private void Refresh()
 {
  Current=null;continuationSnapshot=null;
  if(readRetry is{} retry&&!OutcomeUnknown&&ContactCurrent()){Current=retry;Changed?.Invoke();return;}
  if(!state.IsOpen||state.Definition is not{} d||OutcomeUnknown){Changed?.Invoke();return;}
  var presentation=state.Presentation();if(!state.IsOpen){Changed?.Invoke();return;}
  bool waiting=state.Pending is{} pending&&Mutating(pending);
  NewSourceTaskFormAction? action=state.Capability?.Action switch{"Accept"=>NewSourceTaskFormAction.Accept,"Submit"=>NewSourceTaskFormAction.Submit,_=>null};
  string condition=$"来源NPC：{d.Publisher.Name} → {d.Verifier.Name}\n来源击杀条件：{TargetText(d.TargetPrototypeId)} × {d.RequiredCount}；进度仅由服务端记录。\n"+(state.Snapshot is{} s?$"服务端任务状态：{s.Phase}；实际击杀进度 {s.CreditedCount}/{s.RequiredCount}":"正在读取真实角色与NPC的任务状态；尚未执行。");
  if(d.SourceBeforePreview.Length>0)condition+="\n\n"+d.SourceBeforePreview;
  if(state.Pending is{Operation:NewKillTaskOperation.Execute,Action:"Submit"})
   condition="正在等待提交结果：任务完成和奖励入账尚未确认。\n下方经验为上次确认值；不会自动重试。\n\n"+condition;
  string reward=$"来源奖励经验：{d.SourceExperience}（仅提交并获持久化回执才入账）"+(state.Snapshot is{} snap?$"\n同根任务累计已得：{snap.GenericExperience}；同根当前可用：{snap.RootExperience}":"");
  bool inspect=action is null&&state.Snapshot is not null&&state.Pending is null&&!OutcomeUnknown&&ContactCurrent();
  if(inspect){action=NewSourceTaskFormAction.Inspect;condition+="\n可显式重新核验当前NPC；本按钮仅发送读取，不自动执行任务。";}
  Current=new(displayOwner,++displayRevision,d.QuestId,d.Title,condition,reward,null,action,(inspect||presentation.CanExecute)&&!waiting&&!OutcomeUnknown,waiting,OutcomeUnknown);
  if(inspect&&state.Snapshot is{Phase:"Completed"}&&target is{} nextNpc&&continuationOpen is not null&&continuationAllowed?.Invoke(d.QuestId,nextNpc)==true)
  {
   Current=Current with{ConditionText=condition+"\n可查看此NPC的后续任务菜单；需再次核验并手动接取，不会自动接取。"};
   continuationSnapshot=Current;
  }
  if(state.Pending is{Operation:NewKillTaskOperation.Inspect}&&inspectOrigin is null)inspectOrigin=Current;
  if(waiting&&state.Pending is{} request)displayRequests.Add(Current,new(request.RequestId));Changed?.Invoke();
 }
}
