namespace Jianxia2.SourceComponents;
public sealed partial class SkillEffectRecords
{
    // 5c4904 passes stack argument28=1:5b5a48 keeps modifier type0 for STATE.
    // Restrict M<=0 so this operation reaches5b5b82 without the positive-M callee.
    public int ApplyReachedStateFactorModifier(int level,int item,int sourceSkillId,SkillModifierMap originalCaller1928)
    {
        ArgumentNullException.ThrowIfNull(originalCaller1928);Level(level);int count=Count(1,level);
        if(count<0||count>20||item<0||item>=count)throw new InvalidOperationException("Canonical STATE record required.");
        int record=Records[1]+level*0x5a0+item*0x48;
        // NEW safety preflight, not a native early rejection.
        if(Read(record+0x2c)>0)throw new NotSupportedException("Positive M needs its additional modifier/minimum branch.");
        int value=originalCaller1928.Adjust(0,sourceSkillId,Read(record+0x3c),Read(record+0x44));
        Write(record+0x44,value);return value;
    }
}
