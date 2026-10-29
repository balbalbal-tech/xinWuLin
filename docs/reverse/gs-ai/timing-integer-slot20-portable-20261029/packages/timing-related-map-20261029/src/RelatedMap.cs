using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
namespace GsRecovery.TimingRelatedMap20261029;
public interface IRelatedMemory:ISkillTypeMemory {
 void WriteU8(ulong address,byte value);
 void WriteU16(ulong address,ushort value);
 // Known libc memset(local,0,16) final-byte semantics, NOT recovered libc write widths.
 void Clear16(ulong address);
}
public readonly record struct Return16(ulong Rax,ulong Rdx);
public sealed class RelatedMap {
 readonly IRelatedMemory m;readonly SkillTypeQuery query;
 public RelatedMap(IRelatedMemory memory){m=memory;query=new(memory,new SkillMapFind(memory));}
 public void Construct4F2D44(ulong local) {
  m.WriteU16(local,0);m.WriteU16(unchecked(local+2),0);
  m.WriteU16(unchecked(local+4),0);m.WriteU16(unchecked(local+6),0);
  m.WriteU8(unchecked(local+8),0); // Padding byte9 intentionally untouched.
  m.WriteU16(unchecked(local+10),0);m.WriteU16(unchecked(local+12),0);m.WriteU16(unchecked(local+14),0);
 }
 // Explicit caller-provided live scratch16 storage: not an allocator/lifecycle recovery.
 public Return16 Read4E6812(ulong related,int key,ulong scratch16) {
  Construct4F2D44(scratch16);
  ulong found=query.FindWrapper4F3858(unchecked(related+0x87260UL),ref key);
  m.Clear16(scratch16);
  ulong end=SkillTypeQuery.EndWrapper4F387E(unchecked(related+0x87260UL));
  if(SkillTypeQuery.Different54AFBE(ref found,ref end)) {
   ulong pair=SkillTypeQuery.Pair54AFE0(ref found);
   ulong first=m.ReadU64(unchecked(pair+4));
   ulong second=m.ReadU64(unchecked(pair+12));
   return new(first,second);
  }
  ulong zeroFirst=m.ReadU64(scratch16);
  ulong zeroSecond=m.ReadU64(unchecked(scratch16+8));
  return new(zeroFirst,zeroSecond);
 }
}
