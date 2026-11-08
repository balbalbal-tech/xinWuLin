namespace Jianxia2.SourceComponents;
public interface IBlueAiObject { Action<IBlueAiObject> ReadVirtual30(); }
public interface IBlueAiSlot
{
    IBlueAiObject? ReadCurrentA8(); void WriteCurrentA8(IBlueAiObject? value);
}
public interface IBlueTailNpc
{
    int ReadExperience12e4(); void WriteExperience12e4(int value);
    void WriteDword(int offset,int value); IBlueAiSlot AiEf8 { get; }
}
public static class NpcBlueTail
{
    public static void Replace58b1bcMode0(IBlueAiSlot slot,IBlueAiObject? replacement)
    {
        if(slot.ReadCurrentA8() is not null)
        {
            var method=slot.ReadCurrentA8()!.ReadVirtual30();
            method(slot.ReadCurrentA8()!);
        }
        slot.WriteCurrentA8(replacement); // mode0 never writes B0
    }
    public static void RunReached90663a(IBlueTailNpc npc,Func<int,ushort> selectedWord,Func<int,IBlueAiObject?> globalAi)
    {
        int experience=npc.ReadExperience12e4();int factor=100+selectedWord(4);
        npc.WriteExperience12e4(unchecked(experience*factor)/100);
        if(selectedWord(0x14)!=0)npc.WriteDword(0x1220,selectedWord(0x14));
        int selector=selectedWord(6);
        if(selector>=1&&selector<=7)
        {
            int index=selector switch{1=>1,2=>5,3=>6,4=>4,5=>3,6=>7,7=>10,_=>throw new InvalidOperationException()};
            var replacement=globalAi(index);
            Replace58b1bcMode0(npc.AiEf8,replacement);
        }
        if(selectedWord(8)!=0)npc.WriteDword(0xf18,selectedWord(8));
    }
}
