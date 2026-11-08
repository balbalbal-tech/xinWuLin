namespace Jianxia2.SourceComponents;
public interface IBlueCastWindowOwner
{
    ushort ReadWord13a2(); int ReadDword13a4();
}
public static class BlueCastWindow
{
    // Reached 6a1ba6, AFTER caller chooses the actual definition/level and prior gates.
    // true means continue at 6a1c6d, not that the complete 6a0776 returned success.
    public static bool ContinuesReached6a1ba6(Func<int,int> readDefinition,IBlueCastWindowOwner owner,Func<int> readFrame)
    {
        if(readDefinition(0x4c)<=0)return true;
        int packed=readDefinition(0x4c);
        int previous=unchecked((short)owner.ReadWord13a2());
        if(previous<=0)return false;
        if(readDefinition(8)!=previous&&(packed&1023)!=previous&&((packed>>10)&1023)!=previous&&((packed>>20)&1023)!=previous)return false;
        int frame=readFrame();
        int deadline=owner.ReadDword13a4();
        return frame<=deadline; // signed CMP/SETG: equality continues, no wrap-distance correction.
    }
}
