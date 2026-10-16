using Jianxia2.BusinessHost.OrdinaryCombat;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A closed registry, not generic skill admission. Old35 rows/profile/clock are
// untouched. GS36 is the NEW receipt-backed local L1 lesson only.
internal static class PlayableSkillRegistry
{
    internal static bool Owned(StoredActiveSkillOwner owner,int skill,int level) =>
        skill==35 && owner.Learned.GetValueOrDefault(35)?.EffectiveLevel==level ||
        skill==36 && level==1 && owner.SecondLesson is not null && SecondCombatLessonPolicy.OwnershipValid(owner);
    internal static int Child(int root) => root switch {35=>177,36=>179,_=>throw new InvalidDataException("playable_root_domain")};
    internal static bool StageValid(int root,int stage)=>root switch {35=>stage is 35 or 177 or 178,36=>stage is 36 or 179 or 180,46=>stage==46,39=>stage is 39 or 184 or 185,_=>false};
    internal static bool IsChild(int stage)=>stage is 177 or 179;
    internal static int Presentation(int root,int stage)=>root==stage?root switch{35=>11069,36=>11070,46=>11046,39=>11073,_=>0}:0;
    internal static LuohanSourceRow Row(int skill,int level)=>skill is 35 or 177 or 178?LuohanSource.Row(skill,level):skill is 39 or 184 or 185?WenshuSource.Row(skill,level):skill==46?FuhuSource.Row(level):JiayeSource.Row(skill,level);
    internal static LuohanNewClock Clock(int root,LuohanQaProfile profile)=>root==35?profile.Clock:root==36?JiayeSource.Clock:throw new InvalidDataException("playable_clock_domain");
    internal static int RootOfStage(int stage)=>stage switch{35 or 177 or 178=>35,36 or 179 or 180=>36,46=>46,39 or 184 or 185=>39,_=>throw new InvalidDataException("playable_stage_domain")};
    internal static bool ChildAdmitted(int stage,LuohanQaProfile p)=>stage switch{177 or 179=>p.Admit177,178 or 180=>p.Admit178,_=>true};
}
internal static class JiayeSource
{
    internal const string Commit="5988037fa7f800370581c30c23d3b12a37655a9c";
    internal const string RootBlob="7406c95dd6008b27b2c7a9a60ccd74b4e500a985",ChildBlob="31cc7b05607b610c139a671d2b67be5e63ddf830",ReplacementBlob="d04c20860d1049becac87eebf4b12928616de3df";
    // Explicit NEW clock, never a claim that source raw units are milliseconds.
    internal static LuohanNewClock Clock {get;}=new(){Version="new-jiaye-l1-clock-v1",FirstImpactMs=300,MainSpacingMs=500,ChildOneMainMs=600,ChildTwoMainMs=1400,CooldownMs=2000,FetterMs=2000,CancelOnMovement=true,CancelOnLogout=true};
    internal static LuohanSourceRow Row(int skill,int level)
    {
        if(level!=1||skill is not(36 or 179 or 180))throw new InvalidDataException("jiaye_source_l1_domain");
        int x=skill==180?105:75,pb=skill==180?0:20,z=skill==180?0:1,px=skill==180?100:25;
        return new(skill,1,skill==36?8:0,skill==36?6:0,skill==36?3:0,1,skill==180?0:1,skill==36?160:96,
            0,0,x,pb,100,z,px,2,
            $"damage_life,0,0,0,0,0,0,0,{x},0,0,0,{pb},0,100,100",
            $"state_fetter,0,0,0,0,0,0,0,0,0,{z},0,0,0,100,{px}");
    }
}
