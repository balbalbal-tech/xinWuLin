namespace Jianxia2.SourceComponents;

public interface IMissileRetirementCalls : IMissileSuccessorCalls
{
    void QueueWorldMessage6d85f4(int world,int command,int arg1,int arg2,int arg3);
}
public static class MissileRetirementDispatch
{
    // Full e275c4, composed with the existing successor dispatcher. This requests
    // retirement or enters phase3; neither branch proves physical pool release.
    public static void RunE275c4(IMissileExpiryObject missile,int force,int argument,IMissileRetirementCalls calls)
    {
        ArgumentNullException.ThrowIfNull(missile);ArgumentNullException.ThrowIfNull(calls);
        // Native saves only AL. Do not interpret the whole int as a boolean.
        if(unchecked((byte)force)!=0)
        {
            int index=missile.ReadDword(0x2c);
            int world=missile.ReadDword(0x3c);
            calls.QueueWorldMessage6d85f4(world,0xfa1,index,0,0);
            return;
        }
        int level=argument==0?missile.ReadSignedByte(0x38):argument;
        missile.WriteDword(0x8c,3);
        if(missile.ReadSkill30().Virtual18(0x48,level)>0)
            _=MissileSuccessorDispatch.Run6a3260(missile.ReadSkill30(),2,level,missile,calls);
    }
}
