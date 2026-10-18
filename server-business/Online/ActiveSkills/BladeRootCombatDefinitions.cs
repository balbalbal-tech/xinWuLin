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
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu});
    internal static MobileBladeActionDefinition? Find(int display)=>display switch{1038=>Tumo,11027=>Wubu,_=>null};
    internal static MobileBladeActionDefinition? Find(string id)=>id switch
    {MobileBladeRootCombatContract.TumoDefinitionId=>Tumo,MobileBladeRootCombatContract.WubuDefinitionId=>Wubu,_=>null};
    private static MobileBladeActionDefinition Create(int source,int display,string id,uint channel,uint cast,string luaSha)
    {
        string recipe=FormattableString.Invariant($"blade-root-combat-config-v1|{id}|gs={source}|mobile={display}|level=1|mp=1|stages=0,{channel},{cast},0|new-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={luaSha}|rules={BladeRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=source,DisplaySkillId=display,Level=1,ManaCost=1,DefinitionId=id,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=channel,CastMilliseconds=cast,NormalStopMilliseconds=1000};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        BladeActionDefinitions.ValidateOriginalSources(resourceRoot);
        if(BladeRootCombatArithmetic.Contract!=MobileBladeRootCombatContract.RulesId||!MobileBladeRootCombatContract.IsCatalogShapeValid(All))
            throw new InvalidDataException("blade_root_combat_configuration_domain");
    }
}
