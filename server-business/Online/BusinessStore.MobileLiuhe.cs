using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public LiuheRootSnapshot? LiuheSnapshot{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? LiuhePolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? LiuhePolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? LiuhePolicyFirstSequence{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? LiuheValuePolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? LiuheValuePolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? LiuheValuePolicyFirstSequence{get;init;}
}
internal static class MobileLiuheRootPolicy
{
    internal static bool Is(StoredMobileTumoCast c)=>MobileLiuheRootContract.IsLiuhe(c.DefinitionId);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Is);
        if(first is null)
        {
            if(owner.LiuhePolicyId is not null||owner.LiuhePolicySha256 is not null||owner.LiuhePolicyFirstSequence is not null||
                owner.LiuheValuePolicyId is not null||owner.LiuheValuePolicySha256 is not null||owner.LiuheValuePolicyFirstSequence is not null)
                throw new InvalidDataException("liuhe_marker_without_receipt");
            return;
        }
        if(owner.LiuhePolicyId!=MobileLiuheRootContract.PolicyId||owner.LiuhePolicySha256!=MobileLiuheRootContract.Sha256||owner.LiuhePolicyFirstSequence!=first.Sequence||
            owner.LiuheValuePolicyId!=MobileLiuheRootContract.ValuePolicyId||owner.LiuheValuePolicySha256!=MobileLiuheRootContract.ValueSha256||owner.LiuheValuePolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("liuhe_first_receipt_policy");
        foreach(var c in owner.Casts.Where(Is))
            if(c.SourceSkillId!=110||c.DisplaySkillId!=11798)throw new InvalidDataException("liuhe_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition definition)
    {
        if(!MobileLiuheRootContract.MatchesExecutionDefinition(definition))return owner;
        var first=owner.Casts.FirstOrDefault(Is)??throw new InvalidOperationException("liuhe_accept_receipt_required");
        if(owner.LiuhePolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.LiuhePolicySha256 is not null||owner.LiuhePolicyFirstSequence is not null||
            owner.LiuheValuePolicyId is not null||owner.LiuheValuePolicySha256 is not null||owner.LiuheValuePolicyFirstSequence is not null)
            throw new InvalidOperationException("liuhe_partial_marker");
        return owner with{LiuhePolicyId=MobileLiuheRootContract.PolicyId,LiuhePolicySha256=MobileLiuheRootContract.Sha256,LiuhePolicyFirstSequence=first.Sequence,
            LiuheValuePolicyId=MobileLiuheRootContract.ValuePolicyId,LiuheValuePolicySha256=MobileLiuheRootContract.ValueSha256,LiuheValuePolicyFirstSequence=first.Sequence};
    }
    internal static LiuheRootSnapshot Capture(OnlineState state,uint id)=>LiuheFiniteValuePolicy.Capture(state,id);
    internal static void ValidateAccepted(OnlineState state,uint id,StoredMobileTumoCast c)
    {
        if(!Is(c))
        {
            if(c.LiuheSnapshot is not null)throw new InvalidDataException("liuhe_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=110||c.DisplaySkillId!=11798||c.SkillLevel!=1||c.ManaCost!=(MobileLuohanRootContract.RequirementForDefinitionId(c.DefinitionId)?.Amount??-1)||
            c.BawangSnapshot is not null||c.GunsaoSnapshot is not null||c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||c.OrdinaryMissile is not null||
            c.WuyingThree is not null||c.MeihuaSnapshot is not null||c.LieyangTwo is not null||c.QiongtuSnapshot is not null||
            c.JingangSnapshot is not null||c.JingangCleanup is not null||c.AggregatedQi is not null||c.AggregatedQiExtension is not null||
            c.FollowupImpact is not null||c.FollowupDueAcceptedCoreFrame is not null||c.FollowupSkipReason is not null||c.TargetDefense is not null)
            throw new InvalidDataException("liuhe_snapshot_source_exclusivity");
        LiuheFiniteValuePolicy.ValidateHistorical(state,id,c.LiuheSnapshot);
        var g=c.LiuheSnapshot!.Glove;
        if(g.WeaponGuid!=c.WeaponGuid||g.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("liuhe_accepted_glove_identity");
    }
}
