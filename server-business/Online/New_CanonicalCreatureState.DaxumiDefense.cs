using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost;

internal sealed partial class New_CanonicalCreatureState
{
    // Immutable source initial-write projection owned by this verified target instance.
    // Values are derived from the actual pinned GS row, not client packets or a native live getter.
    internal sealed record DaxumiDefensePolicy(string PolicyId,int Version,
        uint MapId,uint Uid,uint PrototypeId,uint ModelId,
        int FixedDefense1a,int ExternalPercent9e,int InternalPercent9d,string SourceDescriptorSha256,string SourceRowSha256);
    internal DaxumiDefensePolicy? DaxumiTargetDefense {get;}
    private static DaxumiDefensePolicy? CreateDaxumiTargetDefensePolicy(Template template,InstGuid instance,MobileBladeTargetHealthPolicy? health,OrdinaryGsAttributes? source)
    {
        if(instance.MapId!=8||template.PrototypeId!=1183||template.ModelId!=4058||
           !MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,template.SpawnId,true,true)||
           health is null||!MobileBladeRootEnduranceContract.IsKnownHealthPolicy(health))return null;
        var writes=OrdinaryGsTemplateAdapters.InitialDefense(source);
        int Slot(int index)=>writes.Single(w=>w.AttributeIndex==index).Value;
        return new(MobileDaxumiRootContract.TargetDefensePolicyId,SourceTargetDefense.PrimarySnapshotVersion,instance.MapId,template.SpawnId,
            template.PrototypeId,template.ModelId,Slot(0x1a),Slot(0x9e),Slot(0x9d),SourceTargetDefense.ConfigurationSha256,source!.Source.RawRowSha256);
    }
    internal DaxumiTargetDefenseSnapshot CaptureDaxumiTargetDefense(CombatHealthLease proof,string sessionEpoch,long creationGeneration)
    {
        ValidateCombatHealth(proof);
        var policy=DaxumiTargetDefense??throw new InvalidOperationException("daxumi_target_defense_policy_unavailable");
        if(string.IsNullOrEmpty(sessionEpoch)||creationGeneration<1||policy.MapId!=proof.Instance.MapId||
           policy.Uid!=proof.Guid.Uid||policy.PrototypeId!=configuration.PrototypeId||policy.ModelId!=configuration.ModelId)
            throw new InvalidOperationException("daxumi_target_defense_identity");
        return new(policy.PolicyId,policy.Version,policy.MapId,policy.Uid,policy.PrototypeId,policy.ModelId,
            sessionEpoch,creationGeneration,proof.Revision,policy.FixedDefense1a,policy.ExternalPercent9e,policy.InternalPercent9d){SourceDescriptorSha256=policy.SourceDescriptorSha256,SourceRowSha256=policy.SourceRowSha256};
    }
    internal void ValidateDaxumiTargetDefense(CombatHealthLease proof,DaxumiTargetDefenseSnapshot accepted,
        string sessionEpoch,long creationGeneration,bool exactRevision)
    {
        var current=CaptureDaxumiTargetDefense(proof,sessionEpoch,creationGeneration);
        if(current.TargetRevision<accepted.TargetRevision||exactRevision&&current.TargetRevision!=accepted.TargetRevision||
           (current with{TargetRevision=accepted.TargetRevision})!=accepted)
            throw new InvalidOperationException("daxumi_target_defense_changed");
    }
}
