namespace Jianxia2.BusinessHost.ActiveSkills;
internal static class ConfiguredChildStageParameters
{
    private static readonly Lazy<SourceChildLevelSnapshot> Snapshot=new(()=>
    {
        var snapshot=SourceChildLevelSnapshot.LoadEmbedded();
        foreach(var identity in snapshot.Sources)
        {
            var row=SourceSkillConfiguration.Current.Require(identity.SkillId);
            if(row.SourceLine!=identity.SourceLine||row.RawRowSha256!=identity.RowSha256||row.LevelScript!=identity.LevelScript||row.MaxLevel!=7)
                throw new InvalidDataException("child_parameters_master_identity");
        }
        return snapshot;
    });
    internal static LuohanSourceRow Bind(LuohanSourceRow row)
    {
        ArgumentNullException.ThrowIfNull(row);
        var value=Snapshot.Value.Require(row.SkillId,row.Level);var magic=value.Magic;
        if(value.SubProbability!=row.SubProbability||value.SubFactor!=row.SubFactor||value.PersistRaw!=row.PersistRaw||
            magic.Damage.Value!=row.DamageVector||magic.State.Value!=row.StateVector||magic.Damage.X!=row.DamageX||
            magic.Damage.PB!=row.DamageProbabilityB||magic.Damage.PX!=row.DamageProbabilityX||magic.State.Z!=row.StateZ||magic.State.PX!=row.StateProbabilityX)
            throw new InvalidDataException("child_parameters_existing_row_mismatch");
        return row with {SubProbability=value.SubProbability,SubFactor=value.SubFactor,PersistRaw=value.PersistRaw,
            DamageX=magic.Damage.X,DamageProbabilityB=magic.Damage.PB,DamageProbabilityX=magic.Damage.PX,
            StateZ=magic.State.Z,StateProbabilityX=magic.State.PX,DamageVector=magic.Damage.Value,StateVector=magic.State.Value};
    }
}
