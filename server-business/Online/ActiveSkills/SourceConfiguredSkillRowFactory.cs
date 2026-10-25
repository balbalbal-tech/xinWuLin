namespace Jianxia2.BusinessHost.ActiveSkills;

// Pure row assembly after the caller's existing source/level and hash/schema gates.
// Numeric old-row equality belongs in verification, not a second runtime data source.
internal static class SourceConfiguredSkillRowFactory
{
    internal static LuohanSourceRow Root(int source,int level,SourceLevelScalarParameters scalar,
        SourceRootMagicParameters magic,SourceSkillTableParameters table)=>
        new(source,level,scalar.BurstRaw,scalar.NextWaitRaw,table.MissileWaitRaw,scalar.MissileCount,table.UseAr,table.UseRange,
            0,0,magic.Damage.X,magic.Damage.PB,magic.Damage.PX,magic.State.Z,magic.State.PX,scalar.PersistRaw,
            magic.Damage.Value,magic.State.Value);
    internal static LuohanSourceRow Child(int source,int level,SourceChildStageParameters child,SourceSkillTableParameters table)=>
        // Legacy child defaults remain explicit: the snapshot has no burst,
        // next-wait or missile-count override. This is not a general blank=zero rule.
        new(source,level,0,0,table.MissileWaitRaw,1,table.UseAr,table.UseRange,
            child.SubProbability,child.SubFactor,child.Magic.Damage.X,child.Magic.Damage.PB,child.Magic.Damage.PX,
            child.Magic.State.Z,child.Magic.State.PX,child.PersistRaw,child.Magic.Damage.Value,child.Magic.State.Value);
}
