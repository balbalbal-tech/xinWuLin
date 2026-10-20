using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public JingangRootSnapshot? JingangSnapshot{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public StoredMobileJingangCleanup? JingangCleanup{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? JingangValuePolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? JingangValuePolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? JingangValuePolicyFirstSequence{get;init;}
}
internal sealed record StoredMobileJingangCleanup(
    [property:JsonRequired] int Version,[property:JsonRequired] string PolicyId,[property:JsonRequired] int SourcePhase,
    [property:JsonRequired] int Ordinal,[property:JsonRequired] long ElapsedFromAcceptanceMs);
internal static class MobileJingangRootPolicy
{
    internal const string ValuePolicyId=MobileAggregatedQiExtensionContract.JingangValuePolicyId;
    internal const string ValueRules=MobileAggregatedQiExtensionContract.JingangValueRules;
    internal static string ValueHash=>MobileAggregatedQiExtensionContract.JingangValueSha256;
    internal static void ValidateSourceContract()
    {
        JingangRootCombatArithmetic.ValidateSource();
        string arithmetic=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JingangRootCombatArithmetic.CanonicalRules))).ToLowerInvariant();
        if(arithmetic!=MobileAggregatedQiExtensionContract.JingangArithmeticRulesSha256||JingangRootCombatArithmetic.ProducerHash!=MobileAggregatedQiExtensionContract.JingangProducerSha256)
            throw new InvalidDataException("jingang_typed_provider_hash_mismatch");
    }
    internal const string CleanupPolicy="NEW-jingang2376-cleanup3-accepted-monotonic866-v1";
    internal static bool Is(StoredMobileTumoCast c)=>MobileAggregatedQiExtensionContract.IsJingang(c.DefinitionId);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Is);
        if(first is null)
        {
            if(owner.JingangValuePolicyId is not null||owner.JingangValuePolicySha256 is not null||owner.JingangValuePolicyFirstSequence is not null)
                throw new InvalidDataException("jingang_marker_without_receipt");return;
        }
        if(owner.JingangValuePolicyId!=ValuePolicyId||owner.JingangValuePolicySha256!=ValueHash||owner.JingangValuePolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("jingang_value_receipt_policy");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition d)
    {
        if(!MobileAggregatedQiExtensionContract.IsJingang(d.DefinitionId))return owner;
        var first=owner.Casts.FirstOrDefault(Is)??throw new InvalidOperationException("jingang_accept_receipt_required");
        if(owner.JingangValuePolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.JingangValuePolicySha256 is not null||owner.JingangValuePolicyFirstSequence is not null)throw new InvalidOperationException("jingang_partial_marker");
        return owner with{JingangValuePolicyId=ValuePolicyId,JingangValuePolicySha256=ValueHash,JingangValuePolicyFirstSequence=first.Sequence};
    }
    private static JingangAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileTumoWorld is not{} w||!s.AdventurePlayers.TryGetValue(id,out var p)||
           !s.Gameplay.Actors.TryGetValue(id,out var a)||a.Level!=1||p.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("jingang_finite_world_producer_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,JingangRootCombatArithmetic.ProducerId,JingangRootCombatArithmetic.ProducerHash,w.Policy,w.Sha256,id,p.CharacterGeneration,
            a.Level,p.Route,a.Revision,p.Revision,owner.Revision,10,10,10,10,10);
    }
    internal static JingangRootSnapshot Capture(OnlineState s,uint id)=>JingangRootCombatArithmetic.Capture(s,id,Produce(s,id));
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Is(c)){if(c.JingangSnapshot is not null||c.JingangCleanup is not null)throw new InvalidDataException("jingang_fields_for_other_root");return;}
        if(c.SourceSkillId!=2376||c.DisplaySkillId!=11065||c.SkillLevel!=1||c.ManaCost!=0||
           c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||c.OrdinaryMissile is not null||
           c.MeihuaSnapshot is not null||c.WuyingThree is not null||c.LieyangTwo is not null)
            throw new InvalidDataException("jingang_snapshot_or_source");
        JingangRootCombatArithmetic.ValidateSnapshot(s,id,c.JingangSnapshot);var snapshot=c.JingangSnapshot!;
        if(snapshot.Glove.WeaponGuid!=c.WeaponGuid||snapshot.Glove.WeaponSerial!=c.WeaponSerial)throw new InvalidDataException("jingang_accepted_weapon_mismatch");
        var now=Produce(s,id);var accepted=snapshot.Attributes;
        JingangRootCombatArithmetic.ValidateProducerReplay(snapshot,now with{ActorRevision=accepted.ActorRevision,PlayerRevision=accepted.PlayerRevision,WeaponOwnerRevision=accepted.WeaponOwnerRevision});
    }
    internal static void ValidateCleanup(StoredMobileTumoCast c)
    {
        if(!Is(c)){if(c.JingangCleanup is not null)throw new InvalidDataException("jingang_cleanup_for_other_root");return;}
        if(c.FollowupImpact is not null||c.FirstImpactAcceptedCoreFrame is not null||c.FollowupDueAcceptedCoreFrame is not null||c.FollowupSkipReason is not null)
            throw new InvalidDataException("jingang_forbids_old_followup");
        if(c.RootImpact is null)
        {
            if(c.JingangCleanup is not null||c.Status=="resolved")throw new InvalidDataException("jingang_cleanup_requires_primary");return;
        }
        if(c.JingangCleanup is not{Version:1,PolicyId:CleanupPolicy,SourcePhase:3,Ordinal:1} stage||
           stage.ElapsedFromAcceptanceMs<MobileAggregatedQiExtensionContract.JingangCleanupMilliseconds||c.RootImpact.AcceptedCoreFrame is not null||
           c.RootImpact.OrdinaryCollision is not null||c.RootImpact.Trace.SourceSkillId!=2376||c.RootImpact.Trace.DisplaySkillId!=11065||
           c.RootImpact.Trace.Contract!=JingangRootCombatArithmetic.Contract||c.RootImpact.ResolvedMs<c.AcceptedMs)
            throw new InvalidDataException("jingang_cleanup_phase_or_timing");
    }
    internal static StoredMobileTumoCast AppendCleanup(StoredMobileTumoCast c,long elapsed,StoredMobileBladeRootImpact impact)
    {
        ValidateCleanup(c);
        if(!Is(c)||c.Status!="pending"||c.RootImpact is not null||c.JingangCleanup is not null||elapsed<MobileAggregatedQiExtensionContract.JingangCleanupMilliseconds)
            throw new InvalidOperationException("jingang_cleanup_stale_early_or_duplicate");
        var after=c with{RootImpact=impact,JingangCleanup=new(1,CleanupPolicy,3,1,elapsed)};ValidateCleanup(after);return after;
    }
}
