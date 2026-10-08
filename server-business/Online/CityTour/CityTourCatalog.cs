using System.Collections.ObjectModel;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.StarterStory;

namespace Jianxia2.BusinessHost.CityTour;

internal sealed record CityTourItemDefinition(int PrizeId, int Genre, int Detail, int Particular,
    string Name, int Quantity, int Weight, int RequiredLevel, int EquipmentSlot, int MaximumStack, string SourceArguments);
internal sealed record CityTourReward(int PrizeId, string Kind, int Amount, CityTourItemDefinition? Item = null);
internal sealed record CityTourDefinition(StarterStoryDefinition Story, int PreviousTask,
    IReadOnlyList<CityTourReward> Rewards, int AcceptMetricId = 0);

// Finite, byte-verified interpretation. No original Lua execution, generalized
// task expression evaluator, bag script, healing, growth or273/274 support.
internal sealed class CityTourCatalog
{
    internal const string SourceSha256 = "97f3b65ebf106d53e49a74495527fed4d8b5ffc8b1cfd733a6bf6b9b4ef07085";
    internal const string ManifestSha256 = "f7e2bdc98c3af7daedfa0fcdf2f2919b40fd0067f5f7afe85c78e90226851a7d";
    internal const string ResourceRelativePath = "CityTour/Resources";
    internal static readonly CityTourItemDefinition Bag = new(253, 2, 96, 1, "新手上衣包", 1, 0, 1, 0, 9999, "2,96,1,1");
    // Slot4 is a declared finite ring-slot choice. No ring equip operation is
    // enabled by this slice. Bag/medicine RequiredLevel1 is inert host metadata.
    internal static readonly CityTourItemDefinition Jade = new(254, 0, 102, 45, "新手玉佩", 1, 2, 1, 4, 1, "0,102,45,1,1,-1,-1,-1,-1,-1,-1");
    internal static readonly CityTourItemDefinition Medicine = new(255, 1, 0, 2, "金创散", 20, 0, 1, 0, 999, "1,0,2,20");
    internal static IReadOnlyList<CityTourItemDefinition> Items { get; } = Array.AsReadOnly(new[] { Bag, Jade, Medicine });
    internal IReadOnlyDictionary<int, CityTourDefinition> Definitions { get; }
    private CityTourCatalog(Dictionary<int, CityTourDefinition> definitions) => Definitions = new ReadOnlyDictionary<int, CityTourDefinition>(definitions);

