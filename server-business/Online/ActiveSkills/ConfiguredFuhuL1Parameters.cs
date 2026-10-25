namespace Jianxia2.BusinessHost.ActiveSkills;

// Uses the original-source snapshot, not the cost-source profile. No new level,
// cost, effect, execution template or default-cell rule is introduced.
internal static class ConfiguredFuhuL1Parameters
{
    private static readonly Lazy<SourceFuhuL1Snapshot> Snapshot=new(()=>
    {
        var snapshot=SourceFuhuL1Snapshot.LoadEmbedded();var identity=snapshot.Identity;
        var row=SourceSkillConfiguration.Current.Require(identity.SkillId);
        if(row.SourceLine!=identity.SourceLine||row.RawRowSha256!=identity.RowSha256||
            row.LevelScript!=identity.LevelScript||row.MaxLevel!=identity.MaxLevel)
            throw new InvalidDataException("fuhu_l1_master_identity");
        return snapshot;
    });
    // Owned original snapshot only; never a caller/saved row or NEW cost source.
    internal static SourceMagicVectorParameters Damage=>Snapshot.Value.Parameters.Damage;
    internal static LuohanSourceRow Create(int level)
    {
        if(level!=1)throw new NotSupportedException("configured_fuhu_l1_domain");
        var value=Snapshot.Value.Parameters;var table=ConfiguredSkillTableParameters.Require(46,level);
        // Existing explicit legacy absences: no next-wait or state/persist record.
        // Damage Z remains in the complete source vector; the serialized row shape
        // is not expanded with a new property; the finite consumer shares Damage.
        return new(46,1,value.BurstRaw,0,table.MissileWaitRaw,value.MissileCount,table.UseAr,table.UseRange,
            value.SubProbability,value.SubFactor,value.Damage.X,value.Damage.PB,value.Damage.PX,0,0,0,value.Damage.Value,"");
    }
}
