using System.Diagnostics;
using System.Text.Json;
namespace OrdinaryGroundSmallWindow;

// Portable observations only: no lock, ACK protocol, watchdog or kernel quota.
// A separate supervised process envelope is needed for strict test-time cleanup.
internal sealed class BudgetGate(string parent)
{
    private readonly Stopwatch timer = Stopwatch.StartNew();
    private readonly Dictionary<string, int> counts = new(StringComparer.Ordinal);
    private readonly Dictionary<string, int> completed = new(StringComparer.Ordinal);
    private static readonly Dictionary<string, int> Maximum = new(StringComparer.Ordinal)
    {
        ["create"]=1,["map_genesis"]=1,["claim_training"]=1,["attack"]=16,["move"]=2,["pickup"]=1,
        ["reject_stale"]=1,["reject_unknown"]=1,["reject_foreign"]=1,["reject_range"]=1,
        ["reject_operation_replay"]=1,["reject_offer_replay"]=1,["reject22_open"]=1,["reject14_open"]=1,["cold_open"]=1
    };
    private int sequence;
    private bool started, finished;
    internal void Start()
    {
        if (started) throw new InvalidOperationException("replay_start_once");
        if (timer.Elapsed > TimeSpan.FromSeconds(60)) throw new IOException("replay_time_observation_exceeded_preserve");
        ReplayPaths.RequireAbsent(parent); // Recheck after real input parsing, before creation.
        Directory.CreateDirectory(parent); started = true; Observe();
        Event("startup", "primary", "load_inputs");
    }
    private void Observe()
    {
        if (timer.Elapsed > TimeSpan.FromSeconds(60)) throw new IOException("replay_time_observation_exceeded_preserve");
        if (!Directory.Exists(parent)) throw new IOException("replay_output_missing");
        ReplayPaths.RejectLinks(parent);
        if (Directory.EnumerateFiles(parent).Any() || Directory.EnumerateDirectories(parent).Any(x => Path.GetFileName(x) is not ("primary" or "foreign")))
            throw new IOException("replay_unexpected_output_entry");
        long total = 4096;
        foreach (string label in new[] { "primary", "foreign" })
        {
            string root = Path.Combine(parent, label);
            ReplayPaths.RejectLinks(root);
            if (!Directory.Exists(root))
            {
                if (File.Exists(root)) throw new IOException("replay_root_is_file");
                continue;
            }
            if (Directory.EnumerateDirectories(root).Any()) throw new IOException("replay_unexpected_nested_directory");
            var files = Directory.GetFiles(root).Select(x => new FileInfo(x)).ToArray();
            foreach (var f in files) ReplayPaths.RejectLinks(f.FullName);
            if (files.Any(f => f.Length > 256 * 1024)) throw new IOException("replay_business_file_observation_exceeded_preserve");
            long size = 4096 + files.Sum(f => checked(((f.Length + 4095) / 4096) * 4096));
            int commits = files.Count(f => f.Name.StartsWith("commit-", StringComparison.Ordinal));
            if (size > (label == "primary" ? 12L : 2L) * 1024 * 1024 || commits > (label == "primary" ? 22 : 2))
                throw new IOException("replay_root_observation_exceeded_preserve");
            total = checked(total + size);
        }
        if (total > 16L * 1024 * 1024) throw new IOException("replay_total_logical_observation_exceeded_preserve");
    }
    private void Event(string phase, string root, string operation)
    {
        Console.WriteLine(JsonSerializer.Serialize(new { kind="store23-event", sequence=++sequence, phase, root, operation,
            elapsedMilliseconds=timer.ElapsedMilliseconds, supervisorAcknowledgmentRequired=false }));
        Console.Out.Flush();
    }
    internal T Run<T>(string root, string operation, Func<T> action)
    {
        if (!started || finished || root is not ("primary" or "foreign") || !Maximum.TryGetValue(operation, out int limit) ||
            root == "foreign" && operation is not ("create" or "map_genesis"))
            throw new InvalidOperationException("replay_operation_scope");
        string key = root + ":" + operation;
        int count = counts.GetValueOrDefault(key) + 1;
        if (count > limit) throw new InvalidOperationException("replay_operation_count_limit");
        counts[key] = count; Observe(); Event("before", root, operation); Exception? original = null;
        try { return action(); }
        catch (Exception e) { original = e; throw; }
        finally
        {
            try { Observe(); completed[key] = completed.GetValueOrDefault(key) + 1; Event("after", root, operation); }
            catch (Exception budget)
            {
                if (original is not null) throw new AggregateException("operation_and_replay_observation_failed_preserve", original, budget);
                throw;
            }
        }
    }
    internal void Result(bool passed, string detail)
    {
        if (finished) throw new InvalidOperationException("replay_result_once");
        if (passed)
        {
            Observe();
            var expected = Maximum.ToDictionary(x => "primary:" + x.Key, x => x.Value, StringComparer.Ordinal);
            int attacks = counts.GetValueOrDefault("primary:attack");
            expected["primary:attack"] = attacks; expected["foreign:create"] = 1; expected["foreign:map_genesis"] = 1;
            if (attacks is < 1 or > 16 || counts.Count != expected.Count || completed.Count != expected.Count ||
                expected.Any(x => counts.GetValueOrDefault(x.Key) != x.Value || completed.GetValueOrDefault(x.Key) != x.Value))
                throw new InvalidOperationException("replay_incomplete_scenario");
        }
        finished = true;
        if (detail.Length > 12000) detail = detail[..12000];
        Console.WriteLine(JsonSerializer.Serialize(new { kind="store23-result", passed, detail, counts, completed,
            outputParent=parent, rootsPreserved=true, hardProcessOrDiskBound=false, acknowledgedWriteGate=false }));
        Console.Out.Flush();
    }
}
