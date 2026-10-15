using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool ok){if(!ok)throw new Exception("action_zero_contract");checks++;}
void Fail(Action run){try{run();throw new Exception("expected boundary");}catch(NotSupportedException){}}
foreach(uint old in new uint[]{0,1})
{
 var s=new Spy(old);var leaf=new Recovered_NpcActionZero(s,s);var receipt=leaf.InstallAt5aaec6(Spy.N);
 Check(receipt is not null);Check(s.Trace.SequenceEqual(new[]{"action","readCallback","callback","readAdjustment","adjustment","flag158"}));
 Check(s.D[Spy.N+0x140]==0&&s.Q[Spy.N+0x148]==0x5bc85e&&s.Q[Spy.N+0x150]==0&&s.B[Spy.N+0x158]==1);
 Check(!leaf.TryConsumeCompletion(new Recovered_NpcActionZero.Completion(Spy.N),Spy.N));
 Check(!leaf.TryConsumeCompletion(receipt,Spy.N+1));Check(leaf.TryConsumeCompletion(receipt,Spy.N));Check(!leaf.TryConsumeCompletion(receipt,Spy.N));
 Check(s.D[Spy.N+0x12f0]==11&&s.D[Spy.N+0x1320]==12&&s.D[Spy.N+0x144c]==13&&s.D[Spy.N+0x1c0+0x99*4]==14);
}
var m=new Spy(27);var a=new Recovered_NpcActionZero(m,m);Check(a.InstallAt5aaec6(Spy.N) is null);Check(m.Trace.SequenceEqual(new[]{"check27"})&&m.D[Spy.N+0x140]==27);
m=new Spy(27){Check27=1};a=new(m,m);Fail(()=>a.InstallAt5aaec6(Spy.N));Check(m.Trace.SequenceEqual(new[]{"check27","leave27"}));
m=new Spy(27){Check27=1,Change27ToIdle=true};a=new(m,m);Check(a.InstallAt5aaec6(Spy.N) is not null&&m.Trace[0]=="check27"&&m.Trace[1]=="leave27");
foreach(uint old in new uint[]{7,21,9}){m=new(old);a=new(m,m);Fail(()=>a.InstallAt5aaec6(Spy.N));Check(m.Trace.Count==0&&m.D[Spy.N+0x140]==old);}
m=new(1);m.D[Spy.C2]=5;a=new(m,m);Check(a.InstallAt5aaec6(Spy.N) is not null);Check(m.D[Spy.C2]==4&&m.Trace.TakeLast(2).SequenceEqual(new[]{"setter","flag158"}));
m=new(1){Failure="setter"};m.D[Spy.C2]=5;a=new(m,m);Fail(()=>a.InstallAt5aaec6(Spy.N));Check(m.D[Spy.N+0x140]==0&&m.Q[Spy.N+0x148]==0x5bc85e&&m.B[Spy.N+0x158]==0&&m.D[Spy.C2]==5);
m=new(1){Failure="readAdjustment"};a=new(m,m);Fail(()=>a.InstallAt5aaec6(Spy.N));Check(m.D[Spy.N+0x140]==0&&m.Q[Spy.N+0x148]==0x5bc85e&&m.Q[Spy.N+0x150]==88&&m.B[Spy.N+0x158]==0);
m=new(1){Failure="flag158"};a=new(m,m);Fail(()=>a.InstallAt5aaec6(Spy.N));Check(m.Q[Spy.N+0x150]==0&&m.B[Spy.N+0x158]==0);
m=new(1);a=new(m,m);var first=a.InstallAt5aaec6(Spy.N);var other=new Recovered_NpcActionZero(m,m);Check(!other.TryConsumeCompletion(first,Spy.N));m.D[Spy.N+0x140]=27;Check(a.InstallAt5aaec6(Spy.N) is null&&!a.TryConsumeCompletion(first,Spy.N));
m=new(1);a=new(m,m);first=a.InstallAt5aaec6(Spy.N);m.Failure="readCallback";Fail(()=>a.InstallAt5aaec6(Spy.N));Check(!a.TryConsumeCompletion(first,Spy.N));
Console.WriteLine($"PASS {checks} action-zero source-order/capability checks; explicit memory/business spies, no Host");
sealed class Spy:IExternal_NpcActionZeroMemory,IExternal_NpcActionZeroBusiness
{
 public const ulong N=0x300000,C2=N+0x1c0+0xc2*4;public string? Failure;public int Check27;public bool Change27ToIdle;
 public List<string> Trace=new();public Dictionary<ulong,uint>D;public Dictionary<ulong,ulong> Q=new(){{N+0x148,77},{N+0x150,88}};public Dictionary<ulong,byte>B=new(){{N+0x158,0}};
 public Spy(uint action){D=new(){{N+0x140,action},{C2,0},{N+0x12f0,11},{N+0x1320,12},{N+0x144c,13},{N+0x1c0+0x99*4,14}};}
 void Mark(string s){Trace.Add(s);if(Failure==s)throw new NotSupportedException(s);}
 public uint Read32(ulong p)=>D[p];public ulong Read64(ulong p){if(p==0x1c225c0){Mark("readCallback");return 0x5bc85e;}if(p==0x1c225c8){Mark("readAdjustment");return 0;}return Q[p];}
 public void Write32(ulong p,uint v){if(p!=N+0x140)throw new Exception();Mark("action");D[p]=v;}
 public void Write64(ulong p,ulong v){Mark(p==N+0x148?"callback":"adjustment");Q[p]=v;}
 public void Write8(ulong p,byte v){if(p!=N+0x158||v!=1)throw new Exception();Mark("flag158");B[p]=v;}
 public int CheckAction27_5cf304(ulong n,int zero){if(n!=N||zero!=0)throw new Exception();Mark("check27");return Check27;}
 public void LeaveAction27_5cec5c(ulong n,int x,int b,int c,int d,int e,int one){if(n!=N||x!=0||b!=0||c!=0||d!=0||e!=0||one!=1)throw new Exception();Mark("leave27");if(!Change27ToIdle)throw new NotSupportedException("unbound real action27 leave");D[N+0x140]=0;}
 public void SetAttribute60abe0(ulong attrs,int index,uint value,int mode){if(attrs!=N+0x1c0||index!=0xc2||mode!=0||value!=4)throw new Exception();Mark("setter");D[C2]=value;}
}
