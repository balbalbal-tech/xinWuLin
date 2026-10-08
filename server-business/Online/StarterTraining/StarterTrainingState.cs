using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.Adventure;

namespace Jianxia2.BusinessHost.StarterTraining;

internal sealed class StoredStarterTraining
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string PolicyId { get; set; } = "";
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long PreviousPlayerRevision { get; set; }
    [JsonRequired] public int TriggerTemplateId { get; set; }
    [JsonRequired] public int TriggerCustomId { get; set; }
    [JsonRequired] public int MainTaskNew11B { get; set; }
    [JsonRequired] public int KillCount { get; set; }
    [JsonRequired] public bool TriggerCompleted { get; set; }
    [JsonRequired] public long NextAttackUnixMs { get; set; }
    [JsonRequired] public List<StoredStarterTrainingTarget> Targets { get; set; } = [];
    [JsonRequired] public List<StoredStarterTrainingHit> Hits { get; set; } = [];
    [JsonRequired] public List<StoredStarterTrainingDeath> Deaths { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public StoredStarterTrainingCompletion? Completion { get; set; }
}
internal sealed class StoredStarterTrainingTarget
{
    [JsonRequired] public int TargetId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public uint OwnerId { get; set; }
    [JsonRequired] public int OwnerGeneration { get; set; }
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public AdventurePosition Position { get; set; }
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public int MaxHp { get; set; }
}
internal sealed record StoredStarterTrainingHit(
    [property: JsonRequired] int TargetId, [property: JsonRequired] int TargetGeneration,
    [property: JsonRequired] uint OwnerId, [property: JsonRequired] int OwnerGeneration,
    [property: JsonRequired] int HpBefore, [property: JsonRequired] int HpAfter,
    [property: JsonRequired] long PlayerRevision, [property: JsonRequired] long UnixMs);
internal sealed record StoredStarterTrainingDeath(
    [property: JsonRequired] int TargetId, [property: JsonRequired] int TargetGeneration,
    [property: JsonRequired] uint OwnerId, [property: JsonRequired] int OwnerGeneration,
    [property: JsonRequired] string TargetName, [property: JsonRequired] long PlayerRevision);
internal sealed record StoredStarterTrainingCompletion(
    [property: JsonRequired] uint CharacterId, [property: JsonRequired] int CharacterGeneration,
    [property: JsonRequired] long PlayerRevision, [property: JsonRequired] long ExperienceBefore,
    [property: JsonRequired] long ExperienceAfter, [property: JsonRequired] long CashBefore,
    [property: JsonRequired] long CashAfter);
