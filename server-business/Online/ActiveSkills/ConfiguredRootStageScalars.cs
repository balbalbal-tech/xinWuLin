namespace Jianxia2.BusinessHost.ActiveSkills;

// Reuses deployed pinned sources: existing Luohan35 levels1-7 and three L1 roots.
// Child providers never enter this binding; no level admission is added.
internal static class ConfiguredRootStageScalars
{
    private sealed record Parameters(SourceLevelScalarParameters Scalars,SourceRootMagicParameters Magic);
    private static readonly IReadOnlyDictionary<(int Source,int Level),Lazy<Parameters>> Values=
        Enumerable.Range(1,7).Select(level=>(Source:35,Level:level))
            .Concat(new[]{(Source:36,Level:1),(Source:36,Level:2),(Source:38,Level:1),(Source:39,Level:1)})
            .ToDictionary(key=>key,key=>CreateLazy(key.Source,key.Level));
    private static Lazy<Parameters> CreateLazy(int source,int level)=>new(()=>
    {
        var records=RuntimeSkillCostSource.ReadConfiguredSourceLevel(source,level);
        return new(SourceLevelScalarParameters.Compile(records),SourceRootMagicParameters.Compile(records));
    });
    internal static LuohanSourceRow Create(int source,int level)
    {
        if(!Values.TryGetValue((source,level),out var configured))
            throw new NotSupportedException("root_scalar_binding_domain");
        var value=configured.Value;
        return SourceConfiguredSkillRowFactory.Root(source,level,value.Scalars,value.Magic,ConfiguredSkillTableParameters.Require(source,level));
    }
}
