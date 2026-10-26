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
    private static readonly MobileBladeActionDefinition Catalog9Tumo=Create(2359,1038,MobileBladeRootCombatContract.TumoDefinitionId,666,266,TumoSha);
    private static readonly MobileBladeActionDefinition Catalog9Wubu=Create(2360,11027,MobileBladeRootCombatContract.WubuDefinitionId,500,500,WubuSha);
    private const string ZhanmoSha="3e658e5f23f49ed9092274b4fb9d74ff6e842bc8cc1c71a52fc1be5ab048c635";
    private static readonly MobileBladeActionDefinition Catalog9Zhanmo=CreateZhanmo();
    private const string RanmuSha="49a0100ca10f8da845e06c433fabceb19348d8d955001ac624852f8323ae0dd0";
    private static readonly MobileBladeActionDefinition Catalog9Ranmu=CreateRanmu();
    private const string FengmoSha="20c032d633f9c00f843bc8f60a9f09c0a6fd3290b207b7874975631b3e64920e";
    private static readonly MobileBladeActionDefinition Catalog9Fengmo=CreateFengmo();
    private const string WuchangSha="c07b30b2f77a523e52b87752901525d85c73d29a29d45def4b1e4e35a9798e3d";
    private static readonly MobileBladeActionDefinition Catalog9Wuchang=CreateWuchang();
    private const string DamoSha="7977e4f4026c0bd01a52caa958c55269dcba25696c2541817a7c013849f54150";
    internal static readonly MobileBladeActionDefinition LegacyDamo=CreateDamo();
    private static readonly MobileBladeActionDefinition Catalog9Damo=CreateDamoFollowup(LegacyDamo);
    // Frozen pre-passive records are used only to recognize exact legacy saves.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog9All{get;}=Array.AsReadOnly(new[]{Catalog9Tumo,Catalog9Wubu,Catalog9Zhanmo,Catalog9Ranmu,Catalog9Fengmo,Catalog9Wuchang,Catalog9Damo});
    private static readonly MobileBladeActionDefinition Catalog11Tumo=WithDachengPassive(Catalog9Tumo);
    private static readonly MobileBladeActionDefinition Catalog11Wubu=WithDachengPassive(Catalog9Wubu);
    private static readonly MobileBladeActionDefinition Catalog11Zhanmo=WithDachengPassive(Catalog9Zhanmo);
    private static readonly MobileBladeActionDefinition Catalog11Ranmu=WithDachengPassive(Catalog9Ranmu);
    private static readonly MobileBladeActionDefinition Catalog11Fengmo=WithDachengPassive(Catalog9Fengmo);
    private static readonly MobileBladeActionDefinition Catalog10Wuchang=WithDachengPassive(Catalog9Wuchang);
    private static readonly MobileBladeActionDefinition Catalog11Wuchang=WithWuchangFollowup(Catalog10Wuchang);
    private static readonly MobileBladeActionDefinition Catalog11Damo=WithDachengPassive(Catalog9Damo);
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog10All{get;}=Array.AsReadOnly(new[]{Catalog11Tumo,Catalog11Wubu,Catalog11Zhanmo,Catalog11Ranmu,Catalog11Fengmo,Catalog10Wuchang,Catalog11Damo});
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog11All{get;}=Array.AsReadOnly(new[]{Catalog11Tumo,Catalog11Wubu,Catalog11Zhanmo,Catalog11Ranmu,Catalog11Fengmo,Catalog11Wuchang,Catalog11Damo});
    private static readonly MobileBladeActionDefinition Catalog12Tumo=WithCooldown(Catalog11Tumo);
    private static readonly MobileBladeActionDefinition Catalog12Wubu=WithCooldown(Catalog11Wubu);
    private static readonly MobileBladeActionDefinition Catalog12Zhanmo=WithCooldown(Catalog11Zhanmo);
    private static readonly MobileBladeActionDefinition Catalog12Ranmu=WithCooldown(Catalog11Ranmu);
    private static readonly MobileBladeActionDefinition Catalog12Fengmo=WithCooldown(Catalog11Fengmo);
    private static readonly MobileBladeActionDefinition Catalog12Wuchang=WithCooldown(Catalog11Wuchang);
    private static readonly MobileBladeActionDefinition Catalog12Damo=WithCooldown(Catalog11Damo);
    // Exact sealed catalog12 records remain available only for legacy recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog12All{get;}=Array.AsReadOnly(new[]{Catalog12Tumo,Catalog12Wubu,Catalog12Zhanmo,Catalog12Ranmu,Catalog12Fengmo,Catalog12Wuchang,Catalog12Damo});
    internal static readonly MobileBladeActionDefinition Tumo=WithRequirement(Catalog12Tumo);
    internal static readonly MobileBladeActionDefinition Wubu=WithRequirement(Catalog12Wubu);
    internal static readonly MobileBladeActionDefinition Zhanmo=WithRequirement(Catalog12Zhanmo);
    internal static readonly MobileBladeActionDefinition Ranmu=WithRequirement(Catalog12Ranmu);
    internal static readonly MobileBladeActionDefinition Fengmo=WithRequirement(Catalog12Fengmo);
    internal static readonly MobileBladeActionDefinition Wuchang=WithRequirement(Catalog12Wuchang);
    internal static readonly MobileBladeActionDefinition Damo=WithRequirement(Catalog12Damo);
    internal static readonly MobileBladeActionDefinition Luohan=WithRequirement(WithCooldown(WithDachengPassive(CreateLuohan())));
    // Exact catalog13 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog13All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan});
    internal static readonly MobileBladeActionDefinition Jiaye=WithCooldown(WithDachengPassive(CreateJiaye()));
    // Exact catalog14 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog14All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye});
    internal static readonly MobileBladeActionDefinition Weituo=WithCooldown(WithDachengPassive(CreateWeituo()));
    // Exact catalog15 records are retained for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog15All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo});
    internal static readonly MobileBladeActionDefinition Wenshu=WithCooldown(WithDachengPassive(CreateWenshu()));
    // Exact catalog16 records remain only for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog16All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu});
    internal static readonly MobileBladeActionDefinition Daxumi=WithCooldown(WithDachengPassive(CreateDaxumi()));
    // Exact catalog17 records remain for named legacy-save recognition.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog17All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu,Daxumi});
    internal static readonly MobileBladeActionDefinition Fuhu=WithCooldown(WithDachengPassive(CreateFuhu()));
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog18All{get;}=Array.AsReadOnly(new[]{Tumo,Wubu,Zhanmo,Ranmu,Fengmo,Wuchang,Damo,Luohan,Jiaye,Weituo,Wenshu,Daxumi,Fuhu});
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog19All{get;}=Array.AsReadOnly(Catalog18All.Concat(MobilePlayerRootExtensionContract.All.Select(s=>MobilePlayerRootExtensionContract.Definition(s))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog20All{get;}=Array.AsReadOnly(Catalog18All.Concat(MobilePlayerRootBatch2Contract.Current.Select(s=>MobilePlayerRootBatch2Contract.Definition(s))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog21All{get;}=Array.AsReadOnly(Catalog20All.Concat(MobilePlayerRootWeaponContract.All.Select(s=>MobilePlayerRootWeaponContract.Definition(s))).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog22All{get;}=Array.AsReadOnly(Catalog21All.Append(MobileMeihuaRootContract.Definition()).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog23All{get;}=Array.AsReadOnly(Catalog22All.Select(d=>d.DefinitionId==MobilePlayerRootBatch2Contract.YangyanDefinitionId?MobileAggregatedQiRootContract.Yangyan():d).Append(MobileAggregatedQiRootContract.Lieyang()).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog28All{get;}=Array.AsReadOnly(Catalog23All.Select(d=>d.DefinitionId switch{MobileAggregatedQiRootContract.YangyanDefinitionId=>MobileAggregatedQiExtensionContract.Yangyan(),MobileAggregatedQiRootContract.LieyangDefinitionId=>MobileAggregatedQiExtensionContract.Lieyang(),MobileMeihuaRootContract.DefinitionId=>MobileAggregatedQiExtensionContract.Meihua(),_=>d}).Append(MobileQiongtuRootContract.Definition()).Append(MobileAggregatedQiExtensionContract.Jingang()).ToArray());
    // Exact published catalog36 prefix, including Gunsao, Bawang and all Qi v4 identities.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog36All{get;}=Array.AsReadOnly(Catalog28All.Append(MobileGunsaoRootContract.Definition()).Append(MobileBawangRootContract.Definition()).ToArray());
    // Exact catalogue40 source retains Mingjing and all four historical Qi v4 identities.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog40All{get;}=Array.AsReadOnly(Catalog36All.Append(MobileMingjingRootContract.Definition()).ToArray());
    // Candidate43 changes only the four named Qi families; all other current40 roots stay exact.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog43All{get;}=Array.AsReadOnly(Catalog40All.Select(d=>d.DefinitionId switch{MobileAggregatedQiExtensionContract.YangyanDefinitionId=>MobileAggregatedQiRecoveryContract.Yangyan(),MobileAggregatedQiExtensionContract.LieyangDefinitionId=>MobileAggregatedQiRecoveryContract.Lieyang(),MobileAggregatedQiExtensionContract.MeihuaDefinitionId=>MobileAggregatedQiRecoveryContract.Meihua(),MobileAggregatedQiExtensionContract.JingangDefinitionId=>MobileAggregatedQiRecoveryContract.Jingang(),_=>d}).ToArray());
    // Candidate44 appends only source110; compiled candidate43 prefix stays byte-exact.
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog44All{get;}=Array.AsReadOnly(Catalog43All.Append(MobileLiuheRootContract.Definition()).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> Catalog45All{get;}=Array.AsReadOnly(Catalog44All.Select(MobileBladeManaV2Contract.Upgrade).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> All{get;}=Array.AsReadOnly(Catalog45All.Select(MobileSkillCostDomains.Upgrade).ToArray());
    internal static IReadOnlyList<MobileBladeActionDefinition> For(int catalog)=>catalog switch{44=>Catalog44All,45=>Catalog45All,46=>All,_=>throw new InvalidOperationException("root_cost_catalog")};
    internal static MobileBladeActionDefinition? Find(int display,int catalog)=>For(catalog).FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static IReadOnlyList<MobileBladeActionDefinition> For(bool v2)=>v2?Catalog45All:Catalog44All;
    internal static MobileBladeActionDefinition? Find(int display,bool v2)=>For(v2).FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static MobileBladeActionDefinition? Find(int display)=>All.FirstOrDefault(d=>d.DisplaySkillId==display);
    internal static MobileBladeActionDefinition? Find(string id)=>All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog45All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog44All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog43All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog40All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog36All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog28All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog23All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog22All.FirstOrDefault(d=>d.DefinitionId==id)??Catalog19All.FirstOrDefault(d=>d.DefinitionId==id);
    internal static MobileBladeActionDefinition WithRequirement(MobileBladeActionDefinition original)
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(original.DefinitionId)??throw new InvalidDataException("blade_root_requirement_definition");
        string recipe=FormattableString.Invariant($"blade-root-requirement-config-v1|base-definition={original.ConfigurationDigest}|policy={requirement.PolicyId}|version={requirement.Version}|weapon={requirement.WeaponType}|cost={requirement.CostKind}|amount={requirement.Amount}|rules={MobileLuohanRootContract.CanonicalRules}");
        return original with{Requirement=requirement,ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static MobileBladeActionDefinition CreateLuohan()
    {
        // Original display defaults0/166/300/0 are source presentation data.
        // Primary damage on195 and normalStop1000 are the NEW single-root
        // schedule; the0.4666667 key tail is not extended to the stop threshold.
        string recipe=FormattableString.Invariant($"blade-root-luohan-config-v1|{MobileBladeRootCombatContract.LuohanDefinitionId}|gs=35|mobile=11069|level=1|mp=0|gas=1|source-stages=0,166,300,0|new-impact=195|new-stop=1000|original-key-extent=466.6667|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,0,3|source={MobilePracticeSkillPolicy.SourceSha256}|rules={LuohanRootCombatArithmetic.CanonicalRules}|no-fetter177178");
        return new(){SourceSkillId=35,DisplaySkillId=11069,Level=1,ManaCost=0,DefinitionId=MobileBladeRootCombatContract.LuohanDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
    }
    internal static MobileBladeActionDefinition CreateJiaye()
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.JiayeDefinitionId)
            ??throw new InvalidDataException("jiaye_root_requirement");
        // Preserve original0.6s key tail inside the NEW serialized1s stop envelope.
        // The source Lua NextWait6 differs from table default9; neither is executed.
        string recipe=FormattableString.Invariant($"jiaye-root-config-v1|{MobileBladeRootCombatContract.JiayeDefinitionId}|gs=36|mobile=11070|level=1|mp=0|gas=1|source-stages=0,166,300,0|new-impact=195|new-stop=1000|original-key-extent=600|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,0,3|source={MobilePracticeSkillPolicy.SecondSourceSha256}|requirement={requirement.PolicyId}:{requirement.Version}:{requirement.WeaponType}:{requirement.CostKind}:{requirement.Amount}|rules={JiayeRootCombatArithmetic.CanonicalRules}|admission={MobileJiayeRootContract.CanonicalRules}|no-fetter179180");
        return new(){SourceSkillId=36,DisplaySkillId=11070,Level=1,ManaCost=0,DefinitionId=MobileBladeRootCombatContract.JiayeDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),Requirement=requirement,
            ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
    }
    internal static MobileBladeActionDefinition CreateWeituo()
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.WeituoDefinitionId)
            ??throw new InvalidDataException("weituo_root_requirement");
        // Source0.6s keys and serialized1s envelope are separate from NEW195
        // primary timing; no original Next182/183 or two-missile dispatch runs.
        string recipe=FormattableString.Invariant($"weituo-root-config-v1|{MobileBladeRootCombatContract.WeituoDefinitionId}|gs=38|mobile=11072|level=1|mp=0|gas=2|source-stages=0,166,300,0|new-impact=195|new-stop=1000|original-key-extent=600|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,0,3|source={MobilePracticeSkillPolicy.WeituoSourceSha256}|requirement={requirement.PolicyId}:{requirement.Version}:{requirement.WeaponType}:{requirement.CostKind}:{requirement.Amount}|rules={WeituoRootCombatArithmetic.CanonicalRules}|admission={MobileWeituoRootContract.CanonicalRules}|source-former35876-NEW-direct-selection|no-fetter182183-or-two-missiles");
        return new(){SourceSkillId=38,DisplaySkillId=11072,Level=1,ManaCost=0,DefinitionId=MobileBladeRootCombatContract.WeituoDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),Requirement=requirement,
            ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
    }
    internal static MobileBladeActionDefinition CreateWenshu()
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.WenshuDefinitionId)
            ??throw new InvalidDataException("wenshu_root_requirement");
        // Source0.43333337s keys and serialized1s envelope are separate from
        // NEW195 primary timing; source LuaBurst8/table27 and Former35876
        // remain evidence only, not native combo or two-missile execution.
        string recipe=FormattableString.Invariant($"wenshu-root-config-v1|{MobileBladeRootCombatContract.WenshuDefinitionId}|gs=39|mobile=11073|level=1|mp=0|gas=2|source-stages=0,166,300,0|new-impact=195|new-stop=1000|original-key-extent=433.33337|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,0,3|source={MobilePracticeSkillPolicy.WenshuSourceSha256}|requirement={requirement.PolicyId}:{requirement.Version}:{requirement.WeaponType}:{requirement.CostKind}:{requirement.Amount}|rules={WenshuRootCombatArithmetic.CanonicalRules}|admission={MobileWenshuRootContract.CanonicalRules}|source-LuaBurst8-tableBurst27-former35876-NEW-direct-selection|no-fetter184185-or-two-missiles");
        return new(){SourceSkillId=39,DisplaySkillId=11073,Level=1,ManaCost=0,DefinitionId=MobileBladeRootCombatContract.WenshuDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),Requirement=requirement,
            ChantMilliseconds=0,ChannelMilliseconds=166,CastMilliseconds=300,NormalStopMilliseconds=1000};
    }
    internal static MobileBladeActionDefinition CreateDaxumi()
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.DaxumiDefinitionId)
            ??throw new InvalidDataException("daxumi_root_requirement");
        string recipe=FormattableString.Invariant($"daxumi-root-config-v1|{MobileBladeRootCombatContract.DaxumiDefinitionId}|gs=41|mobile=11075|level=1|mp=0|gas=2|source-stages=0,433,266,0|new-impact=195|new-stop=1000|original-key-extent=700.00005|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,0,3|source={MobilePracticeSkillPolicy.DaxumiSourceSha256}|requirement={requirement.PolicyId}:{requirement.Version}:{requirement.WeaponType}:{requirement.CostKind}:{requirement.Amount}|rules={DaxumiRootCombatArithmetic.CanonicalRules}|admission={MobileDaxumiRootContract.CanonicalRules}|current-target-owned-NEW-defense-policy-accepted-snapshot|source-Former38-NEW-direct-selection|no186187-missile-or-native-defense-restoration");
        return new(){SourceSkillId=41,DisplaySkillId=11075,Level=1,ManaCost=0,DefinitionId=MobileBladeRootCombatContract.DaxumiDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),Requirement=requirement,
            ChantMilliseconds=0,ChannelMilliseconds=433,CastMilliseconds=266,NormalStopMilliseconds=1000};
    }
    internal static MobileBladeActionDefinition CreateFuhu()
    {
        var requirement=MobileLuohanRootContract.RequirementForDefinitionId(MobileBladeRootCombatContract.FuhuDefinitionId)
            ??throw new InvalidDataException("fuhu_root_requirement");
        string recipe=FormattableString.Invariant($"fuhu-root-config-v1|{MobileBladeRootCombatContract.FuhuDefinitionId}|gs=46|mobile=11046|level=1|mp=8|gas=0|source-stages=633,0,433,0|new-impact=195-after-chant633|new-stop=1067|original-key-extent=1066.6667|original-clip-stop=1000|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,8,86|source={MobilePracticeSkillPolicy.FuhuSourceSha256}|requirement={requirement.PolicyId}:{requirement.Version}:{requirement.WeaponType}:{requirement.CostKind}:{requirement.Amount}|rules={FuhuRootCombatArithmetic.CanonicalRules}|admission={MobileFuhuRootContract.CanonicalRules}|NEW-real-staff-third-instance-direct-selection-knownEnemy-95cap-Series0neutral100|no195196-missile4-native-learning");
        return new(){SourceSkillId=46,DisplaySkillId=11046,Level=1,ManaCost=8,DefinitionId=MobileBladeRootCombatContract.FuhuDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),Requirement=requirement,
            ChantMilliseconds=633,ChannelMilliseconds=0,CastMilliseconds=433,NormalStopMilliseconds=1067};
    }
    internal static MobileBladeActionDefinition WithCooldown(MobileBladeActionDefinition original)
    {
        var policy=MobileBladeCooldownContract.ForDefinitionId(original.DefinitionId)??throw new InvalidDataException("blade_root_cooldown_definition");
        string recipe=FormattableString.Invariant($"blade-root-cooldown-config-v1|base-definition={original.ConfigurationDigest}|policy={policy.PolicyId}|version={policy.Version}|duration-ms={policy.DurationMs}|rules={MobileBladeCooldownContract.CanonicalRules}");
        return original with{Cooldown=policy,ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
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
    private static MobileBladeActionDefinition CreateWuchang()
    {
        // Source28 supplies MP6/X140/Series7, UseAR0/TargetType1 and an
        // independent Next1910. The current known-Enemy selection and95%
        // sampling remain NEW; no knockback, Next, child or missile executes.
        // Original display0/600/266/0, Ready700/null and key tail866.66673ms
        // differ from serializedStop1000ms and this NEW normal-stop threshold.
        string recipe=FormattableString.Invariant($"blade-root-wuchang-config-v1|{MobileBladeRootCombatContract.WuchangDefinitionId}|gs=28|mobile=11041|level=1|mp=6|new-stages=0,600,266,0|new-stop=1000|original-ready=700|original-ready-scale=null|original-clip-stop=1000|original-key-extent=866.66673|original-use-ar=0|original-target-type=1|new-hit=existing95-percent|new-target=single-known-enemy|excluded=knockbackZ1,Next1910,Sub168,Missile58|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={WuchangSha}|rules={WuchangRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=28,DisplaySkillId=11041,Level=1,ManaCost=6,DefinitionId=MobileBladeRootCombatContract.WuchangDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=600,CastMilliseconds=266,NormalStopMilliseconds=1000};
    }
    private static MobileBladeActionDefinition CreateDamo()
    {
        // Original31 supplies MP14/X120/Series7/WeaponLimit40. Existing
        // Detail3 true-blade selection is NEW bounded admission, not complete
        // native equipment/learning restoration. IndependentNext172 is not run.
        // Original display stages0/466/400/433 and Ready1300 are source facts;
        // NEW stop1301 preserves the1.3000001 key tail, not render progress.
        string recipe=FormattableString.Invariant($"blade-root-damo-config-v1|{MobileBladeRootCombatContract.DamoDefinitionId}|gs=31|mobile=11038|level=1|mp=14|original-stages=0,466,400,433|new-stages=0,466,400|new-stop=1301|original-ready=1300|original-ready-scale=0.8|original-clip-stop=1000|original-key-extent=1300.0001|original-weapon-limit=40|new-weapon-admission=only-real-source-detail3|excluded=Next172-damage-and-vertigo,Sub173,Sub174,Missile59|new-idle-range=1.2|target=28732|map=8|maximum-hp=144|weapon=0,3,53|helper={HelperSha}|lua={DamoSha}|rules={DamoRootCombatArithmetic.CanonicalRules}");
        return new(){SourceSkillId=31,DisplaySkillId=11038,Level=1,ManaCost=14,DefinitionId=MobileBladeRootCombatContract.DamoDefinitionId,
            ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe))),
            ChantMilliseconds=0,ChannelMilliseconds=466,CastMilliseconds=400,NormalStopMilliseconds=1301};
    }
    private static MobileBladeActionDefinition CreateDamoFollowup(MobileBladeActionDefinition original)
    {
        // wait18 belongs to GS31, but its original clock/start event is unproved.
        // NEW: after the first committed impact, wait18 actually accepted Core
        // frames, then exactly one172 damage transaction on the held creation.
        var followup=MobileBladeRootCombatContract.DamoFollowup;
        string recipe=FormattableString.Invariant($"blade-root-damo-next-config-v1|base-definition={original.ConfigurationDigest}|source={followup.SourceSkillId}|level={followup.Level}|delay-accepted-core={followup.DelayAcceptedCoreFrames}|policy={followup.PolicyId}|lua=15d1a5ef2f1681a24b838d1bf9723244cbc0eab9add360f4bad4235d2b4b19c6|rules={DamoNextCombatArithmetic.CanonicalRules}|one-parent-MP14|same-creation|first-lethal-skip|no-vertigo-child173-child174-missile59");
        return original with{Followup=followup,ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static MobileBladeActionDefinition WithWuchangFollowup(MobileBladeActionDefinition original)
    {
        // Wait11 is on parent GS28; its original unit/start event is unproved.
        // This NEW same-creation once-only plan uses actual accepted Core frames.
        var followup=MobileBladeRootCombatContract.WuchangFollowup;
        string recipe=FormattableString.Invariant($"blade-root-wuchang-next-config-v1|base-definition={original.ConfigurationDigest}|source={followup.SourceSkillId}|level={followup.Level}|delay-accepted-core={followup.DelayAcceptedCoreFrames}|policy={followup.PolicyId}|lua=749a30a294c6835aeb3d8692995a67c7b6c94171624327af904d4a21f38c7cb5|rules={WuchangNextCombatArithmetic.CanonicalRules}|one-parent-MP6|same-creation|first-lethal-skip|no-knockback-child168-missile58");
        return original with{Followup=followup,ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static MobileBladeActionDefinition WithDachengPassive(MobileBladeActionDefinition original)
    {
        string recipe=FormattableString.Invariant($"blade-root-dacheng-config-v1|base-definition={original.ConfigurationDigest}|policy={MobileDachengPassiveContract.PolicyId}|lua={MobileDachengPassiveContract.SourceSha256}|rules={MobileDachengPassiveContract.CanonicalRules}");
        return original with{ConfigurationDigest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(recipe)))};
    }
    internal static void ValidateOriginalSources(string resourceRoot)
    {
        // A stale build projection must fail before gameplay; source proof below
        // remains mandatory. Regenerate, never manually synchronize two cost tables.
        foreach(var definition in Catalog44All.Where(d=>d.ManaCost>0))
            _=Jianxia2.Server.GS.WalkStep.ConfiguredSkillManaDebit.Require(
                definition.SourceSkillId,definition.DisplaySkillId,definition.Level,definition.ManaCost,true);
        foreach(var definition in All.Where(d=>MobileSkillCostDomains.IsConfigured(d.DefinitionId)))
        {
            if(!MobileSkillCostDomains.MatchesDefinition(definition))throw new InvalidDataException("registered_cost_host_shape");
            var cost=ConfiguredSkillResourceCost.Require(definition);
            if(cost.Kind=="mp")_=Jianxia2.Server.GS.WalkStep.ConfiguredSkillManaDebit.RequireDomain(MobileSkillCostDomains.DomainFor(definition.DefinitionId)!,MobileSkillCostDomains.SourceDigest,definition.SourceSkillId,definition.DisplaySkillId,definition.Level,definition.ManaCost);
        }
        PlayerRootExtensionDefinitions.ValidateOriginalSources(resourceRoot);
        LieyangSource.ValidateSource(resourceRoot);
        JingangSource.ValidateSource(resourceRoot);
        MobileJingangRootPolicy.ValidateSourceContract();
        BladeActionDefinitions.ValidateOriginalSources(resourceRoot);
        LuohanRootCombatArithmetic.ValidateSource();
        JiayeRootCombatArithmetic.ValidateSource();
        WeituoRootCombatArithmetic.ValidateSource();
        WenshuRootCombatArithmetic.ValidateSource();
        DaxumiRootCombatArithmetic.ValidateSource();
        FuhuRootCombatArithmetic.ValidateSource();
        _=DachengPassiveSource.Parse(TumoSourceConfig.ReadOriginalLiteral("dacheng",30,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"dacheng","30.lua"))));
        var zhanmo=TumoSourceConfig.ReadOriginalLiteral("zhanmo",24,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"zhanmo","24.lua")));
        _=ZhanmoRootFactor.Parse(zhanmo);
        if(zhanmo.SkillId!=Zhanmo.SourceSkillId||zhanmo.Level!=Zhanmo.Level||zhanmo.ManaPointCost!=Zhanmo.ManaCost)
            throw new InvalidDataException("blade_root_zhanmo_source_configuration_domain");
        var ranmu=TumoSourceConfig.ReadOriginalLiteral("ranmu",27,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"ranmu","27.lua")));
        _=RanmuRootFactor.Parse(ranmu);
        if(ranmu.SkillId!=Ranmu.SourceSkillId||ranmu.Level!=Ranmu.Level||ranmu.ManaPointCost!=Ranmu.ManaCost)
            throw new InvalidDataException("blade_root_ranmu_source_configuration_domain");
        var fengmo=TumoSourceConfig.ReadOriginalLiteral("fengmo",25,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"fengmo","25.lua")));
        _=FengmoRootFactor.Parse(fengmo);
        if(fengmo.SkillId!=Fengmo.SourceSkillId||fengmo.Level!=Fengmo.Level||fengmo.ManaPointCost!=Fengmo.ManaCost)
            throw new InvalidDataException("blade_root_fengmo_source_configuration_domain");
        var wuchang=TumoSourceConfig.ReadOriginalLiteral("wuchang",28,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"wuchang","28.lua")));
        _=WuchangRootFactor.Parse(wuchang);
        if(wuchang.SkillId!=Wuchang.SourceSkillId||wuchang.Level!=Wuchang.Level||wuchang.ManaPointCost!=Wuchang.ManaCost)
            throw new InvalidDataException("blade_root_wuchang_source_configuration_domain");
        //1910 damage is admitted only by the closed NEW followup contract.
        // Its original knockback and other child/missile effects stay unexecuted.
        WuchangRootFactor.ValidateNextConfiguration(TumoSourceConfig.ReadOriginalLiteral("wuchang",1910,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"wuchang","1910.lua"))));
        var damo=TumoSourceConfig.ReadOriginalLiteral("damo",31,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"damo","31.lua")));
        _=DamoRootFactor.Parse(damo);
        if(damo.SkillId!=Damo.SourceSkillId||damo.Level!=Damo.Level||damo.ManaPointCost!=Damo.ManaCost)
            throw new InvalidDataException("blade_root_damo_source_configuration_domain");
        //172 damage is admitted only by the closed NEW followup contract.
        // Original vertigo/children/missile remain source proof only.
        DamoRootFactor.ValidateNextConfiguration(TumoSourceConfig.ReadOriginalLiteral("damo",172,1,
            File.ReadAllBytes(Path.Combine(resourceRoot,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(resourceRoot,"damo","172.lua"))));
        if(BladeRootCombatArithmetic.Contract!=MobileBladeRootCombatContract.RulesId||!MobileBladeRootCombatContract.IsCatalogShapeValid(All))
            throw new InvalidDataException("blade_root_combat_configuration_domain");
    }
}
