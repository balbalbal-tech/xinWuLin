using Jianxia2.Client.UI;

public static class Program
{
    public static void Main()
    {
        WorldMapCatalog Catalog(string revision = "same") => new(revision,
            new[] { new WorldMapCatalogMap(1, "泉州"), new WorldMapCatalogMap(2, "少林"),
                new WorldMapCatalogMap(3, "野外") },
            new[] { new WorldMapCatalogPortal("B", 1, 10, "入口B", 10, 20, 2),
                new WorldMapCatalogPortal("C", 1, 11, "入口C", 30, 40, 3),
                new WorldMapCatalogPortal("foreign", 2, 12, "他图入口", 0, 0, 3),
                new WorldMapCatalogPortal("blocked", 1, 13, "保留入口", 0, 0, 2, Available: false,
                    AvailabilityCode: "blocked") }, Array.Empty<WorldMapCatalogNpc>());
        var catalog = Catalog();
        var state = new WorldMapWindowState();
        var rows = new List<object>();
        const string B = "NEW 当前传送意图：入口B → 少林；本地目标，尚未切图";
        const string C = "NEW 当前传送意图：入口C → 野外；本地目标，尚未切图";
        const string BusyB = "NEW 当前传送意图：入口B → 少林；处理中，等待服务器切图";
        WorldMapPortalIntentSnapshot? current = null;
        void Check(string id, WorldMapPortalIntentSnapshot? intent, string expected)
        {
            var before = (state.Catalog, state.IsOpen, state.ViewGeneration, state.CurrentMapId,
                state.SelectedMapId, state.OwnerEpoch, state.X, state.Z);
            string actual = WorldMapPortalIntentFeedback.Read(state, intent);
            var after = (state.Catalog, state.IsOpen, state.ViewGeneration, state.CurrentMapId,
                state.SelectedMapId, state.OwnerEpoch, state.X, state.Z);
            if (actual != expected || before != after) throw new Exception("projection: " + id);
            rows.Add(new { Id = id, Text = actual, state.IsOpen, state.CurrentMapId, state.SelectedMapId,
                state.OwnerEpoch, StateUnchanged = before == after });
        }
        Check("no-catalog", null, "");
        state.SetCatalog(catalog); state.SetLocation(1, 0, 0, 7);
        current = new(catalog, 1, 7, "B", false);
        Check("closed", current, "");
        if (!state.Open()) throw new Exception("open");
        Check("empty-intent", null, "");
        Check("B-local-target", current, B);
        Check("B-processing-not-ACK", current.Value with { Processing = true }, BusyB);
        current = new(catalog, 1, 7, "C", false);
        Check("newer-C-replaces-B", current, C);
        state.Select(2);
        Check("browse-another-map-retains-current-source-intent", current, C);
        state.Close();
        Check("close-hides", current, "");
        state.Open();
        Check("reopen-reads-current-C-not-old-B", current, C);
        current = null;
        Check("cancel-clears-display", current, "");
        current = new(catalog, 1, 7, "B", false);
        Check("explicit-reselection", current, B);
        Check("unknown-key", current.Value with { Key = "unknown" }, "");
        Check("foreign-source-row", current.Value with { Key = "foreign" }, "");
        Check("wrong-source-owner", current.Value with { SourceMapId = 2 }, "");
        Check("zero-source-owner", current.Value with { SourceMapId = 0 }, "");
        Check("old-epoch", current.Value with { OwnerEpoch = 6 }, "");
        Check("zero-epoch", current.Value with { OwnerEpoch = 0 }, "");
        Check("negative-epoch", current.Value with { OwnerEpoch = -1 }, "");
        Check("null-key", current.Value with { Key = null! }, "");
        Check("whitespace-key", current.Value with { Key = "  " }, "");
        Check("processing-unknown-key", current.Value with { Key = "unknown", Processing = true }, "");
        Check("blocked-row-is-only-a-retained-display", current.Value with { Key = "blocked" },
            "NEW 当前传送意图：保留入口 → 少林；本地目标，尚未切图");
        state.SetLocation(1, 100, 200, 7);
        Check("position-change-does-not-claim-arrival", current, B);
        var replacement = Catalog();
        state.SetCatalog(replacement);
        Check("equal-revision-new-catalog-retires-old-snapshot", current, "");
        current = new(replacement, 1, 7, "C", false);
        Check("new-catalog-current-intent", current, C);
        state.SetLocation(1, 100, 200, 8);
        Check("new-epoch-closes-window", current, "");
        state.Open();
        Check("reopen-new-epoch-old-intent-hidden", current, "");
        current = new(replacement, 1, 8, "B", true);
        Check("new-epoch-new-intent", current, BusyB);
        Check("rejection-retired-intent", null, "");
        state.SetCatalog(new("removed-source", new[] { new WorldMapCatalogMap(2, "少林") },
            Array.Empty<WorldMapCatalogPortal>(), Array.Empty<WorldMapCatalogNpc>()));
        Check("removed-source-catalog-closes", current, "");
        if (rows.Count != 30) throw new Exception("case inventory");
        Console.WriteLine(JsonSerializer.Serialize(new { Schema = "world-map-portal-intent-v1",
            Checks = rows.Count, Rows = rows, MainOrGodotOrTransport = false }));
    }
}
