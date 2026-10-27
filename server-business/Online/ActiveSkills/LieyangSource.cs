// Historical source digests below are legacy compatibility/provenance IDs, not verified hashes of current file bytes.
namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record LieyangImpactPlan(int Ordinal, int SourceSkillId, int OffsetMilliseconds);
internal sealed record LieyangSlowIntent(int SourceSkillId, string Magic, int MagnitudeRaw,
    int GsPersistTimeRaw, int UnityLiteralDurationMilliseconds)
{
    internal bool IsCommitted => false;
    internal bool RequiresOwnerAndTimingPolicy => true;
}
internal sealed record LieyangCostIntent(int SourceSkillId, string GsDefaultAttribute, int Amount,
    string UnityCareerResource)
{
    internal bool IsCommitted => false;
    internal bool RequiresOwnerAndCommitPolicy => true;
}
internal sealed record LieyangProcSourceSpec(int ParentSourceId, int ChildSourceId, int Level,
    int BaseProbability, int Factor, int NextSourceId, int NextWaitRaw)
{
    internal bool HasExecutionWitness => false;
}
internal sealed record LieyangQiReturnIntent(int SourceSkillId, string Magic, int Amount)
{
    internal bool IsCommitted => false;
    internal bool RequiresProcWitnessAndOwner => true;
}

// Source and an explicit NEW candidate schedule, not root admission or a resource capability.
internal static class LieyangSource
{
    internal const string PrimarySha = "b69df8b12d20ecd3ed946348a5e7a3fa6c2462fb6bbf65e7679382e776fa9e75";
    internal const string SecondarySha = "295cc788db01691f04c4a4a14d75e88379c20f13dfbe4103d0b7621733287e0c";
    internal const string ProcSha = "2e2f567d33dd57ec157837d3ca62b56397d1f2fbebc2b97b85284fe443b89f2a";
    internal const string QiReturnSha = "16d3a9e89e4df3381e23727c88825ac6b3becf456d059bd8b8126c7f463064d3";
    internal const int GsNextWaitRaw = 10, GsCastIntervalRaw = 18, UnityCareerCooldownMilliseconds = 1000;
    internal const string SchedulePolicy = "NEW-lieyang1056-1069-Unity-Cast333-Cleanup599-stop1000-v1";
    internal const string Coverage =
        "GS1056-X100-next1069-rawWait10;GS1069-X120-slowZ15-persistRaw3-sub1070-L1base0-factor0;" +
        "source-Type0-Series7-UseAR1-missile442-not-dispatched;" +
        "GS1056-default-cost_gas_point1-Unity-career-juqi1-and-return1-UNRESOLVED-resource-owner;" +
        "NEW-candidate-stage-aligned-two-impact-schedule-not-GS-wait-unit-recovery;" +
        "no-root-grant-no-resource-commit-no-slow-owner-no-proc-selection";
    private static readonly Lazy<bool> Verified = new(() =>
    {
        ValidateSource(Path.Combine(AppContext.BaseDirectory, "CombatSkills", "Resources"));
        return true;
    });
    internal static void ValidateSource() => _ = Verified.Value;
    internal static void ValidateSource(string root)
    {
        ValidateLua(1056, SourceAssetBytes.ReadBounded(Path.Combine(root, "lieyang", "1056.lua"),262144));
        ValidateLua(1069, SourceAssetBytes.ReadBounded(Path.Combine(root, "lieyang", "1069.lua"),262144));
        ValidateLinkedLua(1070, SourceAssetBytes.ReadBounded(Path.Combine(root, "lieyang", "1070.lua"),262144));
        ValidateLinkedLua(1201, SourceAssetBytes.ReadBounded(Path.Combine(root, "lieyang", "1201.lua"),262144));
        Require(SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skills.txt"),1048576), 1048576, "lieyang_source_table");
        Require(SourceAssetBytes.ReadBounded(Path.Combine(root, "native", "skillfunctions.lua"),65536), 65536, "lieyang_source_functions");
    }
    internal static void ValidateLinkedLua(int id, byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        switch (id)
        {
            case 1070: Require(bytes, 262144, "lieyang_source1070"); break;
            case 1201: Require(bytes, 262144, "lieyang_source1201"); break;
            default: throw new NotSupportedException("lieyang_linked_source_identity");
        }
    }
    internal static void ValidateLua(int id, byte[] bytes)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        switch (id)
        {
            case 1056: Require(bytes, 262144, "lieyang_source1056"); break;
            case 1069: Require(bytes, 262144, "lieyang_source1069"); break;
            default: throw new NotSupportedException("lieyang_source_identity");
        }
    }
    private static void Require(byte[] bytes, int maximum, string reason)
    {
        SourceAssetBytes.Require(bytes,maximum,reason);
    }
    internal static LieyangImpactPlan CandidateImpact(int ordinal)
    {
        ValidateSource();
        return ordinal switch
        {
            1 => new(1, 1056, 333),
            2 => new(2, 1069, 599),
            _ => throw new NotSupportedException("lieyang_impact_ordinal")
        };
    }
    internal static LieyangSlowIntent SlowIntent()
    {
        ValidateSource();
        return new(1069, "state_slow", 15, 3, 3000);
    }
    internal static LieyangCostIntent CostIntent()
    {
        ValidateSource();
        return new(1056, "cost_gas_point", 1, "juqi");
    }
    internal static LieyangProcSourceSpec ProcSpec()
    {
        ValidateSource();
        return new(1069, 1070, 1, 0, 0, 1201, 1);
    }
    internal static LieyangQiReturnIntent QiReturnIntent()
    {
        ValidateSource();
        return new(1201, "imme_agggas_point", 1);
    }
}
