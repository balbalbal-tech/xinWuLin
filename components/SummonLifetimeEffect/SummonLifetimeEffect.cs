namespace Jianxia2.SourceComponents;

// Live object accessors, not captured snapshots. Implementations own valid native-layout domains.
public interface ISummonLifetimeNpc
{
    int Kind15C { get; }
    int OwnerIndexE8 { get; }
    int OwnerIdentityEC { get; }
    int ReadIdentity4b9eca();
    int Deadline1840 { get; set; }
}
public interface ISummonLifetimeRecord
{
    int Identity04 { get; }
    ushort Skill0C { get; }
    sbyte Level0E { get; }
}
public interface ISummonLifetimePlayer
{
    int Count52cf82();
    ISummonLifetimeRecord At52cfbc(int index);
}
public interface ISummonLifetimeSkill
{
    // Capture the virtual slot before re-reading the record's level, as at 7283a4.
    Func<int,int,ISummonLifetimeNpc,int> CaptureVirtual20();
}
public interface ISummonLifetimeCalls
{
    ISummonLifetimeNpc? LookupNpc4bb42e(int index);
    ISummonLifetimePlayer? ResolvePlayer5ffb94(ISummonLifetimeNpc owner);
    ISummonLifetimeSkill? LookupSkill6c0140(ushort skill, int level, int zero, int minusOne);
}
public static class SummonLifetimeEffect
{
    // Actual handler 728214 only: caller already selected target and final effect value.
    // Does not select STATE 347, admit/register a node, create an NPC or tick a world.
    public static void Apply728214(ISummonLifetimeNpc target, int value, int mode, ISummonLifetimeCalls calls)
    {
        if(target.Kind15C!=0x0d)return;
        var owner=calls.LookupNpc4bb42e(target.OwnerIndexE8); // no positive-index prefilter
        if(owner is null || owner.ReadIdentity4b9eca()!=target.OwnerIdentityEC)return;
        var player=calls.ResolvePlayer5ffb94(owner);
        if(player is null)return;
        int index=0;
        while(player.Count52cf82()>index)
        {
            int recordIdentity=player.At52cfbc(index).Identity04;
            if(recordIdentity==target.ReadIdentity4b9eca())break;
            index=unchecked(index+1);
        }
        if(player.Count52cf82()<=index)return;
        int level=player.At52cfbc(index).Level0E;
        ushort skillId=player.At52cfbc(index).Skill0C;
        var skill=calls.LookupSkill6c0140(skillId,level,0,-1);
        if(skill is null)return;
        var selector=skill.CaptureVirtual20();
        level=player.At52cfbc(index).Level0E;
        int ticks=unchecked(selector(0x14,level,owner)*18);
        int delta=unchecked(ticks*value)/100;
        // Read after the virtual call; -1 is not protected and nonzero modes all subtract.
        target.Deadline1840=mode==0?unchecked(target.Deadline1840+delta):unchecked(target.Deadline1840-delta);
    }
}
