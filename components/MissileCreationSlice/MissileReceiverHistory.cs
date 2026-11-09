namespace Jianxia2.SourceComponents;
public enum ReceiverHistoryGate { IdentityUnavailable, FilterDisabled, CandidateAlreadyRecorded, CandidateNotRecorded }
public readonly record struct ReceiverHistoryWrite(int Slot,int CandidateIdentityAt8,int NextSlot);
public sealed partial class MissileCreationSlice
{
    // Caller has reached e265c6 after the preceding owner/skill/candidate eligibility gates.
    // Candidate identity is observed NPC+8, not its pool index; no eligibility is inferred here.
    public ReceiverHistoryGate InspectReachedReceiverHistory(int index,int observedCandidateIdentityAt8)
    {
        RequireLive();
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)return ReceiverHistoryGate.IdentityUnavailable;
        var body=bodies[index];if(Read(body,0xc8)!=-1)return ReceiverHistoryGate.FilterDisabled;
        for(int i=0;i<5;i++)if(Read(body,0xd0+4*i)==observedCandidateIdentityAt8)return ReceiverHistoryGate.CandidateAlreadyRecorded;
        return ReceiverHistoryGate.CandidateNotRecorded;
    }
    // Explicit reached e26a5e slice, AFTER the receiver invocation returned normally.
    // No success bool: original writes even if receiver returned0. Identity must be reread then.
    public ReceiverHistoryWrite RecordReachedReceiverTail(int index,int rereadCandidateIdentityAt8)
    {
        RequireLive();
        if(index<=0||index>=bodies.Length||Read(bodies[index],0x2c)!=index)throw new InvalidOperationException("Held active missile required");
        var body=bodies[index];int slot=Read(body,0xe4);
        // NEW canonical safety domain: original uses this field directly as a memory index.
        if(slot<0||slot>=5)throw new InvalidOperationException("Canonical five-slot history cursor required");
        faulted=true;
        Write(body,0xd0+4*slot,rereadCandidateIdentityAt8);
        int next=(slot+1)%5;Write(body,0xe4,next);
        faulted=false;return new(slot,rereadCandidateIdentityAt8,next);
    }
}
