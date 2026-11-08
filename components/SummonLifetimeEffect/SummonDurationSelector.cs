namespace Jianxia2.SourceComponents;

public static class SummonDurationSelector
{
    // Reached KSkill virtual20 (6ab57e). The raw getter is virtual18, not a cached final value.
    public static int Read6ab57e(int selector,int level,ISummonLifetimeNpc? context,
        Func<int,int,int> readVirtual18,Func<int> readSkill08,
        Func<ISummonLifetimeNpc,SkillModifierMap> resolveModifier1928)
    {
        int raw=readVirtual18(selector,level);
        if(context is null)return raw;
        int skill=readSkill08();
        return resolveModifier1928(context).Adjust(1,skill,selector,raw);
    }
}

// Source-backed finite input projection, NOT a replacement for KSkill's live BASE loader/cache.
public static class OriginalSummonDurationInputs
{
    public static int ReadProjectedRaw(int skillId,int selector,int level)
    {
        if(selector!=0x14 || level<1 || level>6 || skillId is not (367 or 371 or 375))
            throw new NotSupportedException("Only the three pinned BASE declarations at levels 1..6 are projected.");
        return 28800;
    }
}
