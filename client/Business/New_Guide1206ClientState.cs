using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Current admitted Main observations, not server authority. Main supplies its real
// transport, authenticated Manual state CharacterId, world and alive/ACK gate.
internal sealed record NewGuide1206ClientContext(object Transport,int TransportGeneration,string CharacterId,long ConnectionGeneration,NewConfiguredWorldPosition Position,bool CanInteract)
{
 // Local presentation only; never a request/scope identity or admission condition.
 internal string? PlayerDisplayName{get;init;}
}
internal sealed record NewGuide1206ClientPresentation(string Title,string Body,string ActionLabel,bool CanExecute,bool CanAcknowledge,bool Waiting);

// Explicit opt-in Guide1206 presentation only. No Core/Store or client Visit.
// Default Bind is disabled; source identity must match paired configuration.
internal sealed class NewGuide1206ClientState
{
 private readonly Func<NewGuide1206ClientContext?> current;private readonly Func<uint,NewConfiguredEntityState?> actor;private readonly Func<long> clock;
 private NewGuide1206BindingInput? binding;private NewGuide1206ClientContext? opened;private NewConfiguredEntityState? target;
 private long sequence,clockHigh=-1,issuedAt,leaseAt;private int leaseMilliseconds;
 internal NewGuide1206Request? Pending{get;private set;}internal NewGuide1206Request? Last{get;private set;}
 internal NewGuide1206Scope? Scope{get;private set;}internal NewGuide1206Snapshot? Snapshot{get;private set;}
 internal NewGuide1206Capability? Capability{get;private set;}internal NewGuide1206Page? Page{get;private set;}
 internal NewGuide1206DisplayDefinition? Definition{get;private set;}
 internal bool IsOpen=>Definition is not null;internal bool OutcomeUnknownLocked{get;private set;}internal string Notice{get;private set;}="";
 internal NewGuide1206ClientState(Func<NewGuide1206ClientContext?> current,Func<uint,NewConfiguredEntityState?> actor,Func<long>? monotonicMilliseconds=null)
 {this.current=current??throw new ArgumentNullException(nameof(current));this.actor=actor??throw new ArgumentNullException(nameof(actor));clock=monotonicMilliseconds??(()=>Environment.TickCount64);}
 internal void Bind(NewGuide1206BindingInput? value,bool explicitlyEnabled=false,string? pairedIdentity=null){Retire();binding=explicitlyEnabled&&value is not null&&pairedIdentity==value.Identity?value:null;OutcomeUnknownLocked=false;}
 internal NewGuide1206Request? Inspect(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknownLocked)return null;Retire();var c=current();if(binding is null||c is null||!ContextShape(c)||!selected.Alive||!selected.Entity.IsNpc||selected.Generation<=0)return null;
  var d=binding.GuideDefinitions.SingleOrDefault(x=>x.QuestId==questId);if(d is null||!Matches(d.Publisher,selected)&&!Matches(d.Verifier,selected)||selected.Entity.ClientMapId!=c.Position.ClientMapId)return null;
  if(actor(selected.Entity.EntityId) is not{} actual||actual!=selected)return null;
  long now=Now();opened=c;target=selected;Definition=d;var e=selected.Entity;var s=new NewGuide1206Scope(questId,c.CharacterId,c.ConnectionGeneration,c.Position.ClientMapId,c.Position.MapEpoch,c.Position.Revision,e.EntityId,e.SourceId,e.PrototypeId,selected.Generation,e.SourceRecordSha256,-1,"");
  return Issue(NewGuide1206Operation.Inspect,s,now);
 }
 internal NewGuide1206Request? Execute()
 {
  if(!CanAct()||Scope is null||Capability is not{} cap)return null;var request=Issue(NewGuide1206Operation.Execute,Scope,Now()) with{Action=cap.Action,Token=cap.Token};Capability=null;Pending=Last=request;return request;
 }
 internal NewGuide1206Request? Acknowledge()
 {
  if(!CanAct()||Scope is null||Page is not{} page)return null;
  var request=Issue(NewGuide1206Operation.Acknowledge,Scope,Now()) with{Action="Accept",DeliveryId=page.DeliveryId,ConditionIndex=page.ConditionIndex,GroupId=page.GroupId,DialogueId=page.DialogueId,PageIndex=page.Index,CompletionNonce=page.CompletionNonce};
  Page=null;Pending=Last=request;return request;
 }
 internal NewGuide1206Request? Close()
 {
  NewGuide1206Request? cancel=null;
  // Initial Inspect has no captured root, so cannot invent a valid Cancel CAS.
  // Its late reply is retired locally; server capability expires or is replaced.
  if(Scope is{} scope&&Last is{} last&&binding is{} b&&Current())cancel=new(1,NewConfiguredGuide1206.Mode,b.Identity,scope.QuestId,Next(),NewGuide1206Operation.Cancel,scope,CancelThroughRequestId:last.RequestId);
  Retire();return cancel;
 }
 internal void Retire(string notice="") {Pending=Last=null;Scope=null;Snapshot=null;Capability=null;Page=null;Definition=null;opened=null;target=null;leaseMilliseconds=0;Notice=notice;}
 internal void Tick()
 {
  if(!IsOpen)return;long now=Now();if(!Current()||now-(Pending is not null?issuedAt:leaseAt)>=(Pending is not null?NewConfiguredGuide1206.LifetimeMilliseconds:leaseMilliseconds))Retire("范围变化或能力过期，请重新点击来源NPC核验；不会自动执行或重试。");
 }
 internal bool Receive(NewGuide1206Reply reply)
 {
  if(Pending is not{} request||reply.RequestId!=request.RequestId)return false;
  try
  {
   Tick();if(Pending is null)return false;
   if(binding is null||Definition is null||!NewConfiguredGuide1206.ReplyShape(reply)||reply.BindingIdentity!=binding.Identity||reply.QuestId!=request.QuestId)throw Bad("reply_binding_or_shape");
   if(reply.Status=="Rejected") {OutcomeUnknownLocked=reply.Code.Contains("unknown",StringComparison.Ordinal)||reply.Code.Contains("locked",StringComparison.Ordinal);Retire(OutcomeUnknownLocked?"结果未确认，可能已落盘；请重连核对，不自动重试。":"服务端未准许："+reply.Code);return true;}
   var scope=reply.Scope??throw Bad("scope_required");var snap=reply.Snapshot??throw Bad("snapshot_required");
   if(!SameOwner(request.Scope,scope)||scope.RootRevision<0)throw Bad("scope_owner");
   bool committed=reply.Status=="Committed";
   bool expected=request.Operation switch {NewGuide1206Operation.Inspect=>reply.Status is "Snapshot" or "Capability",NewGuide1206Operation.Execute when request.Action=="Accept"=>reply.Status=="Page",NewGuide1206Operation.Execute=>committed,NewGuide1206Operation.Acknowledge=>reply.Status=="Page"||committed,_=>false};
   if(!expected)throw Bad("reply_operation");
   if(request.Scope.RootRevision>=0&&(committed?(scope.RootRevision!=checked(request.Scope.RootRevision+1)||scope.RootSha256==request.Scope.RootSha256):scope!=request.Scope))throw Bad("root_CAS");
   string? action=request.Operation==NewGuide1206Operation.Acknowledge?"Accept":request.Operation==NewGuide1206Operation.Execute?request.Action:null;
   if(committed)
   {
    if(Snapshot is not{} before||action is null||snap.Phase!=(action=="Accept"?"Active":"Completed"))throw Bad("committed_phase");
    long delta=action=="Submit"?Definition.Experience:0;
    if(snap.GenericExperience-before.GenericExperience!=delta||snap.RootExperience-before.RootExperience!=delta)throw Bad("same_root_reward_delta");
    if(action=="Accept"&&(request.Operation!=NewGuide1206Operation.Acknowledge||request.PageIndex!=Definition.BeforePages.Length-1))throw Bad("final_own_page_required");
   }
   if(reply.Capability is{} cap)
   {
    var source=target??throw Bad("target_missing");string? expectedAction=snap.Phase=="NotAccepted"&&Matches(Definition.Publisher,source)?"Accept":snap.Phase=="Ready"&&Matches(Definition.Verifier,source)?"Submit":null;
    if(cap.Action!=expectedAction)throw Bad("capability_source_role");
   }
   if(reply.Page is{} page)
   {
    int index=request.Operation==NewGuide1206Operation.Acknowledge?request.PageIndex+1:0;
    if(index<0||index>=Definition.BeforePages.Length||page.Index!=index||page.Count!=Definition.BeforePages.Length||snap.Phase!="NotAccepted"||target is null||!Matches(Definition.Publisher,target))throw Bad("page_sequence_or_role");
    var expectedPage=Definition.BeforePages[index];
    if(page.QuestId!=expectedPage.QuestId||page.ConditionIndex!=expectedPage.ConditionIndex||page.GroupId!=expectedPage.GroupId||page.DialogueId!=expectedPage.DialogueId||page.Text!=expectedPage.Text||page.TextSha256!=expectedPage.TextSha256||request.Operation==NewGuide1206Operation.Acknowledge&&(page.DeliveryId!=request.DeliveryId||page.CompletionNonce==request.CompletionNonce))throw Bad("page_source_binding");
   }
   // Available root XP can be lower than Generic earned XP after legitimate spend.
   // Wire shape requires both nonnegative; only this transaction's own delta is checked.
   Scope=scope;Snapshot=snap;Capability=reply.Capability;Page=reply.Page;Pending=null;leaseAt=issuedAt;leaseMilliseconds=Capability?.RemainingMilliseconds??Page?.RemainingMilliseconds??NewConfiguredGuide1206.LifetimeMilliseconds;
   Notice=committed?"服务端已确认持久化；下一操作仍需主动核验。":"";return true;
  }
  catch {Retire("来源或作用域校验失败；此窗口已退休。");throw;}
 }
 internal void SendFailed(long requestId){if(Pending?.RequestId==requestId)Retire("发送结果未确认，请重新读取服务端；不自动重试。");}
 internal NewGuide1206ClientPresentation Presentation()
 {
  Tick();var d=Definition;if(d is null)return new("",Notice,"",false,false,false);
  string title=$"NEW · {d.Title}（任务 {d.QuestId}）";string body;
  if(Page is{} page)body=$"来源接取对白 {page.GroupId} · 第{page.Index+1}/{page.Count}页\n\n{page.Text}\n\n主动点击“已读完本页”才发送这一页确认；只有第七页被服务端确认后才接取，关闭不完成，也不发奖。";
  else if(Snapshot is{} s)body=$"任务状态：{s.Phase}\n同根 Generic 任务累计已得经验：{s.GenericExperience}\n同根当前可用经验：{s.RootExperience}\n角色职业 {s.Career} / 等级 {s.Level}\n\n来源NPC：{d.Publisher.Name} → {d.Verifier.Name}\n{Notice}\nNEW 职业位掩码和交互规则；不是原版职业脚本恢复。";
  else body="核验实际NPC、当前角色与任务条件中；尚未接取或发奖。";
  string label=Capability?.Action switch {"Accept"=>$"接取任务 {d.QuestId}","Submit"=>$"提交任务 {d.QuestId}（来源经验 {d.Experience}，一次）",_=>"无当前执行能力"};
  bool can=CanAct();return new(title,body,label,can&&Capability is not null,can&&Page is not null,Pending is not null);
 }
 private bool CanAct(){Tick();return IsOpen&&Pending is null&&Current();}
 private bool Current()
 {
  if(opened is not{} old||target is not{} source||current() is not{} now||!ContextShape(now)||!ReferenceEquals(now.Transport,old.Transport)||now.TransportGeneration!=old.TransportGeneration||now.CharacterId!=old.CharacterId||now.ConnectionGeneration!=old.ConnectionGeneration||now.Position!=old.Position)return false;
  return actor(source.Entity.EntityId) is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
 }
 private NewGuide1206Request Issue(NewGuide1206Operation op,NewGuide1206Scope s,long now)
 {var b=binding??throw Bad("binding_required");var r=new NewGuide1206Request(1,NewConfiguredGuide1206.Mode,b.Identity,s.QuestId,Next(),op,s);if(!NewConfiguredGuide1206.RequestShape(r)&&op==NewGuide1206Operation.Inspect)throw Bad("inspect_shape");Pending=Last=r;issuedAt=now;return r;}
 private long Next()=>checked(++sequence);
 private long Now(){long now=clock();if(now<0||now<clockHigh){Retire("本地单调时钟异常，窗口已退休。");throw Bad("clock_regression");}clockHigh=now;return now;}
 private static bool ContextShape(NewGuide1206ClientContext c)=>c.Transport is not null&&c.TransportGeneration>0&&!string.IsNullOrWhiteSpace(c.CharacterId)&&c.CharacterId.Length<=128&&c.ConnectionGeneration>0&&c.CanInteract&&c.Position.MapEpoch>0&&c.Position.Revision>=0&&c.Position.ClientMapId>0&&double.IsFinite(c.Position.X)&&double.IsFinite(c.Position.Z);
 private static bool Matches(NewTalkFamilyDisplayNpc n,NewConfiguredEntityState target){var e=target.Entity;return target.Alive&&e.IsNpc&&e.EntityId==n.EntityId&&e.SourceId==n.SpawnId&&e.PrototypeId==n.PrototypeId&&e.ClientMapId==n.MapId&&e.SourceRecordSha256==n.SourceSha256&&e.Name==n.Name&&e.X==n.X&&e.Y==n.Y&&e.Z==n.Z&&e.Heading==n.Heading;}
 private static bool SameOwner(NewGuide1206Scope a,NewGuide1206Scope b)=>a with{RootRevision=b.RootRevision,RootSha256=b.RootSha256}==b;
 private static InvalidDataException Bad(string code)=>new("guide1206_client_"+code);
}
