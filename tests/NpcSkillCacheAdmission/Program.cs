using System.Globalization;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Server.GS.NativeSkill701;

if (args.Length != 2) throw new ArgumentException("Usage: repository-root report-output-outside-repository");
string root = Path.GetFullPath(args[0]);
string output = Path.GetFullPath(args[1]);
if (output == root || output.StartsWith(root + Path.DirectorySeparatorChar, StringComparison.Ordinal))
    throw new ArgumentException("Keep generated report outside the inspected repository.");
int checks = 0;
void Check(bool condition, string name)
{
    checks++;
    if (!condition) throw new InvalidDataException(name);
}
bool Disposed(Action action)
{
    try { action(); return false; }
    catch (ObjectDisposedException) { return true; }
}
const string npcPath = "server-business/Online/CombatTestMap/Resources/npcs.original.txt";
const string masterPath = "config/skill-configuration/all-source-skills.v1.json.gz";
byte[] npc = File.ReadAllBytes(Path.Combine(root, npcPath));
string npcHash = Convert.ToHexString(SHA256.HashData(npc)).ToLowerInvariant();
Check(npcHash == "914d9c98314152137be8bb196849efd6bae02d0ce95cbeedba2d60a2f01b8e47", "exact NPC source");
byte[] master = File.ReadAllBytes(Path.Combine(root, masterPath));
using var compressed = new MemoryStream(master);
using var gzip = new GZipStream(compressed, CompressionMode.Decompress);
using var document = JsonDocument.Parse(gzip);
var maximumById = document.RootElement.GetProperty("skills").EnumerateArray()
    .ToDictionary(s => s.GetProperty("sourceSkillId").GetInt32(),
        s => s.GetProperty("maxLevel").ValueKind == JsonValueKind.Null ? (int?)null : s.GetProperty("maxLevel").GetInt32());
Check(maximumById.Count == 2895, "unique master IDs");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
string[] rows = Encoding.GetEncoding(936).GetString(npc).Split("\r\n");
Check(rows[0].Split('\t')[25] == "技能1编号", "source field index");
using var cache = NewOwnedSkill701Cache.NewCreateUnpublished701Only();
var original = cache.NewInspectInputs();
Check(original.PhysicalRow == 663 && original.OriginalIndex == 662 && original.TableRows == 2896 &&
    original.AcceptedRows == 2895 && original.MaxLevel == 20 && original.MaxExpandLevel == 20 &&
    original.MaxExpandCellStatus == 0, "actual manager input defaults, not fixture metadata");
var emptyLifetime = new NewSkill701CacheLifetime(true, 0, 0, 0);
Check(cache.NewInspectLifetime() == emptyLifetime, "fresh actual cache");
int attempted = 0, preservedPositive = 0, overMaximum = 0, positiveMissing = 0, emptyLevel = 0, sourceRows = 0;
void RejectWithoutMutation(int id, int level, string label)
{
    Check(cache.NewGetOriginal(id, level, out var view) == NewSkill701CacheResult.UnsupportedDomain && view is null,
        label + " rejected with no borrowed view");
    Check(cache.NewInspectLifetime() == emptyLifetime, label + " no allocation, entry or release");
    Check(cache.NewCopyLoadSteps().Length == 0, label + " no load/cache-store steps");
    attempted++;
}
foreach ((string row, int index) in rows.Select((row, index) => (row, index)).Skip(1))
{
    if (row.Length == 0) continue;
    var cells = row.Split('\t');
    Check(cells.Length == 54, "source width at " + (index + 1));
    sourceRows++;
    for (int slot = 0; slot < 4; slot++)
    {
        int n = 25 + slot * 3;
        int Parse(string value) => value.Length == 0 ? 0 : int.Parse(value, CultureInfo.InvariantCulture);
        int id = Parse(cells[n]), level = Parse(cells[n+1]);
        if (id == 701 && level == 2)
        {
            // Deliberately do NOT call the supported positive path: it loads real Lua.
            preservedPositive++;
            continue;
        }
        if (id > 0)
        {
            if (!maximumById.TryGetValue(id, out int? maximum)) positiveMissing++;
            else if (maximum.HasValue && level > maximum.Value) overMaximum++;
            if (level == 0) emptyLevel++;
        }
        RejectWithoutMutation(id, level, $"line {index+1} slot {slot+1}");
    }
}
Check(sourceRows == 4952 && attempted + preservedPositive == 19808, "all source slots accounted");
Check(overMaximum == 108 && positiveMissing == 19 && emptyLevel == 4, "all audited special cases actually rejected");
int sourceAttempts = attempted;
foreach (int id in new[] { int.MinValue, -1, 0, 700, 701, 702, 66237, 65535, 65536, int.MaxValue })
    foreach (int level in new[] { int.MinValue, -1, 0, 1, 2, 20, 21, 258, 65536, int.MaxValue })
        if (id != 701 || level != 2) RejectWithoutMutation(id, level, $"explicit boundary {id}/{level}");
Check(cache.NewInspectInputs() == original, "repeated unsupported calls preserve actual manager metadata");
Check(cache.NewTryReadOriginalType(701, out int originalIndex, out int type) && originalIndex == 662 && type == 0,
    "metadata read remains usable after all rejections");
Check(cache.NewTryReadOriginalType(0, out int missingIndex, out int missingType) && missingIndex == -1 && missingType == -1,
    "actual missing ID retains original missing lookup");
Check(!cache.NewTryReadOriginalType(1366, out _, out _), "other master presence grants no metadata capability");
using var second = NewOwnedSkill701Cache.NewCreateUnpublished701Only();
Check(second.NewInspectLifetime() == emptyLifetime && second.NewInspectInputs() == original,
    "separate real owner remains independently empty");
cache.Dispose();
cache.Dispose();
Check(cache.NewInspectLifetime() == new NewSkill701CacheLifetime(false, 0, 0, 0), "idempotent empty release");
Check(Disposed(() => cache.NewGetOriginal(701, 2, out _)), "disposed supported request cannot load");
Check(Disposed(() => cache.NewGetOriginal(1366, 12, out _)), "disposed unsupported request cannot bypass owner check");
Check(Disposed(() => cache.NewInspectInputs()), "disposed manager observation rejected");
Check(Disposed(() => cache.NewTryReadOriginalType(701, out _, out _)), "disposed metadata lookup rejected");
Check(second.NewInspectLifetime() == emptyLifetime, "disposal does not retire independent owner");
var report = new
{
    status = "PASS", checks, sourceRows, sourceRejectedCalls = sourceAttempts,
    explicitBoundaryRejectedCalls = attempted - sourceAttempts, supportedSlotsNotExecuted = preservedPositive,
    aboveMasterMaximumRejected = overMaximum, missingMasterRejected = positiveMissing, blankLevelRejected = emptyLevel,
    originalManagerInputs = original,
    inputs = new[] { new { path = npcPath, sha256 = npcHash },
        new { path = masterPath, sha256 = Convert.ToHexString(SHA256.HashData(master)).ToLowerInvariant() } },
    scope = "Actual production cache and manager negative-path execution only. No supported 701/L2 load, Lua, NPC installation, scene, network, save, original executable or gameplay. Rejections reflect the existing NEW finite capability, not original-game rejection rules."
};
string json = JsonSerializer.Serialize(report, new JsonSerializerOptions { WriteIndented = true });
File.WriteAllText(output, json + "\n");
Console.WriteLine(json);
