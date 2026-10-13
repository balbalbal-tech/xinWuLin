namespace Jianxia2.Shared;

// NEW bounded skill stream adaptation. Not the original native GS or Unity wire format.
public static class CombatTestSkillSyncOp
{
    public const ushort Query = 2705, Reply = 2706, Changed = 2707;
}
public sealed record CombatTestSkillSyncRequest : Versioned
{
    public string KnownSession { get; init; } = "";
    public long KnownRevision { get; init; }
    public string KnownHash { get; init; } = "";
    public string CatalogSha256 { get; init; } = "";
}
public sealed record CombatTestSkillSyncReply : Versioned
{
    public ushort RequestOpcode { get; init; }
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public string Code { get; init; } = "";
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public string SkillSession { get; init; } = "";
    public long Revision { get; init; }
    public long BaseRevision { get; init; }
    public string CatalogSha256 { get; init; } = "";
    public string ContentSha256 { get; init; } = "";
    public string BaseHash { get; init; } = "";
    public int Count { get; init; }
    public string Mode { get; init; } = "snapshot";
    public byte[] Data { get; init; } = [];
}
