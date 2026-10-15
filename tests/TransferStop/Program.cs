using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool ok){if(!ok)throw new Exception("transfer_stop_contract");checks++;}
Recovered_TransferStopOutcome Run(Spy s)=>new Recovered_PlayerTransferStop(s,s,s).RunAt640ded(Spy.N);
void Fail(Spy s){try{Run(s);throw new Exception("expected missing provider");}catch(NotSupportedException){}}
foreach(uint action in new uint[]{5,6,20})
{
 var s=new Spy();s.W[Spy.N+0x140]=action;
 Check(Run(s)==Recovered_TransferStopOutcome.GateRejected);Check(s.Trace.Count==0);Check(s.W[Spy.N+0x18b0]==17);
}
var x=new Spy();x.W[Spy.N+0x1448]=0x04000000;x.W.Remove(Spy.N+0x140);
Check(Run(x)==Recovered_TransferStopOutcome.GateRejected);Check(x.Trace.Count==0);
x=new();Check(Run(x)==Recovered_TransferStopOutcome.Case13Returned);
Check(x.Trace.SequenceEqual(new[]{"frame","write18e4","write18d8","pool","companion","write18b0","write18c4","action0"}));
Check(x.W[Spy.N+0x18e4]==41 && x.W[Spy.N+0x18d8]==42);
Check(x.W[Spy.N+0x144c]==111 && x.W[Spy.N+0x12f0]==222 && x.W[Spy.N+0x1320]==333 && x.W[Spy.N+0x1c0+0x99*4]==444);
// Spy action does not claim a real stop; a normally returning action27-like
// provider is intentionally not converted to an idle/route cancellation receipt.
Check(x.W[Spy.N+0x140]==1);
x=new(){StopAt="companion"};Fail(x);Check(x.W[Spy.N+0x18e4]==41&&x.W[Spy.N+0x18d8]==42);Check(x.W[Spy.N+0x18b0]==17&&x.W[Spy.N+0x18c4]==18);
x=new(){StopAt="action0"};Fail(x);Check(x.W[Spy.N+0x18b0]==0&&x.W[Spy.N+0x18c4]==0);Check(x.Trace.Last()=="action0");
x=new(){StopAt="pool"};Fail(x);Check(x.Trace.Last()=="pool"&&x.W[Spy.N+0x18d8]==42&&x.W[Spy.N+0x18b0]==17);
x=new(){StopAt="frame"};Fail(x);Check(x.W[Spy.N+0x18e4]==91&&x.W[Spy.N+0x18d8]==92);
x=new(){StopAt="readGlobalFrame"};Fail(x);Check(x.W[Spy.N+0x18e4]==41&&x.W[Spy.N+0x18d8]==92);
x=new(){StopAt="write18c4"};Fail(x);Check(x.W[Spy.N+0x18b0]==0&&x.W[Spy.N+0x18c4]==18&&!x.Trace.Contains("action0"));
x=new();x.W[Spy.N+0x13c]=0;Run(x);Check(!x.Trace.Contains("pool"));
x=new();x.W[Spy.N+0x140]=27;Check(Run(x)==Recovered_TransferStopOutcome.Case13Returned&&x.W[Spy.N+0x140]==27);
Console.WriteLine($"PASS {checks} transfer-stop shell checks; spy providers only, no Host/GS execution");
sealed class Spy:IExternal_PlayerCallbackMemory,IExternal_PlayerCallbackBoundaries,IExternal_PlayerTransferStop
{
 public const ulong N=0x300000,G=0x600000;public string? StopAt;public List<string> Trace=new();
 public Dictionary<ulong,uint> W=new(){{N+0x1448,0},{N+0x140,1},{N+0x13c,7},{N+0x18b0,17},{N+0x18c4,18},{N+0x18e4,91},{N+0x18d8,92},{G+0x1c,42},{N+0x144c,111},{N+0x12f0,222},{N+0x1320,333},{N+0x1c0+0x99*4,444}};
 void Mark(string name){Trace.Add(name);if(StopAt==name)throw new NotSupportedException(name);}
 public uint Read32(ulong a){if(a==G+0x1c&&StopAt=="readGlobalFrame")throw new NotSupportedException();return W[a];}
 public ulong Read64(ulong a)=>a switch{0x1e8df68=>0x500000,0x1e8e4c8=>G,G+0x12a9e0=>0x800000,_=>throw new NotSupportedException()};
 public void Write32(ulong a,uint v){Mark("write"+(a-N).ToString("x"));W[a]=v;}
 public uint ReadFrame4d4a8a(ulong owner){if(owner!=0x500000)throw new Exception();Mark("frame");return 41;}
 public ulong ResolvePlayer4d4f3c(ulong pool,int index){if(pool!=0x800000||index!=7)throw new Exception();Mark("pool");return 0;}
 public void RunCompanionPrefix5b628a(ulong n){if(n!=N)throw new Exception();Mark("companion");}
 public void InstallActionZero5aaec6(ulong n){if(n!=N)throw new Exception();Mark("action0");}
 public ulong ResolveNpc4bb42e(ulong p,int i)=>throw new NotSupportedException();
 public void LogF6029c(int l,ulong f,ulong p,ulong n)=>throw new NotSupportedException();
}
