namespace Jianxia2.Shared;

// NEW gameplay experiment, never a conversion of original state_vertigo15.
public static class MobileDamoControlContract
{
    public const string PolicyId="NEW-damo172-root28732-pause20-accepted-core-v1";
    public const int DurationAcceptedCoreFrames=20;
    public static bool Eligible(int? sourceSkill,int ordinal,uint npcUid,long damage,long hpAfter)=>
        sourceSkill==31&&ordinal==2&&npcUid==28732&&damage>0&&hpAfter>0;
}

// Process-local exact-life window. No persistence, packet, wall-time conversion,
// refresh, stacking or replay. A new life never inherits the old window.
public sealed class MobileDamoControlWindow
{
    private object? _creation;
    private long _start;
    public bool IsActive(object creation,long acceptedCoreFrame)=>
        ReferenceEquals(_creation,creation)&&acceptedCoreFrame>=_start&&
        acceptedCoreFrame-_start<MobileDamoControlContract.DurationAcceptedCoreFrames;
    public bool TryStart(object creation,long acceptedCoreFrame)
    {
        if(acceptedCoreFrame<0||IsActive(creation,acceptedCoreFrame))return false;
        _creation=creation;_start=acceptedCoreFrame;return true;
    }
    public void Retire(object creation)
    {if(ReferenceEquals(_creation,creation))_creation=null;}
}
