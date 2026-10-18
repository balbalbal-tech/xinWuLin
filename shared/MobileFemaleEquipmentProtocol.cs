using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// NEW female-only test inventory. Separate from the male catalog, wire version,
// persistent ordinals and six initial items. These control opcodes are not original.
public static class MobileFemaleEquipmentOp
{
    public const ushort StateRequest=2940,Open=2941,Claim=2942,State=2943,Reply=2944;
}
public sealed record MobileFemaleEquipmentEntry(int Ordinal,uint Type,string Name,int Genre,int Detail,int Particular);
public static class MobileFemaleEquipmentCatalog
{
    public const int Version=1,StorageVersion=1;
    public const string RuntimeMode="new-mobile-female-equipment-map25-v1";
    public const string Policy="new-mobile-female-three-weapon-inventory-v1";
    public const string SourceSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    public const uint Supplier=24849,CharacterLimitExclusive=0x01000000u,EquipmentSlot=10;
    public static readonly MobileFemaleEquipmentEntry JadeQin=new(1,1012,"玉韵琴",0,10,64);
    public static readonly MobileFemaleEquipmentEntry ShortFlute=new(2,1014,"短笛",0,12,10013);
    public static readonly MobileFemaleEquipmentEntry WhiteFeather=new(3,1004,"白羽",0,13,1);
    public static IReadOnlyList<MobileFemaleEquipmentEntry> Entries{get;}=Array.AsReadOnly(new[]{JadeQin,ShortFlute,WhiteFeather});
    public static MobileFemaleEquipmentEntry? FindType(uint type)=>Entries.SingleOrDefault(x=>x.Type==type);
    public static MobileFemaleEquipmentEntry? FindOrdinal(int ordinal)=>Entries.SingleOrDefault(x=>x.Ordinal==ordinal);
    public static uint WireGuid(uint character,int ordinal)
    {
        if(character is 0 or >=CharacterLimitExclusive||FindOrdinal(ordinal) is null)
            throw new InvalidDataException("mobile_female_equipment_identity_domain");
        return checked(0x60000000u|checked((uint)ordinal*CharacterLimitExclusive)|character);
    }
}
public record MobileFemaleEquipmentOpenRequest:Versioned
{
    [JsonRequired] public int Generation{get;init;}
    [JsonRequired] public string MovementSession{get;init;}="";
    [JsonRequired] public long PositionRevision{get;init;}
    [JsonRequired] public uint TargetNpc{get;init;}
}
public sealed record MobileFemaleEquipmentClaimRequest:MobileFemaleEquipmentOpenRequest
{
    [JsonRequired] public uint RequestedType{get;init;}
    [JsonRequired] public long ExpectedInventoryRevision{get;init;}
    [JsonRequired] public string ContactToken{get;init;}="";
}
public sealed record MobileFemaleEquipmentStatus
{
    public int Ordinal{get;init;}
    public uint Type{get;init;}
    public bool Claimed{get;init;}
    public bool CanClaim{get;init;}
    public uint WireGuid{get;init;}
    public uint Serial{get;init;}
    public long SourceInstanceId{get;init;}
    public int SourceGeneration{get;init;}
    // -2 unclaimed; -1 actual mobile equipment slot10; otherwise bag0..63.
    public int BagSlot{get;init;}=-2;
}
public sealed record MobileFemaleEquipmentState:Versioned
{
    public int CatalogVersion{get;init;}
    public uint CharacterId{get;init;}
    public int Generation{get;init;}
    public string MovementSession{get;init;}="";
    public long PositionRevision{get;init;}
    public long PlayerRevision{get;init;}
    public long InventoryRevision{get;init;}
    public bool Enabled{get;init;}
    public bool Saved{get;init;}
    public IReadOnlyList<MobileFemaleEquipmentStatus> Items{get;init;}=[];
    public string ContactToken{get;init;}="";
    public long ContactExpiresUnixMs{get;init;}
    public string Code{get;init;}="";
}
public sealed record MobileFemaleEquipmentReply:Versioned
{
    public ushort RequestOpcode{get;init;}
    public bool Accepted{get;init;}
    public bool Saved{get;init;}
    public bool WasReplay{get;init;}
    public string Code{get;init;}="";
    public MobileFemaleEquipmentState? State{get;init;}
}
