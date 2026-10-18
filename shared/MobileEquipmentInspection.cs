using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW optional read-only test projection, not any field of the original inventory protocol.
public sealed record MobileEquipmentAttackRange(int Minimum,int Maximum);
public sealed record MobileEquipmentWeaponInspection(uint Guid,uint Serial,uint Type,ushort Durability,
    MobileEquipmentAttackRange Physical,MobileEquipmentAttackRange Magic);
public sealed record MobileEquipmentInspection(uint CharacterId,int Generation,long ActorRevision,long PreviewRevision,
    MobileEquipmentAttackRange Physical,MobileEquipmentAttackRange Magic,MobileEquipmentWeaponInspection? Weapon);
