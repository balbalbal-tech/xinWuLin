using System.Buffers.Binary;

namespace Jianxia2.Server.GS.Actors;

public enum Recovered_Npc14d8Knowledge { Unknown, ScalarByte, ThisRelativeReference, OwnedBackingReference }
public enum Recovered_Npc14d8AllocationFailure { None, LogicalByteBudget, RequestBudget, InjectedFailure, ManagedAllocationFailure }
public readonly record struct Recovered_Npc14d8Byte(int Offset, Recovered_Npc14d8Knowledge Knowledge, byte? Scalar, int? ReferenceOffset);
public readonly record struct Recovered_Npc14d8Write(int SourceSite, string Region, int Offset, int Width, Recovered_Npc14d8Knowledge Knowledge, int Value);
public readonly record struct Recovered_Npc14d8Call(int SourceSite, int TargetEntry, int ThisOffset);
public readonly record struct Recovered_Npc14d8IndexPair(int First, int Second);
public sealed record Recovered_Npc14d8AllocationPolicy(long MaximumLogicalBytes = 512, int MaximumLogicalRequests = 1, bool FailFirstRequest = false);
public readonly record struct Recovered_Npc14d8Accounting(int RequestsAttempted, int AllocationsCompleted, long CumulativeLogicalBytes, long PeakLogicalBytes, long LiveLogicalBytes);
public sealed record Recovered_Npc14d8ConstructionResult(Recovered_NpcChild14d8? State, Recovered_Npc14d8AllocationFailure Failure, Recovered_Npc14d8Accounting Accounting);

/// <summary>NEW typed owned index reference, never a native pointer or a pool membership claim.</summary>
public sealed class Recovered_Npc14d8IndexReference
{
    internal Recovered_NpcChild14d8 Owner { get; }
    public int EntryIndex { get; }
    public int LogicalByteOffset => EntryIndex * 8;
    internal Recovered_Npc14d8IndexReference(Recovered_NpcChild14d8 owner, int index) { Owner=owner; EntryIndex=index; }
}

/// <summary>The complete three-null-word local constructor 6bb84a closure only.
/// No original element type or nonempty behavior is inferred.</summary>
public sealed class Recovered_Npc14d8Vector
{
    public object? PointerAt00 { get; }
    public object? PointerAt08 { get; }
    public object? PointerAt10 { get; }
    internal Recovered_Npc14d8Vector() { PointerAt00=null; PointerAt08=null; PointerAt10=null; }
}

