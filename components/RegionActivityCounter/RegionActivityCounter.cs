namespace Jianxia2.SourceComponents;
public enum ActivityTailBoundary { NoWrite, Decremented, ZeroCleanupBoundary }
/// <summary>Owned signed region+1f80 field, initialized from an explicit observation.
/// Calls represent reached source functions, not automatic NPC events or clock ticks.</summary>
public sealed class RegionActivityCounter(int observedField1f80)
{
    public int Field1f80 {get;private set;}=observedField1f80;
    public bool AllowsMissileCreation=>Field1f80!=0;
    public void ApplyAddAt5d6e20()=>Field1f80=Field1f80<=18?19:unchecked(Field1f80+1);
    // False stops at the native diagnostic call, whose side effect is not implemented.
    public bool ApplyRemoveAt5d6e60()
    {
        if(Field1f80<=18)return false;
        Field1f80=unchecked(Field1f80-1);return true;
    }
    // Caller must establish entry at6cee74. Earlier update branches are not simulated.
    public ActivityTailBoundary ApplyReachedTailAt6cee74()
    {
        if(Field1f80<=0||Field1f80>18)return ActivityTailBoundary.NoWrite;
        Field1f80--;
        return Field1f80==0?ActivityTailBoundary.ZeroCleanupBoundary:ActivityTailBoundary.Decremented;
    }
}
