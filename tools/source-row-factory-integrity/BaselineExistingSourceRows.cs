using Jianxia2.BusinessHost.ActiveSkills;
// Frozen pre-configuration scalar expressions; verification-only, never Host-linked.
// Luohan source blob ada2c55c404e9cdebd3199165a76bdfd136c3c90 at baseline981497.
internal static class BaselineExistingSourceRows
{
    internal static LuohanSourceRow Row(int skill,int level)
    {
        if(skill is 35 or 177 or 178)
        {
            int[] main=[95,100,105,110,115,120,125],child=[95,100,105,110,135,145,155],subP=[0,0,8,9,10,12,15],subF=[0,0,10,12,15,17,20];
            int i=level-1,x=skill==35?main[i]:child[i]+(skill==178?50:0),pb=skill==178?0:20,z=skill==178?0:1,px=skill==178?100:25;
            return new(skill,level,skill==35?(level<5?12:19):0,skill==35?(level<5?9:14):0,
                skill==35?4:0,skill==35&&level>=5?2:1,skill==178?0:1,skill==35?144:96,
                skill==177?subP[i]:0,skill==177?subF[i]:0,x,pb,100,z,px,2,
                $"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{pb},0,100,100",
                $"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{px}");
        }
        if(level!=1||skill is not(36 or 38 or 39))throw new InvalidDataException("baseline_domain");
        int damage=skill==36?75:skill==38?80:70,state=skill==38?10:skill==39?20:25;
        return new(skill,1,skill==38?13:8,skill==38?10:6,skill==39?2:3,skill==36?1:2,1,skill==36?160:96,
            0,0,damage,20,100,1,state,skill==38?1:2,
            $"damage_life,0,0,0,0,0,0,0,{damage},0,0,0,20,0,100,100",
            $"state_fetter,0,0,0,0,0,0,0,0,0,1,0,0,0,100,{state}");
    }
}
