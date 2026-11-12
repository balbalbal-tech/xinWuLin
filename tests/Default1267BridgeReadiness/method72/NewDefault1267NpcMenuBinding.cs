using System.Collections.Generic;
using System.Linq;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Rebind a previously accepted read-only menu to the current world at the
// task-entry boundary. This grants no task capability, eligibility or reward.
// The caller still owns transport, menu expiry, life/action gates and source
// catalog validation; a match only permits opening the explicit Inspect flow.
internal static class NewDefault1267NpcMenuBinding
{
 internal static NewConfiguredEntityState? Match(NewConfiguredNpcReadResult? menu,
  NewConfiguredWorldPosition position,IEnumerable<NewConfiguredEntityState> roster,string key)
 {
  if(key is not("quest:1267:publisher" or "quest:1267:verifier")||menu is null||
   menu.MapEpoch!=position.MapEpoch||menu.Revision!=position.Revision||menu.ClientMapId!=position.ClientMapId||
   menu.Version!=NewConfiguredNpcReadProtocol.Version||menu.SourceSha256!=NewConfiguredNpcSourceCatalog.ArtifactSha256||
   menu.ExecutionEnabled||menu.ExecutionStatus!="unsupported-read-only"||menu.Kind!="Menu"||menu.ChoiceKey!=""||
   menu.Choices is null||menu.Choices.Count(c=>c is not null&&c.Key==key&&c.Kind=="Quest")!=1)return null;
  NewConfiguredEntityState? selected=null;
  foreach(var candidate in roster)
  {
   if(candidate.Entity.EntityId!=menu.EntityId)continue;
   // A duplicate ID is ambiguous even if only one of its rows matches fully.
   if(selected is not null)return null;
   selected=candidate;
  }
  if(selected is null||!selected.Alive||!selected.Entity.IsNpc||selected.Generation!=menu.Generation)return null;
  var entity=selected.Entity;
  return entity.ClientMapId==position.ClientMapId&&entity.SourceTable=="creature_spawn"&&
   entity.SourceId==menu.SourceSpawnId&&entity.PrototypeId==menu.PrototypeId&&
   entity.Name==menu.NpcName&&entity.SourceRecordSha256==menu.SourceRecordSha256?selected:null;
 }
}
