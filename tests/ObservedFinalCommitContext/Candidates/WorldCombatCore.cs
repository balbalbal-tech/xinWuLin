using System.Collections.Immutable;
using System.Text;
using System.Buffers;
namespace XinWuLin.All31Combat;

/// <summary>NEW server-only authority with explicit trusted-journal restore. Not an endpoint, AI, original formula or XP writer.</summary>
public sealed partial class WorldCombatCore:IDisposable
{
    public sealed class OwnerHandle { internal OwnerHandle(){} }
    public sealed class DeathReceipt
    {
        public string DeathId{get;} public string InstanceId{get;} public string CharacterId{get;}
        public TargetState Target{get;} public string MutationSha256{get;} public string Checkpoint{get;}
        public long CombatRevision{get;} public int HpBefore{get;} public int HpAfter=>0;
        internal DeathReceipt(CombatMutation mutation,int hpBefore)
        {DeathId=mutation.DeathId!;InstanceId=mutation.After.InstanceId;CharacterId=mutation.KillerCharacterId!;
         Target=mutation.After.Targets.Single(x=>x.Identity.EntityId==mutation.EntityId);MutationSha256=mutation.MutationSha256;
         Checkpoint=mutation.AfterCheckpoint;CombatRevision=mutation.After.Revision;HpBefore=hpBefore;}
    }
    private readonly IServerRuntimeTargetPose? runtimePoses;
    private readonly IOrdinaryPoseCombatJournal? ordinaryPoses;
    private readonly PrototypeRuntimePolicy? prototypePolicy;
    private readonly object gate=new();private readonly ICombatJournal journal;private readonly IServerHitGeometry geometry;
    private readonly TimeProvider time;private readonly long started;private readonly long logicalTimeFloor;private readonly Dictionary<string,DeathReceipt> issued=new(StringComparer.Ordinal);
    private CombatSnapshot state;private string checkpoint;private OwnerHandle? owner;
    private double ownerX,ownerZ;private bool ownerAlive;private long worldRevision,lastRequest,lastObserved;
    private bool closed,faulted,inExternalCall;
    public PrototypeRuntimePolicy? RuntimePrototypePolicy=>prototypePolicy;
    public bool IsFaulted{get{lock(gate)return faulted;}}
    public string Checkpoint{get{lock(gate)return checkpoint;}}
    public CombatSnapshot Snapshot(){lock(gate){RequireReadable();return state;}}
    private WorldCombatCore(CombatMapRegistry registry,IReadOnlyCollection<RuntimeMonsterObservation> roster,long epoch,string characterId,ICombatJournal journal,IServerHitGeometry geometry,TimeProvider time,IServerRuntimeTargetPose? runtimePoses=null)
    {
        if(epoch<1||!ValidIdentity(characterId))throw new InvalidDataException("combat_owner_epoch");
        this.journal=journal;this.geometry=geometry;this.time=time;this.runtimePoses=runtimePoses;prototypePolicy=registry.PrototypePolicy;ordinaryPoses=journal is IOrdinaryPoseCombatJournal {UsesOrdinaryTargetPoses:true} ordinary?ordinary:null;
        if(ordinaryPoses is not null&&(registry.PolicyId!=NewCombatPolicy.Id||runtimePoses is not null))throw new InvalidDataException("ordinary_pose_field_isolation");
        RequirePoseBinding(registry.PolicyId,journal,runtimePoses);started=time.GetTimestamp();logicalTimeFloor=0;
        if(roster.Count!=registry.Monsters.Count)throw new InvalidDataException("combat_roster_count");
        var observed=roster.ToDictionary(x=>x.Identity.EntityId);
        foreach(var x in registry.Monsters.Values)
        {
            if(!observed.TryGetValue(x.EntityId,out var o)||o.Identity!=x||!o.Alive||o.Generation!=1)
                throw new InvalidDataException("combat_roster_source_or_fresh_life");
        }
        state=new(registry.PolicyId,Guid.NewGuid().ToString("N"),registry.MapId,registry.RuntimeMapId,epoch,0,characterId,All31Registry.FileSha256,registry.SubsetSha256,-1,
            registry.Monsters.Values.OrderBy(x=>x.EntityId).Select(x=>new TargetState(x,1,1,NewCombatPolicy.MaximumHp,null)).ToImmutableArray());
        if(runtimePoses is not null)((IRuntimePoseCombatJournal)journal).BindRuntimeCore(this);
        ordinaryPoses?.BindOrdinaryCore(this);
        checkpoint="";var initial=Proposal("Genesis",state,null,0,null,null,0);
        if(!Publish(initial))throw new InvalidDataException(faulted?"combat_genesis_outcome_unknown":"combat_genesis_rejected");
    }
    public static WorldCombatCore CreateFresh(CombatMapRegistry registry,IReadOnlyCollection<RuntimeMonsterObservation> authoritativeRoster,
        long mapEpoch,string authenticatedCharacterId,ICombatJournal journal,IServerHitGeometry geometry,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(authoritativeRoster);ArgumentNullException.ThrowIfNull(authenticatedCharacterId);ArgumentNullException.ThrowIfNull(journal);ArgumentNullException.ThrowIfNull(geometry);return new(registry,authoritativeRoster,mapEpoch,authenticatedCharacterId,journal,geometry,time??TimeProvider.System);}
    public static WorldCombatCore CreateRuntimeField(CombatMapRegistry registry,IReadOnlyCollection<RuntimeMonsterObservation> roster,long mapEpoch,string characterId,ICombatJournal journal,IServerHitGeometry geometry,IServerRuntimeTargetPose poses,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(poses);if(registry.PolicyId!=FieldRuntimeCombatPolicy.Id)throw new InvalidDataException("field_registry_required");return new(registry,roster,mapEpoch,characterId,journal,geometry,time??TimeProvider.System,poses);}
    public static WorldCombatCore CreateRuntimePrototypeField(CombatMapRegistry registry,IReadOnlyCollection<RuntimeMonsterObservation> roster,long mapEpoch,string characterId,ICombatJournal journal,IServerHitGeometry geometry,IServerRuntimeTargetPose poses,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(poses);if(registry.PrototypePolicy is null||registry.PolicyId!=registry.PrototypePolicy.PolicyId)throw new InvalidDataException("prototype_registry_required");return new(registry,roster,mapEpoch,characterId,journal,geometry,time??TimeProvider.System,poses);}
    // Exact in-process source ownership only; strings or a deserialized query are not proof.
    public bool OwnsOrdinaryBinding(IOrdinaryPoseCombatJournal candidate) => ReferenceEquals(ordinaryPoses,candidate)&&ReferenceEquals(journal,candidate)&&!closed&&!faulted;
    public bool OwnsRuntimePoseSource(IServerRuntimeTargetPose source)
    {lock(gate)return !closed&&!faulted&&source is not null&&ReferenceEquals(runtimePoses,source);}
    public bool OwnsRuntimeBinding(ICombatJournal candidateJournal,IServerRuntimeTargetPose source)
    {lock(gate)return !closed&&!faulted&&source is not null&&ReferenceEquals(journal,candidateJournal)&&ReferenceEquals(runtimePoses,source);}
    private static void RequirePoseBinding(string policyId,ICombatJournal journal,IServerRuntimeTargetPose? poses)
    {
        if(policyId==NewCombatPolicy.Id){if(poses is not null)throw new InvalidDataException("legacy_pose_extension_forbidden");return;}
        if((policyId!=FieldRuntimeCombatPolicy.Id&&!PrototypeRuntimePolicy.IsPolicyId(policyId))||poses is null||journal is not IRuntimePoseCombatJournal owned||!ReferenceEquals(owned.RuntimePoseSource,poses))throw new InvalidDataException("field_owned_journal_pose_binding");
    }
    // Call ONLY after real Host authentication. No protocol is permitted to deserialize/construct a handle.
    public OwnerHandle BindAuthenticatedOwner(string characterId)
    {lock(gate){RequireWritable();if(characterId!=state.CharacterId)throw new InvalidDataException("combat_foreign_owner");owner=new();ownerAlive=false;worldRevision=0;lastRequest=0;return owner;}}
    // Host supplies accepted movement state; the attack packet never supplies these coordinates/alive bit.
    public bool UpdateOwner(OwnerHandle handle,uint map,long epoch,long revision,double x,double z,bool alive)
    {lock(gate){if(!Writable||owner is null||handle is null||!ReferenceEquals(owner,handle)||map!=state.MapId||epoch!=state.MapEpoch||revision<1||revision<=worldRevision||!CombatMapRegistry.Finite(x)||!CombatMapRegistry.Finite(z))return false;ownerX=x;ownerZ=z;ownerAlive=alive;worldRevision=revision;return true;}}
    // Same accepted movement command may have multiple server interpolation poses.
    // ONLY the serialized Host pose loop may call this; it is not a client RPC or revision bypass.
    public bool RefreshOwnerPose(OwnerHandle handle,uint map,long epoch,long revision,double x,double z,bool alive)
    {lock(gate){if(!Writable||owner is null||handle is null||!ReferenceEquals(owner,handle)||map!=state.MapId||epoch!=state.MapEpoch||worldRevision<1||revision!=worldRevision||!CombatMapRegistry.Finite(x)||!CombatMapRegistry.Finite(z))return false;ownerX=x;ownerZ=z;ownerAlive=alive;return true;}}
    public AttackOutcome Attack(OwnerHandle handle,AttackIntent request)=>AttackInternal(handle,request,null);
    public AttackOutcome AttackAtRuntimePose(OwnerHandle handle,AttackIntent request,long expectedPoseRevision)=>AttackInternal(handle,request,expectedPoseRevision);
    private sealed record ObservedInvocation(ObservedAttackRequest Original,ObservedAttackRequest Settlement,ICombatCommitContext Context);
    public AttackOutcome AttackObservedAtRuntimePose(OwnerHandle handle,ObservedAttackRequest original,ObservedAttackRequest settlement,ICombatCommitContext context)
    {
        if(journal is not IObservedAttackJournal||original is null||settlement is null||context is null||original.Intent is null||original.Intent!=settlement.Intent||original.PoseRevision<1||settlement.PoseRevision<1)return new("Rejected:observed_context_shape");
        return AttackInternal(handle,settlement.Intent,settlement.PoseRevision,new(original,settlement,context));
    }
    private AttackOutcome AttackInternal(OwnerHandle handle,AttackIntent request,long? expectedPoseRevision,ObservedInvocation? observed=null)
    {
        lock(gate)
        {
            if(!Writable)return new(faulted?"CommitOutcomeUnknown":"Rejected:closed_or_reentrant");
            if(owner is null||handle is null||!ReferenceEquals(owner,handle)||!ownerAlive||worldRevision<1)return new("Rejected:owner");
            if(request is null||request.RequestSequence<=lastRequest||request.RequestSequence<=0)return new("Rejected:sequence");
            if(request.MapId!=state.MapId||request.MapEpoch!=state.MapEpoch||request.WorldRevision!=worldRevision)return new("Rejected:scope");
            if((runtimePoses is null&&ordinaryPoses is null)!=(expectedPoseRevision is null)||expectedPoseRevision is <1)return new("Rejected:runtime_pose_policy");
            int index=-1;for(int i=0;i<state.Targets.Length;i++)if(state.Targets[i].Identity.EntityId==request.EntityId){index=i;break;}
            if(index<0)return new("Rejected:source_target");var target=state.Targets[index];
            if(target.Generation!=request.Generation||target.Revision!=request.TargetRevision)return new("Rejected:life_revision");
            if(target.Hp<=0)return new("Rejected:dead");
            if(state.Revision>=NewCombatPolicy.MaximumMutations||target.Revision==long.MaxValue)return new("Rejected:budget");
            if(!Clock(out long now))return new("Rejected:clock");
            if(state.LastAcceptedAttackAtMilliseconds>=0&&now-state.LastAcceptedAttackAtMilliseconds<NewCombatPolicy.CooldownMilliseconds)return new("Rejected:cooldown");
            RuntimeHitObservation? runtimeHit=null;double targetX=target.Identity.X,targetZ=target.Identity.Z;
            if(runtimePoses is not null||ordinaryPoses is not null)
            {
                RuntimeTargetPoseObservation? pose=null;var query=new RuntimeTargetPoseQuery(this,state.InstanceId,state.MapId,state.MapEpoch,target);
                try{inExternalCall=true;pose=ordinaryPoses is not null?ordinaryPoses.CaptureOrdinaryPose(query):runtimePoses!.Capture(query);}catch{return new("Rejected:runtime_pose");}finally{inExternalCall=false;}
                if(!(ordinaryPoses is not null?OrdinaryRuntimeCombatPolicy.PoseValid(query,pose):(prototypePolicy?.PoseValid(query,pose)??FieldRuntimeCombatPolicy.PoseValid(query,pose)))||pose!.PoseRevision!=expectedPoseRevision)return new("Rejected:runtime_pose");
                targetX=pose.X;targetZ=pose.Z;runtimeHit=new(ordinaryPoses is not null?OrdinaryRuntimeCombatPolicy.Id:state.PolicyId,worldRevision,ownerX,ownerZ,pose);
            }
            double dx=ownerX-targetX,dz=ownerZ-targetZ;if(dx*dx+dz*dz>NewCombatPolicy.Range*NewCombatPolicy.Range)return new("Rejected:range");
            TrainingDamageBinding? damageBinding=null;
            if(journal is ITrainingDamageCombatJournal {UsesTrainingDamage:true} damageJournal)
            {
                try{inExternalCall=true;damageBinding=damageJournal.CaptureDamageBinding(new(this,state.InstanceId,state.MapId,state.MapEpoch,target));}catch{return new("Rejected:damage_binding");}finally{inExternalCall=false;}
                if(!NewTrainingDamagePolicy.BindingShape(damageBinding))return new("Rejected:damage_policy");
            }
            bool admitted=false;try{inExternalCall=true;admitted=geometry.Admits(new(state.MapId,state.MapEpoch,ownerX,ownerZ,targetX,targetZ));}catch{admitted=false;}finally{inExternalCall=false;}
            if(!admitted)return new("Rejected:geometry");
            int damage=Math.Min(target.Hp,damageBinding?.BaseDamage??NewCombatPolicy.Damage),hp=target.Hp-damage;
            var afterTarget=target with{Hp=hp,Revision=target.Revision+1,DiedAtMilliseconds=hp==0?now:null};
            var after=state with{Revision=state.Revision+1,LastAcceptedAttackAtMilliseconds=now,Targets=state.Targets.SetItem(index,afterTarget)};
            string? deathId=hp==0?$"{state.InstanceId}:{target.Identity.EntityId}:{target.Generation}":null;
            var mutation=Proposal("Damage",after,target.Identity.EntityId,damage,hp==0?state.CharacterId:null,deathId,now,runtimeHit);
            if(damageBinding is not null){mutation=mutation with{DamageBinding=damageBinding,MutationSha256=""};mutation=mutation with{MutationSha256=NewCombatPolicy.Hash(mutation)};}
            // Allocate the candidate before persistence; it remains private until exact acknowledgement.
            DeathReceipt? receipt=hp==0?new DeathReceipt(mutation,target.Hp):null;
            if(!(observed is null?Publish(mutation):PublishObserved(mutation,observed)))return new(faulted?"CommitOutcomeUnknown":"Rejected:commit");
            lastRequest=request.RequestSequence;
            if(receipt is not null)issued.Add(receipt.DeathId,receipt);
            return new("Committed",damage,afterTarget,receipt){SourceDamageOutcome=damageBinding?.Source?.Resolution.Outcome.ToString().ToLowerInvariant()};
        }
    }
    // Scheduling hint only: read the same logical clock without advancing it or committing state.
    // Tick remains the sole respawn authority and revalidates the complete batch.
    public bool HasDueOrdinaryRespawn(long epoch)
    {
        lock(gate)
        {
            if(!Writable||ordinaryPoses is null||state.PolicyId!=NewCombatPolicy.Id||epoch!=state.MapEpoch||state.Revision>=NewCombatPolicy.MaximumMutations||!TryReadClock(out long now))return false;
            bool due=false;
            foreach(var target in state.Targets)
            {
                if(!RespawnDue(target,now))continue;
                if(target.Generation==long.MaxValue||target.Revision==long.MaxValue)return false;
                due=true;
            }
            return due;
        }
    }
    private static bool RespawnDue(TargetState target,long now)=>target.Hp<=0&&target.Identity.Respawn&&target.DiedAtMilliseconds is long at&&now-at>=NewCombatPolicy.RespawnMilliseconds;
    public RespawnOutcome Tick(long epoch)
    {
        lock(gate)
        {
            if(!Writable)return new(faulted?"CommitOutcomeUnknown":"Rejected:closed_or_reentrant");
            if(epoch!=state.MapEpoch)return new("Rejected:scope");if(!Clock(out long now))return new("Rejected:clock");
            var targets=state.Targets;int count=0;
            for(int i=0;i<targets.Length;i++)
            {
                var t=targets[i];if(!RespawnDue(t,now))continue;
                if(t.Generation==long.MaxValue||t.Revision==long.MaxValue)return new("Rejected:budget");
                targets=targets.SetItem(i,t with{Hp=NewCombatPolicy.MaximumHp,Generation=t.Generation+1,Revision=t.Revision+1,DiedAtMilliseconds=null});count++;
            }
            if(count==0)return new("NoChange");if(state.Revision>=NewCombatPolicy.MaximumMutations)return new("Rejected:budget");
            var after=state with{Revision=state.Revision+1,Targets=targets};var mutation=Proposal("Respawn",after,null,0,null,null,now);
            return Publish(mutation)?new("Committed",count):new(faulted?"CommitOutcomeUnknown":"Rejected:commit");
        }
    }
    // In-process provenance only. A serialized receipt/DTO, matching string or foreign instance cannot pass.
    // This is NOT a durable quest-consumption ledger and never awards XP.
    public bool OwnsDeath(DeathReceipt? receipt)
    {lock(gate)return !closed&&!faulted&&receipt is not null&&receipt.InstanceId==state.InstanceId&&issued.TryGetValue(receipt.DeathId,out var original)&&ReferenceEquals(receipt,original);}
    private bool Clock(out long now)
    {
        if(!TryReadClock(out now))return false;lastObserved=now;return true;
    }
    private bool TryReadClock(out long now)
    {
        now=0;double elapsed;try{elapsed=time.GetElapsedTime(started,time.GetTimestamp()).TotalMilliseconds;}catch{return false;}
        if(!double.IsFinite(elapsed)||elapsed<0||elapsed>NewCombatPolicy.MaximumLogicalMilliseconds-logicalTimeFloor)return false;
        now=checked(logicalTimeFloor+(long)elapsed);return now>=lastObserved;
    }
    private CombatMutation Proposal(string kind,CombatSnapshot after,uint? target,int damage,string? killer,string? death,long observedAt,RuntimeHitObservation? runtimeHit=null)
    {
        var p=new CombatMutation(kind,Guid.NewGuid().ToString("N"),checkpoint,state.Revision,NewCombatPolicy.Hash(after),after,target,damage,killer,death,observedAt,""){RuntimeHit=runtimeHit};
        return p with{MutationSha256=NewCombatPolicy.Hash(p)};
    }
    private bool Publish(CombatMutation p)
    {
        JournalAcknowledgement? ack=null;
        try{inExternalCall=true;ack=journal.Commit(p);}catch{faulted=true;return false;}finally{inExternalCall=false;}
        if(ack is null||ack.Status==JournalStatus.OutcomeUnknown){faulted=true;return false;}
        if(ack.Status==JournalStatus.Rejected)return false;
        if(ack.Status!=JournalStatus.Committed||ack.MutationSha256!=p.MutationSha256||ack.Checkpoint!=p.AfterCheckpoint){faulted=true;return false;}
        state=p.After;checkpoint=p.AfterCheckpoint;return true;
    }
    private bool PublishObserved(CombatMutation p,ObservedInvocation observed)
    {
        JournalAcknowledgement? ack=null;
        try{inExternalCall=true;ack=((IObservedAttackJournal)journal).CommitObserved(this,observed.Original,observed.Settlement,p,observed.Context);}catch{faulted=true;return false;}finally{inExternalCall=false;}
        if(ack is null||ack.Status==JournalStatus.OutcomeUnknown){faulted=true;return false;}
        if(ack.Status==JournalStatus.Rejected)return false;
        if(ack.Status!=JournalStatus.Committed||ack.MutationSha256!=p.MutationSha256||ack.Checkpoint!=p.AfterCheckpoint){faulted=true;return false;}
        state=p.After;checkpoint=p.AfterCheckpoint;return true;
    }
    private static bool ValidIdentity(string value)
    {
        if(string.IsNullOrWhiteSpace(value)||value.Length>128||value.Any(char.IsControl))return false;
        ReadOnlySpan<char> remaining=value.AsSpan();
        while(!remaining.IsEmpty){if(Rune.DecodeFromUtf16(remaining,out _,out int used)!=OperationStatus.Done)return false;remaining=remaining[used..];}
        return true;
    }
    private bool Writable=>!closed&&!faulted&&!inExternalCall;
    private void RequireWritable(){if(!Writable)throw new InvalidOperationException("combat_closed_faulted_or_reentrant");}
    private void RequireReadable(){if(closed)throw new ObjectDisposedException(nameof(WorldCombatCore));}
    public void Dispose(){lock(gate){if(inExternalCall)throw new InvalidOperationException("combat_reentrant_dispose");closed=true;owner=null;issued.Clear();}}
}
