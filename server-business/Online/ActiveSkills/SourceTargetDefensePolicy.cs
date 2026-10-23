using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A common witness for six existing admitted primary handlers, not a new skill registry.
// The historical Daxumi carrier name remains an API name, not a restriction to skill41.
internal static class SourceTargetDefensePolicy
{
    internal static void Validate(DaxumiTargetDefenseSnapshot? target)
    {
        if(target is null||target.PolicyId!=SourceTargetDefense.PrimaryPolicyId||target.Version!=SourceTargetDefense.PrimarySnapshotVersion||target.MapId!=8||
           !MobileBladeRootFieldContract.IsTarget(target.Uid)||target.PrototypeId!=1183||target.ModelId!=4058||
           !MobileBladeRootCombatPolicy.IsEpoch(target.SessionEpoch)||target.CreationGeneration<1||target.TargetRevision<1||
           target.SourceDescriptorSha256!=SourceTargetDefense.ConfigurationSha256||target.SourceRowSha256!=SourceTargetDefense.Descriptor.RowSha256)
            throw new InvalidDataException("source_target_defense_snapshot");
        // Resolve the actual pinned GS adapter. Display identity alone never supplies values.
        var writes=OrdinaryGsTemplateAdapters.Current.DefenseFor(target.PrototypeId,target.ModelId);
        if(target.FixedDefense1a!=writes.Single(w=>w.AttributeIndex==0x1a).Value||target.ExternalPercent9e!=writes.Single(w=>w.AttributeIndex==0x9e).Value||target.InternalPercent9d!=writes.Single(w=>w.AttributeIndex==0x9d).Value)
            throw new InvalidDataException("source_target_defense_values");
    }
    internal static void RequireIdentity(DaxumiTargetDefenseSnapshot? target,uint uid,string? epoch,long creation)
    {
        Validate(target);
        if(target!.Uid!=uid||target.SessionEpoch!=epoch||target.CreationGeneration!=creation)
            throw new InvalidDataException("source_target_defense_identity");
    }
    internal static void RequireForSource(int? source,DaxumiTargetDefenseSnapshot? target,uint uid,string? epoch,long creation)
    {
        if(SourceTargetDefense.IsPrimarySource(source))RequireIdentity(target,uid,epoch,creation);
        else if(target is not null)throw new InvalidDataException("source_target_defense_forbidden_for_other_root");
    }
    internal static void ValidateAccepted(OnlineState state,StoredMobileTumoCast cast)=>RequireForSource(cast.SourceSkillId,
        cast.TargetDefense,MobileBladeRootCombatPolicy.TargetUidFor(state,cast),cast.TargetSessionEpoch,cast.TargetCreation);
    internal static void ValidateReplay(DaxumiTargetDefenseSnapshot? accepted,DaxumiTargetDefenseSnapshot? current)
    {
        if(accepted is null&&current is null)return;
        Validate(accepted);Validate(current);
        if(current!.TargetRevision<accepted!.TargetRevision||(current with{TargetRevision=accepted.TargetRevision})!=accepted)
            throw new InvalidDataException("source_target_defense_replay_identity");
    }
}
