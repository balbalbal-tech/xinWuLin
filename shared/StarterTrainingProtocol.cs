namespace Jianxia2.Shared;

// NEW quest273 adapter, never an original GS attack/skill protocol. The selected
// authenticated owner supplies only target intent and an opaque revision context.
public static class StarterTrainingOp
{
    public const ushort StateRequest = 2120, Attack = 2121, Reply = 2122, Changed = 2123;
}
public sealed record StarterTrainingAttackRequest : Versioned
{
    public string Session { get; init; } = "";
    public long ExpectedRevision { get; init; }
    public int TargetId { get; init; }
    public int TargetGeneration { get; init; }
}
public sealed record StarterTrainingTarget(int TargetId, int Generation, string Name, int GsMap,
    int ClientMap, Vec3 Position, int Hp, int MaxHp, bool DeathCredited);
public sealed record StarterTrainingState
{
    public uint CharacterId { get; init; }
    public int CharacterGeneration { get; init; }
    public long Revision { get; init; }
    public string MovementSession { get; init; } = "";
    public long PositionRevision { get; init; }
    public string Session { get; init; } = "";
    public long SessionExpiresUnixMs { get; init; }
    public string PolicyId { get; init; } = "";
    public string SourceCatalogSha256 { get; init; } = "";
    public bool Adopted { get; init; }
    public bool QuestAccepted { get; init; }
    public bool QuestCompleted { get; init; }
    public int KillCount { get; init; }
    public int RequiredKills { get; init; }
    public bool TriggerCompleted { get; init; }
    public int AttackDamage { get; init; }
    public int AttackCooldownMs { get; init; }
    public double AttackRange { get; init; }
    public long ServerUnixMs { get; init; }
    public long NextAttackUnixMs { get; init; }
    public IReadOnlyList<StarterTrainingTarget> Targets { get; init; } = [];
}
public sealed record StarterTrainingReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Enabled { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public bool WasReplay { get; init; }
    public string Code { get; init; } = "";
    public StarterTrainingState? State { get; init; }
}
