namespace Jianxia2.SourceComponents;
public interface IBlueCastDeadlineOwner
{
    ushort ReadWord(int offset); byte ReadByte(int offset);
    int ReadAttribute(int selector);
    void WriteWord(int offset,ushort value); void WriteDword(int offset,int value);
}
public static class BlueCastDeadline
{
    // Reached 5beb8d..5bec72 only, after completion stop/type10 and association callbacks.
    // The optional delegate is the captured association's 4e6812 result byte, not a fresh lookup.
    // virtual18 stays bound to the skill captured at 5beab1, even when callbacks mutate the owner.
    public static void RunReached5beb8d(IBlueCastDeadlineOwner owner,
        Func<int,byte>? associated4e6812,Func<int> readFrame,Func<int,int,int> virtual18,Func<int> readRate)
    {
        owner.WriteWord(0x13a2,owner.ReadWord(0x1388));
        byte adjustment=0;
        if(associated4e6812 is not null)
            adjustment=associated4e6812(unchecked((short)owner.ReadWord(0x1388)));
        int frame=readFrame();
        int duration=virtual18(0x13,unchecked((sbyte)owner.ReadByte(0x138a)));
        int modifier=owner.ReadAttribute(0x110);
        int total=unchecked(duration+modifier+unchecked((sbyte)adjustment));
        int rate=readRate();
        owner.WriteDword(0x13a4,unchecked(frame+total*rate));
    }
}
