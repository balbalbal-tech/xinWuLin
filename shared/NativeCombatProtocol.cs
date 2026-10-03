namespace Jianxia2.Shared;
/// <summary>New transport events carrying source identities; not recovered legacy messages.</summary>
public sealed record NativeCombatEvent
{
    public long Sequence {get;init;} public string Kind {get;init;}="";
    public string ActorKind {get;init;}="";public uint ActorId {get;init;}public uint ActorGeneration {get;init;}
    public string TargetKind {get;init;}="";public uint TargetId {get;init;}public uint TargetGeneration {get;init;}
    public uint SourceSpellId {get;init;}public long AtUnixMs {get;init;}public long ImpactAtUnixMs {get;init;}public long EndsAtUnixMs {get;init;}
    public string Animation {get;init;}="";public string Effect {get;init;}="";public int Damage {get;init;}
}
public sealed record NativeCombatInfo
{
    public bool Enabled {get;init;}public string Ruleset {get;init;}="";public string HostProvenance {get;init;}="NEW_RECONSTRUCTION";
    public int SourceMonsterSpawns {get;init;}public int SourceRespawnEnabled {get;init;}public List<uint> QuarantinedSpawnIds {get;init;}=[];
    public int BasicImpactMs {get;init;}public int BasicLockMs {get;init;}public float BasicRange {get;init;}
    public string AiPolicy {get;init;}="";public string CorpseRespawnPolicy {get;init;}="";
}
