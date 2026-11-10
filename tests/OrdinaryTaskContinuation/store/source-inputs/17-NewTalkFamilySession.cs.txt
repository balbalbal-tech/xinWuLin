using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Server-only seam. A future adapter MUST use the existing same-root Store lease,
// held root observation + GenericRootCapability + CAS, and actual roster/native
// contact. These booleans are trusted provider reports, NOT authentication proofs.
// This file neither creates a QuestEngine nor opens a store/second XP ledger.
internal sealed record NewTalkFamilyObservation(G.WorldContext World,G.Aggregate Generic,long RootRevision,string RootSha256,long RootExperience,bool OwnerCurrent,bool CompleteRosterAcknowledged);
internal sealed record NewTalkFamilyCommit(string Status,NewTalkFamilyObservation? Acknowledged,string? ReceiptId,bool PersistenceAcknowledged);
internal interface INewTalkFamilyBackend
{
 NewTalkFamilyObservation Read();
 bool IsCurrentNpcContact(NewTalkFamilyObservation observed,NewTalkFamilyNpc source,long generation);
 object Prepare(NewTalkFamilyObservation observed,uint questId,G.ActionKind action,G.NpcIdentity npc);
 NewTalkFamilyCommit Confirm(NewTalkFamilyObservation observed,object exactPreparedCapability);
 void CancelContact();
}

// Only an actual current-map Store view may admit a persisted Generic commit
// from an earlier epoch of the SAME connection. This is not a client assertion.
internal interface INewTalkFamilyCommittedMapView
{
 bool AdmitsPriorCommittedScope(NewTalkFamilyObservation observed);
}

