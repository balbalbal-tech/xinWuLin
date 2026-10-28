namespace GsAiStaticRecovery.SkillType;
public interface ISkillTypeMemory { int ReadI32(ulong address); ulong ReadU64(ulong address); }
public interface ISkillTypeNative {
    // Still REQUIRED original map find. No Dictionary replacement/default success.
    // key is original local signed DWORD, passed by reference through the wrapper.
    ulong Find4F596A(ulong mapAddress, ref int key);
}
public sealed class SkillTypeQuery(ISkillTypeMemory memory,ISkillTypeNative native) {
    public int Query5D7250(ulong manager,int id) {
        int slot=Slot5D7476(manager,id);
        if(slot<0)return -1;
        ulong array=memory.ReadU64(unchecked(manager+0xc8UL));
        return memory.ReadI32(unchecked(array+(ulong)(long)slot*76UL+0x24UL));
    }
    public int Slot5D7476(ulong manager,int id) {
        ulong found=FindWrapper4F3858(unchecked(manager+0x108UL),ref id);
        ulong end=EndWrapper4F387E(unchecked(manager+0x108UL));
        if(!Different54AFBE(ref found,ref end))return -1;
        return memory.ReadI32(unchecked(Pair54AFE0(ref found)+4UL));
    }
    public ulong FindWrapper4F3858(ulong map,ref int key)=>native.Find4F596A(map,ref key);
    public static ulong EndWrapper4F387E(ulong map)=>End4F5A20(map);
    public static ulong End4F5A20(ulong map) {ulong value=0;Construct4F94C8(ref value,unchecked(map+8UL));return value;}
    public static void Construct4F94C8(ref ulong receiver,ulong node)=>receiver=node;
    public static bool Different54AFBE(ref ulong first,ref ulong second)=>first!=second;
    public static ulong Pair54AFE0(ref ulong iterator)=>unchecked(iterator+0x20UL);
}
