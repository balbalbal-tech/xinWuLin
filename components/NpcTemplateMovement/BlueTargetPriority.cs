namespace Jianxia2.SourceComponents;
public readonly record struct BlueTargetSlot(int Index78,int Score84,int Frame90,short Adjustment9C);
public sealed partial class BlueTargetPriority
{
    private readonly BlueTargetSlot[] slots;
    // Complete isolated observation, not an assumed fresh or cleaned live owner.
    public BlueTargetPriority(IEnumerable<BlueTargetSlot> observed)
    {slots=observed.ToArray();if(slots.Length!=3)throw new ArgumentException("Exactly three observed slots required.");}
    public BlueTargetSlot Inspect(int i)=>slots[i];
    // Reached5e15ca only: earlier attribution/map callbacks and gates must already have run.
    public int ApplyDamageTail5e15ca(int index,int amount,int adjustment,Func<int> readGlobalFrame)
    {
        int empty=-1;
        for(int i=0;i<3;i++)
        {
            if(slots[i].Index78==0){empty=i;continue;}
            if(slots[i].Index78!=index)continue;
            slots[i]=slots[i] with{Score84=unchecked(slots[i].Score84+amount)};
            if(slots[i].Adjustment9C<adjustment)
                slots[i]=slots[i] with{Adjustment9C=unchecked((short)adjustment)};
            int frame=readGlobalFrame();slots[i]=slots[i] with{Frame90=frame};
            return 1;
        }
        if(empty<0)return 0;
        slots[empty]=slots[empty] with{Index78=index,Score84=amount};
        int now=readGlobalFrame();slots[empty]=slots[empty] with{Frame90=now};
        return 1; // deliberately preserve the new slot's stale9C
    }
    public int Select5e1f5c()
    {
        int selected=-1,best=0;
        for(int i=0;i<3;i++)
        {
            int weighted=unchecked(slots[i].Score84*(100+slots[i].Adjustment9C))/100;
            if(slots[i].Index78>0&&weighted>best){selected=i;best=weighted;}
        }
        return selected<0?0:slots[selected].Index78;
    }
}
public interface IBluePriorityOwner
{
    BlueTargetPriority Targets1240 { get; }
    int ReadDword(int offset);
    void WriteDword(int offset,int value);
}
public static class BlueTargetSelection
{
    // Full normal e09c58 target update. owner corresponds to RDX; fallback to RSI.
    public static int RunE09c58(IBluePriorityOwner? owner,IBlueAttackNpc fallback,
        Func<int,IBlueAttackNpc?> lookup4bb42e,Func<int> globalFrame)
    {
        if(owner is null)return 0;
        var selected=fallback;
        int index=owner.Targets1240.Select5e1f5c();
        if(index>0){var found=lookup4bb42e(index);if(found is not null)selected=found;}
        int oldIdentity=owner.ReadDword(0xefc);
        if(oldIdentity!=selected.Identity4b9eca())owner.WriteDword(0xf60,globalFrame());
        int oldTime=owner.ReadDword(0xf20),changedTime=owner.ReadDword(0xf60);
        if(oldTime>changedTime)owner.WriteDword(0xf68,unchecked(owner.ReadDword(0xf68)+1));
        owner.WriteDword(0xf24,0);
        owner.WriteDword(0xefc,selected.Identity4b9eca());
        owner.WriteDword(0xf00,selected.Index4d48bc());
        owner.WriteDword(0xf20,globalFrame());
        return 1;
    }
}
