using XinWuLin.All31ManualLevel.Persistence;
namespace Jianxia2.BusinessHost.SourceItems;

// A read-only fence over the real current Store. Not a lease, transaction or grant.
public sealed class TrainingEquipmentStoreFence
{
    private readonly FreshCombatQuestStore store;
    private readonly CombatQuestSnapshot snapshot;
    public TrainingEquipmentSourceBinding Binding {get;}
    public long StoreRevision=>snapshot.StoreRevision;
    public string AggregateSha256=>snapshot.AggregateSha256;
    public string InventorySha256=>snapshot.InventorySha256;
    public bool Equipped=>snapshot.Equipment!.Equipped;
    private TrainingEquipmentStoreFence(FreshCombatQuestStore store,CombatQuestSnapshot snapshot,TrainingEquipmentSourceBinding binding)
    {this.store=store;this.snapshot=snapshot;Binding=binding;}
    public static TrainingEquipmentStoreFence Capture(FreshCombatQuestStore store,ReadOnlySpan<byte> table,OriginalEquipmentPositions positions)
    {
        ArgumentNullException.ThrowIfNull(store);
        var current=store.Read();
        if(current.Equipment is not{ClaimReceipt:{} receipt,Instance:{} instance}||
            current.Inventory.GetValueOrDefault(FreshCombatQuestStore.TrainingWeaponItemKey)!=1)
            throw new InvalidDataException("training_store_owned_instance_required");
        var binding=TrainingEquipmentSourceBinding.Verify(instance,current.CharacterId,receipt.ReceiptSha256,table,positions);
        var result=new TrainingEquipmentStoreFence(store,current,binding);
        result.RequireCurrent(store);return result;
    }
    public void RequireCurrent(FreshCombatQuestStore currentStore)
    {
        if(!ReferenceEquals(store,currentStore))throw new InvalidDataException("training_store_fence_foreign_open");
        var current=store.Read();
        if(!ReferenceEquals(snapshot,current)||current.StoreRevision!=snapshot.StoreRevision||current.AggregateSha256!=snapshot.AggregateSha256||current.InventorySha256!=snapshot.InventorySha256)
            throw new InvalidDataException("training_store_fence_stale");
    }
    internal CombatQuestSnapshot RequireExpected(FreshCombatQuestStore currentStore)
    {RequireCurrent(currentStore);return snapshot;}
    // No snapshot adoption/write method: the actual Store mutation must still take
    // a live authenticated AggregateLease and recheck its own expected snapshot.
}
