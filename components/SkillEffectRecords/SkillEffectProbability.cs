namespace Jianxia2.SourceComponents;
public readonly record struct EffectProbabilityWrite(int RecordIndex,int LevelDifference,int ProbabilityAt40,string NextBoundary);
public sealed partial class SkillEffectRecords
{
    // Reached5b5b82 AFTER modifier and optional M branch; explicit actor/local observations.
    public EffectProbabilityWrite WriteReachedNonProxyProbability(int level,int item,int sourceKind,short sourceLevel,
        int observedTargetLevel,int negativeDifferenceAllowance,int observedInput68,int argument18)
        =>WriteReachedNonProxyProbabilityForChannel(0,level,item,sourceKind,sourceLevel,observedTargetLevel,negativeDifferenceAllowance,observedInput68,argument18);
    // Same original record calculation, explicit selected table rather than channel0 assumption.
    public EffectProbabilityWrite WriteReachedNonProxyProbabilityForChannel(int selector,int level,int item,int sourceKind,short sourceLevel,
        int observedTargetLevel,int negativeDifferenceAllowance,int observedInput68,int argument18)
    {
        Level(level);int channel=Channel(selector),count=Count(selector,level);
        if(count<0||count>20||item<0||item>=count)throw new InvalidOperationException("NEW existing selected-channel record required.");
        if(sourceKind==13)throw new NotSupportedException("NEW kind13 proxy UID/owner path is not recovered by this method.");
        int record=Records[channel]+level*0x5a0+item*0x48;
        int difference=unchecked((int)sourceLevel-observedTargetLevel);
        if(difference<0)
        {
            difference=unchecked(difference+negativeDifferenceAllowance);
            if(difference>0)difference=0;
        }
        int a=unchecked(Read(record)*observedInput68)/100;
        int b=unchecked(Read(record+4)*difference);
        int c=unchecked(Read(record+8)*argument18)/100;
        int sum=unchecked(unchecked(a+b)+c);
        int value=unchecked(sum*Read(record+0xc))/100;
        value=unchecked(value+Read(record+0x10));
        Write(record+0x40,value);
        if(value<0){value=0;Write(record+0x40,0);}
        return new(item,difference,value,"5b5de0: record-loop continuation; not receiver success or HP damage");
    }
}
