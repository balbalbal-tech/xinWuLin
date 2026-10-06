using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
namespace Jianxia2.BusinessHost.PlayerGrowth;

public sealed record PlayerGrowthPolicy
{
    public const string Contract = "new-manual-player-growth-86-87-v1";
    public const string Refresh = "new-declared-base-plus-gains-preserve-hp-v1";
    public const string Effects = "new-destiny-flat-attack-poison-resistance-v1";
    public const string BytePolicy = "new-one-based-little-endian-byte-v1";
    public const string TimerPolicy = "new-online-deferred-one-shot-1000ms-no-replay-v1";
    public const string ClockPolicy = "new-utc-unix-seconds-int32-v1";
    [JsonRequired] public int Version { get; init; }
    [JsonRequired] public string Id { get; init; } = "";
    [JsonRequired] public string Provenance { get; init; } = "";
    [JsonRequired] public string RefreshPolicy { get; init; } = "";
    [JsonRequired] public string EffectPolicy { get; init; } = "";
    [JsonRequired] public string SetBytePolicy { get; init; } = "";
    [JsonRequired] public string TriggerPolicy { get; init; } = "";
    [JsonRequired] public string TimePolicy { get; init; } = "";
    [JsonRequired] public int TriggerDelayMilliseconds { get; init; }
    [JsonRequired] public WantedCombatProfile BaseProfile { get; init; } = null!;
    [JsonRequired] public int MaxHpGain { get; init; }
    [JsonRequired] public int AttackGain { get; init; }
    [JsonRequired] public int HitGain { get; init; }
    [JsonRequired] public int DodgeGain { get; init; }
    [JsonRequired] public int FixedDefenseGain { get; init; }
    public void Validate()
    {
        if (Version != 1 || Id != Contract || !ExperienceAuthority.Observation(Provenance) || !Provenance.StartsWith("NEW ", StringComparison.Ordinal) ||
            RefreshPolicy != Refresh || EffectPolicy != Effects || SetBytePolicy != BytePolicy || TriggerPolicy != TimerPolicy || TimePolicy != ClockPolicy ||
            TriggerDelayMilliseconds != 1000 || BaseProfile is null || MaxHpGain is < 1 or > 100000 || AttackGain is < 1 or > 10000 || HitGain is < 0 or > 10000 ||
            DodgeGain is < 0 or > 10000 || FixedDefenseGain is < 0 or > 10000 || BaseProfile.Revision > 999997)
            throw new InvalidDataException("player_growth_policy_schema");
        BaseProfile.Validate(); Derive(0, 0).Validate();
    }
    internal WantedCombatProfile Derive(long destiny, int effectCount)
    {
        var s = BaseProfile.Stats;
        return new(Id, checked(BaseProfile.Revision + 1 + effectCount), Provenance,
            s with { MaxHp = checked(s.MaxHp + MaxHpGain), AttackMinimum = checked(s.AttackMinimum + AttackGain + (int)destiny),
                AttackMaximumExclusive = checked(s.AttackMaximumExclusive + AttackGain + (int)destiny), Hit = checked(s.Hit + HitGain),
                Dodge = checked(s.Dodge + DodgeGain), FixedDefense = checked(s.FixedDefense + FixedDefenseGain) });
    }
}

