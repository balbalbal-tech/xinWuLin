using System.Numerics;
using Jianxia2.Server.GS.PlayerLifetime;
using Jianxia2.Server.GS.PlayerPreCheckerBusinessLeaves;
using Jianxia2.Server.GS.PlayerScriptBridge;
using static Fixture;

int passed=0,failed=0;
void Check(bool ok,string? detail=null){if(!ok)throw new Exception(detail??"assertion failed");}
T Throws<T>(Action action) where T:Exception
{try{action();}catch(T e){return e;}throw new Exception("expected "+typeof(T).Name);}
void Test(string name,Action<Fixture> action)
{try{action(new Fixture());passed++;Console.WriteLine("PASS "+name);}catch(Exception e){failed++;Console.WriteLine($"FAIL {name}: {e}");}}
void Exact(Fixture f,params string[] expected)
{Check(f.Trace.SequenceEqual(expected),"trace: "+string.Join(" | ",f.Trace)+" expected: "+string.Join(" | ",expected));}
void Ordered(Fixture f,params string[] parts)
{int pos=-1;foreach(string p in parts){pos=f.Trace.FindIndex(pos+1,x=>x==p);Check(pos>=0,"missing/out of order "+p);}}
int Count(Fixture f,string s)=>f.Trace.Count(x=>x==s);
int Execute(Fixture f,int r8=int.MinValue,int r9=-1)=>f.Bridge.Execute4b1c86(GF,P,ScriptPath,Function,r8,r9);
void Timer(Fixture f,bool second,long time){if(second)f.Leaves.Timer4e6ea8(P,time);else f.Leaves.Timer4e6e18(P,time);}
void BothDue(Fixture f){f.Write8(P+0x144,1);f.Set(0xb0,1);f.Put64(P+0xa0,1);f.Put64(P+0xa8,1);f.Trace.Clear();}
string[] HashTrace(ulong address,int length)
{var result=new List<string>();for(int i=0;i<length;i++){result.Add($"r1:{address+(ulong)i:x}");result.Add($"r1:{address+(ulong)i:x}");}result.Add($"r1:{address+(ulong)length:x}");return result.ToArray();}
// Independent mathematical oracle: arbitrary precision modular arithmetic, not
// the production wrapping uint expression, and explicit signed-byte conversion.
uint Oracle(ReadOnlySpan<byte> input)
{
    BigInteger modulus=BigInteger.One<<32,hash=0;
    BigInteger Low(BigInteger value)=>((value%modulus)+modulus)%modulus;
    for(int i=0;i<input.Length&&input[i]!=0;i++)
    {
        int value=input[i];
        if(value>64&&value<91)value+=32;
        if(value==47)value=92;
        if(value>127)value-=256;
        BigInteger sum=Low(hash+((BigInteger)i+1)*value);
        if(sum>=2147483659L)sum-=2147483659L;
        hash=Low(-17*sum);
    }
    return (uint)hash^0x12345678u;
}
uint PathHash()=>Oracle(new byte[]{65,47,66});