internal sealed class NewTalkFamilySession:IDisposable
{
 private sealed record Capability(uint QuestId,long RequestId,NewTalkFamilyScope Scope,G.ActionKind Action,string Token,long Expires,object Core);
 private sealed record Delivery(Capability Capability,string Id,int Index,string Nonce);
 private readonly object gate;private readonly NewTalkFamilyBinding binding;private readonly INewTalkFamilyBackend backend;private readonly G.IMonotonicClock clock;
 private readonly string character;private readonly long connection,epoch;private readonly uint map;
 private long highestRequest,lastClock;private bool busy,disposed,faulted;private Capability? pending;private Delivery? delivery;
 internal NewTalkFamilySession(object hostGate,NewTalkFamilyBinding source,INewTalkFamilyBackend trustedBackend,G.IMonotonicClock time)
 {
  gate=hostGate??throw new ArgumentNullException(nameof(hostGate));binding=source??throw new ArgumentNullException(nameof(source));backend=trustedBackend??throw new ArgumentNullException(nameof(trustedBackend));clock=time??throw new ArgumentNullException(nameof(time));
  lock(gate){var o=backend.Read();ValidateObservation(o);character=o.World.CharacterId;connection=o.World.Connection;map=o.World.MapId;epoch=o.World.Epoch;}
 }
 internal bool HasPending{get{lock(gate)return pending is not null||delivery is not null;}}
 internal bool Faulted{get{lock(gate)return faulted;}}
 internal NewTalkFamilyReply Handle(NewTalkFamilyRequest request)
 {
  lock(gate)
  {
   if(busy)throw new InvalidOperationException("talk_family_reentrant");busy=true;
   try
   {
    if(disposed||faulted)throw new InvalidOperationException("talk_family_retired_or_faulted");
    if(!NewConfiguredTalkFamily.RequestShape(request))throw new InvalidDataException("talk_family_request_shape");
    NewTalkFamilyObservation o;NewTalkFamilyDefinition definition;NewTalkFamilyNpc npc;
    try
    {
     if(request.BindingIdentity!=binding.Identity)throw Bad("binding");definition=binding.Get(request.QuestId);o=Current();
     if(request.RequestId<=highestRequest)throw Bad("request_replay");
     var identity=new G.NpcIdentity(request.Scope.EntityId,request.Scope.SpawnId,request.Scope.PrototypeId,request.Scope.MapId,request.Scope.SourceSha256);npc=binding.RequireSourceNpc(request.QuestId,identity);
     RequireScope(request.Scope,o,npc,request.Operation==NewTalkFamilyOperation.Inspect);G.RecoveryRules.Eligible(definition.Quest,o.World,o.Generic);
     // Only a current, eligible, exact-owner request advances this session sequence.
     highestRequest=request.RequestId;
    }
    catch(Exception e)when(e is InvalidOperationException or InvalidDataException){return Rejected(request,e.Message);}
    try
    {
     if(request.Operation==NewTalkFamilyOperation.Cancel)
     {
      var active=delivery?.Capability??pending;if(active is not null&&active.QuestId==request.QuestId&&active.RequestId<=request.CancelThroughRequestId)Retire();
      return Reply(request,"Cancelled","contact_cancelled",o,npc);
     }
     if(request.Operation==NewTalkFamilyOperation.Inspect)
     {
      var old=o.Generic.Quests.SingleOrDefault(x=>x.QuestId==request.QuestId);G.ActionKind? action=old is null&&npc==definition.Publisher?G.ActionKind.Accept:old?.Phase==G.QuestPhase.Active&&npc==definition.Verifier?G.ActionKind.Talk:old?.Phase==G.QuestPhase.Ready&&npc==definition.Verifier?G.ActionKind.Submit:null;
      Retire();if(action is null)return Reply(request,"Snapshot","no_action",o,npc);
      object core=backend.Prepare(o,request.QuestId,action.Value,npc.Identity)??throw Bad("null_backend_capability");
      var captured=Scope(request.QuestId,o,npc,request.Scope.Generation);RequireScope(captured,Current(),npc);pending=new(request.QuestId,request.RequestId,captured,action.Value,Token(),checked(Now()+NewConfiguredTalkFamily.LifetimeMilliseconds),core);
      return Reply(request,"Capability","contact_prepared",o,npc,capability:new(request.QuestId,action.Value.ToString(),pending.Token,NewConfiguredTalkFamily.LifetimeMilliseconds));
     }
     if(request.Operation==NewTalkFamilyOperation.Execute)
     {
      var c=pending;pending=null;
      if(c is null||c.QuestId!=request.QuestId||c.Scope!=request.Scope||c.Action.ToString()!=request.Action||c.Token!=request.Token||Now()>=c.Expires)throw Bad("capability_fence");
      if(c.Action!=G.ActionKind.Talk)return Confirm(request,c,o,npc);
      delivery=new(c,Guid.NewGuid().ToString("N"),0,Token());return Page(request,delivery,definition,o,npc);
     }
     var delivered=delivery;delivery=null;
     if(delivered is null)throw Bad("no_delivery");var cap=delivered.Capability;var page=definition.Pages[delivered.Index];
     if(cap.QuestId!=request.QuestId||cap.Scope!=request.Scope||request.DeliveryId!=delivered.Id||request.PageIndex!=delivered.Index||request.ConditionIndex!=page.ConditionIndex||request.GroupId!=page.GroupId||request.DialogueId!=page.DialogueId||request.CompletionNonce!=delivered.Nonce||Now()>=cap.Expires)throw Bad("page_ack_fence");
     if(delivered.Index+1<definition.Pages.Length){delivery=delivered with{Index=delivered.Index+1,Nonce=Token()};return Page(request,delivery,definition,o,npc);}
     // The final exact Quest/condition/group/page/NPC/owner ACK alone releases the
     // already prepared Core Talk capability. Text equality never authorizes it.
     return Confirm(request,cap,o,npc);
    }
    catch(Exception e)when(e is InvalidOperationException or InvalidDataException or OverflowException)
    {Retire();return Rejected(request,e.Message);}
   }
   finally{busy=false;}
  }
 }
 private NewTalkFamilyReply Confirm(NewTalkFamilyRequest r,Capability c,NewTalkFamilyObservation before,NewTalkFamilyNpc npc)
 {
  pending=null;delivery=null;RequireScope(c.Scope,Current(),npc);NewTalkFamilyCommit result;
  try{result=backend.Confirm(before,c.Core);}catch{faulted=true;return Rejected(r,"outcome_unknown_locked");}
  if(result is null||result.Status=="OutcomeUnknown"){faulted=true;return Rejected(r,"outcome_unknown_locked");}
  if(result.Status!="Applied")return Rejected(r,"commit_rejected");
  var after=result.Acknowledged;
  if(!result.PersistenceAcknowledged||after is null){faulted=true;return Rejected(r,"unacknowledged_locked");}
  try
  {
   ValidateObservation(after);var reread=Current();
   if(after.World!=before.World||after.RootRevision!=checked(before.RootRevision+1)||after.Generic.Revision!=checked(before.Generic.Revision+1)||after.RootSha256==before.RootSha256||after.RootRevision!=reread.RootRevision||after.RootSha256!=reread.RootSha256||G.Policy.Hash(after.Generic)!=G.Policy.Hash(reread.Generic)||after.RootExperience!=reread.RootExperience)throw Bad("commit_scope_or_readback");
   var state=after.Generic.Quests.Single(x=>x.QuestId==r.QuestId);var expected=c.Action==G.ActionKind.Accept?G.QuestPhase.Active:c.Action==G.ActionKind.Talk?G.QuestPhase.Ready:G.QuestPhase.Completed;
   if(state.Phase!=expected||state.SourceSha256!=binding.Get(r.QuestId).Quest.SourceSha256)throw Bad("commit_quest");
   long delta=c.Action==G.ActionKind.Submit?binding.Get(r.QuestId).Quest.Experience:0;
   if(after.Generic.TotalEarned-before.Generic.TotalEarned!=delta||after.RootExperience-before.RootExperience!=delta)throw Bad("same_root_reward_delta");
   if(c.Action==G.ActionKind.Submit&&(result.ReceiptId is null||!after.Generic.Rewards.Any(x=>x.QuestId==r.QuestId&&x.InstanceId==state.InstanceId&&x.ReceiptId==result.ReceiptId&&x.Experience==delta)))throw Bad("reward_receipt");
   return Reply(r,"Committed",c.Action.ToString(),after,npc,persisted:true);
  }
  catch{faulted=true;return Rejected(r,"commit_readback_unknown_locked");}
 }
 private NewTalkFamilyReply Page(NewTalkFamilyRequest r,Delivery d,NewTalkFamilyDefinition def,NewTalkFamilyObservation o,NewTalkFamilyNpc npc)
 {var p=def.Pages[d.Index];int remaining=checked((int)(d.Capability.Expires-Now()));if(remaining<=0)throw Bad("page_expired");return Reply(r,"Page","condition_page",o,npc,page:new(r.QuestId,d.Id,p.ConditionIndex,p.GroupId,p.DialogueId,d.Index,def.Pages.Length,p.Text,p.TextSha256,d.Nonce,remaining));}
 private NewTalkFamilyReply Reply(NewTalkFamilyRequest r,string status,string code,NewTalkFamilyObservation o,NewTalkFamilyNpc npc,NewTalkFamilyCapability? capability=null,NewTalkFamilyPage? page=null,bool persisted=false)
 {var q=o.Generic.Quests.SingleOrDefault(x=>x.QuestId==r.QuestId);var receipt=o.Generic.Rewards.SingleOrDefault(x=>x.QuestId==r.QuestId);return new(1,NewConfiguredTalkFamily.Mode,binding.Identity,r.QuestId,r.RequestId,status,code,Scope(r.QuestId,o,npc,r.Scope.Generation),new(r.QuestId,q?.Phase.ToString()??"NotAccepted",q?.Progress??0,o.Generic.TotalEarned,o.RootExperience,o.World.Level,o.World.Career,receipt?.ReceiptId??""),capability,page,persisted);}
 private NewTalkFamilyReply Rejected(NewTalkFamilyRequest r,string code)=>new(1,NewConfiguredTalkFamily.Mode,binding.Identity,r.QuestId,r.RequestId,"Rejected",code.Length>160?code[..160]:code);
 private NewTalkFamilyObservation Current(){try{var o=backend.Read();ValidateObservation(o);if(o.World.CharacterId!=character||o.World.Connection!=connection||o.World.MapId!=map||o.World.Epoch!=epoch)throw Bad("entry_owner_retired");return o;}catch{Retire();throw;}}
 private void ValidateObservation(NewTalkFamilyObservation o)
 {if(o is null||o.World is null||o.Generic is null||!o.OwnerCurrent||!o.CompleteRosterAcknowledged||!o.World.Alive||o.RootRevision<0||!NewConfiguredTalkFamily.Hex(o.RootSha256,64)||o.RootExperience<0||o.Generic.CharacterId!=o.World.CharacterId||o.Generic.DeploymentSha256!=binding.Deployment.Sha256||o.Generic.World.Connection!=o.World.Connection)throw Bad("unacknowledged_or_dead_owner");
  bool sameScope=o.Generic.World.MapId==o.World.MapId&&o.Generic.World.Epoch==o.World.Epoch&&o.Generic.World.PoseRevision<=o.World.PoseRevision;
  if(!sameScope&&(backend is not INewTalkFamilyCommittedMapView actualView||!actualView.AdmitsPriorCommittedScope(o)))throw Bad("unacknowledged_committed_map_scope");
  G.RecoveryRules.World(o.World);
 }
 private void RequireScope(NewTalkFamilyScope s,NewTalkFamilyObservation o,NewTalkFamilyNpc npc,bool captureRoot=false)
 {var expected=Scope(s.QuestId,o,npc,s.Generation);var compared=captureRoot&&s.RootRevision==-1&&s.RootSha256==""?s with{RootRevision=o.RootRevision,RootSha256=o.RootSha256}:s;if(compared!=expected||!backend.IsCurrentNpcContact(o,npc,s.Generation))throw Bad("current_source_contact_scope");}
 private static NewTalkFamilyScope Scope(uint id,NewTalkFamilyObservation o,NewTalkFamilyNpc n,long generation)=>new(id,o.World.CharacterId,o.World.Connection,o.World.MapId,o.World.Epoch,o.World.PoseRevision,checked((uint)n.Identity.EntityId),n.Identity.SpawnId,n.Identity.PrototypeId,generation,n.Identity.SourceSha256,o.RootRevision,o.RootSha256);
 private long Now(){long n=clock.Milliseconds;if(n<0||n<lastClock)throw Bad("clock_regression");lastClock=n;return n;}
 private static string Token()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 private static InvalidOperationException Bad(string code)=>new("talk_family_"+code);
 private void Retire(){pending=null;delivery=null;backend.CancelContact();}
 // Only after another typed session successfully replaced the shared core contact.
 internal void RetirePresentationOnly(){lock(gate){if(busy)throw Bad("reentrant");pending=null;delivery=null;}}
 internal void Invalidate(){lock(gate){if(busy)throw Bad("reentrant");Retire();}}
 public void Dispose(){lock(gate){if(disposed)return;if(busy)throw Bad("reentrant");Retire();disposed=true;}}
}
