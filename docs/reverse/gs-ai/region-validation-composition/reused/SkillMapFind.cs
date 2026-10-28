using GsAiStaticRecovery.SkillType;
namespace GsAiStaticRecovery.SkillMap;
// Exact source-local pointer tree reader, not a replacement dictionary.
// Supported domain: finite traversal, valid storage throughout; no cycle cap added.
public sealed class SkillMapFind(ISkillTypeMemory memory):ISkillTypeNative {
    public ulong Find4F596A(ulong map,ref int key) {
        ulong end=Header4F93F8(map); // captured before root read
        ulong root=Root4F62AC(map);
        ulong found=LowerBound4F940A(map,root,end,ref key);
        ulong currentEnd=SkillTypeQuery.End4F5A20(map);
        if(Equal4F3A04(ref found,ref currentEnd))return SkillTypeQuery.End4F5A20(map);
        ulong nodeKey=Key4F949C(found);
        if(KeyLess464AA0(map,ref key,nodeKey))return SkillTypeQuery.End4F5A20(map);
        return found;
    }
    public ulong LowerBound4F940A(ulong map,ulong node,ulong best,ref int key) {
        while(node!=0) {
            ulong nodeKey=Key4FC983(node);
            if(!NodeLess464AA0(map,nodeKey,ref key)) {best=node;node=Left4F9A2C(node);}
            else node=Right4F9A1A(node);
        }
        ulong iterator=0;SkillTypeQuery.Construct4F94C8(ref iterator,best);return iterator;
    }
    public static ulong Header4F93F8(ulong map)=>unchecked(map+8UL);
    public ulong Root4F62AC(ulong map)=>memory.ReadU64(unchecked(map+0x10UL));
    public static bool Equal4F3A04(ref ulong first,ref ulong second)=>first==second;
    public static ulong Key4F949C(ulong node)=>PairFirst4FC4E4(Pair4FC9AF(node));
    public static ulong Key4FC983(ulong node)=>PairFirst4FC4E4(Pair4FE7B1(node));
    public static ulong Pair4FC9AF(ulong node)=>unchecked(node+0x20UL);
    public static ulong Pair4FE7B1(ulong node)=>unchecked(node+0x20UL);
    public static ulong PairFirst4FC4E4(ulong pair)=>pair;
    public ulong Left4F9A2C(ulong node)=>memory.ReadU64(unchecked(node+0x10UL));
    public ulong Right4F9A1A(ulong node)=>memory.ReadU64(unchecked(node+0x18UL));
    // Two storage-projection overloads of the SAME 464AA0 signed comparator.
    // Preserve first DWORD read before second; receiver has no effect.
    public bool NodeLess464AA0(ulong receiver,ulong first,ref int second) {int value=memory.ReadI32(first);return value<second;}
    public bool KeyLess464AA0(ulong receiver,ref int first,ulong second) {int value=first;return value<memory.ReadI32(second);}
}
