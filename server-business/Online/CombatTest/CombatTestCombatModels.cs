using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.Adventure;
namespace Jianxia2.BusinessHost.CombatTest;

internal sealed class StoredCombatTestCombat
{
    [JsonRequired] public string PolicyId { get; set; } = CombatTestCombatService.PolicyId;
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DeploymentId { get; set; }
    [JsonRequired] public string Epoch { get; set; } = "";
    [JsonRequired] public string RulesSha256 { get; set; } = "";
    [JsonRequired] public string SourceCatalogSha256 { get; set; } = "";
    [JsonRequired] public AdventurePosition ReturnPosition { get; set; }
    [JsonRequired] public uint RandomSeed { get; set; }
    [JsonRequired] public long CooldownUntilMs { get; set; }
    [JsonRequired] public long LastEventId { get; set; }
    [JsonRequired] public int SpawnGeneration { get; set; } = 1;
    [JsonRequired] public Dictionary<long, StoredCombatTestMonster> Monsters { get; set; } = [];
    [JsonRequired] public List<CombatTestCombatEvent> Events { get; set; } = [];
    [JsonRequired] public List<StoredCombatTestResolution> Resolutions { get; set; } = [];
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<StoredCombatTestRespawn>? Respawns { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredCombatTestPopulationUpgrade? PopulationUpgrade { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public List<StoredCombatTestApproach>? Moves { get; set; }
}
internal sealed class StoredCombatTestMonster
{
    [JsonRequired] public long EntityId { get; set; }
    [JsonRequired] public int Generation { get; set; }
    [JsonRequired] public long Revision { get; set; } = 1;
    [JsonRequired] public string SourceKey { get; set; } = "";
    [JsonRequired] public string TemplateKey { get; set; } = "";
    [JsonRequired] public string Name { get; set; } = "";
    [JsonRequired] public string ModelResource { get; set; } = "";
    [JsonRequired] public AdventurePosition Position { get; set; }
    [JsonRequired] public int Level { get; set; }
    [JsonRequired] public int Hp { get; set; }
    [JsonRequired] public int MaxHp { get; set; }
    [JsonRequired] public int PhysicalMin { get; set; }
    [JsonRequired] public int PhysicalMax { get; set; }
    [JsonRequired] public int OuterDefense { get; set; }
    [JsonRequired] public int InnerDefense { get; set; }
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? RespawnDueUnixMs { get; set; }
}
internal sealed record CombatTestMonsterSeed(string SourceKey,string TemplateKey,string Name,string ModelResource,
    AdventurePosition Position,int Level,int MaxHp,int PhysicalMin,int PhysicalMax,int OuterDefense,int InnerDefense);

internal sealed class StoredCombatTestResolution
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public CombatTestSourcePrimaryAccepted? SourcePrimary { get; set; }
    // Null/absent is historical SINGLE impact, including skill 2439. Never
    // infer the policy from SkillId while replaying old committed rows.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? AreaPolicyId { get; set; }
    // Only actual travel-out/reset commits record deployment. Missing historical
    // records replay the five original instances; reading never upgrades them.
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? DeploymentId { get; set; }
    [JsonRequired] public CombatTestActionRequest Intent { get; set; } = new();
    [JsonRequired] public long UnixMs { get; set; }
    [JsonRequired] public AdventurePosition Position { get; set; }
    [JsonRequired] public Dictionary<int,long> Equipment { get; set; } = [];
}

// NEW server-owned journal. It is merged at the actual client-receipt cursor;
// no client action or nonce is manufactured for a timer transition.
internal sealed class StoredCombatTestRespawn
{
    [JsonRequired] public string PolicyId { get; set; } = "new-test-field-respawn-10seconds-v1";
    [JsonRequired] public int AfterReceiptCount { get; set; }
    [JsonRequired] public long UnixMs { get; set; }
    [JsonRequired] public string Epoch { get; set; } = "";
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long TestRevisionBefore { get; set; }
    [JsonRequired] public long TestRevisionAfter { get; set; }
    [JsonRequired] public List<StoredCombatTestRespawnTarget> Targets { get; set; } = [];
}
internal sealed record StoredCombatTestRespawnTarget(long EntityId,int BeforeGeneration,long BeforeRevision,long DueUnixMs);

// At most one official v5 population migration per isolated character history.
// The original receipts and respawns remain unmodified and independently replayed.
internal sealed class StoredCombatTestPopulationUpgrade
{
    [JsonRequired] public string PolicyId { get; set; } = "new-test-population-upgrade-v5";
    [JsonRequired] public int AfterReceiptCount { get; set; }
    [JsonRequired] public long UnixMs { get; set; }
    [JsonRequired] public string Epoch { get; set; } = "";
    [JsonRequired] public string OperationId { get; set; } = "";
    [JsonRequired] public long TestRevisionBefore { get; set; }
    [JsonRequired] public long TestRevisionAfter { get; set; }
    [JsonRequired] public string? BeforeDeployment { get; set; }
    [JsonRequired] public int BeforeMaximumGeneration { get; set; }
}
