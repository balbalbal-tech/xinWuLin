using Jianxia2.Server.GS.SendBuffer;
namespace Jianxia2.MobileSourceMovementOrder;

// NEW single-consumer ordering model, not a socket writer or a timer. It owns no
// payload bytes. Actual Host integration and provenance minting remain deferred.
public sealed class New_MovementSendOrder
{
    public const int MaximumReservedFrames=64;
    public const int MaximumReservedBytes=1024*1024;
    private readonly Queue<New_OrderedWrite> pending=[];
    private New_OrderedWrite? active;
    private long sequence,releasedThrough;
    private byte outerToggle;
    public int ReservedFrames {get;private set;}
    public int ReservedBytes {get;private set;}
    public bool Closed {get;private set;}
    public string? CloseReason {get;private set;}
    public long SuccessfulPrefixThrough {get;private set;}
    public int RetiredBeforeWrite {get;private set;}

    public bool EnqueueSource(string id,int bytes,ushort opcode,New_SendAuthority authority,
        uint actualUid,object actualCreation,New_DispatchProvenance provenance)
    {
        ArgumentNullException.ThrowIfNull(provenance);
        if(opcode!=provenance.MobileOpcode||actualUid!=provenance.Observation.SourceUid||
            !ReferenceEquals(actualCreation,provenance.Observation.Creation))
            throw new ArgumentException("source_dispatch_provenance_mismatch");
        return Enqueue(id,bytes,opcode,authority,provenance,false);
    }

    // All unproven/control frames use this lane, including NEW immediate Chase217.
    // It releases the preceding source prefix FIRST, then itself; later source
    // entries remain held. No opcode-based pooling or latest-position collapse.
    public bool EnqueueImmediate(string id,int bytes,ushort opcode,New_SendAuthority authority)
        =>Enqueue(id,bytes,opcode,authority,null,true);

    private bool Enqueue(string id,int bytes,ushort opcode,New_SendAuthority authority,
        New_DispatchProvenance? provenance,bool barrier)
    {
        if(Closed)return false;
        ArgumentNullException.ThrowIfNull(authority);
        if(string.IsNullOrEmpty(id)||bytes<=0||authority.Scope is null||authority.Selection is null||
            authority.Ticket is null||authority.Session is null)throw new ArgumentException("invalid_ordered_frame");
        if(ReservedFrames==MaximumReservedFrames||(long)ReservedBytes+bytes>MaximumReservedBytes)
        {Close("capacity");return false;}
        var frame=new New_OrderedWrite(checked(++sequence),id,bytes,opcode,authority,provenance);
        pending.Enqueue(frame);ReservedFrames++;ReservedBytes+=bytes;
        if(barrier)releasedThrough=frame.Sequence;
        return true;
    }

    public void AtSourceMainTail(bool reachedTail,uint storedFrame)
    {if(Recovered_DrainOpportunities.MainTailAt453E2B(reachedTail,storedFrame))ReleaseCurrentPrefix();}
    public void AtSourceOuterReturn(bool normalNonzeroMainReturn)
    {
        var result=Recovered_DrainOpportunities.OuterAt453264(normalNonzeroMainReturn,outerToggle);
        outerToggle=result.NextToggle;
        if(result.DrainAll)ReleaseCurrentPrefix();
    }
    private void ReleaseCurrentPrefix(){if(!Closed)releasedThrough=sequence;}

    // The callback is a KNOWN synchronous observation, not an await or a Host
    // dictionary read. A real writer must call this under its existing exact
    // send authority/ticket gates and start the write before releasing those.
    public New_OrderedWrite? TryBeginWrite(Func<New_SendAuthority,bool> authorizedAtWriteStart)
    {
        if(active is not null)throw new InvalidOperationException("single_writer_in_flight");
        if(Closed)return null;
        ArgumentNullException.ThrowIfNull(authorizedAtWriteStart);
        while(pending.TryPeek(out var frame)&&frame.Sequence<=releasedThrough)
        {
            bool authorized;
            try{authorized=authorizedAtWriteStart(frame.Authority);}
            catch{Close("authority_observation_failed");throw;}
            if(!authorized)
            {pending.Dequeue();ReleaseReservation(frame);RetiredBeforeWrite++;continue;}
            pending.Dequeue();active=frame;return frame;
        }
        return null;
    }

    // Once a write has started, revocation cannot recall its bytes. Success is
    // consumed exactly once. Failure may include a partial socket write: close
    // and discard the suffix, never requeue/replay this frame or an earlier one.
    public void CompleteWrite(New_OrderedWrite write,bool success)
    {
        if(active is null||!ReferenceEquals(active,write))throw new InvalidOperationException("write_lease_not_current");
        active=null;ReleaseReservation(write);
        if(success)SuccessfulPrefixThrough=write.Sequence;
        else Close("write_failed_no_replay");
    }

    public void Close(string reason)
    {
        if(Closed)return;
        Closed=true;CloseReason=reason;
        while(pending.TryDequeue(out var frame))ReleaseReservation(frame);
        // Active write retains its reservation until its actual completion.
    }
    private void ReleaseReservation(New_OrderedWrite frame)
    {ReservedFrames--;ReservedBytes-=frame.ByteCount;}
}
