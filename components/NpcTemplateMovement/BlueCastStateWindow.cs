namespace Jianxia2.SourceComponents;
public static class BlueCastStateWindow
{
    // Reached 6a1a22; actor resolution, level bounds, target/weapon gates have ALREADY returned.
    // alternate is the caller's captured definition pointer, not a new lookup or fallback on failure.
    // Unused local level copies are not exposed; they have no effect within this reached slice.
    public static bool ContinuesReached6a1a22(Func<int,int> original,Func<int,int>? alternate,
        Func<int> owner4b9eee,Func<int,int> attribute,IBlueCastWindowOwner owner,Func<int> frame)
    {
        var definition=alternate??original;
        if(owner4b9eee()!=0&&definition(0x3c)!=0)
        {
            int observed=attribute(0xc1)&0x3870;
            if((definition(0x3c)&0x70)!=0)
            {
                int required=definition(0x3c)&0x70;
                if((required&observed)==0&&(observed&0x40)==0)return false;
            }
            if((definition(0x3c)&0x3800)!=0)
            {
                int required=definition(0x3c)&0x3800;
                if((required&observed)==0)return false;
            }
        }
        definition=alternate??original; // 6a1b5c repeats selection before the previous-skill window.
        return BlueCastWindow.ContinuesReached6a1ba6(definition,owner,frame);
    }
}
