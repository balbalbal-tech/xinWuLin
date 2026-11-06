using System.Diagnostics;
using XinWuLin.NewCombatArena;
using XinWuLin.NewCombatJournal;

namespace XinWuLin.NewCombatProcess;

/// <summary>Trusted local launcher, NEW synthetic actors only. Not a real-game authentication service.</summary>
public sealed class LocalService
{
    private readonly string parent;
    private JournalStore? current;
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private long clockBase;
    public LocalService(string existingOwnedParent)
    {
        parent=Path.TrimEndingDirectorySeparator(Path.GetFullPath(existingOwnedParent));
        for(DirectoryInfo? d=new(parent);d is not null;d=d.Parent)
        {var a=File.GetAttributes(d.FullName);if((a&FileAttributes.Directory)==0||(a&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("plain_owned_parent_required");}
    }
    private Reply Result(Request r,ReplyKind kind,string code,JournalDefinition? definition=null,ArenaSnapshot? snapshot=null,AttackReceipt? receipt=null)
        =>new(Protocol.Version,r.RequestId,r.Operation,r.ScenarioId,kind,code,definition,snapshot,receipt);
    private string PathFor(Guid scenario)=>Path.Combine(parent,JournalStore.DirectoryPrefix+scenario.ToString("N"));
    private void Adopt(JournalStore store,ArenaSnapshot snapshot)
    {current=store;clockBase=Math.Max(0,snapshot.LastAcceptedTimeMilliseconds);clock.Restart();}
    public Reply Handle(Request r)
    {
        if(!Protocol.ShapeValid(r))return Result(r,ReplyKind.Rejected,"request_shape");
        if(r.Operation==Operation.Create)
        {
            // Scenario is the creation request identity. The owned NEW namespace makes an exact
            // same-definition retry observable; this is not proof of a real account's ownership.
            var created=JournalStore.CreateNew(parent,new(r.ScenarioId,Guid.NewGuid(),r.FirstLevel,Guid.NewGuid(),r.SecondLevel,r.InitialSeed));
            if(created.Accepted){Adopt(created.Store!,created.Snapshot!);return Result(r,ReplyKind.Created,created.Code,current!.Definition,created.Snapshot);}
            if(created.Code!="destination_exists")return Result(r,ReplyKind.Unavailable,created.Code);
            var opened=JournalStore.OpenExisting(PathFor(r.ScenarioId));
            if(!opened.Accepted)return Result(r,ReplyKind.Unavailable,opened.Code);
            var d=opened.Store!.Definition;
            if(d.FirstLevel!=r.FirstLevel||d.SecondLevel!=r.SecondLevel||d.InitialSeed!=r.InitialSeed||d.ReceiptLimit!=TestArena.MaximumReceiptLimit)
                return Result(r,ReplyKind.Rejected,"creation_identity_conflict");
            Adopt(opened.Store,opened.Snapshot!);return Result(r,ReplyKind.Replay,"creation_replay_no_reset",d,opened.Snapshot);
        }
        if(r.Operation==Operation.Open)
        {
            var opened=JournalStore.OpenExisting(PathFor(r.ScenarioId));
            if(!opened.Accepted)return Result(r,ReplyKind.Unavailable,opened.Code);
            Adopt(opened.Store!,opened.Snapshot!);return Result(r,ReplyKind.Opened,opened.Code,current!.Definition,opened.Snapshot);
        }
        if(current is null||current.Definition.ScenarioId!=r.ScenarioId)return Result(r,ReplyKind.Unavailable,"explicit_matching_open_required");
        if(r.Operation==Operation.Read)
        {
            var read=current.Read();return read.Accepted?Result(r,ReplyKind.Read,read.Code,current.Definition,read.Snapshot):Result(r,ReplyKind.Unavailable,read.Code);
        }
        var known=current.ReadReceipt(r.RequestId);
        if(!known.Accepted||known.Snapshot is null)return Result(r,ReplyKind.Unavailable,known.Code);
        if(known.Receipt is { } prior)return Historical(r,prior,known.Snapshot);
        var s=known.Snapshot;var a=s.Actors[r.AttackerSlot];var t=s.Actors[1-r.AttackerSlot];
        // Only service-observed elapsed time is accepted. Reopen conservatively restarts at last
        // accepted time, so it may wait an extra cooldown; it never trusts a client timestamp.
        long elapsed=clock.ElapsedMilliseconds;
        if(elapsed>long.MaxValue-TestArena.CooldownMilliseconds-clockBase)return Result(r,ReplyKind.Unavailable,"service_clock_exhausted");
        long now=clockBase+elapsed;
        var command=new AttackCommand(r.RequestId,r.ScenarioId,a.CharacterId,t.CharacterId,r.ExpectedArenaRevision,
            r.ExpectedAttackerRevision,r.ExpectedTargetRevision,now);
        var result=current.Attack(command);
        if(result.Accepted)return Result(r,result.Outcome==JournalOutcome.Replay?ReplyKind.Replay:ReplyKind.Committed,result.Code,current.Definition,result.Snapshot,result.Receipt);
        if(result.Outcome==JournalOutcome.OutcomeUnknown)return Result(r,ReplyKind.Unknown,result.Code);
        // A competing writer may have committed this identity between read and attack. Verify
        // the latest prefix before reporting a terminal rejection or replay.
        var after=current.ReadReceipt(r.RequestId);
        if(!after.Accepted||after.Snapshot is null)return Result(r,ReplyKind.Unavailable,after.Code);
        if(after.Receipt is { } raced)return Historical(r,raced,after.Snapshot);
        string[] finalDomain={"arena_revision_mismatch","attacker_revision_mismatch","target_revision_mismatch","attacker_dead","target_dead",
            "cooldown_pending","receipt_capacity_reached","logical_time_regression","logical_time_outside_NEW_domain"};
        return Result(r,finalDomain.Contains(result.Code)?ReplyKind.Rejected:ReplyKind.Unavailable,result.Code,
            snapshot:finalDomain.Contains(result.Code)?after.Snapshot:null);
    }
    private Reply Historical(Request r,AttackReceipt receipt,ArenaSnapshot currentSnapshot)
    {
        var c=receipt.Command;var a=currentSnapshot.Actors[r.AttackerSlot];var t=currentSnapshot.Actors[1-r.AttackerSlot];
        bool matches=c.CommandId==r.RequestId&&c.ScenarioId==r.ScenarioId&&c.AttackerId==a.CharacterId&&c.TargetId==t.CharacterId&&
            c.ExpectedArenaRevision==r.ExpectedArenaRevision&&c.ExpectedAttackerRevision==r.ExpectedAttackerRevision&&c.ExpectedTargetRevision==r.ExpectedTargetRevision;
        return matches?Result(r,ReplyKind.Replay,"verified_request_replay",current!.Definition,currentSnapshot,receipt):Result(r,ReplyKind.Rejected,"request_identity_conflict");
    }
}
