using Jianxia2.Server.GS.Actors;
using System.Text.Json;

static class Program
{
    static long assertions;
    static void Eq<T>(T expected, T actual, string note = "") { assertions++; if (!EqualityComparer<T>.Default.Equals(expected, actual)) throw new Exception($"{note}: expected {expected}, got {actual}"); }
    static void Seq<T>(IEnumerable<T> a, IEnumerable<T> b) { assertions++; if (!a.SequenceEqual(b)) throw new Exception("sequence mismatch"); }
    static void Throws<T>(Action f) where T : Exception { assertions++; try { f(); } catch (T) { return; } throw new Exception("exception missing"); }
    static Recovered_LocalActorIndexHandle Reserve(Recovered_SegmentedActorIndexPool p, int index)
    { var r = p.Recovered_ReserveLocalIndex(); Eq(Recovered_ActorIndexAllocationStatus.ReservedLocalIndex,r.Status); Eq(index,r.Handle.RawIndex); return r.Handle; }
    static void Main()
    {
        var cases = new (string, Action)[] {
            ("ELF evidence and strict integration boundary", Evidence),
            ("proved dimension domain and NEW invalid input rejection", Dimensions),
            ("every block reserves local zero and fixed full capacity", Capacity),
            ("missing construction does not consume index or identity", Missing),
            ("existing later block preferred before missing earlier block", Preference),
            ("exact native dense removal and LIFO reuse", Reuse),
            ("raw pointer possibility is independent of membership", Storage),
            ("owned caller and output facts", Ownership),
            ("NEW stale, cross-pool and exhaustion guards", Generations),
            ("32-bit identity wrap and low11-bit skip", Identity),
            ("delayed equality stops at unrestored cleanup", Delayed),
            ("100,000 operations against independent block/list/stack model", RandomModel)
        };
        foreach (var (name, test) in cases) { test(); Console.WriteLine("PASS " + name); }
        Console.WriteLine($"PASS {cases.Length}/{cases.Length} scenarios, {assertions} assertions");
    }
    static void Evidence()
    {
        // Walk upward rather than assuming the configuration/net8.0 depth chosen by an SDK.
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName,"docs/gs-foundation/actor-pool/evidence/actor-pool-contract.json"))) d = d.Parent;
        if (d == null) throw new Exception("evidence root missing");
        using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(d.FullName,"docs/gs-foundation/actor-pool/evidence/actor-pool-contract.json")));
        var r = doc.RootElement; Eq(1794,r.GetProperty("pool").GetProperty("playerUsableIndices").GetInt32());
        Eq(false,r.GetProperty("identity").GetProperty("skipsZero").GetBoolean());
        Eq(true,r.GetProperty("identity").GetProperty("playerCopiesAssociatedNpcIdentity").GetBoolean());
        Eq(false,r.GetProperty("boundaries").GetProperty("entityConstructionOrCleanupImplemented").GetBoolean());
    }
    static void Dimensions()
    {
        foreach (var (n,b) in new[]{(0,0),(8,0),(8,1),(8,-1),(-8,4),(2,4),(7,3),(1_000_002,2),(int.MaxValue,2)})
            Throws<ArgumentOutOfRangeException>(()=>new Recovered_SegmentedActorIndexPool(n,b,Array.Empty<bool>()));
        Throws<ArgumentException>(()=>new Recovered_SegmentedActorIndexPool(8,4,new[]{true}));
        var p=new Recovered_SegmentedActorIndexPool(2,2,new[]{true}); Reserve(p,1);
        Eq(Recovered_ActorIndexAllocationStatus.Full,p.Recovered_ReserveLocalIndex().Status);
        Throws<ArgumentOutOfRangeException>(()=>p.Recovered_RecordObservedMaterializedBlock(-1));
        Throws<ArgumentOutOfRangeException>(()=>p.Recovered_RecordObservedMaterializedBlock(1));
    }
    static void Capacity()
    {
        var p=new Recovered_SegmentedActorIndexPool(1800,300,Enumerable.Repeat(true,6).ToArray());
        Eq(1794,p.UsableIndexCapacity);
        var handles = new Dictionary<int,Recovered_LocalActorIndexHandle>();
        for(int i=1;i<1800;i++) if(i%300!=0) handles[i] = Reserve(p,i);
        var before=p.Recovered_CopyActiveRawIndices();
        for(int k=0;k<3;k++) { Eq(Recovered_ActorIndexAllocationStatus.Full,p.Recovered_ReserveLocalIndex().Status); Eq(1794,p.Count); }
        Seq(before,p.Recovered_CopyActiveRawIndices());
        for(int i=0;i<1800;i+=300) { Eq(false,p.Recovered_IsLocalIndexReserved(i)); Eq(Recovered_RawActorStorageState.ReservedBlockZero,p.Recovered_InspectRawStorageIndex(i)); Eq(false,p.Recovered_ReleaseLocalIndex(handles[1] with { RawIndex=i })); }
        foreach(int i in new[]{299,301,1799}) Eq(true,p.Recovered_ReleaseLocalIndex(handles[i]));
        Eq(1791,p.Count); Reserve(p,299); Reserve(p,301); Reserve(p,1799);
        Eq(1794,p.Count); foreach(int i in new[]{299,301,1799}) Eq(false,p.Recovered_ReleaseLocalIndex(handles[i]));
    }
    static void Missing()
    {
        var p=new Recovered_SegmentedActorIndexPool(12,4,new[]{false,false,false});
        uint identity=42; // Inert synthetic separate caller counter. Allocator never receives it.
        for(int i=0;i<4;i++) { var r=p.Recovered_ReserveLocalIndex(); Eq(Recovered_ActorIndexAllocationStatus.NeedsUnrestoredBlockConstruction,r.Status); Eq(0,r.BlockIndex); Eq(default,r.Handle); Eq(0,p.Count); Eq(42u,identity); }
        Seq(new[]{false,false,false},p.Recovered_CopyObservedMaterializedBlocks());
        Eq(true,p.Recovered_RecordObservedMaterializedBlock(0)); Eq(0,p.Count);
        Eq(false,p.Recovered_RecordObservedMaterializedBlock(0));
        Eq(1ul,Reserve(p,1).NewGeneration); Reserve(p,2);Reserve(p,3);
        var blocked=p.Recovered_ReserveLocalIndex(); Eq(1,blocked.BlockIndex);Eq(3,p.Count);
        Eq(true,p.Recovered_RecordObservedMaterializedBlock(1));Eq(4ul,Reserve(p,5).NewGeneration);
    }
    static void Preference()
    {
        var p=new Recovered_SegmentedActorIndexPool(12,4,new[]{false,false,true});
        Reserve(p,9);Reserve(p,10);var eleven=Reserve(p,11);
        var r=p.Recovered_ReserveLocalIndex();Eq(0,r.BlockIndex);Eq(Recovered_ActorIndexAllocationStatus.NeedsUnrestoredBlockConstruction,r.Status);
        Eq(true,p.Recovered_ReleaseLocalIndex(eleven)); Reserve(p,11);
        Eq(true,p.Recovered_RecordObservedMaterializedBlock(0));Reserve(p,1);
        Seq(new[]{1,9,10,11},p.Recovered_CopyActiveRawIndices());
    }
    static void Reuse()
    {
        var p=new Recovered_SegmentedActorIndexPool(10,5,new[]{true,true});
        var a=Reserve(p,1);var b=Reserve(p,2);Reserve(p,3);Reserve(p,4);
        Eq(true,p.Recovered_ReleaseLocalIndex(b));Seq(new[]{1,4,3},p.Recovered_CopyActiveRawIndices());
        Eq(true,p.Recovered_ReleaseLocalIndex(a));Seq(new[]{3,4},p.Recovered_CopyActiveRawIndices());
        Eq(false,p.Recovered_ReleaseLocalIndex(a));
        Reserve(p,1);Reserve(p,2);Reserve(p,6);Seq(new[]{3,4,1,2,6},p.Recovered_CopyActiveRawIndices());
    }
    static void Storage()
    {
        var p=new Recovered_SegmentedActorIndexPool(8,4,new[]{true,false});
        foreach(int i in new[]{int.MinValue,-1,8,int.MaxValue}) Eq(Recovered_RawActorStorageState.OutOfRange,p.Recovered_InspectRawStorageIndex(i));
        Eq(Recovered_RawActorStorageState.ConstructedInactiveSlot,p.Recovered_InspectRawStorageIndex(1));
        Eq(Recovered_RawActorStorageState.UnmaterializedBlock,p.Recovered_InspectRawStorageIndex(5));
        var h=Reserve(p,1);Eq(Recovered_RawActorStorageState.ConstructedLocallyReservedSlot,p.Recovered_InspectRawStorageIndex(1));
        Eq(true,p.Recovered_ReleaseLocalIndex(h));Eq(Recovered_RawActorStorageState.ConstructedInactiveSlot,p.Recovered_InspectRawStorageIndex(1));
        Eq(false,p.Recovered_IsCurrentLocalHandle(h));
    }
    static void Ownership()
    {
        var facts=new[]{true,false};var p=new Recovered_SegmentedActorIndexPool(8,4,facts);facts[0]=false;facts[1]=true;
        Reserve(p,1);var output=p.Recovered_CopyObservedMaterializedBlocks();output[1]=true;
        Seq(new[]{true,false},p.Recovered_CopyObservedMaterializedBlocks());
        var active=p.Recovered_CopyActiveRawIndices();active[0]=700;Seq(new[]{1},p.Recovered_CopyActiveRawIndices());
    }
    static void Generations()
    {
        var p=new Recovered_SegmentedActorIndexPool(2,2,new[]{true});var q=new Recovered_SegmentedActorIndexPool(2,2,new[]{true});
        var old=Reserve(p,1);var foreign=Reserve(q,1);
        Eq(false,p.Recovered_ReleaseLocalIndex(foreign));Eq(false,p.Recovered_ReleaseLocalIndex(default));
        Eq(true,p.Recovered_ReleaseLocalIndex(old));var next=Reserve(p,1);Eq(old.NewGeneration+1,next.NewGeneration);
        Eq(false,p.Recovered_ReleaseLocalIndex(old));Eq(true,p.Recovered_IsCurrentLocalHandle(next));
        Eq(false,p.Recovered_ReleaseLocalIndex(next with { RawIndex=int.MaxValue }));
        var exhausted=new Recovered_SegmentedActorIndexPool(4,4,new[]{true},ulong.MaxValue-1);
        var last=Reserve(exhausted,1);Eq(ulong.MaxValue,last.NewGeneration);
        Eq(Recovered_ActorIndexAllocationStatus.NewGenerationExhausted,exhausted.Recovered_ReserveLocalIndex().Status);Eq(1,exhausted.Count);
        Eq(true,exhausted.Recovered_ReleaseLocalIndex(last));Eq(Recovered_ActorIndexAllocationStatus.NewGenerationExhausted,exhausted.Recovered_ReserveLocalIndex().Status);Eq(0,exhausted.Count);
    }
    static void Identity()
    {
        Eq(1u,Recovered_ActorIdentity.Recovered_AdvanceRawCounter(0));
        Eq(0x800u,Recovered_ActorIdentity.Recovered_AdvanceRawCounter(0x7fe));
        Eq(0x800u,Recovered_ActorIdentity.Recovered_AdvanceRawCounter(0x7ff));
        Eq(0u,Recovered_ActorIdentity.Recovered_AdvanceRawCounter(0xfffffffe));
        Eq(0u,Recovered_ActorIdentity.Recovered_AdvanceRawCounter(uint.MaxValue));
        var rng=new Random(7341);
        for(int i=0;i<200000;i++)
        {
            uint old=i<65536?(uint)i:(uint)rng.NextInt64(0,1L<<32);
            ulong next=((ulong)old+1)%0x1_0000_0000ul;
            if(next%2048==2047)next=(next+1)%0x1_0000_0000ul;
            uint actual=Recovered_ActorIdentity.Recovered_AdvanceRawCounter(old);Eq((uint)next,actual);Eq(false,actual%2048==2047);
        }
    }
    static void Delayed()
    {
        Eq(Recovered_DelayedIdentityDecision.MissingObjectNewGuard,Recovered_ActorIdentity.Recovered_CompareDelayedNpcIdentity(null,0));
        Eq(Recovered_DelayedIdentityDecision.IdentityMismatch,Recovered_ActorIdentity.Recovered_CompareDelayedNpcIdentity(7,6));
        foreach(uint x in new[]{0u,1u,0x80000000u,uint.MaxValue}) Eq(Recovered_DelayedIdentityDecision.WouldReachUnrestoredCleanup,Recovered_ActorIdentity.Recovered_CompareDelayedNpcIdentity(x,x));
        // Source equality is true for zero and across repeated identities. It is not a live-object/authentication test.
    }
    static void RandomModel()
    {
        const int stride=13, blocks=5;var materialized=new[]{true,false,true,false,false};
        var p=new Recovered_SegmentedActorIndexPool(stride*blocks,stride,materialized);
        var used=Enumerable.Range(0,blocks).Select(_=>new List<int>()).ToArray();
        var free=Enumerable.Range(0,blocks).Select(_=>new Stack<int>(Enumerable.Range(1,stride-1).Reverse())).ToArray();
        var handles=new Dictionary<int,Recovered_LocalActorIndexHandle>();var old=new List<Recovered_LocalActorIndexHandle>();
        var rng=new Random(190120);ulong generation=0;
        for(int step=0;step<100000;step++)
        {
            int operation=rng.Next(10);
            if(operation<5)
            {
                int b=Enumerable.Range(0,blocks).FirstOrDefault(i=>materialized[i]&&free[i].Count>0,-1);
                var actual=p.Recovered_ReserveLocalIndex();
                if(b>=0)
                {
                    int local=free[b].Pop(),raw=b*stride+local;used[b].Add(local);generation++;
                    Eq(Recovered_ActorIndexAllocationStatus.ReservedLocalIndex,actual.Status);Eq(raw,actual.Handle.RawIndex);Eq(generation,actual.Handle.NewGeneration);handles[raw]=actual.Handle;
                }
                else
                {
                    int missing=Array.IndexOf(materialized,false);
                    Eq(missing>=0?Recovered_ActorIndexAllocationStatus.NeedsUnrestoredBlockConstruction:Recovered_ActorIndexAllocationStatus.Full,actual.Status);Eq(missing,actual.BlockIndex);
                }
            }
            else if(operation<8 && handles.Count>0)
            {
                int raw=handles.Keys.ElementAt(rng.Next(handles.Count));var h=handles[raw];
                Eq(true,p.Recovered_ReleaseLocalIndex(h));old.Add(h);handles.Remove(raw);
                int b=raw/stride,local=raw%stride,pos=used[b].IndexOf(local);used[b][pos]=used[b][^1];used[b].RemoveAt(used[b].Count-1);free[b].Push(local);
            }
            else if(operation==8)
            {
                int b=rng.Next(blocks);Eq(!materialized[b],p.Recovered_RecordObservedMaterializedBlock(b));materialized[b]=true;
            }
            else if(old.Count>0) Eq(false,p.Recovered_ReleaseLocalIndex(old[rng.Next(old.Count)]));
            Eq(handles.Count,p.Count);Seq(used.SelectMany((a,b)=>a.Select(i=>b*stride+i)),p.Recovered_CopyActiveRawIndices());
            int lookup=rng.Next(-1,stride*blocks+1);Eq(handles.ContainsKey(lookup),p.Recovered_IsLocalIndexReserved(lookup));
        }
    }
}
