namespace Jianxia2.Client.Business;

// NEW local selection convenience. These flags are supplied by the current
// render/creation/visibility checks; this helper never requests entities or casts.
internal sealed record MobilePracticeCycleEntry(uint Id, object Creation, object Life,
    bool Current, bool Alive, bool Visible);
internal static class MobilePracticeTargetCycle
{
    internal static MobilePracticeCycleEntry? Next(IEnumerable<MobilePracticeCycleEntry> entries,
        MobilePracticeCycleEntry? selected)
    {
        var live = entries.Where(x => x.Id != 0 && x.Current && x.Alive && x.Visible).OrderBy(x => x.Id).ToArray();
        if (live.Length == 0) return null;
        int current = selected is null ? -1 : Array.FindIndex(live, x => x.Id == selected.Id &&
            ReferenceEquals(x.Creation, selected.Creation) && ReferenceEquals(x.Life, selected.Life));
        return live[(current + 1) % live.Length];
    }
}