// Ordered entry guards and diagnostic pointer capture. Unreached addresses are
// intentionally left unreadable so eager decoding/read-ahead cannot pass.
Test("guard player zero touches no path function or globals",f=>{
    f.Forget(ScriptPath,4);f.Forget(Function,15);f.Forget(0x1e8d2a0,8);
    Check(f.Bridge.Execute4b1c86(0,0,ScriptPath,Function,7,9)==0);
    Exact(f,"invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,ScriptPath,Function));
});
Test("guard null path precedes any function read",f=>{
    f.Forget(Function,15);Check(f.Bridge.Execute4b1c86(GF,P,0,Function,0,0)==0);
    Exact(f,"invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,0x135de3fUL,Function));
});
Test("guard empty path precedes null function and preserves nonnull path",f=>{
    f.PutBytes(ScriptPath,Array.Empty<byte>());Check(f.Bridge.Execute4b1c86(GF,P,ScriptPath,0,0,0)==0);
    Exact(f,$"r1:{ScriptPath:x}","invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,ScriptPath,0x135de3fUL));
});
Test("guard empty path never reads unreadable nonnull function",f=>{
    f.PutBytes(ScriptPath,Array.Empty<byte>());f.Forget(Function,15);Check(Execute(f)==0);
    Exact(f,$"r1:{ScriptPath:x}","invalid");Check(f.InvalidDiagnostics.Single().Function==Function);
});
Test("guard null function follows exactly one nonempty path observation",f=>{
    Check(f.Bridge.Execute4b1c86(GF,P,ScriptPath,0,0,0)==0);
    Exact(f,$"r1:{ScriptPath:x}","invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,ScriptPath,0x135de3fUL));
});
Test("guard empty function follows path and retains original pointers",f=>{
    f.PutBytes(Function,Array.Empty<byte>());Check(Execute(f)==0);
    Exact(f,$"r1:{ScriptPath:x}",$"r1:{Function:x}","invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,ScriptPath,Function));
});
Test("guard both null pointers use both null literals even without player",f=>{
    Check(f.Bridge.Execute4b1c86(0,0,0,0,int.MinValue,int.MaxValue)==0);
    Exact(f,"invalid");Check(f.InvalidDiagnostics.Single()==(3,0x135dfb0UL,0x135de3fUL,0x135de3fUL));
});
Test("guard unreadable path throws before function or diagnostic",f=>{
    f.Forget(ScriptPath,1);Check(Throws<InvalidOperationException>(()=>Execute(f)).Message.StartsWith("unknown byte"));Exact(f,$"r1:{ScriptPath:x}");
});
Test("guard unreadable function throws after path before globals",f=>{
    f.Forget(Function,1);Throws<InvalidOperationException>(()=>Execute(f));Exact(f,$"r1:{ScriptPath:x}",$"r1:{Function:x}");
});
Test("guard diagnostic failure propagates its committed prefix",f=>{
    f.ThrowOn="invalid";Throws<FixtureFailure>(()=>f.Bridge.Execute4b1c86(GF,0,0,0,0,0));
    Exact(f,"invalid");Check(f.InvalidDiagnostics.Count==1&&f.Lookups.Count==0&&f.Dispatches.Count==0);
});
Test("valid zero GF and first-byte-only function reach dispatch",f=>{
    f.Forget(Function+1,14);Check(f.Bridge.Execute4b1c86(0,P,ScriptPath,Function,int.MinValue,int.MaxValue)==17);
    Check(f.Dispatches.Single()==(0UL,P,PathHash(),Function,int.MinValue,int.MaxValue));Check(Count(f,$"r1:{Function:x}")==1);
});
Test("valid exact complete hit trace keeps two distinct hash passes",f=>{
    Check(Execute(f)==17);
    var expected=new List<string>{$"r1:{ScriptPath:x}",$"r1:{Function:x}","r8:1e8d2a0",$"r1:{ScriptPath:x}"};
    expected.AddRange(HashTrace(ScriptPath,3));expected.AddRange(new[]{$"r8:{Lua:x}","lookup","r8:1e8de60",$"w4:{LastId:x}:{PathHash():x}"});
    expected.AddRange(HashTrace(ScriptPath,3));expected.Add("dispatch:-2147483648");Exact(f,expected.ToArray());
    Check(f.Lookups.Single()==(Manager,PathHash())&&f.Dispatches.Single()==(GF,P,PathHash(),Function,int.MinValue,-1));
});
Test("lookup independently rechecks path and outer continues on empty observation",f=>{
    f.Script(ScriptPath,1,65,0,0);Check(Execute(f)==17);
    Exact(f,$"r1:{ScriptPath:x}",$"r1:{Function:x}","r8:1e8d2a0",$"r1:{ScriptPath:x}",$"r1:{ScriptPath:x}","dispatch:-2147483648");
    Check(f.Lookups.Count==0&&f.Dispatches.Single().Hash==0x12345678&&f.Peek32(LastId)==InitialLastId);
});

Test("lookup null path returns zero without manager access",f=>{Check(f.Bridge.Lookup6f648c(ulong.MaxValue,0)==0);Exact(f);});
Test("lookup empty path returns zero after just guard byte",f=>{
    f.PutBytes(ScriptPath,Array.Empty<byte>());Check(f.Bridge.Lookup6f648c(ulong.MaxValue,ScriptPath)==0);Exact(f,$"r1:{ScriptPath:x}");
});
Test("lookup unreadable guard fails without hash manager or callbacks",f=>{
    f.Forget(ScriptPath,1);Throws<InvalidOperationException>(()=>f.Bridge.Lookup6f648c(Lua,ScriptPath));Exact(f,$"r1:{ScriptPath:x}");
});
Test("lookup hit skips load vtable validation and stores only DWORD",f=>{
    f.Forget(LoadedScript,8);f.Forget(Vtable+0x20,8);f.LoadObservation=null;f.ValidationObservation=null;
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==CachedScript);
    Check(f.Loads.Count==0&&f.Validations.Count==0&&f.Peek64(LastId)==(0xaabbccdd00000000UL|PathHash()));
    var expected=new List<string>{$"r1:{ScriptPath:x}"};expected.AddRange(HashTrace(ScriptPath,3));
    expected.AddRange(new[]{$"r8:{Lua:x}","lookup","r8:1e8de60",$"w4:{LastId:x}:{PathHash():x}"});Exact(f,expected.ToArray());
});
Test("lookup miss rereads fresh manager and passes original path",f=>{
    f.LookupObservation=0;f.Script(Lua,8,Manager,FreshManager);
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript);
    Check(f.Lookups.Single()==(Manager,PathHash())&&f.Loads.Single()==(FreshManager,ScriptPath));
    Check(f.Validations.Single()==(VirtualTarget,LoadedScript)&&f.Peek32(LastId)==PathHash());
    Ordered(f,$"r8:{Lua:x}","lookup",$"r8:{Lua:x}","load",$"r8:{LoadedScript:x}",$"r8:{Vtable+0x20:x}","validate","r8:1e8de60",$"w4:{LastId:x}:{PathHash():x}");
});
Test("lookup miss sees manager changed by lookup callback",f=>{
    f.LookupObservation=0;f.OnCall=s=>{if(s=="lookup")f.Put64(Lua,FreshManager);};
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript&&f.Loads.Single().Manager==FreshManager);
});
Test("lookup load zero neither validates nor publishes LastID",f=>{
    f.LookupObservation=0;f.LoadObservation=0;Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==0);
    Check(f.Validations.Count==0&&f.Peek32(LastId)==InitialLastId&&!f.Trace.Contains("r8:1e8de60")&&f.Trace.Last()=="load");
});
Test("lookup validation zero neither publishes nor returns loaded object",f=>{
    f.LookupObservation=0;f.ValidationObservation=0;Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==0);
    Check(f.Peek32(LastId)==InitialLastId&&!f.Trace.Contains("r8:1e8de60")&&f.Trace.Last()=="validate");
});
foreach(int value in new[]{-1,int.MinValue,1,int.MaxValue})
Test("lookup nonzero validation succeeds raw "+value,f=>{
    f.LookupObservation=0;f.ValidationObservation=value;
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript&&f.Peek32(LastId)==PathHash());
});
Test("lookup virtual target zero is captured and still mandatory",f=>{
    f.LookupObservation=0;f.Put64(Vtable+0x20,0);Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript);
    Check(f.Validations.Single()==(0UL,LoadedScript));
});
Test("lookup vtable zero does not gain an invented null guard",f=>{
    f.LookupObservation=0;f.Put64(LoadedScript,0);f.Put64(0x20,VirtualTarget);
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript&&f.Validations.Single()==(VirtualTarget,LoadedScript));
});
Test("lookup lua object zero reads observed manager at address zero",f=>{
    f.Put64(0,FreshManager);Check(f.Bridge.Lookup6f648c(0,ScriptPath)==CachedScript&&f.Lookups.Single().Manager==FreshManager);
});
Test("lookup publication uses fresh LastID GOT after callback effect",f=>{
    f.Write32(Effect,0x2468ace0);f.OnCall=s=>{if(s=="lookup")f.Put64(0x1e8de60,Effect);};
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==CachedScript&&f.Peek32(Effect)==PathHash()&&f.Peek32(LastId)==InitialLastId);
});
Test("lookup retains captured loaded object despite callback observation changes",f=>{
    f.LookupObservation=0;f.OnCall=s=>{if(s=="validate"){f.LoadObservation=CachedScript;f.Put64(LoadedScript,0);}};
    Check(f.Bridge.Lookup6f648c(Lua,ScriptPath)==LoadedScript&&f.Validations.Single().Script==LoadedScript);
});
Test("lookup checked virtual slot address overflow preserves load prefix",f=>{
    f.LookupObservation=0;f.Put64(LoadedScript,ulong.MaxValue-0x10);Throws<OverflowException>(()=>f.Bridge.Lookup6f648c(Lua,ScriptPath));
    Check(f.Loads.Count==1&&f.Validations.Count==0&&f.Peek32(LastId)==InitialLastId&&f.Trace.Last()==$"r8:{LoadedScript:x}");
});

