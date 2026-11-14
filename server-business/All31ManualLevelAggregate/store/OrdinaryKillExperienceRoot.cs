using System.Collections.Immutable;
using XinWuLin.All31Combat;
using XinWuLin.All31SourceMonsters;
using XinWuLin.NewQuest1201;
using XinWuLin.NewQuest1201.Persistence;
using G=XinWuLin.GenericNewQuest;

namespace XinWuLin.All31ManualLevel.Persistence;

public sealed partial class FreshCombatQuestStore
{
    public const int KillExperienceSchema=24;
    public const string KillExperienceProfile="NEW-ordinary-kill-experience25-fresh-v1";
    public static string KillExperienceManifest=>NewCombatPolicy.Hash(new{
        Profile=KillExperienceProfile,Schema=KillExperienceSchema,OrdinaryKillExperience.PolicyId,
        OrdinaryKillExperience.Amount,OrdinaryKillExperience.MaximumReceipts,
        Source=OrdinaryKillExperienceSource.Identity,Atomicity="same-root-lethal-mutation-v1",
        Identity="character/combat-instance/entity/monster-life",Base=TrainingDamageCombatPolicySha256});

    // Dedicated fresh-profile entry only; no existing factory changes profile.
    public bool IsKillExperienceProfile=>marker.Profile==KillExperienceProfile;
    public static FreshCombatQuestStore CreateKillExperienceFresh(string directory,PinnedPolicy policy,
        QuestWorldPosition position,All31Registry registry,G.Deployment deployment,
        OrdinaryGenericFreshCreationPolicy creation,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return CreateInternal(directory,policy,position,registry,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true,killExperience:true);}
    public static FreshCombatQuestStore OpenKillExperienceFresh(string directory,PinnedPolicy policy,
        All31Registry registry,G.Deployment deployment,OrdinaryGenericFreshCreationPolicy creation,
        IQuestStoreFaultInjector? faults=null,TimeProvider? clock=null)
    {ArgumentNullException.ThrowIfNull(creation);RequireGenericRootDeployment(deployment);return OpenInternal(directory,policy,registry,faults,clock,false,deployment:deployment,ordinaryLife:true,ordinaryCreation:creation,trainingEquipment:true,trainingDamage:true,killExperience:true);}

    private static bool ExperienceTarget(TargetState t)=>OrdinaryKillExperienceSource.Eligible(t.Identity);

    // Only called after CommitMapChecked's existing owner, actual damage, source,
    // current pose and geometry validation. Inputs are actual root/core objects.
    private OrdinaryKillExperiencePartition? KillExperienceAfterCombat(CombatMutation p)
    {
        if(marker.Profile!=KillExperienceProfile)return null;
        var before=current.KillExperience??throw Conflict("kill_experience_partition_missing");
        if(p.Kind!="Damage"||p.DeathId is null)return before;
        var target=p.After.Targets.Single(t=>t.Identity.EntityId==p.EntityId);
        if(!ExperienceTarget(target))return before;
        try
        {
            var previous=current.Maps.GetValueOrDefault(p.After.MapId)?.After??throw Conflict("kill_experience_before_missing");
            var e=OrdinaryKillExperienceProjection.FromValidatedMutation(current.CharacterId,current.ConnectionGeneration,current.PlayerLife?.LifeSequence??0,current.PlayerLife?.Hp>0,
                current.StoreRevision,current.Position.MapId,current.Position.MapEpoch,previous,p);
            return OrdinaryKillExperience.Prepare(before,e);
        }
        catch(Exception error)when(error is InvalidDataException or OverflowException)
        {throw Conflict("kill_experience_candidate_rejected");}
    }

    private static void ValidateKillExperienceShape(Aggregate a,Marker marker)
    {
        if(a.Profile!=KillExperienceProfile)
        {if(a.KillExperience is not null||marker.KillExperienceManifestSha256 is not null)throw Conflict("kill_experience_foreign_profile");return;}
        if(a.SchemaVersion!=KillExperienceSchema||marker.KillExperienceManifestSha256!=KillExperienceManifest||
           a.KillExperience is null||a.ReviewedGuides1267 is not null||a.Ground is not null||a.MultiEquipment is not null||
           a.PlayerLife is null||a.Equipment is null)throw Conflict("kill_experience_profile_shape");
        OrdinaryKillExperience.Validate(a.KillExperience,a.CharacterId,a.StoreRevision);
        if(a.StoreRevision==0&&a.KillExperience.Receipts.Length!=0)throw Conflict("kill_experience_no_genesis_import");
    }

