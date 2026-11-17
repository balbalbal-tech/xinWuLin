namespace Jianxia2.Shared;

// Closed, code-owned wire shapes for the current root catalog. This is not a
// registration API, a Lua/source proof, a mana capability or a learned-skill grant.
// Domain negotiation, exact server digests, held-root identity and health/target
// policies remain enforced by their existing owners. Demo22 is a separate catalog.
internal static class MobileBladeRootAdmissionShapes
{
    private readonly record struct Shape(int Source, int Display, string Id, int Level,
        int Mana, int CooldownMs, uint Chant, uint Channel, uint Cast, int NormalStop, MobileBladeFollowupDefinition? Followup=null);

    // Order is part of the current catalog. No mutable collection or row escapes this class.
    private static readonly IReadOnlyList<Shape> Rows=Array.AsReadOnly(new[]
    {
        new Shape(2359,1038,MobileBladeRootCombatContract.TumoDefinitionId,1,1,1500,0,666,266,1000),
        new Shape(2360,11027,MobileBladeRootCombatContract.WubuDefinitionId,1,1,5000,0,500,500,1000),
        new Shape(24,11036,MobileBladeRootCombatContract.ZhanmoDefinitionId,1,2,2000,0,666,333,1000),
        new Shape(27,11037,MobileBladeRootCombatContract.RanmuDefinitionId,1,5,4000,0,666,333,1034),
        new Shape(25,11040,MobileBladeRootCombatContract.FengmoDefinitionId,1,3,3000,0,600,433,1034),
        new Shape(28,11041,MobileBladeRootCombatContract.WuchangDefinitionId,1,6,8000,0,600,266,1000,MobileBladeRootCombatContract.WuchangFollowup),
        new Shape(31,11038,MobileBladeRootCombatContract.DamoDefinitionId,1,14,6500,0,466,400,1301,MobileBladeRootCombatContract.DamoFollowup),
        new Shape(35,11069,MobileBladeRootCombatContract.LuohanDefinitionId,1,0,2000,0,166,300,1000),
        new Shape(36,11070,MobileBladeRootCombatContract.JiayeDefinitionId,1,0,2500,0,166,300,1000),
        new Shape(38,11072,MobileBladeRootCombatContract.WeituoDefinitionId,1,0,3000,0,166,300,1000),
        new Shape(39,11073,MobileBladeRootCombatContract.WenshuDefinitionId,1,0,3500,0,166,300,1000),
        new Shape(41,11075,MobileBladeRootCombatContract.DaxumiDefinitionId,1,0,4000,0,433,266,1000),
        new Shape(46,11046,MobileBladeRootCombatContract.FuhuDefinitionId,1,8,4500,633,0,433,1067)
    });

    internal static bool MatchesDefinition(MobileBladeActionDefinition? value)=>MatchesLegacyDefinition(value)||MobileBladeManaV2Contract.MatchesDefinition(value)||MobileSkillCostDomains.MatchesDefinition(value);
    internal static bool MatchesCatalog(IReadOnlyList<MobileBladeActionDefinition>? values)=>MatchesLegacyCatalog(values)||MobileBladeManaV2Contract.MatchesCatalog(values)||MobileSkillCostDomains.MatchesCatalogVersion(46,values);
    internal static bool MatchesLegacyDefinition(MobileBladeActionDefinition? value)=>
        HasDigestShape(value)&&(MobileAggregatedQiRecoveryContract.MatchesDefinition(value)||MobileAggregatedQiExtensionContract.MatchesDefinition(value)||MobileAggregatedQiRootContract.MatchesDefinition(value)||value!.AggregatedQiCost is null&&(Rows.Any(row=>Matches(row,value!))||MobilePlayerRootExtensionContract.MatchesDefinition(value)||MobilePlayerRootBatch2Contract.MatchesDefinition(value)||MobilePlayerRootWeaponContract.MatchesDefinition(value)||MobileMeihuaRootContract.MatchesDefinition(value)||MobileQiongtuRootContract.MatchesDefinition(value)||MobileGunsaoRootContract.MatchesDefinition(value)||MobileBawangRootContract.MatchesDefinition(value)||MobileMingjingRootContract.MatchesDefinition(value)||MobileLiuheRootContract.MatchesDefinition(value)));

