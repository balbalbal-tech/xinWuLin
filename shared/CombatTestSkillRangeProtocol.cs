namespace Jianxia2.Shared;

// NEW opt-in read-only metadata. Not original GS wire, cast admission, or a path-planning allowance.
public static class CombatTestSkillRangeOp { public const ushort Query = 2708, Reply = 2709; }
public sealed record CombatTestSkillRangeRequest : Versioned
{
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public string SkillSession { get; init; } = "";
    public long Revision { get; init; }
    public string ContentSha256 { get; init; } = "";
    public string CatalogSha256 { get; init; } = "";
    public string RulesSha256 { get; init; } = "";
    public int SkillId { get; init; }
    public int Level { get; init; }
}
public sealed record CombatTestSkillRangeReply : Versioned
{
    public ushort RequestOpcode { get; init; } = CombatTestSkillRangeOp.Query;
    public bool Accepted { get; init; }
    public bool Saved { get; init; }
    public string Code { get; init; } = "";
    public uint CharacterId { get; init; }
    public int Generation { get; init; }
    public string SkillSession { get; init; } = "";
    public long Revision { get; init; }
    public string ContentSha256 { get; init; } = "";
    public string CatalogSha256 { get; init; } = "";
    public int SkillId { get; init; }
    public int Level { get; init; }
    public string RulesSha256 { get; init; } = "";
    public double? TargetRange { get; init; }
}
public static class CombatTestSkillRangeContract
{
    public static bool ValidRequest(CombatTestSkillRangeRequest q) => q.Version == 1 &&
        CombatTestSkillSyncCodec.IsSession(q.RequestId) && q.CharacterId > 0 && q.Generation > 0 &&
        CombatTestSkillSyncCodec.IsSession(q.SkillSession) && q.Revision > 0 &&
        CombatTestSkillSyncCodec.IsHash(q.ContentSha256) && CombatTestSkillSyncCodec.IsHash(q.CatalogSha256) &&
        CombatTestSkillSyncCodec.IsHash(q.RulesSha256) && q.SkillId > 0 && q.Level is >= 1 and <= 255;
    public static bool Matches(CombatTestSkillRangeRequest q, CombatTestSkillRangeReply r) =>
        r.Version == 1 && r.RequestOpcode == CombatTestSkillRangeOp.Query && r.RequestId == q.RequestId &&
        r.Accepted && r.Saved && r.Code == "" && r.CharacterId == q.CharacterId && r.Generation == q.Generation &&
        r.SkillSession == q.SkillSession && r.Revision == q.Revision && r.ContentSha256 == q.ContentSha256 &&
        r.CatalogSha256 == q.CatalogSha256 && r.SkillId == q.SkillId && r.Level == q.Level &&
        r.RulesSha256 == q.RulesSha256 && r.TargetRange is double value &&
        double.IsFinite(value) && value is >= .1 and <= 12;
}
