namespace Jianxia2.BusinessHost.ActiveSkills;

// Configuration values only. The magic names establish neither recovered native
// owner slots nor permission to learn/apply30 to an actual character.
internal sealed record DachengPassiveValues(int MaximumLifePercent, int MaximumManaPoints, int AccuracyPoints);
internal sealed class DachengPassiveSource
{
    internal const int SkillId=30,DisplayId=11045,Level=1;
    internal const string ScriptSha256="f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b";
    internal DachengPassiveValues Values{get;}=new(5,10,20);
    private DachengPassiveSource(){}
    internal static DachengPassiveSource Parse(TumoSourceConfiguration config)
    {
        ArgumentNullException.ThrowIfNull(config);
        if(config.SkillId!=SkillId||config.Level!=Level||config.ManaPointCost is not null)
            throw new NotSupportedException("dacheng_source_identity_or_cost");
        TumoSourceRecord[] expected=
        [
            new("SKILL_MAGIC_STATE_ATTRIB",1,"state_life_max_percent_add,0,0,0,0,0,0,0,0,0,5,0,0,0,100,100"),
            new("SKILL_MAGIC_STATE_ATTRIB",2,"state_neili_max_point_add,0,0,0,0,0,0,0,0,0,10,0,0,0,100,100"),
            new("SKILL_MAGIC_STATE_ATTRIB",3,"state_accuracy_point_increase,0,0,0,0,0,0,0,0,0,20,0,0,0,100,100")
        ];
        if(config.Records is null||!config.Records.SequenceEqual(expected))
            throw new InvalidDataException("dacheng_source_exact_three_states");
        return new();
    }
}
