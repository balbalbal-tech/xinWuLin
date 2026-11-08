namespace Jianxia2.SourceComponents;
public sealed partial class NonPlayerDefenseRefresh
{
    // Original70f8ae non-null target entry70f8fd..70f9c1. Stops BEFORE item loop.
    // Source getter represents4d48bc (+0C), not source UID(+08) or template key.
    public void WriteReachedEffectDispatchContext(int argumentR8,int argumentStack10,int argumentR9,int argumentStack20,Func<int>? readSourceIndex0C)
    {
        if(words.Length<=0x12b)throw new ArgumentException("NEW complete dispatch context attribute range required.");
        words[0x127]=argumentR8;
        words[0x128]=argumentStack10;
        words[0x129]=argumentR9;
        int sourceIndex=readSourceIndex0C is null?0:readSourceIndex0C();
        words[0x12a]=sourceIndex;
        words[0x12b]=argumentStack20;
    }
}
