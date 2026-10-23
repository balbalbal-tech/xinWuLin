using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.StarterTown;

// Only hash-closed tabular rows are decoded. Script bytes prove provenance and
// remain inert; no original GS/Lua or NPC-template parser runs in this adapter.
internal sealed class StarterTownCatalog
{
    internal const string SourceSha256 = "86c437a2f7185f115e62953311ebc47412e60529925fb4cb74f6e2904cabe85a";
    internal const string ManifestSha256 = "0384e99cade88333f379194bae09c6dd67557f74fc25cf772922119b8891694a";
    internal const string ResourceRelativePath = "StarterTown/Resources";
    // Cold Store validation must use the same pinned source as live grants.
    // Loaded only for an existing town state, never for unrelated players.
    private static readonly Lazy<StarterTownCatalog> ShippingCatalog = new(() => Load(Path.Combine(AppContext.BaseDirectory, ResourceRelativePath)));
    internal static StarterTownCatalog Shipping => ShippingCatalog.Value;
    internal IReadOnlyDictionary<int, StarterTownRewardPlan> RewardPlans { get; }
    internal IReadOnlyDictionary<int, StarterStoryDefinition> Definitions { get; }
    private StarterTownCatalog(Dictionary<int, StarterStoryDefinition> definitions, Dictionary<int, StarterTownRewardPlan> plans)
    {
        Definitions = new System.Collections.ObjectModel.ReadOnlyDictionary<int, StarterStoryDefinition>(definitions);
        RewardPlans = new System.Collections.ObjectModel.ReadOnlyDictionary<int, StarterTownRewardPlan>(plans);
    }
    internal static StarterTownCatalog Load(string resourceRoot)
    {
        using var manifest = JsonDocument.Parse(Read(Path.Combine(resourceRoot, "manifest.json"), 3166, ManifestSha256));
        using var contract = JsonDocument.Parse(Read(Path.Combine(resourceRoot, "source-contract.json"), 13439, SourceSha256));
        if (manifest.RootElement.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit ||
            manifest.RootElement.GetProperty("originalExecuted").GetBoolean() ||
            manifest.RootElement.GetProperty("sourceContractSha256").GetString() != SourceSha256 ||
            contract.RootElement.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit)
            throw new InvalidDataException("starter_town_source_identity");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        Dictionary<string, string[]> sources = new(StringComparer.Ordinal);
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateArray())
        {
            string path = file.GetProperty("path").GetString()!;
            byte[] bytes = Read(Path.Combine(resourceRoot, "original", path), file.GetProperty("bytes").GetInt32(), file.GetProperty("sha256").GetString()!, file.GetProperty("gitBlob").GetString());
            sources.Add(path, path.EndsWith(".txt", StringComparison.Ordinal) ? gbk.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n') : []);
        }
        if (sources.Count != 8) throw new InvalidDataException("starter_town_source_closure");
        var root = contract.RootElement;
        foreach (var (name, path) in new[] { ("tasks", "settings/gtask/gtask_main.txt"), ("conditions", "settings/gtask/gtask_condition.txt"),
            ("actions", "settings/gtask/gtask_prize.txt"), ("dialogue", "settings/gtask/gtask_dialog.txt") })
            foreach (var row in root.GetProperty(name).EnumerateArray())
            {
                int index = row.GetProperty("line").GetInt32() - 1;
                if (index < 0 || index >= sources[path].Length || !sources[path][index].Split('\t').SequenceEqual(Cells(row)))
                    throw new InvalidDataException("starter_town_source_row");
            }
        var definitions = new Dictionary<int, StarterStoryDefinition>();
        var plans = new Dictionary<int, StarterTownRewardPlan>();
        foreach (var task in root.GetProperty("tasks").EnumerateArray())
        {
            string[] cells = Cells(task); int id = int.Parse(cells[1], CultureInfo.InvariantCulture);
            if (id is < 274 or > 278 || cells[2] != "0" || cells[5] != "1" || cells[9] != "3;50" || cells[10] != "3;50" || cells[11] != "-1" || cells[12] != "-1" ||
                cells[6] != (id == 274 ? "807" : id == 277 ? "870" : "") ||
                cells[7] != (id == 274 ? "241&657&7001&7002" : id == 278 ? "241&967" : "241") ||
                cells[8] != (id == 274 ? "248&657" : id == 277 ? "249" : "249&245")) throw new InvalidDataException("starter_town_task_domain");
            plans.Add(id, StarterTownRewardPlan.Compile(cells[8], root.GetProperty("actions")));
            var accept = Cells(root.GetProperty("dialogue").EnumerateArray().Single(row => Cells(row)[0] == cells[1] && Cells(row)[1] == "get_talk"));
            var finish = Cells(root.GetProperty("dialogue").EnumerateArray().Single(row => Cells(row)[0] == cells[1] && Cells(row)[1] == "finish_talk"));
            definitions.Add(id, new(id, cells[0], cells[3], cells[4], NpcKey(cells[3]), NpcKey(cells[4]),
                Array.AsReadOnly(accept.Skip(2).Take(20).TakeWhile(value => value.Length != 0).ToArray()),
                Array.AsReadOnly(finish.Skip(2).Take(20).TakeWhile(value => value.Length != 0).ToArray()), accept[23], finish[23], task.GetProperty("line").GetInt32()));
        }
        if (definitions.Count != 5 || !root.GetProperty("missingActionDefinitions").EnumerateArray().Select(v => v.GetInt32()).SequenceEqual(new[] { 7001, 7002 }))
            throw new InvalidDataException("starter_town_source_scope");
        if (sources["settings/gtask/gtask_prize.txt"].Any(line => line.StartsWith("7001\t", StringComparison.Ordinal) || line.StartsWith("7002\t", StringComparison.Ordinal)))
            throw new InvalidDataException("starter_town_omission_no_longer_unknown");
        return new(definitions, plans);
    }
    private static string NpcKey(string name) => name switch
    { "武师" => "martial-teacher", "酒楼老板" => "restaurant", "镖师" => "escort", "野叟" => "yesou", "物品保管人" => "storage", _ => throw new InvalidDataException("starter_town_npc_domain") };
    private static string[] Cells(JsonElement row) => row.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
    private static byte[] Read(string path, int length, string sha256, string? blob = null)
    {
        if (length is < 1 or > 1024 * 1024) throw new InvalidDataException("starter_town_source_budget");
        using var stream = File.OpenRead(path);
        if (stream.Length != length) throw new InvalidDataException("starter_town_source_length");
        byte[] bytes = new byte[length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha256) throw new InvalidDataException("starter_town_source_hash");
        if (blob is not null)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0")); hash.AppendData(bytes);
            if (Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant() != blob) throw new InvalidDataException("starter_town_source_blob");
        }
        return bytes;
    }
}

