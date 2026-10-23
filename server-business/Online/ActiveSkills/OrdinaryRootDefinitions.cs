using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class OrdinaryRootDefinitions
{
    internal static readonly MobileBladeActionDefinition Normal=Create(false),Endurance=Create(true);
    internal static MobileBladeActionDefinition For(OnlineState state)=>MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?Endurance:Normal;
    internal static readonly MobileBladeActionDefinition BladeNormal=CreateBlade(false),BladeEndurance=CreateBlade(true);
    internal static MobileBladeActionDefinition ForBlade(OnlineState state)=>MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?BladeEndurance:BladeNormal;
    internal static readonly MobileBladeActionDefinition GloveNormal=CreateGlove(false),GloveEndurance=CreateGlove(true);
    internal static MobileBladeActionDefinition ForGlove(OnlineState state)=>MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?GloveEndurance:GloveNormal;
    internal static readonly MobileBladeActionDefinition StaffNormal=CreateStaff(false),StaffEndurance=CreateStaff(true);
    internal static MobileBladeActionDefinition ForStaff(OnlineState state)=>MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?StaffEndurance:StaffNormal;
    internal static MobileBladeActionDefinition? Find(string id,string digest)=>new[]{Normal,Endurance,BladeNormal,BladeEndurance,GloveNormal,GloveEndurance,StaffNormal,StaffEndurance}.SingleOrDefault(d=>d.DefinitionId==id&&d.ConfigurationDigest==digest);
    private static MobileBladeActionDefinition Create(bool endurance)
    {
        string recipe=MobileBladeBasicAttackContract.CanonicalRules+"|source="+MobileBasicAttackPolicy.SourceSha256+"|"+
            OrdinaryRootCombatArithmetic.CanonicalRules+"|"+BasicAttackMissileSource.ClockAdapter+"|health="+
            (endurance?"gs-source-health-v2:"+SourceTargetHealth.ConfigurationSha256:"known-root-target144");
        return new(){DefinitionId=MobileBladeBasicAttackContract.DefinitionId,ConfigurationDigest=Adventure.AdventureInitialPolicy.Digest(recipe),
            SourceSkillId=1,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,
            NormalStopMilliseconds=1067,Requirement=MobileBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBasicAttackContract.Cooldown};
    }
    private static MobileBladeActionDefinition CreateBlade(bool endurance)
    {
        string recipe=MobileBladeBladeBasicAttackContract.CanonicalRules+"|lua="+OrdinaryBladeRootCombatArithmetic.SourceLuaSha256+
            "|skills="+OrdinaryBladeRootCombatArithmetic.SourceSkillsSha256+"|missiles="+OrdinaryBladeRootCombatArithmetic.SourceMissilesSha256+"|"+
            OrdinaryBladeRootCombatArithmetic.CanonicalRules+"|"+BladeBasicAttackMissileSource.ClockAdapter+"|health="+
            (endurance?"gs-source-health-v2:"+SourceTargetHealth.ConfigurationSha256:"known-root-target144");
        return new(){DefinitionId=MobileBladeBladeBasicAttackContract.DefinitionId,ConfigurationDigest=Adventure.AdventureInitialPolicy.Digest(recipe),
            SourceSkillId=3,DisplaySkillId=11017,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=500,CastMilliseconds=500,
            NormalStopMilliseconds=1000,Requirement=MobileBladeBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBladeBasicAttackContract.Cooldown};
    }
    private static MobileBladeActionDefinition CreateGlove(bool endurance)
    {
        string recipe=MobileBladeGloveBasicAttackContract.CanonicalRules+"|lua="+OrdinaryGloveRootCombatArithmetic.SourceLuaSha256+
            "|skills="+OrdinaryGloveRootCombatArithmetic.SourceSkillsSha256+"|missiles="+OrdinaryGloveRootCombatArithmetic.SourceMissilesSha256+"|"+
            OrdinaryGloveRootCombatArithmetic.CanonicalRules+"|"+BasicAttackMissileSource.ClockAdapter+"|health="+
            (endurance?"gs-source-health-v2:"+SourceTargetHealth.ConfigurationSha256:"known-root-target144");
        return new(){DefinitionId=MobileBladeGloveBasicAttackContract.DefinitionId,ConfigurationDigest=Adventure.AdventureInitialPolicy.Digest(recipe),
            SourceSkillId=2,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,
            NormalStopMilliseconds=1067,Requirement=MobileBladeGloveBasicAttackContract.Requirement,Cooldown=MobileBladeGloveBasicAttackContract.Cooldown};
    }
    private static MobileBladeActionDefinition CreateStaff(bool endurance)
    {
        string recipe=MobileBladeStaffBasicAttackContract.CanonicalRules+"|lua="+OrdinaryStaffRootCombatArithmetic.SourceLuaSha256+
            "|skills="+OrdinaryStaffRootCombatArithmetic.SourceSkillsSha256+"|missiles="+OrdinaryStaffRootCombatArithmetic.SourceMissilesSha256+"|"+
            OrdinaryStaffRootCombatArithmetic.CanonicalRules+"|"+StaffBasicAttackMissileSource.ClockAdapter+"|health="+
            (endurance?"gs-source-health-v2:"+SourceTargetHealth.ConfigurationSha256:"known-root-target144");
        return new(){DefinitionId=MobileBladeStaffBasicAttackContract.DefinitionId,ConfigurationDigest=Adventure.AdventureInitialPolicy.Digest(recipe),
            SourceSkillId=6,DisplaySkillId=11277,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=500,CastMilliseconds=433,
            NormalStopMilliseconds=1000,Requirement=MobileBladeStaffBasicAttackContract.Requirement,Cooldown=MobileBladeStaffBasicAttackContract.Cooldown};
    }
}
