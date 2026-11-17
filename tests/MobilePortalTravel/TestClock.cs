internal sealed class TestClock:TimeProvider
{
    long ticks;
    long utcMilliseconds=new DateTimeOffset(2026,10,15,23,58,0,TimeSpan.Zero).ToUnixTimeMilliseconds();
    public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
    public override long GetTimestamp()=>Interlocked.Read(ref ticks);
    public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeMilliseconds(Interlocked.Read(ref utcMilliseconds));
    internal void Advance(long milliseconds){long amount=checked(milliseconds*TimeSpan.TicksPerMillisecond);Interlocked.Add(ref ticks,amount);Interlocked.Add(ref utcMilliseconds,milliseconds);}
    // Host production loop uses the same clock but does not race explicit polls.
    // Only the test invokes the real host PollMobileBootstrapOnce/Breathe seam.
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
    sealed class InertTimer:ITimer
    {public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
