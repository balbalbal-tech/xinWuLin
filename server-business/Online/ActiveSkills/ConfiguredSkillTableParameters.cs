namespace Jianxia2.BusinessHost.ActiveSkills;

// Closed binding for the already-existing row providers, including their existing
// child stages. SourceSkillConfiguration verifies its sealed coverage/cell identity.
internal static class ConfiguredSkillTableParameters
{
    private static readonly IReadOnlyDictionary<int,Lazy<SourceSkillTableParameters>> Values=
        new[]{35,177,178,36,179,180,38,182,39,184,185,46}.ToDictionary(id=>id,id=>
            new Lazy<SourceSkillTableParameters>(()=>SourceSkillTableParameters.Compile(
                SourceSkillConfiguration.Current.Columns,SourceSkillConfiguration.Current.Require(id).Cells)));
    internal static LuohanSourceRow Bind(LuohanSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        int maximum=row.SkillId is 35 or 177 or 178?7:1;
        if(row.Level<1||row.Level>maximum||!Values.TryGetValue(row.SkillId,out var parameters))
            throw new NotSupportedException("skill_table_existing_provider_domain");
        var value=parameters.Value;
        // Do not override level-script fields or silently alter supported rows.
        if(value.UseAr!=row.UseAr||value.UseRange!=row.UseRange||value.MissileWaitRaw!=row.MissileWaitRaw)
            throw new InvalidDataException("skill_table_existing_row_mismatch");
        return row with {UseAr=value.UseAr,UseRange=value.UseRange,MissileWaitRaw=value.MissileWaitRaw};
    }
}
