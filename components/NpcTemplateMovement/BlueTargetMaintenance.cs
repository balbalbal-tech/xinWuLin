namespace Jianxia2.SourceComponents;
public interface IBlueMaintenanceNpc
{
    int World74 { get; }
    int StateEquals4d4906(int state);
    int Index4d48bc();
}
public interface IBlueTargetMaintenanceCalls
{
    IBlueMaintenanceNpc? LookupNpc4bb42e(int index);
    IBlueMaintenanceNpc ReadOwnerA8();
    int ReadGlobalFrame();
    int Distance4ca0a4(int candidateIndex,int ownerIndex);
}
public enum BlueMaintenanceBoundary { SkippedTo5b1bb5, Reached5b0ff6 }
public sealed partial class BlueTargetPriority
{
    // Reached5b0f9b inside5afb1a. Return describes a program-counter boundary, not full NPC tick success.
    public BlueMaintenanceBoundary RunGateReached5b0f9b(IBlueTargetMaintenanceCalls calls)
    {
        if(calls.ReadGlobalFrame()%180!=0)return BlueMaintenanceBoundary.SkippedTo5b1bb5;
        Maintain5e1db8(calls);
        return BlueMaintenanceBoundary.Reached5b0ff6;
    }
    public void Maintain5e1db8(IBlueTargetMaintenanceCalls calls)
    {
        for(int i=0;i<3;i++)
        {
            bool clear=false;
            if(slots[i].Index78>0)
            {
                var candidate=calls.LookupNpc4bb42e(slots[i].Index78);
                if(candidate is null)clear=true;
                else if(candidate.World74!=calls.ReadOwnerA8().World74 ||
                    candidate.StateEquals4d4906(5)!=0 || candidate.StateEquals4d4906(6)!=0)clear=true;
                else
                {
                    int frame=calls.ReadGlobalFrame();
                    if(unchecked(frame-slots[i].Frame90)>270)clear=true;
                    else
                    {
                        int ownerIndex=calls.ReadOwnerA8().Index4d48bc();
                        int distance=calls.Distance4ca0a4(slots[i].Index78,ownerIndex);
                        if(distance>800||distance<0)clear=true;
                    }
                }
            }
            if(clear)
            {
                slots[i]=slots[i] with{Index78=0};
                slots[i]=slots[i] with{Score84=0}; // timestamp and adjustment are deliberately retained
            }
        }
    }
}
