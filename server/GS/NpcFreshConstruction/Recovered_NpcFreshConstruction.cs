using System.Runtime.CompilerServices;
[assembly: InternalsVisibleTo("GsFoundation.NpcFreshConstruction.Tests")]
[assembly: InternalsVisibleTo("GsFoundation.NpcCompactRuntime.Tests")]

namespace Jianxia2.Server.GS.Actors;

public sealed record Recovered_NpcConstructionLimits(int MaxAllocationRequests=9, int MaxCumulativeLogicalBytes=2776,
    int MaxLiveLogicalBytes=1696, int FailBeforeAllocationRequest=0);
public readonly record struct Recovered_NpcMemoryAccounting(int AttemptedRequests,int SuccessfulRequests,int CumulativeLogicalBytes,int PeakLogicalBytes,int LiveLogicalBytes);
public sealed record Recovered_NpcConstructionResult(Recovered_NpcFreshConstruction? State,string? NewFailure,Recovered_NpcMemoryAccounting Accounting);
public readonly record struct Recovered_NpcCurrentByte(int Offset,bool IsKnown,byte? Value,string? ReferenceTag,ulong? ReferenceOffset);
public readonly record struct Recovered_NpcInitializationObservation(int SourceSite,int Offset,int Width,string Kind,ulong Value);

/// <summary>NEW read-only current view; owner comes from the root's authoritative typed
/// current reference, never a stale constructor snapshot or synthesized native address.</summary>
public sealed class Recovered_NpcEf8CurrentView
{
    private readonly Recovered_NpcFreshConstruction root;
    internal Recovered_NpcEf8CurrentView(Recovered_NpcFreshConstruction root) { this.root=root; }
    public Recovered_NpcFreshConstruction OwnerAtB8 => root.ReadOwnerAt(0xfb0);
    public bool PointerAtA8IsNull => root.ReadNullAt(0xfa0);
    public bool PointerAtB0IsNull => root.ReadNullAt(0xfa8);
    public Recovered_NpcCurrentByte[] CopyCurrentScalarFacts() => root.CopyCurrentRange(0xef8,0xc0);
}
public sealed class Recovered_Npc1240CurrentView
{
    private readonly Recovered_NpcFreshConstruction root;
    internal Recovered_Npc1240CurrentView(Recovered_NpcFreshConstruction root) { this.root=root; }
    public Recovered_NpcFreshConstruction OwnerAtA8 => root.ReadOwnerAt(0x12e8);
    public Recovered_NpcCurrentByte[] CopyCurrentBoundedFacts() => root.CopyCurrentRange(0x1240,0xb0);
}

