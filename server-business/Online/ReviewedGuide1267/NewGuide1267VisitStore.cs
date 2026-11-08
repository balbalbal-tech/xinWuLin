using System.Text.Json;
using System.Text.Json.Serialization;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Independent three-record live visit journal. Reads real entered-world authority;
// does not modify its XP, position, level, inventory or legacy task deployment.
internal sealed class NewGuide1267VisitStore:G.ITrustedWorld,G.IQuestJournal,G.IGuideRootProofAuthority,G.IConfirmedDeathReader,G.IMonotonicClock,IDisposable
{
 internal const string Profile="NEW-guide1267-live-visit-only-v1-20261108";
 sealed record Entry(int Version,string Profile,string BindingIdentity,string SourceRoot,long SourceRevision,string PreviousIdentity,G.QuestTransaction Transaction,string Identity);
 readonly NewConfiguredManualLevelWorldSave source;readonly NewConfiguredManualLevelCombatSession combat;readonly NewConfiguredWorldCatalog catalog;readonly NewGuide1267SourceBinding binding;readonly S.CombatQuestSnapshot expected;readonly string sourceBodyIdentity;readonly object owner;readonly string directory;readonly FileStream lease;
 G.Aggregate? acknowledged;Entry? publishedVisit;string previous="";int count,page;bool faulted,disposed;
 NewGuide1267VisitStore(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,NewConfiguredWorldCatalog catalog,FileStream lease)
 {this.directory=directory;this.binding=binding;this.source=source;this.combat=combat;this.catalog=catalog;this.lease=lease;expected=source.Aggregate.Read();sourceBodyIdentity=G.Policy.Hash(expected);owner=source.OwnerLease!;}
 internal static NewGuide1267VisitStore Create(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,NewConfiguredWorldCatalog catalog)
 {
  RequireOwner(source,combat);var actual=source.Aggregate.Read();var q=binding.Require(1267).Quest;
  if(!source.Aggregate.IsTrainingDamageProfile||actual.DerivedLevel<q.MinLevel||actual.PlayerLife is not{Hp:>0})throw Bad("actual_source_level_and_life");
  if(!Path.IsPathFullyQualified(directory))throw Bad("absolute_directory");D.EnsureSupportedRoot(directory);if(Directory.Exists(directory)||File.Exists(directory))throw Bad("fresh_directory_required");
  D.PrepareNewDirectory(directory);D.SyncDirectory(Path.GetDirectoryName(directory)!);var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  try{if(Directory.EnumerateFileSystemEntries(directory).Any(p=>Path.GetFileName(p)!="owner.lease"))throw Bad("creation_race");return new(directory,binding,source,combat,catalog,lease);}catch{lease.Dispose();throw;}
 }
 static void RequireOwner(NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {var root=source.Aggregate.Read();if(combat.IsFaulted||source.OwnerLease is null||root.ConnectionGeneration!=source.ConnectionGeneration||!source.Aggregate.IsCurrentMapOwner(source.OwnerLease,combat.TalkFamilyOwnedJournal,root.CharacterId,root.ConnectionGeneration,(uint)root.Position.MapId,root.Position.MapEpoch))throw Bad("actual_map_owner");}
 static G.WorldContext Project(S.CombatQuestSnapshot r)=>new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);
 S.CombatQuestSnapshot Current()
 {
  ObjectDisposedException.ThrowIf(disposed,this);if(faulted)throw Bad("faulted");RequireOwner(source,combat);var actual=source.Aggregate.Read();
  if(!ReferenceEquals(owner,source.OwnerLease))throw Bad("source_owner_changed");
  if(count<2){if(actual.AggregateSha256!=expected.AggregateSha256)throw Bad("accept_source_root_changed");}
  else if(actual.StoreRevision<expected.StoreRevision||actual.Position.Revision<expected.Position.Revision||actual.Position.MapId!=expected.Position.MapId||actual.Position.MapEpoch!=expected.Position.MapEpoch||G.Policy.Hash(actual with{StoreRevision=expected.StoreRevision,AggregateSha256=expected.AggregateSha256,Position=expected.Position})!=sourceBodyIdentity)throw Bad("only_real_source_pose_may_change");
  return actual;
 }
 public G.WorldContext Read()=>Project(Current());
 bool Contact(){var n=binding.Require(1267).Publisher;var p=Current().Position;return p.MapId==n.Identity.MapId&&Math.Pow(p.X-n.X,2)+Math.Pow(p.Y-n.Y,2)+Math.Pow(p.Z-n.Z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,n.X,n.Z);}
 public bool IsContact(G.NpcIdentity npc){Current();return npc==binding.Require(1267).Publisher.Identity&&page==binding.Require(1267).AcceptancePages.Length&&Contact();}
 // Host must route explicit sequential page ACKs here under its serialized gate.
 internal void AcknowledgePage(int index,uint group,uint dialogue,string textIdentity)
 {Current();var pages=binding.Require(1267).AcceptancePages;if(count!=1||page!=index||page>=pages.Length||!Contact())throw Bad("page_scope_contact_or_order");var p=pages[page];if(group!=p.GroupId||dialogue!=p.DialogueId||textIdentity!=p.TextIdentity)throw Bad("source_page_identity");page++;}
 public long LatestSequence{get{Current();return expected.StoreRevision;}}
 public long Milliseconds=>Environment.TickCount64;
 public bool TryRead(object opaqueServerDeath,out G.ConfirmedDeath? death){death=null;return false;}
 public G.JournalAck Commit(G.QuestTransaction tx)
 {
  var actual=Current();if(count>=3)return new(G.CommitStatus.Rejected,"","");
  if(count==0)G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,tx,Project(expected));
  else if(count==1){if(acknowledged is null||!IsContact(binding.Require(1267).Publisher.Identity))return new(G.CommitStatus.Rejected,"","");G.GuideOnly1267AcceptRecovery.Transaction(binding.Deployment,acknowledged,tx,Project(expected),expected.StoreRevision);}
  else G.GuideOnly1267VisitRecovery.Transaction(binding.Deployment,acknowledged!,tx,Observation(actual),this);
  var entry=new Entry(1,Profile,binding.Identity,actual.AggregateSha256,actual.StoreRevision,previous,tx,"");entry=entry with{Identity=G.Policy.Hash(entry)};
  try{string name=$"{count:D2}.json",pending=Path.Combine(directory,name+".pending");using(var stream=D.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){stream.Write(JsonSerializer.SerializeToUtf8Bytes(entry));stream.Flush(true);}D.MoveNoReplace(pending,Path.Combine(directory,name));D.SyncDirectory(directory);if(Current().AggregateSha256!=actual.AggregateSha256)throw Bad("source_changed_during_publication");}
  catch{faulted=true;throw;}
  acknowledged=tx.After;previous=entry.Identity;count++;if(count==3)publishedVisit=entry;return new(G.CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
 }
 // Read back the acknowledged publication under the same live owner. This is
 // deliberately NOT a cold recovery API accepting copied source snapshots.
 internal G.Aggregate ReadPublishedVisit()
 {
  var actual=Current();var entry=publishedVisit??throw Bad("visit_not_published");if(count!=3||entry.SourceRoot!=actual.AggregateSha256||entry.SourceRevision!=actual.StoreRevision)throw Bad("published_visit_source_changed");
  using var stream=D.OpenFile(Path.Combine(directory,"02.json"),FileMode.Open,FileAccess.Read,FileShare.Read);if(stream.Length is <1 or >32768)throw Bad("entry_budget");byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);
  if(!bytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(entry)))throw Bad("published_bytes_changed");return acknowledged!;
 }
 static G.GuideRootObservation Observation(S.CombatQuestSnapshot r)=>new(Project(r),r.StoreRevision,r.AggregateSha256,r.Position.X,r.Position.Y,r.Position.Z);
 public G.GuideRootObservation ReadCurrent()=>Observation(Current());
 public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string sourceIdentity,G.GuideSourceTarget target)
 {
  var actual=Current();var q=binding.Require(1267).Quest;
  if(count!=2||acknowledged is null||acknowledged.Quests.Length!=1||quest!=1267||sourceIdentity!=q.SourceSha256||target!=q.Guide||root!=Observation(actual))throw Bad("actual_active_source_root");
  var state=acknowledged.Quests[0];if(state.QuestId!=1267||state.InstanceId!=instance||state.SourceSha256!=q.SourceSha256||state.Phase!=G.QuestPhase.Active||state.Progress!=0||!acknowledged.Rewards.IsEmpty||!acknowledged.GuideVisits.IsEmpty)throw Bad("actual_active_instance");
 }
 public void RequireDirectPreviousRoot(G.GuideRootObservation observed)
 {if(observed!=Observation(Current()))throw Bad("direct_current_source_root_required");}
 public void Dispose(){if(disposed)return;disposed=true;lease.Dispose();}
 static InvalidDataException Bad(string reason)=>new("guide1267_visit_store_"+reason);
}
