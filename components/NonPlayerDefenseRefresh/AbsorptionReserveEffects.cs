namespace Jianxia2.SourceComponents;
public readonly record struct ReserveEffectWrite(int Attribute,int Before,int After,bool Applied,bool ClampedAfterRemoval);
public sealed partial class NonPlayerDefenseRefresh
{
    // Reached729644/7296fc. These handlers use positive effect values only.
    public ReserveEffectWrite ApplyReachedReserveEffect(int attribute,int value,int mode)
    {
        if(attribute!=0x172&&attribute!=0x173)throw new NotSupportedException("Only physical/magic absorption reserve effects are restored.");
        if(words.Length<=attribute)throw new ArgumentException("NEW complete reserve attribute required.");
        int before=words[attribute];
        if(value<=0)return new(attribute,before,before,false,false);
        int delta=mode==0?value:-value; // value>0, so negation cannot be INT_MIN overflow
        int result=unchecked(before+delta);
        // Original60abe0 same-sign overflow saturation, before the handler's clamp.
        if(before>0&&delta>0&&result<=0)result=int.MaxValue;
        else if(before<0&&delta<0&&result>=0)result=int.MinValue;
        words[attribute]=result;
        bool clamp=mode!=0&&words[attribute]<0;
        if(clamp)words[attribute]=0;
        return new(attribute,before,words[attribute],true,clamp);
    }
}
