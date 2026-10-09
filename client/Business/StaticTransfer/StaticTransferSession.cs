namespace Jianxia2.Client.Business.StaticTransfer;

internal sealed record StaticTransferSelection(string Key, long Epoch, StaticTransferObject Source)
{
    // NEW selection-only UI. No packet/opcode, local movement or transfer request.
    internal bool TransferAvailable => false;
    internal string Message => $"{Source.Name}：目的地暂未开放。";
}

internal sealed class StaticTransferSession
{
    private StaticTransferCatalog? _catalog;
    private long _epoch;
    internal IReadOnlyList<StaticTransferObject> Objects => _catalog?.Objects ?? Array.Empty<StaticTransferObject>();
    internal string? SelectedKey { get; private set; }
    internal void Mount(StaticTransferCatalog? catalog, int gsMap, int clientMap, long epoch)
    {
        Clear();
        if (catalog is null || !StaticTransferCatalog.MatchesMap(gsMap, clientMap)) return;
        _catalog = catalog; _epoch = epoch;
    }
    internal void Clear() { _catalog = null; _epoch = 0; SelectedKey = null; }
    internal bool TrySelect(string key, long epoch, out StaticTransferSelection? selection)
    {
        selection = null;
        if (_catalog is null || epoch != _epoch) return false;
        var source = _catalog.Objects.FirstOrDefault(row => row.Key == key && !row.ClientInvisible);
        if (source is null) return false;
        SelectedKey = key; selection = new(key, epoch, source); return true;
    }
}
