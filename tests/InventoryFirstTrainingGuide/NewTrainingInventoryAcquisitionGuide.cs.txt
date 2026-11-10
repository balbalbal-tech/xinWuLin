using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business.Inventory;
// Presentation only: absence from one confirmed inventory is NOT claim eligibility.
public static class NewTrainingInventoryAcquisitionGuide
{
 public static string Describe(string status,NewInventoryReadSnapshot? inventory,IEnumerable<NewConfiguredEntity> sources,string? mapName,bool blocked)
 {
  if(blocked||status!="Confirmed"||inventory is null||inventory.Entries.Any(x=>x.RawKey==NewTrainingEquipmentProtocol.RawKey)||string.IsNullOrWhiteSpace(mapName))return "";
  var rows=sources.Where(x=>x.ClientMapId==NewTrainingEquipmentProtocol.TrainingNpcMap&&x.EntityId==NewTrainingEquipmentProtocol.TrainingNpcEntity&&x.SourceId==NewTrainingEquipmentProtocol.TrainingNpcSpawn&&x.PrototypeId==NewTrainingEquipmentProtocol.TrainingNpcPrototype&&x.IsNpc&&x.SourceTable=="creature_spawn"&&x.SourceRecordSha256==NewTrainingEquipmentProtocol.TrainingNpcSourceRowSha256).Take(2).ToArray();
  if(rows.Length!=1||string.IsNullOrWhiteSpace(rows[0].Name))return "";
  return $"本次确认库存未包含训练水火棍；若尚未领取，可前往{mapName} · {rows[0].Name}，在 NEW 训练入口核验。是否可领由服务端决定。\n仅为位置说明，不自动移动、领取或装备。";
 }
}
