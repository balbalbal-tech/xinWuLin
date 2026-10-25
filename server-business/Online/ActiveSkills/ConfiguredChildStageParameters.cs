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
    internal static LuohanSourceRow Create(int source,int level)=>
        SourceConfiguredSkillRowFactory.Child(source,level,Snapshot.Value.Require(source,level),ConfiguredSkillTableParameters.Require(source,level));
}
