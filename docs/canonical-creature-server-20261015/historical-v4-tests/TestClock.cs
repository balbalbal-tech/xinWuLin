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
