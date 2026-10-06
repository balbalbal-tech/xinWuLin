using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedCombat.Experience;

namespace Jianxia2.BusinessHost.WantedCombat;

// Stop-only trusted import. No combat packet can import identity, HP, RNG, experience or counters.
public sealed class TrustedWantedCombatImport
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public List<ImportedWantedCombatPlayer> Players { get; set; } = [];
}
public sealed class ImportedWantedCombatPlayer
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public WantedCombatProfile Profile { get; set; } = null!;
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public int ObservedLevel { get; set; }
    [JsonRequired] public long Experience { get; set; }
    [JsonRequired] public long NextLevelExperience { get; set; }
    [JsonRequired] public string ExperienceObservation { get; set; } = "";
    [JsonRequired] public Dictionary<int, long> LingShiCounters { get; set; } = [];
}

internal sealed class StoredWantedCombat
{
    [JsonRequired] public int Version { get; set; } = 1;
    // Never reuse IDs, even after tombstone retirement. The one-past value may be int.MaxValue+1.
    [JsonRequired] public long NextEntityId { get; set; } = 1;
    [JsonRequired] public long NextEntityGeneration { get; set; } = 1;
    [JsonRequired] public string ProfileSetId { get; set; } = "";
    [JsonRequired] public int ConfigurationRevision { get; set; }
    [JsonRequired] public string ConfigurationSha256 { get; set; } = "";
    [JsonRequired] public Dictionary<uint, StoredWantedCombatPlayer> Players { get; set; } = [];
    [JsonRequired] public Dictionary<int, StoredWantedEntity> Entities { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KnownExperiencePolicy? ExperiencePolicy { get; set; }
}
internal sealed class StoredWantedCombatPlayer
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public WantedCombatProfile Profile { get; set; } = null!;
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public string Status { get; set; } = "alive";
    [JsonRequired] public int ObservedLevel { get; set; }
    [JsonRequired] public long Experience { get; set; }
    [JsonRequired] public long NextLevelExperience { get; set; }
    [JsonRequired] public string ExperienceObservation { get; set; } = "";
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public KnownExperienceFacts? ExperienceFacts { get; set; }
    [JsonRequired] public Dictionary<int, long> LingShiCounters { get; set; } = [];
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public uint AttackRng { get; set; }
    [JsonRequired] public uint ProbabilityRng { get; set; }
    [JsonRequired] public DateTimeOffset? NextPlayerAttackUtc { get; set; }
    [JsonRequired] public long NextEventSequence { get; set; } = 1;
    [JsonRequired] public List<WantedCombatEventView> Events { get; set; } = [];
}

// Exact scalar provenance from the protected Lua call, including unknown trailing native arguments.
// String is base64 of original script bytes, not a lossy decoded substitute.
internal sealed record WantedCreationArgument(
    [property: JsonRequired] string Kind,
    [property: JsonRequired] long Integer,
    [property: JsonRequired] double Number,
    [property: JsonRequired] string BytesBase64)
{
    internal static WantedCreationArgument Int(long value) => new("integer", value, 0, "");
    internal static WantedCreationArgument Num(double value) => new("number", 0, value, "");
    internal static WantedCreationArgument Text(byte[] value) => new("string", 0, 0, Convert.ToBase64String(value));
    internal static WantedCreationArgument Nil => new("nil", 0, 0, "");
}
internal sealed class StoredWantedEntity
{
    [JsonRequired] public int EntityId { get; set; }
    [JsonRequired] public long EntityGeneration { get; set; }
    [JsonRequired] public uint OwnerCharacterId { get; set; }
    [JsonRequired] public int OwnerCharacterGeneration { get; set; }
    [JsonRequired] public long ProfileGeneration { get; set; }
    [JsonRequired] public string EncounterId { get; set; } = "";
    [JsonRequired] public int TemplateId { get; set; }
    [JsonRequired] public string Kind { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public WantedCombatProfile Profile { get; set; } = null!;
    [JsonRequired] public int Map { get; set; }
    [JsonRequired] public int RawWorldX { get; set; }
    [JsonRequired] public int RawWorldY { get; set; }
    [JsonRequired] public List<WantedCreationArgument> CreationArguments { get; set; } = [];
    [JsonRequired] public DateTimeOffset CreatedUtc { get; set; }
    [JsonRequired] public DateTimeOffset? DeadlineUtc { get; set; }
    [JsonRequired] public DateTimeOffset? NextNpcAttackUtc { get; set; }
    [JsonRequired] public string Script { get; set; } = "";
    [JsonRequired] public string Status { get; set; } = "talk";
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public StoredWantedDeathReceipt? Death { get; set; }
}
internal sealed class StoredWantedDeathReceipt
{
    [JsonRequired] public string ReceiptId { get; set; } = "";
    [JsonRequired] public int EntityId { get; set; }
    [JsonRequired] public long EntityGeneration { get; set; }
    [JsonRequired] public uint OwnerCharacterId { get; set; }
    [JsonRequired] public string EncounterId { get; set; } = "";
    [JsonRequired] public long ProfileGeneration { get; set; }
    // Captured before source can clear the entity script or lifetime.
    [JsonRequired] public string SourceScript { get; set; } = "";
    [JsonRequired] public string SourceOperationId { get; set; } = "";
    [JsonRequired] public string State { get; set; } = "pending";
    [JsonRequired] public string ResultCode { get; set; } = "";
    [JsonRequired] public DateTimeOffset AtUtc { get; set; }
}
internal sealed record WantedCombatResult(bool Accepted, string Code, IReadOnlyList<WantedCombatEventView> Events);
