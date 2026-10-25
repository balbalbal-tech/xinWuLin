namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class WenshuSource
{
 internal static LuohanSourceRow Row(int skill,int level)
 {
  if(level!=1||skill is not(39 or 184 or 185))throw new InvalidDataException("wenshu_source_domain");
  int x=skill==185?120:70,b=skill==185?0:20,z=skill==185?0:1,p=skill==185?100:20;
  var row = new LuohanSourceRow(skill,1,skill==39?8:0,skill==39?6:0,skill==39?2:0,skill==39?2:1,skill==185?0:1,96,
   0,0,x,b,100,z,p,2,$"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{b},0,100,100",$"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{p}");
        return ConfiguredSkillTableParameters.Bind(skill==39&&level==1?ConfiguredRootStageScalars.Bind(row):row);
 }
 internal static LuohanSubTrace Select(uint seed)
 {
  var order=LuohanSubSelection.Draw(seed);var first=LuohanSubSelection.Draw(order.Seed);var second=LuohanSubSelection.Draw(first.Seed);
  return new(seed,second.Seed,order.Draw,first.Draw,second.Draw,0,184,order.Draw<50?"sub1-sub2":"sub2-sub1",true);
 }
}
