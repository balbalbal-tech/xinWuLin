using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class OrdinaryRootDefinitions
{
    internal static readonly MobileBladeActionDefinition Normal=Create(false),Endurance=Create(true);
    internal static MobileBladeActionDefinition For(OnlineState state)=>MobileBladeRootCombatPolicy.EnduranceWorldEnabled(state)?Endurance:Normal;
    internal static MobileBladeActionDefinition? Find(string id,string digest)=>new[]{Normal,Endurance}.SingleOrDefault(d=>d.DefinitionId==id&&d.ConfigurationDigest==digest);
    private static MobileBladeActionDefinition Create(bool endurance)
    {
        string recipe=MobileBladeBasicAttackContract.CanonicalRules+"|source="+MobileBasicAttackPolicy.SourceSha256+"|"+
            OrdinaryRootCombatArithmetic.CanonicalRules+"|"+BasicAttackMissileSource.ClockAdapter+"|health="+
            (endurance?"NEW-single28732-test144x10-v1:1440":"known-root-target144");
        return new(){DefinitionId=MobileBladeBasicAttackContract.DefinitionId,ConfigurationDigest=Adventure.AdventureInitialPolicy.Digest(recipe),
            SourceSkillId=1,DisplaySkillId=11001,Level=1,ManaCost=0,ChantMilliseconds=0,ChannelMilliseconds=667,CastMilliseconds=400,
            NormalStopMilliseconds=1067,Requirement=MobileBladeBasicAttackContract.Requirement,Cooldown=MobileBladeBasicAttackContract.Cooldown};
    }
}
