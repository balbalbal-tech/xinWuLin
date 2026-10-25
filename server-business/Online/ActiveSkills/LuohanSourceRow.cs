namespace Jianxia2.BusinessHost.ActiveSkills;

internal sealed record LuohanSourceRow(int SkillId,int Level,int BurstRaw,int NextWaitRaw,
    int MissileWaitRaw,int MissileCount,int UseAr,int UseRange,int SubProbability,int SubFactor,
    int DamageX,int DamageProbabilityB,int DamageProbabilityX,int StateZ,int StateProbabilityX,int PersistRaw,
    string DamageVector,string StateVector);
