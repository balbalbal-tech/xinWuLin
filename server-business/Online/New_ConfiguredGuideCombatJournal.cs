using XinWuLin.NewQuest1201.Persistence;
using XinWuLin.NewWorldCombat;
using XinWuLin.NewWorldGuide1203.Aggregate;
namespace XinWuLin.NewWorldGuide1203.HostBridge;

// These values originate only from Host authenticated connection/world state. Not an RPC DTO.
public sealed record HostGuideCombatContext(bool Authenticated,string CharacterId,long ConnectionGeneration,bool Alive,QuestWorldPosition Position);
public sealed class ConfiguredGuideCombatJournal : ICombatJournalRecovery,IDisposable
{
    private readonly object hostGate;private readonly ICombatQuestAggregate store;private readonly AggregateLease lease;
    private readonly Func<HostGuideCombatContext?> current;private readonly string character;private readonly long connection;
    private bool disposed,inCommit;
    public ConfiguredGuideCombatJournal(object serializedHostGate,ICombatQuestAggregate store,AggregateLease lease,Func<HostGuideCombatContext?> current,string characterId,long connectionGeneration)
    {
        hostGate=serializedHostGate??throw new ArgumentNullException(nameof(serializedHostGate));this.store=store??throw new ArgumentNullException(nameof(store));this.lease=lease??throw new ArgumentNullException(nameof(lease));this.current=current??throw new ArgumentNullException(nameof(current));
        if(string.IsNullOrEmpty(characterId)||connectionGeneration<1)throw new ArgumentException("combat_journal_authenticated_owner_required");character=characterId;connection=connectionGeneration;
    }
    // Every Core.Attack/Tick/Create/Restore invocation must already hold this SAME Host gate.
    // Core -> journal reenters the monitor synchronously; no await and no independently scheduled Tick.
    public JournalAcknowledgement Commit(CombatMutation proposal)
    {
        lock(hostGate)
        {
            if(disposed||inCommit||store.IsFaulted)return Rejected();
            var context=current();if(context is null||!Valid(context))return Rejected();
            CombatQuestSnapshot expected;
            try{expected=store.Read();}catch{return Unknown();}
            if(expected.CharacterId!=character||(proposal.Kind!="Resume"&&expected.Position!=context!.Position)||proposal.After.CharacterId!=character||proposal.After.MapEpoch!=context.Position.MapEpoch||proposal.After.MapId!=context.Position.MapId||proposal.After.RuntimeMapId!=NewCombatPolicy.RuntimeMapId)return Rejected();
            if(proposal.Kind=="Genesis"?expected.Combat is not null:expected.Combat is null||NewCombatPolicy.Hash(expected.Combat)!=proposal.BeforeCheckpoint||expected.Combat.Revision!=proposal.BeforeRevision)return Rejected();
            inCommit=true;
            try
            {
                var committed=proposal.Kind=="Resume"?store.CommitResume(lease,expected,context!.Position,proposal):store.CommitCombat(lease,expected,proposal);var ack=committed.Acknowledgement;
                if(ack.Status!=JournalStatus.Committed)return ack.Status==JournalStatus.Rejected?Rejected():Unknown();
                // Never return a guessed acknowledgement; force recovery if commit or current owner is uncertain.
                if(disposed||!Valid(current())||current()!=context||committed.Snapshot.CharacterId!=character||committed.Snapshot.Position!=context.Position||committed.Snapshot.StoreRevision!=expected.StoreRevision+1||committed.Snapshot.Combat is not{} combat||NewCombatPolicy.Hash(combat)!=proposal.AfterCheckpoint||ack.MutationSha256!=proposal.MutationSha256||ack.Checkpoint!=proposal.AfterCheckpoint)return Unknown();
                return ack;
            }
            catch{return Unknown();}
            finally{inCommit=false;}
        }
    }
    public CombatMutation ReadCurrent()
    {
        lock(hostGate)
        {
            if(disposed||inCommit||store.IsFaulted||!Valid(current()))throw new InvalidOperationException("combat_recovery_owner");
            var snapshot=store.Read();if(snapshot.CharacterId!=character||snapshot.Combat is null||snapshot.KillQuest.LastCombatMutation is null)throw new InvalidOperationException("combat_recovery_missing");
            return snapshot.KillQuest.LastCombatMutation;
        }
    }
    private bool Valid(HostGuideCombatContext? c)=>c is{Authenticated:true,Alive:true}&&c.CharacterId==character&&c.ConnectionGeneration==connection&&c.Position.MapId==1&&c.Position.MapEpoch>0&&c.Position.Revision>0;
    private static JournalAcknowledgement Rejected()=>new(JournalStatus.Rejected,"","");
    private static JournalAcknowledgement Unknown()=>new(JournalStatus.OutcomeUnknown,"","");
    public void Dispose(){lock(hostGate){disposed=true;}}
}
