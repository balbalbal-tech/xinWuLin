namespace Jianxia2.Shared;

// NEW explicitly negotiated bounded supplementary catalog. These ordinals are
// persistent identities, never array positions; a published ordinal is not reused.
public sealed record MobileWeaponSupplyEntry(int Ordinal,uint Type,string Name,int Genre,int Detail,int Particular);
public readonly record struct MobileWeaponWireIdentity(uint Guid,uint Serial);
public static class MobileWeaponSupplyCatalog
{
    // Wire catalog revision changes only with an explicitly negotiated row set.
    public const int Version=6, StorageVersion=1, MaximumOrdinal=15;
    public const uint CharacterLimitExclusive=0x01000000u;
    public const string Policy="new-mobile-bounded-weapon-supply-v1";
    public const string SourceSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    public static readonly MobileWeaponSupplyEntry BambooBow=new(1,1008,"竹木弓",0,4,108);
    public static readonly MobileWeaponSupplyEntry WaterFireStick=new(2,1009,"水火棍",0,5,29);
    public static readonly MobileWeaponSupplyEntry JudgePen=new(3,1011,"判官笔",0,9,75);
    public static readonly MobileWeaponSupplyEntry WillowDualBlade=new(4,1002,"柳叶双刀",0,7,1);
    public static readonly MobileWeaponSupplyEntry FlyingFishHand=new(5,1005,"飞鱼手",0,0,3);
    public static readonly MobileWeaponSupplyEntry WillowDart=new(6,1007,"柳叶刀",0,1,42);
    public static readonly MobileWeaponSupplyEntry BlackIronClaw=new(7,1013,"黑铁爪",0,11,1);
    public static readonly MobileWeaponSupplyEntry NoviceDagger=new(8,1015,"新手匕首",0,14,10016);
    public static IReadOnlyList<MobileWeaponSupplyEntry> Entries{get;}=Array.AsReadOnly(new[]{BambooBow,WaterFireStick,JudgePen,WillowDualBlade,FlyingFishHand,WillowDart,BlackIronClaw,NoviceDagger});
    public static MobileWeaponSupplyEntry? FindOrdinal(int ordinal)=>Entries.SingleOrDefault(x=>x.Ordinal==ordinal);
    public static MobileWeaponSupplyEntry? FindType(uint type)=>Entries.SingleOrDefault(x=>x.Type==type);
    public static uint WireGuid(uint character,int ordinal)
    {
        if(FindOrdinal(ordinal) is null)throw new InvalidDataException("mobile_weapon_supply_unpublished_ordinal");
        return ComposeGuid(character,ordinal);
    }
    internal static uint ComposeGuid(uint character,int ordinal)
    {
        if(character is 0 or >=CharacterLimitExclusive||ordinal is <1 or >MaximumOrdinal)
            throw new InvalidDataException("mobile_weapon_supply_identity_domain");
        // Validate before multiplication/OR: no truncated character, wrapping or
        // masking. Bits24..27 hold the ordinal; bits0..23 hold the actual owner.
        uint partition=checked((uint)ordinal*CharacterLimitExclusive);
        return checked(0x70000000u|partition|character);
    }
    public static void RequireCharacterDomain(IEnumerable<uint> characters,uint nextCharacter)
    {
        if(nextCharacter is 0 or >CharacterLimitExclusive||characters.Any(id=>id is 0 or >=CharacterLimitExclusive||id>=nextCharacter))
            throw new InvalidDataException("mobile_weapon_supply_character_domain");
    }
    public static void RequireUniqueIdentifiers(IEnumerable<MobileWeaponWireIdentity> instances)
    {
        var ids=new HashSet<uint>();
        foreach(var item in instances)
            if(item.Guid==0||item.Serial==0||!ids.Add(item.Guid)||item.Serial!=item.Guid&&!ids.Add(item.Serial))
                throw new InvalidDataException("mobile_weapon_supply_wire_collision");
    }
}
