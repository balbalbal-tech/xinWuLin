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
        public long ElapsedMilliseconds=>(long)time.GetElapsedTime(origin,time.GetTimestamp()).TotalMilliseconds;
        public long WallClockSeconds=>time.GetUtcNow().ToUnixTimeSeconds();
    }
    private readonly KCoreServerShell core;
    private readonly int epoch;
    internal CombatSharedFrames(TimeProvider time,int savedFrame)
    {epoch=savedFrame;core=new(new Clock(time),new KSubWorldSet([]));core.Init();}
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
