namespace Jianxia2.BusinessHost.ActiveSkills;

// Reuses deployed pinned sources: existing Luohan35 levels1-7 and three L1 roots.
// Child providers never enter this binding; no level admission is added.
internal static class ConfiguredRootStageScalars
{
    private sealed record Parameters(SourceLevelScalarParameters Scalars,SourceRootMagicParameters Magic);
    private static readonly IReadOnlyDictionary<(int Source,int Level),Lazy<Parameters>> Values=
        Enumerable.Range(1,7).Select(level=>(Source:35,Level:level))
            .Concat(new[]{(Source:36,Level:1),(Source:38,Level:1),(Source:39,Level:1)})
            .ToDictionary(key=>key,key=>Create(key.Source,key.Level));
    private static Lazy<Parameters> Create(int source,int level)=>new(()=>
    {
        var records=RuntimeSkillCostSource.ReadConfiguredSourceLevel(source,level);
        return new(SourceLevelScalarParameters.Compile(records),SourceRootMagicParameters.Compile(records));
    });
    internal static LuohanSourceRow Bind(LuohanSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        if(!Values.TryGetValue((row.SkillId,row.Level),out var configured))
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
