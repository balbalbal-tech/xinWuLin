using GsRecovery.Scheduler20261029;
using GsRecovery.DriverRegions20261029;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsRecovery.SupportedRoute20261029;
public sealed class RequiredDriverBranch(string branch):Exception("required original driver "+branch);
public enum RouteOutcome { ReturnTail,ConsumerReturned }
// Explicit bounded path inside3633Bdriver; every other middle branch is required.
public sealed class SupportedRoute(IMemory m){
 readonly DriverRegions regions=new(m);
 sealed class View(IMemory memory,ulong address):IPredicateActorImage {
  public int ReadI32(long o)=>unchecked((int)memory.U32(unchecked(address+(ulong)o)));
 }
 public RouteOutcome RunAdmittedPath(ulong actor,ICallSiteNative native){
  EntryExit entry=regions.Entry5AA0A4(actor);
  if(entry==EntryExit.SameFrameReturnTail||entry==EntryExit.Kind11ReturnTail)return RouteOutcome.ReturnTail;
  if(entry==EntryExit.Kind4MiddleRequired)throw new RequiredDriverBranch("kind4");
  //5AA78E: fresh thirdkind after entry's two observations.
  if(m.U32(unchecked(actor+0x15c))==14)throw new RequiredDriverBranch("kind14");
  if(unchecked((int)m.U32(unchecked(actor+0xc)))<=0)return RouteOutcome.ReturnTail;
  if((m.U32(unchecked(actor+0x1448))&0x200)!=0)return RouteOutcome.ReturnTail;
  if((m.U32(unchecked(actor+0x1448))&0x10000000)!=0)throw new RequiredDriverBranch("specialflag action/command branch");
  uint counter=m.U32(unchecked(actor+0x18b0));m.Put32(unchecked(actor+0x18b0),unchecked(counter+1));
  if(RecursivePredicateCore.Attribute4D483A(new View(m,actor),2)<=0)throw new RequiredDriverBranch("attribute2 command8 path");
  regions.CallSiteAfterRequiredMiddle(actor,native);
  return RouteOutcome.ConsumerReturned; // Control outcome, NOT originalnative return.
 }
}
