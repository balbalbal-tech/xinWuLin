namespace Jianxia2.SourceComponents;
public interface IBlueCastOwner
{
    int ReadDword(int offset); byte ReadByte(int offset); void WriteDword(int offset,int value);
    int ReadAttribute(int attribute);
}
public interface IBlueCastContinuationCalls
{
    // The owner exposes the live 13C4 storage to the required native-effect dependency.
    void Execute69c818(int npcIndex,int signedLevel,int x,int y,int counter,IBlueCastOwner owner);
    void Process5bce04(IBlueCastOwner owner); void Refresh609b7e(IBlueCastOwner owner);
    int Virtual20(int selector,int signedLevel,IBlueCastOwner owner);
    void Trigger5b9fb8(IBlueCastOwner owner);
}
public static class BlueCastContinuation
{
    // Only reached 5beeef, with the entry skill pointer and previously cached selector4 type.
    // No completion branch or skill lookup is implied by this entry.
    public static void RunReached5beeef(IBlueCastOwner owner,int cachedSkillType,IBlueCastContinuationCalls calls)
    {
        int counter=owner.ReadDword(0x18b0),y=owner.ReadDword(0x12f8),x=owner.ReadDword(0x12f4);
        int level=unchecked((sbyte)owner.ReadByte(0x138a));int index=owner.ReadDword(0x0c);
        calls.Execute69c818(index,level,x,y,counter,owner);
        if(owner.ReadDword(0x140)==7&&cachedSkillType==17)
        {
            if(owner.ReadDword(0x18b0)==0)owner.WriteDword(0x18c8,0);
            calls.Process5bce04(owner);
        }
        int refresh=owner.ReadAttribute(0x12d);
        if(owner.ReadDword(0x18b0)==0&&refresh>0)calls.Refresh609b7e(owner);
        int threshold=calls.Virtual20(16,unchecked((sbyte)owner.ReadByte(0x138a)),owner);
        if(owner.ReadDword(0x1398)>0)
        {
            int numerator=unchecked(threshold*100);
            int denominator=owner.ReadDword(0x1398);
            // Managed division faults rather than inventing a value in native idiv fault domains.
            threshold=numerator/denominator;
        }
        else threshold=0;
        if(owner.ReadDword(0x18b0)==threshold)calls.Trigger5b9fb8(owner);
    }
}
