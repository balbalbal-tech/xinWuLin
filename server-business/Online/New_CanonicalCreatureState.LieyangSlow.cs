using Jianxia2.Shared;
using Jianxia2.Server.GS.WalkStep;
namespace Jianxia2.BusinessHost;

// NEW recovery-r3 canonical adapter. No ordinary request route or network sender
// invokes this candidate yet. Process retirement is distinct from publication.
internal sealed partial class New_CanonicalCreatureState
{
    internal const string LieyangSlowPublicationPolicy="NEW-lieyang-slow-canonical-pending-publication-recovery-r3";
    internal const string LieyangSlowPublicationRules="default-unbound-original-motion;actual-runtime-speed-for-create82-slot9;"+
        "observe-process-retirement-not-wire-ack;bounded-two-pending-speed-transitions;"+
        "read-or-source-callback-expiry-restore4-must-resolve-before-new-effect;"+
        "superseded-unpublished-start3.4-skipped-restore4-retained;"+
        "current-creation-target-session-runtime-identity-and-ordered-version;"+
        "typed-validate-before-enqueue-complete-after-enqueue-not-delivery-ack;"+
        "delayed-first-commit-expired-without-start-does-not-publish-stale3.4;"+
        "separate-Host-peer-scope-producer-proof-and-ordinary187-still-required";
    internal static string LieyangSlowPublicationSha256=>Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
        System.Text.Encoding.UTF8.GetBytes(LieyangSlowPublicationPolicy+"|"+LieyangSlowPublicationRules+"|"+MobileLieyangSlowContract.Sha256))).ToLowerInvariant();
    private MobileLieyangSlowTarget? lieyangSlowTarget;
    private MobileLieyangSlowOwner? lieyangSlowObserved;
    private readonly Queue<LieyangSlowChange> lieyangSlowPending=new();
    private long lieyangSlowResolvedVersion;
    internal sealed class LieyangSlowChange
    {
        internal readonly New_CanonicalCreatureState Owner;
        internal readonly object Creation;
        internal readonly MobileLieyangSlowTarget Target;
        internal readonly long BeforeVersion,SpeedVersion;
        internal readonly float Speed;
        internal readonly bool ExpiredBeforeFirstPublication;
        internal bool Consumed,Validated;
        internal LieyangSlowChange(New_CanonicalCreatureState owner,object creation,MobileLieyangSlowTarget target,
            long before,long version,float speed,bool collapsed=false)
            =>(Owner,Creation,Target,BeforeVersion,SpeedVersion,Speed,ExpiredBeforeFirstPublication)=
                (owner,creation,target,before,version,speed,collapsed);
    }
    internal sealed class LieyangSlowHealthLease
    {
        internal readonly New_CanonicalCreatureState Owner;
        internal readonly CombatHealthLease Health;
        internal readonly NewOrdinaryLieyangSlowPrepared Runtime;
        internal bool Consumed;
        internal LieyangSlowHealthLease(New_CanonicalCreatureState owner,CombatHealthLease health,NewOrdinaryLieyangSlowPrepared runtime)
            =>(Owner,Health,Runtime)=(owner,health,runtime);
    }
    internal void BindLieyangSlow(object expectedCreation,long expectedRevision,long targetCreation,string targetSession)
    {
        if(!live||!RootEnemyChaseEnabled||Guid.Uid!=28732||instance.MapId!=8||
            !ReferenceEquals(expectedCreation,creation)||expectedRevision!=revision||lieyangSlowTarget is not null)
            throw new InvalidOperationException("canonical_slow_binding");
        var motion=runtime.CaptureMotion()??throw new InvalidOperationException("canonical_slow_motion_missing");
        var l=motion.State.Lifetime;
        var target=new MobileLieyangSlowTarget(Guid.Uid,instance.MapId,targetCreation,targetSession,l.Character,l.Generation,l.SelectionEpoch);
        runtime.BindLieyangSlow(target);
        lieyangSlowTarget=target;lieyangSlowObserved=runtime.ReadLieyangSlow()!;
    }
    private MobileLieyangSlowOwner ObserveLieyangSlow(bool allowUnpublishedCollapsed=false)
    {
        if(!live||lieyangSlowTarget is null||lieyangSlowObserved is null)
            throw new InvalidOperationException("canonical_slow_unbound_or_retired");
        var current=runtime.ReadLieyangSlow()??throw new InvalidOperationException("canonical_slow_owner_missing");
        var before=lieyangSlowObserved;
        if(current.Target!=lieyangSlowTarget||current.Boot!=before.Boot||current.Frequency!=before.Frequency||
            current.Revision<before.Revision||current.SpeedVersion<before.SpeedVersion)
            throw new InvalidOperationException("canonical_slow_observation_identity");
        if(current.SpeedVersion==before.SpeedVersion)
        {
            if(current.Speed!=before.Speed)throw new InvalidOperationException("canonical_slow_same_version_changed_speed");
            lieyangSlowObserved=current;return current;
        }
        bool collapsed=allowUnpublishedCollapsed&&before.Lease is null&&current.Lease is null&&
            current.SpeedVersion==checked(before.SpeedVersion+2)&&lieyangSlowPending.Count==0;
        if(!collapsed&&(current.SpeedVersion!=checked(before.SpeedVersion+1)||current.Speed==before.Speed))
            throw new InvalidOperationException("canonical_slow_missing_speed_transition");
        if(lieyangSlowPending.Count>=2)throw new InvalidOperationException("canonical_slow_pending_capacity");
        lieyangSlowPending.Enqueue(new(this,creation,lieyangSlowTarget,before.SpeedVersion,current.SpeedVersion,current.Speed,collapsed));
        lieyangSlowObserved=current;return current;
    }
    private Motion CaptureLieyangSlowMotion()
    {
        // Exact previous behavior for every unbound existing NPC.
        if(lieyangSlowTarget is null||!live)return movement;
        return movement with{MoveSpeed=ObserveLieyangSlow().Speed};
    }
    internal LieyangSlowHealthLease PrepareLieyangSlowHealth(CombatHealthLease health,MobileLieyangSlowParent parent)
    {
        ValidateCombatHealth(health);
        _=ObserveLieyangSlow();
        if(lieyangSlowPending.Count!=0||lieyangSlowResolvedVersion!=lieyangSlowObserved!.SpeedVersion)
            throw new InvalidOperationException("canonical_slow_publication_pending");
        if(parent.Target!=lieyangSlowTarget||parent.TargetRevisionBefore!=health.Revision||parent.HpBefore!=health.Hp)
            throw new InvalidOperationException("canonical_slow_parent_health_binding");
        return new(this,health,runtime.PrepareLieyangSlowSurvivingDamage(parent));
    }
    internal void ValidateLieyangSlowHealth(LieyangSlowHealthLease proof)
    {
        if(proof is null||proof.Consumed||!ReferenceEquals(proof.Owner,this))
            throw new InvalidOperationException("canonical_slow_health_owner");
        ValidateCombatHealth(proof.Health);
        _=ObserveLieyangSlow();
        if(lieyangSlowPending.Count!=0||lieyangSlowResolvedVersion!=lieyangSlowObserved!.SpeedVersion)
            throw new InvalidOperationException("canonical_slow_publication_pending");
        runtime.ValidateLieyangSlowBeforeHealth(proof.Runtime);
    }
    internal LieyangSlowChange? CommitLieyangSlowHealth(LieyangSlowHealthLease proof)
    {
        if(proof is null||proof.Consumed||!ReferenceEquals(proof.Owner,this)||!proof.Health.Consumed||
            !ReferenceEquals(proof.Health.CreationIdentity,creation)||!live||revision!=checked(proof.Health.Revision+1)||
            !ReferenceEquals(proof.Health.Root,runtime.InspectProjectedState().RootLifetime))
            throw new InvalidOperationException("canonical_slow_health_commit_fence");
        _=runtime.CommitLieyangSlowAfterHealth(proof.Runtime);
        bool collapsed=proof.Runtime.Proposal.Disposition==MobileLieyangSlowDisposition.Started;
        _=ObserveLieyangSlow(collapsed);proof.Consumed=true;return PeekLieyangSlowChange();
    }
    internal LieyangSlowChange? PeekLieyangSlowChange()
    {
        if(lieyangSlowTarget is null||!live)return null;
        var current=ObserveLieyangSlow();
        // Never publish a stale3.4 start once the actual lease has expired. Keep
        // restore4 pending even if an observer previously learned3.4 via create82.
        while(lieyangSlowPending.TryPeek(out var head)&&head.Speed==MobileLieyangSlowContract.SlowSpeed&&head.SpeedVersion<current.SpeedVersion)
        {
            if(head.BeforeVersion!=lieyangSlowResolvedVersion||!lieyangSlowPending.Any(x=>x.SpeedVersion>head.SpeedVersion&&x.Speed==MobileLieyangSlowContract.BaseSpeed))
                throw new InvalidOperationException("canonical_slow_superseded_start_without_restore");
            head.Consumed=true;lieyangSlowResolvedVersion=head.SpeedVersion;lieyangSlowPending.Dequeue();
        }
        return lieyangSlowPending.TryPeek(out var next)?next:null;
    }
    internal void ValidateLieyangSlowChange(LieyangSlowChange change)
    {
        var current=PeekLieyangSlowChange();
        if(change is null||change.Consumed||!ReferenceEquals(change,current)||!ReferenceEquals(change.Owner,this)||
            !ReferenceEquals(change.Creation,creation)||change.Target!=lieyangSlowTarget||
            change.BeforeVersion!=lieyangSlowResolvedVersion||change.SpeedVersion!=lieyangSlowObserved!.SpeedVersion||
            change.Speed!=lieyangSlowObserved.Speed||change.Speed is not(MobileLieyangSlowContract.BaseSpeed or MobileLieyangSlowContract.SlowSpeed))
            throw new InvalidOperationException("canonical_slow_publication_fence");
        change.Validated=true;
    }
    // Future Host calls only AFTER it has queued original84 to each eligible
    // currently known recipient (or retired its scope). This is not delivery ACK.
    internal void CompleteLieyangSlowChange(LieyangSlowChange change)
    {
        // Do not re-read the clock after a successful enqueue and accidentally
        // discard its start acknowledgement merely because the deadline elapsed.
        if(change is null||!change.Validated||change.Consumed||!live||!ReferenceEquals(change.Owner,this)||
            !ReferenceEquals(change.Creation,creation)||change.Target!=lieyangSlowTarget||
            !lieyangSlowPending.TryPeek(out var head)||!ReferenceEquals(head,change)||change.BeforeVersion!=lieyangSlowResolvedVersion)
            throw new InvalidOperationException("canonical_slow_completion_fence");
        change.Consumed=true;lieyangSlowResolvedVersion=change.SpeedVersion;lieyangSlowPending.Dequeue();
        _=ObserveLieyangSlow();
    }
    internal LieyangSlowChange? RetireLieyangSlow(MobileLieyangSlowRetirement reason)
    {
        if(lieyangSlowTarget is null||!live)return null;
        runtime.RetireLieyangSlow(reason);_ = ObserveLieyangSlow();return PeekLieyangSlowChange();
    }
}
