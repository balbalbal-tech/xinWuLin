namespace Jianxia2.Shared;

// NEW fresh-only demo inventory, independent from the old six display items.
// The source-template constants describe GS(0,3,53); they do not grant ordinary
// faction eligibility or turn any existing type1001 preview into a source instance.
public static class MobileTumoWeaponCatalog
{
    public const int StorageVersion = 1;
    public const string Policy = "new-mobile-tumo-single-blade-inventory-v1";
    public const string InitialGrant = "new-fresh-tumo-initial-blade";
    public const string SourceSha256 = "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    public const uint Type = 1001, CharacterLimitExclusive = 0x01000000u, EquipmentSlot = 10;
    public const int Genre = 0, Detail = 3, Particular = 53, Weight = 30;
    public const string Name = "戒刀";
    public static uint WireGuid(uint character)
    {
        if (character is 0 or >= CharacterLimitExclusive) throw new InvalidDataException("mobile_tumo_weapon_character_domain");
        return 0x64000000u | character;
    }
}

// Qualification projection only. Actual locations and instances stay in the one
// authoritative inventory. A client must not infer Approved from Type/appearance.
public sealed record MobileTumoWeaponState
{
    public bool Known { get; init; }
    public bool Approved { get; init; }
    public uint WireGuid { get; init; }
    public uint Serial { get; init; }
    public uint Type { get; init; }
    public long SourceInstanceId { get; init; }
    public int SourceGeneration { get; init; }
    public int BagSlot { get; init; } = -2;
    public long InventoryRevision { get; init; }
}

// NEW catalog13 Root inventory adds one source-built glove; the old demo stays
// one blade. Detail0 is admitted by the explicitly NEW mask1/detail-bit rule.
public static class MobileLuohanWeaponCatalog
{
    public const int StorageVersion=2;
    public const string Policy="NEW-root-blade-and-source-glove-inventory-v1";
    public const string InitialGrant="NEW-fresh-root-initial-flying-fish-hand";
    public const uint Type=1005;
    public const int SourceInstanceId=2,Genre=0,Detail=0,Particular=3,Weight=35;
    public const string Name="飞鱼手";
    public const string SourceSha256=MobileTumoWeaponCatalog.SourceSha256;
    public static uint WireGuid(uint character)
    {
        if(character is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("mobile_luohan_weapon_character_domain");
        return 0x65000000u|character;
    }
}

// NEW catalog18 Root inventory adds a separately source-built Detail8 staff.
// Original faction/learning qualification is not granted by this test receipt.
public static class MobileFuhuWeaponCatalog
{
    public const int StorageVersion=3;
    public const string Policy="NEW-root-blade-glove-staff-inventory-v1";
    public const string InitialGrant="NEW-fresh-root-initial-tin-staff";
    public const uint Type=1010;
    public const int SourceInstanceId=3,Genre=0,Detail=8,Particular=86,Weight=30;
    public const string Name="锡杖";
    public const string SourceSha256=MobileTumoWeaponCatalog.SourceSha256;
    public static uint WireGuid(uint character)
    {
        if(character is 0 or >=MobileTumoWeaponCatalog.CharacterLimitExclusive)
            throw new InvalidDataException("mobile_fuhu_weapon_character_domain");
        return 0x66000000u|character;
    }
}