// All facts are explicit observations or declared NEW profile values. Zero and false
// are required JSON members; absence in old saves never invents an actor fact.
public sealed record PlayerGrowthContext
{
    [JsonRequired] public string ProvenanceKind { get; init; } = "";
    [JsonRequired] public string Observation { get; init; } = "";
    [JsonRequired] public bool UpgradeForbidden { get; set; }
    [JsonRequired] public int PkEnmity { get; init; }
    [JsonRequired] public Dictionary<int, long> Tasks { get; init; } = [];
    [JsonRequired] public int ActorNpcIndex { get; init; }
    [JsonRequired] public int BehaviorStatus { get; init; }
    [JsonRequired] public int EquippedBookIndex { get; init; }
    [JsonRequired] public PlayerGrowthOwnedBook? OwnedBook { get; init; }
    [JsonRequired] public string BookSubDataKind { get; init; } = "";
    [JsonRequired] public bool BookSubDataBoolean { get; init; }
    [JsonRequired] public double BookSubDataNumber { get; init; }
    [JsonRequired] public int ReadSpeed { get; set; }
    [JsonRequired] public bool InitialEffectsEmpty { get; init; }
    [JsonRequired] public bool ExistingTrigger2024 { get; init; }
    [JsonRequired] public int NextTriggerHandle { get; set; }
    internal void Validate()
    {
        if (!ExperienceAuthority.Provenance(ProvenanceKind) || !ExperienceAuthority.Observation(Observation) || Tasks is not { Count: 3 } ||
            !new[] { 3510, 1538, 2499 }.All(Tasks.ContainsKey) || Tasks.Values.Any(v => v is < int.MinValue or > int.MaxValue) ||
            Tasks[3510] is < 0 or > 10000 || ActorNpcIndex < 1 || BehaviorStatus is < 0 or > 23 || EquippedBookIndex < 0 ||
            BookSubDataKind is not ("nil" or "boolean" or "number") || !double.IsFinite(BookSubDataNumber) ||
            ReadSpeed is < 0 or > 9999999 || !InitialEffectsEmpty || ExistingTrigger2024 || NextTriggerHandle < 1 ||
            (EquippedBookIndex == 0 ? OwnedBook is not null || BookSubDataKind == "number" || BookSubDataKind == "boolean" && BookSubDataBoolean : OwnedBook is null))
            throw new InvalidDataException("player_growth_context_schema");
    }
}
public sealed record PlayerGrowthOwnedBook(
    [property: JsonRequired] string ItemIdentity, [property: JsonRequired] uint CharacterId,
    [property: JsonRequired] int CharacterGeneration, [property: JsonRequired] int ItemIndex,
    [property: JsonRequired] int EquipmentSlot, [property: JsonRequired] string Provenance);
public sealed record TrustedPlayerGrowthImport
{
    [JsonRequired] public int Version { get; init; }
    [JsonRequired] public List<ImportedPlayerGrowth> Players { get; init; } = [];
}
public sealed record ImportedPlayerGrowth
{
    [JsonRequired] public uint CharacterId { get; init; }
    [JsonRequired] public int CharacterGeneration { get; init; }
    [JsonRequired] public long ProfileGeneration { get; init; }
    [JsonRequired] public long ExpectedActorRevision { get; init; }
    [JsonRequired] public long ExpectedLifecycleRevision { get; init; }
    [JsonRequired] public long ExpectedCombatRevision { get; init; }
    [JsonRequired] public long Potential { get; init; }
    [JsonRequired] public PlayerGrowthPolicy Policy { get; init; } = null!;
    [JsonRequired] public PlayerGrowthContext Context { get; init; } = null!;
}
internal sealed class StoredPlayerGrowth
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public PlayerGrowthPolicy Policy { get; set; } = null!;
    [JsonRequired] public PlayerGrowthContext Context { get; set; } = null!;
    [JsonRequired] public List<StoredGrowthEffect> Effects { get; set; } = [];
    [JsonRequired] public StoredGrowthTimer? Timer { get; set; }
    [JsonRequired] public StoredGrowthReceipt? Receipt { get; set; }
}
internal sealed record StoredGrowthEffect([property: JsonRequired] string Name, [property: JsonRequired] long Amount,
    [property: JsonRequired] int SourceId);
internal sealed class StoredGrowthTimer
{
    [JsonRequired] public long Handle { get; set; }
    [JsonRequired] public string Phase { get; set; } = "Created";
    [JsonRequired] public DateTimeOffset? DueUtc { get; set; }
    [JsonRequired] public bool ReadSpeedApplied { get; set; }
    [JsonRequired] public bool TaskApplied { get; set; }
    [JsonRequired] public long? TaskValue { get; set; }
}
internal sealed class StoredGrowthReceipt
{
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long AcceptedRevision { get; set; }
    [JsonRequired] public long LifecycleRevision { get; set; }
    [JsonRequired] public long CombatRevision { get; set; }
    [JsonRequired] public long ActorRevision { get; set; }
    [JsonRequired] public long ExperienceBefore { get; set; }
    [JsonRequired] public long PotentialBefore { get; set; }
    [JsonRequired] public int HpBefore { get; set; }
    [JsonRequired] public long Task3510Before { get; set; }
    [JsonRequired] public long Task1538Before { get; set; }
    [JsonRequired] public long Task2499Before { get; set; }
    [JsonRequired] public int ReadSpeedBefore { get; set; }
    [JsonRequired] public string Phase { get; set; } = "Reserved";
    [JsonRequired] public bool ArithmeticApplied { get; set; }
    [JsonRequired] public bool CallbackCompleted { get; set; }
    [JsonRequired] public List<string> SourceReceipts { get; set; } = [];
    [JsonRequired] public string Code { get; set; } = "";
}
