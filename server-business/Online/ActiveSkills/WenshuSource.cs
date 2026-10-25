namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class WenshuSource
{
 internal static LuohanSourceRow Row(int skill,int level)
 {
  if(level!=1||skill is not(39 or 184 or 185))throw new InvalidDataException("wenshu_source_domain");
  if(skill==39)return ConfiguredRootStageScalars.Create(skill,level);
  var table=ConfiguredSkillTableParameters.Require(skill,level);
  int x=skill==185?120:70,b=skill==185?0:20,z=skill==185?0:1,p=skill==185?100:20;
  return new(skill,1,0,0,table.MissileWaitRaw,1,table.UseAr,table.UseRange,
   0,0,x,b,100,z,p,2,$"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{b},0,100,100",$"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{p}");
 }
 internal static LuohanSubTrace Select(uint seed)
 {
  var order=LuohanSubSelection.Draw(seed);var first=LuohanSubSelection.Draw(order.Seed);var second=LuohanSubSelection.Draw(first.Seed);
  return new(seed,second.Seed,order.Draw,first.Draw,second.Draw,0,184,order.Draw<50?"sub1-sub2":"sub2-sub1",true);
 }
}
