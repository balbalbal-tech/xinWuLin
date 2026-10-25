using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.ActiveSkills;

if (args.Length != 1) throw new ArgumentException("Usage: SkillLiteralConfiguration <repository-root>");
string root = Path.GetFullPath(args[0]), sourceRoot = Path.Combine(root, "config/runtime-skill-sources");
using var config = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "config/runtime-skill-costs.json")));
using var profile = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "server-business/Online/ActiveSkills/Resources/type1-primary-parameters.v1.json")));
var c = config.RootElement;
if (c.GetProperty("sourceProfile").GetString() != "original-gs" || c.GetProperty("originalGsCommit").GetString() != "5988037fa7f800370581c30c23d3b12a37655a9c") throw new InvalidDataException("original_source_profile_required");
byte[] ReadPin(JsonElement pin)
{
    string local = pin.GetProperty("localPath").GetString()!;
    string path = Path.GetFullPath(Path.Combine(sourceRoot, local));
    if (!path.StartsWith(sourceRoot + Path.DirectorySeparatorChar, StringComparison.Ordinal) || local.Split('/').Any(x => x is "." or "..")) throw new InvalidDataException("source_path");
    byte[] bytes = File.ReadAllBytes(path);
    string blob = Convert.ToHexString(SHA1.HashData(Encoding.ASCII.GetBytes("blob " + bytes.Length.ToString(CultureInfo.InvariantCulture) + "\0").Concat(bytes).ToArray())).ToLowerInvariant();
    if (bytes.Length != pin.GetProperty("bytes").GetInt32() || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != pin.GetProperty("sha256").GetString() || blob != pin.GetProperty("gitBlob").GetString()) throw new InvalidDataException("source_pin");
    return bytes;
}
byte[] helper = ReadPin(c.GetProperty("helper")), table = ReadPin(c.GetProperty("table")), effective = ReadPin(c.GetProperty("effectiveGasTable"));
if (!table.SequenceEqual(effective)) throw new InvalidDataException("original_table_identity");
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var lines = Encoding.GetEncoding("gb18030").GetString(table).Split('\n').Select(x => x.TrimEnd('\r').Split('\t')).ToArray();
var headers = lines[0];
int Column(string name) => Array.IndexOf(headers, name);
int scripts = 0, numericRecords = 0, mp = 0, gas = 0, primary = 0;
var outputs = new Dictionary<int, IReadOnlyList<(string Category, int Index, string Value)>>();
foreach (var row in c.GetProperty("rows").EnumerateArray())
{
    int id = row.GetProperty("sourceSkillId").GetInt32(), level = row.GetProperty("level").GetInt32();
    var fields = lines[row.GetProperty("tableLine").GetInt32() - 1];
    if (fields[0] != id.ToString(CultureInfo.InvariantCulture) || fields[Column("LvlSetScript")] != "\\" + row.GetProperty("source").GetProperty("upstreamPath").GetString()!.Replace('/', '\\')) throw new InvalidDataException("source_row_mapping");
    int maximum = int.Parse(fields[Column("MaxLevel")], CultureInfo.InvariantCulture);
    byte[] script = ReadPin(row.GetProperty("source"));
    var records = SourceSkillLiteralReader.ReadLevelInt32V2(helper, script, level, maximum); outputs.Add(id, records); scripts++; numericRecords += records.Count;
    var cost = row.GetProperty("cost");
    if (cost.GetProperty("sourceKind").GetString() == "lua-level-cost")
    {
        if (SourceSkillLiteralReader.QueryMana(helper, script, level, maximum) != cost.GetProperty("amount").GetInt32()) throw new InvalidDataException("source_mp_equivalence"); mp++;
    }
    else
    {
        var slots = Enumerable.Range(1, 4).Where(i => fields[Column("DefaultAttrib" + i)] == "cost_gas_point").ToArray();
        if (slots.Length != 1 || int.Parse(fields[Column("DefaultValue" + slots[0])], CultureInfo.InvariantCulture) != cost.GetProperty("amount").GetInt32()) throw new InvalidDataException("source_gas_equivalence"); gas++;
    }
}
foreach (var row in profile.RootElement.GetProperty("entries").EnumerateArray())
{
    var actual = outputs[row.GetProperty("sourceSkillId").GetInt32()].Where(r => r.Category == "SKILL_MAGIC_DAMAGE_ATTRIB").ToArray();
    var expected = row.GetProperty("damageRecords").EnumerateArray().ToArray();
    if (actual.Length != expected.Length || actual.Where((v, i) => v.Index != expected[i].GetProperty("index").GetInt32() || v.Value != expected[i].GetProperty("value").GetString()).Any()) throw new InvalidDataException("source_primary_parameter_equivalence"); primary++;
}
if (scripts != 26 || mp != 18 || gas != 8 || primary != 6) throw new InvalidDataException("source_coverage");
string Fixture(string points) => "Include(\"\\\\script\\\\skill\\\\skillfunctions.lua\") SKILL={SKILL_LEVEL_BASE_ATTRIB={{\"skill_param1\"," + points + "}},SKILL_LEVEL_COST_ATTRIB={},SKILL_LEVEL_MISSLE_ATTRIB={},SKILL_MAGIC_DAMAGE_ATTRIB={{magic=\"damage_life\"}},SKILL_MAGIC_STATE_ATTRIB={},SKILL_MAGIC_IMME_ATTRIB={}}";
int checks = 0, rejections = 0;
void Value(string points, int level, int expected)
{
    var values = SourceSkillLiteralReader.ReadLevelInt32V2(helper, Encoding.ASCII.GetBytes(Fixture(points)), level, 10);
    if (values[0].Value != "skill_param1," + expected || values[1].Value != "damage_life,0,0,0,0,0,0,0,0,0,0,0,0,0,100,100") throw new InvalidDataException("source_curve_or_default_equivalence"); checks++;
}
Value("{{2,2},{4,5}}", 2, 2); Value("{{2,2},{4,5}}", 3, 3); Value("{{2,2},{4,5}}", 4, 5);
Value("{{2,2},{4,5}}", 1, 0); Value("{{2,2},{4,5}}", 5, 6);
Value("{{1,-1},{3,-2}}", 2, -2); Value("{{1,7},{1,7}}", 1, 7);
Value("{{1,7},{1,7}}", 5, 7); Value("{{1,0},{3,4,Line},{5,0}}", 4, 2);
void Reject(string text, string reason, byte[]? helperOverride = null, int level = 1)
{
    try { SourceSkillLiteralReader.ReadLevelInt32V2(helperOverride ?? helper, Encoding.ASCII.GetBytes(text), level, 10); }
    catch (Exception e) when ((e is NotSupportedException or InvalidDataException or ArgumentOutOfRangeException) && e.Message.Contains(reason, StringComparison.Ordinal)) { rejections++; return; }
    throw new InvalidDataException("expected_literal_rejection:" + reason);
}
string normal = Fixture("{{1,1},{2,2}}");
Reject(normal + " os.execute('not executed')", "trailing_code");
Reject(normal.Replace("skillfunctions.lua", "other.lua"), "include");
Reject(normal.Replace("SKILL={", "SKILL={UNKNOWN={i=1},"), "category_set");
Reject(normal.Replace("SKILL={", "SKILL={SKILL_LEVEL_BASE_ATTRIB={},"), "duplicate_key");
Reject(Fixture("{{1,1},{2,2,Conic}}"), "nonliteral_value");
Reject(Fixture("{{1,1},{1,2}}"), "curve_point_or_function");
Reject(Fixture("{{2,1},{1,2}}"), "curve_point_or_function");
Reject(Fixture("{{1,1}}"), "curve_point_count");
Value("{{1,1},{2,1000001}}", 2, 1000001);
Reject(Fixture("{{1,1},{2,2147483648}}"), "integer_domain");
Reject(Fixture("{{1,1},{2,1.5}}"), "table_separator");
Reject(normal.Replace("magic=\"damage_life\"", "magic=\"damage_life\",unknown_factor={{1,1},{2,2}}"), "magic_record_shape");
Reject(normal.Replace("SKILL={", "SKILL=GetInjectedTable() "), "expected_{");
Reject("--[[unapproved block]]\n" + normal, "long_comment");
Reject(normal, "helper_identity", new byte[helper.Length]);
Reject(normal, "level_domain", level: 0);
Console.WriteLine(JsonSerializer.Serialize(new { status = "SOURCE_LITERAL_CONFIGURATION_INTEGRITY_PASS", scripts, numericRecords, mpRecords = mp, unchangedTableCostRecords = gas, unchangedPrimaryProfiles = primary, curveAndDefaultFixtures = checks, rejectedUnsupportedInputs = rejections, luaExecuted = false, gameplayExecuted = false, runtimeAdmissionChanged = false }));
