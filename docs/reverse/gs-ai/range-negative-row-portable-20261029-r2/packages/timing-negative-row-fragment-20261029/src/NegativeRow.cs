using GsRecovery.TimingInteger20261029;
using GsAiStaticRecovery.SkillType;
using GsAiStaticRecovery.SkillMap;
using GsAiStaticRecovery.RecursivePredicate;
namespace GsRecovery.TimingNegativeRow20261029;
// ONLY internal 6AAEDA..6AAFBF. Caller must establish actual entry eligibility,
// canonical actor/skill lifetime and original locals. NOT full Timing or float return.
public sealed class NegativeRow {
 readonly IMemory m;readonly IntegerLeaves leaves;readonly SkillTypeQuery type;
 public NegativeRow(IMemory memory){m=memory;leaves=new(memory);type=new(memory,new SkillMapFind(memory));}
 sealed class View(IMemory memory,ulong address):IPredicateActorImage {
  public int ReadI32(long offset)=>memory.ReadI32(unchecked(address+(ulong)offset));
 }
 int Attr(ulong actor,int id)=>RecursivePredicateCore.Attribute4D483A(new View(m,actor),id);
 public int IntegerBeforeFpAfterRequiredEntry(ulong actor,ulong skill,int level,int mode) {
  int id=leaves.Word6B15C8(actor);
  int kind=id>0?type.Query5D7250(m.ReadU64(0x1e8d920),id):m.ReadI32(unchecked(skill+0x18));
  int negative=Attr(actor,0x98);negative=negative<0?unchecked(-negative):0;
  int accumulator=0;
  if(kind==8){accumulator=unchecked(accumulator+negative);if(mode==0)accumulator=unchecked(accumulator+Attr(actor,0x93));}
  int row=m.ReadI32(unchecked(skill+(ulong)(long)level*352UL+0xd0UL));
  return unchecked(accumulator-row);
 }
}
