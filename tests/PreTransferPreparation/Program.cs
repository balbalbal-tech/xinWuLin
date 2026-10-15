using Jianxia2.Server.GS.PlayerPreCheckerCallbacks;
using Jianxia2.Server.GS.WalkStep;
int checks=0;void Check(bool value){if(!value)throw new Exception("pretransfer_order");checks++;}
var m=new Memory();new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,0);
Check(m.PlayerWrites.SequenceEqual(new uint[]{0xffffff7f,0xffffbf7f,0xffffbb7f,0xffffb37f,0xffffb27f,0xffffb27e,0xffffa27e}));
Check(!m.Trace.Contains("dispatch"));Check(m.Words[Memory.N+0x1448]==0x80000);Check(m.Words[Memory.N+0x18d4]==1);
Check(m.Trace.TakeLast(2).SequenceEqual(new[]{"writeFlags","write18d4"}));
m=new(){Attribute=1};new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,1);
Check(m.Trace.IndexOf("dispatch")<m.Trace.IndexOf("readIndex"));Check(m.Trace.TakeLast(3).SequenceEqual(new[]{"writeFlags","notify","write18d4"}));
m=new(){Kind=13};new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,0);Check(!m.Trace.Contains("attribute")&&!m.Trace.Contains("writeFlags")&&m.Words[Memory.N+0x18d4]==1);
m=new(){Index=0};new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,0);Check(m.Trace.Last()=="readIndex"&&!m.Trace.Contains("resolve"));
m=new(){Attribute=1,FailNotify=true};try{new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,0);throw new Exception();}catch(NotSupportedException){}
Check(m.Words[Memory.N+0x1448]==0x80000&&!m.Words.ContainsKey(Memory.N+0x18d4));
m=new(){FailDispatch=true};try{new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,1);throw new Exception();}catch(NotSupportedException){}
Check(m.PlayerWrites.Count==7&&!m.Trace.Contains("readIndex"));
m=new(){Attribute=1};m.Words[Memory.N+0x1448]=0x80000;new Recovered_PlayerPreTransferPreparation(m,m).Run4e1e32(Memory.P,0);Check(!m.Trace.Contains("notify"));
Console.WriteLine($"PASS {checks} pretransfer source-order checks; spy memory only, no Host transfer");
sealed class Memory:IExternal_PlayerCallbackMemory,IExternal_PlayerPreTransferPreparation
{
 public const ulong P=0x100000,N=0x300000;public uint Attribute,Kind=1,Index=7;public bool FailDispatch,FailNotify;
 public Dictionary<ulong,uint> Words=new(){{P+0x8720c,uint.MaxValue},{N+0x1448,0}};
 public List<uint> PlayerWrites=new();public List<string> Trace=new();
 public uint Read32(ulong a){if(a==P+0x178){Trace.Add("readIndex");return Index;}if(a==N+0x15c)return Kind;if(a==N+0x7c8){Trace.Add("attribute");return Attribute;}return Words[a];}
 public ulong Read64(ulong a)=>a==0x1e8e4c8?0x500000UL:a==0x62a9e8?0x700000UL:throw new Exception("address");
 public void Write32(ulong a,uint v){Words[a]=v;if(a==P+0x8720c)PlayerWrites.Add(v);else Trace.Add(a==N+0x1448?"writeFlags":"write18d4");}
 public void Dispatch5175f8(ulong a,int r){if(a!=P+0x5fd0||r!=2)throw new Exception();Trace.Add("dispatch");if(FailDispatch)throw new NotSupportedException();}
 public ulong ResolveNpc4bb42e(ulong pool,int i){if(pool!=0x700000||i!=7)throw new Exception();Trace.Add("resolve");return N;}
 public void NotifyAttribute609580(ulong a){if(a!=N+0x1c0)throw new Exception();Trace.Add("notify");if(FailNotify)throw new NotSupportedException();}
}
