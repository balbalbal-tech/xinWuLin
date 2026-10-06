using System.Text.Json.Serialization;

namespace Jianxia2.BusinessHost.WantedQuest;

// These records are trusted stopped-server import/persistence data, never wire request DTOs.
// CompleteSnapshot explicitly asserts that every held instance and grid cell is included.
public sealed class StoredTurnInInventory
{
    [JsonRequired] public int Version { get; set; } = 1;
    [JsonRequired] public bool CompleteSnapshot { get; set; }
    [JsonRequired] public int Width { get; set; }
    [JsonRequired] public int Height { get; set; }
    [JsonRequired] public List<int> Grid { get; set; } = [];
    [JsonRequired] public int MaximumWeight { get; set; }
    // int.MaxValue + 1 is the explicit exhausted cursor. Deleted indexes are never recycled.
    [JsonRequired] public long NextItemIndex { get; set; }
    [JsonRequired] public List<StoredTurnInItem> Items { get; set; } = [];
}

public sealed class StoredTurnInItem
{
    [JsonRequired] public int ItemIndex { get; set; }
    [JsonRequired] public int Genre { get; set; }
    [JsonRequired] public int Detail { get; set; }
    [JsonRequired] public int Particular { get; set; }
    [JsonRequired] public int Quantity { get; set; }
    // Preserve the numeric descriptor/status value. Its native flag meaning is unproved.
    [JsonRequired] public int RawStatus { get; set; }
}

// NEW host result convention only. A returned pair is not a claim of GS native semantics,
// durable storage, client delivery, observer success, or whole turn-in success.
public sealed record TurnInItemResult(int ReturnCode, int ItemIndex);

/// <summary>
/// Bounded actual inventory. The owning service must serialize access and persist mutations.
/// NEW policy: one free cell per newly allocated reward, no merging or ground drops;
/// warrant deletion visits the lowest occupied cell first. Imported footprints are preserved.
/// </summary>
public sealed class TurnInInventory
{
    public const int MaximumDimension = 64;
    public const int MaximumCells = MaximumDimension * MaximumDimension;
    private readonly StoredTurnInInventory state;
    private readonly TurnInItemCatalog catalog;

    public TurnInInventory(StoredTurnInInventory state, TurnInItemCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(catalog);
        this.state = state;
        this.catalog = catalog;
        Validate();
    }

    public StoredTurnInInventory State => state;
    public int FreeCells { get { Validate(); return state.Grid.Count(value => value <= 0); } }
    public int CurrentWeight { get { Validate(); return ComputeWeight(); } }
    public int MaximumWeight { get { Validate(); return state.MaximumWeight; } }

    public void Validate()
    {
        ValidateStored(state);
        foreach (StoredTurnInItem item in state.Items) _ = catalog.Get(item.Genre, item.Detail, item.Particular);
        _ = ComputeWeight();
    }

    // Finite structural persistence validation can run before source files are selected.
    // Effectful operations still require a separately loaded, byte-verified catalog.
    public static void ValidateStored(StoredTurnInInventory state)
    {
        ArgumentNullException.ThrowIfNull(state);
        if (state.Version != 1 || !state.CompleteSnapshot) throw new InvalidDataException("wanted_inventory_complete_snapshot_required");
        if (state.Width is < 1 or > MaximumDimension || state.Height is < 1 or > MaximumDimension ||
            state.Grid is null || state.Grid.Count != state.Width * state.Height ||
            state.Items is null || state.Items.Count > state.Grid.Count || state.MaximumWeight < 0 ||
            state.NextItemIndex is < 1 or > (long)int.MaxValue + 1)
            throw new InvalidDataException("wanted_inventory_bounds");
        var indexes = new HashSet<int>();
        foreach (StoredTurnInItem item in state.Items)
        {
            if (item is null || item.ItemIndex <= 0 || item.ItemIndex >= state.NextItemIndex || !indexes.Add(item.ItemIndex))
                throw new InvalidDataException("wanted_inventory_item_identity");
            int stackLimit = TurnInItemCatalog.ExpectedStackLimit(item.Genre, item.Detail, item.Particular);
            if (item.Quantity < 1 || item.Quantity > stackLimit)
                throw new InvalidDataException("wanted_inventory_item_quantity");
        }
        var present = new HashSet<int>();
        foreach (int cell in state.Grid)
        {
            if (cell <= 0) continue;
            if (!indexes.Contains(cell)) throw new InvalidDataException("wanted_inventory_unresolved_grid_cell");
            present.Add(cell);
        }
        if (present.Count != indexes.Count) throw new InvalidDataException("wanted_inventory_unplaced_instance");
    }

    private int ComputeWeight()
    {
        long total = 0;
        foreach (StoredTurnInItem item in state.Items)
            total = checked(total + checked((long)catalog.Get(item.Genre, item.Detail, item.Particular).Weight * item.Quantity));
        if (total > int.MaxValue) throw new InvalidDataException("wanted_inventory_weight_overflow");
        return (int)total;
    }

