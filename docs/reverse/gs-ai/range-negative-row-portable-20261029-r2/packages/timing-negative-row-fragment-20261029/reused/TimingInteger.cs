using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
namespace GsRecovery.TimingInteger20261029;
public interface IMemory : ISkillTypeMemory {
 byte ReadU8(ulong address);
 ushort ReadU16(ulong address);
}
// Four complete integer functions only. Valid, finite original tree storage is required.
public sealed class IntegerLeaves {
 readonly IMemory m;
 readonly SkillTypeQuery map;
 public IntegerLeaves(IMemory memory) {m=memory;map=new(memory,new SkillMapFind(memory));}
 public int Byte6B158C(ulong actor)=>m.ReadU8(unchecked(actor+0x13a0UL));
 public int Word6B15C8(ulong actor)=>unchecked((short)m.ReadU16(unchecked(actor+0x1394UL)));
 public int Exists5D740E(ulong manager,int id) {
  ulong found=map.FindWrapper4F3858(unchecked(manager+0x108UL),ref id);
  ulong end=SkillTypeQuery.EndWrapper4F387E(unchecked(manager+0x108UL));
  return SkillTypeQuery.Different54AFBE(ref found,ref end)?1:0;
 }
 public int Listed5D72AE(ulong manager,int id) {
  if(Exists5D740E(manager,id)==0)return 0;
  for(int row=0;row<=15;row++)
   for(int col=0;col<=1;col++)
    if(m.ReadI32(unchecked(manager+0x338UL+(ulong)row*8UL+(ulong)col*4UL))==id)return 1;
  return 0;
 }
}
// Only the caller's TEST AL/SETG fragment at 6AAAD9..6AAADE, not full Timing.
public static class CallerFragment {
 public static bool PositiveSignedAl(int eax)=>unchecked((sbyte)(byte)eax)>0;
}
