using System.Collections.Immutable;
namespace XinWuLin.GenericNewQuest;

// Server-only adapter must resolve every death against fully validated durable root history.
// This is not a network DTO and is not implemented by the client.
public interface IRootDeathHistory { void RequireCommitted(ConfirmedDeath death); }

public static class KillRootRecoveryRules
{
    static bool Same<T>(T a,T b)=>Policy.Hash(a)==Policy.Hash(b);
    static bool Id(string? s)=>s is{Length:32}&&s.All(char.IsAsciiHexDigit);
    public static void RequireDeployment(Deployment d)
    {if(d.QuestIds.Length is <1 or >16||d.QuestIds.Any(id=>d.Get(id).Primitive is not ("Talk" or "Kill")))throw new InvalidDataException("kill_recovery_deployment");}
    public static void World(WorldContext c)
    {
        if(c is null||string.IsNullOrWhiteSpace(c.CharacterId)||c.CharacterId.Length>128||c.Connection<=0||c.MapId==0||c.Epoch<=0||c.PoseRevision<0||c.Level<1||c.Career is <0 or >22||c.Sect<0||c.Gender<0||c.Camp<0||!c.Alive)throw new InvalidDataException("recovery_world_shape");
    }
    public static void Eligible(QuestDefinition q,WorldContext c,Aggregate state)
    {
        // Same checks formerly in QuestEngine.Eligible; shared by live commands and replay.
        if(c.Level<1||c.Career<0||c.Career>22||c.Level<q.MinLevel||(q.MaxLevel>0&&c.Level>q.MaxLevel))throw new InvalidOperationException("level_gate");
        if(q.CareerMask!=0&&(q.CareerMask&(1<<c.Career))==0)throw new InvalidOperationException("career_gate");
        if((q.Sect!=0&&q.Sect!=c.Sect)||(q.Gender!=0&&q.Gender!=c.Gender)||(q.Camp!=0&&q.Camp!=c.Camp))throw new InvalidOperationException("role_gate");
        if(q.Prerequisites.Any(id=>!state.Quests.Any(x=>x.QuestId==id&&x.Phase==QuestPhase.Completed&&state.Rewards.Any(r=>r.QuestId==id&&r.InstanceId==x.InstanceId&&r.SourceSha256==x.SourceSha256))))throw new InvalidOperationException("prerequisite_gate");
    }
    static void Scope(WorldContext before,WorldContext after,bool resume)
    {
        World(before);World(after);
        if(after.CharacterId!=before.CharacterId||after.Epoch<before.Epoch||(after.Epoch==before.Epoch&&(after.MapId!=before.MapId||after.PoseRevision<before.PoseRevision))||(!resume&&after.Connection!=before.Connection))throw new InvalidDataException("recovery_world_scope");
    }
    public static void ResumeScope(WorldContext before,WorldContext after)
    {
        Scope(before,after,true);
        // This isolated backend has no second role/level authority to import from.
        if(after.Connection<=before.Connection||after.Level!=before.Level||after.Career!=before.Career||after.Sect!=before.Sect||after.Gender!=before.Gender||after.Camp!=before.Camp)throw new InvalidDataException("recovery_resume_scope");
    }
    static string Receipt(Aggregate a,QuestDefinition q,QuestState old)=>Policy.Hash(new{Domain="NEW-generic-quest-reward",a.CharacterId,q.Id,old.InstanceId,q.SourceSha256,q.Experience,Deployment=a.DeploymentSha256});
    public static void Snapshot(Deployment d,Aggregate a,IRootDeathHistory history)
    {
        ArgumentNullException.ThrowIfNull(history);RequireDeployment(d);
        if(a is null||a.GuideVisits.IsDefault||!a.GuideVisits.IsEmpty||a.Revision<0||a.CharacterId!=a.World.CharacterId||a.DeploymentSha256!=d.Sha256||a.Quests.IsDefault||a.Deaths.IsDefault||a.Rewards.IsDefault||a.Quests.Length>16||a.Deaths.Length>4096||a.Rewards.Length>16)throw new InvalidDataException("recovery_snapshot_shape");
        World(a.World);
        if(a.Deaths.Any(x=>x is null||x.Evidence is null))throw new InvalidDataException("kill_recovery_null_death");
        if(a.Quests.Select(q=>q.QuestId).Distinct().Count()!=a.Quests.Length||a.Quests.Select(q=>q.InstanceId).Distinct().Count()!=a.Quests.Length||a.Rewards.Select(r=>r.QuestId).Distinct().Count()!=a.Rewards.Length)throw new InvalidDataException("recovery_duplicate_identity");
        foreach(var q in a.Quests)
        {
            var def=d.Get(q.QuestId);
            if(q.SourceSha256!=def.SourceSha256||!Id(q.InstanceId)||q.AcceptedDeathFloor<0||!Enum.IsDefined(q.Phase)||q.Progress<0||q.Progress>def.TargetCount||(q.Phase==QuestPhase.Active?q.Progress>=def.TargetCount:q.Progress!=def.TargetCount))throw new InvalidDataException("recovery_quest_shape");
            var consumed=a.Deaths.Where(x=>x.QuestId==q.QuestId).ToArray();
            if(def.Primitive=="Talk"?consumed.Length!=0:consumed.Length!=q.Progress)throw new InvalidDataException("kill_recovery_progress_count");
            foreach(var item in consumed){var e=item.Evidence;
                if(item.InstanceId!=q.InstanceId||e is null||string.IsNullOrWhiteSpace(e.DeathId)||e.DeathId.Length>256||e.KillerCharacterId!=a.CharacterId||e.MapId==0||e.Epoch<=0||e.ServerSequence<=q.AcceptedDeathFloor||e.Identity is null||e.Identity.MapId!=e.MapId||!def.KillTargets.Contains(e.Identity))throw new InvalidDataException("kill_recovery_death_identity");
                history.RequireCommitted(e);
            }
            var rs=a.Rewards.Where(r=>r.QuestId==q.QuestId).ToArray();
            if(rs.Length!=(q.Phase==QuestPhase.Completed?1:0))throw new InvalidDataException("recovery_receipt_phase");
            foreach(var r in rs)if(r.InstanceId!=q.InstanceId||r.SourceSha256!=q.SourceSha256||r.Experience!=def.Experience||r.ReceiptId!=Receipt(a,def,q))throw new InvalidDataException("recovery_receipt_identity");
        }
        if(a.Deaths.Any(x=>x is null||x.Evidence is null||!a.Quests.Any(q=>q.QuestId==x.QuestId))||a.Deaths.Select(x=>x.DeathId).Distinct(StringComparer.Ordinal).Count()!=a.Deaths.Length)throw new InvalidDataException("kill_recovery_orphan_duplicate_death");
        if(a.Rewards.Any(r=>!a.Quests.Any(q=>q.QuestId==r.QuestId)))throw new InvalidDataException("recovery_orphan_reward");
        _=a.TotalEarned;
    }
    public static void Transition(Deployment d,Aggregate? before,QuestTransaction tx,IRootDeathHistory history)
    {
        if(tx is null||!Id(tx.TransactionId)||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""})||tx.AfterSha256!=Policy.Hash(tx.After))throw new InvalidDataException("recovery_transaction_hash");
        var a=tx.After;Snapshot(d,a,history);
        if(before is null)
        {
            if(tx.Kind!="Genesis"||tx.BeforeRevision!=-1||a.Revision!=0||a.Quests.Length!=0||a.Rewards.Length!=0||tx.BeforeSha256!=Policy.Hash(a with{Revision=-1}))throw new InvalidDataException("recovery_genesis");
            return;
        }
        Snapshot(d,before,history);
        if(tx.BeforeRevision!=before.Revision||tx.BeforeSha256!=Policy.Hash(before)||a.Revision!=checked(before.Revision+1)||a.CharacterId!=before.CharacterId||a.DeploymentSha256!=before.DeploymentSha256)throw new InvalidDataException("recovery_cas");
        if(tx.Kind=="Resume")
        {
            ResumeScope(before.World,a.World);
            if(!Same(before.Quests,a.Quests)||!Same(before.Rewards,a.Rewards)||!Same(before.Deaths,a.Deaths))throw new InvalidDataException("recovery_resume_mutation");
            return;
        }
        Scope(before.World,a.World,false);
        if(tx.Kind is not ("Death" or "RootDeath")&&!Same(before.Deaths,a.Deaths))throw new InvalidDataException("recovery_talk_death_mutation");
        QuestState old,changed;
        if(tx.Kind=="Accept")
        {
            if(a.Quests.Length!=before.Quests.Length+1||!Same(a.Quests.RemoveAt(a.Quests.Length-1),before.Quests)||!Same(before.Rewards,a.Rewards))throw new InvalidDataException("recovery_accept_prefix");
            changed=a.Quests[^1];Eligible(d.Get(changed.QuestId),a.World,before);
            if(changed.Phase!=QuestPhase.Active||changed.Progress!=0)throw new InvalidDataException("recovery_accept_phase");
            return;
        }
        if(a.Quests.Length!=before.Quests.Length)throw new InvalidDataException("recovery_quest_count");
        var indices=Enumerable.Range(0,a.Quests.Length).Where(i=>a.Quests[i]!=before.Quests[i]).ToArray();
        if(indices.Length!=1)throw new InvalidDataException("recovery_single_quest_step");
        int at=indices[0];old=before.Quests[at];changed=a.Quests[at];var definition=d.Get(old.QuestId);Eligible(definition,a.World,before);
        if(tx.Kind is "Death" or "RootDeath")
        {
            if(definition.Primitive!="Kill"||old.Phase!=QuestPhase.Active||a.Deaths.Length!=before.Deaths.Length+1||!Same(a.Deaths.RemoveAt(a.Deaths.Length-1),before.Deaths)||!Same(before.Rewards,a.Rewards))throw new InvalidDataException("kill_recovery_death_prefix");
            var evidence=a.Deaths[^1];int progress=checked(old.Progress+1);
            if(evidence.QuestId!=old.QuestId||evidence.InstanceId!=old.InstanceId||(tx.Kind=="Death"&&(evidence.Evidence.MapId!=a.World.MapId||evidence.Evidence.Epoch!=a.World.Epoch))||changed!=old with{Progress=progress,Phase=progress==definition.TargetCount?QuestPhase.Ready:QuestPhase.Active})throw new InvalidDataException("kill_recovery_death_step");
        }
        else if(tx.Kind=="Talk")
        {
            if(definition.Primitive!="Talk"||old.Phase!=QuestPhase.Active||changed!=old with{Phase=QuestPhase.Ready,Progress=1}||!Same(before.Rewards,a.Rewards))throw new InvalidDataException("recovery_talk_step");
        }
        else if(tx.Kind=="Submit")
        {
            if(old.Phase!=QuestPhase.Ready||changed!=old with{Phase=QuestPhase.Completed}||a.Rewards.Length!=before.Rewards.Length+1||!Same(a.Rewards.RemoveAt(a.Rewards.Length-1),before.Rewards))throw new InvalidDataException("recovery_submit_step");
        }
        else throw new InvalidDataException("recovery_kind_not_supported");
    }
}
