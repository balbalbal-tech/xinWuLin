namespace Jianxia2.SourceComponents;
public sealed partial class SkillEffectRecords
{
    // Reached5b5ac5 for first damage channel. Caller binds source+1928 and actual skill ID.
    // Returns immediately after5b5aca writes +44; M/probability/receiver remain downstream.
    public int ApplyReachedDamageFactorModifier(int level,int item,int observedSkillId,SkillModifierMap observedOwner)
    {
        ArgumentNullException.ThrowIfNull(observedOwner);Level(level);int count=Count(0,level);
        if(count<0||count>20||item<0||item>=count)throw new InvalidOperationException("Existing canonical channel0 record required");
        int record=Records[0]+level*0x5a0+item*0x48;
        int value=observedOwner.Adjust(2,observedSkillId,Read(record+0x3c),Read(record+0x44));
        Write(record+0x44,value);return value;
    }
}
