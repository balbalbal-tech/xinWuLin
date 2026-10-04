namespace Jianxia2.Server.GS.LuaFreshTable;

/// <summary>Two executed field stores only. This is not evidence of native receiver allocation or protected startup.</summary>
public readonly record struct New_InitialTableFieldStores(uint Root50StoreAddress, uint AccountingB0StoreAddress);
public sealed partial class Recovered_TableOwner
{
    private New_InitialTableFieldStores? _initialTableFieldStores;
    public New_InitialTableFieldStores? NewInitialTableFieldStores => _initialTableFieldStores;
    /// <summary>NEW owned two-field fragment, followed by the exact fixed source stores. No observed root/counter input.</summary>
    public static Recovered_TableOwner Recovered_CreateInitialFieldsAtF8e654(New_FreshTableLimits? limits = null)
    {
        var owner = new Recovered_TableOwner(0, limits ?? new()); // NEW storage for this field fragment, not native240B allocation.
        owner._root = null;                                     // f8e654
        owner._b0 = 0xf0;                                       // f8e6a8; other intervening receiver stores are outside this fragment.
        owner._initialTableFieldStores = new(0xf8e654, 0xf8e6a8);
        return owner;
    }
}
