using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.StarterTraining;

// Only hash-closed tabular rows are decoded. Script bytes prove provenance and
// remain inert; no original GS/Lua or NPC-template parser runs in this adapter.
internal sealed class StarterTrainingCatalog
{
    internal const string SourceSha256 = "0df625e0d71249c1a7b31e66f4022482151bebd3e1dcb01cfbe42e200d4006f7";
    internal const string ManifestSha256 = "1333451410010b4f731c64b7d433b0bfbefa3ba346524bb897670b8325d2f0de";
    internal const string ResourceRelativePath = "StarterTraining/Resources";
    // Cold validation loads the same pinned source only for an existing completion.
    private static readonly Lazy<StarterTrainingCatalog> ShippingCatalog = new(() => Load(Path.Combine(AppContext.BaseDirectory, ResourceRelativePath)));
    internal static StarterTrainingCatalog Shipping => ShippingCatalog.Value;
    internal StarterStoryDefinition Definition { get; }
    internal StarterTrainingRewardPlan RewardPlan { get; }
    private StarterTrainingCatalog(StarterStoryDefinition definition, StarterTrainingRewardPlan rewardPlan)
    { Definition = definition; RewardPlan = rewardPlan; }
    internal static StarterTrainingCatalog Load(string resourceRoot)
    {
        using var manifest = JsonDocument.Parse(Read(Path.Combine(resourceRoot, "manifest.json"), 2038, ManifestSha256));
        using var contract = JsonDocument.Parse(Read(Path.Combine(resourceRoot, "source-contract.json"), 3621, SourceSha256));
        if (manifest.RootElement.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit ||
            manifest.RootElement.GetProperty("originalExecuted").GetBoolean() ||
            manifest.RootElement.GetProperty("sourceContractSha256").GetString() != SourceSha256 ||
            contract.RootElement.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit)
            throw new InvalidDataException("starter_training_source_identity");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var gbk = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        Dictionary<string, string[]> sources = new(StringComparer.Ordinal);
        foreach (var file in manifest.RootElement.GetProperty("files").EnumerateArray())
        {
            string path = file.GetProperty("path").GetString()!;
            byte[] bytes = Read(Path.Combine(resourceRoot, "original", path), file.GetProperty("bytes").GetInt32(), file.GetProperty("sha256").GetString()!, file.GetProperty("gitBlob").GetString());
            sources.Add(path, path.EndsWith(".txt", StringComparison.Ordinal) ? gbk.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n') : []);
        }
        if (sources.Count != 8) throw new InvalidDataException("starter_training_source_closure");
        var root = contract.RootElement;
        foreach (var (name, path) in new[] { ("tasks", "settings/gtask/gtask_main.txt"), ("conditions", "settings/gtask/gtask_condition.txt"),
            ("actions", "settings/gtask/gtask_prize.txt"), ("dialogue", "settings/gtask/gtask_dialog.txt"), ("killTrigger", "settings/trigger/kill.txt") })
            foreach (var row in root.GetProperty(name).EnumerateArray())
            {
                int index = row.GetProperty("line").GetInt32() - 1;
                if (index < 0 || index >= sources[path].Length || !sources[path][index].Split('\t').SequenceEqual(Cells(row)))
                    throw new InvalidDataException("starter_training_source_row");
            }
        var task = root.GetProperty("tasks").EnumerateArray().Single(); string[] cells = Cells(task);
        if (!cells.Take(13).SequenceEqual(new[] { "牛刀小试", "273", "0", "武师", "武师", "1", "825", "241&966&706", "248&252", "3;50", "3;50", "-1", "-1" }))
            throw new InvalidDataException("starter_training_task_domain");
        var accept = Cells(root.GetProperty("dialogue").EnumerateArray().Single(r => Cells(r)[1] == "get_talk"));
        var finish = Cells(root.GetProperty("dialogue").EnumerateArray().Single(r => Cells(r)[1] == "finish_talk"));
        return new(new(273, cells[0], cells[3], cells[4], "martial-teacher", "martial-teacher",
            Array.AsReadOnly(accept.Skip(2).Take(20).TakeWhile(s => s.Length != 0).ToArray()),
            Array.AsReadOnly(finish.Skip(2).Take(20).TakeWhile(s => s.Length != 0).ToArray()), accept[23], finish[23], task.GetProperty("line").GetInt32()), StarterTrainingRewardPlan.Compile(cells[8], root.GetProperty("actions")));
    }
    private static string[] Cells(JsonElement row) => row.GetProperty("cells").EnumerateArray().Select(c => c.GetString()!).ToArray();
    private static byte[] Read(string path, int length, string sha256, string? blob = null)
    {
        if (length is < 1 or > 1024 * 1024) throw new InvalidDataException("starter_training_source_budget");
        using var stream = File.OpenRead(path);
        if (stream.Length != length) throw new InvalidDataException("starter_training_source_length");
        byte[] bytes = new byte[length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha256) throw new InvalidDataException("starter_training_source_hash");
        if (blob is not null)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0")); hash.AppendData(bytes);
            if (Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant() != blob) throw new InvalidDataException("starter_training_source_blob");
        }
        return bytes;
    }
}

// Only the already-verified training finish references, not Trigger/Stat accept
// mechanics. All referenced operations must be supported, in original order.
internal sealed record StarterTrainingRewardPlan(IReadOnlyList<StarterStoryAction> Actions)
{
    internal int Experience => Actions[0].Amount;
    internal int Cash => Actions[1].Amount;
    internal static StarterTrainingRewardPlan Compile(string references, JsonElement rows)
    {
        if (references.Length > 512 || rows.ValueKind != JsonValueKind.Array || rows.GetArrayLength() > 4096)
            throw new InvalidDataException("starter_training_finish_plan_shape");
        var ids = references.Split('&', StringSplitOptions.None);
        var selected = rows.EnumerateArray().Where(row => ids.Contains(row.GetProperty("cells")[0].GetString(), StringComparer.Ordinal)).ToArray();
        using var projected = JsonDocument.Parse(JsonSerializer.Serialize(selected));
        var actions = StarterStoryActionRules.Compile("", references, projected.RootElement).Finish;
        if (actions.Count != 2 || actions[0].Kind != StarterStoryActionKind.Experience || actions[1].Kind != StarterStoryActionKind.Cash)
            throw new InvalidDataException("starter_training_finish_plan_capability");
        return new(actions);
    }
}
