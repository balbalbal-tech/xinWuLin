using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Snapshot of existing NEW temporary limits, not recovered GS rules.
// Resource digest is historical provenance only; numeric/domain validation remains required.
internal static class CombatTestInventoryLimits
{
    internal const string ResourceName = "CombatTestItems.InventoryLimits";
    internal const string TrustedSha256 = "611a36157945debefae0bf70715a2d67c8c3c1e6b51329dfaa3007166a01a595";
    private static readonly Lazy<Snapshot> snapshot = new(LoadEmbedded);
    internal static Snapshot Current => snapshot.Value;
    internal sealed record Snapshot(int MaximumWeight, int PotionStock, int MaximumLedgerEntries);
    private static Snapshot LoadEmbedded()
    {
        using var stream = typeof(CombatTestInventoryLimits).Assembly.GetManifestResourceStream(ResourceName)
            ?? throw new InvalidDataException("combat_test_inventory_limits_missing");
        if (!stream.CanSeek || stream.Length is < 1 or > 4096)
            throw new InvalidDataException("combat_test_inventory_limits_size");
        byte[] bytes = new byte[(int)stream.Length];
        stream.ReadExactly(bytes);
        using var document = ResourceAssetBytes.ParseJson(bytes);
        var root = document.RootElement;
        string[] names = ["schemaVersion", "profile", "maximumWeight", "potionStock", "maximumLedgerEntries"];
        var properties = root.EnumerateObject().ToArray();
        if (properties.Length != names.Length || properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != names.Length ||
            properties.Any(p => !names.Contains(p.Name, StringComparer.Ordinal)) ||
            root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("profile").GetString() != CombatTestItemPolicy.Id)
            throw new InvalidDataException("combat_test_inventory_limits_schema");
        int weight=root.GetProperty("maximumWeight").GetInt32(), stock=root.GetProperty("potionStock").GetInt32(), entries=root.GetProperty("maximumLedgerEntries").GetInt32();
        if(weight<1||stock<0||entries is <1 or >100000)throw new InvalidDataException("combat_test_inventory_limits_range");
        return new(weight,stock,entries);
    }
}
