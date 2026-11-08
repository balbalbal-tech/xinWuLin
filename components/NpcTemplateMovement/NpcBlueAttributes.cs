namespace Jianxia2.SourceComponents;
public interface IBlueAttributeFields
{
    void WriteDword(int offset,int value); void WriteWord(int offset,ushort value);
}
public static class NpcBlueAttributes
{
    public static void RunReached90632a(IDamageRawSource owner,Func<int,ushort> selectedWord,IBlueAttributeFields npc)
    {
        int Scale(int attribute,int offset)
        {
            int value=owner.ReadAttribute(attribute);
            int factor=100+selectedWord(offset);
            return unchecked(value*factor)/100;
        }
        int life=Scale(1,2);npc.WriteDword(0x1808,life);
        owner.Write60abe0(1,life,0);owner.Write60abe0(2,life,0);
        int physical=Scale(0x1b,0x10);owner.Write60abe0(0x1b,physical,0);npc.WriteWord(0x1820,unchecked((ushort)physical));
        int magic=Scale(0x1a,0x12);owner.Write60abe0(0x1a,magic,0);npc.WriteDword(0x181c,magic);
        int high=Scale(0x1f,0xc),low=Scale(0x1e,0xc);
        owner.Write60abe0(0x1e,low,0);owner.Write60abe0(0x1f,high,0);
        npc.WriteDword(0x1814,owner.ReadAttribute(0x1f));npc.WriteDword(0x1810,owner.ReadAttribute(0x1e));
        high=Scale(0x21,0xe);low=Scale(0x20,0xe);
        owner.Write60abe0(0x20,low,0);owner.Write60abe0(0x21,high,0);
        npc.WriteDword(0x180c,owner.ReadAttribute(0x21));npc.WriteDword(0x1824,owner.ReadAttribute(0x20));
    }
}
