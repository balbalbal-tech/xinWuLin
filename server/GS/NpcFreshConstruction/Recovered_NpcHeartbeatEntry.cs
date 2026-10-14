namespace Jianxia2.Server.GS.Actors;

/// <summary>NEW descriptive outcomes for this finite entry operation. Only the first
/// three reach the source return. None means that an NPC body, AI or world was updated.</summary>
public enum Recovered_HeldNpcHeartbeatOutcome
{
    SameFrameReturned,
    Kind11Returned,
    NonPositiveIndexReturned,
    UnsupportedKind4Body,
    UnsupportedKind14Body,
    UnsupportedPositiveIndexBody,
    UnknownCurrentField
}

public enum Recovered_NpcHeartbeatObservationKind
{
    RootRead, SuppliedStableFrameObservation, StampWrite, Branch, SourceReturn,
    UnsupportedBody, UnknownCurrentField
}

/// <summary>Owned value trace. Offset is a root-relative offset for root accesses,
/// global-relative +0x1c for caller observations, and -1 when not an access.</summary>
public readonly record struct Recovered_NpcHeartbeatObservation(
    int SourceSite, Recovered_NpcHeartbeatObservationKind Kind, int Offset,
    uint? Bits, bool? BranchTaken);

public readonly record struct Recovered_HeldNpcHeartbeatResult(
    Recovered_HeldNpcHeartbeatOutcome Outcome, int BoundaryPc, bool StampWritten,
    int? UnknownRootOffset)
{
    public bool ReachedSourceReturn => Outcome is Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned
        or Recovered_HeldNpcHeartbeatOutcome.Kind11Returned
        or Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned;
}

public sealed partial class Recovered_NpcFreshConstruction
{
    private readonly List<Recovered_NpcHeartbeatObservation> heartbeatEntryTrace=[];

    /// <summary>Applies the proved prefix of 0x5aa094 to this held root, stopping before
    /// unimplemented body work. The mandatory argument is an observed uint32 logical
    /// global frame, not wall time. NEW stable-snapshot adaptation: the same supplied
    /// observation substitutes both original global+0x1c loads if the second is reached.
    /// Caller serializes reads, operations and disposal; no clock is read internally.</summary>
    public Recovered_HeldNpcHeartbeatResult Recovered_EnterHeartbeatAt5aa094(uint observedStableGlobalFrame)
    { lock(NewSerialGate) { 
        NewRequireUnclaimed();
        return EnterHeartbeatCore(observedStableGlobalFrame);
     } }

    internal Recovered_HeldNpcHeartbeatResult New_EnterOwnedHeartbeat(object owner,uint observedStableGlobalFrame)
    {
        NewAssertAuthority(owner);
        return EnterHeartbeatCore(observedStableGlobalFrame);
    }

