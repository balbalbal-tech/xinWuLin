namespace Jianxia2.SourceComponents;
public readonly record struct EffectFactorScratch(int RecordIndex,int RawFactorAt44,string NextBoundary);
public sealed partial class SkillEffectRecords
{
    // Explicit reached 5b581c entry AFTER actor attribute reads/proxy-owner resolution.
    // Restricted to the zero A..Y input shape emitted by pinned695, not arbitrary skills.
    public EffectFactorScratch WriteReachedZeroCoefficientFactor(int level,int item)
    {
        Level(level);int count=Count(0,level);
        if(count<0||count>20||item<0||item>=count)throw new InvalidOperationException("Existing canonical channel0 record required");
        int record=Records[0]+level*0x5a0+item*0x48;
        // NEW preflight; prevents falsely omitting any nonzero coefficient contribution.
        for(int offset=0x14;offset<=0x34;offset+=4)
            if(Read(record+offset)!=0)throw new InvalidOperationException("Nonzero coefficient requires full actor/input evaluation");
        // Original 5b581c..5b5a45: every product is zero in this domain; double+Z
        // converts exactly to int32. The original M field at2C is also zero.
        int z=Read(record+0x38);Write(record+0x44,z);
        return new(item,z,"5b5a48: prepare mode then cc214e modifier; not completed damage");
    }
}
