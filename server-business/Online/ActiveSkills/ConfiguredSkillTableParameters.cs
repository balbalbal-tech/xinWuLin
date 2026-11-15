namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed binding for the already-existing row providers, including their existing
// child stages. SourceSkillConfiguration verifies its sealed coverage/cell identity.
internal static class ConfiguredSkillTableParameters
{
    private static readonly IReadOnlyDictionary<int,Lazy<SourceSkillTableParameters>> Values=
        new[]{35,177,178,36,179,180,38,182,39,184,185,46}.ToDictionary(id=>id,id=>
            new Lazy<SourceSkillTableParameters>(()=>SourceSkillTableParameters.Compile(
                SourceSkillConfiguration.Current.Columns,SourceSkillConfiguration.Current.Require(id).Cells)));
    internal static SourceSkillTableParameters Require(int source,int level)
    {
        int maximum=source is 35 or 177 or 178?7:source is 36 or 179 or 180?2:1;
        if(level<1||level>maximum||!Values.TryGetValue(source,out var parameters))
            throw new NotSupportedException("skill_table_existing_provider_domain");
        return parameters.Value;
    }
}