foreach(string frontier in new[]{"lookup","load","validate"})
Test("provider "+frontier+" exception preserves callback effect and stops publication",f=>{
    f.LookupObservation=frontier=="lookup"?CachedScript:0;
    f.OnCall=s=>{if(s==frontier){f.Write32(Effect,0xfeed);throw new FixtureFailure(frontier);}};
    Check(Throws<FixtureFailure>(()=>Execute(f)).Message==frontier);
    Check(f.Peek32(Effect)==0xfeed&&f.Peek32(LastId)==InitialLastId&&f.Dispatches.Count==0&&!f.Trace.Contains("r8:1e8de60"));
    Check(f.Lookups.Count==1&&f.Loads.Count==(frontier=="lookup"?0:1)&&f.Validations.Count==(frontier=="validate"?1:0));
});
foreach((ulong address,int width,string label) in new[]{(0x1e8d2a0UL,8,"Lua GOT"),(Lua,8,"manager"),(LoadedScript,8,"vtable"),(Vtable+0x20,8,"virtual target"),(0x1e8de60UL,8,"LastID GOT")})
Test("read frontier "+label+" failure stops exact reached prefix",f=>{
    f.LookupObservation=0;f.ThrowReadAt=(address,width);Throws<FixtureFailure>(()=>Execute(f));
    Check(f.Trace.Last()==$"r{width}:{address:x}"&&f.Peek32(LastId)==InitialLastId&&f.Dispatches.Count==0);
    Check(f.Lookups.Count==(address==0x1e8d2a0UL||address==Lua?0:1));
    Check(f.Validations.Count==(address==0x1e8de60UL?1:0));
});
Test("fresh manager read failure after miss retains lookup prefix",f=>{
    f.LookupObservation=0;f.OnCall=s=>{if(s=="lookup")f.Forget(Lua,8);};Throws<InvalidOperationException>(()=>Execute(f));
    Check(Count(f,$"r8:{Lua:x}")==2&&f.Loads.Count==0&&f.Peek32(LastId)==InitialLastId);
});
Test("LastID write failure occurs after successful lookup before second hash",f=>{
    f.ThrowWrite32At=LastId;Throws<FixtureFailure>(()=>Execute(f));
    Check(f.Peek32(LastId)==InitialLastId&&f.Dispatches.Count==0&&Count(f,$"r1:{ScriptPath:x}")==4&&f.Trace.Last()==$"w4:{LastId:x}:{PathHash():x}");
});
Test("unknown Lua GOT is failure rather than fabricated empty manager",f=>{
    f.Forget(0x1e8d2a0,8);Throws<InvalidOperationException>(()=>Execute(f));
    Exact(f,$"r1:{ScriptPath:x}",$"r1:{Function:x}","r8:1e8d2a0");
});
Test("unknown first hash body byte is not empty script",f=>{
    f.PutBytes(ScriptPath,new byte[]{65},false);f.Forget(ScriptPath+1,3);Throws<InvalidOperationException>(()=>Execute(f));
    Check(f.Lookups.Count==0&&f.Peek32(LastId)==InitialLastId&&f.Trace.Last()==$"r1:{ScriptPath+1:x}");
});
foreach(string missing in new[]{"lookup","load","validation","dispatch","invalid diagnostic","zero diagnostic"})
Test("mandatory external observation missing "+missing,f=>{
    if(missing=="lookup")f.LookupObservation=null;
    if(missing=="load"){f.LookupObservation=0;f.LoadObservation=null;}
    if(missing=="validation"){f.LookupObservation=0;f.ValidationObservation=null;}
    if(missing=="dispatch")f.DispatchObservation=null;
    if(missing=="invalid diagnostic")f.InvalidDiagnosticProvided=false;
    if(missing=="zero diagnostic"){f.DispatchObservation=0;f.ZeroDiagnosticProvided=false;}
    var e=Throws<FixtureFailure>(()=>{if(missing=="invalid diagnostic")f.Bridge.Execute4b1c86(GF,0,0,0,0,0);else Execute(f);});
    Check(e.Message=="unprovided "+missing);
});

