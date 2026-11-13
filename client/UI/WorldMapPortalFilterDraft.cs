namespace Jianxia2.Client.UI;

// NEW one-rebuild text value only. Not a saved query, action capability or request.
// Captured synchronously behind the existing explicit-draft owner/control gate.
public readonly record struct WorldMapPortalFilterDraft(
    WorldMapCatalog Catalog, uint CurrentMapId, uint SelectedMapId, long OwnerEpoch,
    long ExpectedViewGeneration, string Text)
{
    public static WorldMapPortalFilterDraft? Capture(WorldMapWindowState state, string text,
        int additionalViewRefreshes = 0)
    {
        if (!state.IsOpen || state.Catalog is not { } catalog ||
            additionalViewRefreshes is < 0 or > 1) return null;
        return new(catalog, state.CurrentMapId, state.SelectedMapId, state.OwnerEpoch,
            unchecked(state.ViewGeneration + 1 + additionalViewRefreshes), text);
    }

    // BuildWindow has performed its own RefreshView. Sort/explicit Refresh each
    // advance once before that; Close/reopen or a different owner must not replay.
    public string Restore(WorldMapWindowState state) =>
        state.IsOpen && ReferenceEquals(Catalog, state.Catalog) &&
        CurrentMapId == state.CurrentMapId && SelectedMapId == state.SelectedMapId &&
        OwnerEpoch == state.OwnerEpoch && ExpectedViewGeneration == state.ViewGeneration
            ? Text : "";
}
