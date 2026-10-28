using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Called only under the same host gate as movement, map entry and aggregate CAS.
// Readonly NPC menus never invoke this authority. A Talk completes only through
// the last issued source page's current one-use ACK, not by showing/sending it.
internal sealed class NewGenericTalk1204Session:IDisposable,G.ITrustedWorld
{
 readonly object gate;readonly FreshCombatQuestStore store;readonly AggregateLease owner;readonly long connection;
 readonly NewGenericTalk1204SourceBinding binding;readonly NewConfiguredWorldCatalog catalog;
 readonly Func<NewConfiguredWorldPosition> position;readonly Func<NewConfiguredPopulationSnapshot> roster;readonly Func<bool> live;
 readonly G.IMonotonicClock clock;long highestRequest,ackEpoch;bool attached,disposed;CombatQuestSnapshot? observed;
 sealed record Pending(long RequestId,string Action,string Token,long Expires,NewGenericTalk1204Scope Scope,GenericRootCapability Core);
 sealed record Delivery(long RequestId,string Id,string Nonce,int Index,Pending Pending);
 Pending? pending;Delivery? delivery;
 internal NewGenericTalk1204Session(object gate,FreshCombatQuestStore store,AggregateLease owner,long connection,NewGenericTalk1204SourceBinding binding,NewConfiguredWorldCatalog catalog,Func<NewConfiguredWorldPosition> position,Func<NewConfiguredPopulationSnapshot> roster,Func<bool> live,G.IMonotonicClock? clock=null)
 {this.gate=gate;this.store=store;this.owner=owner;this.connection=connection;this.binding=binding;this.catalog=catalog;this.position=position;this.roster=roster;this.live=live;this.clock=clock??new MonotonicClock();}
 sealed class MonotonicClock:G.IMonotonicClock {public long Milliseconds=>Environment.TickCount64;}
 internal void CompleteRosterAcknowledgement()
 {
  lock(gate){var p=position();var r=roster();if(disposed||!live()||r.ClientMapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch)throw Bad("roster_ack_scope");ackEpoch=p.MapEpoch;observed=store.Read();_=Read();if(!attached){store.AttachGeneric(owner,observed,this,clock);attached=true;observed=store.Read();}}
 }
 public G.WorldContext Read()
 {
  // Never re-enter Store.Read from its authority callback. The store separately
  // compares this held root projection against its CURRENT complete root before
  // and after each callback/commit. Real server position and roster are read here.
  var s=observed??throw Bad("root_observation_required");var p=position();var r=roster();
  if(disposed||!live()||ackEpoch!=p.MapEpoch||r.ClientMapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch||s.ConnectionGeneration!=connection||s.Position.MapId!=p.ClientMapId||s.Position.MapEpoch!=p.MapEpoch||s.Position.Revision!=p.Revision||s.Position.Point.X!=p.X||s.Position.Point.Z!=p.Z||!catalog.Contains(p.ClientMapId,p.X,p.Z))throw Bad("live_root_world_fence");
  return new(s.CharacterId,connection,p.ClientMapId,p.MapEpoch,p.Revision,s.DerivedLevel,s.Quest.Genesis.CareerEnum,s.Quest.Genesis.Sect,0,0,true);
 }
 public bool IsContact(G.NpcIdentity npc)
 {
  _=Read();bool publisher=npc==binding.Publisher.Identity;if(!publisher&&npc!=binding.Verifier.Identity)return false;
  var p=position();var state=roster().Entities.SingleOrDefault(x=>x.Entity.EntityId==npc.EntityId);
  if(state is null||!state.Alive||state.Generation<1||!state.Entity.IsNpc)return false;binding.RequireActualNpc(state.Entity,publisher);
  double dx=p.X-state.Entity.X,dz=p.Z-state.Entity.Z;return dx*dx+dz*dz<=NewGenericTalk1204Protocol.ContactRangeXZ*NewGenericTalk1204Protocol.ContactRangeXZ;
 }
 internal NewGenericTalk1204Reply Handle(NewGenericTalk1204Request request)
 {
  lock(gate)
  {
   if(request is null)throw new InvalidDataException("generic1204_request_null");
   bool consumeOnFailure=false;try
   {
    if(disposed||!NewGenericTalk1204Protocol.Shape(request)||request.RequestId<=highestRequest)throw Bad("request_shape_or_replay");
    if(request.BindingIdentity!=binding.Identity||request.ConnectionGeneration!=connection)throw Bad("binding_or_connection");
    // A foreign/retired transport or map scope must not poison this session's
    // monotonic sequence. Business failures (range, nonce, expiry, root CAS)
    // remain ordered only after the complete current-session fence is admitted.
    if(!attached)throw Bad("final_roster_ack_required");
    var current=position();var currentRoster=roster();
    if(!live()||ackEpoch!=current.MapEpoch||currentRoster.ClientMapId!=current.ClientMapId||currentRoster.MapEpoch!=current.MapEpoch||request.MapId!=current.ClientMapId||request.MapEpoch!=current.MapEpoch||request.WorldRevision!=current.Revision)throw Bad("current_session_scope");
    highestRequest=request.RequestId;
    if(request.Operation==NewGenericTalk1204Operation.Cancel)
    {if(request.CancelThroughRequestId<1||request.CancelThroughRequestId>=request.RequestId||request.Action!=""||request.Token!=""||request.DeliveryId!=""||request.CompletionNonce!=""||request.PageIndex!=0)throw Bad("cancel_shape");if((pending?.RequestId??delivery?.RequestId??long.MaxValue)<=request.CancelThroughRequestId)Invalidate();return Reply(request,"Cancelled","");}
    consumeOnFailure=request.Operation is NewGenericTalk1204Operation.Execute or NewGenericTalk1204Operation.Acknowledge;
    observed=store.Read();var target=Target(request);var scope=Scope(target,observed);
    if(request.Operation==NewGenericTalk1204Operation.Inspect)
    {
     if(request.ExpectedRootRevision!=-1||request.ExpectedRootSha256!=""||request.Action!=""||request.Token!=""||request.DeliveryId!=""||request.CompletionNonce!=""||request.PageIndex!=0||request.CancelThroughRequestId!=0)throw Bad("inspect_shape");
     Invalidate();var action=NextAction(target.Entity.EntityId,observed);NewGenericTalk1204Capability? wire=null;
     if(action is not null){var core=store.PrepareGeneric(owner,observed,1204,action.Value,Npc(target));long expires=checked(clock.Milliseconds+NewGenericTalk1204Protocol.LifetimeMilliseconds);pending=new(request.RequestId,action.Value.ToString(),Token(),expires,scope,core);wire=new(pending.Action,pending.Token,Remaining(pending));}
     return Reply(request,"Snapshot","",scope,Snapshot(observed,wire));
    }
    if(request.ExpectedRootRevision!=observed.StoreRevision||request.ExpectedRootSha256!=observed.AggregateSha256)throw Bad("root_cas_scope");
    if(request.Operation==NewGenericTalk1204Operation.Execute)
    {
     var cap=pending;pending=null; // An attempted execution consumes this transport capability.
     if(request.DeliveryId!=""||request.CompletionNonce!=""||request.PageIndex!=0||request.CancelThroughRequestId!=0||cap is null||cap.Scope!=scope||request.Action!=cap.Action||!Same(cap.Token,request.Token)||Remaining(cap)<=0)throw Bad("action_capability");
     if(cap.Action==nameof(G.ActionKind.Talk)){delivery=new(request.RequestId,Token(),Token(),0,cap);return Page(request,delivery);}
     return Confirm(request,cap,target);
    }
    if(request.Operation==NewGenericTalk1204Operation.Acknowledge)
    {
     var page=delivery;delivery=null; // Wrong, duplicate or expired ACK cannot be retried as a completion.
     if(request.Action!=""||request.Token!=""||request.CancelThroughRequestId!=0||page is null||page.Pending.Scope!=scope||request.DeliveryId!=page.Id||request.PageIndex!=page.Index||!Same(page.Nonce,request.CompletionNonce)||Remaining(page.Pending)<=0)throw Bad("last_page_ack");
     if(page.Index+1<binding.Pages.Length){delivery=page with{Index=page.Index+1,Nonce=Token()};return Page(request,delivery);}
     return Confirm(request,page.Pending,target);
    }
    throw Bad("operation");
   }
   catch(InvalidOperationException e)
   {if(consumeOnFailure&&attached&&!disposed&&!store.IsFaulted)Invalidate();return Reply(request,"Rejected",e.Message);}
  }
 }
 NewGenericTalk1204Reply Confirm(NewGenericTalk1204Request r,Pending cap,NewConfiguredEntityState target)
 {
  var result=store.ConfirmGeneric(owner,observed!,cap.Core);
  if(result.Status!="Applied"||store.IsFaulted)return Reply(r,result.Status,"root_commit_not_acknowledged");
  observed=store.Read();return Reply(r,"Committed","",Scope(target,observed),Snapshot(observed,null),acknowledged:true);
 }
 NewGenericTalk1204Reply Page(NewGenericTalk1204Request r,Delivery d)
 {var p=binding.Pages[d.Index];return Reply(r,"PageIssued","",d.Pending.Scope,page:new(d.Id,p.GroupId,p.DialogueId,d.Index,binding.Pages.Length,p.Text,p.TextSha256,d.Nonce,Remaining(d.Pending)));}
 NewConfiguredEntityState Target(NewGenericTalk1204Request r)
 {
  _=Read();var p=position();var target=roster().Entities.SingleOrDefault(x=>x.Entity.EntityId==r.EntityId)??throw Bad("actual_npc_required");var e=target.Entity;
  if(r.MapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch||r.WorldRevision!=p.Revision||r.SpawnId!=e.SourceId||r.PrototypeId!=e.PrototypeId||r.Generation!=target.Generation||r.SourceSha256!=e.SourceRecordSha256||!IsContact(Npc(target)))throw Bad("source_contact_scope");return target;
 }
 // Host may stop a path/synchronize its live pose only AFTER this non-mutating
 // current source/contact check. A distant, replayed or foreign request does not
 // clear movement. No capability or root write is issued by this precheck.
 internal bool MayFreezeFor(NewGenericTalk1204Request r)
 {
  lock(gate)
  {
   if(disposed||!attached||!live()||!NewGenericTalk1204Protocol.Shape(r)||r.RequestId<=highestRequest||r.BindingIdentity!=binding.Identity||r.ConnectionGeneration!=connection||r.Operation==NewGenericTalk1204Operation.Cancel)return false;
   var p=position();var rows=roster();if(ackEpoch!=p.MapEpoch||rows.ClientMapId!=p.ClientMapId||rows.MapEpoch!=p.MapEpoch||r.MapId!=p.ClientMapId||r.MapEpoch!=p.MapEpoch||r.WorldRevision!=p.Revision||!catalog.Contains(p.ClientMapId,p.X,p.Z))return false;
   var target=rows.Entities.SingleOrDefault(x=>x.Entity.EntityId==r.EntityId);if(target is null||!target.Alive||target.Generation!=r.Generation)return false;var e=target.Entity;
   bool publisher=e.EntityId==binding.Publisher.Identity.EntityId;if(!publisher&&e.EntityId!=binding.Verifier.Identity.EntityId)return false;
   binding.RequireActualNpc(e,publisher);double dx=p.X-e.X,dz=p.Z-e.Z;
   if(e.SourceId!=r.SpawnId||e.PrototypeId!=r.PrototypeId||e.SourceRecordSha256!=r.SourceSha256||dx*dx+dz*dz>NewGenericTalk1204Protocol.ContactRangeXZ*NewGenericTalk1204Protocol.ContactRangeXZ)return false;
   if(r.Operation==NewGenericTalk1204Operation.Inspect)return r.ExpectedRootRevision==-1&&r.ExpectedRootSha256==""&&r.Action==""&&r.Token==""&&r.DeliveryId==""&&r.CompletionNonce==""&&r.PageIndex==0&&r.CancelThroughRequestId==0;
   var root=store.Read();if(root.StoreRevision!=r.ExpectedRootRevision||root.AggregateSha256!=r.ExpectedRootSha256||root.Position.MapId!=p.ClientMapId||root.Position.MapEpoch!=p.MapEpoch||root.Position.Revision!=p.Revision||root.Position.Point.X!=p.X||root.Position.Point.Z!=p.Z)return false;
   if(r.Operation==NewGenericTalk1204Operation.Execute)return pending is{} cap&&cap.Scope==Scope(target,root)&&cap.Action==r.Action&&Same(cap.Token,r.Token)&&Remaining(cap)>0&&r.DeliveryId==""&&r.CompletionNonce==""&&r.PageIndex==0&&r.CancelThroughRequestId==0;
   return r.Operation==NewGenericTalk1204Operation.Acknowledge&&delivery is{} d&&d.Pending.Scope==Scope(target,root)&&d.Id==r.DeliveryId&&d.Index==r.PageIndex&&Same(d.Nonce,r.CompletionNonce)&&Remaining(d.Pending)>0&&r.Action==""&&r.Token==""&&r.CancelThroughRequestId==0;
  }
 }
 static G.NpcIdentity Npc(NewConfiguredEntityState target){var e=target.Entity;return new(e.EntityId,e.SourceId,e.PrototypeId,e.ClientMapId,e.SourceRecordSha256);}
 G.ActionKind? NextAction(uint entity,CombatQuestSnapshot s)
 {var q=s.GenericRoot?.Transaction.After.Quests.SingleOrDefault(q=>q.QuestId==1204);return q is null?entity==binding.Publisher.Identity.EntityId?G.ActionKind.Accept:null:entity!=binding.Verifier.Identity.EntityId?null:q.Phase==G.QuestPhase.Active?G.ActionKind.Talk:q.Phase==G.QuestPhase.Ready?G.ActionKind.Submit:null;}
 NewGenericTalk1204Scope Scope(NewConfiguredEntityState target,CombatQuestSnapshot s)
 {var e=target.Entity;var p=position();return new(s.CharacterId,connection,p.ClientMapId,p.MapEpoch,p.Revision,e.EntityId,e.SourceId,e.PrototypeId,target.Generation,e.SourceRecordSha256,s.StoreRevision,s.AggregateSha256);}
 static NewGenericTalk1204Snapshot Snapshot(CombatQuestSnapshot s,NewGenericTalk1204Capability? cap)
 {var a=s.GenericRoot?.Transaction.After;var q=a?.Quests.SingleOrDefault(x=>x.QuestId==1204);return new(q?.Phase.ToString()??"NotAccepted",q?.Progress??0,a?.TotalEarned??0,s.TotalExperience,s.DerivedLevel,s.Quest.Genesis.CareerEnum,cap,a?.Rewards.SingleOrDefault(x=>x.QuestId==1204)?.ReceiptId);}
 NewGenericTalk1204Reply Reply(NewGenericTalk1204Request r,string status,string code,NewGenericTalk1204Scope? scope=null,NewGenericTalk1204Snapshot? snapshot=null,NewGenericTalk1204DeliveredPage? page=null,bool acknowledged=false)=>new(1,NewGenericTalk1204Protocol.Mode,binding.Identity,r.RequestId,1204,status,code,scope,snapshot,page,acknowledged);
 int Remaining(Pending p)=>(int)Math.Clamp(p.Expires-clock.Milliseconds,0,NewGenericTalk1204Protocol.LifetimeMilliseconds);
 static string Token()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 static bool Same(string a,string b)=>b is not null&&a.Length==b.Length&&CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(a),Encoding.ASCII.GetBytes(b));
 static InvalidOperationException Bad(string code)=>new("generic1204_"+code);
 internal void Invalidate(){lock(gate){pending=null;delivery=null;if(attached&&!disposed&&live()&&!store.IsFaulted)store.CancelGeneric(owner);}}
 internal void BeginRoster(){lock(gate){Invalidate();ackEpoch=0;}}
 public void Dispose(){lock(gate){if(disposed)return;Invalidate();disposed=true;ackEpoch=0;}}
}
