internal sealed class TestClock:TimeProvider
{
 long ticks;long utcSeconds=new DateTimeOffset(2026,10,15,23,58,0,TimeSpan.Zero).ToUnixTimeSeconds();
 public override long TimestampFrequency=>TimeSpan.TicksPerSecond;
 public override long GetTimestamp()=>Interlocked.Read(ref ticks);
 public override DateTimeOffset GetUtcNow()=>DateTimeOffset.FromUnixTimeSeconds(Interlocked.Read(ref utcSeconds));
 internal void Advance(long milliseconds)=>Interlocked.Add(ref ticks,checked(milliseconds*TimeSpan.TicksPerMillisecond));
 internal void SetUtc(DateTimeOffset value)=>Interlocked.Exchange(ref utcSeconds,value.ToUnixTimeSeconds());
 public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period)=>new InertTimer();
 sealed class InertTimer:ITimer{public bool Change(TimeSpan dueTime,TimeSpan period)=>true;public void Dispose(){}public ValueTask DisposeAsync()=>ValueTask.CompletedTask;}
}
