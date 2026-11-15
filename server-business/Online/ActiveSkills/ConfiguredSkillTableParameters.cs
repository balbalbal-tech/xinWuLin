namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed binding for the already-existing row providers, including their existing
// child stages. SourceSkillConfiguration verifies its sealed coverage/cell identity.
internal static class ConfiguredSkillTableParameters
{
    private static readonly IReadOnlyDictionary<int,Lazy<SourceSkillTableParameters>> Values=
        new[]{35,177,178,36,179,180,38,182,39,184,185,46}.ToDictionary(id=>id,id=>
            new Lazy<SourceSkillTableParameters>(()=>SourceSkillTableParameters.Compile(
                SourceSkillConfiguration.Current.Columns,SourceSkillConfiguration.Current.Require(id).Cells)));
    // Optional read-only HUD projection: no first-use parsing or resource access.
    // UseRange is the same source-row field consumed by the real root factory;
    // level is still the actual learned level, not a permission to cast.
    internal static bool TryGetPreparedRootUseRange(int source,int level,out int range)
    {
        range=0;
        if(source is not(35 or 36)||level is not(1 or 2)||
            !Values.TryGetValue(source,out var cached)||!cached.IsValueCreated)return false;
        range=cached.Value.UseRange;
        return true;
    }
    internal static SourceSkillTableParameters Require(int source,int level)
    {
        int maximum=source is 35 or 177 or 178?7:source is 36 or 179 or 180?2:1;
        if(level<1||level>maximum||!Values.TryGetValue(source,out var parameters))
            throw new NotSupportedException("skill_table_existing_provider_domain");
        return parameters.Value;
    }
}
