using System.Collections.ObjectModel;
using System.Globalization;

using System.Text.Json;

namespace Jianxia2.Client.Business;

// Presentation only. This assembly owns no currency, inventory, merchant,
// network request, persistence, or transaction capability.
public enum ShopPresentationOrigin { Unknown, PinnedClientTable, SyntheticUiFixture }
public sealed record ShopDisplayRow(uint Id, uint UiType, uint Order, uint ItemTypeId,
    uint ItemCount, uint CostOptional, uint? GoodsPrice, uint Contribution, uint IsBinding,
    uint ItemStack, uint? ItemWeight, string Name, string? IconKey);
public sealed record ShopDisplayCost(uint Gold, uint Silver, uint Copper, uint Total, uint? Weight);

public sealed class ShopPresentationCatalog
{
    public const string ClientJoinSha256 = "fa60d3a52b14739b1e3bcdb0b5155fe87c86802379e7629c09680e74a3bc8624";
    public ShopPresentationOrigin Origin { get; }
    public string Evidence { get; }
    public IReadOnlyList<ShopDisplayRow> Rows { get; }
    private ShopPresentationCatalog(ShopPresentationOrigin origin, string evidence, IEnumerable<ShopDisplayRow> rows)
    { Origin = origin; Evidence = evidence; Rows = Array.AsReadOnly(rows.ToArray()); }

    // Numeric uiType is only a client table filter. No Sale number is accepted.
    public static ShopPresentationCatalog LoadPinnedClientJoin(byte[] bytes)
    {
        if (bytes.Length == 0 || bytes.Length > 8 * 1024 * 1024) throw new InvalidDataException("shop_client_source_size");
        Jianxia2.Client.World.AssetFile.Validate("client-shop-table.json", bytes);
        using var document = JsonDocument.Parse(bytes);
        List<ShopDisplayRow> rows = [];
        foreach (var record in document.RootElement.GetProperty("records").EnumerateArray())
        {
            var r = record.GetProperty("npcShop"); var item = record.GetProperty("itemPrototype");
            uint V(string name) => r.GetProperty(name).GetUInt32();
            uint id = V("itemTypeID");
            if (id != item.GetProperty("itemTypeID").GetUInt32()) throw new InvalidDataException("shop_item_join_mismatch");
            // This pinned join has no localized name, icon key or weight. Do not
            // synthesize those fields or borrow a different item's template icon.
            rows.Add(new(V("Id"), V("uiType"), V("order"), id, V("itemCount"), V("costOptional"),
                V("goodsPrice"), V("contribution"), V("isBinding"), item.GetProperty("itemStack").GetUInt32(),
                null, "客户端物品 #" + id.ToString(CultureInfo.InvariantCulture), null));
        }
        if (rows.Count == 0 || rows.Count > 4096 || rows.Select(r => r.Id).Distinct().Count() != rows.Count)
            throw new InvalidDataException("shop_client_catalog_shape");
        return new(ShopPresentationOrigin.PinnedClientTable, "local-client-table-by-path", rows);
    }

    // Only QA calls this factory. Its origin remains visible through every
    // selection and cost calculation. It cannot become an admitted merchant.
    public static ShopPresentationCatalog SyntheticUiFixture(string label, IEnumerable<ShopDisplayRow> rows)
    {
        if (!label.StartsWith("SYNTHETIC UI", StringComparison.Ordinal))
            throw new ArgumentException("explicit_synthetic_ui_label_required", nameof(label));
        return new(ShopPresentationOrigin.SyntheticUiFixture, label, rows);
    }
}

public sealed class OriginalShopPresentation
{
    public const int PageSize = 35;
    public const uint QuantityMinimum = 0, QuantityMaximum = 999;
    public const string TransactionBlocker = "shop_native_sale_stock_currency_openform_unproven";
    private ReadOnlyCollection<ShopDisplayRow> _rows = Array.AsReadOnly(Array.Empty<ShopDisplayRow>());
    public bool IsOpen { get; private set; }
    public long Epoch { get; private set; }
    public long SelectionEpoch { get; private set; }
    public ShopPresentationOrigin Origin { get; private set; }
    public string Evidence { get; private set; } = "";
    public uint? ClientUiType { get; private set; }
    public int Page { get; private set; }
    public int PageCount => (_rows.Count + PageSize - 1) / PageSize;
    public IReadOnlyList<ShopDisplayRow> Rows => _rows;
    public IReadOnlyList<ShopDisplayRow> VisibleRows => Array.AsReadOnly(_rows.Skip(Page * PageSize).Take(PageSize).ToArray());
    public ShopDisplayRow? Selected { get; private set; }
    public uint? Quantity { get; private set; }
    public string QuantityError { get; private set; } = "";
    public bool CanTransact => false;
    public event Action? Changed;

