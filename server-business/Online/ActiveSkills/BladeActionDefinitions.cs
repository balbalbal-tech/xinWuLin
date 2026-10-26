using System.Security.Cryptography;
using System.Text;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Exact server configuration identity. Source readers verify actual original
// helper/script bytes separately at startup; neither row executes damage.
internal static class BladeActionDefinitions
{
    private const string HelperSha="1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818";
    private const string TumoSha="9160daae5aa50aefaac59ad0c53cbbba838775eddcdc841da565359af12dde66";
    private const string WubuSha="d08686628307318c2ac57d4bb2f2ba89624debab0b3f13a9519fe22ecf3f6479";
    internal static readonly MobileBladeActionDefinition Tumo=Create(2359,1038,MobileBladeActionContract.TumoDefinitionId,666,266,TumoSha);
    internal static readonly MobileBladeActionDefinition Wubu=Create(2360,11027,MobileBladeActionContract.WubuDefinitionId,500,500,WubuSha);
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu});
    internal static MobileBladeActionDefinition? Find(int display)=>display switch{1038=>Tumo,11027=>Wubu,_=>null};
    internal static MobileBladeActionDefinition? Find(string id)=>id switch
    {MobileBladeActionContract.TumoDefinitionId=>Tumo,MobileBladeActionContract.WubuDefinitionId=>Wubu,_=>null};
    private static MobileBladeActionDefinition Create(int source,int display,string id,uint channel,uint cast,string luaSha)
    {
        // Explicit culture-invariant ASCII recipe, not reflection/JSON order.
        string recipe=FormattableString.Invariant($"blade-action-config-v2|{id}|gs={source}|mobile={display}|level=1|mp=1|stages=0,{channel},{cast},0|new-stop=1000|new-idle-range=1.2|target=28732|weapon=0,3,53|no-damage|helper={HelperSha}|lua={luaSha}");
        return new(){SourceSkillId=source,DisplaySkillId=display,Level=1,ManaCost=1,DefinitionId=id,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=channel,CastMilliseconds=cast,NormalStopMilliseconds=1000};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        var helper=File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua"));
        var tumo=TumoSourceConfig.ReadOriginalLiteral("tumo",2359,1,helper,File.ReadAllBytes(Path.Combine(resourceRoot,"tumo","2359.lua")));
        var wubu=TumoSourceConfig.ReadOriginalLiteral("wubu",2360,1,helper,File.ReadAllBytes(Path.Combine(resourceRoot,"wubu","2360.lua")));
        if(tumo.SkillId!=Tumo.SourceSkillId||tumo.Level!=Tumo.Level||tumo.ManaPointCost!=Tumo.ManaCost||
           wubu.SkillId!=Wubu.SourceSkillId||wubu.Level!=Wubu.Level||wubu.ManaPointCost!=Wubu.ManaCost)
            throw new InvalidDataException("blade_action_source_configuration_domain");
    }
}
