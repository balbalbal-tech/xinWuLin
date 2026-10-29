using Own = GsAiStaticRecovery.Ownership;
// TEST-ONLY canonical object admission. Actual holder/strategy words are all in
// the existing Fixture Backing. This does not implement allocation or lifetime.
sealed class OwnershipBackingAdapter : Own.IOwnershipHolder, Own.IOwnershipRoots {
 readonly Backing memory; readonly Actor actor;
 readonly Dictionary<ulong, View> views = new();
 public int NoOpCalls { get; private set; }
 public OwnershipBackingAdapter(Backing memory, Actor actor) { this.memory=memory; this.actor=actor; CheckActor(); }
 void CheckActor() { if (!ReferenceEquals(actor.Memory,memory)||!ReferenceEquals(memory.RequireLiveActor(actor.Address),actor)) throw new InvalidOperationException("required canonical ownership actor"); }
 Strategy Check(Strategy s) { CheckActor(); if(!ReferenceEquals(s.Memory,memory)||!ReferenceEquals(memory.RequireStrategy(s.Address),s)) throw new InvalidOperationException("required canonical ownership strategy"); return s; }
 Own.IOwnershipStrategy? Resolve(ulong address) { if(address==0)return null;var s=Check(memory.RequireStrategy(address));if(!views.TryGetValue(address,out var v)){v=new(this,s);views.Add(address,v);}if(!ReferenceEquals(v.Strategy,s))throw new InvalidOperationException("required unchanged strategy lifetime");return v; }
 ulong Address(Own.IOwnershipStrategy? value) { if(value is null)return 0;if(value is not View v||!ReferenceEquals(v.Owner,this))throw new InvalidOperationException("required same ownership adapter");return Check(v.Strategy).Address; }
 public Own.IOwnershipStrategy? ReadCurrentA8(){CheckActor();return Resolve(memory.ReadU64(unchecked(actor.Address+0xef8+0xa8)));}
 public Own.IOwnershipStrategy? ReadBaselineB0(){CheckActor();return Resolve(memory.ReadU64(unchecked(actor.Address+0xef8+0xb0)));}
 public void WriteCurrentA8(Own.IOwnershipStrategy? value){CheckActor();memory.U(unchecked(actor.Address+0xef8+0xa8),Address(value));}
 public void WriteBaselineB0(Own.IOwnershipStrategy? value){CheckActor();memory.U(unchecked(actor.Address+0xef8+0xb0),Address(value));}
 public void Restore()=>Own.OwnershipCore.RestoreBaseline58B2A4(this);
 public void Switch(int index)=>Own.OwnershipCore.SwitchCurrent58B248(this,index,this);
 public Own.IOwnershipGlobalAddress ReadGlobal58B278(){CheckActor();return new Global(this,memory.ReadU64(0x1e8e4c8));}
 sealed class Global(OwnershipBackingAdapter owner,ulong address):Own.IOwnershipGlobalAddress {
  // The original instruction is LEA; do NOT dereference global+1308E8.
  public Own.IOwnershipRegistry RegistryAddressAt(long offset)=>new Registry(owner,unchecked(address+(ulong)offset));
 }
 sealed class Registry(OwnershipBackingAdapter owner,ulong address):Own.IOwnershipRegistry {
  public Own.IOwnershipStrategy? ReadStrategyAtByteOffset(long offset){owner.CheckActor();return owner.Resolve(owner.memory.ReadU64(unchecked(address+(ulong)offset)));}
 }

 sealed class View(OwnershipBackingAdapter owner,Strategy strategy):Own.IOwnershipStrategy {
  public readonly OwnershipBackingAdapter Owner=owner;public readonly Strategy Strategy=strategy;
  public Own.IOwnershipVTable ReadVtable00(){Owner.Check(Strategy);return new Table(Owner,Owner.memory.ReadU64(Strategy.Address));}
 }
 sealed class Table(OwnershipBackingAdapter owner,ulong address):Own.IOwnershipVTable {
  public Own.IOwnershipCallback ReadSlot30()=>new Callback(owner,owner.memory.ReadU64(unchecked(address+0x30)));
 }
 sealed class Callback(OwnershipBackingAdapter owner,ulong target):Own.IOwnershipCallback {
  public void Invoke(Own.IOwnershipStrategy? receiver){
   // 55ADB6 is the original callback returning zero without object writes. No other dynamic target is
   // substituted. Nullable third-read receiver is forwarded, not dereferenced
   // by the original callback; nonnull identities still require our test domain.
   owner.CheckActor();_ = owner.Address(receiver);
   if(target!=0x55adb6)throw new InvalidOperationException("required original ownership callback");
   owner.NoOpCalls++;
  }
 }
}
