internal sealed class TestClock:TimeProvider
{
    long ticks;
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>Interlocked.Read(ref ticks);
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.UnixEpoch.AddTicks(GetTimestamp());
    internal void Advance(long milliseconds)=>Interlocked.Add(ref ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));
    internal void AdvanceTicks(long value)=>Interlocked.Add(ref ticks,value);
    // Host production loop uses the same clock but does not race explicit polls.
    // Only the test invokes the real host PollMobileBootstrapOnce/Breathe seam.
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
    sealed class InertTimer:ITimer
    {public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}

// Test-only clock: the real System timer and timestamp continue running. One
// pre-Start offset can make a constructed Creature old while Core.Init starts its
// own supported elapsed interval now. No production clock or Core state is reset.
internal sealed class RunningAgeClock:TimeProvider
{
    long offsetTicks,offsetMilliseconds;
    public override long TimestampFrequency=>TimeProvider.System.TimestampFrequency;
    public override long GetTimestamp()=>checked(TimeProvider.System.GetTimestamp()+Interlocked.Read(ref offsetTicks));
    public override DateTimeOffset GetUtcNow()=>TimeProvider.System.GetUtcNow().AddMilliseconds(Interlocked.Read(ref offsetMilliseconds));
    internal void Advance(long milliseconds)
    {
        long delta=checked((long)((decimal)milliseconds*TimestampFrequency/1000m));
        Interlocked.Add(ref offsetTicks,delta);Interlocked.Add(ref offsetMilliseconds,milliseconds);
    }
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>
        TimeProvider.System.CreateTimer(callback,state,dueTime,period);
}