    public bool Open(ShopPresentationCatalog? catalog, uint clientUiType)
    {
        Clear();
        if (catalog is null || catalog.Origin is not (ShopPresentationOrigin.PinnedClientTable or ShopPresentationOrigin.SyntheticUiFixture))
        { Changed?.Invoke(); return false; }
        var rows = catalog.Rows.Where(r => r.UiType == clientUiType).ToArray();
        if (rows.Any(r => r.Id == 0 || r.ItemTypeId == 0 || r.ItemCount == 0 || r.ItemStack == 0 || string.IsNullOrWhiteSpace(r.Name)) ||
            rows.Select(r => r.Id).Distinct().Count() != rows.Length)
        { Changed?.Invoke(); return false; }
        // Preserve supplied enumeration order. Source NpcStoreSellForm never
        // sorts by the row.order field.
        _rows = Array.AsReadOnly(rows); Origin = catalog.Origin; Evidence = catalog.Evidence;
        ClientUiType = clientUiType; IsOpen = true; Changed?.Invoke(); return true;
    }
    public void Close() { Clear(); Changed?.Invoke(); }
    private void Clear()
    {
        Epoch++; SelectionEpoch++; IsOpen = false; Page = 0; Selected = null; Quantity = null;
        QuantityError = ""; Origin = ShopPresentationOrigin.Unknown; Evidence = ""; ClientUiType = null;
        _rows = Array.AsReadOnly(Array.Empty<ShopDisplayRow>());
    }
    public bool ChangePage(int delta, long expectedEpoch)
    {
        if (!IsOpen || expectedEpoch != Epoch || Selected is not null || PageCount == 0) return false;
        int next = Math.Clamp(Page + Math.Sign(delta), 0, PageCount - 1);
        if (next == Page) return false;
        Page = next; Epoch++; SelectionEpoch++; Changed?.Invoke(); return true;
    }
    public bool Select(uint rowId, long expectedEpoch)
    {
        if (!IsOpen || expectedEpoch != Epoch || Selected is not null) return false;
        var selected = VisibleRows.SingleOrDefault(r => r.Id == rowId);
        if (selected is null) return false;
        Selected = selected; Quantity = 1; QuantityError = ""; SelectionEpoch++; Changed?.Invoke(); return true;
    }
    public bool SetQuantity(string value, long expectedSelectionEpoch)
    {
        if (!IsOpen || Selected is null || expectedSelectionEpoch != SelectionEpoch) return false;
        bool valid = value.Length is >= 1 and <= 3 && value.All(c => c is >= '0' and <= '9') &&
            uint.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _);
        Quantity = valid ? uint.Parse(value, CultureInfo.InvariantCulture) : null;
        QuantityError = valid ? "" : "shop_quantity_requires_0_to_999";
        Changed?.Invoke(); return valid;
    }
    public bool AdjustQuantity(int direction, long expectedSelectionEpoch)
    {
        if (!IsOpen || Selected is null || Quantity is null || expectedSelectionEpoch != SelectionEpoch) return false;
        uint next = (uint)Math.Clamp((long)Quantity.Value + Math.Sign(direction), QuantityMinimum, QuantityMaximum);
        return SetQuantity(next.ToString(CultureInfo.InvariantCulture), expectedSelectionEpoch);
    }
    public bool CancelSelection(long expectedSelectionEpoch)
    {
        if (!IsOpen || Selected is null || expectedSelectionEpoch != SelectionEpoch) return false;
        Selected = null; Quantity = null; QuantityError = ""; SelectionEpoch++; Epoch++; Changed?.Invoke(); return true;
    }
    public ShopDisplayCost? DisplayCost
    {
        get
        {
            if (Selected?.GoodsPrice is not uint price || Quantity is not uint quantity) return null;
            // The original quantity path is goodsPrice * chosen count, not
            // itemCount * chosen count. Base price is explicitly zero in this
            // source path. This adapter fails closed rather than wrapping uint.
            ulong total = (ulong)price * quantity;
            ulong? weight = Selected.ItemWeight is uint w ? (ulong)w * quantity : null;
            if (total > uint.MaxValue || weight > uint.MaxValue) return null;
            return new((uint)(total / 10000), (uint)(total / 100 % 100), (uint)(total % 100),
                (uint)total, weight is null ? null : (uint)weight.Value);
        }
    }
    // Source direct-buy mode uses itemCount; keep it distinct for inspection.
    // This number is never turned into an outgoing purchase request.
    public uint? SourceDirectModeCount => Selected?.ItemCount;
}
