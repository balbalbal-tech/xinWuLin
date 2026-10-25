namespace Jianxia2.BusinessHost.ActiveSkills;

// Configuration replacement only: all provider guards and their exact errors stay
// at the existing call sites. This binder independently refuses every non-L1 row.
internal static class ConfiguredExistingChildL1Parameters
{
    private static readonly Lazy<SourceExistingChildL1Snapshot> Snapshot=new(()=>
    {
        var snapshot=SourceExistingChildL1Snapshot.LoadEmbedded();
        foreach(var identity in snapshot.Sources)
        {
            var row=SourceSkillConfiguration.Current.Require(identity.SkillId);
            if(row.SourceLine!=identity.SourceLine||row.RawRowSha256!=identity.RowSha256||
                row.LevelScript!=identity.LevelScript||row.MaxLevel!=identity.MaxLevel)
                throw new InvalidDataException("existing_child_l1_master_identity");
        }
        return snapshot;
    });
    internal static LuohanSourceRow Create(int source,int level)=>
        SourceConfiguredSkillRowFactory.Child(source,level,Snapshot.Value.Require(source,level),ConfiguredSkillTableParameters.Require(source,level));
}
