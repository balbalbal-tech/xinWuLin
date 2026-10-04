using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text.Json;
using Jianxia2.Server.GS;
using P = Jianxia2.Server.GS.Recovered_Mode0SetupProducer;
using S = Jianxia2.Server.GS.Recovered_LinuxMode0SetupSender;
using K = Jianxia2.Server.GS.NewSyscallKind;

static class Program
{
    static int assertions, scenarios, realPairs, realSetups, models, injectedFailures;
    static readonly List<object> actualIo = new();
    static void Check(bool value,string why) { Interlocked.Increment(ref assertions); if(!value)throw new Exception(why); }
    static void Reject<T>(Action action) where T:Exception { try{action();}catch(T){Check(true,typeof(T).Name);return;}throw new Exception("Expected "+typeof(T).Name); }
    static void Test(string name,Action action){action();scenarios++;Console.WriteLine("PASS "+name);}
    static uint Step(uint x)=>unchecked(x*214013U+2531011U);
    static Recovered_SetupStatePair Next(uint x)=>new(Step(x),Step(Step(x)));
    static void Empty(P p)=>Check(p.NewBufferUsage==new Recovered_KgBufferUsage(0,0,0),"actual producer buffer ownership empty");
    static void Scrubbed(NewSetupBorrowProbe p)=>Check(p.CapturedStorage is {Length:50} b&&b.All(x=>x==0),"actual captured backing cleared after source temporary Release plus NEW managed scrub");
    static void ReleasedHandle(NewSetupSendProbe p)=>Check(p.LifetimeCount==2&&!p.LifetimeOverflow&&p.Lifetime[0]==NewSendLifetime.HandleRetained&&p.Lifetime[1]==NewSendLifetime.HandleReleased,"one actual SafeHandle retain/release pair");
    static void RecordIo(string name,NewSetupSendProbe probe,int result,int received)
    {
        actualIo.Add(new { name, setupResult=result, receivedBytes=received, sameBacking=probe.Trace.ActualBackingIdentityProved,
            cleared=probe.Borrow.CapturedStorage!.All(x=>x==0), handleRetainedThenReleased=probe.LifetimeCount==2,
            syscalls=probe.Trace.Steps.Take(probe.Trace.Count).Select(x=>new{kind=x.Kind.ToString(),offset=x.Offset,remaining=x.Remaining,result=(long)x.Result,errno=x.Error,revents=x.Returned}).ToArray() });
    }
    static void Record(object report)
    {
        string? path=Environment.GetEnvironmentVariable("GS_SETUP_SEND_EVIDENCE");
        if(path is not null){Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path))!);File.WriteAllText(path,JsonSerializer.Serialize(report,new JsonSerializerOptions{WriteIndented=true})+"\n");}
    }

    sealed class Pair:IDisposable
    {
        internal readonly Socket Server,Client;
        internal Pair()
        {
            using var listener=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            listener.Bind(new IPEndPoint(IPAddress.Loopback,0));listener.Listen(1);
            Client=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            Client.Connect(listener.LocalEndPoint!);Server=listener.Accept();
            Server.ReceiveTimeout=2000;Client.ReceiveTimeout=2000;
            _=Server.LocalEndPoint;_=Server.RemoteEndPoint;_=Client.LocalEndPoint;_=Client.RemoteEndPoint;
            Check(Server.Blocking&&Client.Blocking,"NEW fixture starts blocking; no nonblocking listener or async acceptance used");
            realPairs++;
        }
        internal byte[] Read44()
        {
            var data=new byte[44];int have=0;
            while(have<data.Length){int n=Client.Receive(data.AsSpan(have));if(n==0)throw new Exception("early own-peer EOF");have+=n;}
            return data;
        }
        public void Dispose(){Server.Dispose();Client.Dispose();}
    }

    static void Main(string[] args)
    {
        if(args.Length!=0)
        {
            Check(args.Length==1&&(args[0]=="--resolver-conflict"||args[0]=="--binding-failure"),"known isolated binding test mode");
            if(args[0]=="--resolver-conflict")NativeLibrary.SetDllImportResolver(typeof(S).Assembly,(_,_,_)=>0);
            else NewPinnedSystemLibc.NewFailAfterLoadForTest=true;
            using var pair=new Pair();using var p=new P(7);var outputs=new Recovered_SetupStatePair(31,32);var before=p.NewGeneratorForTest;
            Reject<PlatformNotSupportedException>(()=>S.Recovered_SetupMode0(pair.Server,p,ref outputs));
            Check(NewPinnedSystemLibc.NewCountsForTest==(1,1,0),"failed prebinding frees its actual newly loaded handle reference and publishes no resolver owner");
            Check(outputs==new Recovered_SetupStatePair(31,32)&&p.NewGeneratorForTest==before,"binding rejection precedes Produce/ref output mutation");Empty(p);
            Reject<PlatformNotSupportedException>(()=>S.Recovered_SetupMode0(pair.Server,p,ref outputs));Check(NewPinnedSystemLibc.NewCountsForTest==(1,1,0),"failed Lazy binding does not leak or retry a new native handle");
            Record(new{mode=args[0],assertions,opened=NewPinnedSystemLibc.NewCountsForTest.Opened,freed=NewPinnedSystemLibc.NewCountsForTest.FailedFreed,successful=NewPinnedSystemLibc.NewCountsForTest.Successful,produced=false,sent=false});
            Console.WriteLine($"RESULT isolatedBindingMode={args[0]} assertions={assertions}; no send executed; original code unexecuted");return;
        }
        // Read the actual current test process, never a shell process or a supplied snapshot.
        Check(S.NewSigIgnHasPipeIgnore(File.ReadAllText("/proc/self/status")),"own CoreCLR process has SIGPIPE ignored before any raw send");
        Test("SIGPIPE parser and explicit refusal precede Produce",()=>
        {
            foreach(string invalid in new[]{"","SigBlk:\t1000\n","SigCgt:\t1000\n","SigIgn:\t0\n","SigIgn:\txyz\n","SigIgn:\t10000000000000000\n","SigIgn:\t1000\nSigIgn:\t1000\n"})Check(!S.NewSigIgnHasPipeIgnore(invalid),"missing malformed or unignored signal state cannot authorize raw flags0 send");
            Check(S.NewSigIgnHasPipeIgnore("Name:\tfixture\nSigIgn:\t0000000000001000\n"),"exact SIGPIPE bit accepted by pure parser");
            using var pair=new Pair();using var p=new P(7);var outputs=new Recovered_SetupStatePair(91,92);var before=p.NewGeneratorForTest;
            var probe=new NewSetupSendProbe{RejectSigIgnObservation=true};
            Reject<InvalidOperationException>(()=>S.NewRunForTest(pair.Server,p,ref outputs,probe));injectedFailures++;
            Check(outputs==new Recovered_SetupStatePair(91,92)&&p.NewGeneratorForTest==before&&probe.Trace.Count==0&&probe.LifetimeCount==0,"precondition refusal consumes no producer state and reaches no send");Empty(p);
            using var unopened=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
            Reject<ArgumentException>(()=>S.Recovered_SetupMode0(unopened,p,ref outputs));Check(p.NewGeneratorForTest==before,"unconnected fixture rejected before Produce");
        });
        Test("real loopback receives actual same-backing44 bytes and continued generator states",()=>
        {
            using var p=new P(0x01020304);uint state=0x01020304;
            for(int i=0;i<4;i++)
            {
                using var pair=new Pair();var outputs=new Recovered_SetupStatePair(99,98);var expected=Next(state);var probe=new NewSetupSendProbe();
                Check(S.NewRunForTest(pair.Server,p,ref outputs,probe)==1,"only actual complete send yields setup1");realSetups++;
                byte[] wire=pair.Read44();Check(BinaryPrimitives.ReadUInt16LittleEndian(wire)==44&&wire[2]==0x20&&wire[3]==0,"actual44-byte received envelope has source header and markers");
                Check(Recovered_Mode0SetupFields.Recovered_TryProjectPeerFields(wire.AsSpan(2),out var peer)&&peer==new Recovered_SetupStatePair(expected.Incoming,expected.Outgoing)&&outputs==expected,"actual peer consumes correct inverse states; no authentication implied");
                Check(probe.Trace.ActualBackingIdentityProved,"native fixed source is the original captured array plus6");
                var observed=probe.Trace.Steps.Take(probe.Trace.Count).ToArray();
                Check(!probe.Trace.Overflow&&observed.Any(x=>x.Kind==K.Poll)&&observed.Where(x=>x.Kind==K.Send&&x.Result>0).Sum(x=>(long)x.Result)==44,"actual syscall observations account for full44 bytes");
                ReleasedHandle(probe);Scrubbed(probe.Borrow);Empty(p);
                RecordIo("complete44",probe,1,wire.Length);
                Check(!pair.Server.SafeHandle.IsClosed&&(int)pair.Server.GetSocketOption(SocketOptionLevel.Socket,SocketOptionName.Type)! == (int)SocketType.Stream,"setup releases borrow but caller still owns actual open descriptor");
                state=expected.Incoming;
            }
            Check(p.NewGeneratorForTest==(true,state,8L),"one explicitly seeded owner persists across four connections");
            Check(NewPinnedSystemLibc.NewCountsForTest==(1,0,1)&&NewPinnedSystemLibc.NewOtherNamesUseDefaultForTest,"one process-lifetime verified binding; other library names keep default resolution");
        });
        Test("real shutdown and peer reset fail without output rollback or buffer leaks",()=>
        {
            using var p=new P(17);
            using(var pair=new Pair())
            {
                pair.Server.Shutdown(SocketShutdown.Send);var outputs=new Recovered_SetupStatePair(1,2);var probe=new NewSetupSendProbe();
                Check(S.NewRunForTest(pair.Server,p,ref outputs,probe)==0,"actual shutdown send fails setup");realSetups++;
                Check(outputs==Next(17)&&probe.Trace.Steps.Take(probe.Trace.Count).Any(x=>x.Kind==K.Send&&x.Result==-1&&x.Error==32),"real EPIPE observed; producer states remain committed");
                ReleasedHandle(probe);Scrubbed(probe.Borrow);Empty(p);Check(!pair.Server.SafeHandle.IsClosed,"send failure does not close caller descriptor");
                RecordIo("local-send-shutdown",probe,0,0);
            }
            using(var pair=new Pair())
            {
                pair.Client.LingerState=new LingerOption(true,0);pair.Client.Dispose();
                try{int n=pair.Server.Receive(new byte[1]);Check(n==0,"own peer disconnect observed");}
                catch(SocketException e){Check(e.SocketErrorCode==SocketError.ConnectionReset,"own peer reset observed before setup send");}
                uint before=p.NewGeneratorForTest.State!.Value;var outputs=new Recovered_SetupStatePair(8,9);var probe=new NewSetupSendProbe();
                Check(S.NewRunForTest(pair.Server,p,ref outputs,probe)==0,"actual reset peer fails setup send");realSetups++;
                Check(outputs==Next(before)&&probe.Trace.Steps.Take(probe.Trace.Count).Any(x=>x.Kind==K.Send&&x.Result<0),"disconnect retains states committed before actual send error");
                ReleasedHandle(probe);Scrubbed(probe.Borrow);Empty(p);
                RecordIo("peer-reset-observed",probe,0,0);
            }
        });
        Test("sealed borrow aliases and wrong threads cannot double-release or steal ownership",()=>
        {
            using var p=new P(0);using var ordinary=p.Recovered_ProduceMode0();var outputs=default(Recovered_SetupStatePair);var probe=new NewSetupBorrowProbe();
            var borrow=p.NewProduceAndBorrowForSetup(ref outputs,probe);var alias=borrow;
            Check(ReferenceEquals(alias,borrow)&&borrow.Bytes.Length==44&&borrow.Bytes[0]==44,"aliases share one real lease state");
            var wrong=Task.Run(()=>{Reject<InvalidOperationException>(()=>borrow.Dispose());Reject<InvalidOperationException>(()=>_ = borrow.Bytes.Length);});Check(wrong.Wait(2000),"wrong-thread refusal does not wait on a lock owned by the creating thread");wrong.GetAwaiter().GetResult();
            Reject<InvalidOperationException>(()=>p.Dispose());Reject<InvalidOperationException>(()=>ordinary.Dispose());Reject<InvalidOperationException>(()=>p.Recovered_WriteMode0SetupHeader(ordinary));Reject<InvalidOperationException>(()=>p.Recovered_ProduceMode0());Reject<InvalidOperationException>(()=>p.NewProduceAndBorrowForSetup(ref outputs));
            Check(borrow.Bytes[0]==44&&p.NewBufferUsage==new Recovered_KgBufferUsage(2,2,100),"wrong-thread and same-thread cleanup/writer attempts preserve both actual owners");
            alias.Dispose();borrow.Dispose();Reject<ObjectDisposedException>(()=>_ = borrow.Bytes.Length);Scrubbed(probe);ordinary.Dispose();Empty(p);
            Task.Run(()=>Reject<InvalidOperationException>(()=>borrow.Dispose())).GetAwaiter().GetResult();
            using(var recovery=p.Recovered_ProduceMode0())Check(recovery.ReportedPayloadBytes==42,"all monitor recursion levels released after duplicate disposal");Empty(p);
        });
        Test("allocator borrow rejects reentrant writers cleanup and incorrect-thread aliases",()=>
        {
            using var a=new Recovered_KgBufferAllocator(new(payloadBytes:42,storageBytes:50,buffers:1,references:1));var reference=a.NewAllocate(42);a.NewWrite(reference,0,[0x20]);a.Recovered_WriteMode0SetupHeader(reference);var backing=a.NewBackingForTest(reference);
            var borrow=a.NewBorrowMode0SetupForSend(reference);var alias=borrow;byte[] before=borrow.Bytes.ToArray();
            Reject<InvalidOperationException>(()=>a.NewBorrowMode0SetupForSend(reference));
            Reject<InvalidOperationException>(()=>a.NewWrite(reference,0,[0x99]));Reject<InvalidOperationException>(()=>a.Recovered_WriteMode0SetupHeader(reference));Reject<InvalidOperationException>(()=>a.NewRelease(reference));Reject<InvalidOperationException>(()=>a.Dispose());
            var wrong=Task.Run(()=>{Reject<InvalidOperationException>(()=>borrow.Dispose());Reject<InvalidOperationException>(()=>_ = borrow.Bytes.Length);});Check(wrong.Wait(2000),"allocator wrong-thread misuse refuses without blocking");wrong.GetAwaiter().GetResult();
            Check(borrow.Bytes.SequenceEqual(before)&&a.NewUsage==new Recovered_KgBufferUsage(1,1,50),"readonly actual backing and reference state survive reentrant misuse");
            alias.Dispose();borrow.Dispose();Reject<ObjectDisposedException>(()=>_ = borrow.Bytes.Length);Check(backing[6]==44&&backing[8]==0x20,"ending borrow alone has not released caller's reference");reference.Dispose();Check(backing.All(x=>x==0),"actual final caller Release clears backing after borrow ends");
        });
        Test("held synchronous borrow blocks owner disposal until actual release",()=>
        {
            var p=new P(0);var outputs=default(Recovered_SetupStatePair);var probe=new NewSetupBorrowProbe();var borrow=p.NewProduceAndBorrowForSetup(ref outputs,probe);
            using var started=new ManualResetEventSlim();using var ended=new ManualResetEventSlim();
            var disposer=Task.Run(()=>{started.Set();p.Dispose();ended.Set();});
            Check(started.Wait(2000)&&!ended.Wait(30),"another thread's owner Dispose has not completed while creating thread holds borrow");
            Check(borrow.Bytes[0]==44&&probe.CapturedStorage![8]==0x20,"actual bytes remain intact during the held lifetime");
            borrow.Dispose();Check(ended.Wait(2000),"disposal completes after correct-thread release");disposer.GetAwaiter().GetResult();Scrubbed(probe);Empty(p);
        });
        Test("fallible lease work preserves committed ref outputs and releases real temporaries",()=>
        {
            foreach(var fault in Enum.GetValues<NewSetupBorrowFault>().Where(x=>x!=NewSetupBorrowFault.None))
            {
                using var p=new P(123);var outputs=new Recovered_SetupStatePair(1,2);var probe=new NewSetupBorrowProbe{Fault=fault};
                Reject<NewSetupBorrowInjectedException>(()=>p.NewProduceAndBorrowForSetup(ref outputs,probe));injectedFailures++;
                Check(outputs==Next(123)&&p.NewGeneratorForTest.Advances==2,"post-commit NEW failure preserves ref outputs and RNG prefix");Scrubbed(probe);Empty(p);
                var recovery=Task.Run(()=>{using var recovered=p.Recovered_ProduceMode0();Check(recovered.SourceStateOutputs==Next(outputs.Incoming),"other thread reacquires both locks and sees preserved next recurrence");});Check(recovery.Wait(2000),"each injected failure releases every monitor recursion level for another thread");recovery.GetAwaiter().GetResult();Empty(p);
            }
            using var pair=new Pair();using var owner=new P(3);var result=default(Recovered_SetupStatePair);var sendProbe=new NewSetupSendProbe{FailAfterHandleReference=true};
            Reject<NewSetupSendInjectedException>(()=>S.NewRunForTest(pair.Server,owner,ref result,sendProbe));injectedFailures++;
            Check(result==Next(3)&&sendProbe.Trace.Count==0,"NEW pre-send failure retains outputs without fabricating syscall results");ReleasedHandle(sendProbe);Scrubbed(sendProbe.Borrow);Empty(owner);
            var retry=Task.Run(()=>{using var value=owner.Recovered_ProduceMode0();Check(value.SourceStateOutputs==Next(result.Incoming),"post-SafeHandle fault also permits another thread to acquire both owners");});Check(retry.Wait(2000),"post-SafeHandle fault releases every lock level");retry.GetAwaiter().GetResult();Empty(owner);
            using var full=new P(9,1);using var held=full.Recovered_ProduceMode0();var old=new Recovered_SetupStatePair(55,66);var gen=full.NewGeneratorForTest;
            Reject<InvalidOperationException>(()=>S.Recovered_SetupMode0(pair.Server,full,ref old));Check(old==new Recovered_SetupStatePair(55,66)&&full.NewGeneratorForTest==gen,"pre-producer capacity failure leaves ref outputs and prefix unchanged");
        });
        Test("NEW deterministic syscall models preserve exact partial EINTR timeout and errno branches",()=>
        {
            static NewSyscallObservation Poll(int offset,int result,int error=0,short returned=4)=>new(K.Poll,offset,44-offset,result,error,returned);
            static NewSyscallObservation Send(int offset,int result,int error=0)=>new(K.Send,offset,44-offset,result,error,0);
            var cases=new (int Expected,NewSyscallObservation[] Steps)[]{
                (1,[Poll(0,1),Send(0,44)]),
                (1,[Poll(0,1),Send(0,3),Poll(3,1),Send(3,41)]),
                (1,[Poll(0,-1,4),Poll(0,1),Send(0,44)]),
                (1,[Poll(0,1),Send(0,-1,4),Poll(0,1),Send(0,44)]),
                (-1,[Poll(0,-1,5)]),
                (-1,[Poll(0,1,0,32),Send(0,-1,9)]),
                (0,[Poll(0,0,0,0)]),
                (-1,[Poll(0,1),Send(0,7),Poll(7,1),Send(7,-1,11)]),
                (0,[Poll(0,1),Send(0,7),Poll(7,0,0,0)]),
                (-1,[Poll(0,1),Send(0,0)]),
                (-1,[Poll(0,1),Send(0,7),Poll(7,1),Send(7,-1,32)])};
            foreach(var c in cases)
            {
                var script=new NewSendScript(c.Steps);var trace=new NewSendTrace();int result=NewLinuxSend44.Run(7,new byte[44],trace,script);
                Check(result==c.Expected&&script.Consumed==c.Steps.Length&&trace.Count==c.Steps.Length&&!trace.ActualBackingIdentityProved,"modeled sequence follows source order; no OS observation claimed");models++;
            }
        });
        Record(new{scenarios,assertions,ownLoopbackPairs=realPairs,realSetupCalls=realSetups,modeledSequences=models,newInjectedFailures=injectedFailures,
            originalExecuted=false,externalTraffic=false,signalMutation=false,clock="explicit scalar",libcSha256=NewPinnedSystemLibc.Sha256,actualIo});
        Console.WriteLine($"RESULT scenarios={scenarios} assertions={assertions} ownLoopbackPairs={realPairs} realSetupCalls={realSetups} modeledSequences={models} newInjectedFailures={injectedFailures}; original GS/native/Lua unexecuted; no external traffic or signal mutation; explicit clock scalars");
    }
}
