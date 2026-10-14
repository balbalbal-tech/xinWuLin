using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.PlayerChild3a8.Tests")]
namespace Jianxia2.Server.GS.Actors;

public enum Recovered_Player3a8ByteKind { Unknown, Scalar, SelfReference }
public readonly record struct Recovered_Player3a8Byte(Recovered_Player3a8ByteKind Kind, byte? RawValue, int? ReferenceOffset);
public readonly record struct Recovered_Player3a8Write(int SourceSite, int Offset, int Width, Recovered_Player3a8ByteKind Kind, long Value);
public readonly record struct Recovered_Player3a8Call(int SourceSite, int TargetEntry, int ThisOffset);
public readonly record struct Recovered_Player3a8CleanupComponent(int Offset, int Entry, bool NewPartialFailureCleanup);

/// <summary>Complete 0x743c20 five-store effect. Field roles are not inferred.</summary>
public sealed class Recovered_Player3a8SmallChild
{
    private readonly Recovered_PlayerChild3a8 owner;
    private object? pointer;
    private int at08, at0c, at10, at14;
    internal Recovered_Player3a8SmallChild(Recovered_PlayerChild3a8 owner)
    { this.owner=owner; pointer=null; at0c=0; at10=0; at08=0; at14=0; }
    public object? PointerAt00 { get { owner.EnsureLive(); return pointer; } }
    public int DwordAt08 { get { owner.EnsureLive(); return at08; } }
    public int DwordAt0c { get { owner.EnsureLive(); return at0c; } }
    public int DwordAt10 { get { owner.EnsureLive(); return at10; } }
    public int DwordAt14 { get { owner.EnsureLive(); return at14; } }
    internal bool Fresh => pointer is null && at08==0 && at0c==0 && at10==0 && at14==0;
    internal void FreshCleanup() { if(!Fresh)throw new InvalidOperationException("Nonfresh 743d86 cleanup is unimplemented."); pointer=null; at0c=0; at10=0; at08=0; at14=0; }
}

/// <summary>0x776d26 writes only relative +0x10. The first 16 source bytes remain unknown.</summary>
public sealed class Recovered_Player3a8PartialRecord
{
    private readonly Recovered_PlayerChild3a8 owner;
    private readonly int valueAt10;
    internal Recovered_Player3a8PartialRecord(Recovered_PlayerChild3a8 owner) { this.owner=owner; valueAt10=-1; }
    public int DwordAt10 { get { owner.EnsureLive(); return valueAt10; } }
    public byte? ObserveRelativeByte(int offset)
    {
        owner.EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
        return offset>=16 && offset<20 ? unchecked((byte)((uint)valueAt10>>((offset-16)*8))) : null;
    }
}

/// <summary>0x4a27ac: null pointer then two zero DWORDs. Original source type unproved.</summary>
public sealed class Recovered_Player3a8TailChild
{
    private readonly Recovered_PlayerChild3a8 owner;
    private readonly object? pointer;
    private readonly int at08,at0c;
    internal Recovered_Player3a8TailChild(Recovered_PlayerChild3a8 owner) { this.owner=owner;pointer=null;at08=0;at0c=0; }
    public object? PointerAt00 { get { owner.EnsureLive();return pointer; } }
    public int DwordAt08 { get { owner.EnsureLive();return at08; } }
    public int DwordAt0c { get { owner.EnsureLive();return at0c; } }
    internal bool Fresh => pointer is null && at08==0 && at0c==0;
    internal void FreshCleanup() { if(!Fresh)throw new InvalidOperationException("Nonfresh f60f78 cleanup is unimplemented."); }
}

