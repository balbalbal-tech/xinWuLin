using GsAiStaticRecovery.Approach;
using GsAiStaticRecovery.CommandConsumer;
using GsAiStaticRecovery.CommandProducer;
using GsAiStaticRecovery.Command2Gate;
using GsAiStaticRecovery.RecursivePredicate;
using System.Text.Json;
using GsAiStaticRecovery.Command2MoveDispatch;

// Test-only canonical views of the same original Escape9 backing, not new gameplay.
sealed class ConsumerBackingAdapter:IDispatchByteMemory,ICommand2GateMemory,IConsumerNative,IConsumerMemory,IConsumerRoots,IConsumerFloat32,IConsumerConstantImage
{
 public readonly Escape9BackingAdapter Prior;public readonly View Actor;public readonly ConsumerCore Consumer;
 readonly Command2GateCore gate;readonly Command2Dispatch dispatch;readonly Dictionary<long,Slot> slots=[];public int Dispatches,GateCalls;
 public Backing M=>Prior.M;
 public ConsumerBackingAdapter(int[] initial,JsonElement tables,JsonElement escape)
 {
  Prior=new(initial,tables,escape);Actor=new(this);gate=new(this);dispatch=new(this);Consumer=new(this,this,this,this,this);
  // Explicit synthetic actor kind and current/raw/post-dispatch sentinels.
  M.Put(0x1158,77,1);M.I(0x115c,0);for(ulong a=0x22f0;a<0x2338;a+=4)M.I(a,-777);
 }
 public void EnqueueViaRecoveredEscape()
 {
  try{Prior.Run();throw new Exception("missing consumer boundary");}catch(ConsumerRequired){}
  M.I(0x301c,111);
  try{Prior.Run();throw new Exception("missing consumer boundary");}catch(ConsumerRequired){}
  if(Prior.Count!=1||Prior.Raw32(0x244c)!=2)throw new Exception("actual recovered Escape queue required");
  Prior.Events.Clear();
 }
 void Check(IConsumerActorImage actor){if(!ReferenceEquals(actor,Actor)||!ReferenceEquals(M.RequireLiveActor(Prior.F.A.Address),Prior.F.A))throw new InvalidOperationException("required canonical consumer actor");}
 Slot Check(ICommandSlotImage slot){if(slot is not Slot s||!ReferenceEquals(s.Owner,this)||!slots.TryGetValue(s.Offset,out var known)||!ReferenceEquals(s,known))throw new InvalidOperationException("required captured canonical slot");return s;}
 Slot At(long offset){if(!slots.TryGetValue(offset,out var s))slots.Add(offset,s=new(this,offset));return s;}
 public sealed class View(ConsumerBackingAdapter o):IConsumerActorImage
 {
  ulong Addr(long offset){o.Check(this);return unchecked(o.Prior.F.A.Address+(ulong)offset);}
  public int ReadI32(long offset)=>o.M.ReadI32(Addr(offset));
  public short ReadI16(long offset)=>unchecked((short)o.M.Get(Addr(offset),2));
  public sbyte ReadI8(long offset)=>unchecked((sbyte)o.M.Get(Addr(offset),1));
  public void WriteI32(long offset,int value)=>o.M.I(Addr(offset),value);
  public ulong ReadU64(long offset)=>o.M.ReadU64(Addr(offset));
  public void WriteU64(long offset,ulong value)=>o.M.U(Addr(offset),value);
  public ICommandQueueImage QueueAddress144C(){o.Check(this);return new Queue(o);}
 }
 sealed class Queue(ConsumerBackingAdapter o):ICommandQueueImage
 {
  public sbyte ReadI8(int offset)=>unchecked((sbyte)o.M.Get(unchecked(0x244cUL+(ulong)(long)offset),1));
  public void WriteI8(int offset,sbyte value)=>o.M.Put(unchecked(0x244cUL+(ulong)(long)offset),unchecked((byte)value),1);
  public ICommandSlotImage SlotAddressAtByteOffset(long offset)=>o.At(offset);
 }
 sealed class Slot(ConsumerBackingAdapter owner,long offset):ICommandSlotImage
 {public ConsumerBackingAdapter Owner=>owner;public long Offset=>offset;public ulong Address=>unchecked(0x244cUL+(ulong)offset);public void WriteI32(int off,int value)=>owner.M.I(unchecked(Address+(ulong)(long)off),value);}
 public int ReadSlotI32(ICommandSlotImage slot,int offset)=>M.ReadI32(unchecked(Check(slot).Address+(ulong)(long)offset));
 public int Gate5AE9EE(IConsumerActorImage actor,ICommandSlotImage slot){Check(actor);Check(slot);GateCalls++;return gate.Gate5AE9EE(actor,slot);}
 public ulong ReadSlotU64(ICommandSlotImage slot,int offset)
 {ulong bits=M.ReadU64(unchecked(Check(slot).Address+(ulong)(long)offset));if(offset==0&&unchecked((uint)bits)!=2)throw new InvalidOperationException("required captured command2 before consumer copy");return bits;}
 public int Dispatch5AE43E(IConsumerActorImage actor){Check(actor);Dispatches++;return dispatch.Dispatch5AE43E(actor);}
 public void WriteU8(IConsumerActorImage actor,long offset,byte value){Check(actor);M.Put(unchecked(Prior.F.A.Address+(ulong)offset),value,1);}
 public int DispatchOnly()=>dispatch.Dispatch5AE43E(Actor);
 public void Run()=>Consumer.ConsumeOne5AF3CC(Actor);
 static Exception Required()=>new InvalidOperationException("required unexpected original operation");
 public IConsumerVirtual20 ReadSlot20(ICommandSkillVTable table)=>throw Required();
 public ICommandSkillManager ReadSkillManager()=>throw Required();public IConsumerPacketSender ReadPacketSender2950()=>throw Required();
 public int Timing6AA83C(ICommandSkillImage s,int i,int l,int m,int f)=>throw Required();
 public void AfterNormalization5D75D0(IConsumerActorImage a)=>throw Required();public void ExtraCommand25_5CE15A(IConsumerActorImage a,int z)=>throw Required();public IPredicateActorImage? Resolve5FFB94(IConsumerActorImage a)=>throw Required();
 public Fp32Bits Cvtsi2ss(int v)=>throw Required();public Fp32Bits Divss(Fp32Bits a,Fp32Bits b)=>throw Required();public Fp32Bits Mulss(Fp32Bits a,Fp32Bits b)=>throw Required();public int Cvttss2si(Fp32Bits v)=>throw Required();public Fp32Bits Read13939A8()=>throw Required();
}
