using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public BawangRootSnapshot? BawangSnapshot{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BawangPolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BawangPolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? BawangPolicyFirstSequence{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BawangValuePolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? BawangValuePolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? BawangValuePolicyFirstSequence{get;init;}
}
internal static class MobileBawangRootPolicy
{
    internal static bool Is(StoredMobileTumoCast c)=>MobileBawangRootContract.IsBawang(c.DefinitionId);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Is);
        if(first is null)
        {
            if(owner.BawangPolicyId is not null||owner.BawangPolicySha256 is not null||owner.BawangPolicyFirstSequence is not null||
                owner.BawangValuePolicyId is not null||owner.BawangValuePolicySha256 is not null||owner.BawangValuePolicyFirstSequence is not null)
                throw new InvalidDataException("bawang_marker_without_receipt");
            return;
        }
        if(owner.BawangPolicyId!=MobileBawangRootContract.PolicyId||owner.BawangPolicySha256!=MobileBawangRootContract.Sha256||owner.BawangPolicyFirstSequence!=first.Sequence||
            owner.BawangValuePolicyId!=MobileBawangRootContract.ValuePolicyId||owner.BawangValuePolicySha256!=MobileBawangRootContract.ValueSha256||owner.BawangValuePolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("bawang_first_receipt_policy");
        foreach(var c in owner.Casts.Where(Is))
            if(c.SourceSkillId!=107||c.DisplaySkillId!=11793)throw new InvalidDataException("bawang_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition definition)
    {
        if(!MobileBawangRootContract.MatchesExecutionDefinition(definition))return owner;
        var first=owner.Casts.FirstOrDefault(Is)??throw new InvalidOperationException("bawang_accept_receipt_required");
        if(owner.BawangPolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.BawangPolicySha256 is not null||owner.BawangPolicyFirstSequence is not null||
            owner.BawangValuePolicyId is not null||owner.BawangValuePolicySha256 is not null||owner.BawangValuePolicyFirstSequence is not null)
            throw new InvalidOperationException("bawang_partial_marker");
        return owner with{BawangPolicyId=MobileBawangRootContract.PolicyId,BawangPolicySha256=MobileBawangRootContract.Sha256,BawangPolicyFirstSequence=first.Sequence,
            BawangValuePolicyId=MobileBawangRootContract.ValuePolicyId,BawangValuePolicySha256=MobileBawangRootContract.ValueSha256,BawangValuePolicyFirstSequence=first.Sequence};
    }
    internal static BawangRootSnapshot Capture(OnlineState state,uint id)=>BawangFiniteValuePolicy.Capture(state,id);
    internal static void ValidateAccepted(OnlineState state,uint id,StoredMobileTumoCast c)
    {
        if(!Is(c))
        {
            if(c.BawangSnapshot is not null)throw new InvalidDataException("bawang_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=107||c.DisplaySkillId!=11793||c.SkillLevel!=1||c.ManaCost!=(MobileLuohanRootContract.RequirementForDefinitionId(c.DefinitionId)?.Amount??-1)||
            c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||c.OrdinaryMissile is not null||
            c.WuyingThree is not null||c.MeihuaSnapshot is not null||c.LieyangTwo is not null||c.QiongtuSnapshot is not null||
            c.JingangSnapshot is not null||c.JingangCleanup is not null||c.AggregatedQi is not null||c.AggregatedQiExtension is not null||
            c.FollowupImpact is not null||c.FollowupDueAcceptedCoreFrame is not null||c.FollowupSkipReason is not null||c.TargetDefense is not null)
            throw new InvalidDataException("bawang_snapshot_source_exclusivity");
        BawangFiniteValuePolicy.ValidateHistorical(state,id,c.BawangSnapshot);
        var g=c.BawangSnapshot!.Glove;
        if(g.WeaponGuid!=c.WeaponGuid||g.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("bawang_accepted_glove_identity");
    }
}