    internal static bool MatchesLegacyCatalog(IReadOnlyList<MobileBladeActionDefinition>? values)
    {
        if(values is null||values.Count!=Rows.Count+MobilePlayerRootBatch2Contract.Current.Count+MobilePlayerRootWeaponContract.All.Count+8)return false;
        for(int i=0;i<Rows.Count;i++)
            if(!HasDigestShape(values[i])||values[i].AggregatedQiCost is not null||!Matches(Rows[i],values[i]))return false;
        int at=Rows.Count;
        foreach(var spec in MobilePlayerRootBatch2Contract.Current)
        {
            var d=values[at++];
            if(spec.DefinitionId==MobilePlayerRootBatch2Contract.YangyanDefinitionId)
            {if(d.DefinitionId!=MobileAggregatedQiRecoveryContract.YangyanDefinitionId||!MobileAggregatedQiRecoveryContract.MatchesDefinition(d))return false;}
            else if(d.DefinitionId!=spec.DefinitionId||d.AggregatedQiCost is not null||!MobilePlayerRootBatch2Contract.MatchesCurrent(d))return false;
        }
        foreach(var spec in MobilePlayerRootWeaponContract.All)
            if(values[at].DefinitionId!=spec.DefinitionId||values[at].AggregatedQiCost is not null||!MobilePlayerRootWeaponContract.MatchesDefinition(values[at++]))return false;
        if(values[at].DefinitionId!=MobileAggregatedQiRecoveryContract.MeihuaDefinitionId||!MobileAggregatedQiRecoveryContract.MatchesDefinition(values[at++]))return false;
        if(values[at].DefinitionId!=MobileAggregatedQiRecoveryContract.LieyangDefinitionId||!MobileAggregatedQiRecoveryContract.MatchesDefinition(values[at++]))return false;
        if(!MobileQiongtuRootContract.MatchesDefinition(values[at++]))return false;
        if(values[at].DefinitionId!=MobileAggregatedQiRecoveryContract.JingangDefinitionId||!MobileAggregatedQiRecoveryContract.MatchesDefinition(values[at++]))return false;
        if(!MobileGunsaoRootContract.MatchesDefinition(values[at++]))return false;
        if(!MobileBawangRootContract.MatchesDefinition(values[at++]))return false;
        if(!MobileMingjingRootContract.MatchesDefinition(values[at++]))return false;
        return MobileLiuheRootContract.MatchesDefinition(values[at]);
    }

    internal static bool ContainsDefinitionId(string? id)=>MobileSkillCostDomains.IsConfigured(id)||MobileBladeManaV2Contract.IsV2(id)||MobileAggregatedQiRecoveryContract.IsResourceDefinition(id)||MobileAggregatedQiExtensionContract.IsResourceDefinition(id)||MobileAggregatedQiRootContract.IsResourceDefinition(id)||Rows.Any(row=>row.Id==id)||(MobilePlayerRootExtensionContract.Find(id)??MobilePlayerRootBatch2Contract.Find(id)??MobilePlayerRootWeaponContract.Find(id)??MobileMeihuaRootContract.Find(id)??MobileQiongtuRootContract.Find(id)??MobileGunsaoRootContract.Find(id)??MobileBawangRootContract.Find(id)??MobileMingjingRootContract.Find(id)??MobileLiuheRootContract.Find(id)) is not null;

    internal static bool HasFollowup(string? id)=>MobileQiongtuRootContract.IsQiongtu(id)||Rows.Any(row=>row.Id==(MobileSkillCostDomains.LegacyDefinitionId(id)??MobileBladeManaV2Contract.LegacyDefinitionIdForV2(id)??id)&&row.Followup is not null);

