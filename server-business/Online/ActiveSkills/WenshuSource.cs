namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class WenshuSource
{
 internal static LuohanSourceRow Row(int skill,int level)
 {
  if(level!=1||skill is not(39 or 184 or 185))throw new InvalidDataException("wenshu_source_domain");
  if(skill==39)return ConfiguredRootStageScalars.Create(skill,level);
  return ConfiguredExistingChildL1Parameters.Create(skill,level);
 }
 internal static LuohanSubTrace Select(uint seed)
 {
  var order=LuohanSubSelection.Draw(seed);var first=LuohanSubSelection.Draw(order.Seed);var second=LuohanSubSelection.Draw(first.Seed);
  return new(seed,second.Seed,order.Draw,first.Draw,second.Draw,0,184,order.Draw<50?"sub1-sub2":"sub2-sub1",true);
 }
}
