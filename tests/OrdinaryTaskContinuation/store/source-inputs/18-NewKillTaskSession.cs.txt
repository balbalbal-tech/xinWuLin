using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Inactive server-only seam. No packet handler is registered. A future adapter MUST use the existing same-root Store lease,
// held root observation + GenericRootCapability + CAS, and actual roster/native
// contact. These booleans are trusted provider reports, NOT authentication proofs.
// Read must expose only actual committed-death reconciliation from the Store.
// This file neither creates a QuestEngine nor opens a store/second XP ledger;
// it cannot credit deaths, receive death IDs, or manufacture progress from UI.
internal sealed record NewKillTaskObservation(G.WorldContext World,G.Aggregate Generic,long RootRevision,string RootSha256,long RootExperience,bool OwnerCurrent,bool CompleteRosterAcknowledged);
internal sealed record NewKillTaskCommit(string Status,NewKillTaskObservation? Acknowledged,string? ReceiptId,bool PersistenceAcknowledged);
internal interface INewKillTaskCommittedMapView{bool AdmitsPriorCommittedScope(NewKillTaskObservation observed);}
internal interface INewKillTaskBackend
{
 NewKillTaskObservation Read();
 bool IsCurrentNpcContact(NewKillTaskObservation observed,NewKillTaskNpc source,long generation);
 object Prepare(NewKillTaskObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc);
 NewKillTaskCommit Confirm(NewKillTaskObservation observed,object exactPreparedCapability);
 void CancelContact();
}

