using GsAiStaticRecovery.Distance;
using GsAiStaticRecovery.RecursivePredicate;

// TEST-ONLY view over the same actual Fixture.M used by retention/Position/Range.
// No second byte dictionary, synthetic pool result, or numeric distance fallback.
sealed class RetainedDistanceBridge:IDistanceSourceMemory,IDistancePool,IDistancePosition
{
 public readonly Fixture F;
 public Backing Memory=>F.M;
 readonly Actor actor;
 readonly DistanceCore core;
 bool reading;int lookups;
 public RetainedDistanceBridge(Fixture f,Actor actualActor,IDistanceOriginalFp fp)
 {
  F=f;actor=actualActor;RequireActor();core=new(this,this,this,fp);
 }
 void RequireActor()
 {
  if(!ReferenceEquals(actor.Memory,F.M)||!ReferenceEquals(F.M.RequireLiveActor(actor.Address),actor))
   throw new InvalidOperationException("required canonical retained distance actor");
 }
 public int Distance(int actorIndex,int targetIndex)
 {
  RequireActor();if(reading)throw new InvalidOperationException("required nonreentrant retained distance call");
  reading=true;lookups=0;
  try{return core.Distance4CA0A4(actorIndex,targetIndex);}
  finally{reading=false;RequireActor();}
 }
 public ulong ReadU64(ulong address)=>F.M.ReadU64(address);
 public int ReadI32(ulong address)=>F.M.ReadI32(address);
 public ulong Get4BB42E(ulong actualManager,int index)
 {
  // The source already captured this manager; do NOT invoke Fixture's root-reading
  // wrapper here, which would introduce a third/fourth GOT read.
  if(!reading || ++lookups>2)throw new InvalidOperationException("required bounded retained distance pool call");
  var found=RecursivePredicateCore.PoolLookup4BB42E(actualManager==0?null:new Pool(F.M,actualManager),index);
  if(lookups==1&&!ReferenceEquals(found,actor))throw new InvalidOperationException("required exact first retained distance actor");
  if(found is null)return 0;
  if(found is not Actor a || !ReferenceEquals(a.Memory,F.M)||!ReferenceEquals(F.M.RequireLiveActor(a.Address),a))
   throw new InvalidOperationException("required canonical retained distance pool actor");
  return a.Address;
 }
 public DistancePosition Position5FFC8A(ulong address)
 {
  if(F.M.RequireLiveActor(address) is not Actor a||!ReferenceEquals(a.Memory,F.M))
   throw new InvalidOperationException("required canonical retained distance position actor");
  var p=F.Position.PositionValue5FFC8A(a);return new(p.X,p.Y);
 }
 sealed class Pool(Backing m,ulong address):IPredicatePoolImage
 {
  public int ReadCapacity08()=>m.ReadI32(unchecked(address+8));
  public IPredicatePointerArrayImage? ReadArray00(){ulong p=m.ReadU64(address);return p==0?null:new Pointers(m,p);}
 }
 sealed class Pointers(Backing m,ulong address):IPredicatePointerArrayImage
 {
  public IPredicateActorImage? ReadActorAtByteOffset(long offset)
  {
   ulong p=m.ReadU64(unchecked(address+(ulong)offset));return p==0?null:m.RequireLiveActor(p);
  }
 }
}
