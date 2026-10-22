using Jianxia2.Shared;
using Jianxia2.MobileWorldProtocol;
namespace Jianxia2.BusinessHost;
public sealed partial class BusinessServer
{
    // Test observation only: no values returned, no production subscriber, no wire exposure.
    internal Action<string,uint,uint>? RegisteredTargetObservationForTest { get; set; }
    private sealed partial class Peer {internal bool RegisteredTargetsAccepted;}
    private bool RegisteredTargetsEnabled=>_mobileOptions?.EnableRegisteredSkillTargets==true;
    private bool RegisteredTargetNegotiated(Peer peer)=>!RegisteredTargetsEnabled||peer.RegisteredTargetsAccepted;
    internal static void ValidateRegisteredTargetOptions(MobileBootstrapOptions o)
    {
        if(!o.EnableRegisteredSkillTargets)return;
        if(!o.EnableBladeRootEndurance||o.EnableGsNpcHealthV2||OrdinaryGsHealthDomains.Current.Active is not{MaxHp:144,NewMultiplier:1}||
            OrdinaryGsLifecycleDomains.Current.For(OrdinaryGsHealthDomains.Current.Active) is not{RespawnFrames:540})
            throw new ArgumentException("registered_targets_current_endurance_source144_lifecycle540_required");
    }
    private RegisteredTargetRef RegisteredReference(MobileOrdinaryMapEntry entry)
    {
        var d=entry.ConfiguredSpawn??throw new InvalidOperationException("registered_target_descriptor");
        MobileConfiguredSpawnCatalog.RequireCanonical(d);
        if(d.Role!=MobileConfiguredSpawnRole.CombatMonster||entry.Creature.GsHealthDomain!=MobileGsNpcHealthDomain||entry.Creature.CombatMaximumHp!=144)
            throw new InvalidOperationException("registered_target_native_health");
        return new(d.RuntimeUid,_mobilePracticeWorldEpoch,entry.Instance.Raw,PracticeCreation(entry.CreationIdentity),MobileConfiguredSpawnCatalog.Digest,MobileGsNpcHealthDomain!.DomainId);
    }
    private void RequireRegisteredRequest(Peer peer,MobileSelection scope,MobileOrdinaryMapEntry target,MobileSpellCastRequest request,MobileBladeActionDefinition d)
    {
        if(!RegisteredTargetsEnabled){if(request.RegisteredTarget is not null)throw new InvalidOperationException("registered_target_unnegotiated");return;}
        if(!peer.RegisteredTargetsAccepted||!RegisteredSkillTargets.Allows(d)||request.ConfiguredTarget is not null||
            RegisteredFromWire(request.RegisteredTarget)!=RegisteredReference(target)||!scope.Knows(target.Subject.SourceNpcId,target.CreationIdentity)||
            target.Instance!=scope.Instance||target.Role!=MobileConfiguredSpawnRole.CombatMonster)
            throw new InvalidOperationException("registered_target_request_not_current");
        var snap=target.Creature.Capture();var descriptor=target.ConfiguredSpawn!;
        if(snap.Position!=new Vector3f(descriptor.X,descriptor.Y,descriptor.Z)||target.LoadedWorld is not{IsRetired:false} world||
            !world.Navigation.ContainsDisk(new(descriptor.X,descriptor.Z),.42))throw new InvalidOperationException("registered_target_position_or_navigation");
    }
    private static RegisteredTargetRef? RegisteredFromWire(NewRegisteredTargetReference? r)=>r is null?null:new(r.Uid,r.WorldEpoch,r.WorldInstance,r.CreationGeneration,r.PopulationDigest,r.HealthDomainId);
    private MobileBladeTargetHealthPolicy RootHealth(New_CanonicalCreatureState.CombatHealthLease proof)=>RegisteredTargetsEnabled?
        proof.GsHealthDomain==MobileGsNpcHealthDomain&&proof.MaxHp==144?RegisteredSkillTargets.Health:throw new InvalidOperationException("registered_root_health_lease"):proof.TargetHealth;
}
