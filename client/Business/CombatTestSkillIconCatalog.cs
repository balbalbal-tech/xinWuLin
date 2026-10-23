// Configuration-backed NEW display-only cross-version name join; no gameplay authority.
// Original spell ID -> icon ID -> sprite assignments are preserved exactly.
namespace Jianxia2.Client.Business;

public sealed record CombatTestSkillIconIdentity(int GsSkillId, string Name, int Faction, int Route,
    int ClientSkillId, int IconId, string IconKey, int SourceGsSkillId, string ClientSkillName)
{ public bool FamilyIcon => SourceGsSkillId != GsSkillId; }

public static class CombatTestSkillIconCatalog
{
    public const string JoinKind = "new-exact-root-name-or-explicit-gs-family-display-only";
    public const string OriginalCodeCommit = "28a9d045635b830e32b03ef55364de13c1c4f6d8";
    public const string OriginalAssetCommit = "10997606fbcb870f23762487239e6a5fa9f7db72";
    public const string RuntimeSourceSha256 = "e486762fff513d7fc0bb34ff35b725c63c27b4b2d383719a2ccb84dfb5022a3f";
    private static readonly IReadOnlyList<CombatTestSkillIconIdentity> Rows = SourceSkillPresentationCatalog.Current.Icons;
    private static readonly IReadOnlyDictionary<int, CombatTestSkillIconIdentity> ById =
        Rows.ToDictionary(row => row.GsSkillId);
    public static IReadOnlyList<CombatTestSkillIconIdentity> Entries { get; } = Rows;

    public static bool TryResolve(int gsSkillId, string? name, int faction, int route, int sourceClientSkillId,
        out CombatTestSkillIconIdentity? identity)
    {
        identity = null;
        if (!ById.TryGetValue(gsSkillId, out var row) ||
            !string.Equals(name, row.Name, StringComparison.Ordinal) || faction != row.Faction || route != row.Route ||
            sourceClientSkillId < 0 || (sourceClientSkillId != 0 && sourceClientSkillId != row.ClientSkillId)) return false;
        identity = row; return true;
    }
}
