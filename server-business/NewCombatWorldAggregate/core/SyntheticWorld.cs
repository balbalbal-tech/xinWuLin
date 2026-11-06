using System.Collections.Immutable;
using XinWuLin.NewCombatProfile;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatWorldAggregate;

/// <summary>
/// Fresh synthetic in-memory world. Caller authentication and accepted-movement production
/// are outside this module. No original account, map roster, files or network endpoint.
/// </summary>
public sealed class SyntheticWorld
{
    public const string PolicyId="NEW-synthetic-world-atomic-unarmed-v1";
    public const double Range=1.5,MaximumPosition=1000,MaximumStep=.75;
    public const int CooldownMilliseconds=750,RespawnMilliseconds=30000,MaximumMutations=4096,MaximumReceipts=1024;
    public sealed class OwnerHandle { internal OwnerHandle(){} }
    private sealed record State(WorldSnapshot Snapshot,ImmutableDictionary<Guid,WorldAttackReceipt> Receipts);
    private readonly object gate=new();
    private readonly OwnerHandle handle=new();
    private readonly DamageInput template;
    private State state;
    private SyntheticWorld(WorldDefinition definition,FreshTestCharacter owner,FreshTestCharacter target,DamageInput input)
    {
        template=input;
        state=new(new(PolicyId,NewTestProfile.PolicyId,definition.WorldId,definition.MapId,definition.MapEpoch,0,
            definition.InitialProbabilitySeed,-1,0,new(owner.CharacterId,owner.Level,owner.CurrentHp,owner.CurrentHp,0),new(0,0),1,
            new(target.CharacterId,target.Level,target.CurrentHp,target.CurrentHp,0),new(1,0),1,1,null,0),ImmutableDictionary<Guid,WorldAttackReceipt>.Empty);
    }
    public static WorldCreation CreateFresh(WorldDefinition definition)
    {
        if(definition is null||definition.WorldId==Guid.Empty||definition.MapId==0||definition.MapEpoch<1||definition.OwnerId==definition.TargetId)
            return new(false,"fresh_world_identity_required",null,null);
        var owner=NewTestProfile.CreateFreshTestCharacter(definition.WorldId,definition.OwnerId,definition.OwnerLevel);
        var target=NewTestProfile.CreateFreshTestCharacter(definition.WorldId,definition.TargetId,definition.TargetLevel);
        if(!owner.Accepted||!target.Accepted)return new(false,"NEW_profile_required",null,null);
        var proposal=NewTestProfile.ProposeAttack(owner.Character,target.Character,0,0,0);
        if(!proposal.Accepted||proposal.Proposal is null)return new(false,"template_rejected",null,null);
        // Bootstrap arithmetic is discarded; no owner RNG is consumed during initialization.
        var world=new SyntheticWorld(definition,owner.Character!,target.Character!,proposal.Proposal.Inputs);
        return new(true,"fresh_synthetic_world_not_authenticated_or_durable",world,world.handle);
    }
    public WorldSnapshot Read(){lock(gate)return state.Snapshot;}
    private static bool PointValid(PlanePosition p)=>double.IsFinite(p.X)&&double.IsFinite(p.Z)&&Math.Abs(p.X)<=MaximumPosition&&Math.Abs(p.Z)<=MaximumPosition;
    private static double DistanceSquared(PlanePosition a,PlanePosition b){double x=a.X-b.X,z=a.Z-b.Z;return x*x+z*z;}
    private static bool TimeValid(WorldSnapshot s,long value)=>value>=0&&value>=s.LastAcceptedTimeMilliseconds&&value<=long.MaxValue-RespawnMilliseconds;
    private bool Owns(OwnerHandle? candidate)=>candidate is not null&&ReferenceEquals(candidate,handle);

