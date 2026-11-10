namespace Jianxia2.SourceComponents;

public interface IMissileExpirySkill : IMissileSuccessorSkill
{
    int Virtual18(int selector, int level);
}
public interface IMissileExpiryObject : IMissileSuccessorObject
{
    sbyte ReadSignedByte(int offset);
    void WriteDword(int offset, int value);
    IMissileExpirySkill ReadSkill30();
}
public interface IMissileExpiryCalls : IMissileSuccessorCalls
{
    IMissileSuccessorObject LookupTemplate69ba20(int id);
    int ReadGlobalFrame1c();
    void EffectE25d96(IMissileExpiryObject missile);
    void RequestRetirementE275c4(IMissileExpiryObject missile, int force, int argument);
}
public enum MissileExpiryBoundary { ContinuePhaseOne, RetirementRequested }

public static class MissileExpiryDispatch
{
    // Reached e2494c entry through e24a17 only. Continue is a dependency boundary,
    // not a simulation of the remaining movement/collision/successor body.
    // Mandatory observed objects/leaves are NEW explicit composition, not Host admission.
    public static MissileExpiryBoundary VisitPhaseOne(IMissileExpiryObject missile, IMissileExpiryCalls calls)
    {
        ArgumentNullException.ThrowIfNull(missile);ArgumentNullException.ThrowIfNull(calls);
        if(missile.ReadDword(0x90)<0)
        {
            calls.RequestRetirementE275c4(missile,1,0);
            return MissileExpiryBoundary.RetirementRequested;
        }
        int kind=calls.LookupTemplate69ba20(missile.ReadDword(0x28)).ReadDword(0x20);
        if(missile.ReadDword(0x88)<missile.ReadDword(0x08) &&
            (missile.ReadDword(0x0c)>0 || kind is 1 or 2))
            return MissileExpiryBoundary.ContinuePhaseOne;
        // Native expiry re-queries the template; never reuse the first observation.
        if(calls.LookupTemplate69ba20(missile.ReadDword(0x28)).ReadDword(0x50)!=0)
            EnterEffect(missile,0,calls);
        // This call remains after a normally returning effect, even if it changed phase.
        // Do not use finally: an exception is not a returned native leaf.
        calls.RequestRetirementE275c4(missile,0,0);
        return MissileExpiryBoundary.RetirementRequested;
    }

    // Full e27224: effect entry and successor attempt are not proof of damage/emission.
    public static void EnterEffect(IMissileExpiryObject missile,int argument,IMissileExpiryCalls calls)
    {
        ArgumentNullException.ThrowIfNull(missile);ArgumentNullException.ThrowIfNull(calls);
        int level=argument==0?missile.ReadSignedByte(0x38):argument;
        missile.WriteDword(0x8c,2);
        int frame=calls.ReadGlobalFrame1c();
        if(frame>=missile.ReadDword(0xcc))calls.EffectE25d96(missile);
        if(missile.ReadSkill30().Virtual18(0x47,level)>0)
            _=MissileSuccessorDispatch.Run6a3260(missile.ReadSkill30(),1,level,missile,calls);
    }
}
