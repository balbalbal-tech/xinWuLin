using XinWuLin.All31ManualLevel.Persistence;
using G=XinWuLin.GenericNewQuest;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Explicit schema22 server-side contact adapter. Possession requires an already
// authorized Store lease and actual MapJournal; no read-session elevation or wire registration.
// Host composition must serialize these methods and Store commands under its session gate.
internal sealed class NewDefault1267ContactWorld:G.ITrustedWorld,IDisposable
{
 // Reading never renews on intermediate ACK. Only the final validated page starts confirmation.
 internal const long ReadingMilliseconds=120000,ConfirmationMilliseconds=10000;
 readonly FreshCombatQuestStore store;readonly AggregateLease lease;readonly MapJournal journal;
 readonly NewConfiguredWorldCatalog catalog;readonly NewGuide1267SourceBinding binding;readonly G.IMonotonicClock clock;
 readonly string character;readonly long connection,epoch,life;readonly uint map;
 CombatQuestSnapshot? callbackRoot;CombatQuestSnapshot? contactRoot;NewGuide1267Contact? contact;NewGuide1267BoundTask? task;bool accepting,closed;int page;long issued,deadline;
 internal NewDefault1267ContactWorld(FreshCombatQuestStore store,AggregateLease lease,MapJournal journal,NewConfiguredWorldCatalog catalog,NewGuide1267SourceBinding binding,G.IMonotonicClock clock)
 {
  this.store=store;this.lease=lease;this.journal=journal;this.catalog=catalog;this.binding=binding;this.clock=clock;
  if(!store.IsDefault1267Profile)throw new InvalidOperationException("default1267_contact_profile");var root=store.Read();character=root.CharacterId;connection=root.ConnectionGeneration;epoch=root.Position.MapEpoch;map=checked((uint)root.Position.MapId);life=root.PlayerLife!.LifeSequence;_=Current();
 }
 CombatQuestSnapshot Current()
 {
  ObjectDisposedException.ThrowIf(closed,this);var root=store.Read();
  if(root.PlayerLife is not{Hp:>0}||root.PlayerLife.LifeSequence!=life||!store.IsCurrentMapOwner(lease,journal,character,connection,map,epoch)){Dispose();throw new InvalidOperationException("default1267_contact_owner");}return root;
 }
 static G.WorldContext Project(CombatQuestSnapshot r)=>new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);
 public G.WorldContext Read()=>Project(Current());
 // Refresh only outside Store commands. Store independently checks its actual
 // owner, world projection and root CAS around these non-reentrant callbacks.
 internal T Run<T>(Func<T> command)
 {
  if(callbackRoot is not null)throw new InvalidOperationException("default1267_contact_nested_command");callbackRoot=Current();try{return command();}finally{callbackRoot=null;}
 }
 CombatQuestSnapshot Callback()=>callbackRoot??throw new InvalidOperationException("default1267_contact_command_scope");
 G.WorldContext G.ITrustedWorld.Read()=>Project(Callback());
 bool G.ITrustedWorld.IsContact(G.NpcIdentity npc)=>Matches(Callback(),npc);
 bool Near(CombatQuestSnapshot root,NewGuide1267Contact n){var p=root.Position;return p.MapId==n.Identity.MapId&&Math.Pow(p.X-n.X,2)+Math.Pow(p.Y-n.Y,2)+Math.Pow(p.Z-n.Z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,n.X,n.Z);}
 internal void RequireSourceContact(uint quest,bool accept,G.NpcIdentity selected)
 {if(quest!=1267)throw new InvalidOperationException("default1267_only_quest");var root=Current();var source=binding.Require(quest);var npc=accept?source.Publisher:source.Verifier;if(root.DerivedLevel<source.Quest.MinLevel||selected!=npc.Identity||!Near(root,npc))throw new InvalidOperationException("default1267_contact_source_or_distance");}
 internal (long Issued,long Deadline) Begin(uint quest,bool accept,G.NpcIdentity selected)
 {
  Cancel();if(quest!=1267)throw new InvalidOperationException("default1267_only_quest");var root=Current();var source=binding.Require(quest);var npc=accept?source.Publisher:source.Verifier;
  var transactions=root.ReviewedGuides1267!.Transactions;var state=transactions.Length==0?null:transactions[^1].Transaction.After;var instance=state?.Quests.SingleOrDefault(q=>q.QuestId==quest);
  bool phase=accept?state is not null&&instance is null&&state.Quests.All(q=>q.Phase==G.QuestPhase.Completed)&&(quest==1267||state.Quests.Any(q=>q.QuestId==quest-1&&q.Phase==G.QuestPhase.Completed)):instance?.Phase==G.QuestPhase.Ready;
  if(!phase||root.DerivedLevel<source.Quest.MinLevel||selected!=npc.Identity||!Near(root,npc))throw new InvalidOperationException("default1267_contact_source_or_distance");
  contactRoot=root;contact=npc;task=source;accepting=accept;page=0;issued=clock.Milliseconds;deadline=checked(issued+(accept?ReadingMilliseconds:ConfirmationMilliseconds));
  return(issued,deadline);
 }
 bool Valid(CombatQuestSnapshot root,long now)=>contactRoot is not null&&contact is not null&&root.AggregateSha256==contactRoot.AggregateSha256&&root.StoreRevision==contactRoot.StoreRevision&&now>=issued&&now<deadline&&Near(root,contact);
 internal (long Issued,long Deadline) AcknowledgePage(int index,uint group,uint dialogue,string textIdentity)
 {
  var root=Current();long now=clock.Milliseconds;if(!Valid(root,now)||!accepting||task is null||page!=index||page>=task.AcceptancePages.Length){Cancel();throw new InvalidOperationException("default1267_contact_page_scope");}
  var expected=task.AcceptancePages[page];if(expected.GroupId!=group||expected.DialogueId!=dialogue||expected.TextIdentity!=textIdentity){Cancel();throw new InvalidOperationException("default1267_contact_page_identity");}page++;
  // The same captured time passed the original reading deadline. No expired page renews it.
  if(page==task.AcceptancePages.Length){issued=now;deadline=checked(now+ConfirmationMilliseconds);}
  return(issued,deadline);
 }
 public bool IsContact(G.NpcIdentity npc)
 {
  return Matches(Current(),npc);
 }
 bool Matches(CombatQuestSnapshot root,G.NpcIdentity npc){if(!Valid(root,clock.Milliseconds)){Cancel();return false;}return contact!.Identity==npc&&(!accepting||page==task!.AcceptancePages.Length);}
 internal void Cancel(){contactRoot=null;contact=null;task=null;page=0;deadline=0;}
 public void Dispose(){Cancel();closed=true;}
}
