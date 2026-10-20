namespace Jianxia2.Shared;

// NEW replacement of the isolated v1 action demo. Existing2960/2961 remain the
// state transport;187 already identifies the requested display skill.
public static class MobileBladeActionContract
{
    public const string RuntimeMode="new-mobile-blade-action-demo-25-8-v2";
    public const string PolicyId="new-blade-gs2359-2360-mobile1038-11027-action-demo-v2";
    public const string LegacyReplacementError="mobile_tumo_v1_replaced_use_blade_action_demo_fresh_v2";
    public const string LegacySaveError="blade_demo_old_save_requires_separate_fresh_file";
    public const int ActionCatalogVersion=2;
    public const string TumoDefinitionId="gs2359-mobile1038-l1-action-v1";
    public const string WubuDefinitionId="gs2360-mobile11027-l1-action-v1";

    // Client validation of the finite wire catalog. It does not read GS Lua,
    // prove a server startup, or gate client appearance resources by their hash.
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)
    {
        if(d is null||d.AggregatedQiCost is not null||d.Level!=1||d.ManaCost!=1||d.ChantMilliseconds!=0||d.NormalStopMilliseconds!=1000||d.Followup is not null||d.Cooldown is not null||d.Requirement is not null||
           d.ConfigurationDigest is not{Length:64}||!d.ConfigurationDigest.All(char.IsAsciiHexDigit))return false;
        return d.SourceSkillId==2359&&d.DisplaySkillId==1038&&d.DefinitionId==TumoDefinitionId&&d.ChannelMilliseconds==666&&d.CastMilliseconds==266||
            d.SourceSkillId==2360&&d.DisplaySkillId==11027&&d.DefinitionId==WubuDefinitionId&&d.ChannelMilliseconds==500&&d.CastMilliseconds==500;
    }
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>
        values is{Count:2}&&IsDefinitionShapeValid(values[0])&&IsDefinitionShapeValid(values[1])&&
        values[0].SourceSkillId==2359&&values[1].SourceSkillId==2360;
}
public sealed record MobileBladeActionDefinition
{
    public string DefinitionId{get;init;}="";
    public string ConfigurationDigest{get;init;}="";
    public int SourceSkillId{get;init;}
    public int DisplaySkillId{get;init;}
    public int Level{get;init;}
    public int ManaCost{get;init;}
    public uint ChantMilliseconds{get;init;}
    public uint ChannelMilliseconds{get;init;}
    public uint CastMilliseconds{get;init;}
    public int NormalStopMilliseconds{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeFollowupDefinition? Followup{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeCooldownPolicy? Cooldown{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeCastRequirement? Requirement{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileAggregatedQiCost? AggregatedQiCost{get;init;}
}

// One closed NEW continuation. It is not a separately selectable or free skill.
public sealed record MobileBladeFollowupDefinition(int SourceSkillId,int Level,int DelayAcceptedCoreFrames,string PolicyId);
