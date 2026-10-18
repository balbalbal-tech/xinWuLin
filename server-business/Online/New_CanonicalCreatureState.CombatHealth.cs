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
        {Owner=owner;Root=root;CreationIdentity=snapshot.CreationIdentity;Revision=snapshot.Revision;Hp=snapshot.ResourceState.Hp;Guid=snapshot.Guid;Instance=snapshot.Instance;TargetHealth=owner.CombatTargetHealth??throw new InvalidOperationException("combat_target_health_policy_missing");}
        internal object CreationIdentity {get;}
        internal long Revision {get;}
        internal long Hp {get;}
        internal Jianxia2.Shared.MobileBladeTargetHealthPolicy TargetHealth {get;}
        internal long MaxHp=>TargetHealth.MaxHp;
        internal ObjGuid Guid {get;}
        internal InstGuid Instance {get;}
    }
    private CombatHealthLease? combatHealthLease;

    internal CombatHealthLease PrepareCombatHealth(object expectedCreation,long expectedRevision)
    {
        var current=Capture();
        if(!Jianxia2.Shared.MobileOrdinaryDefinitions.IsCombatPracticeTarget(8,configuration.SpawnId,true,true)||configuration.PrototypeId!=1183||instance!=InstGuid.Create(1,8,1)||
            !live||current.IsDead||current.ResourceState.Hp<=0||(CombatTargetHealth is null||current.ResourceState.MaxHp!=CombatTargetHealth.MaxHp)||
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
            (CombatTargetHealth is null||current.ResourceState.MaxHp!=CombatTargetHealth.MaxHp)||proof.TargetHealth!=CombatTargetHealth||proof.Hp<=0||proof.Guid!=Guid||proof.Instance!=instance||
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
