using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.RecursivePredicate;
using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.AfterNormalization;
sealed class Store {
 public readonly Dictionary<long,byte> Bytes=new(); public readonly List<string> Trace=new(); public Action<string>? After;
 public ulong Get(long p,int size){ulong v=0;for(int i=0;i<size;i++)v|=(ulong)Bytes[p+i]<<(i*8);var t=$"R{size}@{p:x}={v:x}";Trace.Add(t);After?.Invoke(t);return v;}
 public void Put(long p,ulong v,int size){for(int i=0;i<size;i++)Bytes[p+i]=unchecked((byte)(v>>(i*8)));var t=$"W{size}@{p:x}={v:x}";Trace.Add(t);After?.Invoke(t);}
 public void I(long p,int v)=>Put(p,unchecked((uint)v),4);
}
sealed class Actor(Store m):IConsumerActorImage,IAfterNormalizationActor {
 public Store Memory=>m;public readonly QueueImage Queue=new(m);
 public int ReadI32(long o)=>unchecked((int)m.Get(o,4));public short ReadI16(long o)=>unchecked((short)m.Get(o,2));public sbyte ReadI8(long o)=>unchecked((sbyte)m.Get(o,1));
 public ulong ReadU64(long o)=>m.Get(o,8);public void WriteU64(long o,ulong v)=>m.Put(o,v,8);public void WriteI32(long o,int v)=>m.I(o,v);
 public byte ReadU8(int o)=>checked((byte)m.Get(o,1));public void WriteU8(int o,byte v)=>m.Put(o,v,1);public ICommandQueueImage QueueAddress144C()=>Queue;
}
sealed class QueueImage(Store m):ICommandQueueImage {
 readonly Dictionary<long,Slot> slots=new();public sbyte ReadI8(int o)=>unchecked((sbyte)m.Get(0x144c+o,1));public void WriteI8(int o,sbyte v)=>m.Put(0x144c+o,unchecked((byte)v),1);
 public ICommandSlotImage SlotAddressAtByteOffset(long o){if(!slots.TryGetValue(o,out var slot))slots[o]=slot=new(m,0x144c+o);return slot;}
}
sealed class Slot(Store m,long p):ICommandSlotImage {public Store Memory=>m;public long Address=>p;public void WriteI32(int o,int v)=>m.I(p+o,v);}
sealed class Fixture:IConsumerRoots,IConsumerMemory,IConsumerNative,IConsumerFloat32,IConsumerConstantImage,ICommandSkillManager,IConsumerPacketSender {
 public readonly Store M=new();public readonly Actor A;public readonly ConsumerCore Core;
 public Func<int>? Gate,Dispatch;public Func<ICommandSkillImage?>? Lookup;public Action? Extra {get;set;}public int? SentPacked;public int Sends,Afters,Extras;public byte? MarkAtSend;
 public Fixture(int command=3,byte initial=8){A=new(M);Core=new(this,this,this,this,this);for(int i=0x12f0;i<0x1510;i++)M.Bytes[i]=0;for(int i=0x138;i<0x13c;i++)M.Bytes[i]=0;M.I(0x144c,command);M.Put(0x14c4,1,1);M.Put(0x14c5,0,1);M.Put(0x1388,7,2);M.Put(0x138a,3,1);M.Put(0x1440,5,1);M.Put(0x1441,initial,1);M.Put(0x1442,99,1);M.I(0x1398,20);M.I(0x139c,30);M.Trace.Clear();}
 public void Run()=>Core.ConsumeOne5AF3CC(A);
 public ICommandSkillManager ReadSkillManager()=>this;public IConsumerPacketSender ReadPacketSender2950()=>this;
 public ulong ReadSlotU64(ICommandSlotImage s,int o){var slot=(Slot)s;if(!ReferenceEquals(slot.Memory,M))throw new InvalidOperationException("foreign slot");return M.Get(slot.Address+o,8);}
 public IConsumerVirtual20 ReadSlot20(ICommandSkillVTable t)=>throw new InvalidOperationException("required virtual20");
 public int Gate5AE9EE(IConsumerActorImage a,ICommandSlotImage s)=>Gate?.Invoke()??throw new InvalidOperationException("required Gate");
 public int Dispatch5AE43E(IConsumerActorImage a)=>Dispatch?.Invoke()??throw new InvalidOperationException("required Dispatch");
 public int Timing6AA83C(ICommandSkillImage s,int index,int level,int mode,int last)=>throw new InvalidOperationException("required Timing");
 public void AfterNormalization5D75D0(IConsumerActorImage a){if(!ReferenceEquals(a,A)||!ReferenceEquals(((Actor)a).Memory,M))throw new InvalidOperationException("same actor required");Afters++;AfterNormalization.Increment5D75D0((Actor)a);}
 public void ExtraCommand25_5CE15A(IConsumerActorImage a,int zero){Extras++;if(Extra is null)throw new InvalidOperationException("required Extra25");Extra();}
 public IPredicateActorImage? Resolve5FFB94(IConsumerActorImage a)=>throw new InvalidOperationException("required Related");
 public ICommandSkillImage? Lookup6C0140(int id,int level,int mode,int last){if(Lookup is null)throw new InvalidOperationException("required Lookup");return Lookup();}
 public void Send64935A(IConsumerActorImage a,byte c,int p1,int p2,int p3,int p4,int p5){Sends++;SentPacked=p4;MarkAtSend=A.ReadU8(0x1442);}
 public Fp32Bits Cvtsi2ss(int v)=>throw new InvalidOperationException("required FP");public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>throw new InvalidOperationException("required FP");public Fp32Bits Mulss(Fp32Bits a,Fp32Bits b)=>throw new InvalidOperationException("required FP");public int Cvttss2si(Fp32Bits a)=>throw new InvalidOperationException("required FP");public Fp32Bits Read13939A8()=>throw new InvalidOperationException("required constant");
}