// The lookup return is explicitly discarded. Its side effects and first hash
// remain distinct from the independently observed second hash/dispatch arguments.
foreach(string stage in new[]{"hit","load-zero","validation-zero","validation-negative"})
Test("second hash observes path mutation after "+stage,f=>{
    if(stage!="hit")f.LookupObservation=0;
    if(stage=="load-zero")f.LoadObservation=0;
    if(stage=="validation-zero")f.ValidationObservation=0;
    if(stage=="validation-negative")f.ValidationObservation=-7;
    string mutate=stage=="hit"?"lookup":stage=="load-zero"?"load":"validate";
    f.OnCall=s=>{if(s==mutate)f.PutAscii(ScriptPath,"Z");};Check(Execute(f)==17);
    Check(f.Lookups.Single().Hash==PathHash()&&f.Dispatches.Single().Hash==Oracle(new byte[]{90}));
    Check(f.Peek32(LastId)==(stage=="hit"||stage=="validation-negative"?PathHash():InitialLastId));
    Check(Count(f,$"r1:{ScriptPath:x}")==6);
});
Test("second hash occurs after successful LastID store not before",f=>{
    f.OnRead=(a,w)=>{if(a==ScriptPath&&w==1&&f.Peek32(LastId)!=InitialLastId)f.PutAscii(ScriptPath,"Q");};
    Check(Execute(f)==17&&f.Lookups.Single().Hash==PathHash()&&f.Dispatches.Single().Hash==Oracle(new byte[]{81}));
});
Test("lookup0 still reaches second hash failure instead of early return",f=>{
    f.LookupObservation=0;f.LoadObservation=0;f.OnCall=s=>{if(s=="load")f.Forget(ScriptPath,1);};
    Throws<InvalidOperationException>(()=>Execute(f));Check(f.Dispatches.Count==0&&f.Trace.Last()==$"r1:{ScriptPath:x}"&&f.Peek32(LastId)==InitialLastId);
});
Test("second hash failure retains published first LastID and callback effect",f=>{
    f.OnCall=s=>{if(s=="lookup"){f.Forget(ScriptPath,1);f.Write32(Effect,71);}};
    Throws<InvalidOperationException>(()=>Execute(f));Check(f.Peek32(LastId)==PathHash()&&f.Peek32(Effect)==71&&f.Dispatches.Count==0);
    Ordered(f,"lookup",$"w4:{LastId:x}:{PathHash():x}",$"r1:{ScriptPath:x}");
});
foreach(int result in new[]{1,-1,int.MinValue,int.MaxValue,unchecked((int)0x87654321)})
Test("dispatch returns raw nonzero int unchanged "+result,f=>{
    f.DispatchObservation=result;Check(Execute(f,unchecked((int)0x87654321),unchecked((int)0xfedcba98))==result);
    Check(f.Dispatches.Single()==(GF,P,PathHash(),Function,unchecked((int)0x87654321),unchecked((int)0xfedcba98))&&f.ZeroDiagnostics.Count==0);
});
Test("dispatch zero logs exact captured hash pointers and returns saved zero",f=>{
    f.DispatchObservation=0;f.OnCall=s=>{if(s=="zero")f.DispatchObservation=123;};Check(Execute(f)==0);
    Check(f.ZeroDiagnostics.Single()==(3,0x135dff8UL,PathHash(),ScriptPath,Function));
    Ordered(f,"dispatch:-2147483648","zero");Check(f.Trace.Last()=="zero"&&f.Peek32(LastId)==PathHash());
});
Test("dispatch zero diagnostic keeps second hash despite dispatch path mutation",f=>{
    f.DispatchObservation=0;f.OnCall=s=>{if(s=="lookup")f.PutAscii(ScriptPath,"Z");if(s=="dispatch:-2147483648")f.PutAscii(ScriptPath,"Q");};
    Check(Execute(f)==0&&f.ZeroDiagnostics.Single()==(3,0x135dff8UL,Oracle(new byte[]{90}),ScriptPath,Function));
});
Test("dispatch exception retains LastID and prevents zero diagnostic",f=>{
    f.OnCall=s=>{if(s=="dispatch:-2147483648"){f.Write32(Effect,12);throw new FixtureFailure("dispatch-prefix");}};
    Check(Throws<FixtureFailure>(()=>Execute(f)).Message=="dispatch-prefix");
    Check(f.Peek32(LastId)==PathHash()&&f.Peek32(Effect)==12&&f.ZeroDiagnostics.Count==0&&f.Dispatches.Count==1);
});
Test("zero diagnostic exception retains LastID and dispatch prefix",f=>{
    f.DispatchObservation=0;f.ThrowOn="zero";Throws<FixtureFailure>(()=>Execute(f));
    Check(f.Peek32(LastId)==PathHash()&&f.Dispatches.Count==1&&f.ZeroDiagnostics.Count==1&&f.Trace.Last()=="zero");
});

