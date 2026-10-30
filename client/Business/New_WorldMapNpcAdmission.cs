using Jianxia2.Client.UI;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Source list rows are not authority. Resolve against both the captured and current
// authoritative roster, including generation; no portal/monster/name-only fallback.
public static class NewWorldMapNpcAdmission
{
 public static NewConfiguredEntityState? Resolve(WorldMapNpcWalkSelection selection,NewConfiguredWorldPosition? position,
  IReadOnlyList<NewConfiguredEntityState> captured,IReadOnlyList<NewConfiguredEntityState> current,bool ownerCurrent,bool admitted)
 {
  if(!ownerCurrent||!admitted||position is null||selection.OwnerEpoch!=position.MapEpoch)return null;
  var row=selection.Npc;if(!row.SourceNpc||row.Monster||row.MapId!=position.ClientMapId||!selection.Catalog.Npcs.Any(x=>ReferenceEquals(x,row)))return null;
  var old=captured.SingleOrDefault(x=>x.Entity.EntityId==row.EntityId);var live=current.SingleOrDefault(x=>x.Entity.EntityId==row.EntityId);
  if(old is null||live is null||!old.Alive||!live.Alive||old.Generation<=0||old.Generation!=live.Generation||old.Entity!=live.Entity)return null;
  var e=live.Entity;
  return e.IsNpc&&e.SourceId==row.SpawnId&&e.ClientMapId==row.MapId&&e.PrototypeId==row.PrototypeId&&e.Name==row.Name&&
   e.X==row.X&&e.Z==row.Z&&e.SourceRecordSha256==row.SourceRecordSha256?live:null;
 }
}
