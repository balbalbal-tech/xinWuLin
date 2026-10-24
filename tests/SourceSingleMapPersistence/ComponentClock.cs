// Test-only input clock. Host still executes its real Breathe/receive/root pipeline.
internal sealed class ComponentClock : TimeProvider
{
    private long _ticks;
    private static readonly DateTimeOffset Origin = new(2026,10,24,0,0,0,TimeSpan.Zero);
    public override long TimestampFrequency => TimeSpan.TicksPerSecond;
    public override long GetTimestamp() => Interlocked.Read(ref _ticks);
    public override DateTimeOffset GetUtcNow() => Origin.AddTicks(GetTimestamp());
    internal long Milliseconds => GetTimestamp()/TimeSpan.TicksPerMillisecond;
    internal void Advance() => Interlocked.Add(ref _ticks,56*TimeSpan.TicksPerMillisecond);
    public override ITimer CreateTimer(TimerCallback callback,object? state,TimeSpan dueTime,TimeSpan period) => new InertTimer();
    private sealed class InertTimer : ITimer
    {
        public bool Change(TimeSpan dueTime,TimeSpan period) => true;
        public void Dispose() { }
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
