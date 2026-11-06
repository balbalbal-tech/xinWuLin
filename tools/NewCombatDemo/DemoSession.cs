using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatJournal;
using XinWuLin.SourceAlignedDamage;

namespace XinWuLin.NewCombatDemo;

/// <summary>Local synthetic demonstration only. No network, authentication or old-save route.</summary>
public sealed class DemoSession
{
    private JournalStore? store;
    private AttackCommand? lastCommand;
    private bool unresolvedPrevious;
    public ArenaSnapshot? Snapshot { get; private set; }
    public string Status { get; private set; } = "Supply an existing, owned journal parent or open an explicit NEW journal.";
    public string LastResult { get; private set; } = "No attack yet.";
    public string StorePath => store?.StorePath ?? "";
    public long Generation { get; private set; }
    public bool NeedsRecovery { get; private set; }
    public bool CanSwitch => !NeedsRecovery && !unresolvedPrevious;
    public bool CanAttack => store is not null && Snapshot is not null && !NeedsRecovery && !unresolvedPrevious && Snapshot.Actors.All(a=>a.CurrentHp>0);
    public bool CanRetry => store is not null && lastCommand is not null && !NeedsRecovery;
    // Local test observation seam only. The actual journal operation always runs first.
    // No observer is loaded from input or stored data; ordinary operation leaves this null.
    internal Func<JournalAttackResult,JournalAttackResult>? ObserveResultForTest { get; set; }
    public void InvalidateHeldInput() => Generation++;

    public bool Create(string parent,int firstLevel,int secondLevel,uint seed)
    {
        if(NeedsRecovery||unresolvedPrevious){Status="Recover and resolve the retained request before switching.";return false;}
        var opened=JournalStore.CreateNew(parent,new(Guid.NewGuid(),Guid.NewGuid(),firstLevel,Guid.NewGuid(),secondLevel,seed));
        return Adopt(opened);
    }
    public bool Open(string path)
    {
        if(NeedsRecovery||unresolvedPrevious){Status="Recover and resolve the retained request before switching.";return false;}
        return Adopt(JournalStore.OpenExisting(path));
    }
    private bool Adopt(JournalOpenResult opened)
    {
        Generation++;Status=opened.Code;
        if(!opened.Accepted||opened.Store is null||opened.Snapshot is null)return false;
        store=opened.Store;Snapshot=opened.Snapshot;lastCommand=null;NeedsRecovery=false;unresolvedPrevious=false;
        LastResult="Loaded committed HP and revisions. No attack replayed by the UI.";return true;
    }
    public bool Recover()
    {
        Generation++;
        if(store is null){Status="No current journal.";return false;}
        JournalReadResult read=store.Read();Status=read.Code;
        if(!read.Accepted||read.Snapshot is null){Snapshot=null;NeedsRecovery=true;return false;}
        Snapshot=read.Snapshot;NeedsRecovery=false;
        LastResult="Verified committed state. Retry last request to resolve its identity, if retained.";return true;
    }
    public bool Attack(int attackerIndex)
    {
        if(!CanAttack||attackerIndex is <0 or >1){Status="Attack unavailable. Recover or create a separate new scenario.";return false;}
        var snapshot=Snapshot!;var a=snapshot.Actors[attackerIndex];var t=snapshot.Actors[1-attackerIndex];
        // This button explicitly advances NEW logical time; it is not a trusted wall-clock cooldown.
        long time=Math.Max(0,Math.Max(snapshot.LastAcceptedTimeMilliseconds,a.ReadyAtMilliseconds));
        lastCommand=new(Guid.NewGuid(),snapshot.ScenarioId,a.CharacterId,t.CharacterId,snapshot.Revision,a.Revision,t.Revision,time);
        return Apply(lastCommand);
    }
    public bool Retry()
    {
        if(!CanRetry){Status="Recover first, or no retained request exists.";return false;}
        return Apply(lastCommand!);
    }
    private bool Apply(AttackCommand command)
    {
        JournalAttackResult result=store!.Attack(command);
        if(ObserveResultForTest is { } observe)result=observe(result);
        Status=result.Code;
        if(result.Outcome==JournalOutcome.OutcomeUnknown)
        {NeedsRecovery=true;unresolvedPrevious=true;Snapshot=null;LastResult="Outcome unknown. No damage asserted. Recover before retry.";return false;}
        if(!result.Accepted||result.Snapshot is null||result.Receipt is null)
        {
            // A competing writer may have advanced state. Never pretend our prior view is current.
            // A transient failure or storage rejection cannot establish the retained identity's
            // outcome. Preserve any earlier Unknown until this exact command obtains a receipt.
            NeedsRecovery=true;Snapshot=null;LastResult="No successful receipt. Recover before continuing.";return false;
        }
        Snapshot=result.Snapshot;NeedsRecovery=false;unresolvedPrevious=false;
        var r=result.Receipt;var d=r.Arithmetic;
        bool critical=d.ProbabilityTrace.Any(x=>x.Stage=="critical"&&x.Passed);
        string outcome=d.Outcome==DamageOutcome.Miss?"MISS":critical?"CRITICAL":"HIT";
        LastResult=$"{(result.Outcome==JournalOutcome.Replay?"REPLAY (no new damage)":"COMMITTED")} | {outcome} | damage {d.Damage} | HP {d.HpBefore} -> {d.HpAfter}"+
            $"\nReceipt revision {r.ArenaRevisionAfter}; current revision {Snapshot.Revision}; seed {d.SeedBefore} -> {d.SeedAfter}; draws {d.ProbabilityDraws}"+
            $"\n{(r.TargetDied?"Historical target-death flag; no reward/event dispatched.":"No death transition in this receipt.")}";
        return true;
    }
}
