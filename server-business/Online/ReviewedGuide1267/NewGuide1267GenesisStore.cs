using System.Text.Json;
using System.Text.Json.Serialization;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// Read-only concrete world adapter and a single independent Genesis publication.
// Never attaches a new quest deployment to the existing world Store.
internal sealed class NewGuide1267GenesisStore : G.ITrustedWorld,G.IQuestJournal,G.IGuideRootProofAuthority,G.IConfirmedDeathReader,G.IMonotonicClock,IDisposable
{
 internal const string Profile="NEW-guide1267-authoritative-empty-genesis-v1-20261108";
 sealed record Entry(int Version,string Profile,string BindingIdentity,string SourceRootIdentity,long SourceRevision,G.QuestTransaction Transaction,string Identity);
 readonly NewConfiguredManualLevelWorldSave source;readonly object owner;readonly long connection;readonly S.CombatQuestSnapshot expected;readonly NewGuide1267SourceBinding binding;readonly string directory;readonly FileStream lease;bool used,disposed;
 NewConfiguredManualLevelCombatSession? enteredCombat;
 internal G.QuestTransaction? Published{get;private set;}
 private NewGuide1267GenesisStore(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,S.CombatQuestSnapshot expected,FileStream lease)
 {(this.directory,this.binding,this.source,this.expected,this.lease)=(directory,binding,source,expected,lease);owner=source.OwnerLease!;connection=source.ConnectionGeneration;}
 internal static NewGuide1267GenesisStore Create(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source)
 {
  ArgumentNullException.ThrowIfNull(binding);ArgumentNullException.ThrowIfNull(source);
  var actual=source.Aggregate.Read();
  if(source.OwnerLease is null||source.ConnectionGeneration<1||!source.Aggregate.IsTrainingDamageProfile||actual.DerivedLevel!=1||actual.TotalExperience!=0||actual.GenericRoot is not null||actual.PlayerLife?.Hp!=100)throw Bad("actual_fresh_world_required");
  if(!Path.IsPathFullyQualified(directory))throw Bad("absolute_directory");D.EnsureSupportedRoot(directory);
  if(Directory.Exists(directory)||File.Exists(directory))throw Bad("fresh_directory_required");D.PrepareNewDirectory(directory);D.SyncDirectory(Path.GetDirectoryName(directory)!);
  var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  try{if(Directory.EnumerateFileSystemEntries(directory).Any(p=>Path.GetFileName(p)!="owner.lease"))throw Bad("creation_race");return new(directory,binding,source,actual,lease);}catch{lease.Dispose();throw;}
 }
 // Explicit entered-world path. The journal must be the actual live MapJournal
 // owned by this same authenticated save, never a supplied map/epoch DTO.
 internal static NewGuide1267GenesisStore CreateEntered(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {
  RequireEntered(source,combat);var result=Create(directory,binding,source);
  try{result.enteredCombat=combat;result.Current();return result;}catch{result.Dispose();throw;}
 }
 static void RequireEntered(NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {
  ArgumentNullException.ThrowIfNull(source);ArgumentNullException.ThrowIfNull(combat);
  var actual=source.Aggregate.Read();var journal=combat.TalkFamilyOwnedJournal;
  if(combat.IsFaulted||source.OwnerLease is null||actual.ConnectionGeneration!=source.ConnectionGeneration||!source.Aggregate.IsCurrentMapOwner(source.OwnerLease,journal,actual.CharacterId,source.ConnectionGeneration,(uint)actual.Position.MapId,actual.Position.MapEpoch))throw Bad("actual_entered_map_owner_required");
 }
 internal static G.QuestTransaction ReadColdEntered(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {RequireEntered(source,combat);var tx=ReadCold(directory,binding,source);RequireEntered(source,combat);return tx;}
 static G.WorldContext Project(S.CombatQuestSnapshot root,long connection)=>new(root.CharacterId,connection,(uint)root.Position.MapId,root.Position.MapEpoch,root.Position.Revision,root.DerivedLevel,root.Quest.Genesis.CareerEnum,root.Quest.Genesis.Sect,0,0,root.PlayerLife!.Hp>0);
 void Current(){ObjectDisposedException.ThrowIf(disposed,this);if(enteredCombat is not null)RequireEntered(source,enteredCombat);if(!ReferenceEquals(source.OwnerLease,owner)||source.ConnectionGeneration!=connection||source.Aggregate.Read().AggregateSha256!=expected.AggregateSha256)throw Bad("source_root_changed");}
 public G.WorldContext Read(){Current();return Project(expected,connection);}
 public bool IsContact(G.NpcIdentity npc)=>false; // No contact/visit authority in this slice.
 public long LatestSequence{get{Current();return expected.StoreRevision;}}
 public long Milliseconds=>Environment.TickCount64;
 public bool TryRead(object opaqueServerDeath,out G.ConfirmedDeath? death){death=null;return false;}
 public G.JournalAck Commit(G.QuestTransaction transaction)
 {
  Current();if(used)return new(G.CommitStatus.Rejected,"","");
  G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,transaction,Project(expected,connection));used=true;
  var entry=new Entry(1,Profile,binding.Identity,expected.AggregateSha256,expected.StoreRevision,transaction,"");entry=entry with{Identity=G.Policy.Hash(entry)};
  string pending=Path.Combine(directory,"genesis.pending");using(var stream=D.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){stream.Write(JsonSerializer.SerializeToUtf8Bytes(entry));stream.Flush(true);}
  D.MoveNoReplace(pending,Path.Combine(directory,"genesis.json"));D.SyncDirectory(directory);Current();Published=transaction;
  return new(G.CommitStatus.Applied,transaction.TransactionSha256,transaction.AfterSha256);
 }
 internal static G.QuestTransaction ReadCold(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source)
 {
  if(!Path.IsPathFullyQualified(directory))throw Bad("absolute_directory");D.EnsureSupportedRoot(directory);
  if(!Directory.Exists(directory)||!Directory.EnumerateFileSystemEntries(directory).Select(Path.GetFileName).Order(StringComparer.Ordinal).SequenceEqual(new[]{"genesis.json","owner.lease"}))throw Bad("exact_genesis_layout");
  using var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
  using var stream=D.OpenFile(Path.Combine(directory,"genesis.json"),FileMode.Open,FileAccess.Read,FileShare.Read);if(stream.Length is <1 or >32768)throw Bad("entry_budget");byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);if(stream.ReadByte()!=-1)throw Bad("entry_changed");
  using var doc=JsonDocument.Parse(bytes);Unique(doc.RootElement);
  var entry=JsonSerializer.Deserialize<Entry>(bytes,new JsonSerializerOptions{UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw Bad("entry_required");var actual=source.Aggregate.Read();
  if(source.OwnerLease is null||source.ConnectionGeneration<1||entry.Version!=1||entry.Profile!=Profile||entry.BindingIdentity!=binding.Identity||entry.SourceRootIdentity!=actual.AggregateSha256||entry.SourceRevision!=actual.StoreRevision||entry.Identity!=G.Policy.Hash(entry with{Identity=""}))throw Bad("entry_source_identity");
  G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,entry.Transaction,Project(actual,source.ConnectionGeneration));return entry.Transaction;
 }
 static void Unique(JsonElement node){if(node.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>();foreach(var p in node.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}else if(node.ValueKind==JsonValueKind.Array)foreach(var v in node.EnumerateArray())Unique(v);}
 public G.GuideRootObservation ReadCurrent()=>throw Bad("guide_visit_not_enabled");
 public void RequireActiveInstance(G.GuideRootObservation root,uint quest,string instance,string source,G.GuideSourceTarget target)=>throw Bad("guide_visit_not_enabled");
 public void RequireDirectPreviousRoot(G.GuideRootObservation expected)=>throw Bad("guide_visit_not_enabled");
 public void Dispose(){if(disposed)return;disposed=true;lease.Dispose();}
 static InvalidDataException Bad(string reason)=>new("guide1267_genesis_store_"+reason);
}