    // Trusted server-side observation only. This is not a client coordinate/teleport endpoint.
    public WorldUpdateResult ObserveOwnerMovement(OwnerHandle? owner,long expectedWorld,long expectedMovement,PlanePosition acceptedPosition,long serverTime)
    {
        lock(gate)
        {
            var s=state.Snapshot;WorldUpdateResult Reject(string c)=>new(false,c,s);
            if(!Owns(owner))return Reject("foreign_owner_handle");
            if(expectedWorld!=s.Revision||expectedMovement!=s.OwnerMovementRevision)return Reject("stale_owner_observation");
            if(s.Revision>=MaximumMutations||!TimeValid(s,serverTime))return Reject("budget_or_time");
            if(!PointValid(acceptedPosition)||DistanceSquared(s.OwnerPosition,acceptedPosition)>MaximumStep*MaximumStep)return Reject("NEW_step_bound");
            if(acceptedPosition==s.OwnerPosition)return Reject("unchanged_pose");
            var after=s with{Revision=s.Revision+1,OwnerPosition=acceptedPosition,OwnerMovementRevision=s.OwnerMovementRevision+1,LastAcceptedTimeMilliseconds=serverTime};
            state=state with{Snapshot=after};return new(true,"observed_in_memory",after);
        }
    }
    // Exact life/revision checks precede this synthetic target pose update.
    public WorldUpdateResult ObserveTargetPose(OwnerHandle? owner,long expectedWorld,long generation,long combatRevision,long poseRevision,PlanePosition acceptedPosition,long serverTime)
    {
        lock(gate)
        {
            var s=state.Snapshot;WorldUpdateResult Reject(string c)=>new(false,c,s);
            if(!Owns(owner))return Reject("foreign_owner_handle");
            if(expectedWorld!=s.Revision||generation!=s.TargetGeneration||combatRevision!=s.Target.CombatRevision||poseRevision!=s.TargetPoseRevision)return Reject("stale_target_observation");
            if(s.Target.Hp==0)return Reject("target_dead");
            if(s.Revision>=MaximumMutations||!TimeValid(s,serverTime))return Reject("budget_or_time");
            if(!PointValid(acceptedPosition)||DistanceSquared(s.TargetPosition,acceptedPosition)>MaximumStep*MaximumStep)return Reject("NEW_step_bound");
            if(acceptedPosition==s.TargetPosition)return Reject("unchanged_pose");
            var after=s with{Revision=s.Revision+1,TargetPosition=acceptedPosition,TargetPoseRevision=s.TargetPoseRevision+1,LastAcceptedTimeMilliseconds=serverTime};
            state=state with{Snapshot=after};return new(true,"observed_in_memory",after);
        }
    }
    public WorldAttackResult Attack(OwnerHandle? owner,WorldAttackIntent? intent,long serverTime)
    {
        lock(gate)
        {
            State before=state;WorldSnapshot s=before.Snapshot;
            WorldAttackResult Reject(string c)=>new(false,c,false,null,s);
            if(!Owns(owner))return Reject("foreign_owner_handle");
            if(intent is null||intent.RequestId==Guid.Empty)return Reject("request_identity_required");
            if(intent.WorldId!=s.WorldId||intent.MapId!=s.MapId||intent.MapEpoch!=s.MapEpoch||intent.TargetId!=s.Target.Id)return Reject("world_scope_mismatch");
            if(before.Receipts.TryGetValue(intent.RequestId,out var prior))
                return prior.Intent==intent?new(true,"historical_replay_no_mutation",true,prior,s):Reject("request_identity_conflict");
            if(intent.ExpectedWorldRevision!=s.Revision)return Reject("world_revision_mismatch");
            if(intent.ExpectedOwnerCombatRevision!=s.Owner.CombatRevision||intent.ExpectedOwnerMovementRevision!=s.OwnerMovementRevision)return Reject("owner_revision_mismatch");
            if(intent.ExpectedTargetGeneration!=s.TargetGeneration||intent.ExpectedTargetCombatRevision!=s.Target.CombatRevision||intent.ExpectedTargetPoseRevision!=s.TargetPoseRevision)return Reject("target_life_or_pose_mismatch");
            if(s.Owner.Hp<=0||s.Target.Hp<=0)return Reject("participant_dead");
            if(!TimeValid(s,serverTime))return Reject("server_time_outside_NEW_domain");
            if(serverTime<s.OwnerReadyAtMilliseconds)return Reject("cooldown_pending");
            if(s.Revision>=MaximumMutations||s.ReceiptCount>=MaximumReceipts)return Reject("retained_history_budget");
            if(DistanceSquared(s.OwnerPosition,s.TargetPosition)>Range*Range)return Reject("outside_NEW_plane_range");
            DamageInput inputs=BindCurrent(template,s);
            DamageResolution arithmetic=PhysicalDamageResolver.Resolve(inputs,new(s.ProbabilitySeed,null));
            if(!arithmetic.Accepted||arithmetic.HpBefore!=s.Target.Hp||arithmetic.HpAfter is not int hp||hp<0||hp>s.Target.Hp)return Reject("arithmetic_contract_rejected");
            bool died=s.Target.Hp>0&&hp==0;
            var after=s with{Revision=s.Revision+1,ProbabilitySeed=arithmetic.SeedAfter,LastAcceptedTimeMilliseconds=serverTime,
                OwnerReadyAtMilliseconds=serverTime+CooldownMilliseconds,Owner=s.Owner with{CombatRevision=s.Owner.CombatRevision+1},
                Target=arithmetic.Damage>0?s.Target with{Hp=hp,CombatRevision=s.Target.CombatRevision+1}:s.Target,
                TargetDiedAtMilliseconds=died?serverTime:s.TargetDiedAtMilliseconds,ReceiptCount=s.ReceiptCount+1};
            var receipt=new WorldAttackReceipt(intent,serverTime,s,after,arithmetic,died);
            var next=new State(after,before.Receipts.Add(intent.RequestId,receipt));
            state=next; // HP/RNG/cooldown/scope revisions and receipt become visible together.
            return new(true,"committed_in_memory_only",false,receipt,after);
        }
    }
    public WorldUpdateResult RespawnTarget(OwnerHandle? owner,long expectedWorld,long expectedGeneration,long serverTime)
    {
        lock(gate)
        {
            var s=state.Snapshot;WorldUpdateResult Reject(string c)=>new(false,c,s);
            if(!Owns(owner))return Reject("foreign_owner_handle");
            if(expectedWorld!=s.Revision||expectedGeneration!=s.TargetGeneration)return Reject("stale_respawn_scope");
            if(!TimeValid(s,serverTime)||s.Revision>=MaximumMutations)return Reject("budget_or_time");
            if(s.Target.Hp!=0||s.TargetDiedAtMilliseconds is not long died||serverTime-died<RespawnMilliseconds)return Reject("respawn_not_due");
            var after=s with{Revision=s.Revision+1,Target=s.Target with{Hp=s.Target.MaximumHp,CombatRevision=s.Target.CombatRevision+1},
                TargetGeneration=s.TargetGeneration+1,TargetPoseRevision=s.TargetPoseRevision+1,TargetPosition=new(1,0),
                TargetDiedAtMilliseconds=null,LastAcceptedTimeMilliseconds=serverTime};
            state=state with{Snapshot=after};return new(true,"respawned_in_memory_only",after);
        }
    }
    private static DamageInput BindCurrent(DamageInput x,WorldSnapshot s)
    {
        // Same explicit NEW template rebinding approach as the published TestArena. Current HP
        // and exact world/life revisions replace the fresh snapshot, never recreate full health.
        string suffix=$";world={s.Revision};owner={s.Owner.CombatRevision};target={s.Target.CombatRevision};life={s.TargetGeneration}";
        KnownNumber B(KnownNumber n)=>n with{Evidence=n.Evidence+suffix};
        var a=x.Attack;var h=x.Hit;var d=x.Defense;var c=x.Critical;var f=x.Destiny;var call=x.Caller;
        return new(x.Domain,new(B(a.Minimum),B(a.Maximum)),
            new(B(h.Hit),B(h.Dodge),B(h.Bonus),B(h.Reduction),B(h.CoefficientA),B(h.CoefficientB),B(h.MinimumRate),B(h.MaximumRate)),
            new(B(d.Fixed),B(d.Percent),B(d.PenetrationPercent)),new(B(x.Series.Attacker),B(x.Series.Target)),
            new(B(c.ChanceAddA),B(c.ChanceAddB),B(c.ChanceReduction),B(c.DamageAddA),B(c.DamageAddB),B(c.DamageReduction)),
            new(B(f.AttackerBonus),B(f.TargetReduction)),new(B(call.GroupPercent),B(call.CallerPercent),B(call.CallerFlat)),
            new(s.Target.Hp,InputOrigin.NewTemporary,$"{PolicyId}:{s.WorldId:N}/{s.Target.Id:N}@{s.Target.CombatRevision}:currentHp;life={s.TargetGeneration}"));
    }
}
