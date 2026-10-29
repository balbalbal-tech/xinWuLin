using System.Text.Json;
using GsRecovery.Scheduler20261029;
using GsRecovery.DriverRegions20261029;
using GsRecovery.SupportedRoute20261029;
using GsAiStaticRecovery.Compiled;
// TEST-ONLY binding/admission over exact published FrameRetention fixture.
sealed class ConsumerRequired():InvalidOperationException("required actual consumer");
sealed class RetentionBridge:IMemory,IDispatch,ICallSiteNative {
 public const ulong S=0xc0000,T=0x1c25ad0,Npc=0x1c22570;
 public readonly Fixture F;public readonly TickBridge Native;public readonly ActiveAttack2Core Tick;public readonly Scheduler Scheduler;public readonly SupportedRoute Route;
 readonly bool initializedRegistry3;readonly Strategy strategy;readonly List<(ulong,ulong)> tableWords=new();
 static readonly Dictionary<ulong,ulong> Members=new(){[0x20]=0x49,[0x30]=0x59,[0x50]=0x79,[0x80]=0xc9,[0xa0]=0xc1,[0xb0]=0xa1,[0xc0]=0xe1};
 public int Dispatches,Consumers;
 public RetentionBridge(int[] initial,JsonElement tables,bool recoveredPosition=false,bool initializedRegistry3=false){
  this.initializedRegistry3=initializedRegistry3;
  F=new(initial);var m=F.M;m.AfterRead=null;m.AfterWrite=null;
  foreach(var table in tables.EnumerateArray()){ulong a=Convert.ToUInt64(table.GetProperty("symbolAddress").GetString()![2..],16);foreach(var word in table.GetProperty("words").EnumerateArray()){ulong v=Convert.ToUInt64(word.GetString()![2..],16);m.U(a,v);tableWords.Add((a,v));a+=8;}}
  strategy=m.AddStrategy(S);m.U(S,T);m.I(S+8,-1);for(ulong o=0x10;o<0xd0;o++)m.Put(S+o,0,1);foreach(var x in Members)m.U(S+x.Key,x.Value);
  foreach(int o in new[]{0xf64,0xf08,0xf04,0xf20,0xf24,0x138,0x18e8,0x18b0})m.I(F.A.Address+(ulong)o,0);
  foreach(var a in new[]{F.A,F.B,F.C}){m.I(a.Address+0xe8,-1);m.I(a.Address+0x4c0,0);m.I(a.Address+0x4c4,0);m.Put(a.Address+0xd6,1,2);}
  m.Put(0x10d6,5,2);m.U(0x90040,0);m.I(0x301c,100);m.I(0x129f94,1);m.I(0x129f88,1);m.I(0x100c,3);m.I(0xb0008,4);m.U(0xb1018,0x1000);m.U(0xb1000,0);
  m.I(0x1efc,11);m.I(0x1f00,1);m.I(0x1f5c,99);m.I(0x1f20,100);m.I(0x1f1c,90);m.I(0x1f18,10);m.I(0x127c,0);m.I(0x11c8,1);m.U(F.A.Address,Npc);
  m.I(0x1ef8,0);m.I(0x1f14,10);m.U(0x1fa0,S);m.U(0x1fb0,F.A.Address);
  if(initializedRegistry3){if(m.ReadU64(S)!=T||m.ReadU64(T+0x18)!=0xe0b932)throw new InvalidOperationException("required original registry parameter callback");_=GsAiStaticRecovery.RegistryParameter.RegistryParameterCore.SetE0B932(new RegistryParameterImage(m,strategy),0,3);}
  Native=new(F,recoveredPosition){Distance=null,ActorVirtual=()=>ActorGate(F.A)};Tick=new(Native);Scheduler=new(this,this);Route=new(this);m.Trace.Clear();
 }
 // Domain admission, NOT additional original-instruction reads. Same byte backing,
 // fixed constructor specialization only; no supported concurrent mutation of its members/table.
 ulong Raw(ulong a,int n){ulong v=0;for(int i=0;i<n;i++)v|=(ulong)F.M.Bytes[a+(ulong)i]<<(8*i);return v;}
 void FixedDomain(){
  if(!ReferenceEquals(F.M.RequireStrategy(S),strategy)||!ReferenceEquals(strategy.Memory,F.M)||Raw(S,8)!=T||Raw(S+8,4)!=(initializedRegistry3?3UL:uint.MaxValue))throw new InvalidOperationException("required canonical fixed strategy");
  for(ulong o=0x10;o<0xd0;o+=8){ulong expected=Members.TryGetValue(o,out var v)?v:0;if(Raw(S+o,8)!=expected)throw new InvalidOperationException("required fixed constructor member");}
  foreach(var (a,v) in tableWords)if(Raw(a,8)!=v)throw new InvalidOperationException("required original fixed table");
 }
 public uint U32(ulong a)=>unchecked((uint)F.M.Get(a,4));public ulong U64(ulong a)=>F.M.ReadU64(a);public void Put32(ulong a,uint v)=>F.M.Put(a,v,4);
 public uint Frame()=>Native.Frame4D4A8A();
 public int ActorGate(IActorImage actor){if(actor is not Actor a||!ReferenceEquals(a,F.A)||!ReferenceEquals(a.Memory,F.M)||!ReferenceEquals(F.M.RequireLiveActor(a.Address),a))throw new InvalidOperationException("required canonical KNpc actor");ulong table=F.M.ReadU64(a.Address),fn=F.M.ReadU64(unchecked(table+0x10));if(table!=Npc||fn!=0x5d74e8)throw new InvalidOperationException("required KNpc-only virtual");return GsRecovery.Scheduler20261029.Scheduler.KnownKNpc5D74E8();}
 public void InvokeCaptured(ulong owner,ulong table,ulong fn,ulong receiver,ulong actor){if(owner!=S||receiver!=S||actor!=F.A.Address||table!=T||fn!=0xe09052)throw new InvalidOperationException("required admitted scheduler binding");FixedDomain();Dispatches++;try{_=Tick.TickE09052(F.A);}finally{FixedDomain();}}
 public int Schedule58B392(ulong holder)=>Scheduler.Schedule58B392(holder);
 public void Consumer5AF3CC(ulong actor){Consumers++;throw new ConsumerRequired();}
 public void Run()=>Route.RunAdmittedPath(F.A.Address,this);
}

// TEST canonical memory adapter, not an original allocator or generic registry.
sealed class RegistryParameterImage(Backing memory,Strategy strategy):GsAiStaticRecovery.RegistryParameter.IRegistryParameterImage {
 public void WriteI32(long offset,int value){if(!ReferenceEquals(strategy.Memory,memory)||!ReferenceEquals(memory.RequireStrategy(strategy.Address),strategy))throw new InvalidOperationException("required canonical registry parameter strategy");memory.I(unchecked(strategy.Address+(ulong)offset),value);}
}
