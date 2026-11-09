namespace Jianxia2.SourceComponents;
public interface INonPlayerAttackNpc { int ReadDword(int offset); }
public interface INonPlayerAttackOwner : IPetRefreshOutputOwner
{
    INonPlayerAttackNpc ResolveNpcA90();
    int ReadDword(int offset);
}
public static class NpcNonPlayerAttackRefresh
{
    // Complete finite non-kind5 branch of60877c, including its direct60950b writes.
    // No default data, live NPC lookup, native object construction or kind5 fallback.
    public static void Run60877cNonKind5(INonPlayerAttackOwner owner)
    {
        if(owner.ResolveNpcA90().ReadDword(0x15c)==5)
            throw new NotSupportedException("Kind5 requires separate original equipment/pet arithmetic.");
        int high1=owner.ResolveNpcA90().ReadDword(0x1814);
        int low1=owner.ResolveNpcA90().ReadDword(0x1810);
        int high2=owner.ResolveNpcA90().ReadDword(0x180c);
        int low2=owner.ResolveNpcA90().ReadDword(0x1824);
        low1=Adjust(low1,0x88,0x8c,0x9c);
        high1=Adjust(high1,0x88,0x8c,0x98);
        low2=Adjust(low2,0x90,0x94,0xa4);
        high2=Adjust(high2,0x90,0x94,0xa0);
        // Native jump608967 bypasses6094ef clamps and all player/pet/event paths.
        owner.WriteDword(0x7c,high1);
        owner.WriteDword(0x78,low1);
        owner.WriteDword(0x84,high2);
        owner.WriteDword(0x80,low2);
        int Adjust(int basis,int percent,int flat,int separate)
        {
            int factor=unchecked(owner.ReadDword(percent)+100);
            int scaled=unchecked(factor*basis)/100; // signed truncation AFTER DWORD wrap.
            int first=unchecked(scaled+owner.ReadDword(flat));
            return unchecked(first+owner.ReadDword(separate));
        }
    }
}
