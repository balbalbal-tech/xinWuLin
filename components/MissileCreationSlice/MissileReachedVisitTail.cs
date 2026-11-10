namespace Jianxia2.SourceComponents;

public interface IMissileReachedVisitCalls : IMissileExpiryCalls,IMissileRetirementCalls
{
    void MoveCapturedAssociated6401f0(object capturedNpc,int x,int y,int zero4,int zero5);
}
public enum MissileReachedVisitBoundary
{
    UnsupportedPhaseZero,PhaseOneContinuationRequired,UnsupportedPhaseTwo,TailCompleted
}
public static class MissileReachedVisitTail
{
    // Entry is REACHED e23a5f, not the earlier e236ae pool/owner/world/type gates.
    // capturedNpc is the caller's earlier locald8 observation, not a new lookup.
    public static MissileReachedVisitBoundary RunReachedE23a5f(
        IMissileExpiryObject missile,object? capturedNpc,IMissileReachedVisitCalls calls)
    {
        ArgumentNullException.ThrowIfNull(missile);ArgumentNullException.ThrowIfNull(calls);
        int phase=missile.ReadDword(0x8c); // Once per visit. A changed phase cannot fall through.
        switch(phase)
        {
            case 0:return MissileReachedVisitBoundary.UnsupportedPhaseZero;
            case 1:
                if(MissileExpiryDispatch.VisitPhaseOne(missile,calls)==MissileExpiryBoundary.ContinuePhaseOne)
                    return MissileReachedVisitBoundary.PhaseOneContinuationRequired;
                break;
            case 2:return MissileReachedVisitBoundary.UnsupportedPhaseTwo;
            case 3:
                // e2769a has the same ordered world request as e275c4(force1).
                // Managed factoring only: do not claim the native caller calls e275c4 here.
                MissileRetirementDispatch.RunE275c4(missile,1,0,calls);
                break;
        }
        // Original default phase also reaches this tail. No invented valid-phase gate.
        var position=calls.Position5d7ab4(missile);
        if(capturedNpc is not null)
            calls.MoveCapturedAssociated6401f0(capturedNpc,position.X,position.Y,0,0);
        missile.WriteDword(0x88,unchecked(missile.ReadDword(0x88)+1));
        return MissileReachedVisitBoundary.TailCompleted;
    }
}
