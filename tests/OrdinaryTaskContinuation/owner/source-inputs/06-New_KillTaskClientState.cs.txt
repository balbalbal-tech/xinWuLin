using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Inactive component. A future owned loader must bind these source facts; no Main route is registered.
internal sealed record NewKillTaskClientDefinition(uint QuestId,string Title,uint TargetPrototypeId,int RequiredCount,long SourceExperience,NewTalkFamilyDisplayNpc Publisher,NewTalkFamilyDisplayNpc Verifier)
{ internal string SourceBeforePreview {get;init;}=""; }
internal sealed record NewKillTaskClientBinding(string Identity,IReadOnlyList<NewKillTaskClientDefinition> Definitions);
internal sealed record NewKillTaskClientContext(object Transport,int TransportGeneration,string CharacterId,long ConnectionGeneration,NewConfiguredWorldPosition Position,bool CanInteract);
internal sealed record NewKillTaskClientPresentation(string Title,string Body,string ActionLabel,bool CanExecute,bool Waiting);

internal sealed class NewKillTaskClientState
{
 private readonly Func<NewKillTaskClientContext?> current;private readonly Func<uint,NewConfiguredEntityState?> actor;private readonly Func<long> clock;
 private NewKillTaskClientBinding? binding;private NewKillTaskClientContext? opened;private NewConfiguredEntityState? target;
 private long sequence,clockHigh=-1,issuedAt,leaseAt;private int leaseMilliseconds;
 internal NewKillTaskRequest? Pending{get;private set;}internal NewKillTaskRequest? Last{get;private set;}
 internal NewKillTaskScope? Scope{get;private set;}internal NewKillTaskSnapshot? Snapshot{get;private set;}internal NewKillTaskCapability? Capability{get;private set;}
 internal NewKillTaskClientDefinition? Definition{get;private set;}
 internal bool IsOpen=>Definition is not null;internal bool OutcomeUnknownLocked{get;private set;}internal string Notice{get;private set;}="";
 internal NewKillTaskClientState(Func<NewKillTaskClientContext?> current,Func<uint,NewConfiguredEntityState?> actor,Func<long>? monotonicMilliseconds=null)
 {this.current=current??throw new ArgumentNullException(nameof(current));this.actor=actor??throw new ArgumentNullException(nameof(actor));clock=monotonicMilliseconds??(()=>Environment.TickCount64);}
 internal void Bind(NewKillTaskClientBinding? value)
 {
  Retire();binding=null;
  if(value is not null)
  {
   if(!NewConfiguredKillTask.Hex(value.Identity,64)||value.Definitions is null||value.Definitions.Count is <1 or >16)throw Bad("binding");
   var copy=value.Definitions.ToArray();if(copy.Any(d=>d is null||d.QuestId==0||string.IsNullOrWhiteSpace(d.Title)||d.Title.Length>4096||d.TargetPrototypeId==0||d.RequiredCount is <1 or >10000||d.SourceExperience<0||d.SourceBeforePreview is null||d.SourceBeforePreview.Length>6000||d.Publisher is null||d.Verifier is null)||copy.Select(d=>d.QuestId).Distinct().Count()!=copy.Length)throw Bad("definitions");
   binding=new(value.Identity,Array.AsReadOnly(copy));
  }
  // Trusted Main may only call Bind on independently validated new connection/source binding.
  // This class is not wired to Main yet; no user-facing retry button invokes Bind.
  OutcomeUnknownLocked=false;
 }
 internal NewKillTaskRequest? Inspect(uint questId,NewConfiguredEntityState selected)
 {
  if(OutcomeUnknownLocked||Pending is{Operation:NewKillTaskOperation.Execute})return null;
  Retire();var c=current();if(binding is null||c is null||!ContextShape(c)||!selected.Alive||!selected.Entity.IsNpc||selected.Generation<=0)return null;
  var d=binding.Definitions.SingleOrDefault(x=>x.QuestId==questId);if(d is null||!Matches(d.Publisher,selected)&&!Matches(d.Verifier,selected)||selected.Entity.ClientMapId!=c.Position.ClientMapId||actor(selected.Entity.EntityId)!=selected)return null;
  opened=c;target=selected;Definition=d;return Issue(NewKillTaskOperation.Inspect,InitialScope(d.QuestId,c,selected),Now());
 }
 internal NewKillTaskRequest? Refresh()
 {
  if(!CanAct()||Definition is null||opened is null||target is null)return null;
  Capability=null;return Issue(NewKillTaskOperation.Inspect,InitialScope(Definition.QuestId,opened,target),Now());
 }
 internal NewKillTaskRequest? Execute()
 {
  if(!CanAct()||Scope is null||Capability is not{} cap)return null;
  var request=Issue(NewKillTaskOperation.Execute,Scope,Now())with{Action=cap.Action,Token=cap.Token};
  if(!NewConfiguredKillTask.RequestShape(request)){Retire("无效执行形状，窗口已关闭。");throw Bad("execute_shape");}
  Capability=null;Pending=Last=request;return request;
 }
 internal NewKillTaskRequest? Close()
 {
  NewKillTaskRequest? cancel=null;
  if(Pending is{Operation:NewKillTaskOperation.Execute})OutcomeUnknownLocked=true;
  else if(Scope is{} scope&&Last is{} last&&binding is{} b&&Current())cancel=new(1,NewConfiguredKillTask.Mode,b.Identity,scope.QuestId,Next(),NewKillTaskOperation.Cancel,scope,CancelThroughRequestId:last.RequestId);
  Retire(OutcomeUnknownLocked?"提交结果尚未确认；重连后读取服务端，不能自动重试。":"");return cancel;
 }
 internal void Retire(string notice="")
 {
  if(Pending is{Operation:NewKillTaskOperation.Execute})OutcomeUnknownLocked=true;
  Pending=Last=null;Scope=null;Snapshot=null;Capability=null;Definition=null;opened=null;target=null;leaseMilliseconds=0;Notice=notice;
 }
 internal void Tick()
 {
  if(!IsOpen)return;long now=Now();if(!Current()||now-(Pending is not null?issuedAt:leaseAt)>=(Pending is not null?NewConfiguredKillTask.LifetimeMilliseconds:leaseMilliseconds))Retire("范围变化或能力过期；重新读取服务端，不补进度或自动重试。");
 }
 internal bool Receive(NewKillTaskReply reply)
 {
  if(Pending is not{} request||reply.RequestId!=request.RequestId)return false;
  try
  {
   Tick();if(Pending is null)return false;
   if(binding is null||Definition is null||!NewConfiguredKillTask.ReplyShape(reply)||reply.BindingIdentity!=binding.Identity||reply.QuestId!=request.QuestId)throw Bad("reply_binding_or_shape");
   if(reply.Status=="Rejected")
   {
    bool unknown=reply.Code.Contains("unknown",StringComparison.OrdinalIgnoreCase)||reply.Code.Contains("locked",StringComparison.OrdinalIgnoreCase);
    // Definitive rejection is not a persistence acknowledgment. Keep conservative lock for Execute.
    OutcomeUnknownLocked|=unknown||request.Operation==NewKillTaskOperation.Execute;Retire(OutcomeUnknownLocked?"结果未确认或操作被拒；重连核对，不自动重试。":"服务端未准许："+reply.Code);return true;
   }
   var scope=reply.Scope??throw Bad("scope_required");var snap=reply.Snapshot??throw Bad("snapshot_required");
   if(!SameOwner(request.Scope,scope)||scope.RootRevision<0||snap.ConditionKind!="Kill"||snap.ConditionIndex!=0||snap.TargetPrototypeId!=Definition.TargetPrototypeId||snap.RequiredCount!=Definition.RequiredCount)throw Bad("source_or_owner");
   bool committed=reply.Status=="Committed";
   if(request.Operation==NewKillTaskOperation.Inspect?reply.Status is not("Snapshot"or"Capability"):request.Operation!=NewKillTaskOperation.Execute||!committed)throw Bad("operation");
   if(committed)
   {
    if(scope.RootRevision!=checked(request.Scope.RootRevision+1)||scope.RootSha256==request.Scope.RootSha256||Snapshot is not{} before)throw Bad("root_CAS");
    if(request.Action=="Accept")
    {if(before.Phase!="NotAccepted"||snap.Phase!="Active"||snap.CreditedCount!=0)throw Bad("accept_transition");}
    else if(request.Action=="Submit")
    {if(before.Phase!="Ready"||snap.Phase!="Completed"||snap.CreditedCount!=before.CreditedCount)throw Bad("submit_transition");}
    else throw Bad("unsupported_action");
    long delta=request.Action=="Submit"?Definition.SourceExperience:0;
    if(snap.GenericExperience-before.GenericExperience!=delta||snap.RootExperience-before.RootExperience!=delta||snap.Level!=before.Level||snap.Career!=before.Career)throw Bad("reward_or_identity_delta");
   }
   else if(Scope is{} oldScope&&Snapshot is{} old)
   {
    if(scope.RootRevision<oldScope.RootRevision||scope.RootRevision==oldScope.RootRevision&&scope.RootSha256!=oldScope.RootSha256||scope.RootRevision>oldScope.RootRevision&&scope.RootSha256==oldScope.RootSha256||snap.CreditedCount<old.CreditedCount||Phase(snap.Phase)<Phase(old.Phase)||snap.GenericExperience<old.GenericExperience||snap.Career!=old.Career)throw Bad("refresh_regression");
    if(scope.RootRevision==oldScope.RootRevision&&snap!=old)throw Bad("same_root_changed_snapshot");
   }
   if(reply.Capability is{} cap)
   {
    var source=target??throw Bad("target_missing");string? action=snap.Phase=="NotAccepted"&&Matches(Definition.Publisher,source)?"Accept":snap.Phase=="Ready"&&Matches(Definition.Verifier,source)?"Submit":null;
    if(cap.Action!=action)throw Bad("capability_role_or_phase");
   }
   Scope=scope;Snapshot=snap;Capability=reply.Capability;Pending=null;leaseAt=issuedAt;leaseMilliseconds=Capability?.RemainingMilliseconds??NewConfiguredKillTask.LifetimeMilliseconds;
   Notice=committed?"服务端已确认同根持久化；击杀进度仅以服务端记录为准。":"服务端进度快照；客户端不会提交击杀或确认死亡。";return true;
  }
  catch{Retire("来源、作用域或进度校验失败，窗口已关闭。");throw;}
 }
 internal void SendFailed(long requestId){if(Pending?.RequestId==requestId)Retire("发送结果未确认；不自动重试或补进度。");}
 internal NewKillTaskClientPresentation Presentation()
 {
  Tick();var d=Definition;if(d is null)return new("",Notice,"",false,false);
  string body=Snapshot is{} s?$"任务状态：{s.Phase}\n服务端击杀进度：{s.CreditedCount}/{s.RequiredCount}（来源原型 {s.TargetPrototypeId}）\n同根任务累计已得经验：{s.GenericExperience}\n同根当前可用经验：{s.RootExperience}\n{Notice}\nNEW 规则，原版GS任务语义尚未恢复。":"正在核验真实NPC与角色；未接取、未发奖。";
  string label=Capability?.Action switch{"Accept"=>$"接取任务 {d.QuestId}","Submit"=>$"提交任务 {d.QuestId}（来源经验 {d.SourceExperience}，一次）",_=>"无当前执行能力"};return new($"NEW · {d.Title}（任务 {d.QuestId}）",body,label,CanAct()&&Capability is not null,Pending is not null);
 }
 private bool CanAct(){Tick();return !OutcomeUnknownLocked&&IsOpen&&Pending is null&&Current();}
 private bool Current()
 {
  if(opened is not{} old||target is not{} source||current()is not{} now||!ContextShape(now)||!ReferenceEquals(now.Transport,old.Transport)||now.TransportGeneration!=old.TransportGeneration||now.CharacterId!=old.CharacterId||now.ConnectionGeneration!=old.ConnectionGeneration||now.Position!=old.Position)return false;
  return actor(source.Entity.EntityId)is{} live&&live.Alive&&live.Generation==source.Generation&&live.Entity==source.Entity;
 }
 private NewKillTaskRequest Issue(NewKillTaskOperation op,NewKillTaskScope s,long now){var b=binding??throw Bad("binding_required");var r=new NewKillTaskRequest(1,NewConfiguredKillTask.Mode,b.Identity,s.QuestId,Next(),op,s);Pending=Last=r;issuedAt=now;return r;}
 private static NewKillTaskScope InitialScope(uint quest,NewKillTaskClientContext c,NewConfiguredEntityState s){var e=s.Entity;return new(quest,c.CharacterId,c.ConnectionGeneration,c.Position.ClientMapId,c.Position.MapEpoch,c.Position.Revision,e.EntityId,e.SourceId,e.PrototypeId,s.Generation,e.SourceRecordSha256,-1,"");}
 private long Next()=>checked(++sequence);
 private long Now(){long n=clock();if(n<0||n<clockHigh){Retire("单调时钟异常。");throw Bad("clock_regression");}clockHigh=n;return n;}
 private static int Phase(string s)=>s switch{"NotAccepted"=>0,"Active"=>1,"Ready"=>2,"Completed"=>3,_=>throw Bad("phase")};
 private static bool ContextShape(NewKillTaskClientContext c)=>c.Transport is not null&&c.TransportGeneration>0&&!string.IsNullOrWhiteSpace(c.CharacterId)&&c.CharacterId.Length<=128&&c.ConnectionGeneration>0&&c.CanInteract&&c.Position.MapEpoch>0&&c.Position.Revision>=0&&c.Position.ClientMapId>0&&double.IsFinite(c.Position.X)&&double.IsFinite(c.Position.Z);
 private static bool Matches(NewTalkFamilyDisplayNpc n,NewConfiguredEntityState a){var e=a.Entity;return a.Alive&&e.IsNpc&&e.EntityId==n.EntityId&&e.SourceId==n.SpawnId&&e.PrototypeId==n.PrototypeId&&e.ClientMapId==n.MapId&&e.SourceRecordSha256==n.SourceSha256&&e.Name==n.Name&&e.X==n.X&&e.Y==n.Y&&e.Z==n.Z&&e.Heading==n.Heading;}
 private static bool SameOwner(NewKillTaskScope a,NewKillTaskScope b)=>a with{RootRevision=b.RootRevision,RootSha256=b.RootSha256}==b;
 private static InvalidDataException Bad(string code)=>new("kill_task_client_"+code);
}

// Used by the actual View. Pure callback seam makes retirement/render ordering testable without Godot.
internal static class NewKillTaskClientDispatch
{
 internal static void Run(Action operation,Action retire,Action render,Action<Exception> failure)
 {
  try{operation();}
  catch(Exception e)when(e is InvalidDataException or InvalidOperationException or OverflowException){retire();failure(e);}
  finally{render();}
 }
}
