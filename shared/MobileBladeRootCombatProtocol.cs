namespace Jianxia2.Shared;

// NEW isolated root-only combat test. This is not original GS magic12 dispatch,
// child-skill execution, original global RNG ownership, or a skill-learning grant.
public static class MobileBladeRootCombatContract
{
    public const string RuntimeMode="new-mobile-blade-root-combat-25-8-v1";
    public const string PolicyId="new-blade-gs2359-2360-root-combat-v1";
    public const int ActionCatalogVersion=4;
    public const string CatalogFreshError="blade_root_catalog4_requires_new_fresh_save";
    public const string TumoDefinitionId="gs2359-mobile1038-l1-root-combat-v1";
    public const string WubuDefinitionId="gs2360-mobile11027-l1-root-combat-v1";
    public const string ZhanmoDefinitionId="gs24-mobile11036-l1-root-combat-v1";
    public const string RulesId="NEW-blade-root-five10-Type0-neutral-Series0-v1";
    public const uint TargetUid=28732;
    public static bool IsDefinitionShapeValid(MobileBladeActionDefinition? d)
    {
        if(d is null||d.Level!=1||d.ChantMilliseconds!=0||d.NormalStopMilliseconds!=1000||
            d.ConfigurationDigest is not{Length:64}||!d.ConfigurationDigest.All(char.IsAsciiHexDigit))return false;
        return d.SourceSkillId==2359&&d.DisplaySkillId==1038&&d.DefinitionId==TumoDefinitionId&&d.ManaCost==1&&d.ChannelMilliseconds==666&&d.CastMilliseconds==266||
            d.SourceSkillId==2360&&d.DisplaySkillId==11027&&d.DefinitionId==WubuDefinitionId&&d.ManaCost==1&&d.ChannelMilliseconds==500&&d.CastMilliseconds==500||
            d.SourceSkillId==24&&d.DisplaySkillId==11036&&d.DefinitionId==ZhanmoDefinitionId&&d.ManaCost==2&&d.ChannelMilliseconds==666&&d.CastMilliseconds==333;
    }
    public static bool IsCatalogShapeValid(IReadOnlyList<MobileBladeActionDefinition>? values)=>
        values is{Count:3}&&IsDefinitionShapeValid(values[0])&&IsDefinitionShapeValid(values[1])&&IsDefinitionShapeValid(values[2])&&
        values[0].SourceSkillId==2359&&values[1].SourceSkillId==2360&&values[2].SourceSkillId==24;
    public static bool IsWitnessShapeValid(MobileBladeRootImpactWitness? w)=>w is not null&&w.TargetUid==TargetUid&&HasWitnessValues(w);
    internal static bool HasWitnessValues(MobileBladeRootImpactWitness? w)=>w is not null&&
        w.CastSerial>0&&w.CastInstance>0&&w.DefinitionId is TumoDefinitionId or WubuDefinitionId or ZhanmoDefinitionId&&
        w.TargetCreationGeneration>0&&w.Ordinal==1&&
        w.TargetHealth is null&&w.MaximumHp==144&&w.HpBefore is >0 and <=144&&w.HpAfter>=0&&w.HpAfter<=w.HpBefore&&
        w.Damage==w.HpBefore-w.HpAfter&&w.AttackResult is 1 or 2&&
        (w.AttackResult!=1||w.Damage==0);
}

// One-shot NEW witness on the existing2961 channel for the original176, which
// carries no cast serial. The surrounding state binds current character,
// generation, movement-session/scope and monotonic StateSequence. Only the
// captured accepted root may consume it; catalog/state refresh is not authority.
public sealed record MobileBladeRootImpactWitness
{
    public uint CastSerial{get;init;}
    public ulong CastInstance{get;init;}
    public string DefinitionId{get;init;}="";
    public uint TargetUid{get;init;}
    public long TargetCreationGeneration{get;init;}
    public int Ordinal{get;init;}
    public int AttackResult{get;init;}
    public long Damage{get;init;}
    public long HpBefore{get;init;}
    public long HpAfter{get;init;}
    public long MaximumHp{get;init;}
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public MobileBladeTargetHealthPolicy? TargetHealth{get;init;}
}
