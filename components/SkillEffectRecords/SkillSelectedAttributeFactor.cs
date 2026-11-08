namespace Jianxia2.SourceComponents;
public sealed partial class SkillEffectRecords
{
    // Reached5b581c with already selected/captured attribute14 (including original proxy rules).
    // D-only shape; does not infer actor, modifiers, admission, duration or activation.
    public int WriteReachedDOnlyFactor(int selector,int level,int item,int selectedAttribute14)
    {
        Level(level);int channel=Channel(selector),count=Count(selector,level);
        if(count<0||count>20||item<0||item>=count)throw new InvalidOperationException("Canonical existing record required.");
        int record=Records[channel]+level*0x5a0+item*0x48;
        for(int o=0x14;o<=0x34;o+=4)
            if(o!=0x20&&Read(record+o)!=0)throw new NotSupportedException("Only D coefficient may be nonzero in this reached slice.");
        int quotient=unchecked(Read(record+0x20)*selectedAttribute14)/100;
        double sum=(double)Read(record+0x38)+quotient;
        // CVTTSD2SI returns integer-indefinite on out-of-range, not DWORD addition wrap.
        int value=sum<int.MinValue||sum>int.MaxValue?int.MinValue:(int)sum;
        Write(record+0x44,value);return value;
    }
}
