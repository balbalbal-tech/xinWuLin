// Frozen baseline Git 833b9c0fba54c86937384a33617033d7a4dd653d; only class name changed.
using Jianxia2.BusinessHost.OrdinaryCombat;
namespace Jianxia2.BusinessHost.ActiveSkills;

// A closed registry, not generic skill admission. Old35 rows/profile/clock are
// untouched. GS36 is the NEW receipt-backed local L1 lesson only.
internal static class BaselinePlayableSkillRegistry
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
