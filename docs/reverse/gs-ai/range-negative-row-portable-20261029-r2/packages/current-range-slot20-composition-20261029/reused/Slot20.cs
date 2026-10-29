using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
namespace GsRecovery.Slot20New20261029;
public interface ISlot18Dispatch {int InvokeCaptured(ulong function,ulong receiver,int selector,int level);}
public sealed class Slot20 {
 readonly ISkillTypeMemory m;readonly ISlot18Dispatch dispatch;readonly SkillTypeQuery query;
 public Slot20(ISkillTypeMemory memory,ISlot18Dispatch virtual18){m=memory;dispatch=virtual18;query=new(memory,new SkillMapFind(memory));}
 public int Read6AB57E(ulong skill,int selector,int level,ulong actor) {
  ulong table=m.ReadU64(skill);
  ulong function=m.ReadU64(unchecked(table+0x18));
  int value=dispatch.InvokeCaptured(function,skill,selector,level);
  if(actor!=0) {
   int id=m.ReadI32(unchecked(skill+8));
   value=ApplyCC214E(unchecked(actor+0x1928),id,1,selector,value);
  }
  return value;
 }
 public ulong FindCC2040(ulong receiver,int skillId,int category,int selector) {
  if(category<0 || category>2)return 0;
  ulong outer=unchecked(receiver+((ulong)(long)category*3UL+1UL)*16UL);
  ulong found=query.FindWrapper4F3858(outer,ref skillId);
  ulong end=SkillTypeQuery.EndWrapper4F387E(outer);
  if(SkillMapFind.Equal4F3A04(ref found,ref end))return 0;
  ulong inner=unchecked(SkillTypeQuery.Pair54AFE0(ref found)+8UL);
  ulong innerFound=query.FindWrapper4F3858(inner,ref selector);
  ulong innerEnd=SkillTypeQuery.EndWrapper4F387E(unchecked(SkillTypeQuery.Pair54AFE0(ref found)+8UL));
  if(SkillMapFind.Equal4F3A04(ref innerFound,ref innerEnd))return 0;
  return unchecked(SkillTypeQuery.Pair54AFE0(ref innerFound)+4UL);
 }
 public int ApplyCC214E(ulong receiver,int skillId,int category,int selector,int value) {
  ulong entry=FindCC2040(receiver,skillId,category,selector);
  if(entry==0)return value;
  int addend=m.ReadI32(unchecked(entry+4));
  int percent=m.ReadI32(unchecked(entry+8));
  int factor=unchecked(percent+100);
  int product=unchecked(value*factor);
  return unchecked(addend+product/100);
 }
}
