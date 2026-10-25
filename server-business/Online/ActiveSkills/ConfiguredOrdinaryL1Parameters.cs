namespace Jianxia2.BusinessHost.ActiveSkills;

// Independent original-source seal, never a runtime-cost profile. Source IDs
// remain separate even though their original Lua path and two records coincide.
internal static class ConfiguredOrdinaryL1Parameters
{
    private static readonly Lazy<IReadOnlyDictionary<int,BasicAttackSourceRow>> Rows=new(()=>
    {
        var snapshot=SourceOrdinaryL1Snapshot.LoadEmbedded();var rows=new Dictionary<int,BasicAttackSourceRow>();
        foreach(var identity in snapshot.Identities)
        {
            var row=SourceSkillConfiguration.Current.Require(identity.SkillId);
            if(row.SourceLine!=identity.SourceLine||row.RawRowSha256!=identity.RowSha256||
                row.LevelScript!=identity.LevelScript||row.MaxLevel!=identity.MaxLevel)
                throw new InvalidDataException("ordinary_l1_master_identity");
            var table=SourceOrdinaryTableParameters.Compile(SourceSkillConfiguration.Current.Columns,row.Cells);
            rows.Add(identity.SkillId,new(identity.SkillId,1,table.DamageType,snapshot.Damage.X,table.UseRange,table.BurstRaw,
                table.MissilePrototype,table.MissileWaitRaw,table.MissileCount,snapshot.Damage.Value));
        }
        return new System.Collections.ObjectModel.ReadOnlyDictionary<int,BasicAttackSourceRow>(rows);
    });
    internal static BasicAttackSourceRow Create(int source,int level)
    {
        if(source is not(1 or 2 or 3 or 6)||level!=1)throw new NotSupportedException("configured_ordinary_l1_domain");
        return Rows.Value[source];
    }
}
