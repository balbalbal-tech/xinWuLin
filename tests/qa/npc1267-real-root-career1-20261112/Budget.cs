using System.Diagnostics;
using System.Security.Cryptography;
using System.Text.Json;
using XinWuLin.All31ManualLevel.Persistence;

namespace Npc1267RealRoot;

internal static class Files
{
    internal static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    internal static void CanonicalNoLinks(string path, bool existingFile = false)
    {
        if (!Path.IsPathFullyQualified(path) || Path.GetFullPath(path) != path) throw new IOException("root_slice_canonical_path");
        for (string? p = path; p is not null; p = Path.GetDirectoryName(p))
        {
            FileSystemInfo info = Directory.Exists(p) ? new DirectoryInfo(p) : new FileInfo(p);
            if (info.LinkTarget is not null || info.Exists && (info.Attributes & FileAttributes.ReparsePoint) != 0)
                throw new IOException("root_slice_link_forbidden");
            if (Path.GetDirectoryName(p) == p) break;
        }
        if (existingFile && !File.Exists(path)) throw new IOException("root_slice_input_missing");
    }
    // Lease metadata is intentionally not a content hash or proof of handle/inode identity.
    internal sealed record InventoryEntry(string Kind, long Bytes, string? ContentSha256,
        int? Attributes, long? CreationTimeUtcTicks, long? LastWriteTimeUtcTicks);
    internal static SortedDictionary<string, InventoryEntry> Inventory(string root)
    {
        CanonicalNoLinks(root);
        if (!Directory.Exists(root)) throw new IOException("root_slice_inventory_directory_required");
        var result = new SortedDictionary<string, InventoryEntry>(StringComparer.Ordinal);
        bool leaseSeen = false;
        foreach (string file in Directory.GetFileSystemEntries(root).Order(StringComparer.Ordinal))
        {
            CanonicalNoLinks(file, true);
            // FileInfo existence/attributes do NOT establish Unix S_ISREG.
            // The exact supervising Python allocation/measure gates must accept
            // the complete tree before a run can be reported successful.
            var info = new FileInfo(file); info.Refresh();
            if (!info.Exists || (info.Attributes & FileAttributes.Directory) != 0)
                throw new IOException("root_slice_inventory_exists_non_directory_required");
            string name = Path.GetFileName(file);
            if (name == "combat-quest.lease")
            {
                // Store deliberately owns FileShare.None. Never open this live control
                // file, change its sharing/lock, or treat a read failure as permission.
                if (info.Length != 0) throw new IOException("root_slice_lease_metadata_zero_length_required");
                result.Add(name, new("lease_metadata", 0, null, (int)info.Attributes,
                    info.CreationTimeUtc.Ticks, info.LastWriteTimeUtc.Ticks));
                leaseSeen = true;
                continue;
            }
            byte[] bytes = File.ReadAllBytes(file); // Every other entry is content-covered; failures propagate.
            info.Refresh();
            if (!info.Exists || info.Length != bytes.LongLength)
                throw new IOException("root_slice_business_file_changed_during_read");
            result.Add(name, new("business_content_hash", bytes.LongLength, Hash(bytes), null, null, null));
        }
        if (!leaseSeen) throw new IOException("root_slice_lease_metadata_missing");
        return result;
    }
}

// Same observed private-root limits as the existing Store window, never quotas.
// Only primary is used. The foreign 2MiB/2-commit allowance is not consumed.
internal sealed class Budget
{
    internal string Parent { get; }
    internal string Root => Path.Combine(Parent, "primary");
    private readonly Stopwatch elapsed = Stopwatch.StartNew();
    private int sequence, writeCalls;
    private bool started;
    internal Budget(string parent) { Files.CanonicalNoLinks(parent); Parent = parent; }
    internal void Start()
    {
        if (started || Directory.Exists(Parent) || File.Exists(Parent)) throw new IOException("root_slice_fresh_parent_required");
        Directory.CreateDirectory(Parent); started = true; Observe();
    }
    internal void Observe()
    {
        if (elapsed.Elapsed > TimeSpan.FromSeconds(60)) throw new IOException("root_slice_time_preserve");
        if (!started) return;
        Files.CanonicalNoLinks(Parent);
        if (Directory.GetFiles(Parent).Length != 0 || Directory.GetDirectories(Parent).Any(x => Path.GetFileName(x) != "primary"))
            throw new IOException("root_slice_output_scope");
        if (!Directory.Exists(Root)) return;
        Files.CanonicalNoLinks(Root);
        if (Directory.GetDirectories(Root).Length != 0) throw new IOException("root_slice_nested_output");
        var files = Directory.GetFiles(Root).Select(x => new FileInfo(x)).ToArray();
        foreach (var f in files) Files.CanonicalNoLinks(f.FullName, true);
        if (files.Any(x => x.Length > 256 * 1024)) throw new IOException("root_slice_file_observation_preserve");
        long allocated = 4096 + files.Sum(x => checked((x.Length + 4095) / 4096 * 4096));
        if (allocated > 12L * 1024 * 1024 || files.Count(x => x.Name.StartsWith("commit-", StringComparison.Ordinal)) > 22)
            throw new IOException("root_slice_primary_observation_preserve");
        if (allocated + 4096 > 16L * 1024 * 1024) throw new IOException("root_slice_total_observation_preserve");
    }
    internal T Write<T>(string operation, Func<T> action)
    {
        if (!started || ++writeCalls > 22) throw new IOException("root_slice_write_call_cap");
        Observe(); Emit("before", operation, null); Exception? original = null;
        try { return action(); }
        catch (Exception e) { original = e; throw; }
        finally
        {
            try { Observe(); Emit("after", operation, null); }
            catch (Exception budget)
            {
                if (original is not null) throw new AggregateException("root_slice_operation_and_budget_failure_preserve", original, budget);
                throw;
            }
        }
    }
    internal void Emit(string phase, string operation, CombatQuestSnapshot? s)
    {
        Console.WriteLine(JsonSerializer.Serialize(new { kind = "npc1267-root-event", sequence = ++sequence, phase, operation,
            revision = s?.StoreRevision, rootSha256 = s?.AggregateSha256, character = s?.CharacterId,
            earned = s?.TotalExperience, spent = s?.SpentExperience, available = s?.AvailableExperience,
            level = s?.DerivedLevel, reviewedRevision = s?.ReviewedGuides1267?.Revision }));
        Console.Out.Flush();
    }
}
