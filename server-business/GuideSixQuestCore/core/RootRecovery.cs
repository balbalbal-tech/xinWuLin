namespace XinWuLin.GuideSixQuest;

// Server-only root authority. Never implement from a network DTO. The backend must
// validate its complete root history and pin the same root CAS until Commit.
public interface IRootBoundQuestJournal : IRecoverableQuestJournal
{
    void ValidateRootResume(Aggregate recovered,WorldContext current);
}
public sealed partial class QuestEngine
{
    public static QuestEngine RestoreFromRoot(Deployment d,ITrustedWorld w,IConfirmedDeathReader deaths,IMonotonicClock time,IRootBoundQuestJournal journal)
    {
        ArgumentNullException.ThrowIfNull(d);ArgumentNullException.ThrowIfNull(w);ArgumentNullException.ThrowIfNull(deaths);ArgumentNullException.ThrowIfNull(time);ArgumentNullException.ThrowIfNull(journal);
        var recovered=journal.ReadRecovered(d.Sha256);if(d.QuestIds.Any(id=>d.Get(id).Primitive=="Guide")){_=journal as IGuideRootProofAuthority??throw new InvalidDataException("guide_root_authority_required");GuideRootRecovery.Snapshot(d,recovered,journal as IRootDeathHistory??throw new InvalidDataException("root_death_history_required"));}else if(d.QuestIds.Any(id=>d.Get(id).Primitive=="Kill"))KillRootRecoveryRules.Snapshot(d,recovered,journal as IRootDeathHistory??throw new InvalidDataException("root_death_history_required"));else RecoveryRules.Snapshot(d,recovered);
        var current=w.Read();RootRecoveryRules.ResumeScope(recovered.World,current);journal.ValidateRootResume(recovered,current);
        long sequence=deaths.LatestSequence;if(sequence<0||recovered.Quests.Any(q=>q.AcceptedDeathFloor>sequence))throw new InvalidDataException("root_recovery_death_sequence_regression");
        var core=new QuestEngine(d,w,deaths,time,journal,recovered){busy=true,lastDeathSequence=sequence};
        try { var result=core.Commit("RootResume",recovered with{Revision=checked(recovered.Revision+1),World=current},current,null);
            if(result.Status!="Applied")throw new InvalidOperationException("root_recovery_not_acknowledged");return core; }
        finally { core.busy=false; }
    }
}
public static class RootRecoveryRules
{
    public const string Version="NEW-generic-talk-root-cas-reconcile-v1-20261027";
    public static void ResumeScope(WorldContext before,WorldContext after)
    {
        RecoveryRules.ResumeScope(before,after with{Level=before.Level});
        if(after.Level<before.Level)throw new InvalidDataException("root_recovery_level_regression");
    }
    public static void Transition(Deployment d,Aggregate? before,QuestTransaction tx,WorldContext rootWorld)=>Transition(d,before,tx,rootWorld,null);
    public static void Transition(Deployment d,Aggregate? before,QuestTransaction tx,WorldContext rootWorld,IRootDeathHistory? deaths)=>Transition(d,before,tx,rootWorld,deaths,null);
    public static void Transition(Deployment d,Aggregate? before,QuestTransaction tx,WorldContext rootWorld,IRootDeathHistory? deaths,IGuideRootProofAuthority? guideAuthority)
    {
        if(d.QuestIds.Any(id=>d.Get(id).Primitive=="Guide")){GuideRootRecovery.Transition(d,before,tx,rootWorld,deaths??throw new InvalidDataException("root_death_history_required"),guideAuthority??throw new InvalidDataException("guide_root_authority_required"));return;}
        bool kill=d.QuestIds.Any(id=>d.Get(id).Primitive=="Kill");
        if(kill&&deaths is null)throw new InvalidDataException("root_death_history_required");
        if(tx.After.World!=rootWorld)throw new InvalidDataException("root_generic_authority_projection");
        if(tx.Kind!="RootResume"){if(kill)KillRootRecoveryRules.Transition(d,before,tx,deaths!);else RecoveryRules.Transition(d,before,tx);return;}
        if(before is null||tx.TransactionSha256!=Policy.Hash(tx with{TransactionSha256=""})||tx.AfterSha256!=Policy.Hash(tx.After))throw new InvalidDataException("root_resume_original_hash");
        ResumeScope(before.World,rootWorld);
        // Reuse the old strict Resume validator for all identities, task/receipt
        // preservation, and monotone connection/epoch/pose checks. Only Level is
        // restored to the historical value in this validation-only projection.
        var after=tx.After with{World=rootWorld with{Level=before.World.Level}};
        var projected=tx with{Kind="Resume",After=after,AfterSha256=Policy.Hash(after),TransactionSha256=""};
        projected=projected with{TransactionSha256=Policy.Hash(projected)};
        if(kill)KillRootRecoveryRules.Transition(d,before,projected,deaths!);else RecoveryRules.Transition(d,before,projected);
    }
}
