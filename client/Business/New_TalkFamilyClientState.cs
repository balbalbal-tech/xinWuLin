using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Current admitted Main observations, not server authority. Main supplies its real
// transport, authenticated Manual state CharacterId, world and alive/ACK gate.
internal sealed record NewTalkFamilyClientContext(object Transport,int TransportGeneration,string CharacterId,long ConnectionGeneration,NewConfiguredWorldPosition Position,bool CanInteract)
{
 // Display-only admitted character name. Never serialized or used for task authority.
 internal string? PlayerDisplayName{get;init;}
}
internal sealed record NewTalkFamilyClientPresentation(string Title,string Body,string ActionLabel,bool CanExecute,bool CanAcknowledge,bool Waiting);

// One controller for every configured source Talk definition. No Core/Store
// reference, hardcoded quest/NPC ID, automatic Accept, page ACK or Submit.
internal sealed class NewTalkFamilyClientState
{
 private readonly Func<NewTalkFamilyClientContext?> current;private readonly Func<uint,NewConfiguredEntityState?> actor;private readonly Func<long> clock;
 private NewTalkFamilyBindingInput? binding;private NewTalkFamilyClientContext? opened;private NewConfiguredEntityState? target;
 private long sequence,clockHigh=-1,issuedAt,leaseAt;private int leaseMilliseconds;
 internal NewTalkFamilyRequest? Pending{get;private set;}internal NewTalkFamilyRequest? Last{get;private set;}
 internal NewTalkFamilyScope? Scope{get;private set;}internal NewTalkFamilySnapshot? Snapshot{get;private set;}
 internal NewTalkFamilyCapability? Capability{get;private set;}internal NewTalkFamilyPage? Page{get;private set;}
 internal NewTalkFamilyDisplayDefinition? Definition{get;private set;}
 internal bool IsOpen=>Definition is not null;internal bool OutcomeUnknownLocked{get;private set;}internal string Notice{get;private set;}="";
 internal NewTalkFamilyClientState(Func<NewTalkFamilyClientContext?> current,Func<uint,NewConfiguredEntityState?> actor,Func<long>? monotonicMilliseconds=null)
 {this.current=current??throw new ArgumentNullException(nameof(current));this.actor=actor??throw new ArgumentNullException(nameof(actor));clock=monotonicMilliseconds??(()=>Environment.TickCount64);}
 internal void Bind(NewTalkFamilyBindingInput? value){Retire();binding=value;OutcomeUnknownLocked=false;}
 internal NewTalkFamilyRequest? Inspect(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknownLocked)return null;Retire();var c=current();if(binding is null||c is null||!ContextShape(c)||!selected.Alive||!selected.Entity.IsNpc||selected.Generation<=0)return null;
  var d=binding.Definitions.SingleOrDefault(x=>x.QuestId==questId);if(d is null||!Matches(d.Publisher,selected)&&!Matches(d.Verifier,selected)||selected.Entity.ClientMapId!=c.Position.ClientMapId)return null;
  if(actor(selected.Entity.EntityId) is not{} actual||actual!=selected)return null;
  long now=Now();opened=c;target=selected;Definition=d;var e=selected.Entity;var s=new NewTalkFamilyScope(questId,c.CharacterId,c.ConnectionGeneration,c.Position.ClientMapId,c.Position.MapEpoch,c.Position.Revision,e.EntityId,e.SourceId,e.PrototypeId,selected.Generation,e.SourceRecordSha256,-1,"");
  return Issue(NewTalkFamilyOperation.Inspect,s,now);
 }
 internal NewTalkFamilyRequest? Execute()
 {
  if(!CanAct()||Scope is null||Capability is not{} cap)return null;var request=Issue(NewTalkFamilyOperation.Execute,Scope,Now()) with{Action=cap.Action,Token=cap.Token};Capability=null;Pending=Last=request;return request;
 }
 internal NewTalkFamilyRequest? Acknowledge()
 {
  if(!CanAct()||Scope is null||Page is not{} page)return null;
  var request=Issue(NewTalkFamilyOperation.Acknowledge,Scope,Now()) with{Action="Talk",DeliveryId=page.DeliveryId,ConditionIndex=page.ConditionIndex,GroupId=page.GroupId,DialogueId=page.DialogueId,PageIndex=page.Index,CompletionNonce=page.CompletionNonce};
  Page=null;Pending=Last=request;return request;
 }
 internal NewTalkFamilyRequest? Close()
 {
  NewTalkFamilyRequest? cancel=null;
  // Initial Inspect has no captured root, so cannot invent a valid Cancel CAS.
  // Its late reply is retired locally; server capability expires or is replaced.
  if(Scope is{} scope&&Last is{} last&&binding is{} b&&Current())cancel=new(1,NewConfiguredTalkFamily.Mode,b.Identity,scope.QuestId,Next(),NewTalkFamilyOperation.Cancel,scope,CancelThroughRequestId:last.RequestId);
  Retire();return cancel;
 }
 internal void Retire(string notice="") {Pending=Last=null;Scope=null;Snapshot=null;Capability=null;Page=null;Definition=null;opened=null;target=null;leaseMilliseconds=0;Notice=notice;}
 internal void Tick()
 {
  if(!IsOpen)return;long now=Now();if(!Current()||now-(Pending is not null?issuedAt:leaseAt)>=(Pending is not null?NewConfiguredTalkFamily.LifetimeMilliseconds:leaseMilliseconds))Retire("范围变化或能力过期，请重新点击来源NPC核验；不会自动执行或重试。");
 }
 internal bool Receive(NewTalkFamilyReply reply)
 {
  if(Pending is not{} request||reply.RequestId!=request.RequestId)return false;
  try
  {
   Tick();if(Pending is null)return false;
   if(binding is null||Definition is null||!NewConfiguredTalkFamily.ReplyShape(reply)||reply.BindingIdentity!=binding.Identity||reply.QuestId!=request.QuestId)throw Bad("reply_binding_or_shape");
   if(reply.Status=="Rejected") {OutcomeUnknownLocked=reply.Code.Contains("unknown",StringComparison.Ordinal)||reply.Code.Contains("locked",StringComparison.Ordinal);Retire(OutcomeUnknownLocked?"结果未确认，可能已落盘；请重连核对，不自动重试。":"服务端未准许："+reply.Code);return true;}
   var scope=reply.Scope??throw Bad("scope_required");var snap=reply.Snapshot??throw Bad("snapshot_required");
   if(!SameOwner(request.Scope,scope)||scope.RootRevision<0)throw Bad("scope_owner");
   bool committed=reply.Status=="Committed";
   bool expected=request.Operation switch {NewTalkFamilyOperation.Inspect=>reply.Status is "Snapshot" or "Capability",NewTalkFamilyOperation.Execute when request.Action=="Talk"=>reply.Status=="Page",NewTalkFamilyOperation.Execute=>committed,NewTalkFamilyOperation.Acknowledge=>reply.Status=="Page"||committed,_=>false};
   if(!expected)throw Bad("reply_operation");
   if(request.Scope.RootRevision>=0&&(committed?(scope.RootRevision!=checked(request.Scope.RootRevision+1)||scope.RootSha256==request.Scope.RootSha256):scope!=request.Scope))throw Bad("root_CAS");
   string? action=request.Operation==NewTalkFamilyOperation.Acknowledge?"Talk":request.Operation==NewTalkFamilyOperation.Execute?request.Action:null;
   if(committed)
   {
    if(Snapshot is not{} before||action is null||snap.Phase!=(action=="Accept"?"Active":action=="Talk"?"Ready":"Completed"))throw Bad("committed_phase");
    long delta=action=="Submit"?Definition.SourceExperience:0;
    if(snap.GenericExperience-before.GenericExperience!=delta||snap.RootExperience-before.RootExperience!=delta)throw Bad("same_root_reward_delta");
    if(action=="Talk"&&(request.Operation!=NewTalkFamilyOperation.Acknowledge||request.PageIndex!=Definition.Pages.Length-1))throw Bad("final_own_page_required");
   }
   if(reply.Capability is{} cap)
   {
    var source=target??throw Bad("target_missing");string? expectedAction=snap.Phase=="NotAccepted"&&Matches(Definition.Publisher,source)?"Accept":snap.Phase=="Active"&&Matches(Definition.Verifier,source)?"Talk":snap.Phase=="Ready"&&Matches(Definition.Verifier,source)?"Submit":null;
    if(cap.Action!=expectedAction)throw Bad("capability_source_role");
   }
   if(reply.Page is{} page)
   {
    int index=request.Operation==NewTalkFamilyOperation.Acknowledge?request.PageIndex+1:0;
    if(index<0||index>=Definition.Pages.Length||page.Index!=index||page.Count!=Definition.Pages.Length||snap.Phase!="Active"||target is null||!Matches(Definition.Verifier,target))throw Bad("page_sequence_or_role");
    var expectedPage=Definition.Pages[index];
    if(page.QuestId!=expectedPage.QuestId||page.ConditionIndex!=expectedPage.ConditionIndex||page.GroupId!=expectedPage.GroupId||page.DialogueId!=expectedPage.DialogueId||page.Text!=expectedPage.Text||page.TextSha256!=expectedPage.TextSha256||request.Operation==NewTalkFamilyOperation.Acknowledge&&(page.DeliveryId!=request.DeliveryId||page.CompletionNonce==request.CompletionNonce))throw Bad("page_source_binding");
   }
   // Available root XP can be lower than Generic earned XP after legitimate spend.
   // Wire shape requires both nonnegative; only this transaction's own delta is checked.
   Scope=scope;Snapshot=snap;Capability=reply.Capability;Page=reply.Page;Pending=null;leaseAt=issuedAt;leaseMilliseconds=Capability?.RemainingMilliseconds??Page?.RemainingMilliseconds??NewConfiguredTalkFamily.LifetimeMilliseconds;
   Notice=committed?"服务端已确认持久化；下一操作仍需主动核验。":"";return true;
  }
  catch {Retire("来源或作用域校验失败；此窗口已退休。");throw;}
 }
 internal void SendFailed(long requestId){if(Pending?.RequestId==requestId)Retire("发送结果未确认，请重新读取服务端；不自动重试。");}
 internal NewTalkFamilyClientPresentation Presentation()
 {
  Tick();var d=Definition;if(d is null)return new("",Notice,"",false,false,false);
  string title=$"NEW · {d.Title}（任务 {d.QuestId}）";string body;
  if(Page is{} page)body=$"源条件对白 {page.GroupId} · 第{page.Index+1}/{page.Count}页\n\n{page.Text}\n\n主动点击“已读完本页”才发送本任务最后页确认；关闭不完成，也不发奖。";
  else if(Snapshot is{} s)body=$"任务状态：{s.Phase}\n同根 Generic 任务累计已得经验：{s.GenericExperience}\n同根当前可用经验：{s.RootExperience}\n角色职业 {s.Career} / 等级 {s.Level}\n\n来源NPC：{d.Publisher.Name} → {d.Verifier.Name}\n{Notice}\nNEW 职业位掩码和交互规则；不是原版职业脚本恢复。";
  else body="核验实际NPC、当前角色与任务条件中；尚未接取或发奖。";
  string label=Capability?.Action switch {"Accept"=>$"接取任务 {d.QuestId}","Talk"=>"阅读本任务来源对白","Submit"=>$"提交任务 {d.QuestId}（来源经验 {d.SourceExperience}，一次）",_=>"无当前执行能力"};
  bool can=CanAct();return new(title,body,label,can&&Capability is not null,can&&Page is not null,Pending is not null);
 }
 private bool CanAct(){Tick();return IsOpen&&Pending is null&&Current();}
 private bool Current()
 {
  if(opened is not{} old||target is not{} source||current() is not{} now||!ContextShape(now)||!ReferenceEquals(now.Transport,old.Transport)||now.TransportGeneration!=old.TransportGeneration||now.CharacterId!=old.CharacterId||now.ConnectionGeneration!=old.ConnectionGeneration||now.Position!=old.Position)return false;
  return actor(source.Entity.EntityId) is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
 }
 private NewTalkFamilyRequest Issue(NewTalkFamilyOperation op,NewTalkFamilyScope s,long now)
 {var b=binding??throw Bad("binding_required");var r=new NewTalkFamilyRequest(1,NewConfiguredTalkFamily.Mode,b.Identity,s.QuestId,Next(),op,s);if(!NewConfiguredTalkFamily.RequestShape(r)&&op==NewTalkFamilyOperation.Inspect)throw Bad("inspect_shape");Pending=Last=r;issuedAt=now;return r;}
 private long Next()=>checked(++sequence);
 private long Now(){long now=clock();if(now<0||now<clockHigh){Retire("本地单调时钟异常，窗口已退休。");throw Bad("clock_regression");}clockHigh=now;return now;}
 private static bool ContextShape(NewTalkFamilyClientContext c)=>c.Transport is not null&&c.TransportGeneration>0&&!string.IsNullOrWhiteSpace(c.CharacterId)&&c.CharacterId.Length<=128&&c.ConnectionGeneration>0&&c.CanInteract&&c.Position.MapEpoch>0&&c.Position.Revision>=0&&c.Position.ClientMapId>0&&double.IsFinite(c.Position.X)&&double.IsFinite(c.Position.Z);
 private static bool Matches(NewTalkFamilyDisplayNpc n,NewConfiguredEntityState target){var e=target.Entity;return target.Alive&&e.IsNpc&&e.EntityId==n.EntityId&&e.SourceId==n.SpawnId&&e.PrototypeId==n.PrototypeId&&e.ClientMapId==n.MapId&&e.SourceRecordSha256==n.SourceSha256&&e.Name==n.Name&&e.X==n.X&&e.Y==n.Y&&e.Z==n.Z&&e.Heading==n.Heading;}
 private static bool SameOwner(NewTalkFamilyScope a,NewTalkFamilyScope b)=>a with{RootRevision=b.RootRevision,RootSha256=b.RootSha256}==b;
 private static InvalidDataException Bad(string code)=>new("talk_family_client_"+code);
}
