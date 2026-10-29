using GsRecovery.Scheduler20261029;
using GsAiStaticRecovery.Compiled;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.RecursivePredicate;
sealed class Required(string why):Exception("required "+why);
sealed class Mem:IMemory {
 public Dictionary<ulong,byte> Data=new();public List<string> Events=new();public Action<ulong,int>? After;
 public void Put(ulong a,ulong v,int n){for(int i=0;i<n;i++)Data[unchecked(a+(ulong)i)]=unchecked((byte)(v>>(8*i)));}
 public void I(ulong a,int v)=>Put(a,unchecked((uint)v),4);public void U(ulong a,ulong v)=>Put(a,v,8);
 ulong Read(ulong a,int n){Events.Add($"R{n}:{a:x}");ulong v=0;for(int i=0;i<n;i++)v|=(ulong)Data[unchecked(a+(ulong)i)]<<(8*i);After?.Invoke(a,n);return v;}
 public uint U32(ulong a)=>(uint)Read(a,4);public int I32(ulong a)=>unchecked((int)Read(a,4));public ulong U64(ulong a)=>Read(a,8);public short I16(ulong a)=>unchecked((short)Read(a,2));
 public void Put32(ulong a,uint v){Events.Add($"W4:{a:x}:{v}");Put(a,v,4);}
}
sealed class Actor(Mem memory,ulong address):IActorImage {
 public readonly Mem M=memory;public readonly ulong Address=address;public bool Live=true;
 public int ReadI32(int o)=>M.I32(unchecked(Address+(ulong)(long)o));public short ReadI16(int o)=>M.I16(unchecked(Address+(ulong)(long)o));public uint ReadU32(int o)=>M.U32(unchecked(Address+(ulong)(long)o));
 public void WriteI32(int o,int v)=>M.Put32(unchecked(Address+(ulong)(long)o),unchecked((uint)v));public void WriteU32(int o,uint v)=>M.Put32(unchecked(Address+(ulong)(long)o),v);public void WriteU8(int o,byte v)=>M.Put(unchecked(Address+(ulong)(long)o),v,1);
}
sealed class Strategy(ulong address){public readonly ulong Address=address;public bool Live=true;}
sealed class Bridge:IDispatch,ICommandRoots,ICommandProducerNative {
 public const ulong A=0x1000000,H=A+0xef8,A2=0x2000000,S=0x40000,S2=0x41000,T=0x1c25ad0,N=0x1c22570,G=0x10000;
 public readonly Mem M=new();public readonly Actor Actor,Actor2;public readonly Strategy First=new(S),Second=new(S2);public readonly ActiveAttack2Core Tick;public readonly Scheduler Scheduler;readonly CommandProducerCore frame;
 public int Dispatches,ActorCalls;public ulong LastReceiver,LastActor;public int LastTickResult;
 public Bridge(){Actor=new(M,A);Actor2=new(M,A2);Tick=new(new Native(this));Scheduler=new(M,this);frame=new(this,this);M.U(0x1e8df68,0xabcdef);M.U(0x1e8e4c8,G);M.I(G+0x1c,100);M.I(H,0);M.I(H+0x1c,10);M.U(H+0xa8,S);M.U(H+0xb8,A);M.U(S,T);M.U(S2,T);M.U(T+0x10,0xe09052);M.U(N+0x10,0x5d74e8);Init(Actor);Init(Actor2);}
 void Init(Actor a){M.U(a.Address,N);M.I(a.Address+0xf64,0);M.I(a.Address+0xefc,0);M.I(a.Address+0xf08,7);M.I(a.Address+0xf04,99);}
 Actor RequireActor(ulong address){Actor x=address==A?Actor:address==A2?Actor2:throw new Required("actor address");if(!x.Live||!ReferenceEquals(x.M,M))throw new Required("actor lifetime/backing");return x;}
 void RequireStrategy(ulong address){Strategy s=address==S?First:address==S2?Second:throw new Required("strategy address");if(!s.Live)throw new Required("strategy lifecycle");}
 public uint Frame(){object? receiver=ReadWorldSetRootAddress();return unchecked((uint)frame.Frame4D4A8A(receiver));}
 public void InvokeCaptured(ulong vtableOwner,ulong table,ulong function,ulong receiver,ulong actor){if(table!=T||function!=0xe09052)throw new Required("AI class/table/function");RequireStrategy(vtableOwner);RequireStrategy(receiver);Actor a=RequireActor(actor);LastReceiver=receiver;LastActor=actor;Dispatches++;LastTickResult=Tick.TickE09052(a);}
 public int ActorVirtual(IActorImage actor){if(actor is not Actor a||!ReferenceEquals(a,RequireActor(a.Address)))throw new Required("canonical actor wrapper");ulong table=M.U64(a.Address);ulong fn=M.U64(unchecked(table+0x10));if(table!=N||fn!=0x5d74e8)throw new Required("KNpc-only table/function");ActorCalls++;return GsRecovery.Scheduler20261029.Scheduler.KnownKNpc5D74E8();}
 public object? ReadWorldSetRootAddress()=>M.U64(0x1e8df68);
 public ICommandGlobalImage ReadGlobalVariable()=>new Global(M,M.U64(0x1e8e4c8));
 public ICommandSkillManager ReadSkillManager()=>throw new Required("skill manager");
 public int Gate5ACCE2(ICommandActorImage a,int c,int p1,int p2,int p3,int p4)=>throw new Required("command gate");
 public int Action23Effect5BB940(ICommandActorImage a)=>throw new Required("action23");
 sealed class Global(Mem m,ulong address):ICommandGlobalImage {public int ReadI32(int offset)=>m.I32(unchecked(address+(ulong)(long)offset));public IPredicatePoolImage? ReadRelatedPool12A9E0()=>throw new Required("related pool");}
}
