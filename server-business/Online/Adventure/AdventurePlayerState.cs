using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.Adventure;

// NEW signed Q16.16 is the sole normal-player position authority. Actor integer
// coordinates are checked derived views, never a second independently writable position.
internal readonly record struct AdventurePosition(
    [property: JsonRequired] int Map, [property: JsonRequired] long XQ16, [property: JsonRequired] long YQ16)
{
    internal const long Scale = 65536;
    [JsonIgnore] public int ScriptX => ScriptCoordinate(XQ16);
    [JsonIgnore] public int ScriptY => ScriptCoordinate(YQ16);
    internal static int ScriptCoordinate(long value)
    {
        long result = value / Scale;
        if (value < 0 && value % Scale != 0) result--;
        return checked((int)result);
    }
}

internal sealed class StoredAdventurePlayer
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRetaliation.StoredOrdinaryRetaliation? Retaliation {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryLethalTraining.StoredLethalTraining? LethalTraining {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinarySparring.StoredOrdinarySparring? OrdinarySparring {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryBandageUse.StoredBandageUses? BandageUses {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryStorage.StoredBandageDiscards? BandageDiscards {get;set;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryLoafDiscard.StoredLoafDiscards? LoafDiscards {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryPractice.StoredOrdinaryPractice? OrdinaryPractice { get; set; }
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public string PolicyId { get; set; } = "";
    [JsonRequired] public int PolicyVersion { get; set; }
    [JsonRequired] public string PolicySha256 { get; set; } = "";
    [JsonRequired] public DateTimeOffset CreatedUtc { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRestCreationManifest? RestCreation { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.Quest293Transactions.Quest293BirthManifest? Quest293Birth { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.HeadgearFocus.HeadgearBirthManifest? HeadgearFocusBirth { get; set; }
    [JsonRequired] public uint AppearanceId { get; set; }
    [JsonRequired] public string Gender { get; set; } = "";
    [JsonRequired] public long Experience { get; set; }
    [JsonRequired] public int Sect { get; set; }
    [JsonRequired] public int Route { get; set; }
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public int MaxHp { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.ActiveSkills.StoredActiveResources? CombatResources { get; set; }
    // Optional operation history only; canonical current stats remain above and in Gameplay.Actor.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.OrdinaryGrowth.StoredOrdinaryGrowth? OrdinaryGrowth { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.NoviceHunting.StoredNoviceHunting? NoviceHunting { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.OrdinaryCrafting.StoredOrdinaryCrafting? OrdinaryCrafting { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.OrdinaryProgression.StoredOrdinaryProgression? OrdinaryProgression { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.OrdinaryStorage.StoredOrdinaryStorage? OrdinaryStorage { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.Headgear.StoredHeadgearUse? HeadgearUse {get;set;}
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.Quest283Transactions.StoredQuest283? Quest283 { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.Quest293Transactions.StoredQuest293? Quest293 { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Quest294Transactions.StoredQuest294? Quest294 { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Quest295Transactions.StoredQuest295? Quest295 { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.StoredOrdinary35Upgrade? Ordinary35Upgrade { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryCombat.StoredOrdinary36Upgrade? Ordinary36Upgrade { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<OrdinaryCombat.Ordinary35CashCheckpoint>? Ordinary35CashCheckpoints { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.FactionTravel.StoredFactionTravel? FactionTravel { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.HeadgearFocus.StoredHeadgearFocus? HeadgearFocus { get; set; }
    [JsonRequired] public AdventurePosition Position { get; set; }
    [JsonRequired] public string MovementProfileId { get; set; } = "";
    [JsonRequired] public int MovementProfileRevision { get; set; }
    [JsonRequired] public StoredAdventureInventory Inventory { get; set; } = new();
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public StoredMobileTaskFlow? MobileTaskFlow { get; set; }
    [JsonRequired] public Dictionary<int, long> Tasks { get; set; } = [];
    // NEW creation policy: version 1 represents the source constructor zero domain,
    // followed by explicit stored overrides. Missing/unknown versions are unsupported.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public int? TaskInitializationVersion { get; set; }
    // Absent means a fully validated legacy starter profile, never unknown state.
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.CityTour.StoredCityTourAdoption? CityTour { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.StarterTraining.StoredStarterTraining? StarterTraining { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.StarterTown.StoredStarterTown? StarterTown { get; set; }
}

// Instances have one actual location: one bag cell or one equipment slot. Slots,
// singleton storage and carrying capacity are NEW policy; source item metadata
// must additionally be admitted by the source item/quest service before any grant.
internal sealed class StoredAdventureInventory
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public int Width { get; set; }
    [JsonRequired] public int Height { get; set; }
    [JsonRequired] public int MaximumWeight { get; set; }
    [JsonRequired] public long NextInstanceId { get; set; } = 1;
    [JsonRequired] public List<long> BagSlots { get; set; } = [];
    [JsonRequired] public Dictionary<int, long> Equipment { get; set; } = [];
    [JsonRequired] public Dictionary<long, StoredAdventureItem> Items { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<long>? StorageSlots { get; set; }
    [JsonIgnore] public int FreeCells => BagSlots.Count(id => id == 0);
    [JsonIgnore] public long CurrentWeight => BagSlots.Where(id=>id!=0).Concat(Equipment.Values).Sum(id => checked((long)Items[id].Weight * Items[id].Quantity));
}
internal sealed class StoredAdventureItem
{
    [JsonRequired] public long InstanceId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public int Genre { get; set; }
    [JsonRequired] public int Detail { get; set; }
    [JsonRequired] public int Particular { get; set; }
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public int Quantity { get; set; }
    [JsonRequired] public int Weight { get; set; }
    [JsonRequired] public int RequiredLevel { get; set; }
    [JsonRequired] public int EquipmentSlot { get; set; }
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
}

internal sealed class StoredAdventureCreation
{
    [JsonRequired] public string Account { get; set; } = "";
    [JsonRequired] public string NonceSha256 { get; set; } = "";
    [JsonRequired] public string RequestSha256 { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.Quest293Transactions.Quest293BirthManifest? Quest293Birth { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public Jianxia2.BusinessHost.HeadgearFocus.HeadgearBirthManifest? HeadgearFocusBirth { get; set; }
    [JsonRequired] public uint AppearanceId { get; set; }
    [JsonRequired] public string Gender { get; set; } = "";
    [JsonRequired] public string PolicyId { get; set; } = "";
    [JsonRequired] public string PolicySha256 { get; set; } = "";
    [JsonRequired] public DateTimeOffset CreatedUtc { get; set; }
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OrdinaryRestCreationManifest? RestCreation { get; set; }
}
internal sealed record AdventureCreationResult(bool Accepted, bool Saved, string Code, uint CharacterId = 0, bool WasReplay = false);
