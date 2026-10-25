using System.Security.Cryptography;
namespace Jianxia2.BusinessHost.ActiveSkills;

// Configuration values only. The magic names establish neither recovered native
// owner slots nor permission to learn/apply30 to an actual character.
internal sealed record DachengPassiveValues(int MaximumLifePercent, int MaximumManaPoints, int AccuracyPoints);
internal sealed class DachengPassiveSource
{
    internal const int SkillId=30,DisplayId=11045,Level=1;
    internal const string ScriptSha256="f35875b6ae08f616448a56833a65ab01dd20fac9c15575cc2fc0c97832f2ec7b";
    internal DachengPassiveValues Values{get;}
    private DachengPassiveSource(DachengPassiveValues values){Values=values;}
    private static readonly Lazy<DachengPassiveSource> OriginalSource=new(LoadOriginal);
    internal static DachengPassiveSource Original=>OriginalSource.Value;
    private static DachengPassiveSource LoadOriginal()
    {
        string root=Path.Combine(AppContext.BaseDirectory,"CombatSkills","Resources");
        return ReadOriginal(File.ReadAllBytes(Path.Combine(root,"native","skillfunctions.lua")),
            File.ReadAllBytes(Path.Combine(root,"dacheng","30.lua")));
    }
    // Fixed original paths/byte seals, never runtime-cost profile sources. Keep
    // the shared manifest/group/level/catalog/identity checks before static reading.
    internal static DachengPassiveSource ReadOriginal(ReadOnlySpan<byte> helper,ReadOnlySpan<byte> script)
    {
        var source=TumoSourceConfig.PrepareDachengOriginal(SkillId,Level,helper,script);
        if(helper.Length!=7016||script.Length!=1127||
            !Convert.ToHexString(SHA256.HashData(helper)).Equals("1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818",StringComparison.OrdinalIgnoreCase)||
            !Convert.ToHexString(SHA256.HashData(script)).Equals(ScriptSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("tumo_configuration_source_identity");
        // Static literal parsing only. The legacy ReadDacheng API invokes a Lua
        // reader; do not route the new configuration consumer through it.
        var records=SourceSkillLiteralReader.ReadLevel(source.Helper,source.Script,Level,source.MaximumLevel)
            .Select(r=>new TumoSourceRecord(r.Category,r.Index,r.Value)).ToArray();
        // Retain the manifest's per-category terminator budgets without querying
        // Lua: a category needs one slot beyond its emitted records.
        string[] categories=["SKILL_LEVEL_BASE_ATTRIB","SKILL_LEVEL_COST_ATTRIB","SKILL_LEVEL_MISSLE_ATTRIB",
            "SKILL_MAGIC_DAMAGE_ATTRIB","SKILL_MAGIC_STATE_ATTRIB","SKILL_MAGIC_IMME_ATTRIB"];
        for(int i=0;i<categories.Length;i++)
            if(records.Count(r=>r.Category==categories[i])>=source.CategoryQueryBudgets[i])
                throw new InvalidDataException("mana_source_unterminated");
        // Existing pure string classifier: no Reader, LuaVm or source execution.
        int? cost=OriginalManaBatch.ReadManaPointCost(records.Where(r=>r.Category=="SKILL_LEVEL_COST_ATTRIB").Select(r=>r.Value),
            0,int.MaxValue,"tumo_configuration_cost_shape");
        return Parse(new(SkillId,Level,records,cost));
    }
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
        var records=config.Records?.ToArray();
        if(records is null||!records.SequenceEqual(expected))
            throw new InvalidDataException("dacheng_source_exact_three_states");
        // The old exact source-shape gate remains intact. Consume its three Z
        // values; these names do not establish native slots or effect dispatch.
        return new(new(
            SourceMagicVectorParameters.Parse(records[0].Value,"state_life_max_percent_add").Z,
            SourceMagicVectorParameters.Parse(records[1].Value,"state_neili_max_point_add").Z,
            SourceMagicVectorParameters.Parse(records[2].Value,"state_accuracy_point_increase").Z));
    }
}