/// <summary>Complete proved fresh normal local construction, with explicitly NEW managed
/// storage and failure cleanup. No login, identity allocation, pool materialization, world
/// registration, reused/nonempty reset, original unwinder or native allocator is implemented.
/// All current scalar/reference reads use one owned knownness store. Older component
/// observations are exposed only as owned, explicitly historical snapshots.</summary>
public sealed partial class Recovered_NpcFreshConstruction : IDisposable
{
    public const int RepresentedExtent=0x1a30; // Bounded write/read prefix, not native sizeof.
    // Original audit storage remains the default, including its private regression seams.
    private readonly Recovered_NpcCurrentByte[] current;
    private readonly New_CompactNpcFacts? compactCurrent;
    private readonly Dictionary<int,New_CompactNpcFacts> compactHistory=[];
    private New_CompactNpcFacts? compactPreResetHistory;
    private Recovered_NpcCurrentByte ReadCurrent(int offset) => currentAuthority is not null && currentAuthority.TryRead(offset,out var value) ? value : compactCurrent is null?current[offset]:compactCurrent.Read(offset);
    private void WriteCurrent(int offset,Recovered_NpcCurrentByte value)
    { if(compactCurrent is null)current[offset]=value;else compactCurrent.Write(offset,value); }
    private Recovered_NpcCurrentByte[] CopyFacts(int offset,int length) => currentAuthority is null ? (compactCurrent is null?current.AsSpan(offset,length).ToArray():compactCurrent.Copy(offset,length)) : Enumerable.Range(offset,length).Select(ReadCurrent).ToArray();
    private readonly Dictionary<(string,ulong),object> addresses=[];
    private readonly Dictionary<int,object> currentReferences=[];
    private readonly Dictionary<int,Recovered_NpcCurrentByte[]> history=[];
    private readonly List<Recovered_NpcInitializationObservation> observations=[];
    private readonly List<string> cleanup=[];
    private Recovered_CoreCharacterConstruction character=null!;
    private Recovered_AttributeConstruction attribute=null!;
    private Recovered_FreshAttributeReset attributeAfterReset=null!;
    private Recovered_Ef8ManagedStorage? ef8;
    private Recovered_NpcChild1058 child1058=null!;
    private Recovered_FreshVectorHeader vector1228=null!;
    private Recovered_NpcChild1240 child1240=null!;
    private Recovered_NpcChild1388 child1388=null!;
    private Recovered_NpcQueue144cConstruction queue=null!;
    private Recovered_NpcChild14d8? child14d8;
    private Recovered_NpcChild1928 child1928=null!;
    private Recovered_NpcMemoryAccounting accounting;
    private bool completed,disposed;
    private Recovered_NpcCurrentByte[] preResetHistory=[];
    private Recovered_NpcFreshConstruction(bool compact)
    {
        current=compact?[]:Enumerable.Range(0,RepresentedExtent).Select(i=>new Recovered_NpcCurrentByte(i,false,null,null,null)).ToArray();
        if(compact)compactCurrent=new(RepresentedExtent);
        addresses.Add(("npc",0),this);
        CurrentEf8=new(this);CurrentChild1240=new(this);
    }
    public Recovered_NpcEf8CurrentView CurrentEf8 { get; }
    public Recovered_Npc1240CurrentView CurrentChild1240 { get; }
    public uint CurrentIdentityAt08=>ReadKnownDword(8);
    public int CurrentIndexAt0c=>unchecked((int)ReadKnownDword(12));
    public int CurrentKindAt15c=>unchecked((int)ReadKnownDword(0x15c));
    public uint CurrentFrameStampAt18e8=>ReadKnownDword(0x18e8);
    public string CurrentVirtualType { get { lock(NewSerialGate) { RequireLive();return ReadCurrent(0).ReferenceTag=="symbol:_ZTV4KNpc"?"KNpc":throw new InvalidOperationException("Unknown source virtual type."); } } }
    public Recovered_NpcMemoryAccounting ReadManagedAccounting()=>accounting;
    private static void Require(bool x,string reason) { if(!x)throw new InvalidOperationException("NEW private fresh invariant: "+reason); }
    private void RequireLive() { if(!completed||disposed)throw new ObjectDisposedException(nameof(Recovered_NpcFreshConstruction)); }
    private void Register(int offset,object value)=>addresses.Add(("npc",(ulong)offset),value);
    private void RegisterTree(int offset,Recovered_FreshTreeHeader tree)=>Register(offset+8,tree.HeaderAt08);
    private void RegisterAttribute()
    {
        foreach(var (o,t) in attribute.Trees)RegisterTree(0x1c0+o,t);
        foreach(var (o,l) in attribute.IntrusiveLists){Register(0x1c0+o,l.HeadAt00);Register(0x1c0+o+0x18,l.TailAt18);}
        Register(0x1c0+0x890,attribute.CircularHeaderAt890.Sentinel);
        Register(0x1c0+0xa70,attribute.EventChildAtA70.HeaderAt00.Sentinel);
    }
    private void RegisterEf8Header(Recovered_Ef8EmptyHeader h)
    {
        string n="ef8.held"+h.ElementWidth;
        addresses.Add((n+".map",0),h.MapAt00);addresses.Add((n+".map",24),h.StartAt10.MapPositionAt18);
        addresses.Add((n+".node",0),h.StartAt10.CurrentAt00);addresses.Add((n+".node",(ulong)h.StartAt10.LastAt10.Offset),h.StartAt10.LastAt10);
    }
    private void Store(Recovered_NpcPlanStep p)
    {
        Require(p.Offset>=0&&p.Width>0&&p.Offset<=RepresentedExtent-p.Width,"write outside bounded prefix");
        observations.Add(new(p.SourceSite,p.Offset,p.Width,p.Tag,p.Value));
        if(p.Tag is "scalar" or "fill")
        {
            Require(p.Tag=="fill"||p.Width<=8||p.Value==0,"unbounded scalar store");
            foreach(int k in currentReferences.Keys.Where(k=>k<p.Offset+p.Width&&k+8>p.Offset).ToArray())currentReferences.Remove(k);
            for(int i=0;i<p.Width;i++)WriteCurrent(p.Offset+i,new(p.Offset+i,true,p.Tag=="fill"?unchecked((byte)p.Value):i<8?unchecked((byte)(p.Value>>(8*i))):(byte)0,null,null));
        }
        else
        {
            Require(p.Width==8,"reference width");object value;
            if(p.Tag.StartsWith("symbol:",StringComparison.Ordinal))value=new SourceVirtualMetadata(p.Tag,p.Value);
            else value=addresses.TryGetValue((p.Tag,p.Value),out var found)?found:throw new InvalidOperationException($"Missing held reference {p.Tag}/{p.Value:x}.");
            currentReferences[p.Offset]=value;
            for(int i=0;i<8;i++)WriteCurrent(p.Offset+i,new(p.Offset+i,true,null,p.Tag,p.Value));
        }
    }
    private sealed record SourceVirtualMetadata(string Name,ulong TableAddend);
    private bool IsKnownNull(int offset)
    {for(int i=0;i<8;i++){var b=ReadCurrent(offset+i);if(!b.IsKnown||b.Value!=0)return false;}return true;}
    private void GuardTree(Recovered_FreshTreeHeader h)=>Require(h.RootAt10 is null&&h.CountAt28==0&&ReferenceEquals(h.HeaderAt08,h.LeftAt18)&&ReferenceEquals(h.HeaderAt08,h.RightAt20),"tree is no longer fresh-empty");
    private void GuardEf8Empty()
    {
        var h=ef8!.HeldHeaderAtC0;var start=h.StartAt10;var end=h.FinishAt30;
        Require(h.ElementWidth==12&&ReferenceEquals(start.MapPositionAt18.Region,end.MapPositionAt18.Region),"deque map identity");
        Require(ReferenceEquals(end.CurrentAt00.Region,end.FirstAt08.Region)&&ReferenceEquals(start.LastAt10.Region,start.CurrentAt00.Region),"deque node identity");
        var slot=ef8.ReadMapSlot(h.MapAt00,3);Require(slot.IsKnown&&ReferenceEquals(slot.Node,start.CurrentAt00.Region),"held live map slot");
        // Exact 64-bit source arithmetic, using typed region-relative offsets rather than native pointer numbers.
        ulong count=Recovered_BufferElementCount.Recovered_ComputeAt591bf9(12);
        static ulong Sar(ulong x,int n)=>unchecked((ulong)(unchecked((long)x)>>n));
        ulong maps=unchecked((ulong)(end.MapPositionAt18.ByteOffset-start.MapPositionAt18.ByteOffset));
        ulong a=unchecked((Sar(maps,3)-1)*count);
        ulong b=unchecked(Sar(unchecked((ulong)(end.CurrentAt00.Offset-end.FirstAt08.Offset)),2)*0xaaaaaaaaaaaaaaabUL);
        ulong c=unchecked(Sar(unchecked((ulong)(start.LastAt10.Offset-start.CurrentAt00.Offset)),2)*0xaaaaaaaaaaaaaaabUL);
        Require(unchecked(a+b+c)==0,"nonempty deque drain remains unsupported");
    }
    private void Perform(Recovered_NpcPlanStep p,Recovered_NpcConstructionLimits limit)
    {
        switch(p.Action)
        {
            case Recovered_NpcPlanAction.Store:Store(p);break;
            case Recovered_NpcPlanAction.CapturePreReset:
                if(compactCurrent is null)preResetHistory=(Recovered_NpcCurrentByte[])current.Clone();
                else compactPreResetHistory=compactCurrent.Snapshot(0,RepresentedExtent);break;
            case Recovered_NpcPlanAction.CaptureHistory:
                if(compactCurrent is null)history.Add(p.Offset,current.AsSpan(p.Offset,p.Width).ToArray());
                else compactHistory.Add(p.Offset,compactCurrent.Snapshot(p.Offset,p.Width));break;
            case Recovered_NpcPlanAction.ConstructCharacter:
                character=Recovered_CoreCharacterConstruction.Recovered_ConstructCharacterAt5ff9f8();RegisterTree(0x10,character.CoreChildAt10.TreeAt00);RegisterTree(0x40,character.CoreChildAt10.TreeAt30);break;
            case Recovered_NpcPlanAction.ConstructAttribute:attribute=Recovered_AttributeConstruction.Recovered_ConstructAt60633c();RegisterAttribute();break;
            case Recovered_NpcPlanAction.ConstructEf8:
                var e=Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(Math.Min(8,limit.MaxAllocationRequests),Math.Min(2264,limit.MaxCumulativeLogicalBytes),Math.Min(1696,limit.MaxLiveLogicalBytes),limit.FailBeforeAllocationRequest<=8?limit.FailBeforeAllocationRequest:0));
                var ec=e.ConstructionAudit.Counters;accounting=new(ec.AttemptedRequests,ec.SuccessfulAllocations,ec.CumulativeLogicalBytes,ec.PeakLiveLogicalBytes,ec.LiveLogicalBytes);
                if(e.State is null)throw new NewAllocationFailure("EF8: "+e.Failure);
                ef8=e.State;RegisterEf8Header(ef8.HeldHeaderAtC0);RegisterEf8Header(ef8.HeldHeaderAt110);break;
            case Recovered_NpcPlanAction.Construct1058:child1058=Recovered_NpcChild1058.Recovered_ConstructAt5f0830();break;
            case Recovered_NpcPlanAction.Construct1228:vector1228=Recovered_FreshVectorHeader.Recovered_ConstructAt4f501a();break;
            case Recovered_NpcPlanAction.Construct1240:child1240=Recovered_NpcChild1240.Recovered_ConstructAt5e0904();RegisterTree(0x1240+0x18,child1240.TreeAt18);RegisterTree(0x1240+0x48,child1240.TreeAt48);break;
            case Recovered_NpcPlanAction.Construct1388:child1388=Recovered_NpcChild1388.Recovered_ConstructAt5d7bbe();break;
            case Recovered_NpcPlanAction.ConstructQueue:queue=Recovered_NpcQueue144cConstruction.Recovered_ConstructAt5da9e8();break;
            case Recovered_NpcPlanAction.Construct14d8:
                int byteBudget=Math.Min(limit.MaxCumulativeLogicalBytes-accounting.CumulativeLogicalBytes,limit.MaxLiveLogicalBytes-accounting.LiveLogicalBytes);
                var i=Recovered_NpcChild14d8.Recovered_ConstructAt6b2a58(new(Math.Max(0,byteBudget),Math.Max(0,limit.MaxAllocationRequests-accounting.AttemptedRequests),limit.FailBeforeAllocationRequest==9));
                var ic=i.Accounting;accounting=new(accounting.AttemptedRequests+ic.RequestsAttempted,accounting.SuccessfulRequests+ic.AllocationsCompleted,accounting.CumulativeLogicalBytes+(int)ic.CumulativeLogicalBytes,Math.Max(accounting.PeakLogicalBytes,accounting.LiveLogicalBytes+(int)ic.PeakLogicalBytes),accounting.LiveLogicalBytes+(int)ic.LiveLogicalBytes);
                if(i.State is null)throw new NewAllocationFailure("14d8: "+i.Failure);
                child14d8=i.State;RegisterTree(0x14d8+0x248,child14d8.HeaderAt248);RegisterTree(0x14d8+0x278,child14d8.HeaderAt278);RegisterTree(0x14d8+0x2a8,child14d8.HeaderAt2a8);RegisterTree(0x14d8+0x2e0,child14d8.HeaderAt2e0);addresses.Add(("index14d8",0),child14d8.Recovered_GetIndexReference(0));break;
            case Recovered_NpcPlanAction.Construct1928:child1928=Recovered_NpcChild1928.Recovered_ConstructAtCc1df8();RegisterTree(0x1928+0x10,child1928.HeaderAt10);RegisterTree(0x1928+0x40,child1928.HeaderAt40);RegisterTree(0x1928+0x70,child1928.HeaderAt70);break;
            case Recovered_NpcPlanAction.ResetSameAttribute:
                attributeAfterReset=Recovered_FreshAttributeReset.Recovered_ResetUnpublishedSameInstanceAt606ee2(attribute);
                Require(attributeAfterReset.Recovered_HoldsSameConstruction(attribute),"attribute instance replaced");break;
            case Recovered_NpcPlanAction.ClearQueue:queue.OwnedRawQueue.Recovered_ClearCursors();break;
            case Recovered_NpcPlanAction.GuardEf8Null:Require(IsKnownNull(0xfa0),"non-null EF8 virtual cleanup remains unsupported");break;
            case Recovered_NpcPlanAction.Guard14d8Fresh:
                foreach(var h in new[]{child14d8!.HeaderAt248,child14d8.HeaderAt278,child14d8.HeaderAt2a8,child14d8.HeaderAt2e0})GuardTree(h);
                Require(child14d8.VectorAt310.PointerAt00 is null&&child14d8.VectorAt310.PointerAt08 is null&&child14d8.VectorAt310.PointerAt10 is null,"nonempty vector");break;
            case Recovered_NpcPlanAction.Guard1228Fresh:Require(vector1228.PointerAt00 is null&&vector1228.PointerAt08 is null&&vector1228.PointerAt10 is null,"nonempty 1228 vector");break;
            case Recovered_NpcPlanAction.Reset1058:child1058.Recovered_ResetAt5f086c();break;
            case Recovered_NpcPlanAction.GuardEf8Empty:GuardEf8Empty();break;
            case Recovered_NpcPlanAction.GuardRootNull:Require(IsKnownNull(0x1a28),"non-null root destructor remains unsupported");break;
            default:throw new InvalidOperationException("Unsupported recovered initialization step.");
        }
    }
    private sealed class NewAllocationFailure(string message):Exception(message);
    public static Recovered_NpcConstructionResult Recovered_ConstructFreshAt5a8f9c(Recovered_NpcConstructionLimits? limit=null)=>Construct(limit,false);
    /// <summary>Explicit NEW compact owned representation. Runs the identical source plan and
    /// holds identical actual children, typed references, independent history and backing resources.
    /// Diagnostic copies are materialized on request; compact storage is not native layout.</summary>
    public static Recovered_NpcConstructionResult New_ConstructCompactFreshAt5a8f9c(Recovered_NpcConstructionLimits? limit=null)=>Construct(limit,true);
    private static Recovered_NpcConstructionResult Construct(Recovered_NpcConstructionLimits? limit,bool compact)
    {
        limit??=new();if(limit.MaxAllocationRequests is <0 or >9||limit.MaxCumulativeLogicalBytes is <0 or >2776||limit.MaxLiveLogicalBytes is <0 or >1696||limit.FailBeforeAllocationRequest is <0 or >9)throw new ArgumentOutOfRangeException(nameof(limit));
        Recovered_NpcFreshConstruction? root=null;
        try
        {
            root=new(compact);foreach(var step in Recovered_NpcInitializationPlan.Steps)root.Perform(step,limit);
            Require(root.currentReferences.TryGetValue(0xfb0,out var ef8Owner)&&ReferenceEquals(ef8Owner,root),"post-reset EF8 owner not bound");
            Require(root.currentReferences.TryGetValue(0x12e8,out var owner1240)&&ReferenceEquals(owner1240,root),"post-reset 1240 owner not bound");
            root.completed=true;return new(root,null,root.accounting);
        }
        catch(Exception ex) when(ex is NewAllocationFailure or OutOfMemoryException or InvalidOperationException)
        {
            root?.NewReleaseOwnedResources();return new(null,ex is OutOfMemoryException?"NEW managed allocation unavailable":ex.Message,root?.accounting??default);
        }
    }
    private void NewReleaseOwnedResources()
    {
        if(child14d8 is not null){child14d8.Dispose();
            foreach(var e in child14d8.Recovered_CopyNewDisposalEvents().Where(e=>e=="NEW owned skill map release before index backing"))cleanup.Add(e);
            child14d8=null;cleanup.Add("NEW release 14d8 backing");}
        if(ef8 is not null){ef8.Dispose();ef8=null;cleanup.Add("NEW release held EF8 owned regions");}
        accounting=accounting with{LiveLogicalBytes=0};disposed=true;
    }
    public void Dispose(){ lock(NewSerialGate) { NewRequireUnclaimed();RequireLive();NewReleaseOwnedResources(); } }
    public string[] CopyNewOwnerReleaseEvents()=>cleanup.ToArray();
    internal Recovered_NpcFreshConstruction ReadOwnerAt(int offset)
    { lock(NewSerialGate) { RequireLive();return currentReferences.TryGetValue(offset,out var value)&&value is Recovered_NpcFreshConstruction owner?owner:throw new InvalidOperationException("Current typed owner is not known."); } }
    internal bool ReadNullAt(int offset){ lock(NewSerialGate) { RequireLive();return IsKnownNull(offset); } }
    public Recovered_NpcCurrentByte[] CopyCurrentRange(int offset,int length)
    { lock(NewSerialGate) { RequireLive();if(offset<0||length<0||offset>RepresentedExtent-length)throw new ArgumentOutOfRangeException(nameof(offset));return CopyFacts(offset,length); } }
    public uint ReadKnownDword(int offset)
    { lock(NewSerialGate) { 
        RequireLive();if(offset<0||offset>RepresentedExtent-4)throw new ArgumentOutOfRangeException(nameof(offset));uint value=0;
        for(int i=0;i<4;i++){var b=ReadCurrent(offset+i);if(!b.IsKnown||b.Value is null)throw new InvalidOperationException("Source byte is unknown or a typed reference.");value|=(uint)b.Value.Value<<(8*i);}return value;
     } }
    public Recovered_NpcCurrentByte[] CopyConstructorHistory(int sourceChildOffset)
    {if(!completed)throw new InvalidOperationException("No completed constructor history.");if(compactCurrent is not null)return compactHistory.TryGetValue(sourceChildOffset,out var c)?c.CopyAll():throw new ArgumentOutOfRangeException(nameof(sourceChildOffset));return history.TryGetValue(sourceChildOffset,out var h)?(Recovered_NpcCurrentByte[])h.Clone():throw new ArgumentOutOfRangeException(nameof(sourceChildOffset));}
    public Recovered_NpcCurrentByte[] CopyPreResetConstructorHistory()
    {if(!completed)throw new InvalidOperationException("No completed constructor history.");return compactPreResetHistory?.CopyAll()??(Recovered_NpcCurrentByte[])preResetHistory.Clone();}
    public Recovered_NpcInitializationObservation[] CopyInitializationFacts()=>observations.ToArray();
    public byte[] CopyCurrentIndexBacking(){lock(NewSerialGate){RequireLive();return child14d8!.Recovered_CopyBackingBytes();}}
    internal (Recovered_AttributeConstruction Before,Recovered_FreshAttributeReset After) ActualAttributeForTests=>(attribute,attributeAfterReset);
    internal object ResolveHeldAddressForTests(string tag,ulong offset)=>addresses[(tag,offset)];
    internal bool SameAttributeForTests=>attributeAfterReset.Recovered_HoldsSameConstruction(attribute);
    internal Recovered_Ef8ManagedStorage ActualEf8ForTests=>ef8!;
    internal Recovered_NpcChild1240 Actual1240ForTests=>child1240;
    internal Recovered_NpcQueue144cConstruction ActualQueueForTests=>queue;
}
