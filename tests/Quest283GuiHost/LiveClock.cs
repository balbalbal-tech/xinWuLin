// QA-only clock. Normal runs delegate exactly to TimeProvider.System. An armed
// post-publication test advances both clocks once, only after the real receipt
// is canonical and no whole-transaction publication remains pending.
internal sealed class LiveClock : TimeProvider
{
    private long offsetMilliseconds;
    internal Action? BeforeUtcRead;
    public override long TimestampFrequency => TimeProvider.System.TimestampFrequency;
    public override long GetTimestamp() => checked(TimeProvider.System.GetTimestamp() +
        Interlocked.Read(ref offsetMilliseconds) * TimestampFrequency / 1000);
    public override DateTimeOffset GetUtcNow()
    { BeforeUtcRead?.Invoke(); return TimeProvider.System.GetUtcNow().AddMilliseconds(Interlocked.Read(ref offsetMilliseconds)); }
    internal void ExpireTicket() => Interlocked.Add(ref offsetMilliseconds, 2*60*60*1000+1);
}
