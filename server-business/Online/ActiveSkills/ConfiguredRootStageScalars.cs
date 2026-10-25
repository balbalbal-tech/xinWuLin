namespace Jianxia2.BusinessHost.ActiveSkills;

// Reuses the deployed pinned source reader. The four existing L1 roots only;
// child providers and higher Luohan levels never enter this binding.
internal static class ConfiguredRootStageScalars
{
    private sealed record Parameters(SourceLevelScalarParameters Scalars,SourceRootMagicParameters Magic);
    private static readonly IReadOnlyDictionary<int,Lazy<Parameters>> Values=
        new Dictionary<int,Lazy<Parameters>>
        {
            [35]=Create(35),[36]=Create(36),[38]=Create(38),[39]=Create(39)
        };
    private static Lazy<Parameters> Create(int source)=>new(()=>
    {
        var records=RuntimeSkillCostSource.ReadConfiguredLevel(source,1);
        return new(SourceLevelScalarParameters.Compile(records),SourceRootMagicParameters.Compile(records));
    });
    internal static LuohanSourceRow Bind(LuohanSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(row.Level!=1||!Values.TryGetValue(row.SkillId,out var configured))
            throw new NotSupportedException("root_scalar_binding_domain");
        var value=configured.Value.Scalars;var magic=configured.Value.Magic;
        // Preserve fixed-equivalent behavior and saved rows; data changes cannot
        // silently retime a cast or turn this reader into new skill admission.
        if(value.BurstRaw!=row.BurstRaw||value.PersistRaw!=row.PersistRaw||
            value.NextWaitRaw!=row.NextWaitRaw||value.MissileCount!=row.MissileCount)
            throw new InvalidDataException("root_scalar_existing_row_mismatch");
        if(magic.Damage.Value!=row.DamageVector||magic.State.Value!=row.StateVector||
            magic.Damage.X!=row.DamageX||magic.Damage.PB!=row.DamageProbabilityB||magic.Damage.PX!=row.DamageProbabilityX||
            magic.State.Z!=row.StateZ||magic.State.PX!=row.StateProbabilityX)
            throw new InvalidDataException("root_magic_existing_row_mismatch");
        return row with {BurstRaw=value.BurstRaw,PersistRaw=value.PersistRaw,
            NextWaitRaw=value.NextWaitRaw,MissileCount=value.MissileCount,
            DamageX=magic.Damage.X,DamageProbabilityB=magic.Damage.PB,DamageProbabilityX=magic.Damage.PX,
            StateZ=magic.State.Z,StateProbabilityX=magic.State.PX,
            DamageVector=magic.Damage.Value,StateVector=magic.State.Value};
    }
}
