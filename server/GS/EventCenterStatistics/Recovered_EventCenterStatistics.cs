namespace Jianxia2.Gs.EventCenterStatistics;

/// <summary>Center-owned counters at +A0/+A8, recovered from D6D420/D6D442.
/// No event-ID buckets, timer, threshold or logging on Record.</summary>
public sealed class RecoveredEventCenterStatistics : IDisposable
{
    private bool disposed;
    private ulong total, filteredCount;
    public ulong Total { get { Live(); return total; } }
    public ulong Filtered { get { Live(); return filteredCount; } }
    private void Live() { ObjectDisposedException.ThrowIf(disposed, this); }
    public void Dispose() { disposed = true; total = 0; filteredCount = 0; }

    public RecoveredEventCenterStatistics() => Reset();

    public void Reset() { Live(); total = 0; filteredCount = 0; }

    public void Record(int filtered)
    {
        Live();
        total = unchecked(total + 1);
        if (filtered != 0) filteredCount = unchecked(filteredCount + 1);
    }

    // D6D330 diagnostic arithmetic only; the separate original caller decides
    // whether to log. Unsigned subtraction and zero-total behavior are retained.
    public EventCenterStatisticsSnapshot Snapshot() =>
        new(Total, Filtered, unchecked(Total - Filtered),
            Total == 0 ? (double)Filtered : (double)Filtered * 100.0 / (double)Total);
}

public readonly record struct EventCenterStatisticsSnapshot(
    ulong Total, ulong Filtered, ulong TotalMinusFiltered, double FilteredPercent);