    private static void ValidateKillExperienceTransition(Aggregate before,Aggregate after,
        ImmutableSortedDictionary<uint,CombatMutation> oldMaps,ImmutableSortedDictionary<uint,CombatMutation> maps)
    {
        if(after.Profile!=KillExperienceProfile)
        {if(before.KillExperience is not null||after.KillExperience is not null)throw Conflict("kill_experience_foreign_transition");return;}
        if(before.Profile!=after.Profile||before.CharacterId!=after.CharacterId||before.KillExperience is null||after.KillExperience is null)
            throw Conflict("kill_experience_transition_owner");
        var changed=maps.Where(pair=>!before.MapHashes.TryGetValue(pair.Key,out var old)||old!=after.MapHashes[pair.Key]).ToArray();
        OrdinaryKillExperienceEvidence? evidence=null;
        foreach(var pair in changed)
        {
            var p=pair.Value;
            if(p.Kind!="Damage"||p.DeathId is null)continue;
            var target=p.After.Targets.Single(t=>t.Identity.EntityId==p.EntityId);
            if(!ExperienceTarget(target))continue;
            if(evidence is not null||changed.Length!=1||!oldMaps.TryGetValue(pair.Key,out var prior)||
               before.Position!=after.Position||before.ConnectionGeneration!=after.ConnectionGeneration||before.PlayerLife!=after.PlayerLife)
                throw Conflict("kill_experience_single_owner_commit");
            evidence=OrdinaryKillExperienceProjection.FromValidatedMutation(before.CharacterId,before.ConnectionGeneration,before.PlayerLife?.LifeSequence??0,before.PlayerLife?.Hp>0,
                before.StoreRevision,before.Position.MapId,before.Position.MapEpoch,prior.After,p);
            var death=after.KillQuest.Deaths.SingleOrDefault(d=>d.DeathId==p.DeathId);
            if(death is null||before.KillQuest.Deaths.Any(d=>d.DeathId==p.DeathId)||death.RecordedAtStoreRevision!=after.StoreRevision||
               death.MutationSha256!=p.MutationSha256||death.CombatInstanceId!=p.After.InstanceId||death.Generation!=target.Generation||
               death.MapId!=p.After.MapId||death.EntityId!=target.Identity.EntityId||death.SpawnId!=target.Identity.SpawnId||
               death.BinarySpawnRowSha256!=target.Identity.BinarySpawnRowSha256||death.CanonicalDecodedSpawnSha256!=target.Identity.CanonicalDecodedSpawnSha256)
                throw Conflict("kill_experience_same_death_receipt");
        }
        OrdinaryKillExperience.ValidateTransition(before.KillExperience,after.KillExperience,before.CharacterId,
            before.StoreRevision,after.StoreRevision,evidence);
    }

    private static void ValidateKillExperienceHistory(string directory,Marker marker)
    {
        if(marker.Profile!=KillExperienceProfile)return;
        Aggregate? previous=null;var oldMaps=ImmutableSortedDictionary<uint,CombatMutation>.Empty;
        foreach(string name in Directory.EnumerateFiles(directory,"commit-*.json").Order(StringComparer.Ordinal))
        {
            var record=Parse<CommitRecord>(ReadFile(directory,Path.GetFileName(name),4096));
            var bytes=ReadFile(directory,record.AggregateFile,MaximumAggregateBytes);
            if(Codec.Hash(bytes)!=record.AggregateSha256)throw Conflict("kill_experience_history_hash");
            var a=Parse<Aggregate>(bytes);
            if(a.Profile!=marker.Profile||a.CharacterId!=marker.CharacterId||a.StoreRevision!=record.Sequence)
                throw Conflict("kill_experience_history_scope");
            ValidateKillExperienceShape(a,marker);
            var maps=LoadMaps(directory,a.MapHashes,null,null,null);
            if(previous is not null)ValidateKillExperienceTransition(previous,a,oldMaps,maps);
            else if(a.StoreRevision!=0||a.KillExperience!.Receipts.Length!=0)throw Conflict("kill_experience_history_genesis");
            previous=a;oldMaps=maps;
        }
        if(previous is null)throw Conflict("kill_experience_history_missing");
    }
}
