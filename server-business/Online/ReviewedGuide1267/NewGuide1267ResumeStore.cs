using System.Text.Json;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;
// One fresh receipt only. Old visit journal and actual source Store remain unchanged.
internal sealed class NewGuide1267ResumeStore:G.IRootBoundQuestJournal,G.ITrustedWorld,G.IConfirmedDeathReader,G.IMonotonicClock,G.IGuideRootProofAuthority,IDisposable
{
 internal const string Profile="NEW-guide1267-live-owner-resume-only-v1-20261108";
 readonly NewGuide1267SourceBinding binding;readonly NewConfiguredManualLevelWorldSave source;readonly NewConfiguredManualLevelCombatSession combat;readonly S.CombatQuestSnapshot expected;readonly G.Aggregate recovered;readonly string directory;readonly FileStream lease;bool committed,disposed,faulted;
 NewGuide1267ResumeStore(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,G.Aggregate recovered,FileStream lease)
 {this.directory=directory;this.binding=binding;this.source=source;this.combat=combat;this.recovered=recovered;this.lease=lease;expected=source.Aggregate.Read();}
 internal static NewGuide1267ResumeStore Create(string directory,string visitDirectory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat,NewConfiguredWorldCatalog catalog)
 {
  RequireOwner(source,combat);var recovered=NewGuide1267ColdVisit.Read(visitDirectory,binding,source,catalog);G.GuideOnly1267Resume.Ready(binding.Deployment,recovered);G.RecoveryRules.ResumeScope(recovered.World,Project(source.Aggregate.Read()));
  if(!Path.IsPathFullyQualified(directory)||Directory.Exists(directory)||File.Exists(directory))throw Bad("fresh_receipt_directory");D.PrepareNewDirectory(directory);D.SyncDirectory(Path.GetDirectoryName(directory)!);var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);try{if(Directory.EnumerateFileSystemEntries(directory).Any(p=>Path.GetFileName(p)!="owner.lease"))throw Bad("creation_race");return new(directory,binding,source,combat,recovered,lease);}catch{lease.Dispose();throw;}
 }
 static void RequireOwner(NewConfiguredManualLevelWorldSave source,NewConfiguredManualLevelCombatSession combat)
 {var r=source.Aggregate.Read();if(combat.IsFaulted||source.OwnerLease is null||r.ConnectionGeneration!=source.ConnectionGeneration||!source.Aggregate.IsCurrentMapOwner(source.OwnerLease,combat.TalkFamilyOwnedJournal,r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch))throw Bad("actual_entered_map_owner");}
 static G.WorldContext Project(S.CombatQuestSnapshot r)=>new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);
 void Current(){ObjectDisposedException.ThrowIf(disposed,this);if(faulted)throw Bad("faulted");RequireOwner(source,combat);if(source.Aggregate.Read().AggregateSha256!=expected.AggregateSha256)throw Bad("source_root_changed");}
 public G.WorldContext Read(){Current();return Project(expected);}
 public G.Aggregate ReadRecovered(string deployment){Current();if(committed||deployment!=binding.Deployment.Sha256)throw Bad("single_resume_or_deployment");return recovered;}
 public void ValidateRootResume(G.Aggregate state,G.WorldContext current){Current();if(committed||G.Policy.Hash(state)!=G.Policy.Hash(recovered)||current!=Project(expected))throw Bad("exact_recovered_scope");G.RecoveryRules.ResumeScope(recovered.World,current);}
 public bool IsContact(G.NpcIdentity npc){Current();return false;} // No Submit/reward authority in this increment.
 public long LatestSequence{get{Current();return expected.StoreRevision;}}
 public long Milliseconds=>Environment.TickCount64;
 public bool TryRead(object opaque,out G.ConfirmedDeath? death){death=null;return false;}
 public G.JournalAck Commit(G.QuestTransaction tx)
 {
  Current();if(committed)return new(G.CommitStatus.Rejected,"","");G.GuideOnly1267Resume.Transaction(binding.Deployment,recovered,tx,Project(expected));
  var record=new{Version=1,Profile,Binding=binding.Identity,SourceRoot=expected.AggregateSha256,SourceRevision=expected.StoreRevision,RecoveredSha=G.Policy.Hash(recovered),Transaction=tx};
  try{var pending=Path.Combine(directory,"resume.pending");using(var stream=D.OpenFile(pending,FileMode.CreateNew,FileAccess.Write,FileShare.None,FileOptions.WriteThrough)){stream.Write(JsonSerializer.SerializeToUtf8Bytes(record));stream.Flush(true);}D.MoveNoReplace(pending,Path.Combine(directory,"resume.json"));D.SyncDirectory(directory);Current();}catch{faulted=true;throw;}
  committed=true;return new(G.CommitStatus.Applied,tx.TransactionSha256,tx.AfterSha256);
 }
 public G.GuideRootObservation ReadCurrent()=>throw Bad("visit_disabled");
 public void RequireActiveInstance(G.GuideRootObservation o,uint q,string i,string s,G.GuideSourceTarget t)=>throw Bad("visit_disabled");
 public void RequireDirectPreviousRoot(G.GuideRootObservation o)=>throw Bad("visit_disabled");
 public void Dispose(){if(disposed)return;disposed=true;lease.Dispose();}
 static InvalidDataException Bad(string s)=>new("guide1267_resume_store_"+s);
}