    internal static MobileBladeCooldownPolicy? CooldownFor(string? id)
    {
        id=MobileSkillCostDomains.LegacyDefinitionId(id)??MobileBladeManaV2Contract.LegacyDefinitionIdForV2(id)??id;
        foreach(var row in Rows)
            if(row.Id==id)return row.Source switch
            {
                35=>new(MobileLuohanRootContract.CooldownPolicyId,1,row.CooldownMs),
                36=>new(MobileJiayeRootContract.CooldownPolicyId,1,row.CooldownMs),
                38=>new(MobileWeituoRootContract.CooldownPolicyId,1,row.CooldownMs),
                39=>new(MobileWenshuRootContract.CooldownPolicyId,1,row.CooldownMs),
                41=>new(MobileDaxumiRootContract.CooldownPolicyId,1,row.CooldownMs),
                46=>new(MobileFuhuRootContract.CooldownPolicyId,1,row.CooldownMs),
                _=>new(MobileBladeCooldownContract.PolicyId,MobileBladeCooldownContract.Version,row.CooldownMs)
            };
        return MobileAggregatedQiRecoveryContract.Find(id)?.Cooldown??MobileAggregatedQiExtensionContract.Find(id)?.Cooldown??MobileAggregatedQiRootContract.Find(id)?.Cooldown??(MobilePlayerRootExtensionContract.Find(id)??MobilePlayerRootBatch2Contract.Find(id)??MobilePlayerRootWeaponContract.Find(id)??MobileMeihuaRootContract.Find(id)??MobileQiongtuRootContract.Find(id)??MobileGunsaoRootContract.Find(id)??MobileBawangRootContract.Find(id)??MobileMingjingRootContract.Find(id)??MobileLiuheRootContract.Find(id))?.Cooldown;
    }
    // Exact sealed catalog12 canonical prefix. Appending a row cannot reinterpret old hashes.
    internal static string CooldownCanonicalRows=>string.Join("|",Rows.Take(7).Select(row=>FormattableString.Invariant($"{row.Source}:{row.Display}:{row.Id}:{row.CooldownMs}")));

    internal static MobileBladeCastRequirement? RequirementFor(string? id)
    {
        if(MobileSkillCostDomains.RequirementFor(id) is{} configured)return configured;
        if(MobileBladeManaV2Contract.RequirementFor(id) is{} current)return current;
        foreach(var row in Rows)
            if(row.Id==id)return new(MobileLuohanRootContract.RequirementPolicyId,1,
                row.Source==46?1010u:row.Source is 35 or 36 or 38 or 39 or 41?1005u:1001u,row.Source is 35 or 36 or 38 or 39 or 41?"gas":"mp",row.Source is 38 or 39 or 41?2:row.Source is 35 or 36?1:row.Mana);
        return MobileAggregatedQiRecoveryContract.Find(id)?.Requirement??MobileAggregatedQiExtensionContract.Find(id)?.Requirement??MobileAggregatedQiRootContract.Find(id)?.Requirement??(MobilePlayerRootExtensionContract.Find(id)??MobilePlayerRootBatch2Contract.Find(id)??MobilePlayerRootWeaponContract.Find(id)??MobileMeihuaRootContract.Find(id)??MobileQiongtuRootContract.Find(id)??MobileGunsaoRootContract.Find(id)??MobileBawangRootContract.Find(id)??MobileMingjingRootContract.Find(id)??MobileLiuheRootContract.Find(id))?.Requirement;
    }
    private static bool HasDigestShape(MobileBladeActionDefinition? value)=>
        value is not null&&value.ConfigurationDigest is{Length:64}&&value.ConfigurationDigest.All(char.IsAsciiHexDigit);
    private static bool Matches(Shape row,MobileBladeActionDefinition value)=>
        value.SourceSkillId==row.Source&&value.DisplaySkillId==row.Display&&value.DefinitionId==row.Id&&
        value.Level==row.Level&&value.ManaCost==row.Mana&&value.ChantMilliseconds==row.Chant&&
        value.ChannelMilliseconds==row.Channel&&value.CastMilliseconds==row.Cast&&value.NormalStopMilliseconds==row.NormalStop&&
        value.Followup==row.Followup&&value.Cooldown==CooldownFor(row.Id)&&value.Requirement==RequirementFor(row.Id);
}
