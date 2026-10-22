using System.Text.Json.Serialization;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;

internal sealed partial record StoredMobileTumoCast
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public MeihuaRootSnapshot? MeihuaSnapshot{get;init;}
}
internal sealed partial record StoredMobileTumoCasts
{
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? MeihuaValuePolicyId{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public string? MeihuaValuePolicySha256{get;init;}
    [JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] public long? MeihuaValuePolicyFirstSequence{get;init;}
}

// Only this named finite-world adapter supplies ten. The frozen arithmetic
// provider still rejects missing attributes and never synthesizes defaults.
internal static class MobileMeihuaRootPolicy
{
    private static bool Matches(StoredMobileTumoCast c)=>MobileAggregatedQiRecoveryContract.IsMeihuaFamily(c.DefinitionId);
    internal static void ValidateMarker(StoredMobileTumoCasts owner)
    {
        var first=owner.Casts.FirstOrDefault(Matches);
        if(first is null)
        {
            if(owner.MeihuaValuePolicyId is not null||owner.MeihuaValuePolicySha256 is not null||owner.MeihuaValuePolicyFirstSequence is not null)
                throw new InvalidDataException("meihua_marker_without_receipt");
            return;
        }
        if(owner.MeihuaValuePolicyId!=MobileMeihuaRootContract.ValuePolicyId||owner.MeihuaValuePolicySha256!=MobileMeihuaRootContract.ValueSha256||owner.MeihuaValuePolicyFirstSequence!=first.Sequence)
            throw new InvalidDataException("meihua_value_receipt_policy");
        foreach(var c in owner.Casts.Where(Matches))
            if(c.SourceSkillId!=2374||c.DisplaySkillId!=11063)throw new InvalidDataException("meihua_receipt_identity");
    }
    internal static StoredMobileTumoCasts Activated(StoredMobileTumoCasts owner,MobileBladeActionDefinition d)
    {
        if(!(MobileAggregatedQiRecoveryContract.ExecutionFamilyId(d.DefinitionId)==MobileAggregatedQiRecoveryContract.MeihuaDefinitionId&&MobileAggregatedQiRecoveryContract.MatchesDefinition(d))&&!MobileMeihuaRootContract.MatchesDefinition(d)&&!(MobileAggregatedQiExtensionContract.IsMeihua(d.DefinitionId)&&MobileAggregatedQiExtensionContract.MatchesDefinition(d)))return owner;
        var first=owner.Casts.FirstOrDefault(Matches)??throw new InvalidOperationException("meihua_accept_receipt_required");
        if(owner.MeihuaValuePolicyId is not null){ValidateMarker(owner);return owner;}
        if(owner.MeihuaValuePolicySha256 is not null||owner.MeihuaValuePolicyFirstSequence is not null)
            throw new InvalidOperationException("meihua_partial_marker");
        return owner with{MeihuaValuePolicyId=MobileMeihuaRootContract.ValuePolicyId,MeihuaValuePolicySha256=MobileMeihuaRootContract.ValueSha256,MeihuaValuePolicyFirstSequence=first.Sequence};
    }
    private static MeihuaAttributeWitness Produce(OnlineState s,uint id)
    {
        if(!MobileBladeRootCombatPolicy.WorldEnabled(s)||s.MobileTumoWorld is not{} world||
            !s.AdventurePlayers.TryGetValue(id,out var p)||!s.Gameplay.Actors.TryGetValue(id,out var a)||
            a.Level!=1||p.Route!=0||MobileTumoEquipmentPolicy.Find(s,id) is not{} owner)
            throw new InvalidDataException("meihua_finite_world_producer_domain");
        MobileTumoEquipmentPolicy.ValidatePlayer(s,id);
        return new(1,MeihuaRootCombatArithmetic.ProducerId,MeihuaRootCombatArithmetic.ProducerHash,
            world.Policy,world.Sha256,id,p.CharacterGeneration,a.Level,p.Route,a.Revision,p.Revision,owner.Revision,
            10,10,10,10,10);
    }
    internal static MeihuaRootSnapshot Capture(OnlineState s,uint id)=>MeihuaRootCombatArithmetic.Capture(s,id,Produce(s,id));
    internal static void ValidateAccepted(OnlineState s,uint id,StoredMobileTumoCast c)
    {
        if(!Matches(c))
        {
            if(c.MeihuaSnapshot is not null)throw new InvalidDataException("meihua_snapshot_for_other_root");
            return;
        }
        if(c.SourceSkillId!=2374||c.DisplaySkillId!=11063||c.SkillLevel!=1||c.ManaCost!=MobileTumoDemoPolicy.DefinitionFor(s,c).ManaCost||
            c.MagicAttack is not null||c.PhysicalAttack is not null||c.OrdinaryAttack is not null||c.WuyingThree is not null)
            throw new InvalidDataException("meihua_snapshot_or_source");
        MeihuaRootCombatArithmetic.ValidateSnapshot(s,id,c.MeihuaSnapshot);
        var snapshot=c.MeihuaSnapshot!;
        if(snapshot.Glove.WeaponGuid!=c.WeaponGuid||snapshot.Glove.WeaponSerial!=c.WeaponSerial)
            throw new InvalidDataException("meihua_accepted_weapon_mismatch");
        // ValidateSnapshot proved all live revisions are nondecreasing first.
        // Then reproduce values and actual identities, retaining only the exact
        // accepted revision stamps, never requiring historical==live revision.
        var current=Produce(s,id);var accepted=snapshot.Attributes;
        MeihuaRootCombatArithmetic.ValidateProducerReplay(snapshot,current with{
            ActorRevision=accepted.ActorRevision,PlayerRevision=accepted.PlayerRevision,
            WeaponOwnerRevision=accepted.WeaponOwnerRevision});
    }
}
