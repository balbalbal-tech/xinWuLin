using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;
using Jianxia2.Server.GS.HeartbeatMaintenance;
using Jianxia2.Server.GS.IdleContinuation;

// Independent executable tests: actual KCoreServerShell.Breathe -> dispatcher -> owned Apply.
// Explicit synthetic observations establish managed behavior, never actual native memory provenance.
static class Program
{
    static int checks,cases,failures;
    static Known<T> K<T>(T x)=>Known<T>.Of(x);
    static void Eq<T>(T e,T a,string label){checks++;if(!EqualityComparer<T>.Default.Equals(e,a))throw new Exception($"{label}: expected {e}, actual {a}");}
    static void True(bool v,string label)=>Eq(true,v,label);
    static void Seq<T>(IEnumerable<T> e,IEnumerable<T> a,string label)=>True(e.SequenceEqual(a),label);
    static void Case(string name,Action f){try{f();cases++;Console.WriteLine("PASS "+name);}catch(Exception e){failures++;Console.WriteLine("FAIL "+name+"\n"+e);}}
    static void Throws(Action f,string label){bool hit=false;try{f();}catch(InvalidOperationException){hit=true;}catch(ArgumentException){hit=true;}catch(OverflowException){hit=true;}True(hit,label);}
    static readonly Recovered_RawNpcCommand Head=new(2,100,64,2<<16,-17,71);
    static readonly Recovered_RawNpcCommand Tail=new(2,150,64,2<<16,-18,72);
    static WalkInitialState Initial(int action=0,int speed=2,int x=31,int target=100)=>new()
    {
        SourceId=K(42u),OwnerIndex=K(3),Flags138=K(0x200),Kind15C=K(1),Action140=K(action),
        Callback148=K(action==0?WalkDispatcher.IdleCallback:WalkDispatcher.WalkCallback),Callback150=K(0L),DispatchFlag158=K((byte)9),
        Flags1448=K(0),Field14CC=K((short)101),Counter18B0=K(13),Idle18C4=K(17),Counter18CC=K(23),FieldEFC=K(99),
        C=K(new Recovered_RawNpcCommand(2,target,64,0,-19,73)),D=K(new Recovered_RawNpcCommand(1,21,22,23,24,25)),S=K(new Recovered_RawNpcCommand(2,31,32,33,34,35)),
        Location=K(new SourceLocation(0,0,x/32,2,(x%32)*1024,0,7,(x/32)*32,64)),Context=K(new MovementContext(11,22,33,44)),Player=K(new PlayerRelation(3,99,88,255)),
        Attributes=new Dictionary<int,int>{{2,1},{0x99,speed},{0xa8,0},{0xb9,0},{0xc1,0},{0xc2,0},{0x177,0},{0x182,0}}
    };
    static WalkInitialState Attr(WalkInitialState s,int key,int? value){var a=new Dictionary<int,int>(s.Attributes);if(value.HasValue)a[key]=value.Value;else a.Remove(key);return s with{Attributes=a};}
    sealed class Clock:IFrameClock { public long ElapsedMilliseconds{get;set;} public long WallClockSeconds=>1000; }
    sealed class Frames
    {
        readonly Clock clock=new(); readonly KCoreServerShell core;
        public Frames(){core=new(clock,new KSubWorldSet(Array.Empty<WorldLoop>()));core.Init();}
        public AcceptedCoreFrame Next(){clock.ElapsedMilliseconds+=100;var r=core.Breathe();True(r.Advanced,"Actual existing Breathe accepted");return AcceptedCoreFrame.From(r,clock.ElapsedMilliseconds);}
        public CoreBreatheResult Poll()=>core.Breathe();
    }
    static CommandBoundaryEvidence Boundary(AcceptedCoreFrame f)=>new(f.Context.Frame,42,"NEW synthetic lower-boundary attestation; preceding native heartbeat is not reconstructed");
    sealed class WorldInput
    {
        public readonly uint?[] Static=Enumerable.Repeat<uint?>(0,512).ToArray();
        public readonly int?[] Trigger=Enumerable.Repeat<int?>(0,512).ToArray();
        public readonly byte?[] P1170=Enumerable.Repeat<byte?>(0,512).ToArray(),P1370=Enumerable.Repeat<byte?>(0,512).ToArray(),P1570=Enumerable.Repeat<byte?>(0,512).ToArray();
        public WorldInput(int cellX=0){P1170[32+cellX]=1;}
        public WalkWorldSnapshot Freeze(long revision=10)=>new("fixture-world",revision,0,0,1,0,0,Static,Trigger,P1170,P1370,P1570,"NEW explicitly populated synthetic world; every supplied zero is observed fixture data");
    }
    static WalkRootSeed RootSeed(long revision=20)=>new(){Identity="fixture-root",Basis="NEW synthetic pool and context provenance attestations",Revision=revision,RootPoolIndex0C=K(5),PoolCount=K(8),PoolSlotRootIdentity=K("fixture-root"),ContextOwnerRootIdentity=K("fixture-root"),OwnsCurrentOccupancy=K(true),TriggerCache110C=K(123)};
    // Test-only explicit observations before binding. No production arbitrary writer.
    static void Bits(Recovered_NpcFreshConstruction h,int offset,ulong value,int width=4)
    {
        var write=typeof(Recovered_NpcFreshConstruction).GetMethod("WriteCurrent",BindingFlags.NonPublic|BindingFlags.Instance)!;
        for(int n=0;n<width;n++)write.Invoke(h,new object[]{offset+n,new Recovered_NpcCurrentByte(offset+n,true,unchecked((byte)(value>>(8*n))),null,null)});
    }
    static void Unknown(Recovered_NpcFreshConstruction h,int offset,int width=4)
    {
        var write=typeof(Recovered_NpcFreshConstruction).GetMethod("WriteCurrent",BindingFlags.NonPublic|BindingFlags.Instance)!;
        for(int n=0;n<width;n++)write.Invoke(h,new object[]{offset+n,new Recovered_NpcCurrentByte(offset+n,false,null,null,null)});
    }
    sealed class Fixture
    {
        public readonly Recovered_NpcFreshConstruction Held;public readonly FiniteWalkAuthority Owner;public readonly Frames Frames=new();
        public Fixture(WalkInitialState? initial=null,Action<Recovered_NpcFreshConstruction>? seed=null,bool compact=true,WorldInput? world=null)
        {
            initial??=Ordinary();Held=(compact?Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c():Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c()).State!;
            Held.Recovered_StoreIdentityAt4d4878(42);Held.Recovered_SetupIndexAt5ae3ee(5);seed?.Invoke(Held);
            Owner=FiniteWalkAuthority.BindHeldRoot(Held,initial,new WalkWorldSeed((world??new WorldInput(initial.Location.Value.CellX)).Freeze()),RootSeed(),new HeldCurrentObservationImport("NEW synthetic known-current test observations; no live player admission claim"));
        }
        public FiniteHeartbeatObservations Observe(int rate=18)=>new(){RootLifetime=Held,ExpectedRevision=Owner.Snapshot().RootRevision,Provenance="NEW synthetic current same-owner observations, not native live admission",RootAddress=K(0x100000UL),GlobalR12EF08=K(rate)};
        public void Import(int template=73)=>Owner.ImportFiniteHeartbeatCurrentObservation(Held,template,Owner.Snapshot().RootRevision,"NEW explicit synthetic owner-link/template observation, not native initializer");
        public FiniteHeartbeatResult Run(int rate=18)=>Owner.ContinueHeldFiniteHeartbeatAndApply(Frames.Next(),Observe(rate));
    }
    static int X(WalkInitialState s)=>(s.Location.Value.BaseX*1024+s.Location.Value.OffsetX)>>10;
    static void EqualViews(Fixture f)
    {
        var s=f.Owner.Snapshot().Root;
        void D(int o,int n)=>Eq(unchecked((uint)n),f.Held.ReadKnownDword(o),$"same live root offset{o:x}");
        D(8,unchecked((int)s.SourceId.Value));D(0x138,s.Flags138.Value);D(0x13c,s.OwnerIndex.Value);D(0x140,s.Action140.Value);D(0x15c,s.Kind15C.Value);
        D(0x1448,s.Flags1448.Value);D(0x18b0,s.Counter18B0.Value);D(0x18c4,s.Idle18C4.Value);D(0x18cc,s.Counter18CC.Value);D(0xefc,s.FieldEFC.Value);
        D(0x74,s.Location.Value.Map);D(0x7c,s.Location.Value.Region);D(0x80,s.Location.Value.CellX);D(0x84,s.Location.Value.CellY);D(0x8c,s.Location.Value.OffsetX);D(0x90,s.Location.Value.OffsetY);
        D(0x128,s.Context.Value.Word10);D(0x12c,s.Context.Value.Word14);D(0x130,s.Context.Value.Word18);D(0x134,s.Context.Value.Word1C);
        foreach(var a in s.Attributes)D(0x1c0+4*a.Key,a.Value);
        foreach(var q in new[]{(0x12f0,s.C.Value),(0x1308,s.D.Value),(0x1320,s.S.Value)})
        {D(q.Item1,q.Item2.KindAt0x00);D(q.Item1+4,q.Item2.OperandAt0x04);D(q.Item1+8,q.Item2.OperandAt0x08);D(q.Item1+12,q.Item2.OperandAt0x0c);D(q.Item1+16,q.Item2.OperandAt0x10);D(q.Item1+20,q.Item2.OperandAt0x14);}
        ulong Q(int o){ulong v=0;var b=f.Held.CopyCurrentRange(o,8);for(int i=0;i<8;i++){True(b[i].IsKnown,"callback byte known");v|=(ulong)b[i].Value!.Value<<(8*i);}return v;}
        Eq(s.Callback148.Value,Q(0x148),"same callback root");Eq(unchecked((ulong)s.Callback150.Value),Q(0x150),"same adjusted-this word");
        var snap=f.Owner.Snapshot();Eq(unchecked((byte)snap.PendingCommands.Count),f.Held.CopyCurrentRange(0x14c4,1)[0].Value!.Value,"same FIFO count byte");Eq(unchecked((byte)snap.QueueHeadIndex),f.Held.CopyCurrentRange(0x14c5,1)[0].Value!.Value,"same FIFO head byte");
        for(int i=0;i<snap.PendingCommands.Count;i++){int offset=0x144c+24*((snap.QueueHeadIndex+i)%5);var c=snap.PendingCommands[i];D(offset,c.KindAt0x00);D(offset+4,c.OperandAt0x04);D(offset+8,c.OperandAt0x08);D(offset+12,c.OperandAt0x0c);D(offset+16,c.OperandAt0x10);D(offset+20,c.OperandAt0x14);}
        D(0x110c,snap.TriggerCache110C.Value);

    }
    // These literals are independently transcribed from exact static contracts, not candidate constants.
    static readonly int[] SourceZeroSlots={3,4,5,6,7,8,9,0xa,0xb,0xc,0xd,0x3d,0x40,0x41,0x62,0x63,0x64,0x65,0x89,0x8d,0x8e,0x8f,0xa8,0xbd,0xc6,0xc7,0xe8,0xed,0xf0,0xf1,0xf2,0x10a,0x10b,0x112,0x117,0x118,0x159,0x15b,0x162,0x188,0x189,0x18d,0x1da};
    static WalkInitialState Ordinary(bool player=false,int idle=0)
    {
        var s=Initial() with{Flags138=K(player?0x200:0),Idle18C4=K(idle),Field14CC=K((short)0)};
        var attrs=new Dictionary<int,int>(s.Attributes);foreach(int i in SourceZeroSlots)attrs[i]=0;
        attrs[1]=1000;attrs[2]=100;attrs[0xe]=1000;attrs[0xf]=200;attrs[0x10]=4;attrs[0x11]=0;attrs[0x5e]=5;attrs[0x5f]=7;attrs[0xc1]=0x4008;
        return s with{Attributes=attrs};
    }
    static FiniteHeartbeatPlayerObservations Player()
    {
        var identity=new object();return new(){PlayerLifetime=identity,PoolSlotPlayerLifetime=identity,Index13C=K(3),PoolCount=K(8),Field6008=K(0),Field6010=K(0),Flags8720C=K(0u),Flags8721C=K(2u),Active0C=K(-1)};
    }
    static void Completed(FiniteHeartbeatResult r)
    {Eq(FiniteHeartbeatDisposition.SourceReturned,r.Disposition,"finite result: "+r.Reason);True(r.FullHeartbeatCompleted,"honest full finite result");Eq(0x5aaec4u,r.BoundaryPc,"actual outer source return");True(r.Maintenance is not null,"maintenance really traversed");Eq(1,r.TailTrace.Count(t=>t.PC==0x60acee),"mandatory c1 store even unchanged");}
    static void Main()
    {
        Case("SOURCE all real accepted frames 1..10800, idle182 and maintenance cadences",LongRun);
        Case("SOURCE dispatch notification then one actual movement Apply then maintenance and outer c1",Movement);
        Case("SOURCE repeat suppresses entire body while sampler still observes",SameFrame);
        Case("NEW exact pre-call revision/lifetime and current header checks",Ownership);
        Case("SOURCE explicit R zero and wrapped divisor zero preserve earlier prefix/action",Rates);
        Case("SOURCE unsupported idle/maintenance/outer stages retain committed predecessors",Partial);
        Case("SOURCE legitimate player synchronization and six trigger values",Players);
        Case("SOURCE reachable slot11 logical saturation and same owner",Saturation);
        Case("SOURCE legacy API remains postcallback TailPending",Legacy);
        if(failures!=0)throw new Exception($"{failures} integration groups failed");
        Console.WriteLine($"PASS {cases} finite-heartbeat cases / {checks} assertions; synthetic current imports, finite profile only, not native admission/live host integration");
    }
    static void LongRun()
    {
        var f=new Fixture();f.Import();Eq(2u,f.Held.ReadKnownDword(0x18d4),"source constructor countdown starts2");
        for(int n=1;n<=10800;n++)
        {
            var r=f.Run();Completed(r);var a=r.Snapshot.Root.Attributes;
            Eq(n%182,r.Snapshot.Root.Idle18C4.Value,"actual idle callback counter at"+n);
            Eq(Math.Min(1000,100+(n/182)*5),a[2],"same HP at"+n);Eq(Math.Min(1000,200+(n/182)*7),a[15],"same MP at"+n);
            Eq(Math.Min(4,n/108),a[17],"108 regen then real cap at"+n);Eq(unchecked((uint)(2-n/180)),f.Held.ReadKnownDword(0x18d4),"native signed countdown at"+n);
            Eq((uint)n,f.Held.CurrentFrameStampAt18e8,"same held source stamp");Eq((uint)n,f.Held.ReadKnownDword(0xef8),"known null AI actual timer stamp");Eq(8,a[0xc1],"nonplayer clears only trigger bit");
            var m=r.Maintenance!;Eq(n%8==0,m.Trace.Any(t=>t.PC==0x5afb52),"eight effect traversal");
            Eq(n%9==0,m.Effects.Any(t=>t.PC==0x5b05c5),"nine mandatory zero-delta HP write");
            Eq(n%18==0,m.Trace.Any(t=>t.Operation=="read.attribute"&&t.Index==5),"18 drain-read cadence");
            Eq(n%36==0,m.Trace.Any(t=>t.Operation=="read.flags1448.mask8"),"36 flag-read cadence");
            Eq(n%54==0,m.Trace.Any(t=>t.Operation=="read.attribute"&&t.Index==0x159),"54 loss-read cadence");
            Eq(n%108==0,m.Effects.Any(t=>t.PC==0x5b400c),"108 third resource add");
            if(n%108==0&&n>432){var cap=m.Effects.Where(t=>t.Index==0x11).ToArray();True(Array.FindIndex(cap,t=>t.PC==0x5b400c)<Array.FindIndex(cap,t=>t.PC==0x5b4087),"real add precedes distinct max-cap invocation");}
            Eq(n%180==0,m.Effects.Any(t=>t.PC==0x5b151c),"180 countdown store");
            if(n%180==0){Eq((byte?)0,f.Held.CopyCurrentRange(0x18b4,2)[0].Value,"mandatory word reset");True(m.Trace.Any(t=>t.PC==0x5b15e3&&t.Operation=="signed.remainder"&&t.Value==n%10800),"actual600R remainder");}
            if(n%182==0){True(r.Idle?.Regenerated==true,"actual full idle continuation invoked");var trace=r.TailTrace.ToList();True(trace.FindLastIndex(t=>t.Operation=="idle.commit")<trace.FindIndex(t=>t.PC==0x60acee),"idle writes before tail");}
            if(n<=182||n%180==0||n==10800)EqualViews(f);
        }
    }
    static void Movement()
    {
        var f=new Fixture(Ordinary(true) with{Field14CC=K((short)101)});f.Import();f.Owner.Enqueue(Head);var r=f.Owner.ContinueHeldFiniteHeartbeatAndApply(f.Frames.Next(),f.Observe() with{Player=Player()});Completed(r);
        Eq(WalkApplyDisposition.Applied,r.Prefix!.Command!.ApplyResult!.Disposition,"actual Apply");Eq(33,X(r.Snapshot.Root),"same owned position moves31->33");Eq(0,r.Snapshot.PendingCommands.Count,"one command popped");
        var d=r.Prefix.Command.Preparation.DispatchVisit;Eq(1,d.Trace.Count(t=>t.Stage=="ActionInvocation"),"exactly one callback");Eq(31,X(d.Trace.Single(t=>t.Stage=="CommandNotificationRequested").Snapshot),"notification before action");
        Eq((byte?)0,r.Snapshot.World.CopyOverlay(0x1170)[32],"old occupancy removed");Eq((byte?)1,r.Snapshot.World.CopyOverlay(0x1170)[33],"new occupancy written");EqualViews(f);
        f.Owner.Enqueue(new(1,0,0,0,0,0));
        for(int n=2;n<=180;n++){var z=f.Owner.ContinueHeldFiniteHeartbeatAndApply(f.Frames.Next(),f.Observe() with{Player=Player()});Completed(z);Eq(0x1000000,z.Snapshot.Root.Flags1448.Value,"source movement bit retained through stop/maintenance");if(n==108)Eq(1,z.Snapshot.Root.Attributes[0x11],"movementbit108 regen");if(n==180)Eq(1u,f.Held.ReadKnownDword(0x18d4),"movementbit180 countdown");}
        foreach(int flags in new[]{1,8,0x4000,0x1000001}){var h=new Fixture(Ordinary() with{Flags1448=K(flags)});h.Import();Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,h.Run().Disposition,"unreviewed flags remain unsupported");}
    }
    static void SameFrame()
    {
        var f=new Fixture();f.Import();var frame=f.Frames.Next();var r=f.Owner.ContinueHeldFiniteHeartbeatAndApply(frame,f.Observe());Completed(r);var before=f.Owner.Snapshot();
        var same=f.Owner.ContinueHeldFiniteHeartbeatAndApply(frame,f.Observe());Eq(FiniteHeartbeatDisposition.SourceReturned,same.Disposition,"entry equality return");True(same.Maintenance is null&&same.Idle is null,"no body continuation");Eq(0,same.TailTrace.Count,"no c1 duplicate store");Eq(before.Root.Idle18C4,same.Snapshot.Root.Idle18C4,"no duplicate callback");Eq(before.RootRevision,same.Snapshot.RootRevision,"no mutation revision");
        var samples=new List<int>();var visits=new List<FiniteHeartbeatResult>();var subject=new StableSourceSubject(42,1,()=>new(0x200,0,0,0,0,new(X(f.Owner.Snapshot().Root),64,0,0,255)));
        var sampler=new StableCurrentRegionSampler(0,0,0,19,1,new[]{subject},new[]{new SourceReceiver(3,99,88,false)});
        for(int i=0;i<3;i++)sampler.Visit(frame,s=>samples.Add(s.Sample.NativeX),(_,_)=>visits.Add(f.Owner.ContinueHeldFiniteHeartbeatAndApply(frame,f.Observe())));
        Eq(3,visits.Count,"sampler visits not deduped");True(samples.Count>=2,"sampler outputs continue");True(visits.All(v=>v.Maintenance is null&&v.TailTrace.Count==0),"body alone suppressed");
    }
    static void Ownership()
    {
        var f=new Fixture();f.Import();var old=f.Observe();f.Import(74);var before=f.Owner.Snapshot();var r=f.Owner.ContinueHeldFiniteHeartbeatAndApply(f.Frames.Next(),old);Eq(FiniteHeartbeatDisposition.UnsupportedPrefixOrAction,r.Disposition,"stale pre-call revision rejected");Eq(0u,f.Held.CurrentFrameStampAt18e8,"stale evidence no stamp");Eq(before.RootRevision,r.Snapshot.RootRevision,"no stale mutation");
        var g=new Fixture();g.Import();var foreign=g.Observe() with{RootLifetime=f.Held};Eq(FiniteHeartbeatDisposition.UnsupportedPrefixOrAction,g.Owner.ContinueHeldFiniteHeartbeatAndApply(g.Frames.Next(),foreign).Disposition,"foreign lifetime rejected");
        foreach(int offset in new[]{0xa50,0xa78,0xa90,0xaa8,0xc60,0xc90,0xad8}){var h=new Fixture(seed:s=>Unknown(s,offset,8));h.Import();var q=h.Run();Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,q.Disposition,"unknown current header rejects at"+offset.ToString("x"));Eq(1,q.Snapshot.Root.Idle18C4.Value,"earlier callback committed");}
        var changed=new Fixture();changed.Import();Completed(changed.Run());Bits(changed.Held,0xc60,0,8);Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,changed.Run().Disposition,"current changed header is recaptured, old emptiness never reused");
        foreach(int slot in SourceZeroSlots){var h=new Fixture(Attr(Ordinary(),slot,null));h.Import();Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,h.Run().Disposition,"unknown zero attr rejected"+slot.ToString("x"));}
        var invalid=new Fixture();invalid.Import();invalid.Owner.InvalidateHeldRegistration();Eq(FiniteHeartbeatDisposition.UnsupportedPrefixOrAction,invalid.Run().Disposition,"invalidated owner blocked");
        var disposed=new Fixture();disposed.Import();disposed.Owner.DisposeHeldRoot();Eq(FiniteHeartbeatDisposition.UnsupportedPrefixOrAction,disposed.Run().Disposition,"disposed lifetime blocked");
        Throws(()=>f.Owner.ImportFiniteHeartbeatCurrentObservation(g.Held,0,f.Owner.Snapshot().RootRevision,"foreign"),"foreign owner import denied");
    }
    static void Rates()
    {
        foreach(int rate in new[]{0,1<<29})
        {
            var f=new Fixture();f.Import();for(int n=1;n<180;n++)Completed(f.Run());var r=f.Run(rate);Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,r.Disposition,"zero wrapped divisor explicit");Eq(180u,f.Held.CurrentFrameStampAt18e8,"earlier entry not rolled back");Eq(180,r.Snapshot.Root.Idle18C4.Value,"earlier action not rolled back");Eq(2u,f.Held.ReadKnownDword(0x18d4),"whole maintenance preflight no speculative writes");True(!r.FullHeartbeatCompleted,"unsupported never fake fullreturn");
        }
        var g=new Fixture();g.Import();for(int n=1;n<=600;n++){var r=g.Run(1);Completed(r);if(n==540)True(r.Maintenance!.Trace.Any(t=>t.Operation=="signed.remainder"&&t.Value==540),"changed R observed");if(n==600)Eq(0,r.Snapshot.Root.Idle18C4.Value-54,"600 actual accepted callbacks");}
    }
    static void Partial()
    {
        var idle=new Fixture(Attr(Ordinary(idle:181),0x188,1));idle.Import();var a=idle.Run();Eq(FiniteHeartbeatDisposition.UnsupportedIdle,a.Disposition,"unsupported idle writer gate");Eq(181,a.Snapshot.Root.Idle18C4.Value,"no fake idle reset");Eq(14,a.Snapshot.Root.Counter18B0.Value,"prefix retained");
        var maintenance=new Fixture(Attr(Ordinary(),0x40,1));maintenance.Import();var m=maintenance.Run();Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,m.Disposition,"maintenance boundary");Eq(1,m.Snapshot.Root.Idle18C4.Value,"callback before failed maintenance");
        var owner=new Fixture(seed:h=>Bits(h,0x14d0,73));var o=owner.Run();Eq(FiniteHeartbeatDisposition.UnsupportedOuterTail,o.Disposition,"fresh null owner not valid tail");True(o.Maintenance is not null,"real maintenance before tail failure");True(!o.FullHeartbeatCompleted,"tail failure no fullreturn");
        var tail=new Fixture(seed:h=>Bits(h,0x1920,1));tail.Import();var t=tail.Run();Eq(FiniteHeartbeatDisposition.UnsupportedOuterTail,t.Disposition,"1920 unresolved after c1");Eq(0x4008,t.Snapshot.Root.Attributes[0xc1],"NEW whole-tail preflight keeps c1 unchanged");Eq(0,t.TailTrace.Count(x=>x.PC==0x60acee),"no speculative c1 store");Eq(1,t.Snapshot.Root.Idle18C4.Value,"earlier action survives later preflight");
    }
    static void Players()
    {
        var f=new Fixture(Ordinary(true));f.Import();var p=Player();for(int n=1;n<=182;n++){var r=f.Owner.ContinueHeldFiniteHeartbeatAndApply(f.Frames.Next(),f.Observe() with{Player=p});Completed(r);if(n==180){True(r.Maintenance!.Trace.Any(t=>t.PC==0x5188ba),"real player6008 read");True(r.Maintenance.Trace.Any(t=>t.PC==0x5d6df6),"real player6010 read even6008zero");}}
        foreach(uint cell in new uint[]{0xa18ead86,0x6cd626ff,0x6ead2f84,0x6864d509,0x6a33da9e,0x678ac023,0x12345678})
        {var world=new WorldInput();world.Trigger[2]=unchecked((int)cell);var h=new Fixture(Ordinary(true),world:world);h.Import();var z=h.Owner.ContinueHeldFiniteHeartbeatAndApply(h.Frames.Next(),h.Observe() with{Player=Player()});Completed(z);Eq(cell==0x12345678?8:0x4008,z.Snapshot.Root.Attributes[0xc1],"exact trigger id");True(z.TailTrace.Any(t=>t.PC==0x6cf6ca&&t.Offset==0x978),"actual X-major address");}
        var bad=new Fixture(Ordinary(true));bad.Import();var q=bad.Owner.ContinueHeldFiniteHeartbeatAndApply(bad.Frames.Next(),bad.Observe() with{Player=Player() with{PoolSlotPlayerLifetime=new object()}});Eq(FiniteHeartbeatDisposition.UnsupportedMaintenance,q.Disposition,"pool slot reuse rejected");
    }
    static void Saturation()
    {
        var f=new Fixture(Attr(Attr(Ordinary(),0x10,int.MaxValue),0x11,int.MaxValue));f.Import();
        for(int n=1;n<=108;n++){var r=f.Run();Completed(r);if(n==108){var writes=r.Maintenance!.Effects.Where(e=>e.Target==MaintenanceTarget.Attribute&&e.Index==0x11).ToArray();Eq(2,writes.Length,"NEW approved logical writer granularity: zero-delta and saturated add invocations");Eq(1,writes[1].Operand!.Value,"real add operand1");Eq(int.MaxValue,writes[1].After,"source saturated logical result");Eq(int.MaxValue,r.Snapshot.Root.Attributes[0x11],"final saturation same root");EqualViews(f);}}
    }
    static void Legacy()
    {var f=new Fixture();f.Import();var r=f.Owner.ContinueHeldPrefixAndApply(f.Frames.Next());Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"legacy honest tail pending");True(!r.FullHeartbeatCompleted,"legacy not full");Eq(0x4008,r.Snapshot.Root.Attributes[0xc1],"legacy no tail c1");}
}