/// <summary>Fresh 6b2a58 local state with explicitly NEW owned managed allocation.
/// Bounded prefix 0x328 is not native sizeof. Native allocator/hooks, arbitrary reuse/reset,
/// original destruction, whole NPC construction and pool readiness are not implemented.</summary>
public sealed partial class Recovered_NpcChild14d8 : IDisposable
{
    public const int RepresentedExtent=0x328;
    public const int BackingEntryCount=64;
    public const int BackingLogicalBytes=512;
    private readonly Recovered_FreshTreeHeader[] trees=new Recovered_FreshTreeHeader[4];
    private readonly Recovered_Npc14d8Byte[] observations=Enumerable.Range(0,RepresentedExtent)
        .Select(i=>new Recovered_Npc14d8Byte(i,Recovered_Npc14d8Knowledge.Unknown,null,null)).ToArray();
    private readonly List<Recovered_Npc14d8Write> writes=[];
    private readonly List<Recovered_Npc14d8Call> calls=[];
    private readonly List<string> disposalEvents=[];
    private byte[]? backing;
    private bool disposed;
    private int attempted,completed;
    private long cumulative,peak;
    private Recovered_Npc14d8Vector vector=null!;
    /// <summary>Historical constructor header only; installed map state is exposed separately.</summary>
    public Recovered_FreshTreeHeader HeaderAt248 { get { EnsureLive(); return trees[0]; } }
    public Recovered_FreshTreeHeader HeaderAt278 { get { EnsureLive(); return trees[1]; } }
    public Recovered_FreshTreeHeader HeaderAt2a8 { get { EnsureLive(); return trees[2]; } }
    public Recovered_FreshTreeHeader HeaderAt2e0 { get { EnsureLive(); return trees[3]; } }
    public Recovered_Npc14d8Vector VectorAt310 { get { EnsureLive(); return vector; } }
    public int SourceCapacityAt240 { get { EnsureLive(); return BackingEntryCount; } }
    public int SourceCountAt244 { get { EnsureLive(); return newCommittedIndexCount; } }
    public bool SourceInitializerBoolForSuccessfulLocalPath => true;
    public bool NativeAllocatorOrHooksExecuted => false;
    public bool WholeNpcReady => false;
    private Recovered_NpcChild14d8() { }
    private static readonly int[][] TreeStoreSites=[
        [0x4f99a3,0x4f99ae,0x4f99ba,0x4f99c6,0x4f99d2,0x4fcc84,0x4fcc8f,0x4fcca3,0x4fccb3],
        [0x69be7d,0x69be88,0x69be94,0x69bea0,0x69beac,0x69bfb2,0x69bfbd,0x69bfd1,0x69bfe1],
        [0x6bcdcf,0x6bcdda,0x6bcde6,0x6bcdf2,0x6bcdfe,0x6bd846,0x6bd851,0x6bd865,0x6bd875],
        [0x4fb745,0x4fb750,0x4fb75c,0x4fb768,0x4fb774,0x4fddb4,0x4fddbf,0x4fddd3,0x4fdde3]
    ];
    private static readonly int[] TreeOffsets=[0x248,0x278,0x2a8,0x2e0];
    private static readonly int[] TreeEntries=[0x4f3ebe,0x69ba7c,0x6bb7b2,0x4f5000];
    private static readonly int[] TreeCallSites=[0x6b2a86,0x6b2a98,0x6b2aaa,0x6b2abc];
    private void Call(int site,int target,int offset)=>calls.Add(new(site,target,offset));
    private void Scalar(int site,int offset,int width,int value)
    {
        writes.Add(new(site,"child",offset,width,Recovered_Npc14d8Knowledge.ScalarByte,value));
        for(int i=0;i<width;i++)
        {
            // Large root memsets only write zero. No shift-count wrap creates invented bytes.
            byte b=value==0 ? (byte)0 : i<4 ? unchecked((byte)((uint)value>>(i*8))) : (byte)0;
            observations[offset+i]=new(offset+i,Recovered_Npc14d8Knowledge.ScalarByte,b,null);
        }
    }
    private void Reference(int site,int offset,Recovered_Npc14d8Knowledge kind,int referenceOffset)
    {
        writes.Add(new(site,"child",offset,8,kind,referenceOffset));
        for(int i=0;i<8;i++)observations[offset+i]=new(offset+i,kind,null,referenceOffset);
    }
    private void ConstructTree(int i)
    {
        int o=TreeOffsets[i];int[] site=TreeStoreSites[i];Call(TreeCallSites[i],TreeEntries[i],o);
        // Representation reuse after independently matching all nine writes. Source history
        // retains the original variant entry; this is not an assertion it called 4f3ebe.
        trees[i]=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
        Scalar(site[0],o+8,4,0);Scalar(site[1],o+16,8,0);Scalar(site[2],o+24,8,0);
        Scalar(site[3],o+32,8,0);Scalar(site[4],o+40,8,0);Scalar(site[5],o+8,4,0);
        Scalar(site[6],o+16,8,0);Reference(site[7],o+24,Recovered_Npc14d8Knowledge.ThisRelativeReference,o+8);
        Reference(site[8],o+32,Recovered_Npc14d8Knowledge.ThisRelativeReference,o+8);
    }
    private void FreshClear(int i,int site,int entry,int[] stores)
    {
        int o=TreeOffsets[i];var h=trees[i];Call(site,entry,o);
        if(h.RootAt10 is not null || h.CountAt28!=0 || !ReferenceEquals(h.HeaderAt08,h.LeftAt18) || !ReferenceEquals(h.HeaderAt08,h.RightAt20))
            throw new InvalidOperationException("NEW guard: private fresh header facts changed.");
        Reference(stores[0],o+24,Recovered_Npc14d8Knowledge.ThisRelativeReference,o+8);
        Scalar(stores[1],o+16,8,0);Reference(stores[2],o+32,Recovered_Npc14d8Knowledge.ThisRelativeReference,o+8);
        Scalar(stores[3],o+40,8,0);
    }
    private Recovered_Npc14d8AllocationFailure Construct(Recovered_Npc14d8AllocationPolicy policy)
    {
        Call(0x6b2a74,0x4a27ac,0x238);Scalar(0x4a27b8,0x238,8,0);
        Scalar(0x4a27c3,0x240,4,0);Scalar(0x4a27ce,0x244,4,0);
        for(int i=0;i<4;i++)ConstructTree(i);
        Call(0x6b2ace,0x6bb84a,0x310);vector=new();
        Scalar(0x6bcf0c,0x310,8,0);Scalar(0x6bcf17,0x318,8,0);Scalar(0x6bcf23,0x320,8,0);
        Call(0x6b2ae8,0x44b268,0x34);Scalar(0x6b2ae8,0x34,512,0);
        Call(0x6b2b02,0x44b268,0x14);Scalar(0x6b2b02,0x14,32,0);
        Call(0x6b2b1c,0x44b268,4);Scalar(0x6b2b1c,4,16,0);
        Call(0x6b2b33,0xf60fc2,0x238);
        // The actual source fresh capacity is zero, hence unequal to 64; f60f78 observes
        // the constructor's null pointer and skips free. NEW backend does not call native malloc.
        attempted++;
        if(policy.MaximumLogicalRequests<1)return Recovered_Npc14d8AllocationFailure.RequestBudget;
        if(policy.MaximumLogicalBytes<BackingLogicalBytes)return Recovered_Npc14d8AllocationFailure.LogicalByteBudget;
        if(policy.FailFirstRequest)return Recovered_Npc14d8AllocationFailure.InjectedFailure;
        backing=new byte[BackingLogicalBytes];completed++;cumulative=BackingLogicalBytes;peak=BackingLogicalBytes;
        Reference(0xf61012,0x238,Recovered_Npc14d8Knowledge.OwnedBackingReference,0);
        Scalar(0xf61028,0x240,4,64);
        for(int i=0;i<64;i++)
        {
            BinaryPrimitives.WriteInt32LittleEndian(backing.AsSpan(i*8,4),i);
            writes.Add(new(0xf6104c,"backing",i*8,4,Recovered_Npc14d8Knowledge.ScalarByte,i));
            BinaryPrimitives.WriteInt32LittleEndian(backing.AsSpan(i*8+4,4),i);
            writes.Add(new(0xf61066,"backing",i*8+4,4,Recovered_Npc14d8Knowledge.ScalarByte,i));
        }
        // Source root ignores the initializer bool. These calls follow it in either native
        // return branch. This NEW factory publishes only the successful managed-storage path.
        FreshClear(0,0x6b2b45,0x4f3a26,[0x4f5ccc,0x4f5cdb,0x4f5cfd,0x4f5d04]);
        FreshClear(1,0x6b2b57,0x69bb14,[0x69bd0c,0x69bd1b,0x69bd3d,0x69bd44]);
        FreshClear(2,0x6b2b69,0x6bb8d2,[0x6bbf84,0x6bbf93,0x6bbfb5,0x6bbfbc]);
        Scalar(0x6b2b72,0x2d8,4,0);
        return Recovered_Npc14d8AllocationFailure.None;
    }
    /// <summary>NEW fail-before-publication policy. Native null malloc returns false but the
    /// original root still runs its three clears/final store; this failure policy differs.</summary>
    public static Recovered_Npc14d8ConstructionResult Recovered_ConstructAt6b2a58(Recovered_Npc14d8AllocationPolicy? policy=null)
    {
        policy ??= new();
        if(policy.MaximumLogicalBytes<0 || policy.MaximumLogicalRequests<0)throw new ArgumentOutOfRangeException(nameof(policy));
        Recovered_NpcChild14d8? state=null;
        try
        {
            state=new();var failure=state.Construct(policy);
            if(failure==Recovered_Npc14d8AllocationFailure.None)return new(state,failure,state.Accounting);
            state.AbortUnpublished();return new(null,failure,state.Accounting);
        }
        catch(OutOfMemoryException)
        {
            state?.AbortUnpublished();return new(null,Recovered_Npc14d8AllocationFailure.ManagedAllocationFailure,state?.Accounting ?? default);
        }
    }
    public Recovered_Npc14d8Accounting Accounting=>new(attempted,completed,cumulative,peak,backing is null?0:BackingLogicalBytes);
    private void EnsureLive() { if(disposed || backing is null)throw new ObjectDisposedException(nameof(Recovered_NpcChild14d8)); }
    public Recovered_Npc14d8IndexReference Recovered_GetIndexReference(int index)
    {
        EnsureLive();if(index<0 || index>=64)throw new ArgumentOutOfRangeException(nameof(index));return new(this,index);
    }
    public Recovered_Npc14d8IndexPair Recovered_ReadIndexEntry(Recovered_Npc14d8IndexReference reference)
    {
        ArgumentNullException.ThrowIfNull(reference);EnsureLive();
        if(!ReferenceEquals(reference.Owner,this))throw new ArgumentException("NEW guard: reference belongs to another child.",nameof(reference));
        int o=reference.LogicalByteOffset;
        return new(BinaryPrimitives.ReadInt32LittleEndian(backing!.AsSpan(o,4)),BinaryPrimitives.ReadInt32LittleEndian(backing.AsSpan(o+4,4)));
    }
    public byte[] Recovered_CopyBackingBytes() { EnsureLive();return (byte[])backing!.Clone(); }
    /// <summary>Immutable historical constructor observations; pointer bytes have typed facts,
    /// never synthesized addresses. Remain inspectable after explicitly NEW owner disposal.</summary>
    public Recovered_Npc14d8Byte[] Recovered_CopyConstructorByteObservations()=>(Recovered_Npc14d8Byte[])observations.Clone();
    public Recovered_Npc14d8Write[] Recovered_CopyConstructorWrites()=>writes.ToArray();
    public Recovered_Npc14d8Call[] Recovered_CopyConstructorCalls()=>calls.ToArray();
    public string[] Recovered_CopyNewDisposalEvents()=>disposalEvents.ToArray();
    private void AbortUnpublished() { if(backing is not null)Array.Clear(backing);backing=null;disposed=true; }
    /// <summary>NEW managed owned release only. Original outer destructor is not claimed.</summary>
    public void Dispose()
    {
        EnsureLive();NewReleaseOwnedSkillMap();Array.Clear(backing!);backing=null;disposed=true;
        disposalEvents.Add("NEW owned backing release: 512 logical bytes");
    }
}
