namespace Jianxia2.SourceComponents;
public readonly record struct AbsorptionResult(long Amount,int? WrittenAttribute,int WriterValue,int WriterMode);

// A held finite target observation, not a live NPC replacement.
public sealed partial class DamageAbsorption(int targetAttribute9B,byte target1250,int target172,int target173)
{
    public byte Target1250 {get;private set;}=target1250;
    public int Reserve172 {get;private set;}=target172;
    public int Reserve173 {get;private set;}=target173;
    public AbsorptionResult ApplyReachedPostScale(int effectIndex,long amount,int sourceAttribute94)
    {
        if(effectIndex!=10&&effectIndex!=11)throw new NotSupportedException("Only reached life effects 10/11.");
        if(effectIndex!=11&&targetAttribute9B==6)amount=unchecked(amount+(long)sourceAttribute94);
        if(amount<=1||Target1250>1)return new(amount,null,0,0);
        int attribute=Target1250==0?0x172:0x173;
        int reserve=Target1250==0?Reserve172:Reserve173;
        if(reserve<=0)return new(amount,null,0,0);
        int value,mode,newReserve;
        if((long)reserve<=amount-1){value=0;mode=0;newReserve=0;amount-=reserve;}
        else{value=unchecked(1-(int)amount);mode=1;newReserve=unchecked(reserve+value);amount=1;}
        // Selected attributes 172/173 skip every special post-write branch in60abe0.
        // The positive reserve / bounded negative delta here cannot overflow.
        if(attribute==0x172)Reserve172=newReserve;else Reserve173=newReserve;
        return new(amount,attribute,value,mode);
    }
}
