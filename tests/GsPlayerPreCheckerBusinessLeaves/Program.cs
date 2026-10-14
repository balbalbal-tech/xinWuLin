using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;
using Jianxia2.Server.GS.PlayerPreCheckerSegments;
using static Fixture;

int passed=0,failed=0;
void Check(bool ok,string? d=null){if(!ok)throw new Exception(d??"assertion failed");}
void Throws<T>(Action a) where T:Exception{try{a();}catch(T){return;}throw new Exception("expected "+typeof(T).Name);}
void Test(string n,Action<Fixture> a){try{a(new Fixture());passed++;Console.WriteLine("PASS "+n);}catch(Exception e){failed++;Console.WriteLine($"FAIL {n}: {e}");}}
void Ordered(Fixture f,params string[] parts){int pos=-1;foreach(var p in parts){pos=f.Trace.FindIndex(pos+1,x=>x==p);Check(pos>=0,"missing/out of order "+p);}}
int Count(Fixture f,string s)=>f.Trace.Count(x=>x==s);
void Frame(Fixture f,int n)=>f.Write32(G+0x1c,unchecked((uint)n));
void Timer(Fixture f,bool second,long t){if(second)f.Leaves.Timer4e6ea8(P,t);else f.Leaves.Timer4e6e18(P,t);}
foreach(bool second in new[]{false,true})
{
 string tag=second?"timerA8":"timerA0";ulong off=second?0xa8UL:0xa0UL;int threshold=second?59:4;int arg=second?60:5;
 Test(tag+" first zero writes complete64 without extra read",f=>{f.Trace.Clear();Timer(f,second,unchecked((long)0x8123456789abcdef));Check(f.Trace.SequenceEqual(new[]{$"r8:{P+off:x}",$"w8:{P+off:x}:8123456789abcdef"})&&f.Memory.Read64(P+off)==0x8123456789abcdef);});
 Test(tag+" T zero stays zero without initialized flag",f=>{Timer(f,second,0);Timer(f,second,0);Check(f.Scripts.Count==0&&Count(f,$"r8:{P+off:x}")==2&&Count(f,$"w8:{P+off:x}:0")==2);});
 Test(tag+" threshold equality makes no call or store",f=>{f.Put64(P+off,10);f.Trace.Clear();Timer(f,second,10+threshold);Check(f.Trace.SequenceEqual(new[]{$"r8:{P+off:x}",$"r8:{P+off:x}"}));});
 Test(tag+" threshold plus1 calls exact raw script arguments",f=>{f.Put64(P+off,10);Timer(f,second,11+threshold);Check(f.Scripts.Single()==(GF,P,second?0x1363c7cUL:0x1363cadUL,second?0x1363ccbUL:0x1363ca2UL,arg,0));Check(f.Memory.Read64(P+off)==(ulong)(11+threshold));});
 Test(tag+" fresh second stamp controls elapsed",f=>{f.Script(P+off,8,1,100);Timer(f,second,101);Check(f.Scripts.Count==0&&Count(f,$"r8:{P+off:x}")==2);});
 Test(tag+" second zero does not add another initialization guard",f=>{f.Script(P+off,8,1,0);Timer(f,second,threshold+1);Check(f.Scripts.Count==1&&f.Memory.Read64(P+off)==(ulong)(threshold+1));});
 Test(tag+" backward time does not clamp or update",f=>{f.Put64(P+off,1000);Timer(f,second,-100);Check(f.Scripts.Count==0&&f.Memory.Read64(P+off)==1000);});
 Test(tag+" signed wrapping64 positive difference",f=>{f.Put64(P+off,unchecked((ulong)(long.MaxValue-100)));Timer(f,second,long.MinValue);Check(f.Scripts.Count==1&&f.Memory.Read64(P+off)==0x8000000000000000);});
 Test(tag+" signed wrapping64 negative difference",f=>{f.Put64(P+off,0x8000000000000000);Timer(f,second,long.MaxValue);Check(f.Scripts.Count==0&&f.Memory.Read64(P+off)==0x8000000000000000);});
 Test(tag+" arbitrarily overdue invokes exactly once",f=>{f.Put64(P+off,1);Timer(f,second,long.MaxValue);Check(f.Scripts.Count==1&&f.Scripts[0].R8==arg);});
 Test(tag+" missing GF fails only reached call",f=>{f.Put64(P+off,1);f.Forget(FGot,8);Timer(f,second,2);Throws<InvalidOperationException>(()=>Timer(f,second,1000));Check(f.Memory.Read64(P+off)==1);});
 Test(tag+" fresh GF object is not function child",f=>{f.Put64(P+off,1);f.Script(FGot,8,0xfed000);Timer(f,second,1000);Check(f.Scripts.Single().GF==0xfed000);});
 Test(tag+" normal callback stamp mutation is overwritten by saved T",f=>{f.Put64(P+off,1);f.OnCall=s=>{if(s==$"script:{arg}")f.Write64(P+off,777);};Timer(f,second,1000);Check(f.Memory.Read64(P+off)==1000);});
 Test(tag+" callback failure preserves its own prefix but no wrapper stamp",f=>{f.Put64(P+off,1);f.OnCall=s=>{if(s==$"script:{arg}"){f.Write64(P+off,777);throw new FixtureFailure("script failure");}};Throws<FixtureFailure>(()=>Timer(f,second,1000));Check(f.Memory.Read64(P+off)==777);});
 Test(tag+" failed zero branch Write64 has no script call",f=>{f.ThrowWrite64At=P+off;Throws<FixtureFailure>(()=>Timer(f,second,1000));Check(f.Memory.Read64(P+off)==0&&f.Scripts.Count==0);});
 Test(tag+" failed post call Write64 retains completed script",f=>{f.Put64(P+off,1);f.ThrowWrite64At=P+off;Throws<FixtureFailure>(()=>Timer(f,second,1000));Check(f.Memory.Read64(P+off)==1&&f.Scripts.Count==1);});
 Test(tag+" unknown stamp is not synthesized zero",f=>{f.Forget(P+off,8);Throws<InvalidOperationException>(()=>Timer(f,second,1000));Check(f.Scripts.Count==0);});
}
Test("counter off gate reads no Player fields",f=>{f.Trace.Clear();f.Leaves.Counter4e6c82(P);Check(f.Trace.SequenceEqual(new[]{"r8:1e8e4c8","r4:20001c"}));});
Test("counter admits zero and negative18 multiples",f=>{foreach(int n in new[]{0,-18,-36,18}){Frame(f,n);f.Set(0x3a0,700);f.Leaves.Counter4e6c82(P);Check(f.Read32(P+0x3a0)==699);}});
Test("counter raw zero decrements toFFFFFFFF without disconnect",f=>{Frame(f,18);f.Set(0x3a0,0);f.Leaves.Counter4e6c82(P);Check(f.Read32(P+0x3a0)==uint.MaxValue&&f.Read32(P+0x2fc)==7);});
Test("counter INTMIN decrements with32bit wrap",f=>{Frame(f,18);f.Set(0x3a0,int.MinValue);f.Leaves.Counter4e6c82(P);Check(f.Read32(P+0x3a0)==int.MaxValue);});
Test("counter observed zero writes only raw link minus1",f=>{Frame(f,18);f.Set(0x3a0,1);f.Trace.Clear();f.Leaves.Counter4e6c82(P);Check(f.Trace.SequenceEqual(new[]{"r8:1e8e4c8","r4:20001c","r4:1003a0","w4:1003a0:0","r4:1003a0","w4:1002fc:ffffffff"}));});
Test("counter uses fresh post decrement zero observation",f=>{Frame(f,18);f.Script(P+0x3a0,4,700,0);f.Leaves.Counter4e6c82(P);Check(f.Read32(P+0x2fc)==uint.MaxValue&&f.Read32(P+0x3a0)==699);});
Test("counter third read may reach600 independently",f=>{Frame(f,18);f.Script(P+0x3a0,4,1,3,600);f.Leaves.Counter4e6c82(P);Check(f.Read32(P+0x3a0)==0&&f.Read32(P+0x2fc)==7&&f.TextCalls.Count==1);});
Test("counter third read may skip600 after second equals600",f=>{Frame(f,18);f.Script(P+0x3a0,4,601,600,599);f.Leaves.Counter4e6c82(P);Check(f.TextCalls.Count==0&&!f.Trace.Contains("r8:1e8d1c0"));});
Test("counter exact three string GOT and late Player index order",f=>{Frame(f,18);f.Set(0x3a0,601);f.Script(0x1e8d1c0,8,0xe00000,0xf00000,0x1100000);f.LengthResult=0x100000005;f.Set(0xc,-7);f.Trace.Clear();f.Leaves.Counter4e6c82(P);Check(f.MeasuredStrings.Single()==0xe14100&&f.TextCalls.Single()==(-7,0x112b500UL,0xf14100UL,5u));Ordered(f,"r8:1e8d1c0","strlen","r8:1e8d1c0","r8:1e8d1c0","r4:10000c","text");});
Test("counter size_t high bits truncate only atECX",f=>{Frame(f,18);f.Set(0x3a0,601);f.LengthResult=ulong.MaxValue;f.Leaves.Counter4e6c82(P);Check(f.TextCalls.Single().Length==uint.MaxValue);});
Test("counter strlen callback changes outgoing pointers and late index",f=>{Frame(f,18);f.Set(0x3a0,601);f.OnCall=s=>{if(s=="strlen"){f.Put64(0x1e8d1c0,0xf00000);f.Set(0xc,int.MinValue);}};f.Leaves.Counter4e6c82(P);Check(f.MeasuredStrings.Single()==0xe14100&&f.TextCalls.Single()==(int.MinValue,0xf2b500UL,0xf14100UL,3u));});
Test("counter strlen exception preserves decrement and stops later reads",f=>{Frame(f,18);f.Set(0x3a0,601);f.ThrowOn="strlen";Throws<FixtureFailure>(()=>f.Leaves.Counter4e6c82(P));Check(f.Read32(P+0x3a0)==600&&f.TextCalls.Count==0&&Count(f,"r8:1e8d1c0")==1&&!f.Trace.Contains("r4:10000c"));});
Test("counter text exception preserves decrement",f=>{Frame(f,18);f.Set(0x3a0,601);f.ThrowOn="text";Throws<FixtureFailure>(()=>f.Leaves.Counter4e6c82(P));Check(f.Read32(P+0x3a0)==600&&f.TextCalls.Count==1);});
Test("counter missing string GOT is not empty text",f=>{Frame(f,18);f.Set(0x3a0,601);f.Forget(0x1e8d1c0,8);Throws<InvalidOperationException>(()=>f.Leaves.Counter4e6c82(P));Check(f.Read32(P+0x3a0)==600&&f.MeasuredStrings.Count==0);});
Test("counter third GOT overflow preserves strlen prefix",f=>{Frame(f,18);f.Set(0x3a0,601);f.Script(0x1e8d1c0,8,0xe00000,0xf00000,ulong.MaxValue);Throws<OverflowException>(()=>f.Leaves.Counter4e6c82(P));Check(f.MeasuredStrings.Count==1&&f.TextCalls.Count==0);});
Test("mandatory script text and memory references reject null",f=>{Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerBusinessLeaves(null!,f,f));Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerBusinessLeaves(f.BusinessMemory,null!,f));Throws<ArgumentNullException>(()=>new Recovered_PlayerPreCheckerBusinessLeaves(f.BusinessMemory,f,null!));});
Test("Write64 shares exact external bytes with all narrow views",f=>{f.BusinessMemory.Write64(P+0xa0,0x8765432112345678);Check(f.Memory.Read64(P+0xa0)==0x8765432112345678&&f.Memory.Read32(P+0xa0)==0x12345678&&f.Memory.Read16(P+0xa4)==0x4321);});
Test("Write64 rejects owned task config and crossing ranges",f=>{foreach(ulong a in new[]{P+0x68f8,P+0x68f8-7,Config,Config-1})Throws<InvalidOperationException>(()=>f.BusinessMemory.Write64(a,1));Check(f.GetTask(0)==0);});
Test("Write64 overflow is explicit checked address rejection",f=>{Throws<OverflowException>(()=>f.BusinessMemory.Write64(ulong.MaxValue,1));});
Test("Write64 backend must be same object implementing existing interface",f=>{Throws<ArgumentException>(()=>new New_PlayerBusinessMemory(f.Task,f.Configuration,new ReadOnlyWidthFixture(f)));});
Test("composition uses same original segment memory",f=>{Check(ReferenceEquals(f.Memory,f.Composition.SegmentMemory)&&ReferenceEquals(f.BusinessMemory,f.Composition.Memory));});
Test("real WorkA byte zero reaches neither timer",f=>{f.Runner.RunWorkA(f.Context(1000));Check(!f.Trace.Contains("r8:1000a0")&&!f.Trace.Contains("r8:1000a8"));});
Test("real WorkA dword zero skips first but initializes second",f=>{f.Write8(P+0x144,1);f.Runner.RunWorkA(f.Context(0x123456789));Check(f.Memory.Read64(P+0xa0)==0&&f.Memory.Read64(P+0xa8)==0x123456789);});
Test("real WorkA uses original full64 T for both timers",f=>{f.Write8(P+0x144,1);f.Set(0xb0,-1);f.Runner.RunWorkA(f.Context(long.MinValue));Check(f.Memory.Read64(P+0xa0)==0x8000000000000000&&f.Memory.Read64(P+0xa8)==0x8000000000000000);});
Test("first script changing byte and guard does not skip second timer",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.Put64(P+0xa8,1);f.OnCall=s=>{if(s=="script:5"){f.Write8(P+0x144,0);f.Set(0xb0,0);}};f.Runner.RunWorkA(f.Context(1000));Check(f.Scripts.Select(x=>x.R8).SequenceEqual(new[]{5,60})&&f.Memory.Read64(P+0xa8)==1000);});
Test("first script failure prevents second timer",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.ThrowOn="script:5";Throws<FixtureFailure>(()=>f.Runner.RunWorkA(f.Context(1000)));Check(!f.Trace.Contains("r8:1000a8")&&f.Memory.Read64(P+0xa0)==1);});
Test("second timer failure preserves first full64 stamp",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa8,1);f.ThrowOn="script:60";Throws<FixtureFailure>(()=>f.Runner.RunWorkA(f.Context(1000)));Check(f.Memory.Read64(P+0xa0)==1000&&f.Memory.Read64(P+0xa8)==1);});
Test("counter caller keeps state1 and signed saved level guards",f=>{Frame(f,18);f.Set(0x6830,1);f.Put16(N+0xd6,0xffff);f.Runner.RunWorkB(f.Context());Check(f.Read32(P+0x3a0)==602);});
Test("counter caller uses saved NPC not current index",f=>{Frame(f,18);f.Set(0x6830,1);f.Set(0x3a0,10);var c=f.Context();f.Set(0x178,2);f.Put16(N2+0xd6,1);f.Runner.RunWorkB(c);Check(f.Read32(P+0x3a0)==9);});
Test("counter link minus1 does not exit enclosing WorkB",f=>{Frame(f,18);f.Set(0x6830,1);f.Set(0x3a0,1);Check(f.Runner.Execute(New_PlayerSegment.Work4dc368To4dc640,f.Context())==New_PlayerBoundaryResult.ReachedEnd);Check(f.Read32(P+0x2fc)==uint.MaxValue&&f.Read32(P+0x8717c)==96&&f.Trace.Contains("atoi"));});
Test("counter text failure stops WorkB before elapsed store",f=>{Frame(f,18);f.Set(0x6830,1);f.Set(0x3a0,601);f.ThrowOn="text";Throws<FixtureFailure>(()=>f.Runner.RunWorkB(f.Context()));Check(f.Read32(P+0x3a0)==600&&f.Read32(P+0x8717c)==999);});
Test("counter text normal return proceeds into real status notification",f=>{Frame(f,90);f.Set(0x6830,1);f.Set(0x3a0,601);f.Runner.RunWorkB(f.Context());Check(f.TextCalls.Count==1&&f.GetTask(0xa25)==5&&f.Sent.Single().Packet[0]==0x8d);Ordered(f,"text","w4:18717c:60","send:8d");});
Test("real Lifetime reaches checker after both finite timers",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);Check(f.Life.Visit(long.MinValue)==New_PlayerVisitResult.CheckerReturned&&f.Slot==9&&f.Memory.Read64(P+0xa0)==0x8000000000000000&&f.Memory.Read64(P+0xa8)==0x8000000000000000);});
Test("real Lifetime script failure never reaches checker",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.ThrowOn="script:5";Throws<FixtureFailure>(()=>f.Life.Visit(1000));Check(f.CheckerCalls==0);});
Test("real outer gate observes script set flag10 only after second timer",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.OnCall=s=>{if(s=="script:5")f.Set(0x8720c,0x10);};Check(f.Life.Visit(1000)==New_PlayerVisitResult.Exited&&f.Memory.Read64(P+0xa8)==1000&&f.CheckerCalls==0);});
Test("real counter link write reaches mandatory offline outer boundary",f=>{Frame(f,18);f.Set(0x6830,1);f.Set(0x3a0,1);Check(f.Life.Visit(1)==New_PlayerVisitResult.Unavailable&&f.Trace.Contains("offline")&&f.Read32(P+0x8717c)==96&&f.CheckerCalls==0);});
Test("real date boundary remains mandatory after recovered leaves",f=>{f.ThrowOn="atoi";Throws<FixtureFailure>(()=>f.Life.Visit(1));Check(f.CheckerCalls==0);});
Test("counter observed strlen zero still reaches text boundary",f=>{Frame(f,18);f.Set(0x3a0,601);f.LengthResult=0;f.Leaves.Counter4e6c82(P);Check(f.TextCalls.Single().Length==0);});
Test("each timer script uses its own fresh GF observation",f=>{f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.Put64(P+0xa8,1);f.OnCall=s=>{if(s=="script:5")f.Put64(FGot,0xfed000);};f.Runner.RunWorkA(f.Context(1000));Check(f.Scripts.Select(x=>x.GF).SequenceEqual(new[]{GF,0xfed000UL}));});
Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
sealed class ReadOnlyWidthFixture(Fixture f):IExternal_PlayerSegmentStorage
{public byte Read8(ulong a)=>f.Read8(a);public ushort Read16(ulong a)=>f.Read16(a);public uint Read32(ulong a)=>f.Read32(a);public ulong Read64(ulong a)=>f.Read64(a);public void Write8(ulong a,byte v)=>f.Write8(a,v);public void Write32(ulong a,uint v)=>f.Write32(a,v);}
