sealed class TestClock : TimeProvider
{
 readonly DateTimeOffset start=DateTimeOffset.UtcNow;
 public long Milliseconds{get;private set;}
 public bool FailTimestamp{get;set;}
 public void Advance(long milliseconds)=>Milliseconds=checked(Milliseconds+milliseconds);
 public override long TimestampFrequency=>1000;
 public override long GetTimestamp()=>FailTimestamp?throw new InvalidOperationException("test_clock_init_fault"):Milliseconds;
 public override DateTimeOffset GetUtcNow()=>start.AddMilliseconds(Milliseconds);
}
