using GsAiStaticRecovery.RelatedObject;
using GsAiStaticRecovery.RecursivePredicate;
using GsRecovery.TimingFieldPredicate20261029;
namespace GsRecovery.TimingDualPool20261029;
public interface IFragmentMemory:IRelatedMemory,IFieldMemory { }
public enum FragmentPath { CurrentActorFallback, ResolvedObjectRejected, LinkedActorAndObject }
public readonly record struct FragmentResult(int AccumulatorB4,int AccumulatorB8,FragmentPath Path);
// ONLY6AAC7A..6AAE2F437B internal fragment, never whole6AA83C return/timing.
public sealed class DualPoolFragment {
 readonly IFragmentMemory m;readonly RelatedObjectCore pool;readonly FieldPredicate predicate;
 public DualPoolFragment(IFragmentMemory memory){m=memory;pool=new(memory);predicate=new(memory);}
 sealed class View(IFragmentMemory memory,ulong address):IPredicateActorImage {
  public int ReadI32(long offset)=>memory.ReadI32(unchecked(address+(ulong)offset));
 }
 int Attr(ulong a,int index)=>RecursivePredicateCore.Attribute4D483A(new View(m,a),index);
 int Uid(ulong a)=>RecursivePredicateCore.Dword08_4B9ECA(new View(m,a));
 public FragmentResult Apply(ulong actor,int mode,int accumulatorB4,int accumulatorB8) {
  if(m.ReadI32(unchecked(actor+0x15c))!=7 || m.ReadI32(unchecked(actor+0xe8))<=0 || m.ReadI32(unchecked(actor+0x1348))<=0) {
   int attr=Attr(actor,mode==0?0x92:0xa2);
   if(mode==0)accumulatorB4=unchecked(accumulatorB4+attr);else accumulatorB8=unchecked(accumulatorB8+attr);
   return new(accumulatorB4,accumulatorB8,FragmentPath.CurrentActorFallback);
  }
  int actorIndex=m.ReadI32(unchecked(actor+0xe8));
  ulong root1=m.ReadU64(0x1e8e4c8);
  ulong linkedPool=m.ReadU64(unchecked(root1+0x12a9e8));
  ulong linked=pool.PoolLookup4D4F3C(linkedPool,actorIndex); //61B identical4BB42E.
  int objectIndex=m.ReadI32(unchecked(actor+0x1348));
  ulong root2=m.ReadU64(0x1e8e4c8);
  ulong objectPool=m.ReadU64(unchecked(root2+0x12a9f8));
  ulong obj=pool.PoolLookup4D4F3C(objectPool,objectIndex); //61B identical4F3E80.
  // Both lookups occurred before this first null check.
  if(linked==0 || Uid(linked)!=m.ReadI32(unchecked(actor+0xec)) || obj==0 || Uid(obj)!=m.ReadI32(unchecked(actor+0x1344)) || predicate.Match74D2F2(obj)==0)
   return new(accumulatorB4,accumulatorB8,FragmentPath.ResolvedObjectRejected);
  int observedAttr=Attr(linked,mode==0?0x92:0xa2);
  int observedValue=m.ReadI32(unchecked(obj+0x78));
  int addition=unchecked(observedAttr+observedValue/10);
  if(mode==0)accumulatorB4=unchecked(accumulatorB4+addition);else accumulatorB8=unchecked(accumulatorB8+addition);
  return new(accumulatorB4,accumulatorB8,FragmentPath.LinkedActorAndObject);
 }
}
