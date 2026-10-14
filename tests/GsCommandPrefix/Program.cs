using System.Reflection;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Server.GS.Actors;
using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.MobileRegionSampling;
using Jianxia2.Server.GS.WalkDispatch;
using Jianxia2.Server.GS.WalkStep;

// Independent executable tests: actual KCoreServerShell.Breathe -> dispatcher -> owned Apply.
// Explicit synthetic observations establish managed behavior, never actual native memory provenance.
static class Program
{
    static int checks,cases;
    static Known<T> K<T>(T x)=>Known<T>.Of(x);
    static void Eq<T>(T e,T a,string label){checks++;if(!EqualityComparer<T>.Default.Equals(e,a))throw new Exception($"{label}: expected {e}, actual {a}");}
    static void True(bool v,string label)=>Eq(true,v,label);
    static void Seq<T>(IEnumerable<T> e,IEnumerable<T> a,string label)=>True(e.SequenceEqual(a),label);
    static void Case(string name,Action f){f();cases++;Console.WriteLine("PASS "+name);}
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
        public Fixture(WalkInitialState? initial=null,Action<Recovered_NpcFreshConstruction>? seed=null,bool compact=false)
        {
            initial??=Initial();Held=(compact?Recovered_NpcFreshConstruction.New_ConstructCompactFreshAt5a8f9c():Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c()).State!;
            Held.Recovered_StoreIdentityAt4d4878(42);Held.Recovered_SetupIndexAt5ae3ee(5);seed?.Invoke(Held);
            Owner=FiniteWalkAuthority.BindHeldRoot(Held,initial,new WalkWorldSeed(new WorldInput(initial.Location.Value.CellX).Freeze()),RootSeed(),new HeldCurrentObservationImport("NEW synthetic known-current test observations; no live player admission claim"));
        }
        public HeldPrefixResult Run()=>Owner.ContinueHeldPrefixAndApply(Frames.Next());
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
    static void Main()
    {
        Case("SOURCE actual Breathe held prefix dispatch and same-root Apply",Primary);
        Case("SOURCE equality suppresses whole body",SameFrame);
        Case("SOURCE entry stamp before kind and index",Entry);
        Case("SOURCE flags200 early return and special action domain",Flags);
        Case("SOURCE counter native32 wrap",Counter);
        Case("SOURCE dead or unknown HP commits justified prefix only",Hp);
        Case("SOURCE timer skipped by actual flags2",SkipTimer);
        Case("SOURCE strict unsigned timer and wrap",Timer);
        Case("SOURCE callback read sets and unresolved leaf",TimerCallbacks);
        Case("NEW checked host/source32 mapping",Mapping);
        Case("NEW bound aliases and fake lower evidence rejected",Aliases);
        Case("NEW standalone null boundary is never token authorization",()=>{var s=new WalkState(new Recovered_RawNpcCommandQueue(),Initial());var f=new Frames().Next();Throws(()=>WalkDispatcher.ContinueAtCommandBoundary(f,s,null!),"null evidence rejected outside owner reached route");Eq(13,s.Snapshot().Counter18B0.Value,"null evidence no mutation");});
        Case("SOURCE empty FIFO callback and backlog one dispatcher",Commands);
        Case("SOURCE callback is selected after dispatcher",CallbackPairs);
        Case("NEW private token foreign/replay guards",Tokens);
        Case("NEW current import requires explicit provenance",Import);
        Case("NEW supplied and returned copies cannot mutate authority",Copies);
        Case("SOURCE idle182 boundary remains honestly unsupported",IdleBoundary);
        Case("SOURCE sampling repeats while heartbeat dedups",Sampling);
        Case("SOURCE inactive FIFO keeps only actually written bytes",QueueKnownness);
        Case("NEW invalidated and disposed held owner rejection",Lifecycle);
        Case("SOURCE compact store current views remain same owner",()=>{var f=new Fixture(compact:true);f.Owner.Enqueue(Head);var r=f.Run();Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"compact tail");EqualViews(f);});
        Case("SOURCE frames8/9/18 never pretend maintenance completed",TailBoundary);
        Console.WriteLine($"PASS {cases} command-prefix cases / {checks} assertions; managed fixtures and static source evidence, never native GS execution or full heartbeat acceptance");
    }
    static void Primary()
    {
        var f=new Fixture();var before=f.Owner.Snapshot();f.Owner.Enqueue(Head);var frame=f.Frames.Next();var r=f.Owner.ContinueHeldPrefixAndApply(frame);
        Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"explicit tail pending");Eq(0x5aaadau,r.BoundaryPc,"actual post-callback PC");True(!r.FullHeartbeatCompleted,"never full heartbeat");Eq(1u,f.Held.CurrentFrameStampAt18e8,"source stamp");Eq(1u,f.Held.ReadKnownDword(0xef8),"due null callback stamps real timer");Eq(14,r.Snapshot.Root.Counter18B0.Value,"prefix counter");
        Eq(WalkApplyDisposition.Applied,r.Command!.ApplyResult!.Disposition,"actual Apply");Eq(33,X(f.Owner.Snapshot().Root),"actual canonical position31->33");Eq(0,r.Snapshot.PendingCommands.Count,"one command consumed");
        Eq(1,r.Command.Preparation.DispatchVisit.Trace.Count(t=>t.Stage=="ActionInvocation"),"one selected action");Eq(Head,r.Snapshot.Root.C.Value,"same C");Eq(Head,r.Snapshot.Root.D.Value,"same D");Eq(Head,r.Snapshot.Root.S.Value,"same S");
        var note=r.Command.Preparation.DispatchVisit.Trace.Single(t=>t.Stage=="CommandNotificationRequested");Eq(31,X(note.Snapshot),"notification pre-move");
        Eq((byte?)0,r.Snapshot.World.CopyOverlay(0x1170)[32],"old cell removed");Eq((byte?)1,r.Snapshot.World.CopyOverlay(0x1170)[33],"new cell added");EqualViews(f);
        var t=f.Held.CopyLastHeartbeatEntryTrace();True(Array.FindIndex(t,x=>x.Kind==Recovered_NpcHeartbeatObservationKind.StampWrite)<Array.FindIndex(t,x=>x.Offset==0x15c),"stamp precedes kind read");
        Eq(31,X(before.Root),"snapshot retained");
    }
    static void SameFrame()
    {
        var f=new Fixture(Initial() with{Kind15C=default,Flags1448=default},h=>Bits(h,0x18e8,1));var r=f.Run();Eq(HeldPrefixDisposition.SourceReturned,r.Disposition,"equality returns before unknown kind");Eq(Recovered_HeldNpcHeartbeatOutcome.SameFrameReturned,r.Entry!.Value.Outcome,"entry equality");Eq(13,r.Snapshot.Root.Counter18B0.Value,"no prefix counter");Eq(0,r.PrefixTrace.Count,"no body reads");Eq(0u,f.Held.ReadKnownDword(0xef8),"timer untouched");True(r.Command is null,"no dispatcher");
        var g=new Fixture(Initial(1));var frame=g.Frames.Next();g.Owner.ContinueHeldPrefixAndApply(frame);var prior=g.Owner.Snapshot();var again=g.Owner.ContinueHeldPrefixAndApply(frame);Eq(HeldPrefixDisposition.SourceReturned,again.Disposition,"real second visit suppressed");Eq(X(prior.Root),X(again.Snapshot.Root),"no second movement");Eq(prior.Root.Counter18B0,again.Snapshot.Root.Counter18B0,"no second counter");
    }
    static void Entry()
    {
        foreach(var kind in new[]{11,4,14}){var f=new Fixture(Initial() with{Kind15C=K(kind),Flags1448=default});var r=f.Run();Eq(1u,f.Held.CurrentFrameStampAt18e8,"stamp before special kind");Eq(13,r.Snapshot.Root.Counter18B0.Value,"kind never counter");Eq(0,r.PrefixTrace.Count,"kind never reads body");True(r.Command is null,"kind no dispatch");Eq(kind==11?HeldPrefixDisposition.SourceReturned:HeldPrefixDisposition.UnsupportedPrefix,r.Disposition,"kind result");}
        var u=new Fixture(Initial() with{Kind15C=default});var z=u.Run();Eq(1u,u.Held.CurrentFrameStampAt18e8,"unknown kind still stamped");Eq(HeldPrefixDisposition.UnsupportedPrefix,z.Disposition,"unknown kind stops");
        // Actual source entry retains signed index<=0 return. Binding deliberately excludes it.
        foreach(int index in new[]{0,-1,int.MinValue}){using var h=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State!;h.Recovered_SetupIndexAt5ae3ee(index);var r=h.Recovered_EnterHeartbeatAt5aa094(9);Eq(Recovered_HeldNpcHeartbeatOutcome.NonPositiveIndexReturned,r.Outcome,"signed source index return");Eq(9u,h.CurrentFrameStampAt18e8,"invalid index already stamped");}
    }
    static void Flags()
    {
        var f=new Fixture(Initial() with{Flags1448=K(0x200),Counter18B0=default});var r=f.Run();Eq(HeldPrefixDisposition.SourceReturned,r.Disposition,"flags200 source return");True(r.Command is null,"no dispatcher");Eq(0u,f.Held.ReadKnownDword(0xef8),"no timer");
        foreach(int a in new[]{0,5}){var g=new Fixture(Initial() with{Flags1448=K(0x10000000),Action140=K(a)});var q=g.Run();Eq(a==5?HeldPrefixDisposition.SourceReturned:HeldPrefixDisposition.UnsupportedPrefix,q.Disposition,"special branch separate");Eq(13,q.Snapshot.Root.Counter18B0.Value,"special does not increment");True(q.Command is null,"special no ordinary dispatcher");}
    }
    static void Counter(){var f=new Fixture(Initial() with{Counter18B0=K(int.MaxValue)});f.Run();Eq(int.MinValue,f.Owner.Snapshot().Root.Counter18B0.Value,"low32 wrap not checked overflow");Eq(0x80000000u,f.Held.ReadKnownDword(0x18b0),"held same wrapped counter");}
    static void Hp(){foreach(int? hp in new int?[]{0,-1,null}){var f=new Fixture(Attr(Initial(),2,hp));var r=f.Run();Eq(HeldPrefixDisposition.UnsupportedPrefix,r.Disposition,"dead/unknown no fabricated admission");Eq(1u,f.Held.CurrentFrameStampAt18e8,"stamp committed");Eq(14,r.Snapshot.Root.Counter18B0.Value,"counter committed before HP");Eq(0u,f.Held.ReadKnownDword(0xef8),"AI not reached");True(r.Command is null,"no fake command");var again=f.Owner.ContinueHeldPrefixAndApply(AcceptedCoreFrame.From(new(true,1),100));Eq(HeldPrefixDisposition.SourceReturned,again.Disposition,"partial prefix not replayed");}}
    static void SkipTimer(){var f=new Fixture(Initial() with{Flags138=K(0x202)},h=>{Unknown(h,0xef8);Unknown(h,0xf14);Unknown(h,0xfa0,8);});var r=f.Run();Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"actual bit2 prunes unknown timer");True(!f.Held.CopyCurrentRange(0xef8,4)[0].IsKnown,"skip does not fabricate timer");}
    static void Timer()
    {
        foreach(var v in new[]{(Stamp:0u,Period:1u,End:0u),(Stamp:0u,Period:0u,End:1u),(Stamp:uint.MaxValue,Period:1u,End:1u),(Stamp:uint.MaxValue,Period:2u,End:uint.MaxValue),(Stamp:2u,Period:uint.MaxValue,End:2u)})
        {var f=new Fixture(seed:h=>{Bits(h,0xef8,v.Stamp);Bits(h,0xf14,v.Period);});var r=f.Run();Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"timer continues");Eq(v.End,f.Held.ReadKnownDword(0xef8),"literal unsigned strictgreater with wrap");}
        var equal=new Fixture(seed:h=>{Bits(h,0xf14,1);Unknown(h,0xfa0,8);});Eq(HeldPrefixDisposition.TailPending5aaada,equal.Run().Disposition,"not due never reads unknown callback");
    }
    static void TimerCallbacks()
    {
        var nullFa=new Fixture(seed:h=>{Unknown(h,0xfb0,8);var refs=(System.Collections.IDictionary)typeof(Recovered_NpcFreshConstruction).GetField("currentReferences",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(h)!;refs.Remove(0xfb0);});Eq(HeldPrefixDisposition.TailPending5aaada,nullFa.Run().Disposition,"null fa0 never reads unknown fb0");Eq(1u,nullFa.Held.ReadKnownDword(0xef8),"null callback real stamp");
        var virtualCb=new Fixture(seed:h=>Bits(h,0xfa0,1,8));var r=virtualCb.Run();Eq(HeldPrefixDisposition.UnsupportedPrefix,r.Disposition,"nonnull object+owner unresolved");Eq(0u,virtualCb.Held.ReadKnownDword(0xef8),"no post-callback fake timer stamp");Eq(14,r.Snapshot.Root.Counter18B0.Value,"counter already committed");True(r.Command is null,"virtual callback blocks command");
        var unknown=new Fixture(seed:h=>Unknown(h,0xfa0,8));Eq(HeldPrefixDisposition.UnsupportedPrefix,unknown.Run().Disposition,"unknown pointer is not null");Eq(0u,unknown.Held.ReadKnownDword(0xef8),"unknown callback no stamp");
    }
    static void Mapping()
    {
        var f=new Fixture();Throws(()=>f.Owner.ContinueHeldPrefixAndApply(AcceptedCoreFrame.From(new(true,(long)uint.MaxValue+1),0)),"out of source32 range rejected");Eq(0u,f.Held.CurrentFrameStampAt18e8,"mapping rejects before writes");Eq(13,f.Owner.Snapshot().Root.Counter18B0.Value,"mapping no counter");
        var g=new Fixture();var r=g.Owner.ContinueHeldPrefixAndApply(AcceptedCoreFrame.From(new(true,uint.MaxValue),0));Eq(uint.MaxValue,g.Held.CurrentFrameStampAt18e8,"maximum source32 admitted no truncation");Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"max boundary finite");
    }
    static void Aliases()
    {
        var f=new Fixture();Throws(()=>f.Held.Recovered_StoreIdentityAt4d4878(99),"identity alias blocked");Throws(()=>f.Held.Recovered_SetupIndexAt5ae3ee(9),"index alias blocked");Throws(()=>f.Held.Recovered_EnterHeartbeatAt5aa094(7),"entry alias blocked");Throws(f.Held.Dispose,"dispose alias blocked");var frame=f.Frames.Next();Throws(()=>f.Owner.PrepareAtCommandBoundary(frame,Boundary(frame)),"fake command attestation cannot bypass bound prefix");Throws(()=>f.Owner.ContinueAndApplyAtCommandBoundary(frame,Boundary(frame)),"fake direct continuation blocked");Eq(0u,f.Held.CurrentFrameStampAt18e8,"blocked aliases mutate nothing");
        var token=typeof(WalkDispatcher).Assembly.GetType("Jianxia2.Server.GS.WalkDispatch.ReachedCommandBoundary")!;True(!token.IsPublic,"token is private to trusted assemblies");Eq(0,token.GetConstructors().Length,"no public constructor");
        var state=(WalkState)typeof(FiniteWalkAuthority).GetField("state",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(f.Owner)!;Throws(()=>WalkDispatcher.ContinueAtCommandBoundary(frame,state,Boundary(frame)),"public dispatcher alias cannot touch held state");
    }
    static void Commands()
    {
        var f=new Fixture(Initial(1));var r=f.Run();Eq(DispatchStatus.NoHead,r.Command!.Preparation.DispatchVisit.DispatchStatus,"empty FIFO dispatcher");Eq(33,X(r.Snapshot.Root),"empty FIFO still callback");
        var g=new Fixture(Initial(1));g.Owner.Enqueue(Head);g.Owner.Enqueue(Tail);g.Owner.Enqueue(Tail);var q=g.Run();Eq(1,q.Command!.Preparation.DispatchVisit.Consumed,"one pop only");Eq(2,q.Snapshot.PendingCommands.Count,"not queue drain");Eq(1,q.Command.Preparation.DispatchVisit.Trace.Count(t=>t.Stage=="ActionInvocation"),"one action only");Eq(Head,q.Snapshot.Root.C.Value,"continuation follows new C");EqualViews(g);
    }
    static void Sampling()
    {
        var f=new Fixture(Initial(1));var frame=f.Frames.Next();var samples=new List<int>();var results=new List<HeldPrefixResult>();
        var subject=new StableSourceSubject(42,1,()=>{var s=f.Owner.Snapshot().Root;return new(0x200,0,0,0,0,new(X(s),64,0,s.Action140.Value,255));});
        var sampler=new StableCurrentRegionSampler(0,0,0,19,1,new[]{subject},new[]{new SourceReceiver(3,99,88,false)});
        for(int i=0;i<3;i++)sampler.Visit(frame,s=>samples.Add(s.Sample.NativeX),(_,_)=>results.Add(f.Owner.ContinueHeldPrefixAndApply(frame)));
        Eq(3,results.Count,"three semantic region updates");Eq(HeldPrefixDisposition.TailPending5aaada,results[0].Disposition,"first moves");Eq(HeldPrefixDisposition.SourceReturned,results[1].Disposition,"second dedup action");Eq(HeldPrefixDisposition.SourceReturned,results[2].Disposition,"third dedup action");True(samples.Count>=2,"sampler not broad dedup");Eq(31,samples[0],"sample before first move");True(samples.Skip(1).All(x=>x==33),"later sample sees current root");Eq(33,X(f.Owner.Snapshot().Root),"only one movement");
    }
    static void Lifecycle(){var f=new Fixture();f.Owner.InvalidateHeldRegistration();Eq(HeldPrefixDisposition.UnsupportedPrefix,f.Run().Disposition,"removed registration NEW guard");Eq(0u,f.Held.CurrentFrameStampAt18e8,"removed owner no stamp");var g=new Fixture();g.Owner.DisposeHeldRoot();Eq(HeldPrefixDisposition.UnsupportedPrefix,g.Run().Disposition,"disposed owner guard");}
    static void TailBoundary(){foreach(int frame in new[]{8,9,18}){var f=new Fixture();var r=f.Owner.ContinueHeldPrefixAndApply(AcceptedCoreFrame.From(new(true,frame),0));Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"cadence not false completion");Eq(0x5aaadau,r.BoundaryPc,"tail exact boundary");Eq((uint)frame,f.Held.ReadKnownDword(0xef8),"real precommand timer at cadence");}}
    static void CallbackPairs()
    {
        var f=new Fixture(Initial() with{Callback148=default,Callback150=default});f.Owner.Enqueue(new(1,0,0,0,0,0));var r=f.Run();Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"stop repairs old unknown pair");Eq(WalkDispatcher.IdleCallback,r.Snapshot.Root.Callback148.Value,"new pair selected");Eq(1,r.Snapshot.Root.Idle18C4.Value,"new idle invoked same frame");Eq(0,r.Snapshot.Root.Counter18B0.Value,"stop resets earlier prefix counter");EqualViews(f);
        var g=new Fixture(Initial() with{Callback148=K(0UL),Callback150=default,Action140=default});var q=g.Run();Eq(HeldPrefixDisposition.TailPending5aaada,q.Disposition,"null callback prunes action and adjustment");Eq(ActionStatus.NotInvoked,q.Command!.Preparation.DispatchVisit.ActionStatus,"source null no action");Eq(0,q.Command.Preparation.DispatchVisit.Trace.Count(t=>t.Stage=="ActionInvocation"),"no fabricated callback");
        var u=new Fixture(Initial() with{Callback148=K(0x123456UL)});var z=u.Run();Eq(HeldPrefixDisposition.UnsupportedDispatchOrAction,z.Disposition,"unknown nonvirtual callback unsupported");Eq(1u,u.Held.ReadKnownDword(0xef8),"timer already committed before callback selection");
    }
    static void Tokens()
    {
        var f=new Fixture();var t=typeof(WalkDispatcher).Assembly.GetType("Jianxia2.Server.GS.WalkDispatch.ReachedCommandBoundary")!;
        var state=(WalkState)typeof(FiniteWalkAuthority).GetField("state",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(f.Owner)!;
        var owner=typeof(FiniteWalkAuthority).GetField("owner",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(f.Owner)!;
        var gate=typeof(WalkState).GetProperty("Gate",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(state)!;var frame=f.Frames.Next();var invocation=new object();
        var token=t.GetConstructors(BindingFlags.Instance|BindingFlags.NonPublic).Single().Invoke(new object[]{owner,f.Held,invocation,state,frame,1u});
        var consume=t.GetMethod("Consume",BindingFlags.Instance|BindingFlags.NonPublic)!;
        void Call(object o,AcceptedCoreFrame fr){try{consume.Invoke(token,new[]{o,state,fr});}catch(TargetInvocationException ex) when(ex.InnerException is InvalidOperationException){throw new InvalidOperationException("Expected private token fence",ex.InnerException);}}
        Throws(()=>Call(owner,frame),"token requires owner gate");lock(gate){Throws(()=>Call(new object(),frame),"foreign owner denied");Throws(()=>Call(owner,AcceptedCoreFrame.From(new(true,1),100)),"numerically same frame not same invocation event");Call(owner,frame);Throws(()=>Call(owner,frame),"token single use");}
        Eq(0u,f.Held.CurrentFrameStampAt18e8,"fault-injection token checks never execute gameplay");
    }
    static void Import()
    {
        using var h=Recovered_NpcFreshConstruction.Recovered_ConstructFreshAt5a8f9c().State!;h.Recovered_StoreIdentityAt4d4878(42);h.Recovered_SetupIndexAt5ae3ee(5);
        Throws(()=>FiniteWalkAuthority.BindHeldRoot(h,Initial(),new WalkWorldSeed(new WorldInput().Freeze()),RootSeed()),"fresh zero kind/action/flags cannot silently become player observations");
        Eq(0,h.CurrentKindAt15c,"failed reconciliation preserves current kind");Eq(0u,h.CurrentFrameStampAt18e8,"failed bind no stamp");h.Recovered_StoreIdentityAt4d4878(43);Eq(43u,h.CurrentIdentityAt08,"failed bind did not claim root");
    }
    static void IdleBoundary()
    {
        var f=new Fixture(Initial() with{Idle18C4=K(181)});var r=f.Run();Eq(HeldPrefixDisposition.UnsupportedDispatchOrAction,r.Disposition,"unrecovered idle182 maintenance stops");True(!r.FullHeartbeatCompleted,"not full heartbeat");Eq(181,r.Snapshot.Root.Idle18C4.Value,"no fake zero reset");Eq(1u,f.Held.CurrentFrameStampAt18e8,"entry remains committed");
    }

    static void Copies()
    {
        var attrs=new Dictionary<int,int>(Initial().Attributes);var initial=Initial() with{Attributes=attrs};var f=new Fixture(initial);attrs[2]=0;attrs[0x99]=99;
        var bytes=f.Held.CopyCurrentRange(0x1c8,4);bytes[0]=new(0x1c8,true,0,null,null);var before=f.Owner.Snapshot();var overlay=before.World.CopyOverlay(0x1170);overlay[32]=0;
        f.Owner.Enqueue(Head);var r=f.Run();Eq(HeldPrefixDisposition.TailPending5aaada,r.Disposition,"caller copied HP did not change authoritative living root");Eq(33,X(r.Snapshot.Root),"caller speed99 did not replace authoritative speed2");Eq((byte?)1,before.World.CopyOverlay(0x1170)[32],"returned occupancy copy isolated");Eq(1,r.Snapshot.Root.Attributes[2],"canonical source HP survives alias attempts");
    }

    static void QueueKnownness()
    {
        var f=new Fixture();True(f.Held.CopyCurrentRange(0x144c,120).All(x=>!x.IsKnown),"fresh untouched physical queue slots unknown");f.Owner.Enqueue(Head);Eq(2u,f.Held.ReadKnownDword(0x144c),"queued physical head kind known");f.Run();Eq(0u,f.Held.ReadKnownDword(0x144c),"popped kind actual zero write retained");Eq(100u,f.Held.ReadKnownDword(0x1450),"popped operand bytes actual previous store retained");True(f.Held.CopyCurrentRange(0x1464,24).All(x=>!x.IsKnown),"never-written next slot still unknown");
    }

}
