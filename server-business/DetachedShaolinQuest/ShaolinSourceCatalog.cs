using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace Jianxia2.DetachedShaolinQuest;

public sealed record SourceRow(int Line, ImmutableDictionary<string, string> Cells)
{
    public string this[string name] => Cells[name];
}
public sealed record SourcePrize(int Id, int Line, string Kind, ImmutableArray<string> Arguments);
public sealed record QuestDefinition(int Id, int Line, string FromNpc, string ToNpc, string Acceptance,
    string Finish, ImmutableArray<SourcePrize> AcceptPrizes, ImmutableArray<SourcePrize> FinishPrizes,
    int RequiredCells, int RequiredWeight);

// Finite source reader. It never evaluates Lua or Command strings, and does not
// load WORLDDB, contacts, transport, assets, a GS process or a BusinessHost.
public sealed class ShaolinSourceCatalog
{
    public const string SourceCommit = "5988037fa7f800370581c30c23d3b12a37655a9c";
    public const string ManifestSha256 = "666f7c731e91f95a441c31d1cc89590b854e1f4b095b5d584a83ded81bfad927";
    public ImmutableDictionary<int, QuestDefinition> Quests { get; }
    public ImmutableDictionary<int, SourceRow> Conditions { get; }
    public SourceRow Porridge { get; }
    public int VerifiedFiles { get; }
    public static readonly ImmutableHashSet<int> ValidRoutes = ImmutableHashSet.Create(2, 3, 4, 6, 8, 9, 11, 12, 14, 15, 17, 18, 20, 21, 23, 25, 26, 27, 29, 30, 31, 32);

    private ShaolinSourceCatalog(Dictionary<string, byte[]> files)
    {
        VerifiedFiles = files.Count;
        var main = Table(files["settings/gtask/gtask_main.txt"]).Where(r => int.TryParse(r["Task_ID"], out _)).ToDictionary(r => Parse(r["Task_ID"]));
        var conditions = Table(files["settings/gtask/gtask_condition.txt"]).Where(r => int.TryParse(r["Condition_ID"], out _)).ToDictionary(r => Parse(r["Condition_ID"]));
        var prizes = Table(files["settings/gtask/gtask_prize.txt"]).Where(r => int.TryParse(r["Prize_ID"], out _)).ToDictionary(r => Parse(r["Prize_ID"]));
        var admitted = new[] { 283 }.Concat(Enumerable.Range(293, 11));
        var result = ImmutableDictionary.CreateBuilder<int, QuestDefinition>();
        foreach (int id in admitted)
        {
            var r = main[id];
            if (r["Task_Flag"] != "0" || r["Action_Room_Weight"] != "3;50" || r["Prize_Room_Weight"] != "3;50")
                throw new InvalidDataException("shaolin_task_domain");
            result.Add(id, new(id, r.Line, r["From_NPC"], r["To_NPC"], r["Ex_Condition"], r["Finish_Condition"],
                PrizeChain(r["Task_Action"], prizes), PrizeChain(r["Task_Prize"], prizes), 3, 50));
        }
        Quests = result.ToImmutable();
        Conditions = new[] { 1, 302, 304, 305, 306, 307, 347, 805, 822, 823, 824 }.ToImmutableDictionary(id => id, id => conditions[id]);
        Porridge = Table(files["settings/item/quest.txt"]).Single(r => r["大类型"] == "2" && r["副类型"] == "0" && r["详细类别"] == "5");
        if (Porridge["名字"] != "腊八粥" || Porridge["重量"] != "2" || Porridge["最大叠加数量"] != "1")
            throw new InvalidDataException("shaolin_porridge_domain");
        // These constants close the deliberately finite evaluator to this source.
        if (Quests[283].Acceptance != "(347|302)&822&805&304" || Quests[293].Acceptance != "305" ||
            Enumerable.Range(294, 7).Any(id => Quests[id].Acceptance != "1") ||
            Enumerable.Range(301, 3).Any(id => Quests[id].Acceptance != "306&307") ||
            Conditions[1]["Type"] != "ExTask" || Quests[297].Finish != "823" || Quests[298].Finish != "824")
            throw new InvalidDataException("shaolin_expression_domain");
    }

