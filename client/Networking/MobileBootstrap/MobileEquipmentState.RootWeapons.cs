using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileEquipmentState
{
    // Only the correlated dedicated supply facade may call this after the full
    // saved grant receipt validates BOTH buffered102 frames. Generic ApplyCreate
    // continues to reject every Root runtime grant.
    internal void ApplyRootWeaponPair(IReadOnlyList<InventoryCreateMessage> pair)
    {
        Require();
        if(!rootWeaponExtension||!luohanRoot||Busy||pair.Count!=2||LegacyTypes(items).Count()!=3||
            !MobileRootWeaponInventoryCatalog.CompleteInitialSet(LegacyTypes(items),false)||
            !pair.Select(p=>p.Item.Item.TypeId).Order().SequenceEqual(new uint[]{1006,1009})||
            pair.Any(p=>p.Storage!=1||rootMedicineSlots.Contains(p.Item.Slot)))throw new InvalidDataException("root_weapon_pair_grant_domain");
        var next=items.Concat(pair.Select(p=>ReadTumo(p.Storage,p.Item))).ToList();ValidateTumo(next);
        if(!MobileRootWeaponInventoryCatalog.CompleteInitialSet(LegacyTypes(next),true))throw new InvalidDataException("root_weapon_pair_incomplete");
        items=next;Revision++;
    }
}
