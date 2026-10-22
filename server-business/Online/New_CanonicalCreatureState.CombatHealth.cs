using Jianxia2.MobileWorldProtocol;

namespace Jianxia2.BusinessHost;

internal sealed partial class New_CanonicalCreatureState
{
    // Host-only capability issued before the actual source-outcome transaction.
    // No network packet accepts this object or a requested HP value.
    internal sealed class CombatHealthLease
    {
        internal readonly New_CanonicalCreatureState Owner;
        internal readonly object Root;
        internal bool Consumed;
        internal CombatHealthLease(New_CanonicalCreatureState owner,object root,Snapshot snapshot)
        {Owner=owner;Root=root;CreationIdentity=snapshot.CreationIdentity;Revision=snapshot.Revision;Hp=snapshot.ResourceState.Hp;Guid=snapshot.Guid;Instance=snapshot.Instance;LegacyTargetHealth=owner.CombatTargetHealth;GsHealthDomain=owner.GsHealthDomain;MaxHp=owner.CombatMaximumHp;}
        internal object CreationIdentity {get;}
        internal long Revision {get;}
        internal long Hp {get;}
        internal Jianxia2.Shared.MobileBladeTargetHealthPolicy? LegacyTargetHealth {get;}
        internal Jianxia2.Shared.MobileBladeTargetHealthPolicy TargetHealth=>LegacyTargetHealth??throw new InvalidOperationException("combat_v2_not_legacy_target_health");
        internal Jianxia2.Shared.MobileNpcHealthDomainV2? GsHealthDomain {get;}
        internal long MaxHp {get;}
        internal ObjGuid Guid {get;}
        internal InstGuid Instance {get;}
    }
    private CombatHealthLease? combatHealthLease;

    internal CombatHealthLease PrepareCombatHealth(object expectedCreation,long expectedRevision)
    {
        var current=Capture();
        if((ConfiguredSpawn is null?!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,configuration.SpawnId,true,true):Role!=Jianxia2.Shared.MobileConfiguredSpawnRole.CombatMonster)||configuration.PrototypeId!=1183||instance!=InstGuid.Create(1,8,1)||
            !live||current.IsDead||current.ResourceState.Hp<=0||current.ResourceState.MaxHp!=CombatMaximumHp||
            !ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision)
            throw new InvalidOperationException("combat_target_health_admission");
        // A new prepare supersedes the previous uncommitted capability.
        var proof=new CombatHealthLease(this,runtime.InspectProjectedState().RootLifetime,current);
        combatHealthLease=proof;return proof;
    }
    internal void ValidateCombatHealth(CombatHealthLease proof)
    {
        ArgumentNullException.ThrowIfNull(proof);
        var current=Capture();
        if(!ReferenceEquals(proof,combatHealthLease)||!ReferenceEquals(proof.Owner,this)||proof.Consumed||!live||current.IsDead||
            !ReferenceEquals(proof.CreationIdentity,creation)||proof.Revision!=revision||proof.Hp!=current.ResourceState.Hp||
            current.ResourceState.MaxHp!=CombatMaximumHp||proof.LegacyTargetHealth!=CombatTargetHealth||proof.GsHealthDomain!=GsHealthDomain||proof.MaxHp!=CombatMaximumHp||proof.Hp<=0||proof.Guid!=Guid||proof.Instance!=instance||
            !ReferenceEquals(proof.Root,runtime.InspectProjectedState().RootLifetime))
            throw new InvalidOperationException("combat_target_health_stale");
    }
    internal long ApplyCombatDamage(CombatHealthLease proof,int resolvedDamage)
    {
        ValidateCombatHealth(proof);
        if(resolvedDamage<0)throw new ArgumentOutOfRangeException(nameof(resolvedDamage));
        long nextHp=proof.Hp-Math.Min(proof.Hp,resolvedDamage);
        // The caller supplies the server's actual resolved source outcome. Hit
        // direction0 remains an explicit NEW bounded rule, not a GS hit writer.
        if(nextHp!=proof.Hp)SetHealth(proof.CreationIdentity,proof.Revision,nextHp,proof.MaxHp);
        proof.Consumed=true;combatHealthLease=null;
        return nextHp;
    }
}
