using System.Text.Json;
using System.Text.Json.Serialization;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Independent two-record acceptance journal. Reads real entered-world authority;
// does not modify its XP, position, level, inventory or legacy task deployment.
internal sealed class NewGuide1267AcceptStore:G.ITrustedWorld,G.IQuestJournal,G.IGuideRootProofAuthority,G.IConfirmedDeathReader,G.IMonotonicClock,IDisposable
{
 internal const string Profile="NEW-guide1267-source-accept-only-v1-20261108";
 sealed record Entry(int Version,string Profile,string BindingIdentity,string SourceRoot,long SourceRevision,string PreviousIdentity,G.QuestTransaction Transaction,string Identity);
 readonly NewConfiguredManualLevelWorldSave source;readonly NewConfiguredManualLevelCombatSession combat;readonly NewConfiguredWorldCatalog catalog;readonly NewGuide1267SourceBinding binding;readonly S.CombatQuestSnapshot expected;readonly object owner;readonly string directory;readonly FileStream lease;
 G.Aggregate? acknowledged;string previous="";int count,page;bool faulted,disposed;
 NewGuide1267AcceptStore(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,NewConfiguredWorldCatalog catalog,FileStream lease)
 {this.directory=directory;this.binding=binding;this.source=source;this.combat=combat;this.catalog=catalog;this.lease=lease;expected=source.Aggregate.Read();owner=source.OwnerLease!;}
 internal static NewGuide1267AcceptStore Create(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,NewConfiguredWorldCatalog catalog)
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
 void Current(){ObjectDisposedException.ThrowIf(disposed,this);if(faulted)throw Bad("faulted");RequireOwner(source,combat);if(!ReferenceEquals(owner,source.OwnerLease)||source.Aggregate.Read().AggregateSha256!=expected.AggregateSha256)throw Bad("source_root_changed");}
 public G.WorldContext Read(){Current();return Project(expected);}
 bool Contact(){var n=binding.Require(1267).Publisher;var p=expected.Position;return p.MapId==n.Identity.MapId&&Math.Pow(p.X-n.X,2)+Math.Pow(p.Y-n.Y,2)+Math.Pow(p.Z-n.Z,2)<=2.25&&catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,n.X,n.Z);}
 public bool IsContact(G.NpcIdentity npc){Current();return npc==binding.Require(1267).Publisher.Identity&&page==binding.Require(1267).AcceptancePages.Length&&Contact();}
 // Host must route explicit sequential page ACKs here under its serialized gate.
 internal void AcknowledgePage(int index,uint group,uint dialogue,string textIdentity)
 {Current();var pages=binding.Require(1267).AcceptancePages;if(count!=1||page!=index||page>=pages.Length||!Contact())throw Bad("page_scope_contact_or_order");var p=pages[page];if(group!=p.GroupId||dialogue!=p.DialogueId||textIdentity!=p.TextIdentity)throw Bad("source_page_identity");page++;}
 public long LatestSequence{get{Current();return expected.StoreRevision;}}
 public long Milliseconds=>Environment.TickCount64;
 public bool TryRead(object opaqueServerDeath,out G.ConfirmedDeath? death){death=null;return false;}
 public G.JournalAck Commit(G.QuestTransaction tx)
 {
  Current();if(count>=2)return new(G.CommitStatus.Rejected,"","");
  if(count==0)G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,tx,Project(expected));
  else{if(acknowledged is null||!IsContact(binding.Require(1267).Publisher.Identity))return new(G.CommitStatus.Rejected,"","");G.GuideOnly1267AcceptRecovery.Transaction(binding.Deployment,acknowledged,tx,Project(expected),expected.StoreRevision);}
  var entry=new Entry(1,Profile,binding.Identity,expected.AggregateSha256,expected.StoreRevision,previous,tx,"");entry=entry with{Identity=G.Policy.Hash(entry)};
  try{string name=$"{count:D2}.json",pending=Path.Combine(directory,name+".pending");using(var stream=D.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){stream.Write(JsonSerializer.SerializeToUtf8Bytes(entry));stream.Flush(true);}D.MoveNoReplace(pending,Path.Combine(directory,name));D.SyncDirectory(directory);Current();}
  catch{faulted=true;throw;}
  acknowledged=tx.After;previous=entry.Identity;count++;return new(G.CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
 }
 internal static G.Aggregate ReadCold(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {
  RequireOwner(source,combat);if(!Path.IsPathFullyQualified(directory))throw Bad("absolute_directory");D.EnsureSupportedRoot(directory);
  if(!Directory.Exists(directory)||!Directory.EnumerateFileSystemEntries(directory).Select(Path.GetFileName).Order(StringComparer.Ordinal).SequenceEqual(new[]{"00.json","01.json","owner.lease"}))throw Bad("complete_two_record_layout");
  using var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);var actual=source.Aggregate.Read();G.Aggregate? prior=null;string previous="";
  for(int i=0;i<2;i++)
  {
   using var stream=D.OpenFile(Path.Combine(directory,$"{i:D2}.json"),FileMode.Open,FileAccess.Read,FileShare.Read);if(stream.Length is <1 or >32768)throw Bad("entry_budget");byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw Bad("entry_changed");
   using var doc=JsonDocument.Parse(bytes);Unique(doc.RootElement);var e=JsonSerializer.Deserialize<Entry>(bytes,new JsonSerializerOptions{UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw Bad("entry_required");
   if(e.Version!=1||e.Profile!=Profile||e.BindingIdentity!=binding.Identity||e.SourceRoot!=actual.AggregateSha256||e.SourceRevision!=actual.StoreRevision||e.PreviousIdentity!=previous||e.Identity!=G.Policy.Hash(e with{Identity=""}))throw Bad("source_or_chain_identity");
   if(i==0)G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,e.Transaction,Project(actual));else G.GuideOnly1267AcceptRecovery.Transaction(binding.Deployment,prior!,e.Transaction,Project(actual),actual.StoreRevision);prior=e.Transaction.After;previous=e.Identity;
  }
  RequireOwner(source,combat);if(source.Aggregate.Read().AggregateSha256!=actual.AggregateSha256)throw Bad("source_changed_during_read");return prior!;
 }
 static void Unique(JsonElement n){if(n.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>();foreach(var p in n.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}else if(n.ValueKind==JsonValueKind.Array)foreach(var v in n.EnumerateArray())Unique(v);}
 public G.GuideRootObservation ReadCurrent()=>throw Bad("visit_not_enabled");
 public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string source,G.GuideSourceTarget target)=>throw Bad("visit_not_enabled");
 public void RequireDirectPreviousRoot(G.GuideRootObservation expected)=>throw Bad("visit_not_enabled");
 public void Dispose(){if(disposed)return;disposed=true;lease.Dispose();}
 static InvalidDataException Bad(string reason)=>new("guide1267_accept_store_"+reason);
}