Test("hash empty input uses one condition observation and source xor seed",f=>{
    f.PutBytes(ScriptPath,Array.Empty<byte>());Check(f.Bridge.HashF5680b(ScriptPath)==0x12345678);Exact(f,$"r1:{ScriptPath:x}");
});
Test("hash raw null address is an observed byte address without null guard",f=>{
    f.PutBytes(0,new byte[]{65});Check(f.Bridge.HashF5680b(0)==0xedcbaff7);Exact(f,"r1:0","r1:0","r1:1");
});
Test("hash condition and body are distinct mutable observations",f=>{
    f.PutAscii(ScriptPath,"A");f.Script(ScriptPath,1,65,90);
    Check(f.Bridge.HashF5680b(ScriptPath)==Oracle(new byte[]{90}));Exact(f,HashTrace(ScriptPath,1));
});
Test("hash body zero contributes zero but does not terminate loop",f=>{
    f.PutAscii(ScriptPath,"AB");f.Script(ScriptPath,1,65,0);
    uint expected=0; // Oracle input cannot encode a nonterminating zero body.
    BigInteger sum=2*98;expected=(uint)((((BigInteger)(-17)*sum)%(BigInteger.One<<32)+(BigInteger.One<<32))%(BigInteger.One<<32))^0x12345678u;
    Check(f.Bridge.HashF5680b(ScriptPath)==expected);Exact(f,HashTrace(ScriptPath,2));
});
Test("hash zero condition never reads body even if second byte observation nonzero",f=>{
    f.Script(ScriptPath,1,0,65);Check(f.Bridge.HashF5680b(ScriptPath)==0x12345678);Exact(f,$"r1:{ScriptPath:x}");
    Check(f.Read8(ScriptPath)==65);
});
Test("hash independent oracle agrees all 255 nonzero single bytes",f=>{
    for(int value=1;value<256;value++){var input=new[]{(byte)value};f.PutBytes(ScriptPath,input);Check(f.Bridge.HashF5680b(ScriptPath)==Oracle(input),"byte "+value);}
});
Test("hash signed high bytes fixed source vectors",f=>{
    foreach(var vector in new[]{(new byte[]{128},0x92345f43u),(new byte[]{255},0x923456b4u),(new byte[]{1,127,128,129,254,255},0xf814e803u)})
    {f.PutBytes(ScriptPath,vector.Item1);Check(f.Bridge.HashF5680b(ScriptPath)==vector.Item2&&Oracle(vector.Item1)==vector.Item2);}
});
Test("hash ASCII case slash normalization only and exact fixed values",f=>{
    foreach(var vector in new[]{("A",0xedcbaff7u),("a",0xedcbaff7u),("/",0xedcbaf9cu),("\\",0xedcbaf9cu),("A/B",0xedcd3c89u),("Z[az`/@",0xaa9afed6u)})
    {f.PutAscii(ScriptPath,vector.Item1);Check(f.Bridge.HashF5680b(ScriptPath)==vector.Item2);}
    f.PutAscii(ScriptPath,"A/B");uint first=f.Bridge.HashF5680b(ScriptPath);f.PutAscii(ScriptPath,@"a\b");Check(f.Bridge.HashF5680b(ScriptPath)==first);
});
Test("hash stops at first NUL without reading unknown suffix",f=>{
    f.PutBytes(ScriptPath,new byte[]{65,0,255});f.Forget(ScriptPath+2,2);Check(f.Bridge.HashF5680b(ScriptPath)==0xedcbaff7);Exact(f,HashTrace(ScriptPath,1));
});
foreach(int length in new[]{259,260,1024,4096})
Test("hash no source 259 byte cap length "+length,f=>{
    byte[] input=Enumerable.Range(0,length).Select(i=>(byte)(i%255+1)).ToArray();f.PutBytes(ScriptPath,input);
    Check(f.Bridge.HashF5680b(ScriptPath)==Oracle(input));Exact(f,HashTrace(ScriptPath,length));
});
Test("hash arbitrary precision oracle randomized stable byte corpus",f=>{
    uint state=0xc001d00d;
    for(int example=0;example<120;example++)
    {
        int length=(example*47)%601;var input=new byte[length];
        for(int i=0;i<length;i++){state=unchecked(state*1664525u+1013904223u);input[i]=(byte)(state%255+1);}
        f.PutBytes(ScriptPath,input);Check(f.Bridge.HashF5680b(ScriptPath)==Oracle(input),"corpus "+example);
    }
});
Test("hash NEW budget zero allows empty input",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,0);f.PutBytes(ScriptPath,Array.Empty<byte>());
    Check(bridge.HashF5680b(ScriptPath)==0x12345678);Exact(f,$"r1:{ScriptPath:x}");
});
Test("hash NEW budget exhaustion reads condition before rejecting body",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,1);f.PutAscii(ScriptPath,"AB");
    var e=Throws<New_PlayerScriptHashBudgetExceededException>(()=>bridge.HashF5680b(ScriptPath));
    Check(e.Message=="NEW script hash body-iteration budget 1 exhausted.");
    Exact(f,$"r1:{ScriptPath:x}",$"r1:{ScriptPath:x}",$"r1:{ScriptPath+1:x}");
});
Test("hash NEW budget zero nonempty still observes exactly one condition",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,0);Throws<New_PlayerScriptHashBudgetExceededException>(()=>bridge.HashF5680b(ScriptPath));Exact(f,$"r1:{ScriptPath:x}");
});
Test("hash NEW exhausted budget gives reached condition provider failure priority",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,1);f.PutAscii(ScriptPath,"A");f.Forget(ScriptPath+1,1);
    Check(Throws<InvalidOperationException>(()=>bridge.HashF5680b(ScriptPath)).Message.StartsWith("unknown byte"));
    Exact(f,$"r1:{ScriptPath:x}",$"r1:{ScriptPath:x}",$"r1:{ScriptPath+1:x}");
});
Test("hash NEW budget is per hash not shared across bridge passes or calls",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,1);f.PutAscii(ScriptPath,"A");
    for(int i=0;i<2;i++)Check(bridge.Execute4b1c86(GF,P,ScriptPath,Function,5,0)==17);
    Check(f.Lookups.Count==2&&f.Dispatches.Count==2&&Count(f,$"r1:{ScriptPath:x}")==12);
});
Test("hash NEW second pass budget failure retains first LastID",f=>{
    var bridge=new Recovered_PlayerScriptBridge(f.Memory,f,1);f.PutAscii(ScriptPath,"A");f.OnCall=s=>{if(s=="lookup")f.PutAscii(ScriptPath,"AB");};
    Throws<New_PlayerScriptHashBudgetExceededException>(()=>bridge.Execute4b1c86(GF,P,ScriptPath,Function,5,0));
    Check(f.Peek32(LastId)==0xedcbaff7&&f.Dispatches.Count==0&&Count(f,$"r1:{ScriptPath+1:x}")==2);
    Check(f.Trace.TakeLast(3).SequenceEqual(new[]{$"r1:{ScriptPath:x}",$"r1:{ScriptPath:x}",$"r1:{ScriptPath+1:x}"}));
});
Test("hash reached body provider exception occurs after condition prefix",f=>{
    int reads=0;f.OnRead=(a,w)=>{if(a==ScriptPath&&w==1&&++reads==2)throw new FixtureFailure("body");};
    Check(Throws<FixtureFailure>(()=>f.Bridge.HashF5680b(ScriptPath)).Message=="body");Exact(f,$"r1:{ScriptPath:x}",$"r1:{ScriptPath:x}");
});
Test("hash NEW address overflow is explicit without wrapped address read",f=>{
    f.PutBytes(ulong.MaxValue-1,new byte[]{65},false);Throws<OverflowException>(()=>f.Bridge.HashF5680b(ulong.MaxValue-1));
    Exact(f,$"r1:{ulong.MaxValue-1:x}",$"r1:{ulong.MaxValue-1:x}");
});