// Bounded projection of already verified finish references. This does not add a
// task, change admission, or silently discard non-reward source operations.
internal sealed record StarterTownRewardPlan(IReadOnlyList<StarterStoryAction> Actions, int Experience, int Cash)
{
    internal static StarterTownRewardPlan Compile(string references, JsonElement rows)
    {
        var ids = references.Split('&', StringSplitOptions.None);
        var selected = rows.EnumerateArray().Where(row => ids.Contains(row.GetProperty("cells")[0].GetString(), StringComparer.Ordinal)).ToArray();
        using var projected = JsonDocument.Parse(JsonSerializer.Serialize(selected));
        var actions = StarterStoryActionRules.Compile("", references, projected.RootElement).Finish;
        if (actions.Count is < 1 or > 2 || actions[0].Kind != StarterStoryActionKind.Experience ||
            actions.Skip(1).Any(a => a.Kind != StarterStoryActionKind.Cash &&
                !(a.Kind == StarterStoryActionKind.SetTaskVariable && a.Key == 3378 && a.Amount == 0)))
            throw new InvalidDataException("starter_town_finish_plan_capability");
        return new(actions, actions[0].Amount, actions.Where(a => a.Kind == StarterStoryActionKind.Cash).Sum(a => a.Amount));
    }
}
