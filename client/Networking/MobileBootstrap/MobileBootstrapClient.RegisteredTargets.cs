using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
using Jianxia2.Client.Networking.OrdinaryObjects;
namespace Jianxia2.Client.Networking.MobileBootstrap;
public sealed partial class MobileBootstrapClient
{
    private NewRegisteredTargetReference RegisteredWireReference(New_OrdinaryObject target){var r=CurrentRegisteredReference(target);return new(r.Uid,r.WorldEpoch,r.WorldInstance,r.CreationGeneration,r.PopulationDigest,r.HealthDomainId);}
    // The unchanged producer catalog remains fully pinned. Only the target-life
    // envelope differs from legacy endurance1440. This does not admit Qi casts.
    private static bool RegisteredTargetSourceStateValid(MobileTumoDemoState s,string mode)=>
        mode==MobileBladeRootEnduranceContract.RuntimeMode&&RegisteredSkillTargets.Roster(s)&&
        s.PolicyId==MobileAggregatedQiRecoveryWireContract.StatePolicy(mode)&&s.MapId is 25 or 8&&
        MobileSkillCostDomains.MatchesCatalogVersion(s.ActionCatalogVersion,s.Definitions)&&
        MobileAggregatedQiRecoveryWireContract.MatchesCatalog(s.Definitions,mode)&&
        MobileAggregatedQiRecoveryContract.IsViewValid(s.AggregatedQi);
    private MobileNpcHealthDomainV2? _registeredTargetHealth;
    public bool EnableRegisteredSkillTargets {get;}
    private RegisteredTargetRef CurrentRegisteredReference(New_OrdinaryObject target)
    {
        if(!EnableRegisteredSkillTargets||!IsCurrentBladeRootFieldTarget(target)||
            _tumoState?.RegisteredTargets?.SingleOrDefault(r=>r.Uid==target.Guid.Uid) is not{} value||
            !RegisteredSkillTargets.Valid(value)||value.HealthDomainId!=_registeredTargetHealth?.DomainId||value.WorldInstance!=EnteredMap!.InstanceGuid.Raw||
            value.CreationGeneration!=TumoTargetGeneration(target)||OrdinaryScope!.Project(target).MaximumHealth64!=144)
            throw new InvalidDataException("registered_target_current_client_binding");
        return value;
    }
}
