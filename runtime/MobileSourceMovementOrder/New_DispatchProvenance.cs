namespace Jianxia2.MobileSourceMovementOrder;

// NEW typed observations for the already-recovered successful command callback.
// The future trusted producer must supply actual held-root facts. A wire opcode
// by itself cannot create this provenance; this class does not execute native GS.
public readonly record struct New_DispatchObservation(long AcceptedFrame,uint SourceUid,object Creation,
    int CommandKind,bool HeadPopped,bool DispatcherSucceeded,bool SuccessfulCopyCommitted,bool NotificationAllowed);
public sealed class New_DispatchProvenance
{
    private New_DispatchProvenance(New_DispatchObservation observation)=>Observation=observation;
    public New_DispatchObservation Observation {get;}
    public ushort MobileOpcode=>Observation.CommandKind==2?(ushort)215:(ushort)217;
    public static New_DispatchProvenance? FromKnownSuccessfulCallback(New_DispatchObservation observation)
    {
        if(observation.AcceptedFrame<=0||observation.SourceUid==0||observation.Creation is null||
            observation.CommandKind is not(1 or 2)||!observation.HeadPopped||!observation.DispatcherSucceeded||
            !observation.SuccessfulCopyCommitted||!observation.NotificationAllowed)return null;
        return new(observation);
    }
}

// Opaque exact objects, not equality-by-character-number. The real sender owns
// revocation and must recheck all these at the exact write-start synchronization.
public sealed record New_SendAuthority(object Scope,object Selection,object Ticket,object Session);
public sealed class New_OrderedWrite
{
    internal New_OrderedWrite(long sequence,string id,int bytes,ushort opcode,New_SendAuthority authority,
        New_DispatchProvenance? provenance)
    {Sequence=sequence;Id=id;ByteCount=bytes;Opcode=opcode;Authority=authority;Provenance=provenance;}
    public long Sequence {get;}
    public string Id {get;}
    public int ByteCount {get;}
    public ushort Opcode {get;}
    public New_SendAuthority Authority {get;}
    public New_DispatchProvenance? Provenance {get;}
}
