namespace Jianxia2.SourceComponents;
public static class PetRefreshReserve
{
    // Reached609204 AFTER preceding60877c calculations. Each access rereads this+A90 then +1C0.
    // Stops609286 BEFORE current slotC/pet resolution and final attribute writes/event0.
    public static void ClearReached609204(Func<IDamageRawSource> resolveNpcA90Attributes)
    {
        int previous=resolveNpcA90Attributes().ReadAttribute(0x1e8);
        if(previous<=0)return;
        resolveNpcA90Attributes().Write60abe0(0x1e8,0,0);
        resolveNpcA90Attributes().Write60abe0(0x90,unchecked(-previous),1);
    }
}