Test("mandatory bridge memory calls and adapter reject null",f=>{
    Throws<ArgumentNullException>(()=>new Recovered_PlayerScriptBridge(null!,f,1));
    Throws<ArgumentNullException>(()=>new Recovered_PlayerScriptBridge(f.Memory,null!,1));
    Throws<ArgumentNullException>(()=>new New_PlayerScriptCallAdapter(null!));
});
Test("composition shares actual task configuration BusinessMemory segment owners",f=>{
    Check(ReferenceEquals(f.Composition.Memory,f.BusinessMemory)&&ReferenceEquals(f.Composition.SegmentMemory,f.Memory));
    Check(ReferenceEquals(f.Composition.Bridge,f.Bridge)&&ReferenceEquals(f.Memory.Task,f.Task)&&ReferenceEquals(f.Memory.Configuration,f.Configuration));
    f.SetTask(20,41);Check(f.Memory.Read32(P+0x68f8+20*4)==41);f.BusinessMemory.Write32(P+0x68f8+20*4,52);Check(f.GetTask(20)==52);
    f.BusinessMemory.Write64(P+0xa0,0x8765432112345678);Check(f.Memory.Read64(P+0xa0)==0x8765432112345678&&f.Memory.Read32(P+0xa0)==0x12345678&&f.Memory.Read16(P+0xa4)==0x4321);
});
foreach(bool second in new[]{false,true})
{
    string tag=second?"timerA8":"timerA0";ulong offset=second?0xa8UL:0xa0UL;
    ulong path=second?0x1363c7cUL:0x1363cadUL,function=second?0x1363ccbUL:0x1363ca2UL;
    int argument=second?60:5,threshold=second?59:4;
    byte[] pathBytes=System.Text.Encoding.ASCII.GetBytes(second?@"\script\global\mate.lua":@"\script\item\standin_doll.lua");
    Test(tag+" first zero stores full64 without any bridge access",f=>{
        f.Forget(0x1e8d2a0,8);Timer(f,second,unchecked((long)0x8123456789abcdef));
        Exact(f,$"r8:{P+offset:x}",$"w8:{P+offset:x}:8123456789abcdef");Check(f.Peek64(P+offset)==0x8123456789abcdef&&f.Dispatches.Count==0);
    });
    Test(tag+" threshold equality does not access script resources",f=>{
        f.Put64(P+offset,10);f.Forget(path,pathBytes.Length+1);Timer(f,second,10+threshold);
        Exact(f,$"r8:{P+offset:x}",$"r8:{P+offset:x}");Check(f.Peek64(P+offset)==10);
    });
    Test(tag+" normal bridge zero still stores supplied full64 T",f=>{
        f.Put64(P+offset,1);f.DispatchObservation=0;long time=0x123456789;
        Timer(f,second,time);Check(f.Peek64(P+offset)==(ulong)time&&f.Dispatches.Single()==(GF,P,Oracle(pathBytes),function,argument,0));
        Check(f.ZeroDiagnostics.Single()==(3,0x135dff8UL,Oracle(pathBytes),path,function));
        Ordered(f,$"dispatch:{argument}","zero",$"w8:{P+offset:x}:123456789");
    });
    Test(tag+" negative bridge return is ignored before full64 stamp",f=>{
        f.Put64(P+offset,1);f.DispatchObservation=int.MinValue;Timer(f,second,0x123456789);
        Check(f.Peek64(P+offset)==0x123456789&&f.Dispatches.Single().R8==argument&&f.ZeroDiagnostics.Count==0);
    });
    Test(tag+" diagnostic failure retains LastID but prevents wrapper stamp",f=>{
        f.Put64(P+offset,1);f.DispatchObservation=0;f.ThrowOn="zero";Throws<FixtureFailure>(()=>Timer(f,second,0x123456789));
        Check(f.Peek32(LastId)==Oracle(pathBytes)&&f.Peek64(P+offset)==1&&!f.Trace.Any(x=>x.StartsWith($"w8:{P+offset:x}:")));
    });
    Test(tag+" dispatch exception retains script side effect without stamp",f=>{
        f.Put64(P+offset,1);f.OnCall=s=>{if(s==$"dispatch:{argument}"){f.Write64(P+offset,777);throw new FixtureFailure("timer dispatch");}};
        Throws<FixtureFailure>(()=>Timer(f,second,0x123456789));Check(f.Peek32(LastId)==Oracle(pathBytes)&&f.Peek64(P+offset)==777);
    });
    Test(tag+" normal dispatch stamp mutation is overwritten by captured T",f=>{
        f.Put64(P+offset,1);f.OnCall=s=>{if(s==$"dispatch:{argument}")f.Write64(P+offset,777);};Timer(f,second,0x123456789);
        Check(f.Peek64(P+offset)==0x123456789);
    });
    Test(tag+" failed postbridge stamp retains completed dispatch and LastID",f=>{
        f.Put64(P+offset,1);f.ThrowWrite64At=P+offset;Throws<FixtureFailure>(()=>Timer(f,second,0x123456789));
        Check(f.Peek64(P+offset)==1&&f.Dispatches.Count==1&&f.Peek32(LastId)==Oracle(pathBytes));
    });
    Test(tag+" signed wrapping elapsed still enters real bridge",f=>{
        f.Put64(P+offset,unchecked((ulong)(long.MaxValue-100)));Timer(f,second,long.MinValue);
        Check(f.Dispatches.Count==1&&f.Peek64(P+offset)==0x8000000000000000);
    });
}
Test("real WorkA outer byte zero reaches neither timer nor bridge",f=>{
    f.Runner.RunWorkA(f.Context(1000));Check(!f.Trace.Contains("r8:1000a0")&&!f.Trace.Contains("r8:1000a8")&&f.Dispatches.Count==0);
});
Test("real WorkA dword zero skips first bridge but runs second",f=>{
    f.Write8(P+0x144,1);f.Put64(P+0xa8,1);f.Runner.RunWorkA(f.Context(1000));
    Check(f.Dispatches.Single().R8==60&&f.Peek64(P+0xa0)==0&&f.Peek64(P+0xa8)==1000);
});
Test("real WorkA normal bridge zero continues both exact source timers",f=>{
    BothDue(f);f.DispatchObservation=0;f.Runner.RunWorkA(f.Context(0x123456789));
    Check(f.Dispatches.Select(x=>x.R8).SequenceEqual(new[]{5,60})&&f.ZeroDiagnostics.Count==2);
    Check(f.Dispatches[0].Function==0x1363ca2&&f.Dispatches[1].Function==0x1363ccb&&f.Dispatches.All(x=>x.R9==0&&x.Player==P&&x.GF==GF));
    Check(f.Peek64(P+0xa0)==0x123456789&&f.Peek64(P+0xa8)==0x123456789);
});
Test("real WorkA first bridge exception retains LastID and prevents later timer",f=>{
    BothDue(f);f.ThrowOn="dispatch:5";Throws<FixtureFailure>(()=>f.Runner.RunWorkA(f.Context(0x123456789)));
    Check(f.Dispatches.Count==1&&f.Peek32(LastId)==Oracle(System.Text.Encoding.ASCII.GetBytes(@"\script\item\standin_doll.lua")));
    Check(f.Peek64(P+0xa0)==1&&f.Peek64(P+0xa8)==1&&!f.Trace.Contains("r8:1000a8"));
});
Test("real WorkA first zero diagnostic exception prevents later timer",f=>{
    BothDue(f);f.DispatchObservation=0;f.ThrowOn="zero";Throws<FixtureFailure>(()=>f.Runner.RunWorkA(f.Context(1000)));
    Check(f.Dispatches.Count==1&&f.Peek64(P+0xa0)==1&&f.Peek64(P+0xa8)==1&&!f.Trace.Contains("r8:1000a8"));
});
Test("real WorkA second bridge failure preserves first full64 timer stamp",f=>{
    BothDue(f);f.ThrowOn="dispatch:60";Throws<FixtureFailure>(()=>f.Runner.RunWorkA(f.Context(0x123456789)));
    Check(f.Peek64(P+0xa0)==0x123456789&&f.Peek64(P+0xa8)==1&&f.Dispatches.Count==2);
    Check(f.Peek32(LastId)==Oracle(System.Text.Encoding.ASCII.GetBytes(@"\script\global\mate.lua")));
});
Test("real WorkA does not recheck outer byte or dword after first bridge",f=>{
    BothDue(f);f.OnCall=s=>{if(s=="dispatch:5"){f.Write8(P+0x144,0);f.Set(0xb0,0);}};
    f.Runner.RunWorkA(f.Context(1000));Check(f.Dispatches.Select(x=>x.R8).SequenceEqual(new[]{5,60})&&f.Peek64(P+0xa8)==1000);
});
Test("real timers each reread GF and Lua objects after prior dispatch",f=>{
    BothDue(f);f.OnCall=s=>{if(s=="dispatch:5"){f.Put64(FGot,0xfed000);f.Put64(0x1e8d2a0,Effect);f.Put64(Effect,FreshManager);}};
    f.Runner.RunWorkA(f.Context(1000));Check(f.Dispatches.Select(x=>x.GF).SequenceEqual(new[]{GF,0xfed000UL}));
    Check(f.Lookups.Select(x=>x.Manager).SequenceEqual(new[]{Manager,FreshManager}));
});
Test("real Lifetime normal bridge zero reaches actual checker",f=>{
    BothDue(f);f.DispatchObservation=0;Check(f.Life.Visit(0x123456789)==New_PlayerVisitResult.CheckerReturned);
    Check(f.CheckerCalls==1&&f.Slot==9&&f.Dispatches.Count==2&&f.Peek64(P+0xa0)==0x123456789&&f.Peek64(P+0xa8)==0x123456789);
    Ordered(f,"dispatch:5","dispatch:60","checker");
});
Test("real Lifetime exception prevents second timer WorkB and checker",f=>{
    BothDue(f);f.ThrowOn="dispatch:5";Throws<FixtureFailure>(()=>f.Life.Visit(1000));
    Check(f.CheckerCalls==0&&f.Peek64(P+0xa0)==1&&f.Peek64(P+0xa8)==1&&f.Peek32(P+0x8717c)==999);
});
Test("real Lifetime original flag10 outer gate occurs after both timers",f=>{
    BothDue(f);f.OnCall=s=>{if(s=="dispatch:5")f.Set(0x8720c,0x10);};Check(f.Life.Visit(1000)==New_PlayerVisitResult.Exited);
    Check(f.Dispatches.Count==2&&f.Peek64(P+0xa0)==1000&&f.Peek64(P+0xa8)==1000&&f.CheckerCalls==0&&f.Peek32(P+0x8717c)==999);
});
Test("real Lifetime bridge link mutation reaches mandatory offline outer boundary",f=>{
    BothDue(f);f.OnCall=s=>{if(s=="dispatch:5")f.Set(0x2fc,-1);};Check(f.Life.Visit(1000)==New_PlayerVisitResult.Unavailable);
    Check(f.Dispatches.Count==2&&f.Trace.Contains("offline")&&f.CheckerCalls==0&&f.Peek64(P+0xa8)==1000);
});
Test("real Lifetime later date provider remains mandatory after script bridge",f=>{
    BothDue(f);f.ThrowOn="atoi";Throws<FixtureFailure>(()=>f.Life.Visit(1000));
    Check(f.Dispatches.Count==2&&f.Peek64(P+0xa0)==1000&&f.Peek64(P+0xa8)==1000&&f.CheckerCalls==0);
});
Console.WriteLine($"RESULT {passed} passed, {failed} failed");return failed==0?0:1;
