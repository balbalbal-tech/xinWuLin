using System.Text.Json.Serialization;
namespace Jianxia2.BusinessHost.StarterTown;

internal sealed class StoredStarterTown
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string PolicyId { get; set; } = "";
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string TeacherGuardPolicyId { get; set; } = "";
    [JsonRequired] public int TeacherAntiEnthrallmentLevel { get; set; }
    [JsonRequired] public Dictionary<int, long> Acceptances { get; set; } = [];
    [JsonRequired] public List<StoredTownOmission> OmittedActions { get; set; } = [];
    [JsonRequired] public long TeacherVisitRevision { get; set; }
    [JsonRequired] public Dictionary<int, StoredTownCompletion> Completions { get; set; } = [];
    [JsonRequired] public StoredSoloTeamCheckpoint TeamCheckpoint { get; set; } = new(0,0,null);
    [JsonRequired] public List<StoredSoloTeamEvent> TeamEvents { get; set; } = [];
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public StoredSoloTeam? Team { get; set; }
}
internal sealed record StoredTownOmission(
    [property: JsonRequired] int TaskId, [property: JsonRequired] int ActionId,
    [property: JsonRequired] string PolicyId, [property: JsonRequired] string Status,
    [property: JsonRequired] uint CharacterId, [property: JsonRequired] int CharacterGeneration,
    [property: JsonRequired] long PlayerRevision);
internal sealed record StoredTownCompletion(
    [property: JsonRequired] int TaskId, [property: JsonRequired] uint CharacterId,
    [property: JsonRequired] int CharacterGeneration, [property: JsonRequired] long PlayerRevision,
    [property: JsonRequired] long ExperienceBefore, [property: JsonRequired] long ExperienceAfter,
    [property: JsonRequired] long CashBefore, [property: JsonRequired] long CashAfter,
    [property: JsonRequired] string TeamId, [property: JsonRequired] StoredSoloTeam? TeamAtFinish);
internal sealed record StoredSoloTeamMember([property: JsonRequired] uint CharacterId, [property: JsonRequired] int Generation);
internal sealed record StoredSoloTeam(
    [property: JsonRequired] string TeamId, [property: JsonRequired] string PolicyId,
    [property: JsonRequired] uint LeaderId, [property: JsonRequired] int LeaderGeneration,
    [property: JsonRequired] long CreatedAtRevision, [property: JsonRequired] IReadOnlyList<StoredSoloTeamMember> Members);
internal sealed record StoredSoloTeamEvent(
    [property: JsonRequired] string OperationId, [property: JsonRequired] string Action,
    [property: JsonRequired] string TeamId, [property: JsonRequired] uint CharacterId,
    [property: JsonRequired] int CharacterGeneration, [property: JsonRequired] long PlayerRevision);
internal sealed record StoredSoloTeamCheckpoint([property: JsonRequired] long ThroughRevision, [property: JsonRequired] long AppliedEvents, [property: JsonRequired] StoredSoloTeam? Team);