    public int Count(int genre, int detail, int particular)
    {
        Validate();
        _ = catalog.Get(genre, detail, particular);
        long count = 0;
        foreach (StoredTurnInItem item in state.Items)
            if (item.Genre == genre && item.Detail == detail && item.Particular == particular) count = checked(count + item.Quantity);
        if (count > int.MaxValue) throw new InvalidDataException("wanted_inventory_count_overflow");
        return (int)count;
    }

    /// <summary>
    /// Proven argument normalization for this numeric/nil subset only. Native accepts 4..15;
    /// the effectful method below accepts only the five exact wanted reward call vectors.
    /// Explicit nil becomes zero; omitted argument 5 retains one. Non-integral/out-of-range
    /// numbers are rejected by NEW host policy rather than emulating unproved conversions.
    /// </summary>
    public static int[] NormalizeAddItem(IReadOnlyList<double?> arguments)
    {
        ArgumentNullException.ThrowIfNull(arguments);
        if (arguments.Count is < 4 or > 15) throw new InvalidDataException("wanted_additem_arity");
        var result = new int[15];
        result[4] = 1;
        for (int i = 0; i < arguments.Count; ++i)
        {
            double value = arguments[i] ?? 0;
            if (!double.IsFinite(value) || value < int.MinValue || value > int.MaxValue || value != Math.Truncate(value))
                throw new InvalidDataException("wanted_additem_numeric_argument");
            result[i] = (int)value;
        }
        return result;
    }

    public TurnInItemResult AddItem(IReadOnlyList<double?> actualLuaArguments)
    {
        Validate();
        int[] normalized = NormalizeAddItem(actualLuaArguments);
        TurnInItemTemplate template = catalog.Get(normalized[0], normalized[1], normalized[2]);
        if (template.RewardLuaArity == 0 || actualLuaArguments.Count != template.RewardLuaArity ||
            actualLuaArguments.Take(4).Any(value => value is null) || normalized[3] != 1 || normalized[4] != 1 ||
            (template.RewardLuaArity == 13 && (actualLuaArguments[4] != 1 || actualLuaArguments.Skip(5).Any(value => value is not null))))
            throw new InvalidDataException("wanted_additem_source_call_mismatch");
        return Allocate(template, normalized[4]);
    }

    // Exact acceptance call only. Separate API leaves the five-prize turn-in contract
    // unchanged. Placement/normal-failure results remain explicitly NEW host policy.
    public TurnInItemResult AddWarrant(IReadOnlyList<double?> actualLuaArguments)
    {
        Validate();
        if (actualLuaArguments is null || actualLuaArguments.Count != 5 ||
            !actualLuaArguments.SequenceEqual(new double?[] { 2, 0, 338, 1, 1 }))
            throw new InvalidDataException("wanted_warrant_add_source_call_mismatch");
        return Allocate(catalog.Get(2, 0, 338), 1);
    }

    private TurnInItemResult Allocate(TurnInItemTemplate template, int rawStatus)
    {
        int cell = state.Grid.FindIndex(value => value <= 0);
        if (cell < 0 || checked((long)ComputeWeight() + template.Weight) > state.MaximumWeight) return new(0, 0);
        if (state.NextItemIndex > int.MaxValue) throw new InvalidDataException("wanted_inventory_item_index_exhausted");
        int index = checked((int)state.NextItemIndex);
        long nextIndex = checked(state.NextItemIndex + 1);

        // Prepare complete replacement collections before changing the authoritative state.
        var grid = new List<int>(state.Grid) { [cell] = index };
        var item = new StoredTurnInItem
        {
            ItemIndex = index, Genre = template.Genre, Detail = template.Detail, Particular = template.Particular,
            Quantity = 1, RawStatus = rawStatus
        };
        var items = new List<StoredTurnInItem>(state.Items) { item };
        state.Grid = grid;
        state.Items = items;
        state.NextItemIndex = nextIndex;
        // Read the actual changed records, not a synthetic receipt inferred from the result pair.
        if (state.Grid[cell] != index || !ReferenceEquals(state.Items[^1], item) || state.Items[^1].Quantity != 1)
            throw new InvalidDataException("wanted_inventory_add_readback");
        return new(1, index);
    }

    public int Remove(int genre, int detail, int particular, int count, int rawFinalArgument = 1)
    {
        Validate();
        if (genre != 2 || detail != 0 || particular != 338 || count != 1 || rawFinalArgument != 1)
            throw new InvalidDataException("wanted_delitem_source_call_mismatch");
        // Query and deletion share this same complete state at the source call, including
        // changes made by earlier actual handlers. Native filter/selection semantics unproved.
        var warranted = state.Items.Where(item => item.Genre == 2 && item.Detail == 0 && item.Particular == 338)
            .ToDictionary(item => item.ItemIndex);
        int selected = state.Grid.FirstOrDefault(value => value > 0 && warranted.ContainsKey(value));
        if (selected == 0) return 0;
        var grid = state.Grid.Select(value => value == selected ? 0 : value).ToList();
        var items = state.Items.Where(item => item.ItemIndex != selected).ToList();
        state.Grid = grid;
        state.Items = items;
        if (state.Items.Any(item => item.ItemIndex == selected) || state.Grid.Contains(selected))
            throw new InvalidDataException("wanted_inventory_delete_readback");
        return 1;
    }
}
