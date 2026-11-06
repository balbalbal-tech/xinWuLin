using System.Diagnostics;
using XinWuLin.NewCombatWorldAggregate;
using XinWuLin.NewCombatWorldJournal;

namespace XinWuLin.NewCombatWorldProcess;

public sealed record WorldServiceOpen(bool Accepted,string Code,WorldService? Service,WorldSnapshot? Current);
// The inherited pipe and owned launch directory are the trust boundary, not account authentication.
public sealed class WorldService:IDisposable
{
    public const double Step=.5;
    public const long MovementIntervalMilliseconds=250;
    private readonly WorldJournal journal;
    private readonly FileStream lease;
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private readonly long baseTime;
    private readonly object gate=new();
    private bool disposed;
    private WorldService(WorldJournal store,FileStream held,WorldSnapshot snapshot){journal=store;lease=held;baseTime=Math.Max(0,snapshot.LastAcceptedTimeMilliseconds);}
    public static WorldServiceOpen Open(string storePath)
    {
        FileStream? held=null;
        try
        {
            var opened=WorldJournal.OpenExisting(storePath);if(!opened.Accepted||opened.Store is null||opened.Current is null)return new(false,opened.Code,null,null);
            string path=Path.Combine(Path.GetDirectoryName(opened.Store.StorePath)!,".new-world-service-"+opened.Current.WorldId.ToString("N")+".lock");
            if(Path.Exists(path)&&(File.GetAttributes(path)&(FileAttributes.ReparsePoint|FileAttributes.Directory))!=0)return new(false,"service_lease_attributes",null,null);
            held=new FileStream(path,FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            if(held.Length!=0)throw new IOException("service_lease_shape");
            // Re-read after acquiring the service lease, so boot time is anchored to its verified prefix.
            var current=opened.Store.Read();if(!current.Accepted||current.Current is null){held.Dispose();return new(false,current.Code,null,null);}
            var service=new WorldService(opened.Store,held,current.Current);held=null;return new(true,"owned_local_service_not_account_auth",service,current.Current);
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException)
        {held?.Dispose();return new(false,"service_open_unavailable:"+e.GetType().Name,null,null);}
    }
    public WorldReply Handle(WorldRequest? request)
    {
        lock(gate)
        {
            Guid id=request?.RequestId??Guid.Empty;
            WorldReply Reply(WorldReplyKind kind,string code,WorldSnapshot? state=null,WorldCommitReceipt? receipt=null)=>new(WorldWire.Protocol,id,kind,code,state,receipt);
            if(disposed)return Reply(WorldReplyKind.Unavailable,"service_disposed");
            if(request is null||id==Guid.Empty||request.Protocol!=WorldWire.Protocol||!Enum.IsDefined(request.Action))return Reply(WorldReplyKind.VerifiedRejected,"request_shape");
            var read=journal.Read(request.Action==WorldAction.Read?null:id);
            if(!read.Accepted||read.Current is null)return Reply(WorldReplyKind.Unavailable,read.Code);
            if(!Scope(request,read.Current))return Reply(WorldReplyKind.VerifiedRejected,"world_scope_mismatch");
            if(request.Action==WorldAction.Read)return Reply(WorldReplyKind.Snapshot,"verified_current_world",read.Current);
            if(read.Receipt is not null)return Existing(request,read.Receipt);
            long now;
            try{now=checked(baseTime+clock.ElapsedMilliseconds);}catch(OverflowException){return Reply(WorldReplyKind.Unavailable,"service_clock_exhausted");}
            now=Math.Max(now,read.Current.LastAcceptedTimeMilliseconds);
            var command=Build(request,read.Current,now);
            if(command is null)return Reply(WorldReplyKind.VerifiedRejected,"intent_or_NEW_movement_gate",read.Current);
            var result=journal.ApplyTrusted(command);
            if(result.Accepted)return Reply(result.Outcome==WorldStoreOutcome.Replay?WorldReplyKind.Replay:WorldReplyKind.Committed,result.Code,result.Current,result.Receipt);
            if(result.Outcome is WorldStoreOutcome.OutcomeUnknown or WorldStoreOutcome.LockUnavailable)
                return Reply(WorldReplyKind.Pending,result.Code);
            // A stale admission or identity race is resolved against a newly verified full prefix.
            var final=journal.Read(id);if(!final.Accepted||final.Current is null)return Reply(WorldReplyKind.Pending,final.Code);
            if(final.Receipt is not null)return Existing(request,final.Receipt);
            return Reply(WorldReplyKind.VerifiedRejected,result.Code,final.Current);
        }
    }
    private WorldReply Existing(WorldRequest request,WorldCommitReceipt historical)
    {
        var earlier=journal.ReadRevision(historical.Command.ExpectedWorldRevision);
        if(!earlier.Accepted||earlier.Requested is null||earlier.Current is null)return new(WorldWire.Protocol,request.RequestId,WorldReplyKind.Pending,earlier.Code,null,null);
        // Reuse the persisted timestamp, not a new clock value, to reconstruct exact direction and scope.
        var expected=Build(request,earlier.Requested,historical.Command.ServerTime);
        return expected==historical.Command?
            new(WorldWire.Protocol,request.RequestId,WorldReplyKind.Replay,"verified_exact_historical_intent",earlier.Current,historical):
            new(WorldWire.Protocol,request.RequestId,WorldReplyKind.VerifiedRejected,"request_identity_conflict",earlier.Current,null);
    }
    private static bool Scope(WorldRequest r,WorldSnapshot s)=>r.WorldId==s.WorldId&&r.MapId==s.MapId&&r.MapEpoch==s.MapEpoch&&r.TargetId==s.Target.Id;
    private static WorldCommand? Build(WorldRequest r,WorldSnapshot s,long time)
    {
        if(!Scope(r,s)||r.WorldRevision!=s.Revision||r.OwnerCombatRevision!=s.Owner.CombatRevision||r.OwnerMovementRevision!=s.OwnerMovementRevision||
            r.TargetGeneration!=s.TargetGeneration||r.TargetCombatRevision!=s.Target.CombatRevision||r.TargetPoseRevision!=s.TargetPoseRevision)return null;
        if(r.Action==WorldAction.Attack)
        {
            var intent=new WorldAttackIntent(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,r.TargetId,r.WorldRevision,r.OwnerCombatRevision,r.OwnerMovementRevision,r.TargetGeneration,r.TargetCombatRevision,r.TargetPoseRevision);
            return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.Attack,r.WorldRevision,time,0,0,0,0,null,intent);
        }
        if(r.Action==WorldAction.Respawn)return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.Respawn,r.WorldRevision,time,0,r.TargetGeneration,0,0,null,null);
        if(r.Action is WorldAction.Left or WorldAction.Right or WorldAction.Forward or WorldAction.Back)
        {
            if(s.LastAcceptedTimeMilliseconds>=0&&(time<s.LastAcceptedTimeMilliseconds||time-s.LastAcceptedTimeMilliseconds<MovementIntervalMilliseconds))return null;
            var position=r.Action switch{WorldAction.Left=>s.OwnerPosition with{X=s.OwnerPosition.X-Step},WorldAction.Right=>s.OwnerPosition with{X=s.OwnerPosition.X+Step},
                WorldAction.Forward=>s.OwnerPosition with{Z=s.OwnerPosition.Z+Step},_=>s.OwnerPosition with{Z=s.OwnerPosition.Z-Step}};
            return new(r.RequestId,r.WorldId,r.MapId,r.MapEpoch,WorldOperation.OwnerMovement,r.WorldRevision,time,r.OwnerMovementRevision,0,0,0,position,null);
        }
        return null;
    }
    public void Dispose(){lock(gate){if(disposed)return;disposed=true;clock.Stop();lease.Dispose();}}
}