    internal static CityTourCatalog Load(string root, bool includeFemale = false)
    {
        byte[] manifest = ReadVerified(Path.Combine(root, "manifest.json"), 3163, ManifestSha256);
        byte[] contract = ReadVerified(Path.Combine(root, "city-source-contract.json"), 25121, SourceSha256);
        using var manifestDoc = JsonDocument.Parse(manifest);
        var m = manifestDoc.RootElement;
        if (m.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit || m.GetProperty("originalExecuted").GetBoolean() ||
            m.GetProperty("sourceContractSha256").GetString() != SourceSha256 ||
            m.GetProperty("baseStarterSourceSha256").GetString() != StarterStoryCatalog.SourceSha256)
            throw new InvalidDataException("city_source_manifest");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding("GB18030", EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        var sources = new Dictionary<string, string[]>(StringComparer.Ordinal);
        foreach (var f in m.GetProperty("files").EnumerateArray())
        {
            string path = f.GetProperty("path").GetString()!;
            byte[] bytes = ReadVerified(Path.Combine(root, "original", path), f.GetProperty("bytes").GetInt32(),
                f.GetProperty("sha256").GetString()!, f.GetProperty("gitBlob").GetString());
            sources.Add(path, encoding.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n'));
        }
        if (sources.Count != 8) throw new InvalidDataException("city_source_closure");
        using var contractDoc = JsonDocument.Parse(contract);
        var c = contractDoc.RootElement;
        if (c.GetProperty("sourceCommit").GetString() != StarterStoryCatalog.SourceCommit ||
            !c.GetProperty("taskIds").EnumerateArray().Select(x => x.GetInt32()).SequenceEqual(CityTourPolicy.CityTaskIds))
            throw new InvalidDataException("city_source_scope");
        foreach (var (property, path) in new[] { ("tasks", "settings/gtask/gtask_main.txt"),
            ("conditions", "settings/gtask/gtask_condition.txt"), ("actionsAndRewards", "settings/gtask/gtask_prize.txt"),
            ("dialogs", "settings/gtask/gtask_dialog.txt") })
            foreach (var row in c.GetProperty(property).EnumerateArray()) VerifyRow(row, sources[path]);
        foreach (var table in c.GetProperty("itemTables").EnumerateObject())
            foreach (var row in table.Value.GetProperty("rows").EnumerateArray()) VerifyRow(row, sources[table.Name]);
        foreach (var row in c.GetProperty("navigation").EnumerateArray())
        {
            int offset = row.GetProperty("line").GetInt32() - 1;
            string[] values = Cells(row);
            if (!sources["settings/npc_search.ini"].Skip(offset).Take(values.Length).SequenceEqual(values))
                throw new InvalidDataException("city_navigation_source_row");
        }
        var prizeRows = c.GetProperty("actionsAndRewards").EnumerateArray().ToDictionary(r => int.Parse(Cells(r)[0], CultureInfo.InvariantCulture), Cells);
        foreach (var item in Items)
        {
            var row = prizeRows[item.PrizeId];
            if (row[1] != "Item" || row[2] != item.SourceArguments || row[3] != item.Name) throw new InvalidDataException("city_source_item_award");
        }
        var expectedConditions = new Dictionary<int, string> { [264] = "297&804&805", [266] = "298", [268] = "300|301", [269] = "1", [270] = "1", [271] = "1", [272] = "1" };
        var expectedRewards = new Dictionary<int, string> { [264] = "253&246", [266] = "254&246", [268] = "255&247", [269] = "247&245", [270] = "247&245", [271] = "247&245", [272] = "248" };
        var result = new Dictionary<int, CityTourDefinition>();
        foreach (var row in c.GetProperty("tasks").EnumerateArray())
        {
            string[] cells = Cells(row); int id = int.Parse(cells[1], CultureInfo.InvariantCulture);
            if (!expectedConditions.TryGetValue(id, out string? condition) || cells[2] != "0" || cells[5] != condition || cells[6] != "" ||
                cells[7] != (id == 268 ? "241&965" : "241") || cells[8] != expectedRewards[id] ||
                cells[9] != "3;50" || cells[10] != "3;50" || cells[11] != "-1" || cells[12] != "-1")
                throw new InvalidDataException("city_source_task");
            string[] accept = Cells(c.GetProperty("dialogs").EnumerateArray().Single(d => Cells(d)[0] == cells[1] && Cells(d)[1] == "get_talk"));
            string[] finish = Cells(c.GetProperty("dialogs").EnumerateArray().Single(d => Cells(d)[0] == cells[1] && Cells(d)[1] == "finish_talk"));
            var story = new StarterStoryDefinition(id, cells[0], cells[3], cells[4], NpcKey(cells[3]), NpcKey(cells[4]),
                Dialogue(accept), Dialogue(finish), accept[23], finish[23], row.GetProperty("line").GetInt32());
            var rewards = new List<CityTourReward>();
            foreach (string token in cells[8].Split('&'))
            {
                int prize = int.Parse(token, CultureInfo.InvariantCulture); var p = prizeRows[prize];
                var item = Items.SingleOrDefault(i => i.PrizeId == prize);
                if (item is not null) rewards.Add(new(prize, "Item", item.Quantity, item));
                else if (p[1] == "Exp" && prize is 246 or 247 or 248 || p[1] == "Money" && prize == 245)
                    rewards.Add(new(prize, p[1], int.Parse(p[2], CultureInfo.InvariantCulture)));
                else throw new InvalidDataException("city_source_reward_type");
            }
            result.Add(id, new(story, CityTourPolicy.PreviousTask(id), rewards.AsReadOnly(), id == 268 ? 965 : 0));
        }
        if (result.Count != 7) throw new InvalidDataException("city_source_task_count");
        if (includeFemale)
            foreach (var task in FemaleStoryCatalog.Load(root, sources)) result.Add(task.Story.Id, task);
        return new(result);
    }

    internal static IReadOnlyList<string> Dialogue(string[] cells) => Array.AsReadOnly(cells.Skip(2).Take(20).TakeWhile(s => s.Length != 0).ToArray());
    internal static string NpcKey(string name) => name switch
    {
        "武器店老板" => "weapons", "男装店老板" => "mens-clothing", "女装店老板" => "womens-clothing", "饰品店老板" => "accessories",
        "药店老板" => "medicine", "杂货店老板" => "general-store", "野叟" => "yesou",
        "城门卫兵" => "city-guard", "武师" => "martial-teacher", _ => throw new InvalidDataException("city_npc_domain")
    };
    internal static string[] Cells(JsonElement row) => row.GetProperty("cells").EnumerateArray().Select(x => x.GetString()!).ToArray();
    internal static void VerifyRow(JsonElement row, string[] lines)
    {
        int index = row.GetProperty("line").GetInt32() - 1;
        if (index < 0 || index >= lines.Length || !lines[index].Split('\t').SequenceEqual(Cells(row))) throw new InvalidDataException("city_source_row");
    }
    internal static byte[] ReadVerified(string path, int length, string sha256, string? gitBlob = null)
    {
        if (length is < 1 or > 2 * 1024 * 1024) throw new InvalidDataException("city_source_budget");
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (stream.Length != length) throw new InvalidDataException("city_source_length");
        byte[] bytes = new byte[length]; stream.ReadExactly(bytes);
        if (stream.ReadByte() != -1 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != sha256) throw new InvalidDataException("city_source_hash");
        if (gitBlob is not null)
        {
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0")); hash.AppendData(bytes);
            if (Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant() != gitBlob) throw new InvalidDataException("city_source_git_blob");
        }
        return bytes;
    }
}
