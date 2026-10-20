using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Jianxia2.Client.Business;

// NEW local UX only, not an original GS shortcut protocol or server save.
// Persist just six display IDs and a one-way owner key. No account name, token,
// password, target, accepted cast, resources, cooldown, or editing state is saved.
internal sealed class MobileRootSkillHotbarPreferences
{
    internal const int FormatVersion = 1;
    internal const int MaximumFileBytes = 2048;
    private readonly string _directory;
    private static readonly JsonSerializerOptions Json = new()
    {
        MaxDepth = 4,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };
    internal enum ReadResult { Missing, Loaded, Invalid, Unavailable }
    internal sealed record Scope
    {
        internal string Key { get; }
        private Scope(string key) => Key = key;
        internal static Scope? Create(string endpoint, int port, string worldProfile, string policy,
            string account, uint character, int generation)
        {
            if (!Valid(endpoint, 255) || port is < 1 or > 65535 || !Valid(worldProfile, 128) ||
                !Valid(policy, 128) || !Valid(account, 64) || character == 0 || generation <= 0) return null;
            // A length-delimited encoding avoids ambiguous concatenations. Catalog
            // version and map/connection IDs are intentionally excluded: current
            // catalog revalidation owns revocation, and portals/reconnects retain UX.
            var bytes = JsonSerializer.SerializeToUtf8Bytes(new[]
            {
                "NEW-mobile-root-hotbar-scope-v1", endpoint, port.ToString(CultureInfo.InvariantCulture),
                worldProfile, policy, account, character.ToString(CultureInfo.InvariantCulture),
                generation.ToString(CultureInfo.InvariantCulture)
            });
            return new(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
        }
        private static bool Valid(string? value, int limit) =>
            value is { Length: > 0 } && value.Length <= limit && !value.Any(char.IsControl);
    }
    private sealed record Document
    {
        [JsonRequired] public int Version { get; init; }
        [JsonRequired] public string ScopeKey { get; init; } = "";
        [JsonRequired] public int[] Slots { get; init; } = [];
    }
    internal MobileRootSkillHotbarPreferences(string directory) => _directory = directory;
    internal string PathFor(Scope scope) => Path.Combine(_directory, scope.Key + ".json");

    internal ReadResult Read(Scope scope, out int[]? slots)
    {
        slots = null;
        try
        {
            using var file = new FileStream(PathFor(scope), FileMode.Open, FileAccess.Read, FileShare.Read);
            if (file.Length is <= 0 or > MaximumFileBytes) return ReadResult.Invalid;
            // Bound actual reads too, even if another local writer changes length.
            byte[] bytes = new byte[MaximumFileBytes + 1];
            int length = 0, count;
            while (length < bytes.Length && (count = file.Read(bytes, length, bytes.Length - length)) > 0)
                length += count;
            if (length is <= 0 or > MaximumFileBytes) return ReadResult.Invalid;
            var document = JsonSerializer.Deserialize<Document>(bytes.AsSpan(0, length), Json);
            if (document is null || document.Version != FormatVersion || document.ScopeKey != scope.Key ||
                !ValidSlots(document.Slots)) return ReadResult.Invalid;
            slots = (int[])document.Slots.Clone();
            return ReadResult.Loaded;
        }
        catch (FileNotFoundException) { return ReadResult.Missing; }
        catch (DirectoryNotFoundException) { return ReadResult.Missing; }
        catch (JsonException) { return ReadResult.Invalid; }
        catch (Exception error) when (StorageFailure(error)) { return ReadResult.Unavailable; }
    }

    internal bool Write(Scope scope, IReadOnlyList<int>? slots)
    {
        if (!ValidSlots(slots)) return false;
        string? temporary = null;
        try
        {
            Directory.CreateDirectory(_directory);
            var bytes = JsonSerializer.SerializeToUtf8Bytes(new Document
            { Version = FormatVersion, ScopeKey = scope.Key, Slots = slots!.ToArray() }, Json);
            if (bytes.Length > MaximumFileBytes) return false;
            // Same-directory replacement never exposes a partially written JSON.
            // A private unique temporary name also keeps independent processes from
            // corrupting one another; the last explicit binding wins for one role.
            temporary = Path.Combine(_directory, scope.Key + "." + Guid.NewGuid().ToString("N") + ".tmp");
            using (var file = new FileStream(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                file.Write(bytes);
                file.Flush(flushToDisk: true);
            }
            File.Move(temporary, PathFor(scope), overwrite: true);
            temporary = null;
            return true;
        }
        catch (Exception error) when (StorageFailure(error)) { return false; }
        finally
        {
            if (temporary is not null)
                try { File.Delete(temporary); } catch (Exception error) when (StorageFailure(error)) { }
        }
    }
    private static bool ValidSlots(IReadOnlyList<int>? slots) =>
        slots is { Count: MobileRootSkillHotbar.SlotCount } && slots.All(id => id >= 0);
    private static bool StorageFailure(Exception error) =>
        error is IOException or UnauthorizedAccessException or System.Security.SecurityException or ArgumentException or NotSupportedException;
}
