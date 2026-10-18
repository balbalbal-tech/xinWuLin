using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.Client.Networking.MobileBootstrap;

public sealed partial class MobileEquipmentState
{
    private readonly bool femaleEquipment;
    public bool FemaleDomain=>femaleEquipment;
    private MobileEquipmentItem ReadFemale(int storage,ItemInSlot value)
    {
        var p=value.Item;var entry=MobileFemaleEquipmentCatalog.FindType(p.TypeId);
        if(entry is null||p.Status!=0||p.Count!=1||p.Owner!=Hero.Uid||p.Creator!=Hero.Uid||
            p.Guid!=MobileFemaleEquipmentCatalog.WireGuid(Hero.Uid,entry.Ordinal)||p.SerialNumber!=p.Guid)
            throw new InvalidDataException("female_equipment_item_domain");
        return new(storage,value.Slot,p.SerialNumber,p.Guid,p.TypeId,p.Owner,p.Creator);
    }
    private static void ValidateFemale(List<MobileEquipmentItem> values)
    {
        if(values.Count>3||values.Select(x=>(x.Storage,x.Slot)).Distinct().Count()!=values.Count||
            values.Select(x=>x.Guid).Distinct().Count()!=values.Count||values.Select(x=>x.TypeId).Distinct().Count()!=values.Count||
            values.Select(x=>x.SerialNumber).Distinct().Count()!=values.Count||values.Any(x=>x.Storage is not (0 or 1)||x.Storage==0&&x.Slot!=10||x.Storage==1&&x.Slot>=64))
            throw new InvalidDataException("female_equipment_inventory_identity");
    }
}
