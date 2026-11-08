using System.Text.Json;
using G=XinWuLin.GenericNewQuest;
using S=XinWuLin.All31ManualLevel.Persistence;
using D=XinWuLin.NewQuest1201.Persistence.Durability.QuestStoreDurability;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Replays only the three published records. Returns historical Ready evidence,
// never a current connection capability or an executable/reward-bearing session.
internal static class NewGuide1267ColdVisit
{
 sealed record Entry(int Version,string Profile,string BindingIdentity,string SourceRoot,long SourceRevision,string PreviousIdentity,G.QuestTransaction Transaction,string Identity);
 internal static G.Aggregate Read(string directory,NewGuide1267SourceBinding binding,NewConfiguredManualLevelWorldSave source,NewConfiguredWorldCatalog catalog)
 {
  if(!Path.IsPathFullyQualified(directory)||!Directory.Exists(directory)||source.OwnerLease is null)throw Bad("existing_root_and_owner");
  using var lease=D.OpenFile(Path.Combine(directory,"owner.lease"),FileMode.Open,FileAccess.Read,FileShare.None);
  string[] names=Directory.GetFileSystemEntries(directory).Select(Path.GetFileName).Order(StringComparer.Ordinal).ToArray()!;
  if(!names.SequenceEqual(new[]{"00.json","01.json","02.json","owner.lease"}))throw Bad("closed_layout");
  var current=source.Aggregate.Read();G.Aggregate? state=null;S.CombatQuestSnapshot? first=null;string previous="";
  for(int i=0;i<3;i++)
  {
   using var stream=D.OpenFile(Path.Combine(directory,$"{i:D2}.json"),FileMode.Open,FileAccess.Read,FileShare.Read);
   if(stream.Length is <1 or >32768)throw Bad("record_budget");byte[] bytes=new byte[(int)stream.Length];stream.ReadExactly(bytes);
   var entry=JsonSerializer.Deserialize<Entry>(bytes)??throw Bad("null_record");
   if(!bytes.SequenceEqual(JsonSerializer.SerializeToUtf8Bytes(entry))||entry.Version!=1||entry.Profile!=NewGuide1267VisitStore.Profile||entry.BindingIdentity!=binding.Identity||entry.PreviousIdentity!=previous||entry.Identity!=G.Policy.Hash(entry with{Identity=""}))throw Bad("canonical_record_chain");
   var root=source.Aggregate.ReadCommittedHistoricalRoot(source.OwnerLease,current,entry.SourceRevision,entry.SourceRoot);
   if(!source.Aggregate.IsTrainingDamageProfile||root.CharacterId!=current.CharacterId||root.DerivedLevel<3||root.PlayerLife is not{Hp:>0})throw Bad("historical_source_eligibility");
   var world=Project(root);
   if(i==0){first=root;G.GuideOnly1267GenesisRecovery.Transaction(binding.Deployment,entry.Transaction,world);}
   else if(i==1)
   {
    if(root.AggregateSha256!=first!.AggregateSha256)throw Bad("accept_same_source_root");
    var npc=binding.Require(1267).Publisher;var p=root.Position;
    if(p.MapId!=npc.Identity.MapId||Math.Pow(p.X-npc.X,2)+Math.Pow(p.Y-npc.Y,2)+Math.Pow(p.Z-npc.Z,2)>2.25||!catalog.ContainsSegment((uint)p.MapId,p.X,p.Z,npc.X,npc.Z))throw Bad("historical_publisher_contact");
    G.GuideOnly1267AcceptRecovery.Transaction(binding.Deployment,state!,entry.Transaction,world,root.StoreRevision);
   }
   else
   {
    if(G.Policy.Hash(root with{Position=first!.Position,StoreRevision=first.StoreRevision,AggregateSha256=first.AggregateSha256})!=G.Policy.Hash(first))throw Bad("only_historical_pose_changed");
    var observed=new G.GuideRootObservation(world,root.StoreRevision,root.AggregateSha256,root.Position.X,root.Position.Y,root.Position.Z);
    G.GuideOnly1267VisitRecovery.Transaction(binding.Deployment,state!,entry.Transaction,observed,new HistoricalAuthority(binding,state!,observed));
   }
   state=entry.Transaction.After;previous=entry.Identity;
  }
  if(G.Policy.Hash(source.Aggregate.Read())!=G.Policy.Hash(current))throw Bad("source_changed_during_read");
  return state!;
 }
 static G.WorldContext Project(S.CombatQuestSnapshot r)=>new(r.CharacterId,r.ConnectionGeneration,(uint)r.Position.MapId,r.Position.MapEpoch,r.Position.Revision,r.DerivedLevel,r.Quest.Genesis.CareerEnum,r.Quest.Genesis.Sect,0,0,r.PlayerLife!.Hp>0);
 sealed class HistoricalAuthority(NewGuide1267SourceBinding binding,G.Aggregate before,G.GuideRootObservation actual):G.IGuideRootProofAuthority
 {
  public G.GuideRootObservation ReadCurrent()=>actual;
  public void RequireDirectPreviousRoot(G.GuideRootObservation observed){if(observed!=actual)throw Bad("historical_observation");}
  public void RequireActiveInstance(G.GuideRootObservation observed,uint quest,string instance,string identity,G.GuideSourceTarget target)
  {var q=binding.Require(1267).Quest;var active=before.Quests.Single();if(observed!=actual||quest!=1267||instance!=active.InstanceId||identity!=q.SourceSha256||target!=q.Guide||active.Phase!=G.QuestPhase.Active)throw Bad("historical_instance");}
 }
 static InvalidDataException Bad(string reason)=>new("guide1267_cold_visit_"+reason);
}
