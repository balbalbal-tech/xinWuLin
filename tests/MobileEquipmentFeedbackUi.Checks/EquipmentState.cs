
namespace Jianxia2.Client.Networking.MobileBootstrap;
// Deliberately mutable data collaborator. Does not implement packet admission/ACK/417 validation.
public sealed record MobileEquipmentItem(int Storage,uint Slot,uint Guid,uint SerialNumber,uint TypeId,string Name,bool IsWeapon,uint EquipmentSlot);
public sealed record AppearanceItem(uint Guid,uint SerialNumber);
public sealed record AppearanceSlot(uint Slot,AppearanceItem Item);
public sealed class MobileEquipmentState
{
    public bool Active=true,Busy;
    public long Revision,AppearanceRevision;
    public IReadOnlyList<MobileEquipmentItem> Items=Array.Empty<MobileEquipmentItem>();
    public IReadOnlyList<AppearanceSlot> AppearanceEquipment=Array.Empty<AppearanceSlot>();
}
public sealed class MobileBootstrapSnapshot {}
