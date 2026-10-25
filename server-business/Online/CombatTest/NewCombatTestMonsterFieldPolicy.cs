using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.CombatTest;

// NEW wall-clock field policy, not GS respawn frames, AI, or drop semantics.
internal static class NewCombatTestMonsterFieldPolicy
{
    public const string ExpectedSha256 = "ea7fe827e81665936c8d7797f06bfbcd3140e14b81790477163a0a0bf7c091a4";
    public sealed record Snapshot(int RespawnDelayMs, int EventTail);
    private static readonly Lazy<Snapshot> current = new(ReadEmbedded);
    public static Snapshot Current => current.Value;
    private static Snapshot ReadEmbedded()
    {
        using var stream = typeof(NewCombatTestMonsterFieldPolicy).Assembly.GetManifestResourceStream("CombatTestMonster.FieldPolicy")
            ?? throw Bad("resource_missing");
        using var memory = new MemoryStream();
        var buffer = new byte[1024]; int count;
        while ((count = stream.Read(buffer, 0, buffer.Length)) > 0)
        {
            if (memory.Length + count > 4096) throw Bad("budget");
            memory.Write(buffer, 0, count);
        }
        return Parse(memory.ToArray());
    }
    public static Snapshot Parse(byte[] bytes)
    {
        if (bytes is null || bytes.Length is < 1 or > 4096) throw Bad("budget");
        var owned = bytes.ToArray();
        if (Convert.ToHexString(SHA256.HashData(owned)).ToLowerInvariant() != ExpectedSha256) throw Bad("identity");
        try
        {
            using var document = JsonDocument.Parse(owned, new JsonDocumentOptions { MaxDepth = 2 });
            var root = document.RootElement;
            if (root.ValueKind != JsonValueKind.Object) throw Bad("shape");
            string[] names = ["schemaVersion", "authority", "clock", "respawnDelayMs", "eventTail"];
            var fields = root.EnumerateObject().ToArray();
            if (fields.Length != names.Length || fields.Select(x => x.Name).Distinct(StringComparer.Ordinal).Count() != names.Length ||
                fields.Any(x => !names.Contains(x.Name, StringComparer.Ordinal))) throw Bad("fields");
            if (root.GetProperty("schemaVersion").GetInt32() != 1 ||
                root.GetProperty("authority").GetString() != "NEW-combat-test-field-policy-v1" ||
                root.GetProperty("clock").GetString() != "unix-time-milliseconds") throw Bad("profile");
            int delay = root.GetProperty("respawnDelayMs").GetInt32(), tail = root.GetProperty("eventTail").GetInt32();
            // NEW bounded tuning domain. The unchanged shared tail is the independent wire ceiling.
            if (delay is < 1 or > 60000 || tail < 1 || tail > CombatTestDeployment.FieldEventTail) throw Bad("range");
            return new(delay, tail);
        }
        catch (Exception e) when (e is JsonException or InvalidOperationException or FormatException or OverflowException)
        { throw new InvalidDataException("new_monster_field_policy_parse", e); }
    }
    private static InvalidDataException Bad(string reason) => new("new_monster_field_policy_" + reason);
}
