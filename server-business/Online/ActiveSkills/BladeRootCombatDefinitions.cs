using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Original root identities/stages plus explicit NEW finite combat rules. These
// records are distinct from the sealed no-damage action-demo catalog.
internal static class BladeRootCombatDefinitions
{
    private const string HelperSha="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    private const string TumoSha="9160daae5aa50aefaac59ad0c53cbbba838775eddcdc841da565359af12dde66";
    private const string WubuSha="d08686628307318c2ac57d4bb2f2ba89624debab0b3f13a9519fe22ecf3f6479";
    internal static readonly MobileBladeActionDefinition Tumo=Create(2359,1038,MobileBladeRootCombatContract.TumoDefinitionId,666,266,TumoSha);
    internal static readonly MobileBladeActionDefinition Wubu=Create(2360,11027,MobileBladeRootCombatContract.WubuDefinitionId,500,500,WubuSha);
    private const string ZhanmoSha="3e658e5f23f49ed9092274b4fb9d74ff6e842bc8cc1c71a52fc1be5ab048c635";
    internal static readonly MobileBladeActionDefinition Zhanmo=CreateZhanmo();
    private const string RanmuSha="49a0100ca10f8da845e06c433fabceb19348d8d955001ac624852f8323ae0dd0";
    internal static readonly MobileBladeActionDefinition Ranmu=CreateRanmu();
    private const string FengmoSha="20c032d633f9c00f843bc8f60a9f09c0a6fd3290b207b7874975631b3e64920e";
    internal static readonly MobileBladeActionDefinition Fengmo=CreateFengmo();
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo});
    internal static MobileBladeActionDefinition? Find(int display)=>display switch{1038=>Tumo,11027=>Wubu,11036=>Zhanmo,11037=>Ranmu,11040=>Fengmo,_=>null};
    internal static MobileBladeActionDefinition? Find(string id)=>id switch
    {MobileBladeRootCombatContract.TumoDefinitionId=>Tumo,MobileBladeRootCombatContract.WubuDefinitionId=>Wubu,MobileBladeRootCombatContract.ZhanmoDefinitionId=>Zhanmo,MobileBladeRootCombatContract.RanmuDefinitionId=>Ranmu,MobileBladeRootCombatContract.FengmoDefinitionId=>Fengmo,_=>null};
    private static MobileBladeActionDefinition Create(int source,int display,string id,uint channel,uint cast,string luaSha)
    {
        string recipe=FormattableString.Invariant($"blade-root-combat-config-v1|{id}|gs={source}|mobile={display}|level=1|mp=1|stages=0,{channel},{cast},0|new-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={luaSha}|rules={BladeRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=source,DisplaySkillId=display,Level=1,ManaCost=1,DefinitionId=id,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=channel,CastMilliseconds=cast,NormalStopMilliseconds=1000};
    }
    private static MobileBladeActionDefinition CreateZhanmo()
    {
        // The original source gives MP2 and damage_life X180. This 0/666/333
        // schedule is explicitly NEW and retains the verified one-second action.
        string recipe=FormattableString.Invariant($"blade-root-zhanmo-config-v1|{MobileBladeRootCombatContract.ZhanmoDefinitionId}|gs=24|mobile=11036|level=1|mp=2|new-stages=0,666,333,0|new-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={ZhanmoSha}|rules={ZhanmoRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=24,DisplaySkillId=11036,Level=1,ManaCost=2,DefinitionId=MobileBladeRootCombatContract.ZhanmoDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1000};
    }
    private static MobileBladeActionDefinition CreateRanmu()
    {
        // Original GS27/L1 supplies MP5 and damage_life X200. The finite
        // 0/666/333/1034 server schedule is NEW, not recovered GS timing.
        // Original Ready1033ms, serialized clipStop1000ms and key extent
        // 1033.3334ms remain distinct;197 cannot prove client render progress.
        string recipe=FormattableString.Invariant($"blade-root-ranmu-config-v1|{MobileBladeRootCombatContract.RanmuDefinitionId}|gs=27|mobile=11037|level=1|mp=5|new-stages=0,666,333,0|new-stop=1034|original-ready=1033|original-clip-stop=1000|original-key-extent=1033.3334|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={RanmuSha}|rules={RanmuRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=27,DisplaySkillId=11037,Level=1,ManaCost=5,DefinitionId=MobileBladeRootCombatContract.RanmuDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=666,CastMilliseconds=333,NormalStopMilliseconds=1034};
    }
    private static MobileBladeActionDefinition CreateFengmo()
    {
        // Original GS25/L1 supplies MP3 and damage_life X180/Series7. The
        // original display defaults are0/600/433/0, not recovered GS timing.
        // This NEW server0/600/433/1034 preserves a late stop threshold;
        // Ready900ms and the1.0333334s key tail run on client presentation time.
        string recipe=FormattableString.Invariant($"blade-root-fengmo-config-v1|{MobileBladeRootCombatContract.FengmoDefinitionId}|gs=25|mobile=11040|level=1|mp=3|new-stages=0,600,433,0|new-stop=1034|original-ready=900|original-key-extent=1033.3334|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={FengmoSha}|rules={FengmoRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=25,DisplaySkillId=11040,Level=1,ManaCost=3,DefinitionId=MobileBladeRootCombatContract.FengmoDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=600,CastMilliseconds=433,NormalStopMilliseconds=1034};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        BladeActionDefinitions.ValidateOriginalSources(resourceRoot);
        var zhanmo=TumoSourceConfig.ReadZhanmo(24,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"zhanmo","24.lua")));
        _=ZhanmoRootFactor.Parse(zhanmo);
        if(zhanmo.SkillId!=Zhanmo.SourceSkillId||zhanmo.Level!=Zhanmo.Level||zhanmo.ManaPointCost!=Zhanmo.ManaCost)
            throw new InvalidDataException("blade_root_zhanmo_source_configuration_domain");
        var ranmu=TumoSourceConfig.ReadRanmu(27,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"ranmu","27.lua")));
        _=RanmuRootFactor.Parse(ranmu);
        if(ranmu.SkillId!=Ranmu.SourceSkillId||ranmu.Level!=Ranmu.Level||ranmu.ManaPointCost!=Ranmu.ManaCost)
            throw new InvalidDataException("blade_root_ranmu_source_configuration_domain");
        var fengmo=TumoSourceConfig.ReadFengmo(25,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"fengmo","25.lua")));
        _=FengmoRootFactor.Parse(fengmo);
        if(fengmo.SkillId!=Fengmo.SourceSkillId||fengmo.Level!=Fengmo.Level||fengmo.ManaPointCost!=Fengmo.ManaCost)
            throw new InvalidDataException("blade_root_fengmo_source_configuration_domain");
        if(BladeRootCombatArithmetic.Contract!=MobileBladeRootCombatContract.RulesId||!MobileBladeRootCombatContract.IsCatalogShapeValid(All))
            throw new InvalidDataException("blade_root_combat_configuration_domain");
    }
}
