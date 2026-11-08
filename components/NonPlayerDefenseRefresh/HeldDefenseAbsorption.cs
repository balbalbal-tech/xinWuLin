namespace Jianxia2.SourceComponents;
public readonly record struct HeldAbsorptionResult(long Amount,int? WrittenAttribute,int WriterValue,int WriterMode);
public sealed partial class NonPlayerDefenseRefresh
{
    // Reached5cb8f1, after both terminal scalings. The same held attribute array
    // is used by ChangeDefendSeries, refresh, reserve reads and reserve writes.
    // NPC+1250 is a separate reached observation, not inferred from NPC kind.
    public HeldAbsorptionResult ApplyReachedAbsorption(int effectIndex,long amount,byte mode1250,Func<int> readSource94)
    {
        if(effectIndex!=10&&effectIndex!=11)throw new NotSupportedException("Only reached life effects10/11.");
        if(words.Length<=0x173)throw new ArgumentException("NEW complete absorption attribute range required.");
        if(effectIndex!=11&&words[0x9b]==6)amount=unchecked(amount+(long)readSource94());
        if(amount<=1||mode1250>1)return new(amount,null,0,0);
        int attribute=mode1250==0?0x172:0x173,reserve=words[attribute];
        if(reserve<=0)return new(amount,null,0,0);
        if((long)reserve<=amount-1){words[attribute]=0;return new(amount-reserve,attribute,0,0);}
        int value=unchecked(1-(int)amount);words[attribute]=unchecked(reserve+value);
        return new(1,attribute,value,1);
    }
}
