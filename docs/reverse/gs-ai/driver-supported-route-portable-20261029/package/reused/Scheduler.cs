namespace GsRecovery.Scheduler20261029;
public interface IMemory { uint U32(ulong address);ulong U64(ulong address);void Put32(ulong address,uint value); }
public interface IDispatch {uint Frame();void InvokeCaptured(ulong vtableOwner,ulong table,ulong function,ulong receiver,ulong actor);}
// Separate exact raw-memory projection of176B58B392; does not alter frozen stable-vtable core.
public sealed class Scheduler(IMemory m,IDispatch dispatch) {
 public int Schedule58B392(ulong holder){
  uint frame=dispatch.Frame();uint stamp=m.U32(holder);uint interval=m.U32(unchecked(holder+0x1c));
  if(unchecked(frame-stamp)<=interval)return 0;
  if(m.U64(unchecked(holder+0xa8))!=0&&m.U64(unchecked(holder+0xb8))!=0){
   ulong owner=m.U64(unchecked(holder+0xa8));ulong table=m.U64(owner);ulong function=m.U64(unchecked(table+0x10));
   ulong actor=m.U64(unchecked(holder+0xb8));ulong receiver=m.U64(unchecked(holder+0xa8));
   dispatch.InvokeCaptured(owner,table,function,receiver,actor);
  }
  m.Put32(holder,dispatch.Frame());return 1;
 }
 //15B fullFDE, admissible only when caller proves exact KNpc vtable/target/lifetime.
 public static int KnownKNpc5D74E8()=>1;
}
