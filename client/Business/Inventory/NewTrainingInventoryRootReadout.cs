using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.Business;
namespace Jianxia2.Client.Business.Inventory;

// Read-only join of already-admitted snapshots, not proof of ownership or a capability.
public sealed record NewTrainingInventoryRootReadout(bool Equipped,int Minimum,int Maximum,long StoreRevision)
{
 public string Text=>"该库存根确认的 NEW 训练登记："+(Equipped?"已装备（同一件）":"未装备")+
  "\n服务端确认攻击输入："+(Minimum==Maximum?$"固定 {Minimum}":$"{Minimum} 至 {Maximum}（上端不含）")+
  $"\n存档版本 {StoreRevision}；不是最终伤害，也不是原版完整装备属性。";
 public static NewTrainingInventoryRootReadout? Join(string status,NewInventoryReadSnapshot? inventory,NewTrainingEquipmentSnapshot? equipment,string rawKey,bool outcomeUnknown,bool faulted,bool mutationPending,NewDefault1267Agreement? default1267=null,NewKillExperienceAgreement? killExperience=null)
 {
  if(outcomeUnknown||faulted||mutationPending||!NewTrainingEquipmentInventoryEntry.CanOpen(status,inventory,rawKey)||
   !NewTrainingEquipmentProtocol.SnapshotShape(equipment,default1267,killExperience))return null;
  var bag=inventory!;var gear=equipment!;
  if(gear.RawKey!=rawKey||gear.OwnedQuantity!=1||!gear.Claimed||
   bag.Scope.CharacterId!=gear.Owner.CharacterId||bag.Scope.ConnectionGeneration!=gear.Owner.Connection||
   bag.Scope.MapId!=gear.Owner.Map||bag.Scope.MapEpoch!=gear.Owner.Epoch||bag.Scope.WorldRevision!=gear.Owner.WorldRevision||
   bag.Scope.StoreRevision!=gear.StoreRevision||bag.Scope.AggregateSha256!=gear.AggregateSha256||bag.Scope.InventorySha256!=gear.InventorySha256)return null;
  return new(gear.Equipped,gear.SourceWeaponMinimum,gear.SourceWeaponMaximum,gear.StoreRevision);
 }
}
