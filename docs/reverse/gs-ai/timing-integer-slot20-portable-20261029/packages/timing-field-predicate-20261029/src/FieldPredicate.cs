namespace GsRecovery.TimingFieldPredicate20261029;
public interface IFieldMemory {byte ReadU8(ulong address);ushort ReadU16(ulong address);}
// Exact field-read/control chain, not an assumed game object type or full Timing.
public sealed class FieldPredicate(IFieldMemory memory) {
 public int Read74CF50(ulong receiver)=>memory.ReadU8(unchecked(receiver+0x62cUL));
 public int Read74CF86(ulong receiver)=>memory.ReadU8(unchecked(receiver+0x62dUL));
 public int Read74CFBE(ulong receiver)=>memory.ReadU16(unchecked(receiver+0x62eUL));
 public int Match74D2A2(ulong receiver) {
  if(Read74CF50(receiver)!=2)return 0;
  return Read74CF86(receiver)==20?1:0;
 }
 public int Match74D2F2(ulong receiver) {
  // Match74D2A2's complete source returns exactly0/1; XOR1 AL test preserved.
  if(unchecked((byte)(Match74D2A2(receiver)^1))!=0)return 0;
  int value=Read74CFBE(receiver);
  if(value<0 || value>99)return 0;
  return 1;
 }
}
