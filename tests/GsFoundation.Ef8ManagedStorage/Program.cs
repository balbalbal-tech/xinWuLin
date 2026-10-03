using System.Reflection;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;

static class Program
{
    static long assertions;
    static int scenarios;
    static void Check(bool value, string message = "assertion") { assertions++; if (!value) throw new Exception(message); }
    static void Throws<T>(Action f) where T : Exception { try { f(); } catch (T) { Check(true); return; } throw new Exception($"Expected {typeof(T).Name}"); }
    static Recovered_Ef8ManagedStorage Fresh() { var r = Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(); Check(r.HasHeldState && r.Failure == Recovered_Ef8Failure.None); return r.State!; }
    static void Run(string name, Action body) { body(); scenarios++; Console.WriteLine($"PASS {name}"); }
    static readonly (bool Allocate, int Ordinal, int Bytes, int Site)[] Normal = [
        (true,1,64,0x593c7e),(true,2,504,0x593c29),(true,3,64,0x593c7e),(true,4,504,0x593c29),
        (false,2,504,0x593bd5),(false,1,64,0x59362b),
        (true,5,64,0x593dae),(true,6,500,0x594126),(true,7,64,0x593dae),(true,8,500,0x594126),
        (false,6,500,0x593dd1),(false,5,64,0x5939cf)];
    static void Geometry(Recovered_Ef8ManagedStorage s, Recovered_Ef8EmptyHeader h, int width, int bytes, int mapOrdinal, int nodeOrdinal)
    {
        Check(h.ElementWidth == width && h.MapEntriesAt08 == 8);
        Check(h.SourceHeaderEntry == (width == 12 ? 0x593632 : 0x5939d6));
        Check(h.MapAt00.RequestOrdinal == mapOrdinal && h.MapAt00.LogicalByteCount == 64);
        Check(h.MapAt00.Storage!.Length == 64, "actual owned map backing");
        Check(!ReferenceEquals(h.StartAt10, h.FinishAt30));
        foreach (var it in new[] { h.StartAt10, h.FinishAt30 })
        {
            var node = it.CurrentAt00.Region;
            Check(node.RequestOrdinal == nodeOrdinal && node.LogicalByteCount == bytes && node.Storage!.Length == bytes);
            Check(it.CurrentAt00.Offset == 0 && it.FirstAt08.Offset == 0 && it.LastAt10.Offset == bytes);
            Check(ReferenceEquals(node, it.FirstAt08.Region) && ReferenceEquals(node, it.LastAt10.Region));
            Check(ReferenceEquals(it.MapPositionAt18.Region, h.MapAt00));
            Check(it.MapPositionAt18.SlotIndex == 3 && it.MapPositionAt18.ByteOffset == 24);
            long distance = (long)Recovered_BufferElementCount.Recovered_ComputeAt591bf9((ulong)width) * (-1) + bytes / width;
            Check(distance == 0, "source empty copy distance");
        }
        for (int i = 0; i < 8; ++i)
        {
            var slot = s.ReadMapSlot(h.MapAt00, i);
            Check(slot.IsKnown == (i == 3));
            Check(i == 3 ? ReferenceEquals(slot.Node, h.StartAt10.FirstAt08.Region) : slot.Node is null);
        }
        var payload = s.CopyNodeSourceObservations(h.StartAt10.FirstAt08.Region);
        Check(payload.Length == bytes);
        for (int i = 0; i < bytes; ++i) { Check(payload[i] is null); Check(s.ReadNodeSourceByte(h.StartAt10.FirstAt08.Region, i) is null); }
        payload[0] = 123;
        Check(s.ReadNodeSourceByte(h.StartAt10.FirstAt08.Region, 0) is null, "owned observation array");
    }
    static void VerifyFailure(Recovered_Ef8ConstructionResult result, int expectedOrdinal, Recovered_Ef8Failure reason)
    {
        Check(!result.HasHeldState && result.State is null && result.Failure == reason, "no partial publication");
        var audit = result.ConstructionAudit; var count = audit.Counters; var e = audit.CopyEvents();
        Check(count.AttemptedRequests == expectedOrdinal && count.SuccessfulAllocations == expectedOrdinal - 1);
        Check(count.ReleasedRegions == count.SuccessfulAllocations && count.LiveLogicalBytes == 0);
        Check(e.Count(x => x.Action == Recovered_Ef8LifetimeAction.NewRejectedRequest) == 1);
        Check(!e.Any(x => x.Action == Recovered_Ef8LifetimeAction.RootScalarZero));
        var live = new HashSet<Recovered_Ef8Region>(); int bytes = 0, cumulative = 0, peak = 0;
        int prefix = 0;
        foreach (var x in e)
        {
            if (x.Action == Recovered_Ef8LifetimeAction.Allocate)
            {
                Check(prefix < Normal.Length && Normal[prefix].Allocate && Normal[prefix].Ordinal == x.Region!.RequestOrdinal);
                Check(live.Add(x.Region!)); bytes += x.LogicalBytes; cumulative += x.LogicalBytes; peak = Math.Max(peak, bytes); prefix++;
            }
            else if (x.Action == Recovered_Ef8LifetimeAction.NormalTemporaryRelease)
            { Check(!Normal[prefix].Allocate && Normal[prefix].Ordinal == x.Region!.RequestOrdinal); Check(live.Remove(x.Region!)); bytes -= x.LogicalBytes; prefix++; }
            else if (x.Action == Recovered_Ef8LifetimeAction.NewFailureCleanup)
            {
                Check(x.SourceSite is null, "NEW rollback has no fake source site");
                Check(x.Region!.RequestOrdinal == live.Max(r => r.RequestOrdinal), "reverse acquisition rollback");
                Check(live.Remove(x.Region)); bytes -= x.LogicalBytes;
            }
        }
        Check(live.Count == 0 && bytes == 0 && peak == count.PeakLiveLogicalBytes && cumulative == count.CumulativeLogicalBytes);
        foreach (var region in e.Where(x => x.Region is not null).Select(x => x.Region!)) Check(region.Storage is null, "released backing references");
    }
    static (int Request, Recovered_Ef8Failure Failure) Oracle(Recovered_Ef8ManagedLimits limits)
    {
        int current = 0, total = 0;
        foreach (var x in Normal)
        {
            if (!x.Allocate) { current -= x.Bytes; continue; }
            if (x.Ordinal == limits.FailBeforeAllocationRequest) return (x.Ordinal, Recovered_Ef8Failure.NewInjectedFailure);
            if (x.Ordinal > limits.MaxAllocationRequests) return (x.Ordinal, Recovered_Ef8Failure.NewRequestBudget);
            if (total + x.Bytes > limits.MaxCumulativeLogicalBytes) return (x.Ordinal, Recovered_Ef8Failure.NewCumulativeBudget);
            if (current + x.Bytes > limits.MaxLiveLogicalBytes) return (x.Ordinal, Recovered_Ef8Failure.NewLiveBudget);
            current += x.Bytes; total += x.Bytes;
        }
        return (0, Recovered_Ef8Failure.None);
    }
    static void BudgetCheck(Recovered_Ef8ManagedLimits limits)
    {
        var expected = Oracle(limits); var result = Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(limits);
        if (expected.Request == 0) { Check(result.HasHeldState); result.State!.Dispose(); }
        else VerifyFailure(result, expected.Request, expected.Failure);
    }
    static int Main(string[] args)
    {
        Run("exact normal allocation/release/scalar order", () => {
            var s = Fresh(); var e = s.NormalConstructionAudit.CopyEvents(); Check(e.Length == 14);
            var all = new HashSet<Recovered_Ef8Region>();
            for (int i = 0; i < Normal.Length; ++i)
            {
                var want = Normal[i]; Check(e[i].Action == (want.Allocate ? Recovered_Ef8LifetimeAction.Allocate : Recovered_Ef8LifetimeAction.NormalTemporaryRelease));
                Check(e[i].Region!.RequestOrdinal == want.Ordinal && e[i].SourceSite == want.Site && e[i].LogicalBytes == want.Bytes);
                if (want.Allocate) Check(all.Add(e[i].Region!), "independent allocations");
                Check(e[i].Region is Recovered_Ef8MapRegion == (want.Bytes == 64));
            }
            Check(all.Count == 8);
            Check(s.NormalConstructionAudit.CopySourceMappedStorageEvents().SequenceEqual(e.Take(12)));
            Check(e[12].Action == Recovered_Ef8LifetimeAction.RootScalarZero && e[12].SourceSite == 0x58afee && e[12].ScalarOffset == 0xa8);
            Check(e[13].Action == Recovered_Ef8LifetimeAction.RootScalarZero && e[13].SourceSite == 0x58b000 && e[13].ScalarOffset == 0xb0);
            Check(s.NormalConstructionAudit.Counters == new Recovered_Ef8Counters(8, 8, 2264, 1696, 1132, 4));
            s.Dispose();
        });
        Run("two independent held maps/nodes and exact iterator relations", () => {
            var s = Fresh(); Geometry(s, s.HeldHeaderAtC0, 12, 504, 3, 4); Geometry(s, s.HeldHeaderAt110, 20, 500, 7, 8);
            Check(!ReferenceEquals(s.HeldHeaderAtC0.MapAt00, s.HeldHeaderAt110.MapAt00));
            Check(!ReferenceEquals(s.HeldHeaderAtC0.StartAt10.FirstAt08.Region, s.HeldHeaderAt110.StartAt10.FirstAt08.Region)); s.Dispose();
        });
        Run("176 unwritten scalar bytes, only late 16 zero bytes", () => {
            var s = Fresh(); var a = s.CopySourceScalarObservations(); Check(a.Length == 0xc0 && Recovered_Ef8ManagedStorage.RepresentedChildPrefix == 0x160);
            for (int i = 0; i < a.Length; ++i) Check(i is >= 0xa8 and < 0xb8 ? a[i] == 0 : a[i] is null);
            Check(a.Count(x => x is null) == 176); Array.Fill<byte?>(a, 17); Check(s.CopySourceScalarObservations()[0] is null && s.CopySourceScalarObservations()[0xa8] == 0); s.Dispose();
        });
        Run("normal audit immutable; later cleanup separately identified NEW", () => {
            var s = Fresh(); var original = s.NormalConstructionAudit.CopyEvents(); var mutate = s.NormalConstructionAudit.CopyEvents(); mutate[0] = default;
            Check(s.NormalConstructionAudit.CopyEvents().SequenceEqual(original)); Check(s.CopyNewOwnerDisposalEvents().Length == 0); s.Dispose();
            Check(s.NormalConstructionAudit.CopyEvents().SequenceEqual(original)); Check(s.NormalConstructionAudit.Counters.LiveLogicalBytes == 1132);
            Check(s.NormalConstructionAudit.CopySourceMappedStorageEvents().SequenceEqual(original.Take(12)));
            Check(s.ReadManagedCounters() == new Recovered_Ef8Counters(8,8,2264,1696,0,8));
            var d = s.CopyNewOwnerDisposalEvents(); Check(d.Select(x=>x.Region!.RequestOrdinal).SequenceEqual(new[]{8,7,4,3}));
            Check(d.All(x=>x.Action == Recovered_Ef8LifetimeAction.NewOwnerDisposal && x.SourceSite is null)); d[0] = default; Check(s.CopyNewOwnerDisposalEvents()[0].Region is not null);
        });
        Run("all eight deterministic failures roll back without publication", () => {
            for (int n = 1; n <= 8; n++) VerifyFailure(Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(FailBeforeAllocationRequest:n)), n, Recovered_Ef8Failure.NewInjectedFailure);
        });
        Run("exhaustive cumulative byte budget boundaries", () => { for (int n = 0; n <= 2264; n++) BudgetCheck(new(MaxCumulativeLogicalBytes:n)); });
        Run("exhaustive peak live byte budget boundaries", () => { for (int n = 0; n <= 1696; n++) BudgetCheck(new(MaxLiveLogicalBytes:n)); });
        Run("all request budget boundaries", () => { for (int n = 0; n <= 8; n++) BudgetCheck(new(MaxAllocationRequests:n)); });
        Run("seeded mixed budgets and injection oracle", () => {
            var rng = new Random(0x591bf9);
            for (int n = 0; n < 3000; n++) BudgetCheck(new(rng.Next(9),rng.Next(2265),rng.Next(1697),rng.Next(9)));
        });
        Run("negative/excessive budgets fail before construction", () => {
            foreach (var b in new[]{-1,int.MinValue,9,int.MaxValue}) { Throws<ArgumentOutOfRangeException>(()=>Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(MaxAllocationRequests:b))); Throws<ArgumentOutOfRangeException>(()=>Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(FailBeforeAllocationRequest:b))); }
            foreach (var b in new[]{-1,int.MinValue,2265,int.MaxValue}) Throws<ArgumentOutOfRangeException>(()=>Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(MaxCumulativeLogicalBytes:b)));
            foreach (var b in new[]{-1,int.MinValue,1697,int.MaxValue}) Throws<ArgumentOutOfRangeException>(()=>Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(new(MaxLiveLogicalBytes:b)));
        });
        Run("wrong-owner, released temporary, null and indexing guards", () => {
            var a = Fresh(); var b = Fresh(); var map = b.HeldHeaderAtC0.MapAt00; var node = b.HeldHeaderAtC0.StartAt10.FirstAt08.Region;
            Throws<ArgumentException>(()=>a.ReadMapSlot(map,3)); Throws<ArgumentException>(()=>a.ReadNodeSourceByte(node,0)); Throws<ArgumentException>(()=>a.CopyNodeSourceObservations(node));
            foreach (var e in a.NormalConstructionAudit.CopyEvents().Where(x=>x.Action==Recovered_Ef8LifetimeAction.NormalTemporaryRelease))
            { if(e.Region is Recovered_Ef8MapRegion m) Throws<ObjectDisposedException>(()=>a.ReadMapSlot(m,3)); else Throws<ObjectDisposedException>(()=>a.ReadNodeSourceByte((Recovered_Ef8NodeRegion)e.Region!,0)); }
            foreach (var i in new[]{-1,int.MinValue,8,int.MaxValue}) Throws<ArgumentOutOfRangeException>(()=>a.ReadMapSlot(a.HeldHeaderAtC0.MapAt00,i));
            foreach (var i in new[]{-1,int.MinValue,504,int.MaxValue}) Throws<ArgumentOutOfRangeException>(()=>a.ReadNodeSourceByte(a.HeldHeaderAtC0.StartAt10.FirstAt08.Region,i));
            Throws<ArgumentNullException>(()=>a.ReadMapSlot(null!,0)); Throws<ArgumentNullException>(()=>a.ReadNodeSourceByte(null!,0)); a.Dispose(); b.Dispose();
        });
        Run("arena wrong-owner/double-release guards retain other owner's backing", () => {
            var a = new Recovered_Ef8OwnedArena(new()); var b = new Recovered_Ef8OwnedArena(new());
            var node = a.Allocate(false,12,Recovered_Ef8AllocationRole.Temporary12); var before = a.Counters;
            Throws<ArgumentException>(()=>b.Release(node,Recovered_Ef8LifetimeAction.NewOwnerDisposal)); Check(a.Counters==before && node.Storage!.Length==504);
            a.Release(node,Recovered_Ef8LifetimeAction.NewOwnerDisposal); Throws<ObjectDisposedException>(()=>a.Release(node,Recovered_Ef8LifetimeAction.NewOwnerDisposal)); Check(a.Counters.ReleasedRegions==1 && a.Counters.LiveLogicalBytes==0);
        });
        Run("owner disposal rejects double and later storage use", () => {
            var s = Fresh(); var header = s.HeldHeaderAtC0; s.Dispose(); Check(s.IsManagedDisposed);
            Throws<ObjectDisposedException>(()=>s.Dispose()); Throws<ObjectDisposedException>(()=>s.ReadMapSlot(header.MapAt00,3));
            Throws<ObjectDisposedException>(()=>s.ReadNodeSourceByte(header.StartAt10.FirstAt08.Region,0)); Throws<ObjectDisposedException>(()=>s.CopySourceScalarObservations());
            Throws<ObjectDisposedException>(()=>s.CopyNodeSourceObservations(header.StartAt10.FirstAt08.Region)); Throws<ObjectDisposedException>(()=>{_ = s.HeldHeaderAtC0;});
            Check(s.NormalConstructionAudit.CopyEvents().Length==14);
        });
        Run("public API exposes no raw pointer, arbitrary copy, mutation callback or fresh token", () => {
            Check(typeof(Recovered_Ef8ManagedStorage).GetConstructors().Length==0);
            Check(typeof(Recovered_Ef8MapRegion).GetConstructors().Length==0 && typeof(Recovered_Ef8NodeRegion).GetConstructors().Length==0);
            Check(typeof(Recovered_Ef8MapPosition)!=typeof(Recovered_Ef8NodePosition));
            foreach(var t in new[]{typeof(Recovered_Ef8MapRegion),typeof(Recovered_Ef8NodeRegion),typeof(Recovered_Ef8EmptyHeader)})
                Check(!t.GetProperties().Any(p=>p.SetMethod?.IsPublic==true));
            foreach(var m in typeof(Recovered_Ef8ManagedStorage).GetMethods(BindingFlags.Public|BindingFlags.DeclaredOnly|BindingFlags.Instance|BindingFlags.Static))
                Check(!m.GetParameters().Any(p=>p.ParameterType==typeof(IntPtr)||p.ParameterType==typeof(UIntPtr)||typeof(Delegate).IsAssignableFrom(p.ParameterType)));
        });
        Run("parallel owners and serialized disposal prevent cross-owner lifetime races", () => {
            int completed=0; Parallel.For(0,64,_=> { var r=Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20(); var s=r.State!; var h=s.HeldHeaderAtC0; if(s.ReadMapSlot(h.MapAt00,3).Node != h.StartAt10.FirstAt08.Region) throw new Exception(); s.Dispose(); Interlocked.Increment(ref completed); }); Check(completed==64);
            var shared=Fresh(); int released=0,rejected=0;
            Parallel.For(0,32,_=>{try{shared.Dispose();Interlocked.Increment(ref released);}catch(ObjectDisposedException){Interlocked.Increment(ref rejected);}});
            Check(released==1&&rejected==31&&shared.ReadManagedCounters().LiveLogicalBytes==0);
        });
        Run("source-unknown payload remains unknown on repeat construction", () => {
            for(int n=0;n<100;n++){var s=Fresh(); foreach(var h in new[]{s.HeldHeaderAtC0,s.HeldHeaderAt110}) foreach(var b in s.CopyNodeSourceObservations(h.StartAt10.FirstAt08.Region)) Check(b is null); s.Dispose();}
        });
        if(args.Length==1) WriteObservations(args[0]);
        Console.WriteLine($"PASS {scenarios} scenarios / {assertions} assertions"); return 0;
    }
    static void WriteObservations(string path)
    {
        var s=Recovered_Ef8ManagedStorage.Recovered_ConstructEmptyAt58af20().State!;
        object Header(Recovered_Ef8EmptyHeader h)=>new {elementWidth=h.ElementWidth,headerEntry=h.SourceHeaderEntry,mapBytes=h.MapAt00.LogicalByteCount,nodeBytes=h.StartAt10.FirstAt08.Region.LogicalByteCount,
            mapOrdinal=h.MapAt00.RequestOrdinal,nodeOrdinal=h.StartAt10.FirstAt08.Region.RequestOrdinal,mapEntries=h.MapEntriesAt08,
            current=h.StartAt10.CurrentAt00.Offset,first=h.StartAt10.FirstAt08.Offset,last=h.StartAt10.LastAt10.Offset,mapPosition=h.StartAt10.MapPositionAt18.ByteOffset,
            knownMapSlots=Enumerable.Range(0,8).Where(i=>s.ReadMapSlot(h.MapAt00,i).IsKnown).ToArray(),knownPayloadBytes=s.CopyNodeSourceObservations(h.StartAt10.FirstAt08.Region).Count(x=>x.HasValue)};
        var value=new {schemaVersion=1,authority="NEW_MANAGED_MEMORY_ADAPTATION_OF_CONDITIONAL_LOCAL_EMPTY_CONSTRUCTOR",counters=s.NormalConstructionAudit.Counters,
            scalarUnknown=s.CopySourceScalarObservations().Count(x=>!x.HasValue),scalarKnownOffsets=s.CopySourceScalarObservations().Select((x,i)=>(x,i)).Where(p=>p.x.HasValue).Select(p=>p.i).ToArray(),
            headers=new[]{Header(s.HeldHeaderAtC0),Header(s.HeldHeaderAt110)},events=s.NormalConstructionAudit.CopyEvents().Select(x=>new{action=x.Action.ToString(),role=x.Role?.ToString(),ordinal=x.Region?.RequestOrdinal,bytes=x.LogicalBytes,site=x.SourceSite,scalar=x.ScalarOffset}).ToArray()};
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!); File.WriteAllText(path,JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true})+"\n"); s.Dispose();
    }
}
