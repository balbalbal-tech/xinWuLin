using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.SourceItems;
internal sealed record SourceEquipmentCapability(int NativeSlot,int InventorySlot,string Mechanism);
// NEW source-backed location capability only. No blade/root/combat behavior is conferred.
internal static class SourceEquipmentCatalog
{
    internal static void Validate(SourceItemRow row,SourceEquipmentCapability capability)
    {
        if(capability is null||capability.NativeSlot!=2||capability.InventorySlot!=2||capability.Mechanism!=SourceItemLocationContract.Mechanism||
            row.Key is not{Genre:0,Detail:0}||row.Origin.SourcePath!="settings/item/weapon.txt"||row.Cells.Count!=30||
            row.Headers.Count!=30||row.Headers[1]!="大类型"||row.Headers[2]!="副类型"||
            new[]{15,16,17,27}.Any(i=>row.Cells[i].Length!=0))
            throw new InvalidDataException("source_equipment_qualification_or_mechanism_unsupported");
    }
    internal static bool Admitted(SourceItemCatalog catalog,int nativeSlot,SourceItemKey key)=>
        catalog.Grants.TryGetValue(key,out var definition)&&definition.Equipment is {} e&&e.NativeSlot==nativeSlot;
}
