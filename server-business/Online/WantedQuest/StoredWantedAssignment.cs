using System.Text.Json.Serialization;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.WantedQuest;

// Explicit stopped-server import only. These are never accepted as wire requests.
public sealed class TrustedWantedImport
{
    [JsonRequired] public int Version { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public List<ImportedWantedAssignment> Assignments { get; set; } = [];
}
public sealed class ImportedWantedAssignment
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public long TargetIdentity { get; set; }
    [JsonRequired] public long TargetGeneration { get; set; }
    [JsonRequired] public string TargetName { get; set; } = "";
    [JsonRequired] public string PlayerSex { get; set; } = "";
    [JsonRequired] public string SourceCommit { get; set; } = "";
    [JsonRequired] public int KillerId { get; set; }
    [JsonRequired] public int PositionId { get; set; }
    [JsonRequired] public string TemplateName { get; set; } = "";
    [JsonRequired] public int Map { get; set; }
    [JsonRequired] public int RawWorldX { get; set; }
    [JsonRequired] public int RawWorldY { get; set; }
    [JsonRequired] public long[] RawSpawnArguments { get; set; } = [];
    [JsonRequired] public string ScriptBinding { get; set; } = "";
    [JsonRequired] public long LifetimeSeconds { get; set; }
    [JsonRequired] public long Timer500Handle { get; set; }
    [JsonRequired] public bool Timer500Active { get; set; }
    [JsonRequired] public Dictionary<int, long> Tasks { get; set; } = [];
}

internal sealed class StoredWantedAssignment
{
    [JsonRequired] public uint CharacterId { get; set; }
    [JsonRequired] public int CharacterGeneration { get; set; }
    [JsonRequired] public string AssignmentId { get; set; } = "";
    [JsonRequired] public long Revision { get; set; }
    [JsonRequired] public string ProvenanceKind { get; set; } = "";
    [JsonRequired] public string ProvenanceDescription { get; set; } = "";
    [JsonRequired] public string SourceCommit { get; set; } = "";
    [JsonRequired] public int ImportedLevel { get; set; }
    [JsonRequired] public int KillerId { get; set; }
    [JsonRequired] public int PositionId { get; set; }
    [JsonRequired] public string TemplateName { get; set; } = "";
    [JsonRequired] public long TargetIdentity { get; set; }
    [JsonRequired] public long TargetGeneration { get; set; }
    [JsonRequired] public string TargetName { get; set; } = "";
    [JsonRequired] public string PlayerSex { get; set; } = "";
    [JsonRequired] public int Map { get; set; }
    [JsonRequired] public int RawWorldX { get; set; }
    [JsonRequired] public int RawWorldY { get; set; }
    [JsonRequired] public long[] RawSpawnArguments { get; set; } = [];
    [JsonRequired] public string ScriptBinding { get; set; } = "";
    [JsonRequired] public long LifetimeSeconds { get; set; }
    [JsonRequired] public bool Active { get; set; }
    [JsonRequired] public long Timer500Handle { get; set; }
    [JsonRequired] public bool Timer500Active { get; set; }
    [JsonRequired] public Dictionary<int, long> Tasks { get; set; } = [];
    // A durable reservation makes an interrupted call unavailable after restart.
    // It is never replayed, including when its random draw/effects could not be saved.
    [JsonRequired] public string PendingEntry { get; set; } = "";
    [JsonRequired] public long NextEventSequence { get; set; } = 1;
    [JsonRequired] public List<WantedEventView> Events { get; set; } = [];
}
