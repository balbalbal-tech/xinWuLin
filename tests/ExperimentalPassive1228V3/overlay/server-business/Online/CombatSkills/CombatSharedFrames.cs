using Jianxia2.Server.GS.Lifecycle;
namespace Jianxia2.BusinessHost.CombatSkills;

// NEW scheduling/restart policy around the reviewed18Hz admission. One global
// epoch is persisted with the HP checkpoint. No offline wall-time regeneration.
// Reconnect/learn never resets phase. A delayed poll invokes every accepted
// core frame in order rather than skipping frame180 or synthesizing a timer.
internal sealed class CombatSharedFrames
{
    private sealed class Clock(TimeProvider time):IFrameClock
    {
        private readonly long origin=time.GetTimestamp();
        private long? entryElapsedMilliseconds;
        public long ElapsedMilliseconds=>entryElapsedMilliseconds??ReadElapsedMilliseconds();
        private long ReadElapsedMilliseconds()=>(long)time.GetElapsedTime(origin,time.GetTimestamp()).TotalMilliseconds;
        internal void CaptureEntry()
        {
            if(entryElapsedMilliseconds is not null)throw new InvalidOperationException("combat_frame_entry_snapshot_reentry");
            entryElapsedMilliseconds=ReadElapsedMilliseconds();
        }
        internal void ReleaseEntry()=>entryElapsedMilliseconds=null;
        public long WallClockSeconds=>time.GetUtcNow().ToUnixTimeSeconds();
    }
    private readonly Clock clock;
    private readonly KCoreServerShell core;
    private readonly int epoch;
    internal CombatSharedFrames(TimeProvider time,int savedFrame)
    {epoch=savedFrame;clock=new(time);core=new(clock,new KSubWorldSet([]));core.Init();}
    // NEW v2 scheduling boundary: consume only frames already due when this
    // call begins. Time spent validating/saving cannot extend its own work set.
    // No frame is skipped: the same core resumes the remaining sequence later.
    // Existing callers of Pump retain their original live-clock behavior.
    internal int PumpAtEntryTime(Func<int,bool> consume)
    {
        clock.CaptureEntry();
        try{return Pump(consume);}
        finally{clock.ReleaseEntry();}
    }
    internal int Pump(Func<int,bool> consume)
    {
        int count=0;
        while(true)
        {
            var accepted=core.Breathe();if(!accepted.Advanced)break;
            int frame=checked(epoch+(int)accepted.Frame);
            count++;
            if(!consume(frame))break;
            // NEW explicit maintenance of the reviewed clock's checked domain.
            if(core.Frame-core.FrameBaseline>=64000)core.ResetFrameBaseline();
            if(count>=10000)break; // retain the remaining accepted sequence for the next poll
        }
        return count;
    }
}