internal sealed class NewKillTaskSession:IDisposable
{
 private sealed record Capability(uint QuestId,long RequestId,NewKillTaskScope Scope,G.ActionKind Action,string Token,long Expires,object Core);
 private readonly object gate;private readonly NewKillTaskBinding binding;private readonly INewKillTaskBackend backend;private readonly G.IMonotonicClock clock;
 private readonly string character;private readonly long connection,epoch;private readonly uint map;
 private long highestRequest,lastClock;private bool busy,disposed,faulted;private Capability? pending;
 internal NewKillTaskSession(object hostGate,NewKillTaskBinding source,INewKillTaskBackend trustedBackend,G.IMonotonicClock time)
 {
  gate=hostGate??throw new ArgumentNullException(nameof(hostGate));binding=source??throw new ArgumentNullException(nameof(source));backend=trustedBackend??throw new ArgumentNullException(nameof(trustedBackend));clock=time??throw new ArgumentNullException(nameof(time));
  lock(gate){var o=backend.Read();ValidateObservation(o);character=o.World.CharacterId;connection=o.World.Connection;map=o.World.MapId;epoch=o.World.Epoch;}
 }
 internal bool HasPending{get{lock(gate)return pending is not null;}}
 internal bool Faulted{get{lock(gate)return faulted;}}
 internal NewKillTaskReply Handle(NewKillTaskRequest request)
 {
  lock(gate)
  {
   if(busy)throw new InvalidOperationException("kill_task_reentrant");busy=true;
   try
   {
    if(disposed||faulted)throw new InvalidOperationException("kill_task_retired_or_faulted");
    if(!NewConfiguredKillTask.RequestShape(request))throw new InvalidDataException("kill_task_request_shape");
    NewKillTaskObservation o;NewKillTaskDefinition definition;NewKillTaskNpc npc;
    try
    {
     if(request.BindingIdentity!=binding.Identity)throw Bad("binding");definition=binding.Get(request.QuestId);o=Current();
     if(request.RequestId<=highestRequest)throw Bad("request_replay");
     var identity=new G.NpcIdentity(request.Scope.EntityId,request.Scope.SpawnId,request.Scope.PrototypeId,request.Scope.MapId,request.Scope.SourceSha256);npc=binding.RequireSourceNpc(request.QuestId,identity);
     RequireScope(request.Scope,o,npc,request.Operation==NewKillTaskOperation.Inspect);G.RecoveryRules.Eligible(definition.Quest,o.World,o.Generic);
     // Only a current, eligible, exact-owner request advances this session sequence.
     highestRequest=request.RequestId;
    }
    catch(Exception e)when(e is InvalidOperationException or InvalidDataException){return Rejected(request,e.Message);}
    try
    {
     if(request.Operation==NewKillTaskOperation.Cancel)
     {
      var active=pending;if(active is not null&&active.QuestId==request.QuestId&&active.RequestId<=request.CancelThroughRequestId)Retire();
      return Reply(request,"Cancelled","contact_cancelled",o,npc);
     }
     if(request.Operation==NewKillTaskOperation.Inspect)
     {
      var old=o.Generic.Quests.SingleOrDefault(x=>x.QuestId==request.QuestId);G.ActionKind? action=old is null&&npc==definition.Publisher?G.ActionKind.Accept:old?.Phase==G.QuestPhase.Ready&&npc==definition.Verifier?G.ActionKind.Submit:null;
      Retire();if(action is null)return Reply(request,"Snapshot","no_action",o,npc);
      object core=backend.Prepare(o,request.QuestId,action.Value,npc.Identity)??throw Bad("null_backend_capability");
      var captured=Scope(request.QuestId,o,npc,request.Scope.Generation);RequireScope(captured,Current(),npc);pending=new(request.QuestId,request.RequestId,captured,action.Value,Token(),checked(Now()+NewConfiguredKillTask.LifetimeMilliseconds),core);
      return Reply(request,"Capability","contact_prepared",o,npc,capability:new(request.QuestId,action.Value.ToString(),pending.Token,NewConfiguredKillTask.LifetimeMilliseconds));
     }
     if(request.Operation==NewKillTaskOperation.Execute)
     {
      var c=pending;pending=null;
      if(c is null||c.QuestId!=request.QuestId||c.Scope!=request.Scope||c.Action.ToString()!=request.Action||c.Token!=request.Token||Now()>=c.Expires)throw Bad("capability_fence");
      return Confirm(request,c,o,npc);
     }
     throw Bad("unsupported_operation");
    }
    catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException)
    {Retire();return Rejected(request,e.Message);}
   }
   finally{busy=false;}
  }
 }
 private NewKillTaskReply Confirm(NewKillTaskRequest r,Capability c,NewKillTaskObservation before,NewKillTaskNpc npc)
 {
  pending=null;RequireScope(c.Scope,Current(),npc);NewKillTaskCommit result;
  try{result=backend.Confirm(before,c.Core);}catch{faulted=true;return Rejected(r,"outcome_unknown_locked");}
  if(result is null||result.Status=="OutcomeUnknown"){faulted=true;return Rejected(r,"outcome_unknown_locked");}
  if(result.Status!="Applied")return Rejected(r,"commit_rejected");
  var after=result.Acknowledged;
  if(!result.PersistenceAcknowledged||after is null){faulted=true;return Rejected(r,"unacknowledged_locked");}
  try
  {
   ValidateObservation(after);var reread=Current();
   if(after.World!=before.World||after.RootRevision!=checked(before.RootRevision+1)||after.Generic.Revision!=checked(before.Generic.Revision+1)||after.RootSha256==before.RootSha256||after.RootRevision!=reread.RootRevision||after.RootSha256!=reread.RootSha256||G.Policy.Hash(after.Generic)!=G.Policy.Hash(reread.Generic)||after.RootExperience!=reread.RootExperience)throw Bad("commit_scope_or_readback");
   var state=after.Generic.Quests.Single(x=>x.QuestId==r.QuestId);var expected=c.Action==G.ActionKind.Accept?G.QuestPhase.Active:G.QuestPhase.Completed;
   if(state.Phase!=expected||state.Progress!=(c.Action==G.ActionKind.Accept?0:binding.Get(r.QuestId).Quest.TargetCount)||state.SourceSha256!=binding.Get(r.QuestId).Quest.SourceSha256)throw Bad("commit_quest");
   if(!after.Generic.Deaths.SequenceEqual(before.Generic.Deaths)||
      !after.Generic.Quests.Where(x=>x.QuestId!=r.QuestId).SequenceEqual(before.Generic.Quests.Where(x=>x.QuestId!=r.QuestId))||
      after.Generic.Rewards.Count(x=>x.QuestId==r.QuestId)!=(c.Action==G.ActionKind.Submit?1:0)||
      !after.Generic.Rewards.Where(x=>x.QuestId!=r.QuestId).SequenceEqual(before.Generic.Rewards.Where(x=>x.QuestId!=r.QuestId)))throw Bad("unrelated_partition_or_duplicate_reward");
   long delta=c.Action==G.ActionKind.Submit?binding.Get(r.QuestId).Quest.Experience:0;
   if(after.Generic.TotalEarned-before.Generic.TotalEarned!=delta||after.RootExperience-before.RootExperience!=delta)throw Bad("same_root_reward_delta");
   if(c.Action==G.ActionKind.Submit&&(result.ReceiptId is null||!after.Generic.Rewards.Any(x=>x.QuestId==r.QuestId&&x.InstanceId==state.InstanceId&&x.ReceiptId==result.ReceiptId&&x.Experience==delta&&x.SourceSha256==binding.Get(r.QuestId).Quest.SourceSha256)))throw Bad("reward_receipt");
   return Reply(r,"Committed",c.Action.ToString(),after,npc,persisted:true);
  }
  catch{faulted=true;return Rejected(r,"commit_readback_unknown_locked");}
 }
 private NewKillTaskReply Reply(NewKillTaskRequest r,string status,string code,NewKillTaskObservation o,NewKillTaskNpc npc,NewKillTaskCapability? capability=null,bool persisted=false)
 {
  var definition=binding.Get(r.QuestId);var q=o.Generic.Quests.SingleOrDefault(x=>x.QuestId==r.QuestId);var receipt=o.Generic.Rewards.SingleOrDefault(x=>x.QuestId==r.QuestId);
  var reply=new NewKillTaskReply(1,NewConfiguredKillTask.Mode,binding.Identity,r.QuestId,r.RequestId,status,code,Scope(r.QuestId,o,npc,r.Scope.Generation),
   new(r.QuestId,q?.Phase.ToString()??"NotAccepted","Kill",0,definition.TargetPrototypeId,definition.Quest.TargetCount,q?.Progress??0,o.Generic.TotalEarned,o.RootExperience,o.World.Level,o.World.Career,receipt?.ReceiptId??""),capability,persisted);
  if(!NewConfiguredKillTask.ReplyShape(reply))throw Bad("trusted_snapshot_shape");return reply;
 }
 private NewKillTaskReply Rejected(NewKillTaskRequest r,string code)=>new(1,NewConfiguredKillTask.Mode,binding.Identity,r.QuestId,r.RequestId,"Rejected",code.Length>160?code[..160]:code);
 private NewKillTaskObservation Current(){try{var o=backend.Read();ValidateObservation(o);if(o.World.CharacterId!=character||o.World.Connection!=connection||o.World.MapId!=map||o.World.Epoch!=epoch)throw Bad("entry_owner_retired");return o;}catch{Retire();throw;}}
 private void ValidateObservation(NewKillTaskObservation o)
 {if(o is null||o.World is null||o.Generic is null||!o.OwnerCurrent||!o.CompleteRosterAcknowledged||!o.World.Alive||o.RootRevision<0||!NewConfiguredKillTask.Hex(o.RootSha256,64)||o.RootExperience<0||o.Generic.CharacterId!=o.World.CharacterId||o.Generic.DeploymentSha256!=binding.Deployment.Sha256||o.Generic.World.Connection!=o.World.Connection||!((o.Generic.World.MapId==o.World.MapId&&o.Generic.World.Epoch==o.World.Epoch&&o.Generic.World.PoseRevision<=o.World.PoseRevision)||(backend is INewKillTaskCommittedMapView proof&&proof.AdmitsPriorCommittedScope(o))))throw Bad("unacknowledged_or_dead_owner");G.RecoveryRules.World(o.World);}
 private void RequireScope(NewKillTaskScope s,NewKillTaskObservation o,NewKillTaskNpc npc,bool captureRoot=false)
 {var expected=Scope(s.QuestId,o,npc,s.Generation);var compared=captureRoot&&s.RootRevision==-1&&s.RootSha256==""?s with{RootRevision=o.RootRevision,RootSha256=o.RootSha256}:s;if(compared!=expected||!backend.IsCurrentNpcContact(o,npc,s.Generation))throw Bad("current_source_contact_scope");}
 private static NewKillTaskScope Scope(uint id,NewKillTaskObservation o,NewKillTaskNpc n,long generation)=>new(id,o.World.CharacterId,o.World.Connection,o.World.MapId,o.World.Epoch,o.World.PoseRevision,checked((uint)n.Identity.EntityId),n.Identity.SpawnId,n.Identity.PrototypeId,generation,n.Identity.SourceSha256,o.RootRevision,o.RootSha256);
 private long Now(){long n=clock.Milliseconds;if(n<0||n<lastClock)throw Bad("clock_regression");lastClock=n;return n;}
 private static string Token()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 private static InvalidOperationException Bad(string code)=>new("kill_task_"+code);
 private void Retire(){pending=null;backend.CancelContact();}
 // Only after another typed session successfully replaced the shared core contact.
 internal void RetirePresentationOnly(){lock(gate){if(busy)throw Bad("reentrant");pending=null;}}
 internal void Invalidate(){lock(gate){if(busy)throw Bad("reentrant");Retire();}}
 public void Dispose(){lock(gate){if(disposed)return;if(busy)throw Bad("reentrant");Retire();disposed=true;}}
}
