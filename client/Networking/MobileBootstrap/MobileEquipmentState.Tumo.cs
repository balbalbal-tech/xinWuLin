using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileEquipmentState
{
    private readonly bool tumoDemo, luohanRoot;
    public bool LuohanRootDomain => luohanRoot;
    public bool TumoDomain => tumoDemo;
    private MobileEquipmentItem ReadTumo(int storage, ItemInSlot value)
    {
        var p = value.Item;
        if (p.Status != 0 || p.Count != 1 || (p.TypeId != MobileTumoWeaponCatalog.Type && !(luohanRoot && p.TypeId is MobileLuohanWeaponCatalog.Type or MobileFuhuWeaponCatalog.Type)) ||
            p.Owner != Hero.Uid || p.Creator != Hero.Uid || p.Guid != (p.TypeId == MobileFuhuWeaponCatalog.Type ? MobileFuhuWeaponCatalog.WireGuid(Hero.Uid) : p.TypeId == MobileLuohanWeaponCatalog.Type ? MobileLuohanWeaponCatalog.WireGuid(Hero.Uid) : MobileTumoWeaponCatalog.WireGuid(Hero.Uid)) || p.SerialNumber != p.Guid)
            throw new InvalidDataException("tumo_equipment_item_domain");
        return new(storage,value.Slot,p.SerialNumber,p.Guid,p.TypeId,p.Owner,p.Creator);
    }
    private void ValidateTumo(List<MobileEquipmentItem> values)
    {
        if (values.Count > (luohanRoot ? 3 : 1) ||
            values.Select(x => (x.Storage,x.Slot)).Distinct().Count() != values.Count ||
            values.Select(x => x.Guid).Distinct().Count() != values.Count ||
            values.Select(x => x.SerialNumber).Distinct().Count() != values.Count ||
            values.Select(x => x.TypeId).Distinct().Count() != values.Count || values.Any(x => x.Storage is not (0 or 1) || x.Storage == 0 && x.Slot != 10 || x.Storage == 1 && x.Slot >= 64))
            throw new InvalidDataException("tumo_equipment_inventory_identity");
    }
}