/// <summary>Fresh constructor 0x761718 and its proved fresh normal cleanup only.
/// Managed arrays/objects and failure unwinding are explicit NEW backing policy.
/// No owner initialization, item data, native allocator or whole Player is provided.</summary>
public sealed class Recovered_PlayerChild3a8 : IDisposable
{
    public const int SourceEntry=0x761718, SourcePlayerOffset=0x3a8, RepresentedExtent=0x4d4c;
    public const int SmallChildCount=25, PartialRecordCount=950;
    private readonly Recovered_Player3a8SmallChild?[] small=new Recovered_Player3a8SmallChild?[SmallChildCount];
    private readonly Recovered_Player3a8PartialRecord?[] records=new Recovered_Player3a8PartialRecord?[PartialRecordCount];
    private readonly List<Recovered_Player3a8Call> constructionCalls=new(982), cleanupCalls=new(59);
    private readonly List<Recovered_Player3a8Write> constructionWrites=new(1092), cleanupWrites=new(125);
    private readonly List<Recovered_Player3a8CleanupComponent> cleanupComponents=new(27);
    private Recovered_FreshTreeHeader? tree;
    private Recovered_Player3a8TailChild? tail;
    private int smallCompleted, recordsCompleted;
    private int at14, at4c, at4cf0, at4d44, at4d48;
    private bool disposed;
    private static readonly (int Site,int Target)[] TreeConstructionCalls=[(0x4f3ed1,0x4f620e),(0x4f6221,0x4f9984),(0x4f999a,0x4fcc5e),(0x4fcc71,0x4fe85e),(0x4f99e1,0x4fcc78)];
    private static readonly (int Site,int Offset,int Width)[] SmallCleanupWrites=[(0x743dbd,0,8),(0x743dc8,12,4),(0x743dd3,16,4),(0x743dde,8,4),(0x743de9,20,4)];
    private static readonly (int Site,int Target)[] TreeCleanupCalls=[(0x76192b,0x4f33a6),(0x4f33b9,0x4f3ef2),(0x4f3f08,0x4f62ac),(0x4f3f1a,0x4f6242),(0x4f3f47,0x4f3ed8),(0x4f3eeb,0x4f6228),(0x4f623b,0x4f9a10)];
    // Initialize bounded metadata tables before the factory can publish any child effects.
    static Recovered_PlayerChild3a8() { }
    private Recovered_PlayerChild3a8() { }
    public bool IsDisposed => disposed;
    public Recovered_FreshTreeHeader TreeAt18 { get { EnsureLive();return tree!; } }
    public Recovered_Player3a8TailChild TailAt4ce0 { get { EnsureLive();return tail!; } }
    public int DwordAt14 { get { EnsureLive();return at14; } }
    public int DwordAt4c { get { EnsureLive();return at4c; } }
    public int DwordAt4cf0 { get { EnsureLive();return at4cf0; } }
    public int DwordAt4d44 { get { EnsureLive();return at4d44; } }
    public int DwordAt4d48 { get { EnsureLive();return at4d48; } }
    public Recovered_Player3a8SmallChild GetSmallChild(int index) { EnsureLive();if(index<0||index>=SmallChildCount)throw new ArgumentOutOfRangeException(nameof(index));return small[index]!; }
    public Recovered_Player3a8PartialRecord GetPartialRecord(int index) { EnsureLive();if(index<0||index>=PartialRecordCount)throw new ArgumentOutOfRangeException(nameof(index));return records[index]!; }
    internal void EnsureLive() { if(disposed)throw new ObjectDisposedException(nameof(Recovered_PlayerChild3a8)); }
    public static Recovered_PlayerChild3a8 Recovered_ConstructAt761718() => Construct(null);
    private static Recovered_PlayerChild3a8 Construct(New_Player3a8TestFaults? faults)
    {
        var state=new Recovered_PlayerChild3a8();
        // All bounded trace storage is allocated before any managed child construction.
        faults?.ObserveCleanup(state.cleanupComponents);
        try { state.ConstructMembers(faults);return state; }
        catch { state.Cleanup(true);throw; }
    }
    private void C(int site,int target,int offset) => constructionCalls.Add(new(site,target,offset));
    private void W(int site,int off,int width,long value,Recovered_Player3a8ByteKind kind=Recovered_Player3a8ByteKind.Scalar) => constructionWrites.Add(new(site,off,width,kind,value));
    private void ConstructMembers(New_Player3a8TestFaults? faults)
    {
        faults?.Checkpoint(New_Player3a8FailureStage.BeforeTree,0);
        C(0x761736,0x4f3ebe,0x18);
        tree=Recovered_FreshTreeHeader.Recovered_ConstructAt4f3ebe();
        foreach(var pair in TreeConstructionCalls) C(pair.Site,pair.Target,0x18);
        W(0x4f99a3,0x20,4,0);W(0x4f99ae,0x28,8,0);W(0x4f99ba,0x30,8,0);W(0x4f99c6,0x38,8,0);W(0x4f99d2,0x40,8,0);
        W(0x4fcc84,0x20,4,0);W(0x4fcc8f,0x28,8,0);W(0x4fcca3,0x30,8,0x20,Recovered_Player3a8ByteKind.SelfReference);W(0x4fccb3,0x38,8,0x20,Recovered_Player3a8ByteKind.SelfReference);
        for(int i=0;i<SmallChildCount;i++)
        {
            faults?.Checkpoint(New_Player3a8FailureStage.BeforeSmallChild,i);
            int off=0x50+i*24;C(0x761751,0x743c20,off);
            small[i]=new Recovered_Player3a8SmallChild(this);smallCompleted++;
            W(0x743c2c,off,8,0);W(0x743c37,off+12,4,0);W(0x743c42,off+16,4,0);W(0x743c4d,off+8,4,0);W(0x743c58,off+20,4,0);
        }
        for(int i=0;i<PartialRecordCount;i++)
        {
            faults?.Checkpoint(New_Player3a8FailureStage.BeforePartialRecord,i);
            int off=0x2a8+i*20;C(0x7617e5,0x776d26,off);
            records[i]=new Recovered_Player3a8PartialRecord(this);recordsCompleted++;
            W(0x776d32,off+16,4,uint.MaxValue);
        }
        faults?.Checkpoint(New_Player3a8FailureStage.BeforeTail,0);
        C(0x76180a,0x4a27ac,0x4ce0);tail=new Recovered_Player3a8TailChild(this);
        W(0x4a27b8,0x4ce0,8,0);W(0x4a27c3,0x4ce8,4,0);W(0x4a27ce,0x4cec,4,0);
        faults?.Checkpoint(New_Player3a8FailureStage.BeforeRootWrites,0);
        at14=0;W(0x761813,0x14,4,at14);
        at4cf0=0;W(0x76181e,0x4cf0,4,at4cf0);
        at4d48=0;W(0x76182c,0x4d48,4,at4d48);
        at4d44=0;W(0x76183a,0x4d44,4,at4d44);
        at4c=0;W(0x761848,0x4c,4,at4c);
    }
    private static Recovered_Player3a8Byte Scalar(long value,int byteIndex) => new(Recovered_Player3a8ByteKind.Scalar,unchecked((byte)((ulong)value>>(byteIndex*8))),null);
    public Recovered_Player3a8Byte ObserveRelativeByte(int offset)
    {
        EnsureLive();if(offset<0)throw new ArgumentOutOfRangeException(nameof(offset));
        if(offset>=0x14 && offset<0x18)return Scalar(at14,offset-0x14);
        if(offset>=0x4c && offset<0x50)return Scalar(at4c,offset-0x4c);
        if(offset>=0x4cf0 && offset<0x4cf4)return Scalar(at4cf0,offset-0x4cf0);
        if(offset>=0x4d44 && offset<0x4d48)return Scalar(at4d44,offset-0x4d44);
        if(offset>=0x4d48 && offset<0x4d4c)return Scalar(at4d48,offset-0x4d48);
        if(offset>=0x18 && offset<0x48)
        {
            int o=offset-0x18;var t=tree!;
            if(o>=8 && o<12)return Scalar(t.DwordAt08,o-8);
            if(o>=16 && o<24 && t.RootAt10 is null)return Scalar(0,0);
            if(o>=24 && o<32 && ReferenceEquals(t.LeftAt18,t.HeaderAt08))return new(Recovered_Player3a8ByteKind.SelfReference,null,0x20);
            if(o>=32 && o<40 && ReferenceEquals(t.RightAt20,t.HeaderAt08))return new(Recovered_Player3a8ByteKind.SelfReference,null,0x20);
            if(o>=40 && o<48)return Scalar((long)t.CountAt28,o-40);
            return default;
        }
        if(offset>=0x50 && offset<0x2a8)
        {
            int i=(offset-0x50)/24,o=(offset-0x50)%24;var s=small[i]!;
            if(o<8)return s.PointerAt00 is null ? Scalar(0,0) : default;
            int value=o<12?s.DwordAt08:o<16?s.DwordAt0c:o<20?s.DwordAt10:s.DwordAt14;return Scalar(value,o%4);
        }
        if(offset>=0x2a8 && offset<0x4ce0)
        {
            int i=(offset-0x2a8)/20,o=(offset-0x2a8)%20;byte? b=records[i]!.ObserveRelativeByte(o);
            return b.HasValue?new(Recovered_Player3a8ByteKind.Scalar,b,null):default;
        }
        if(offset>=0x4ce0 && offset<0x4cf0)
        {
            int o=offset-0x4ce0;var t=tail!;
            if(o<8)return t.PointerAt00 is null ? Scalar(0,0) : default;
            return Scalar(o<12?t.DwordAt08:t.DwordAt0c,o%4);
        }
        return default;
    }
    public Recovered_Player3a8Byte ObservePlayerRelativeByte(int playerOffset)
    {
        EnsureLive();if(playerOffset<0)throw new ArgumentOutOfRangeException(nameof(playerOffset));
        return playerOffset>=SourcePlayerOffset ? ObserveRelativeByte(playerOffset-SourcePlayerOffset) : default;
    }
    public Recovered_Player3a8Byte[] CopyByteObservations() { EnsureLive();var result=new Recovered_Player3a8Byte[RepresentedExtent];for(int i=0;i<result.Length;i++)result[i]=ObserveRelativeByte(i);return result; }
    public Recovered_Player3a8Call[] CopyConstructionCalls() => constructionCalls.ToArray();
    public Recovered_Player3a8Write[] CopyConstructionWrites() => constructionWrites.ToArray();
    public Recovered_Player3a8Call[] CopyFreshCleanupCalls() => cleanupCalls.ToArray();
    public Recovered_Player3a8Write[] CopyFreshCleanupWrites() => cleanupWrites.ToArray();
    public Recovered_Player3a8CleanupComponent[] CopyCleanupComponents() => cleanupComponents.ToArray();
    public void Dispose() { if(!disposed)Cleanup(false); }
    private void D(bool partial,int site,int target,int offset) { if(!partial)cleanupCalls.Add(new(site,target,offset)); }
    private void Cleanup(bool partial)
    {
        if(disposed)return;
        // Validate the proved fresh branch before changing any lifetime/state.
        if(tail is not null && !tail.Fresh)throw new InvalidOperationException("Nonfresh tail cleanup unimplemented.");
        for(int i=0;i<smallCompleted;i++)if(!small[i]!.Fresh)throw new InvalidOperationException("Nonfresh small-child cleanup unimplemented.");
        if(tree is not null && (tree.RootAt10 is not null || tree.CountAt28!=0 || !ReferenceEquals(tree.LeftAt18,tree.HeaderAt08) || !ReferenceEquals(tree.RightAt20,tree.HeaderAt08)))throw new InvalidOperationException("Nonfresh tree cleanup unimplemented.");
        if(tail is not null)
        {
            cleanupComponents.Add(new(0x4ce0,0x4a27d8,partial));D(partial,0x76187a,0x4a27d8,0x4ce0);D(partial,0x4a27eb,0xf60f78,0x4ce0);tail.FreshCleanup();
        }
        // The 950 partial records have no reached source destructor calls.
        for(int i=smallCompleted-1;i>=0;i--)
        {
            int off=0x50+i*24;cleanupComponents.Add(new(off,0x743c62,partial));D(partial,0x7618f6,0x743c62,off);D(partial,0x743c75,0x743d86,off);small[i]!.FreshCleanup();
            foreach(var write in SmallCleanupWrites) cleanupWrites.Add(new(write.Site,off+write.Offset,write.Width,Recovered_Player3a8ByteKind.Scalar,0));
        }
        if(tree is not null)
        {
            cleanupComponents.Add(new(0x18,0x4f33a6,partial));
            foreach(var pair in TreeCleanupCalls)D(partial,pair.Site,pair.Target,0x18);
            // Proved fresh null root skips the nonempty loop; allocator leaf has no effects.
        }
        Array.Clear(records,0,recordsCompleted);Array.Clear(small,0,smallCompleted);tail=null;tree=null;disposed=true;
    }
    internal static Recovered_PlayerChild3a8 New_TestConstruct(New_Player3a8TestFaults faults) => Construct(faults);
}
internal enum New_Player3a8FailureStage { None, BeforeTree, BeforeSmallChild, BeforePartialRecord, BeforeTail, BeforeRootWrites }
internal sealed class New_Player3a8InjectedFailureException : Exception { }
internal sealed class New_Player3a8TestFaults
{
    internal New_Player3a8FailureStage Stage { get; init; }
    internal int Index { get; init; }
    private List<Recovered_Player3a8CleanupComponent>? cleanup;
    internal void ObserveCleanup(List<Recovered_Player3a8CleanupComponent> source) => cleanup=source;
    internal void Checkpoint(New_Player3a8FailureStage stage,int index) { if(Stage==stage && Index==index)throw new New_Player3a8InjectedFailureException(); }
    internal Recovered_Player3a8CleanupComponent[] CopyCleanup() => cleanup?.ToArray() ?? [];
}
