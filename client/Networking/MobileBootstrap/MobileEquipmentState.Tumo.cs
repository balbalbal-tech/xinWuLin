using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileEquipmentState
{
    private readonly bool tumoDemo;
    public bool TumoDomain => tumoDemo;
    private MobileEquipmentItem ReadTumo(int storage, ItemInSlot value)
    {
        var p = value.Item;
        if (p.Status != 0 || p.Count != 1 || p.TypeId != MobileTumoWeaponCatalog.Type ||
            p.Owner != Hero.Uid || p.Creator != Hero.Uid || p.Guid != MobileTumoWeaponCatalog.WireGuid(Hero.Uid) || p.SerialNumber != p.Guid)
            throw new InvalidDataException("tumo_equipment_item_domain");
        return new(storage,value.Slot,p.SerialNumber,p.Guid,p.TypeId,p.Owner,p.Creator);
    }
    private static void ValidateTumo(List<MobileEquipmentItem> values)
    {
        if (values.Count > 1 || values.Any(x => x.Storage is not (0 or 1) || x.Storage == 0 && x.Slot != 10 || x.Storage == 1 && x.Slot >= 64))
            throw new InvalidDataException("tumo_equipment_inventory_identity");
    }
}
