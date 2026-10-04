using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;
using P = Jianxia2.Server.GS.Recovered_Mode0SetupProducer;
using Service = Jianxia2.Server.GS.NewLinuxProcessMode0Setup;

static class Program
{
    static int assertions,scenarios,pairs,realSetups,syntheticCases;
    static readonly List<object> evidence=new();
    static void Check(bool v,string why){Interlocked.Increment(ref assertions);if(!v)throw new Exception(why);}
    static void Reject<T>(Action action) where T:Exception {try{action();}catch(T){Check(true,typeof(T).Name);return;}throw new Exception("Expected "+typeof(T).Name);}
    static void Test(string name,Action action){action();scenarios++;Console.WriteLine("PASS "+name);}
    static uint Step(uint x)=>unchecked(x*214013U+2531011U);
    static Recovered_SetupStatePair Next(uint x)=>new(Step(x),Step(Step(x)));
    static void Empty(P p)=>Check(p.NewBufferUsage==new Recovered_KgBufferUsage(0,0,0),"real allocator has no retained payload reference/backing");
    static void Clear(NewSetupTestProbe p)=>Check(p.NewCapturedAllocation is {Length:50} b&&b.All(v=>v==0),"actual captured backing cleared after temporary Release");
    static void Save(object o){string? p=Environment.GetEnvironmentVariable("GS_SETUP_CLOCK_EVIDENCE");if(p is not null)File.WriteAllText(p,JsonSerializer.Serialize(o,new JsonSerializerOptions{WriteIndented=true})+"\n");}
    sealed class Pair:IDisposable
    {
        internal readonly Socket Server,Client;
        internal Pair(){using var l=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);l.Bind(new IPEndPoint(IPAddress.Loopback,0));l.Listen(1);Client=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);Client.Connect(l.LocalEndPoint!);Server=l.Accept();Client.ReceiveTimeout=2000;Check(Server.Blocking&&Client.Blocking,"own blocking fixture; not original accept evidence");pairs++;}
        internal byte[] Read(){var b=new byte[44];int n=0;while(n<44){int got=Client.Receive(b.AsSpan(n));if(got==0)throw new Exception("early EOF");n+=got;}return b;}
        public void Dispose(){Server.Dispose();Client.Dispose();}
    }
    static void CheckWire(byte[] wire,Recovered_SetupStatePair states)
    {
        Check(wire.Length==44&&BinaryPrimitives.ReadUInt16LittleEndian(wire)==44,"actual peer received complete source envelope");
        Check(Recovered_Mode0SetupFields.Recovered_TryProjectPeerFields(wire.AsSpan(2),out var peer)&&peer==new Recovered_SetupStatePair(states.Incoming,states.Outgoing),"actual peer inverse projection matches source state outputs");
    }
    static void Main(string[] args)
    {
        if(args.Length!=0)
        {
            Check(args.Length==1&&args[0]=="--resolver-conflict","known isolated rejection profile");
            NativeLibrary.SetDllImportResolver(typeof(Service).Assembly,(_,_,_)=>0);
            using var pair=new Pair();var outputs=new Recovered_SetupStatePair(71,72);
            Reject<PlatformNotSupportedException>(()=>Service.Recovered_SetupMode0(pair.Server,ref outputs));
            Check(!Service.NewOwnerCreatedForTest&&NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==0,"binding failure samples no clock and publishes no producer");
            Check(outputs==new Recovered_SetupStatePair(71,72)&&NewPinnedSystemLibc.NewCountsForTest==(1,1,0),"actual added library reference freed before producer/output changes");
            Reject<PlatformNotSupportedException>(()=>Service.Recovered_SetupMode0(pair.Server,ref outputs));
            Check(NewPinnedSystemLibc.NewCountsForTest==(1,1,0),"failed initialization does not keep loading or create replacement owner");
            Save(new{mode=args[0],assertions,clockObservations=0,producerCreated=false,originalExecuted=false});Console.WriteLine($"RESULT isolatedBinding assertions={assertions}");return;
        }
        Test("prebinding resolves time without sampling epoch or creating service owner",()=>{
            Check(!Service.NewOwnerCreatedForTest&&NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==0,"cold state untouched by type observations");
            NewPinnedSystemLibc.EnsureTimeExport();NewPinnedSystemLibc.EnsureTimeExport();
            Check(!Service.NewOwnerCreatedForTest&&NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==0,"export/IFUNC resolver is not time(NULL) observation");
            Check(NewPinnedSystemLibc.NewCountsForTest==(1,0,1),"time shares exactly the existing loaded libc reference");
            var publicMethods=typeof(Service).GetMethods(BindingFlags.Public|BindingFlags.Static|BindingFlags.DeclaredOnly);
            Check(publicMethods.Length==1&&publicMethods[0].Name=="Recovered_SetupMode0"&&typeof(Service).GetConstructors().Length==0,"service exposes no seed reset provider Dispose or replacement");
            Reject<ArgumentNullException>(()=>P.NewWithFirstUseClock(null!));
        });
        Test("synthetic signed64 clocks preserve low32 full recurrence and one observation",()=>{
            foreach(long input in new[]{0L,1L,-1L,long.MinValue,long.MaxValue,0x100000001L,0xffffffffL,0x123456789abcdefL,-4294967297L})
            {
                int calls=0;P? p=null;var probe=new NewSetupTestProbe{CaptureAllocationForClockTest=true};
                p=P.NewWithFirstUseClock(()=>{calls++;Check(p!.NewBufferUsage==new Recovered_KgBufferUsage(1,1,50),"actual valid42 payload exists before synthetic observation");Check(probe.Count==1&&probe.Steps[0]==NewSetupStep.BufferAllocated&&probe.NewCapturedAllocation!.Length==50,"allocation event and actual backing precede provider");return input;});
                using(p){Check(calls==0,"constructor does not sample");var first=p.NewProduceForTest(probe);var expected=Next(unchecked((uint)input));Check(first.SourceStateOutputs==expected,"independent full32 oracle");Check(calls==1&&probe.Steps[1]==NewSetupStep.FirstUseClockObserved,"first observation event before advances");first.Dispose();Clear(probe);using var second=p.Recovered_ProduceMode0();Check(second.SourceStateOutputs==Next(expected.Incoming)&&calls==1,"second payload continues without resampling");}syntheticCases++;
            }
        });
        Test("cold allocation and publication faults preserve exact consumed prefix",()=>{
            foreach(var fault in new[]{NewSetupFault.BeforeAllocation,NewSetupFault.AfterAllocation,NewSetupFault.AfterClockScalar,NewSetupFault.AfterFirstAdvance,NewSetupFault.AfterSecondAdvance,NewSetupFault.AfterKnownFields,NewSetupFault.AfterMapInsertion})
            {
                int calls=0;var probe=new NewSetupTestProbe{Fault=fault,CaptureAllocationForClockTest=true};
                using var p=P.NewWithFirstUseClock(()=>{calls++;probe.NewCapturedAllocation![49]=0xa5;return 17;},1);
                Reject<NewSetupInjectedException>(()=>p.NewProduceForTest(probe));Empty(p);
                bool observed=fault is not (NewSetupFault.BeforeAllocation or NewSetupFault.AfterAllocation);
                int steps=fault==NewSetupFault.AfterClockScalar||!observed?0:fault==NewSetupFault.AfterFirstAdvance?1:2;
                uint x=17;for(int i=0;i<steps;i++)x=Step(x);
                Check(calls==(observed?1:0)&&p.NewGeneratorForTest==(observed,observed?x:null,(long)steps),"failure retains only completed observation/recurrences");
                if(fault!=NewSetupFault.BeforeAllocation)Clear(probe);
                // Recovery must fit the same one-output capacity after publication failure.
                probe.Fault=NewSetupFault.None;using var next=p.NewProduceForTest(probe);
                Check(next.SourceStateOutputs==Next(x)&&calls==1,"same owner recovers without ghost entry or clock replay");syntheticCases++;
            }
        });
        Test("clock exception cleanup retry reentry and actual budget refusal",()=>{
            int calls=0;bool first=true;P? p=null;var probe=new NewSetupTestProbe{CaptureAllocationForClockTest=true};
            p=P.NewWithFirstUseClock(()=>{calls++;Check(p!.NewBufferUsage.Buffers==1,"clock owns allocated actual buffer");Reject<InvalidOperationException>(()=>p.Dispose());Reject<InvalidOperationException>(()=>p.Recovered_ProduceMode0());var unchanged=new Recovered_SetupStatePair(55,56);Reject<InvalidOperationException>(()=>p.NewProduceAndBorrowForSetup(ref unchanged));Check(unchanged==new Recovered_SetupStatePair(55,56),"clock reentry cannot publish setup outputs");probe.NewCapturedAllocation![8]=0xa5;if(first){first=false;throw new ApplicationException("NEW clock fixture fault");}return -1;},1);
            using(p){Reject<ApplicationException>(()=>p.NewProduceForTest(probe));Empty(p);Clear(probe);Check(p.NewGeneratorForTest==(false,null,0L),"throw before observation return leaves clock unconsumed");
                var r=p.NewProduceForTest(probe);Check(r.SourceStateOutputs==Next(uint.MaxValue)&&calls==2,"retry obtains first returned value once");var before=p.NewGeneratorForTest;
                Reject<InvalidOperationException>(()=>p.Recovered_ProduceMode0());Check(p.NewGeneratorForTest==before&&calls==2&&p.NewBufferUsage.Buffers==1,"actual live-output budget refuses before allocation/observation");r.Dispose();Empty(p);
                var recovery=Task.Run(()=>{using var r2=p.Recovered_ProduceMode0();Check(r2.SourceStateOutputs==Next(before.State!.Value),"cross-thread recovery after clock exception/reentry");});Check(recovery.Wait(2000),"clock exception releases all locks");recovery.GetAwaiter().GetResult();Empty(p);}
        });
        Test("real installed time is called only after actual storage allocation",()=>{
            var before=NewLinuxFirstUseTime.NewObservationForTest;P? p=null;var probe=new NewSetupTestProbe{CaptureAllocationForClockTest=true};long actual=0;
            p=P.NewWithFirstUseClock(()=>{Check(p!.NewBufferUsage==new Recovered_KgBufferUsage(1,1,50)&&probe.NewCapturedAllocation!.Length==50,"real clock invocation sees actual allocated backing");actual=NewLinuxFirstUseTime.Observe();return actual;});
            using(p){Check(NewLinuxFirstUseTime.NewObservationForTest==before,"real binding owner construction samples nothing");using(var r=p.NewProduceForTest(probe))Check(r.SourceStateOutputs==Next(unchecked((uint)actual)),"actual returned epoch feeds independent recurrence");Empty(p);Clear(probe);}
            Check(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==before.ReturnedObservations+1,"one actual time return observed");evidence.Add(new{kind="actual-time-with-allocation-witness",returnedSeconds=actual,sourceSeed=unchecked((uint)actual)});
        });
        Test("process service shares actual first-use seed across connections and send failure",()=>{
            long before=NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations;
            var owner=Service.NewProducerForTest;Check(owner.NewGeneratorForTest==(false,null,0L)&&NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==before,"lazy service creation binds but does not sample");
            using(var unconnected=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp)){var unchanged=new Recovered_SetupStatePair(9,8);Reject<ArgumentException>(()=>Service.Recovered_SetupMode0(unconnected,ref unchanged));Check(unchanged==new Recovered_SetupStatePair(9,8)&&owner.NewGeneratorForTest==(false,null,0L),"endpoint refusal leaves cold service unconsumed");}
            uint state=0;long sampled=0;
            for(int i=0;i<5;i++)
            {
                using var pair=new Pair();if(i==2)pair.Server.Shutdown(SocketShutdown.Send);var outputs=default(Recovered_SetupStatePair);
                int result=Service.Recovered_SetupMode0(pair.Server,ref outputs);realSetups++;
                if(i==0){sampled=NewLinuxFirstUseTime.NewObservationForTest.LastSeconds;state=unchecked((uint)sampled);}
                var expected=Next(state);Check(outputs==expected,"service source states continue even after send failure");Check(result==(i==2?0:1),"real complete send versus actual shutdown failure");
                if(i!=2)CheckWire(pair.Read(),outputs);Empty(owner);Check(ReferenceEquals(owner,Service.NewProducerForTest)&&!pair.Server.SafeHandle.IsClosed,"same private owner, caller retains socket");
                evidence.Add(new{kind="actual-service-setup",connection=i,setupResult=result,states=outputs,receivedBytes=i==2?(int?)null:44});state=expected.Incoming;
            }
            Check(NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations==before+1&&owner.NewGeneratorForTest==(true,state,10L),"five connections use one actual sample and ten full advances");evidence.Add(new{kind="actual-service-first-use-time",returnedSeconds=sampled,sourceSeed=unchecked((uint)sampled)});
        });
        Test("concurrent service calls retain one owner and serialize source state sequence",()=>{
            var owner=Service.NewProducerForTest;uint start=owner.NewGeneratorForTest.State!.Value;var observation=NewLinuxFirstUseTime.NewObservationForTest;var fixtures=Enumerable.Range(0,4).Select(_=>new Pair()).ToArray();
            try{var tasks=fixtures.Select(pair=>Task.Run(()=>{var states=default(Recovered_SetupStatePair);Check(Service.Recovered_SetupMode0(pair.Server,ref states)==1,"concurrent actual setup completes");CheckWire(pair.Read(),states);return states;})).ToArray();Check(Task.WaitAll(tasks,5000),"bounded own loopback tasks finish");realSetups+=tasks.Length;var expected=new HashSet<Recovered_SetupStatePair>();uint state=start;for(int i=0;i<tasks.Length;i++){var v=Next(state);expected.Add(v);state=v.Incoming;}
                Check(expected.SetEquals(tasks.Select(t=>t.Result))&&owner.NewGeneratorForTest.State==state,"serialized full state pairs with no duplicated seed");Check(NewLinuxFirstUseTime.NewObservationForTest==observation,"concurrent calls never resample");Empty(owner);
            }finally{foreach(var f in fixtures)f.Dispose();}
        });
        Save(new{scenarios,assertions,syntheticCases,realPairs=pairs,realSetups,actualReturnedTimeObservations=NewLinuxFirstUseTime.NewObservationForTest.ReturnedObservations,observations=evidence,concurrency="four own loopback setup calls; no concurrent socket/signal mutation",originalExecuted=false});
        Console.WriteLine($"RESULT scenarios={scenarios} assertions={assertions} realPairs={pairs} realSetups={realSetups} syntheticCases={syntheticCases}");
    }
}
