using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;
internal static class RebindNpcCandidates
{
 internal static string Identity(NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)=>NewRebindNpcCandidatesProtocol.Identity(population.IdentitySha256,binding.Identity);
 // Called only under the current map owner's gate. Never consumes client rows.
 internal static NewRebindNpcCandidates Build(CombatQuestSnapshot root,string selection,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {
  uint map=checked((uint)root.Position.MapId);var rows=new List<NewRebindNpcCandidate>();
  foreach(var task in binding.Tasks.OrderBy(t=>t.Quest.Id))
  {
   var p=task.Publisher;if(p.Identity.MapId!=map)continue;
   var e=population.GetMap(map).SingleOrDefault(e=>e.EntityId==p.Identity.EntityId)??throw new InvalidDataException("rebind_npc_missing_population");
   if(!e.IsNpc||e.SourceId!=p.Identity.SpawnId||e.PrototypeId!=p.Identity.PrototypeId||e.SourceRecordSha256!=p.Identity.SourceSha256||e.Name!=p.Name||e.X!=p.X||e.Y!=p.Y||e.Z!=p.Z)throw new InvalidDataException("rebind_npc_source_mismatch");
   rows.Add(new(task.Quest.Id,e with{}));
  }
  var result=new NewRebindNpcCandidates(1,NewRebindNpcCandidatesProtocol.Mode,Identity(population,binding),selection,population.IdentitySha256,binding.Identity,root.CharacterId,root.ConnectionGeneration,map,root.Position.MapEpoch,root.StoreRevision,root.AggregateSha256,rows.ToArray());_=NewRebindNpcCandidatesProtocol.Encode(result);return result;
 }
}
