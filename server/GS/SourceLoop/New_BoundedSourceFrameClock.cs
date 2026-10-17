using Jianxia2.Server.GS.Lifecycle;
using Jianxia2.Server.GS.SourceFrameClock;
namespace Jianxia2.Server.GS.SourceLoop;

public sealed record New_SourceGateDiagnostics(long Observations,long WallAccepted,long CpuForced,long Rejected,
    int LastSignedDifference,uint LastRawElapsed,Recovered_FrameGateHistory History,string? Failure);
/// <summary>NEW positive managed consumer domain over the exact raw source gate.
/// It preserves the source timeval baseline defect and CPU history, but refuses
/// negative elapsed and frame0 wrap before existing managed world consumers.</summary>
public sealed class New_BoundedSourceFrameClock(IExternal_SourceLoopClock observations) : IFrameClock,IExternal_CoreFrameGate
{
    private Recovered_Timeval start;
    private Recovered_FrameGateHistory history;
    private bool initialized;
    private long reads,wall,cpu,rejected;
    private int difference;
    private uint rawElapsed;
    private string? failure;
    public IFrameClock Clock=>this;
    public long ElapsedMilliseconds=>ReadElapsed(observations.ReadWallTime());
    public long WallClockSeconds=>observations.ReadWallTime().Seconds;
    public New_SourceGateDiagnostics Diagnostics=>new(reads,wall,cpu,rejected,difference,rawElapsed,history,failure);
    public void Initialize()
    {
        if(initialized)throw new InvalidOperationException("source_loop_clock_initialize_once");
        start=observations.ReadWallTime();initialized=true;
    }
    private int ReadElapsed(Recovered_Timeval now)
    {
        if(!initialized)throw new InvalidOperationException("source_loop_clock_not_initialized");
        rawElapsed=Recovered_SourceFrameClock.ElapsedMillisecondsAtF6299E(start,now);
        int value=unchecked((int)rawElapsed);
        if(value<0)Fail("source_loop_negative_elapsed_unsupported");
        return value;
    }
    public CoreGateObservation Observe(long frame,long frameBaseline)
    {
        if(frame<0||frame>=int.MaxValue||frameBaseline<0||frameBaseline>frame)
            Fail("source_loop_frame_domain_unsupported");
        int elapsed=ReadElapsed(observations.ReadWallTime());
        var result=Recovered_SourceFrameClock.EvaluateAt67B2E5(
            new(checked((uint)frame),checked((uint)frameBaseline),Recovered_SourceFrameClock.InitialRateAt4B000C,unchecked((uint)elapsed)),
            history,observations.ReadCpuClockLow32);
        history=result.NextHistory;difference=result.SignedGateDifference;reads++;
        switch(result.Decision)
        {
            case Recovered_FrameGateDecision.WallGateAccepted:wall++;break;
            case Recovered_FrameGateDecision.CpuForcedAccepted:cpu++;break;
            default:rejected++;break;
        }
        return new(result.Accepted,elapsed);
    }
    public long StopAndRestartTimer()
    {
        int stopElapsed=ReadElapsed(observations.ReadWallTime());
        start=observations.ReadWallTime(); // Separate source stop then start observation.
        return stopElapsed;
    }
    private void Fail(string reason){failure=reason;throw new InvalidOperationException(reason);}
}
