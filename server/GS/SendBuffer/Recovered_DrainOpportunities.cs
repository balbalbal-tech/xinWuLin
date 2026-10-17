namespace Jianxia2.Server.GS.SendBuffer;

public readonly record struct Recovered_OuterDrainResult(bool DrainAll, byte NextToggle);
public readonly record struct Recovered_DrainVisit(int Index,bool Success);
public sealed record Recovered_DrainAllResult(bool Success,IReadOnlyList<Recovered_DrainVisit> Visits);

public static class Recovered_DrainOpportunities
{
    // MainLoop453868 reaches453E10 only after accepted Core and its tail work.
    // Frame is the actually stored returned frame at owner+10, not wall time.
    public static bool MainTailAt453E2B(bool reachedTail,uint storedFrame)
        =>reachedTail&&(storedFrame&1u)!=0;

    // Outer Breathe453242..453273. Zero/exception/early exit does not reach this
    // toggle. Source uses a byte xor1, and tests nonzero rather than equality1.
    // The caller invokes this only with known normal MainLoop return evidence.
    public static Recovered_OuterDrainResult OuterAt453264(bool normalNonzeroMainReturn,byte toggleAt1F5CAA8)
        =>normalNonzeroMainReturn?new(toggleAt1F5CAA8!=0,(byte)(toggleAt1F5CAA8^1)):new(false,toggleAt1F5CAA8);

    // 49B95E: any index outside[0,count), not merely-1, selects all slots.
    // Null sockets are skipped. In all mode individual false returns are ignored
    // and the wrapper returns true. Exceptions are not caught or translated.
    public static Recovered_DrainAllResult VisitAt49B95E(int index,IReadOnlyList<bool> sockets,Func<int,bool> drainKnownSlot)
    {
        ArgumentNullException.ThrowIfNull(sockets);
        var visits=new List<Recovered_DrainVisit>();
        if(index>=0&&index<sockets.Count)
        {
            if(!sockets[index])return new(false,visits);
            ArgumentNullException.ThrowIfNull(drainKnownSlot);
            bool result=drainKnownSlot(index);visits.Add(new(index,result));
            return new(result,visits);
        }
        for(int i=0;i<sockets.Count;i++)
        {
            if(!sockets[i])continue;
            ArgumentNullException.ThrowIfNull(drainKnownSlot);
            visits.Add(new(i,drainKnownSlot(i)));
        }
        return new(true,visits);
    }
}
