using System.Security.Cryptography;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

// Snapshot of existing NEW temporary limits, not recovered GS rules.
// Pinning prevents configuration edits from silently changing historical replay.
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
        if (Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != TrustedSha256)
            throw new InvalidDataException("combat_test_inventory_limits_identity");
        using var document = JsonDocument.Parse(bytes);
        var root = document.RootElement;
        string[] names = ["schemaVersion", "profile", "maximumWeight", "potionStock", "maximumLedgerEntries"];
        var properties = root.EnumerateObject().ToArray();
        if (properties.Length != names.Length || properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != names.Length ||
            properties.Any(p => !names.Contains(p.Name, StringComparer.Ordinal)) ||
            root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("profile").GetString() != CombatTestItemPolicy.Id)
            throw new InvalidDataException("combat_test_inventory_limits_schema");
        return new(root.GetProperty("maximumWeight").GetInt32(), root.GetProperty("potionStock").GetInt32(), root.GetProperty("maximumLedgerEntries").GetInt32());
    }
}
