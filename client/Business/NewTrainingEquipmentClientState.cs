using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// NEW single-item training presentation state. No inventory or equipment is inferred locally.
public sealed record NewTrainingEquipmentClientContext(object Transport,long LocalGeneration,long ReceiveGeneration,NewTrainingEquipmentOwner Owner)
{ public NewDefault1267Agreement? Default1267 {get;init;} public NewKillExperienceAgreement? KillExperience {get;init;} }
public sealed class NewTrainingEquipmentClientState
{
 private sealed record Flight(NewTrainingEquipmentRequest Request,NewTrainingEquipmentClientContext Context,long At,NewTrainingEquipmentSnapshot? Before,long View);
 private readonly TimeProvider clock;
 private readonly Dictionary<long,Flight> flights=[];
 private NewTrainingEquipmentClientContext? authenticated,shown,lastAuthenticated;
 private NewTrainingEquipmentPrompt? prompt;
 private Flight? preparation;
 private NewTrainingEquipmentSnapshot? preparationSnapshot;
 private string policy="";
 private long sequence,view,verifiedSequence;
 public NewTrainingEquipmentVerifiedSnapshot? VerifiedSnapshot{get;private set;}
 public bool IsOpen{get;private set;}
 public bool OutcomeUnknown{get;private set;}
 public bool Faulted{get;private set;}
 public string Status{get;private set;}="未读取";
 public NewTrainingEquipmentSnapshot? Last{get;private set;}
 public bool Pending=>flights.Values.Any(f=>f.Request.Operation!=NewTrainingEquipmentOperation.Cancel);
 public bool MutationPending=>flights.Values.Any(f=>f.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm);
 public bool ConfirmPending=>flights.Values.Any(f=>f.Request.Operation==NewTrainingEquipmentOperation.Confirm);
 public long ViewGeneration=>view;
 public NewTrainingEquipmentAction PromptAction=>prompt?.Action??NewTrainingEquipmentAction.None;
 public NewTrainingEquipmentClientState(TimeProvider? time=null)=>clock=time??TimeProvider.System;
 private static bool SameSession(NewTrainingEquipmentClientContext a,NewTrainingEquipmentClientContext b)=>ReferenceEquals(a.Transport,b.Transport)&&a.LocalGeneration==b.LocalGeneration&&a.ReceiveGeneration==b.ReceiveGeneration&&a.Owner.CharacterId==b.Owner.CharacterId&&a.Owner.Connection==b.Owner.Connection&&a.Default1267==b.Default1267&&a.KillExperience==b.KillExperience;
 private bool Current(NewTrainingEquipmentClientContext? c)=>!Faulted&&authenticated is{} a&&c is not null&&SameSession(a,c)&&NewTrainingEquipmentProtocol.OwnerShape(c.Owner);
 public void Authenticate(NewTrainingEquipmentClientContext c,string policySha)
 {
  if(!NewTrainingEquipmentProtocol.AgreementShape(c.Default1267,c.KillExperience)||c.LocalGeneration<=0||c.ReceiveGeneration<=0||!NewTrainingEquipmentProtocol.OwnerShape(c.Owner)||policySha!=NewTrainingEquipmentProtocol.PolicySha256)throw new InvalidDataException("training_client_authentication");
  if(lastAuthenticated is{} prior&&(c.LocalGeneration<=prior.LocalGeneration||ReferenceEquals(c.Transport,prior.Transport)&&c.ReceiveGeneration<=prior.ReceiveGeneration))throw new InvalidDataException("training_client_new_authenticated_session_required");
  Invalidate();authenticated=lastAuthenticated=c;policy=policySha;OutcomeUnknown=false;Faulted=false;Status="未读取";
 }
 public void Invalidate()
 {
  if(flights.Values.Any(f=>f.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm))OutcomeUnknown=true;
  VerifiedSnapshot=null;authenticated=null;shown=null;IsOpen=false;Last=null;prompt=null;preparation=null;preparationSnapshot=null;flights.Clear();view=checked(view+1);
 }
 private void RetirePrompt(){prompt=null;preparation=null;preparationSnapshot=null;}
 public NewTrainingEquipmentSnapshot? Display(NewTrainingEquipmentClientContext? current)=>Current(current)&&Last is{} s&&s.Owner==current!.Owner?s:null;
 public bool CanConfirm(NewTrainingEquipmentClientContext? current)=>IsOpen&&Current(current)&&shown==current&&!Pending&&!OutcomeUnknown&&prompt is{} p&&preparation is{} f&&f.Request.Owner==current!.Owner&&Display(current) is{} s&&preparationSnapshot is{} basis&&s.StoreRevision==basis.StoreRevision&&s.AggregateSha256==basis.AggregateSha256&&Elapsed(f.At)<p.ExpiresAfterMilliseconds;
 // Explicit read-only navigation is unavailable until this exact view has settled.
 public bool CanReturnToInventory(NewTrainingEquipmentClientContext? current)=>IsOpen&&Current(current)&&shown==current&&!Pending&&!MutationPending&&!OutcomeUnknown&&prompt is null&&preparation is null&&Display(current) is not null;
 private double Elapsed(long at){try{double t=clock.GetElapsedTime(at,clock.GetTimestamp()).TotalMilliseconds;return double.IsFinite(t)&&t>=0?t:double.PositiveInfinity;}catch{return double.PositiveInfinity;}}
 private NewTrainingEquipmentRequest Issue(NewTrainingEquipmentClientContext c,NewTrainingEquipmentOperation operation,NewTrainingEquipmentAction action=NewTrainingEquipmentAction.None,long revision=-1,string sha="",Guid ticket=default,uint npc=0)
 {
  if(flights.Count>=8)throw new InvalidDataException("training_client_request_budget");
  var r=new NewTrainingEquipmentRequest(1,NewTrainingEquipmentProtocol.ModeFor(c.Default1267,c.KillExperience),checked(++sequence),c.Owner,operation,action,revision,sha,ticket,npc){Default1267=c.Default1267,KillExperience=c.KillExperience};
  if(!NewTrainingEquipmentProtocol.Shape(r,c.Default1267,c.KillExperience))throw new InvalidDataException("training_client_request_shape");
  if(operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm)VerifiedSnapshot=null;
  flights.Add(r.RequestId,new(r,c,clock.GetTimestamp(),Last,view));return r;
 }
 public NewTrainingEquipmentRequest? Open(NewTrainingEquipmentClientContext c)
 {
  if(!Current(c)||OutcomeUnknown||MutationPending)return null;
  foreach(var id in flights.Where(x=>x.Value.Request.Operation is not (NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm)).Select(x=>x.Key).ToArray())flights.Remove(id);
  RetirePrompt();Last=null;shown=c;IsOpen=true;view=checked(view+1);Status="读取服务端已确认持有与装备状态…";return Issue(c,NewTrainingEquipmentOperation.Read);
 }
 public void RetireBackgroundReads(){if(IsOpen)return;foreach(var id in flights.Where(x=>x.Value.Request.Operation==NewTrainingEquipmentOperation.Read).Select(x=>x.Key).ToArray())flights.Remove(id);}
 public NewTrainingEquipmentRequest? ReadBackground(NewTrainingEquipmentClientContext c)
 {if(!Current(c)||IsOpen||Pending||OutcomeUnknown)return null;return Issue(c,NewTrainingEquipmentOperation.Read);}
 public NewTrainingEquipmentRequest? Read(NewTrainingEquipmentClientContext c)
 {if(!IsOpen||!Current(c)||shown!=c||Pending||OutcomeUnknown)return null;RetirePrompt();Status="读取中";return Issue(c,NewTrainingEquipmentOperation.Read);}
 public bool CanPrepare(NewTrainingEquipmentClientContext? c,NewTrainingEquipmentAction action,bool claimContact)
 {
  if(!IsOpen||!Current(c)||shown!=c||Pending||OutcomeUnknown||prompt is not null||Display(c) is not{} s)return false;
  return action switch{NewTrainingEquipmentAction.Claim=>claimContact&&!s.Claimed&&s.OwnedQuantity==0&&!s.Equipped,NewTrainingEquipmentAction.Equip=>s.Claimed&&s.OwnedQuantity==1&&!s.Equipped,NewTrainingEquipmentAction.Unequip=>s.Claimed&&s.OwnedQuantity==1&&s.Equipped,_=>false};
 }
 public NewTrainingEquipmentRequest? Prepare(NewTrainingEquipmentClientContext c,NewTrainingEquipmentAction action,bool claimContact,uint npc)
 {
  if(!CanPrepare(c,action,claimContact))return null;var s=Last!;Status="核验中，尚未修改持有或装备";
  return Issue(c,NewTrainingEquipmentOperation.Prepare,action,s.StoreRevision,s.AggregateSha256,npc:action==NewTrainingEquipmentAction.Claim?npc:0);
 }
 public NewTrainingEquipmentRequest? Confirm(NewTrainingEquipmentClientContext c,long expectedView)
 {
  if(expectedView!=view||!CanConfirm(c))return null;var p=prompt!;var f=preparation!;var basis=preparationSnapshot!;RetirePrompt();Status="等待持久化确认；不自动重试";
  return Issue(c,NewTrainingEquipmentOperation.Confirm,p.Action,basis.StoreRevision,basis.AggregateSha256,p.Ticket,f.Request.NpcEntity);
 }
 public NewTrainingEquipmentRequest? Close(NewTrainingEquipmentClientContext? c,bool notify=true)
 {
  bool needed=IsOpen||prompt is not null;IsOpen=false;shown=null;RetirePrompt();view=checked(view+1);
  foreach(var id in flights.Where(x=>x.Value.Request.Operation is not (NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm)).Select(x=>x.Key).ToArray())flights.Remove(id);
  if(!needed||!notify||!Current(c)||MutationPending||OutcomeUnknown)return null;
  return Issue(c!,NewTrainingEquipmentOperation.Cancel);
 }
 public bool TransportFailed(long requestId)
 {
  if(!flights.TryGetValue(requestId,out var f))return false;
  if(f.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm){OutcomeUnknown=true;Status="结果未知；请重新连接读取，不自动重试";}
  else Status="请求未完成；请重新打开核对";
  RetirePrompt();IsOpen=false;shown=null;view=checked(view+1);return true;
 }
 public void Tick(NewTrainingEquipmentClientContext? c)
 {
  if(IsOpen&&(!Current(c)||shown!=c)){Close(c,false);Status="角色、生命或世界状态变化，旧入口已失效";}
  if(prompt is not null&&!CanConfirm(c)&&!Pending){RetirePrompt();Status="核验能力已过期；请重新读取";}
  foreach(var pair in flights.ToArray())if(Elapsed(pair.Value.At)>=30000)
  {if(pair.Value.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm){OutcomeUnknown=true;Status="提交结果未知；请重新连接读取，不自动重试";RetirePrompt();}else
   {
    flights.Remove(pair.Key);
    // A settled read is no longer "reading". Keep all existing request, owner,
    // mutation and unknown-result gates; only explain this visible read timeout.
    if(pair.Value.Request.Operation==NewTrainingEquipmentOperation.Read&&IsOpen&&pair.Value.View==view&&shown==c)
     Status="读取超时；请点击重新读取（不会自动重试）";
   }}
 }
 private void ValidateSnapshot(NewTrainingEquipmentSnapshot s,Flight f)
 {
  if(!NewTrainingEquipmentProtocol.SnapshotShape(s,f.Context.Default1267,f.Context.KillExperience)||s.PolicySha256!=policy||s.Owner!=f.Request.Owner)throw new InvalidDataException("training_client_snapshot_owner_policy");
  if(f.Before is{} before&&s.StoreRevision<before.StoreRevision)throw new InvalidDataException("training_client_root_rollback");
  if(f.Before is{} same&&s.StoreRevision==same.StoreRevision&&(s.AggregateSha256!=same.AggregateSha256||s.InventorySha256!=same.InventorySha256||s.OwnedQuantity!=same.OwnedQuantity||s.Claimed!=same.Claimed||s.Equipped!=same.Equipped||s.ClaimReceiptSha256!=same.ClaimReceiptSha256||s.LastOperationReceiptSha256!=same.LastOperationReceiptSha256||s.DamagePolicySha256!=same.DamagePolicySha256||s.BaseDamage!=same.BaseDamage||s.SourceWeaponMinimum!=same.SourceWeaponMinimum||s.SourceWeaponMaximum!=same.SourceWeaponMaximum))throw new InvalidDataException("training_client_same_root_changed");
 }
 public bool Receive(NewTrainingEquipmentReply reply,NewTrainingEquipmentClientContext? current)=>Receive(reply,current,out _);
 // Visible is a presentation result; a validated commit can arrive after the view closes.
 public bool Receive(NewTrainingEquipmentReply reply,NewTrainingEquipmentClientContext? current,out bool acceptedCommit)
 {
  acceptedCommit=false;
  if(!Current(current)||!flights.TryGetValue(reply.RequestId,out var f)||!SameSession(f.Context,current!))return false;
  // The network drain may run before the frame Tick. The same mutation deadline
  // must hold in either order; still validate and reconcile the late reply below.
  if((f.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm)&&Elapsed(f.At)>=30000)
  {OutcomeUnknown=true;RetirePrompt();}
  try{bool visible=ReceiveCore(reply,current!,f);acceptedCommit=reply.Accepted&&f.Request.Operation==NewTrainingEquipmentOperation.Confirm&&reply.Code=="committed";return visible;}catch{Faulted=true;if(f.Request.Operation is NewTrainingEquipmentOperation.Prepare or NewTrainingEquipmentOperation.Confirm)OutcomeUnknown=true;Last=null;RetirePrompt();IsOpen=false;throw;}
 }
 private bool ReceiveCore(NewTrainingEquipmentReply r,NewTrainingEquipmentClientContext c,Flight f)
 {
  if(!NewTrainingEquipmentProtocol.ReplyShape(r,f.Context.Default1267,f.Context.KillExperience))throw new InvalidDataException("training_client_reply_shape");
  flights.Remove(r.RequestId);bool visible=IsOpen&&f.View==view&&shown==c&&f.Request.Owner==c.Owner;
  if(!r.Accepted)
  {
   if(r.Prompt is not null)throw new InvalidDataException("training_client_rejected_prompt");if(r.State is{} rejected)ValidateSnapshot(rejected,f);RetirePrompt();
   if(r.Code is "Rejected:outcome_unknown" or "Rejected:closed_or_unknown")
   {OutcomeUnknown=true;Last=null;Status="服务端提交结果未知；请重新连接读取，禁止重发领取或装备";}
   else Status=NewTrainingRejectionGuidance.Describe(r.Code,OutcomeUnknown);
   return visible;
  }
  if(r.State is not{} s)throw new InvalidDataException("training_client_missing_state");ValidateSnapshot(s,f);
  string expected=f.Request.Operation switch{NewTrainingEquipmentOperation.Read=>"state",NewTrainingEquipmentOperation.Prepare=>"prepared",NewTrainingEquipmentOperation.Confirm=>"committed",_=>"cancelled"};
  if(r.Code!=expected)throw new InvalidDataException("training_client_reply_operation");
  if(f.Request.Operation==NewTrainingEquipmentOperation.Prepare)
  {
   var before=f.Before;
   bool sameRoot=s.StoreRevision==f.Request.ExpectedStoreRevision&&s.AggregateSha256==f.Request.ExpectedAggregateSha;
   bool poseSync=s.StoreRevision==f.Request.ExpectedStoreRevision+1&&s.AggregateSha256!=f.Request.ExpectedAggregateSha;
   if(r.Prompt is not{} p||p.Action!=f.Request.Action||before is null||(!sameRoot&&!poseSync)||s.InventorySha256!=before.InventorySha256||s.OwnedQuantity!=before.OwnedQuantity||s.Claimed!=before.Claimed||s.Equipped!=before.Equipped||s.ClaimReceiptSha256!=before.ClaimReceiptSha256||s.LastOperationReceiptSha256!=before.LastOperationReceiptSha256||s.DamagePolicySha256!=before.DamagePolicySha256||s.BaseDamage!=before.BaseDamage||s.SourceWeaponMinimum!=before.SourceWeaponMinimum||s.SourceWeaponMaximum!=before.SourceWeaponMaximum)throw new InvalidDataException("training_client_prepare_fence");
   // The Host may persist only its actual current pose before issuing this cap. This is not a training item commit.
   if(visible&&Elapsed(f.At)<p.ExpiresAfterMilliseconds){prompt=p;preparation=f;preparationSnapshot=s;}
  }
  else if(r.Prompt is not null)throw new InvalidDataException("training_client_unexpected_prompt");
  if(f.Request.Operation==NewTrainingEquipmentOperation.Confirm)
  {
   var b=f.Before;if(b is null||s.StoreRevision!=f.Request.ExpectedStoreRevision+1||s.AggregateSha256==f.Request.ExpectedAggregateSha||s.LastOperationReceiptSha256.Length!=64||s.LastOperationReceiptSha256==b.LastOperationReceiptSha256)throw new InvalidDataException("training_client_commit_receipt");
   bool transition=f.Request.Action switch{
    NewTrainingEquipmentAction.Claim=>!b.Claimed&&b.OwnedQuantity==0&&!b.Equipped&&s.Claimed&&s.OwnedQuantity==1&&!s.Equipped&&s.ClaimReceiptSha256.Length==64&&s.InventorySha256!=b.InventorySha256,
    NewTrainingEquipmentAction.Equip=>b.Claimed&&b.OwnedQuantity==1&&!b.Equipped&&s.Equipped&&s.ClaimReceiptSha256==b.ClaimReceiptSha256&&s.InventorySha256==b.InventorySha256,
    NewTrainingEquipmentAction.Unequip=>b.Claimed&&b.OwnedQuantity==1&&b.Equipped&&!s.Equipped&&s.ClaimReceiptSha256==b.ClaimReceiptSha256&&s.InventorySha256==b.InventorySha256,_=>false};
   if(!transition)throw new InvalidDataException("training_client_commit_conservation");
   // Once unknown, this session stays write-locked even after a late valid receipt.
  }
  if(!OutcomeUnknown&&!MutationPending&&NewTrainingEquipmentAppearanceState.SameEntry(f.Context,c)&&s.Owner.WorldRevision<=c.Owner.WorldRevision)
   VerifiedSnapshot=new(checked(++verifiedSequence),f.Context,f.Request.Operation,s);
  if(f.Request.Owner==c.Owner&&(Last is null||s.StoreRevision>=Last.StoreRevision))Last=s;
  Status=OutcomeUnknown?"已收到迟到回执；仍须重新连接读取最终状态，本会话禁止重发":f.Request.Operation==NewTrainingEquipmentOperation.Prepare?(CanConfirm(c)?"核验已通过（可能已保存当前位置，不是领取或装备）；请及时确认，到期后需重新读取":"核验回复已失效；请重新读取后再核验"):f.Request.Operation==NewTrainingEquipmentOperation.Confirm?(f.Request.Action switch{
   NewTrainingEquipmentAction.Claim=>"水火棍已领取并保存；尚未装备。",
   NewTrainingEquipmentAction.Equip=>"已装备这件水火棍并保存；总持有仍为1。",
   NewTrainingEquipmentAction.Unequip=>"已卸下水火棍并保存；总持有仍为1。",
   _=>throw new InvalidDataException("training_client_confirm_action")})+"攻击输入与最终伤害以服务端确认为准，可能未命中。":"服务端已确认（不是实时属性）";
  return visible;
 }
}