    private Recovered_HeldNpcHeartbeatResult EnterHeartbeatCore(uint observedStableGlobalFrame)
    {
        RequireLive();
        // NEW bounded diagnostic storage reservation occurs before source observations
        // or writes. No allocation, callback or constructor-history append follows.
        heartbeatEntryTrace.EnsureCapacity(14);
        heartbeatEntryTrace.Clear();
        if(!TryReadHeartbeatDword(0x5aa0a8,0x18e8,out uint priorStamp))
            return UnknownHeartbeatField(0x5aa0a8,0x18e8,false);
        ObserveHeartbeatFrame(0x5aa0b5,observedStableGlobalFrame);
        if(ObserveHeartbeatBranch(0x5aa0ba,priorStamp==observedStableGlobalFrame))
            return ReturnHeartbeat(Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned,false);

        ObserveHeartbeatFrame(0x5aa0c7,observedStableGlobalFrame);
        for(int i=0;i<4;i++)WriteCurrent(0x18e8+i,new(0x18e8+i,true,unchecked((byte)(observedStableGlobalFrame>>(8*i))),null,null));
        heartbeatEntryTrace.Add(new(0x5aa0ce,Recovered_NpcHeartbeatObservationKind.StampWrite,0x18e8,observedStableGlobalFrame,null));

        // Deliberately read only AFTER the source stamp store. Unknown kind preserves
        // that real store and stops here; same-frame above never reads kind at all.
        if(!TryReadHeartbeatDword(0x5aa0d8,0x15c,out uint kind))
            return UnknownHeartbeatField(0x5aa0d8,0x15c,true);
        if(ObserveHeartbeatBranch(0x5aa0e1,kind==11))
            return ReturnHeartbeat(Recovered_HeldNpcHeartbeatOutcome.Kind11Returned,true);
        if(!TryReadHeartbeatDword(0x5aa0eb,0x15c,out kind))
            return UnknownHeartbeatField(0x5aa0eb,0x15c,true);
        if(!ObserveHeartbeatBranch(0x5aa0f4,kind!=4))
            return StopHeartbeat(Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind4Body,0x5aa0fa);
        if(!TryReadHeartbeatDword(0x5aa792,0x15c,out kind))
            return UnknownHeartbeatField(0x5aa792,0x15c,true);
        if(!ObserveHeartbeatBranch(0x5aa79b,kind!=14))
            return StopHeartbeat(Recovered_HeldNpcHeartbeatOutcome.UnsupportedKind14Body,0x5aa7a1);
        if(!TryReadHeartbeatDword(0x5aa8b3,0x0c,out uint index))
            return UnknownHeartbeatField(0x5aa8b3,0x0c,true);
        if(ObserveHeartbeatBranch(0x5aa8b8,unchecked((int)index)<=0))
            return ReturnHeartbeat(Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned,true);
        return StopHeartbeat(Recovered_HeldNpcHeartbeatOutcome.UnsupportedPositiveIndexBody,0x5aa8be);
    }

    private bool TryReadHeartbeatDword(int site,int offset,out uint value)
    {
        value=0;
        for(int i=0;i<4;i++)
        {
            var b=ReadCurrent(offset+i);
            if(!b.IsKnown||b.Value is null)return false;
            value|=(uint)b.Value.Value<<(i*8);
        }
        heartbeatEntryTrace.Add(new(site,Recovered_NpcHeartbeatObservationKind.RootRead,offset,value,null));return true;
    }
    private void ObserveHeartbeatFrame(int site,uint value)=>heartbeatEntryTrace.Add(new(site,Recovered_NpcHeartbeatObservationKind.SuppliedStableFrameObservation,0x1c,value,null));
    private bool ObserveHeartbeatBranch(int site,bool taken)
    {heartbeatEntryTrace.Add(new(site,Recovered_NpcHeartbeatObservationKind.Branch,-1,null,taken));return taken;}
    private Recovered_HeldNpcHeartbeatResult UnknownHeartbeatField(int site,int offset,bool written)
    {heartbeatEntryTrace.Add(new(site,Recovered_NpcHeartbeatObservationKind.UnknownCurrentField,offset,null,null));return new(Recovered_HeldNpcHeartbeatOutcome.UnknownCurrentField,site,written,offset);}
    private Recovered_HeldNpcHeartbeatResult ReturnHeartbeat(Recovered_HeldNpcHeartbeatOutcome outcome,bool written)
    {heartbeatEntryTrace.Add(new(0x5aaec4,Recovered_NpcHeartbeatObservationKind.SourceReturn,-1,null,null));return new(outcome,0x5aaec4,written,null);}
    private Recovered_HeldNpcHeartbeatResult StopHeartbeat(Recovered_HeldNpcHeartbeatOutcome outcome,int pc)
    {heartbeatEntryTrace.Add(new(pc,Recovered_NpcHeartbeatObservationKind.UnsupportedBody,-1,null,null));return new(outcome,pc,true,null);}

    /// <summary>Owned latest-entry trace, at most fourteen values. It can be retained
    /// after disposal and never mutates constructor facts or the separate index trace.</summary>
    public Recovered_NpcHeartbeatObservation[] CopyLastHeartbeatEntryTrace()=>heartbeatEntryTrace.ToArray();
}
