namespace Jianxia2.Server.GS.Actors;

/// <summary>Owned value observation of a completed current-state operation. SameRootOwner
/// denotes a managed reference, never a native pointer number. Operation is a NEW trace
/// ordinal, unrelated to source identity, generation, pool membership or logical time.</summary>
public readonly record struct Recovered_NpcIndexSetupObservation(
    long Operation, int SourceSite, int Offset, int Width, uint? ScalarBits, bool SameRootOwner);

public sealed partial class Recovered_NpcFreshConstruction
{
    private readonly List<Recovered_NpcIndexSetupObservation> indexSetupTrace=[];
    private long indexSetupOperations;

    /// <summary>Current owner at NPC+0x118: source-known null after fresh construction,
    /// then this same root after index setup. Reads the authoritative current store.</summary>
    public Recovered_NpcFreshConstruction? CurrentOwnerAt118
    {
        get { lock(NewSerialGate) { RequireLive(); return IsKnownNull(0x118) ? null : ReadOwnerAt(0x118); } }
    }

    /// <summary>Complete local 0x5ae3ee/0x5e9e48 writes, on this existing held root.
    /// Accepts every int32 pattern; admission is the caller's separate responsibility.
    /// Caller serializes operations, reads and disposal on each root. NEW trace capacity
    /// and ordinal checks happen before writes; no native atomicity claim is made.</summary>
    public void Recovered_SetupIndexAt5ae3ee(int index)
    { lock(NewSerialGate) { 
        NewRequireUnclaimed();
        RequireLive();
        // NEW managed bookkeeping can fail before the first source-mapped write.
        long operation=checked(indexSetupOperations+1);
        indexSetupTrace.EnsureCapacity(10);
        currentReferences.EnsureCapacity(checked(currentReferences.Count+1));
        indexSetupTrace.Clear(); // Bounded NEW history: only the latest ten writes are retained.
        uint bits=unchecked((uint)index);
        WriteIndexSetupDword(operation,0x5ae404,0x0c,bits);
        WriteIndexSetupDword(operation,0x5ae40e,0x108,bits);
        // Original call at 0x5ae429 passes this+0x118 and this. No surrogate fragment.
        currentReferences[0x118]=this;
        for(int i=0;i<8;i++)WriteCurrent(0x118+i,new(0x118+i,true,null,"npc",0));
        indexSetupTrace.Add(new(operation,0x5e9e5c,0x118,8,null,true));
        WriteIndexSetupDword(operation,0x5e9e63,0x120,0);
        WriteIndexSetupDword(operation,0x5e9e6e,0x124,0);
        WriteIndexSetupDword(operation,0x5e9e79,0x128,0);
        WriteIndexSetupDword(operation,0x5e9e84,0x12c,0);
        WriteIndexSetupDword(operation,0x5e9e8f,0x130,0);
        WriteIndexSetupDword(operation,0x5e9e9a,0x134,0);
        WriteIndexSetupDword(operation,0x5ae435,0x14d8,bits);
        indexSetupOperations=operation;
     } }

    private void WriteIndexSetupDword(long operation,int site,int offset,uint bits)
    {
        // Only the nine fixed scalar locations above are callable; none overlaps a
        // source reference. This is deliberately not a public arbitrary-memory writer.
        for(int i=0;i<4;i++)WriteCurrent(offset+i,new(offset+i,true,unchecked((byte)(bits>>(8*i))),null,null));
        indexSetupTrace.Add(new(operation,site,offset,4,bits,false));
    }

    /// <summary>Owned latest-operation snapshot (at most ten writes), available after disposal. This separate
    /// trace never appends to constructor observations or alters constructor snapshots.</summary>
    public Recovered_NpcIndexSetupObservation[] CopyLastIndexSetupTrace()=>indexSetupTrace.ToArray();
}
