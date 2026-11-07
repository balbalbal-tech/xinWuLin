namespace XinWuLin.All31Combat;

public sealed partial class WorldCombatCore
{
    /// <summary>Reads ONLY the owned recovered journal, never a client DTO. Atomically Resume-CASes epoch before exposing a core.</summary>
    public static WorldCombatCore RestoreCommitted(CombatMapRegistry registry,string authenticatedCharacterId,long currentMapEpoch,
        ICombatJournalRecovery journal,IServerHitGeometry geometry,TimeProvider? time=null)
    {
        ArgumentNullException.ThrowIfNull(registry);ArgumentNullException.ThrowIfNull(authenticatedCharacterId);
        ArgumentNullException.ThrowIfNull(journal);ArgumentNullException.ThrowIfNull(geometry);
        CombatMutation committed=journal.ReadCurrent()??throw BadRestore("missing_current");
        ValidateRecovered(registry,committed,authenticatedCharacterId,currentMapEpoch,journal is IOrdinaryPoseCombatJournal {UsesOrdinaryTargetPoses:true},journal is ITrainingDamageCombatJournal {UsesTrainingDamage:true});
        return new WorldCombatCore(committed,currentMapEpoch,journal,geometry,time??TimeProvider.System);
    }
    public static WorldCombatCore RestoreRuntimeField(CombatMapRegistry registry,string characterId,long epoch,ICombatJournalRecovery journal,IServerHitGeometry geometry,IServerRuntimeTargetPose poses,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(poses);if(registry.PolicyId!=FieldRuntimeCombatPolicy.Id)throw new InvalidDataException("field_registry_required");var committed=journal.ReadCurrent();ValidateRecovered(registry,committed,characterId,epoch);return new(committed,epoch,journal,geometry,time??TimeProvider.System,poses);}
    public static WorldCombatCore RestoreRuntimePrototypeField(CombatMapRegistry registry,string characterId,long epoch,ICombatJournalRecovery journal,IServerHitGeometry geometry,IServerRuntimeTargetPose poses,TimeProvider? time=null)
    {ArgumentNullException.ThrowIfNull(poses);if(registry.PrototypePolicy is null||registry.PolicyId!=registry.PrototypePolicy.PolicyId)throw new InvalidDataException("prototype_registry_required");var committed=journal.ReadCurrent();ValidateRecovered(registry,committed,characterId,epoch);return new(committed,epoch,journal,geometry,time??TimeProvider.System,poses,registry.PrototypePolicy);}
    private WorldCombatCore(CombatMutation committed,long currentEpoch,ICombatJournalRecovery journal,IServerHitGeometry geometry,TimeProvider time,IServerRuntimeTargetPose? runtimePoses=null,PrototypeRuntimePolicy? prototypePolicy=null)
    {
        this.journal=journal;this.geometry=geometry;this.time=time;this.runtimePoses=runtimePoses;this.prototypePolicy=prototypePolicy;ordinaryPoses=journal is IOrdinaryPoseCombatJournal {UsesOrdinaryTargetPoses:true} ordinary?ordinary:null;
        if(ordinaryPoses is not null&&(committed.After.PolicyId!=NewCombatPolicy.Id||runtimePoses is not null))throw BadRestore("ordinary_pose_field_isolation");RequirePoseBinding(committed.After.PolicyId,journal,runtimePoses);started=time.GetTimestamp();
        state=committed.After;checkpoint=committed.AfterCheckpoint;logicalTimeFloor=committed.ObservedAtMilliseconds;lastObserved=logicalTimeFloor;
        var after=state with{Revision=checked(state.Revision+1),MapEpoch=currentEpoch};
        if(runtimePoses is not null)((IRuntimePoseCombatJournal)journal).BindRuntimeCore(this);
        ordinaryPoses?.BindOrdinaryCore(this);
        var resume=Proposal("Resume",after,null,0,null,null,logicalTimeFloor);
        if(!Publish(resume))throw BadRestore(faulted?"resume_outcome_unknown":"resume_cas_rejected");
    }
    private static void ValidateRecovered(CombatMapRegistry registry,CombatMutation receipt,string characterId,long currentEpoch,bool ordinary=false,bool trainingDamage=false)
    {
        if(!ValidIdentity(characterId)||receipt.After is null)throw BadRestore("owner");
        var s=receipt.After;
        if(trainingDamage&&!ordinary||!NewTrainingDamagePolicy.MutationShape(receipt,trainingDamage))throw BadRestore("damage_policy_binding");
        if(!(ordinary?OrdinaryRuntimeCombatPolicy.HitShapeValid(receipt):(registry.PrototypePolicy?.HitShapeValid(receipt)??FieldRuntimeCombatPolicy.HitShapeValid(receipt,registry.PolicyId==FieldRuntimeCombatPolicy.Id))))throw BadRestore("runtime_hit_shape");
        if(s.CharacterId!=characterId||!ValidIdentity(s.CharacterId)||s.PolicyId!=registry.PolicyId||s.MapId!=registry.MapId||s.RuntimeMapId!=registry.RuntimeMapId||s.RegistrySha256!=All31Registry.FileSha256||s.MapSubsetSha256!=registry.SubsetSha256||s.MapEpoch<1||currentEpoch<=s.MapEpoch)
            throw BadRestore("owner_profile_scope");
        if(!Hex(s.InstanceId,32)||!Hex(receipt.TransactionId,32)||!Hex(receipt.AfterCheckpoint,64)||!Hex(receipt.MutationSha256,64)||
            s.Revision<0||s.Revision>=NewCombatPolicy.MaximumMutations||receipt.ObservedAtMilliseconds is <0 or >NewCombatPolicy.MaximumLogicalMilliseconds)
            throw BadRestore("identity_revision_clock");
        if(receipt.AfterCheckpoint!=NewCombatPolicy.Hash(s)||receipt.MutationSha256!=NewCombatPolicy.Hash(receipt with{MutationSha256=""}))throw BadRestore("receipt_hash");
        if(s.Targets.IsDefault||s.Targets.Length!=registry.Monsters.Count)throw BadRestore("target_count");
        var canonical=registry.Monsters.Values.OrderBy(x=>x.EntityId).ToArray();long hits=0,maxRespawns=0;
        for(int i=0;i<canonical.Length;i++)
        {
            var t=s.Targets[i];if(t is null||t.Identity!=canonical[i])throw BadRestore("source_identity_order");
            if(t.Generation<1||t.Generation>s.Revision+1||t.Hp<0||t.Hp>NewCombatPolicy.MaximumHp||(!trainingDamage&&t.Hp%NewCombatPolicy.Damage!=0)||t.Revision<1||t.Revision<t.Generation||t.Revision>s.Revision+1)
                throw BadRestore("target_life_hp_revision");
            long priorLives=t.Generation-1,currentHits=(NewCombatPolicy.MaximumHp-t.Hp)/NewCombatPolicy.Damage;
            if(!trainingDamage&&t.Revision!=1+priorLives*5+currentHits)throw BadRestore("target_history_shape");
            if(t.Generation>1&&!t.Identity.Respawn)throw BadRestore("source_respawn_forbidden");
            hits+=trainingDamage?t.Revision-t.Generation:priorLives*4+currentHits;maxRespawns=Math.Max(maxRespawns,priorLives);
            if(t.Hp==0)
            {
                if(t.DiedAtMilliseconds is not long died||died<0||died>receipt.ObservedAtMilliseconds||died>s.LastAcceptedAttackAtMilliseconds)throw BadRestore("dead_clock");
            }
            else if(t.DiedAtMilliseconds is not null)throw BadRestore("live_has_death");
        }
        if(hits+maxRespawns>s.Revision||s.LastAcceptedAttackAtMilliseconds< -1||s.LastAcceptedAttackAtMilliseconds>receipt.ObservedAtMilliseconds||
            (hits==0)!=(s.LastAcceptedAttackAtMilliseconds== -1))throw BadRestore("global_history_clock");
        if(receipt.Kind=="Genesis")
        {
            if(receipt.BeforeCheckpoint!=""||receipt.BeforeRevision!=0||s.Revision!=0||receipt.ObservedAtMilliseconds!=0||hits!=0)throw BadRestore("genesis_shape");
        }
        else if(receipt.Kind is "Damage" or "Respawn" or "Resume")
        {
            if(!Hex(receipt.BeforeCheckpoint,64)||receipt.BeforeRevision<0||receipt.BeforeRevision!=s.Revision-1)throw BadRestore("before_fence");
        }
        else throw BadRestore("mutation_kind");
        if(receipt.Kind=="Damage")
        {
            if(receipt.EntityId is not uint id||!registry.Monsters.ContainsKey(id)||(!trainingDamage&&receipt.Damage!=NewCombatPolicy.Damage)||s.LastAcceptedAttackAtMilliseconds!=receipt.ObservedAtMilliseconds)throw BadRestore("damage_shape");
            var target=s.Targets.Single(x=>x.Identity.EntityId==id);
            if(target.Hp>NewCombatPolicy.MaximumHp||(target.Hp==NewCombatPolicy.MaximumHp&&(!trainingDamage||receipt.DamageBinding?.Source?.Resolution.Outcome!=XinWuLin.SourceAlignedDamage.DamageOutcome.Miss)))throw BadRestore("damage_hp");
            if(target.Hp==0)
            {
                if(receipt.KillerCharacterId!=s.CharacterId||receipt.DeathId!=$"{s.InstanceId}:{id}:{target.Generation}"||target.DiedAtMilliseconds!=receipt.ObservedAtMilliseconds)throw BadRestore("death_identity");
            }
            else if(receipt.KillerCharacterId is not null||receipt.DeathId is not null)throw BadRestore("nonlethal_death");
        }
        else if(receipt.EntityId is not null||receipt.Damage!=0||receipt.KillerCharacterId is not null||receipt.DeathId is not null)throw BadRestore("nondamage_metadata");
        if(receipt.Kind=="Respawn"&&!s.Targets.Any(t=>t.Generation>1&&t.Hp==NewCombatPolicy.MaximumHp))throw BadRestore("respawn_shape");
    }
    private static bool Hex(string? x,int length)=>x is not null&&x.Length==length&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static InvalidDataException BadRestore(string reason)=>new("combat_restore_"+reason);
}