    // Reuses ten exact StarterStory resources instead of duplicating them in the
    // overlay; quest.txt is the additional exact recovered original input.
    public static ShaolinSourceCatalog Load(string starterOriginalRoot, string originalQuestFile)
    {
        using Stream resource = typeof(ShaolinSourceCatalog).Assembly.GetManifestResourceStream("DetachedShaolinQuest.Resources.sources.json")
            ?? throw new InvalidDataException("shaolin_manifest_missing");
        using var ms = new MemoryStream(); resource.CopyTo(ms); byte[] manifest = ms.ToArray();
        if (manifest.Length != 2639 || Hash(manifest) != ManifestSha256) throw new InvalidDataException("shaolin_manifest_hash");
        using var doc = JsonDocument.Parse(manifest);
        var root = doc.RootElement;
        if (root.GetProperty("schema").GetInt32() != 1 || root.GetProperty("sourceCommit").GetString() != SourceCommit || root.GetProperty("originalExecuted").GetBoolean())
            throw new InvalidDataException("shaolin_manifest_schema");
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal);
        foreach (var f in root.GetProperty("files").EnumerateArray())
        {
            string relative = f.GetProperty("path").GetString()!;
            string path = relative == "settings/item/quest.txt" ? originalQuestFile : Path.Combine(starterOriginalRoot, relative);
            int length = f.GetProperty("bytes").GetInt32();
            if (length is <= 0 or > 1024 * 1024) throw new InvalidDataException("shaolin_source_budget");
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (stream.Length != length) throw new InvalidDataException("shaolin_source_length");
            byte[] bytes = new byte[length]; stream.ReadExactly(bytes);
            if (stream.ReadByte() != -1 || Hash(bytes) != f.GetProperty("sha256").GetString()) throw new InvalidDataException("shaolin_source_sha256");
            using var git = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            git.AppendData(Encoding.ASCII.GetBytes("blob " + length.ToString(CultureInfo.InvariantCulture) + "\0")); git.AppendData(bytes);
            if (Convert.ToHexString(git.GetHashAndReset()).ToLowerInvariant() != f.GetProperty("gitBlob").GetString()) throw new InvalidDataException("shaolin_source_git_blob");
            files.Add(relative, bytes);
        }
        if (files.Count != 11) throw new InvalidDataException("shaolin_source_closure");
        return new(files);
    }

    private static ImmutableArray<SourcePrize> PrizeChain(string expression, Dictionary<int, SourceRow> rows) =>
        expression.Split('&').Select(token =>
        {
            int id = Parse(token); var row = rows[id];
            return new SourcePrize(id, row.Line, row["Type"], Enumerable.Range(1, 6).Select(n => row["Value_" + n]).ToImmutableArray());
        }).ToImmutableArray();
    private static IEnumerable<SourceRow> Table(byte[] bytes)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
        string[] lines = encoding.GetString(bytes).Replace("\r\n", "\n", StringComparison.Ordinal).Split('\n');
        string[] keys = lines[0].Split('\t');
        for (int i = 1; i < lines.Length; i++)
        {
            if (lines[i].Length == 0) continue;
            string[] cells = lines[i].Split('\t'); var row = ImmutableDictionary.CreateBuilder<string, string>(StringComparer.Ordinal);
            for (int j = 0; j < keys.Length; j++)
            {
                if (keys[j].Length == 0) continue;
                // quest.txt has two original reserved-number headers. Preserve
                // both values with an explicit one-based column suffix; never
                // overwrite a source cell or alter the hash-verified bytes.
                string key = row.ContainsKey(keys[j]) ? keys[j] + "[column" + (j + 1) + "]" : keys[j];
                row.Add(key, j < cells.Length ? cells[j] : "");
            }
            yield return new(i + 1, row.ToImmutable());
        }
    }
    internal static int Parse(string value) => int.Parse(value, NumberStyles.Integer, CultureInfo.InvariantCulture);
    internal static string Hash(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
