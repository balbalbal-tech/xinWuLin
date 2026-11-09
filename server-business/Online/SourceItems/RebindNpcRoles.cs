using Jianxia2.BusinessHost.ConfiguredWorld;
using Jianxia2.Shared.ConfiguredWorld;
using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;
internal static class RebindNpcRoles
{
 internal static string Identity(NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)=>NewRebindNpcRolesProtocol.Identity(population.IdentitySha256,binding.Identity);
 // Caller holds the current map-owner gate; rows are derived from both actual
 // source roles, never copied from a client's publisher selection.
 internal static NewRebindNpcRoles Build(CombatQuestSnapshot root,string selection,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding)
 {
  uint map=checked((uint)root.Position.MapId);var rows=new List<NewRebindNpcRoleCandidate>();
  foreach(var task in binding.Tasks.OrderBy(t=>t.Quest.Id))
   foreach(var role in new[]{NewRebindNpcRole.Publisher,NewRebindNpcRole.Verifier})
   {
    var source=role==NewRebindNpcRole.Publisher?task.Publisher:task.Verifier;if(source.Identity.MapId!=map)continue;
    var entity=population.GetMap(map).SingleOrDefault(e=>e.EntityId==source.Identity.EntityId)??throw new InvalidDataException("rebind_npc_role_missing_population");
    if(!entity.IsNpc||entity.SourceId!=source.Identity.SpawnId||entity.PrototypeId!=source.Identity.PrototypeId||entity.SourceRecordSha256!=source.Identity.SourceSha256||entity.Name!=source.Name||entity.X!=source.X||entity.Y!=source.Y||entity.Z!=source.Z)throw new InvalidDataException("rebind_npc_role_source_mismatch");
    rows.Add(new(task.Quest.Id,role,entity with{}));
   }
  var result=new NewRebindNpcRoles(2,NewRebindNpcRolesProtocol.Mode,Identity(population,binding),selection,population.IdentitySha256,binding.Identity,root.CharacterId,root.ConnectionGeneration,map,root.Position.MapEpoch,root.StoreRevision,root.AggregateSha256,rows.ToArray());_=NewRebindNpcRolesProtocol.Encode(result);return result;
 }
}
