using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

// Independent adapter to existing SINGLE-weapon transactions, not a multi-slot writer.
// The supplied lease is validated only by the real Store. This API never creates
// a lease, accepts a client snapshot, edits inventory or retries a failed commit.
public static class TrainingEquipmentBoundCommand
{
    public static CombatQuestSnapshot Equip(FreshCombatQuestStore store,AggregateLease lease,
        TrainingEquipmentStoreFence fence,string operationId)
    {
        ArgumentNullException.ThrowIfNull(store);ArgumentNullException.ThrowIfNull(lease);ArgumentNullException.ThrowIfNull(fence);
        return store.EquipTrainingWeapon(lease,fence.RequireExpected(store),operationId);
    }
    public static CombatQuestSnapshot Unequip(FreshCombatQuestStore store,AggregateLease lease,
        TrainingEquipmentStoreFence fence,string operationId)
    {
        ArgumentNullException.ThrowIfNull(store);ArgumentNullException.ThrowIfNull(lease);ArgumentNullException.ThrowIfNull(fence);
        return store.UnequipTrainingWeapon(lease,fence.RequireExpected(store),operationId);
    }
}
