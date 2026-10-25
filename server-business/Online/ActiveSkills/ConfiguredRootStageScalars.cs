namespace Jianxia2.BusinessHost.ActiveSkills;

// Reuses the deployed pinned source reader. The four existing L1 roots only;
// child providers and higher Luohan levels never enter this binding.
internal static class ConfiguredRootStageScalars
{
    private static readonly IReadOnlyDictionary<int,Lazy<SourceLevelScalarParameters>> Values=
        new Dictionary<int,Lazy<SourceLevelScalarParameters>>
        {
            [35]=Create(35),[36]=Create(36),[38]=Create(38),[39]=Create(39)
        };
    private static Lazy<SourceLevelScalarParameters> Create(int source)=>new(()=>
        SourceLevelScalarParameters.Compile(RuntimeSkillCostSource.ReadConfiguredLevel(source,1)));
    internal static LuohanSourceRow Bind(LuohanSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(row.Level!=1||!Values.TryGetValue(row.SkillId,out var configured))
            throw new NotSupportedException("root_scalar_binding_domain");
        var value=configured.Value;
        // Preserve fixed-equivalent behavior and saved rows; data changes cannot
        // silently retime a cast or turn this reader into new skill admission.
        if(value.BurstRaw!=row.BurstRaw||value.PersistRaw!=row.PersistRaw||
            value.NextWaitRaw!=row.NextWaitRaw||value.MissileCount!=row.MissileCount)
            throw new InvalidDataException("root_scalar_existing_row_mismatch");
        return row with {BurstRaw=value.BurstRaw,PersistRaw=value.PersistRaw,
            NextWaitRaw=value.NextWaitRaw,MissileCount=value.MissileCount};
    }
}
