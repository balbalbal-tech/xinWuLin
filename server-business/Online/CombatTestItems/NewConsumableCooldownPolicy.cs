using Jianxia2.SourceEvidence;
using System.Text.Json;
namespace Jianxia2.BusinessHost.CombatTestItems;

// NEW temporary wall-clock policy, NOT a conversion of native cooldown frames or PK clocks.
// Byte identity binds deployment, saved state, every use, and historical deadline replay.
internal static class NewConsumableCooldownPolicy
{
    internal const string ManifestFile = "new-consumable-cooldown.v1.json";
    internal const string Profile = "new-unix-ms-source-effect-group-cooldown-v1";
    private static readonly Lazy<Snapshot> snapshot = new(() => Parse(ConfiguredCombatTestItemCatalog.Embedded("NewConsumableCooldown.Policy")));
    internal static Snapshot Current => snapshot.Value;
    internal sealed record Snapshot(string Identity, int DurationMilliseconds)
    {
        internal int Group(CombatTestItemDefinition definition)
        {
            if (!definition.IsPotion || definition.SourceEffectId <= 0) throw Bad("group");
            return definition.SourceEffectId;
        }
        internal long Deadline(long acceptedUnixMs)
        {
            if (acceptedUnixMs < 0 || acceptedUnixMs > DateTimeOffset.MaxValue.ToUnixTimeMilliseconds() - DurationMilliseconds) throw Bad("time");
            return checked(acceptedUnixMs + DurationMilliseconds);
        }
    }
    internal static void VerifyDeployment(string root)
    {
        var path = Path.Combine(root, ManifestFile);
        if (!File.Exists(path)) throw Bad("deployment_missing_or_size");
        using var stream = File.OpenRead(path);
        long length = stream.Length;
        if (length is < 1 or > 4096) throw Bad("deployment_missing_or_size");
        var bytes = new byte[(int)length];
        try { stream.ReadExactly(bytes); }
        catch (EndOfStreamException e) { throw new InvalidDataException("new_consumable_cooldown_deployment_truncated", e); }
        if (stream.ReadByte() != -1) throw Bad("deployment_changed");
        if (GsFullItemCatalog.Hash(bytes) != Current.Identity) throw Bad("deployment_identity");
    }
    internal static Snapshot Parse(byte[] bytes)
    {
        if (bytes.Length is < 1 or > 4096) throw Bad("size");
        try
        {
            using var document = JsonDocument.Parse(bytes);
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw Bad("shape");
            string[] names = ["schemaVersion", "profile", "clock", "unit", "duration", "grouping"];
            var properties = root.EnumerateObject().ToArray();
            if (properties.Length != names.Length || properties.Select(p => p.Name).Distinct(StringComparer.Ordinal).Count() != names.Length || properties.Any(p => !names.Contains(p.Name, StringComparer.Ordinal))) throw Bad("fields");
            if (root.GetProperty("schemaVersion").GetInt32() != 1 || root.GetProperty("profile").GetString() != Profile || root.GetProperty("clock").GetString() != "unix-time" || root.GetProperty("unit").GetString() != "milliseconds" || root.GetProperty("grouping").GetString() != "source-effect-id") throw Bad("profile");
            int duration = root.GetProperty("duration").GetInt32();
            // Bounded NEW configuration domain; does not claim a source-engine limit.
            if (duration is < 1 or > 60000) throw Bad("duration");
            return new(GsFullItemCatalog.Hash(bytes), duration);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException)
        { throw new InvalidDataException("new_consumable_cooldown_parse", e); }
    }
    private static InvalidDataException Bad(string reason) => new("new_consumable_cooldown_" + reason);
}
