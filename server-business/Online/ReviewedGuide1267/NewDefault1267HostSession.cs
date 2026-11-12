using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// One actual selected WorldSave, its lease and current MapJournal. Caller holds
// the existing Host gate for every method; this class owns no reader or socket.
internal sealed class NewDefault1267HostSession:IDisposable
{
 readonly NewConfiguredManualLevelWorldSave save;readonly AggregateLease lease;
 readonly NewConfiguredWorldCatalog catalog;readonly NewConfiguredNpcSourceCatalog npcs;
 readonly NewDefault1267WorldSelection selection;readonly Func<NewConfiguredWorldPosition> position;
 readonly Func<NewConfiguredPopulationSnapshot> roster;readonly Func<MapJournal> journal;
 readonly Func<bool> alive;readonly G.IMonotonicClock clock;
 readonly string character;readonly long connection;long sequence;
 NewDefault1267ContactWorld? world;bool rosterReady,attached,retiredAttachment,closed;
 long epoch,life,deadline,issued,rootRevision;string rootHash="",token="",operation="";long entity;int page;
 sealed class Clock:G.IMonotonicClock{public long Milliseconds=>Environment.TickCount64;}
 internal static NewDefault1267Agreement Agreement(NewDefault1267WorldSelection selector)=>new(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,FreshCombatQuestStore.Default1267Manifest,selector.Identity);
 internal NewDefault1267HostSession(NewConfiguredManualLevelWorldSave save,NewConfiguredWorldCatalog catalog,NewConfiguredNpcSourceCatalog npcs,Func<NewConfiguredWorldPosition> position,Func<NewConfiguredPopulationSnapshot> roster,Func<MapJournal> journal,Func<bool> alive,G.IMonotonicClock? clock=null)
 {
  this.save=save;this.catalog=catalog;this.npcs=npcs;this.position=position;this.roster=roster;this.journal=journal;this.alive=alive;this.clock=clock??new Clock();
  selection=save.Default1267Selection??throw new InvalidOperationException("default1267_selection_required");
  lease=save.OwnerLease??throw new InvalidOperationException("default1267_owner_required");
  if(!selection.Matches(save))throw new InvalidOperationException("default1267_profile");
  var r=save.Aggregate.Read();character=r.CharacterId;connection=save.ConnectionGeneration;
 }
 internal NewDefault1267Negotiation Negotiation()=>new(1,NewDefault1267Protocol.Mode,22,NewDefault1267Protocol.Profile,FreshCombatQuestStore.Default1267Manifest,selection.Identity,character,connection,position().MapEpoch);
 CombatQuestSnapshot Current()
 {
  if(closed||!alive()||save.IsFaulted||!ReferenceEquals(save.OwnerLease,lease)||!selection.Matches(save))throw new InvalidOperationException("default1267_owner_retired");
  var r=save.Aggregate.Read();if(r.CharacterId!=character||r.ConnectionGeneration!=connection)throw new InvalidOperationException("default1267_actual_owner");return r;
 }
 internal void BeginRoster()
 {
  Invalidate();rosterReady=false;if(attached)retiredAttachment=true;attached=false;world?.Dispose();world=null;
 }
 internal void CompleteRoster()
 {
  var r=Current();var p=position();var rows=roster();
  if(rows.MapEpoch!=p.MapEpoch||rows.ClientMapId!=p.ClientMapId||r.Position.MapEpoch!=p.MapEpoch||r.Position.MapId!=p.ClientMapId||!save.Aggregate.IsCurrentMapOwner(lease,journal(),character,connection,p.ClientMapId,p.MapEpoch))throw new InvalidOperationException("default1267_roster_owner");
  epoch=p.MapEpoch;life=r.PlayerLife!.LifeSequence;rosterReady=true;
  // It is valid to enter map25 before walking/travelling to map1. No attachment,
  // genesis, task or reward is made by either roster admission or a scope read.
  world=r.PlayerLife is{Hp:>0}?new(save.Aggregate,lease,journal(),catalog,selection.Reviewed,clock):null;
 }
 internal NewDefault1267RootScope Scope(bool moving)
 {
  var n=Negotiation();var r=Current();var p=position();moving|=r.Position.MapId!=p.ClientMapId||r.Position.MapEpoch!=p.MapEpoch||r.Position.Revision!=p.Revision||r.Position.X!=p.X||r.Position.Z!=p.Z;string state=!rosterReady||epoch!=position().MapEpoch?"AwaitingRosterAck":moving?"Moving":r.PlayerLife is not{Hp:>0}||r.PlayerLife.LifeSequence!=life||retiredAttachment||!attached&&r.ReviewedGuides1267!.Revision>0?"ReadOnly":"Ready";
  long now=clock.Milliseconds;if(token.Length>0&&(now<issued||now>=deadline||r.StoreRevision!=rootRevision||r.AggregateSha256!=rootHash))Invalidate();
  return new(n,state,state=="Ready"?r.StoreRevision:null,state=="Ready"?r.AggregateSha256:null);
 }
 internal void Invalidate(){token="";operation="";deadline=0;world?.Cancel();}
 void RequireRosterEntity(long selected,G.NpcIdentity expected)
 {
  var p=position();var rows=roster();var matches=rows.Entities.Where(x=>x.Entity.EntityId==selected).ToArray();
  if(rows.MapEpoch!=p.MapEpoch||rows.ClientMapId!=p.ClientMapId||matches.Length!=1)throw new InvalidOperationException("default1267_actual_roster");
  var row=matches[0];var e=row.Entity;npcs.RequireEntity(e);
  if(!row.Alive||row.Generation<=0||!e.IsNpc||e.SourceTable!="creature_spawn"||new G.NpcIdentity(e.EntityId,e.SourceId,e.PrototypeId,e.ClientMapId,e.SourceRecordSha256)!=expected)throw new InvalidOperationException("default1267_source_role");
 }
 void StartToken(string next,long selected,CombatQuestSnapshot r,(long Issued,long Deadline) window)
 {operation=next;entity=selected;issued=window.Issued;deadline=window.Deadline;rootRevision=r.StoreRevision;rootHash=r.AggregateSha256;token=NewToken();}
 static string NewToken()=>Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
 void RequireToken(NewDefault1267Request q,string expected)
 {
  long now=clock.Milliseconds;if(operation!=expected||q.EntityId!=entity||q.Token!=token||token.Length==0||now<issued||now>=deadline)throw new InvalidOperationException("default1267_expired_or_replaced_token");
 }
 NewDefault1267Reply Reply(long id,string status,string code,NewDefault1267Page? sourcePage=null)
 {
  var r=Current();var tx=r.ReviewedGuides1267!.Transactions;var state=tx.Length==0?null:tx[^1].Transaction.After;var quest=state?.Quests.SingleOrDefault(q=>q.QuestId==1267);string phase=quest?.Phase.ToString()??"NotAccepted";string receipt=state?.Rewards.SingleOrDefault(x=>x.QuestId==1267)?.ReceiptId??"";
  int remaining=0;
  if(status=="Capability")
  {long now=clock.Milliseconds;if(token.Length==0||now<issued||now>=deadline||deadline-now>NewDefault1267ContactWorld.ConfirmationMilliseconds)throw new InvalidOperationException("default1267_confirmation_expired");remaining=checked((int)(deadline-now));}
  var n=Negotiation();return new(1,n.Mode,1267,n.ManifestIdentity,n.BindingIdentity,character,connection,n.MapEpoch,id,status,code,r.StoreRevision,r.AggregateSha256,phase,quest?.Progress??0,r.TotalExperience,receipt,status=="Committed",status=="Capability"?token:"",remaining,sourcePage);
 }
 NewDefault1267Reply Page(long id)
 {var source=selection.Reviewed.Require(1267).AcceptancePages[page];return Reply(id,"Page","source_page",new(page,4,source.GroupId,source.DialogueId,source.Text,source.TextIdentity,token));}
 internal NewDefault1267Reply Handle(ReadOnlyMemory<byte> payload,bool moving)
 {
  var q=NewDefault1267Protocol.Decode(payload,Negotiation());
  if(q.RequestId<=sequence)throw new InvalidDataException("default1267_replayed_request");sequence=q.RequestId;
  try
  {
   var scope=Scope(moving);var r=Current();
   if(scope.State!="Ready"||q.RootRevision!=r.StoreRevision||q.RootSha256!=r.AggregateSha256)throw new InvalidOperationException("default1267_not_ready_or_root_cas");
   if(q.Operation=="Cancel"){Invalidate();return Reply(q.RequestId,"Cancelled","cancelled");}
   var contact=world??throw new InvalidOperationException("default1267_live_contact_required");
   var source=selection.Reviewed.Require(1267);
   bool publisher=q.EntityId==source.Publisher.Identity.EntityId;
   var selected=publisher?source.Publisher.Identity:source.Verifier.Identity;
   RequireRosterEntity(q.EntityId,selected);
   if(q.Operation=="Inspect"){Invalidate();contact.RequireSourceContact(1267,publisher,selected);return Reply(q.RequestId,"Snapshot","source_contact_verified");}
   if(q.Operation=="BeginAccept")
   {
    Invalidate();if(!publisher)throw new InvalidOperationException("default1267_publisher_required");contact.RequireSourceContact(1267,true,selected);
    if(r.ReviewedGuides1267!.Revision==0){contact.Run(()=>save.Aggregate.AttachReviewedGuide1267(lease,r,contact,clock));attached=true;}
    else if(!attached)throw new InvalidOperationException("default1267_cold_read_only");
    var window=contact.Begin(1267,true,selected);page=0;StartToken("AcceptPages",q.EntityId,Current(),window);return Page(q.RequestId);
   }
   if(q.Operation=="BeginSubmit")
   {Invalidate();if(publisher||!attached)throw new InvalidOperationException("default1267_live_verifier_required");var window=contact.Begin(1267,false,selected);StartToken("ExecuteSubmit",q.EntityId,r,window);return Reply(q.RequestId,"Capability","explicit_submit_required");}
   if(q.Operation=="Acknowledge")
   {
    RequireToken(q,"AcceptPages");if(q.PageIndex!=page)throw new InvalidOperationException("default1267_page_order");
    var sourcePage=source.AcceptancePages[page];var window=contact.AcknowledgePage(page,sourcePage.GroupId,sourcePage.DialogueId,sourcePage.TextIdentity);page++;
    if(page<4){token=NewToken();return Page(q.RequestId);}
    StartToken("ExecuteAccept",q.EntityId,r,window);return Reply(q.RequestId,"Capability","explicit_accept_required");
   }
   RequireToken(q,q.Operation);if(q.Operation is not("ExecuteAccept" or "ExecuteSubmit"))throw new InvalidOperationException("default1267_operation");
   // Consume before mutation. Unknown persistence exits the session, never retries.
   token="";var ticket=contact.Run(()=>q.Operation=="ExecuteAccept"?save.Aggregate.PrepareReviewedGuide1267(lease,r):save.Aggregate.PrepareReviewedGuide1267Submit(lease,r));
   var outcome=contact.Run(()=>save.Aggregate.ConfirmReviewedGuide1267(lease,r,ticket));Invalidate();
   if(outcome.Status=="OutcomeUnknown"||save.IsFaulted)throw new InvalidDataException("default1267_persistence_unknown");
   return Reply(q.RequestId,outcome.Status=="Applied"?"Committed":"Rejected",outcome.Status);
  }
  catch(InvalidOperationException e){Invalidate();if(save.IsFaulted)throw new InvalidDataException("default1267_persistence_unknown",e);return Reply(q.RequestId,"Rejected",e.Message);}
 }
 internal void TryCommittedVisit()
 {
  var contact=world;if(!attached||!rosterReady||retiredAttachment||contact is null)return;var r=Current();var p=position();
  if(r.PlayerLife is not{Hp:>0}||r.PlayerLife.LifeSequence!=life||r.Position.MapId!=p.ClientMapId||r.Position.MapEpoch!=p.MapEpoch||r.Position.X!=p.X||r.Position.Z!=p.Z)return;
  var task=r.ReviewedGuides1267!.Transactions.Last().Transaction.After.Quests.SingleOrDefault(q=>q.QuestId==1267);if(task?.Phase!=G.QuestPhase.Active)return;
  try
  {
   var cap=contact.Run(()=>save.Aggregate.PrepareReviewedGuide1267Visit(lease,r));
   var result=contact.Run(()=>save.Aggregate.ConfirmReviewedGuide1267Visit(lease,r,cap));
   if(result.Status=="OutcomeUnknown"||save.IsFaulted)throw new InvalidDataException("default1267_visit_unknown");
   if(result.Status=="Applied")Invalidate();
  }
  catch(InvalidOperationException){if(save.IsFaulted)throw; /* Not at the source landmark: no mutation. */}
 }
 public void Dispose(){if(closed)return;Invalidate();world?.Dispose();world=null;rosterReady=false;closed=true;}
}
