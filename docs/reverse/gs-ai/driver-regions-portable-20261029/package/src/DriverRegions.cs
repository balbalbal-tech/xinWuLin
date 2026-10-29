using GsRecovery.Scheduler20261029;
namespace GsRecovery.DriverRegions20261029;
public enum EntryExit { SameFrameReturnTail,Kind11ReturnTail,Kind4MiddleRequired,OtherKindMiddleRequired }
public interface ICallSiteNative {int Schedule58B392(ulong holder);void Consumer5AF3CC(ulong actor);}
// Two DISJOINT internal regions; never auto-connect across unrecovered driver middle.
public sealed class DriverRegions(IMemory m) {
 public EntryExit Entry5AA0A4(ulong actor){
  uint old=m.U32(unchecked(actor+0x18e8));uint frame=m.U32(unchecked(m.U64(0x1e8e4c8)+0x1c));
  if(old==frame)return EntryExit.SameFrameReturnTail;
  uint fresh=m.U32(unchecked(m.U64(0x1e8e4c8)+0x1c));m.Put32(unchecked(actor+0x18e8),fresh);
  if(m.U32(unchecked(actor+0x15c))==11)return EntryExit.Kind11ReturnTail;
  return m.U32(unchecked(actor+0x15c))==4?EntryExit.Kind4MiddleRequired:EntryExit.OtherKindMiddleRequired;
 }
 // Full28B5D6EBE; returns raw mask bits, NOT boolean.
 public int Flags5D6EBE(ulong actor,int mask)=>unchecked((int)m.U32(unchecked(actor+0x138)))&mask;
 // Entry eligibility at5AAA37 is REQUIRED from unrecovered middle driver.
 public void CallSiteAfterRequiredMiddle(ulong actor,ICallSiteNative native){
  if(Flags5D6EBE(actor,2)==0)_=native.Schedule58B392(unchecked(actor+0xef8));
  native.Consumer5AF3CC(actor);
 }
}
