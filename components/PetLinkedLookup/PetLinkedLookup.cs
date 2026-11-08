namespace Jianxia2.SourceComponents;
public interface IPetLinkedItem
{
    int Genre74cf50();
    int Detail74cf86();
    int ReadDword(int offset);
    void WriteDword(int offset,int value);
}
public interface IPetLinkedNpc { int Guid4b9eca(); }
public interface IPetLinkedLookupCalls
{
    int Slot76997c(object capturedPlayer,int slot);
    IPetLinkedItem? Item4f3e80(int itemIndex);
    IPetLinkedNpc? Npc4bb42e(int npcIndex);
}
public readonly record struct PetRefreshLookup(IPetLinkedItem CapturedFirstItem,IPetLinkedNpc Pet);
public static class PetLinkedLookup
{
    public static bool IsPet74d2a2(IPetLinkedItem item)
        =>item.Genre74cf50()==2&&item.Detail74cf86()==0x14;
    public static IPetLinkedNpc? ResolveB2f6ac(int itemIndex,IPetLinkedLookupCalls calls)
    {
        if(itemIndex<=0)return null;
        var item=calls.Item4f3e80(itemIndex);
        if(item is null||!IsPet74d2a2(item))return null;
        if(item.ReadDword(0xa4)<=0)return null;
        var npc=calls.Npc4bb42e(item.ReadDword(0xa4));
        if(npc is null)return null; // Native leaves the stale item fields untouched here.
        int guid=npc.Guid4b9eca();
        if(guid!=item.ReadDword(0xa8))
        {
            item.WriteDword(0xa4,0);
            item.WriteDword(0xa8,0);
            return null;
        }
        return npc;
    }
    // Reached609286 AFTER old reserve removal. Stops60930f before pet-state-dependent arithmetic.
    public static PetRefreshLookup? ResolveReached609286(object? capturedPlayer,IPetLinkedLookupCalls calls)
    {
        if(capturedPlayer is null)return null;
        int index=calls.Slot76997c(capturedPlayer,0xc);
        if(index<=0)return null;
        var first=calls.Item4f3e80(index);
        if(first is null||!IsPet74d2a2(first))return null;
        var pet=ResolveB2f6ac(index,calls); // Intentionally re-resolves item; do not cache/deduplicate.
        return pet is null?null:new PetRefreshLookup(first,pet);
    }
}
