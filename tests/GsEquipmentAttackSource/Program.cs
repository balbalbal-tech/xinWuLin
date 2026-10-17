using System.Security.Cryptography;
using System.Text.Json;
using GsFoundation.EquipmentAttackSource;
using Jianxia2.BusinessHost.Training;
using Source = GsFoundation.EquipmentAttackSource.EquipmentAttackSource;

int checks = 0;
void Check(bool value, string name)
{
    if (!value) throw new InvalidOperationException("FAIL " + name);
    checks++;
}
void Reject(Action action, string name)
{
    try { action(); } catch (ArgumentException) { checks++; return; }
    throw new InvalidOperationException("FAIL rejection " + name);
}
void InvalidCell(string value)
{
    try { Source.ParseSourceCell(value); } catch (FormatException) { checks++; return; }
    throw new InvalidOperationException("FAIL cell " + value);
}
int Pack(int minimum, int maximum) => Source.PackPair(new(minimum, maximum));
EquippedWeapon Item(int minimum = 10, int maximum = 30) => new(true, 7, true, 6, 70, 1, Pack(minimum, maximum), Pack(12, 50));
Check(Source.ParseSourceCell("10;30") == 0x001e000a, "source physical cell");
Check(Source.ParseSourceCell("") == 0, "source empty magic");
Check(Source.DecodePair(Source.ParseSourceCell("10")) == new AttackPair(10, 0), "native singleton is not duplicate endpoints");
Check(Source.DecodePair(unchecked((int)0xffff8000)) == new AttackPair(32768, -1), "unsigned low signed high");
Check(Pack(65535, -32768) == unchecked((int)0x8000ffff), "packed signed high");
foreach (string invalid in new[] { "10;", ";30", " 10;30", "10;30;40", "-1;30", "65536;30", "10;32768", "\"10;30\"", "1e1;30", "00000000" }) InvalidCell(invalid);
Reject(() => Source.PackPair(new(-1, 30)), "negative low");
Reject(() => Source.PackPair(new(0, 32768)), "high overflow");

using (JsonDocument oracle = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "oracle.json"))))
foreach (JsonElement c in oracle.RootElement.GetProperty("cases").EnumerateArray())
{
    AttackPair ReadPair(JsonElement p) => new(p[0].GetInt32(), p[1].GetInt32());
    var template = new WeaponTemplate(c.GetProperty("genre").GetInt32(), c.GetProperty("detail").GetInt32(),
        c.GetProperty("series").GetInt32(), c.GetProperty("durability").GetInt32(),
        Source.PackPair(ReadPair(c.GetProperty("physical"))), Source.PackPair(ReadPair(c.GetProperty("magic"))));
    RebuiltWeapon actual = Source.RebuildOrdinaryWeapon(template, c.GetProperty("seed").GetUInt32(), c.GetProperty("created").GetUInt32());
    JsonElement expected = c.GetProperty("expected"); string name = c.GetProperty("name").GetString()!;
    Check(Source.DecodePair(actual.PhysicalPacked) == ReadPair(expected.GetProperty("physical")), name + " physical");
    Check(Source.DecodePair(actual.MagicPacked) == ReadPair(expected.GetProperty("magic")), name + " magic");
    Check(actual.Series == expected.GetProperty("series").GetInt32(), name + " series");
    Check(actual.MaximumDurability == template.MaximumDurability, name + " durability");
    Check(actual.LocalFinalSeed == expected.GetProperty("finalSeed").GetUInt32() && actual.LcgDraws == expected.GetProperty("draws").GetInt32(), name + " RNG draw order");
    Check(actual == Source.RebuildOrdinaryWeapon(template, c.GetProperty("seed").GetUInt32(), c.GetProperty("created").GetUInt32()), name + " deterministic reconstruction");
}
var iron = new WeaponTemplate(0, 6, 0, 70, Pack(10, 30), 0);
Reject(() => Source.RebuildOrdinaryWeapon(iron with { Genre = 1 }, 0, 0), "nonordinary genre");
Reject(() => Source.RebuildOrdinaryWeapon(iron with { Detail = 15 }, 0, 0), "unknown detail");
Reject(() => Source.RebuildOrdinaryWeapon(iron with { MaximumDurability = -1 }, 0, 0), "durability bound");
Reject(() => Source.RebuildOrdinaryWeapon(iron with { PhysicalPacked = Pack(0, 30000) }, 0, 0), "quality bounded domain");
Check(Source.RebuildOrdinaryWeapon(iron, 0, 0).LcgDraws == 3, "old three LCG draws including discarded durability");
Check(Source.RebuildOrdinaryWeapon(iron, 0, uint.MaxValue).LcgDraws == 5, "new five LCG draws");
Check(Source.RebuildOrdinaryWeapon(iron, 1, Source.QualityTimeBoundary) != Source.RebuildOrdinaryWeapon(iron, 1, Source.QualityTimeBoundary + 1), "creation time controls quality branch");

var modifiers = new WeaponModifiers(0, 50, 2, 1 << 6, 100, 5);
var projected = Source.ProjectWeaponContribution(Item(), modifiers);
Check(projected.Eligible && projected.Selection == ModifierSelection.Primary && projected.Physical == new AttackPair(17, 47), "primary zero wildcard");
Check(projected.Magic == new AttackPair(20, 77), "magic independent component");
Check(Source.ProjectWeaponContribution(Item(), modifiers with { PrimaryType = 1 << 6 }).Physical == new AttackPair(17, 47), "primary exact type");
Check(Source.ProjectWeaponContribution(Item(), modifiers with { PrimaryType = (1 << 6) | 1 }).Physical == new AttackPair(25, 65), "combined bitmask must not count as primary match");
Check(Source.ProjectWeaponContribution(Item(), modifiers with { PrimaryType = 1, SecondaryType = 2 }).Physical == new AttackPair(10, 30), "no type match retains raw component");
Check(Source.ProjectWeaponContribution(Item(), modifiers with { PrimaryPercent = -33, PrimaryFlat = -2 }).Physical == new AttackPair(4, 18), "signed division truncates toward zero");
Check(Source.ProjectWeaponContribution(Item(), modifiers with { PrimaryPercent = int.MaxValue, PrimaryFlat = 0 }).Physical == new AttackPair(9, 29), "native int32 multiply and percent wrap");
foreach (var absent in new[] { Item() with { PlayerResolved = false }, Item() with { EquipSlot2ItemIndex = 0 }, Item() with { ItemResolved = false }, Item() with { CurrentDurability = 0 }, Item() with { Active = 0 } })
    Check(!Source.ProjectWeaponContribution(absent, modifiers).Eligible, "native projection guard");

DualAttackSample Sample(int mode, EquippedWeapon item, int type = 0, ResolvedAttackOverride over = ResolvedAttackOverride.None, AttackPair? actor = null)
{
    int[] values = [27, 19]; int used = 0;
    var result = Source.SampleAttackAndWeapon(actor ?? new(100, 140), new(50, 80), type, mode, over, item, () => values[used++]);
    Check(result.ExternalRandDraws == used, "external draw count");
    return result;
}
Check(Sample(0, Item()) == new DualAttackSample(127, 29, 2), "independent actor weapon samples");
Check(Sample(1, Item()) == new DualAttackSample(100, 17, 1), "minimum mode still random weapon");
Check(Sample(2, Item()) == new DualAttackSample(140, 17, 1), "maximum mode still random weapon");
Check(Sample(3, Item()) == new DualAttackSample(120, 20, 1), "midpoint consumes weapon draw before overwrite");
Check(Sample(0, Item(), over: ResolvedAttackOverride.Maximum) == new DualAttackSample(140, 29, 2), "maximum override after actor draw");
Check(Sample(0, Item(), over: ResolvedAttackOverride.Midpoint) == new DualAttackSample(120, 29, 2), "midpoint override after actor draw");
Check(Sample(2, Item(), over: ResolvedAttackOverride.Midpoint).Attack == 140, "override only mode zero");
Check(Sample(0, Item() with { CurrentDurability = 0, Active = 0 }).Weapon == 29, "raw weapon sampler has no projection eligibility guard");
Check(Sample(0, Item() with { ItemResolved = false }) == new DualAttackSample(127, 0, 1), "unresolved item");
Check(Sample(0, Item() with { PlayerResolved = false }) == new DualAttackSample(127, 0, 1), "unresolved player");
Check(Sample(0, Item(), actor: new(0, 0)) == default, "nonpositive actor sum gates raw weapon too");
Check(Sample(0, Item(20, 20), actor: new(100, 100)) == new DualAttackSample(100, 20, 0), "equal ranges consume no draws");
Check(Sample(0, Item(), 1) == new DualAttackSample(77, 31, 2), "magic actor and item pairs");
Check(Sample(0, Item(), 2) == new DualAttackSample(0, 0, 1), "damage type two actor zero to one raw weapon zero");
Reject(() => Source.SampleAttackAndWeapon(new(30, 20), default, 0, 0, 0, Item(), () => 0), "reversed actor pair");
Reject(() => Source.SampleAttackAndWeapon(new(10, 30), default, 0, 0, 0, Item(), () => -1), "negative external rand");
Reject(() => Source.SampleAttackAndWeapon(new(10, 30), default, 3, 0, 0, Item(), () => 0), "unknown damage type");
var coefficients = new FactorCoefficients(0, 0, 0, 0, 0, 50, 100, 0, 0);
Check(TrainingArithmetic.Factor(new(default, coefficients, 127, 29, 1)) == 141, "native factor keeps Attack and Weapon terms");
Check(TrainingArithmetic.Factor(new(default, coefficients with { F = 0 }, 127, 29, 1)) == 127, "F controls separate raw weapon term");
Check(TrainingArithmetic.Factor(new(default, coefficients with { X = 0 }, 127, 29, 1)) == 14, "X controls actor term");

// Read-only exact source checks when invoked with the integrated repository root.
if (args.Length != 1) throw new ArgumentException("Supply the complete repository root for fixed-source checks.");
string root = Path.GetFullPath(args[0]);
string table = Path.Combine(root, "server-business/Online/CombatTestItems/Resources/original/settings/item/weapon.txt");
Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(table))).ToLowerInvariant() == "6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e", "official source weapon table exact SHA");
string[] rows = System.Text.Encoding.Latin1.GetString(File.ReadAllBytes(table)).Split('\n');
string[] spearRow = rows[153].TrimEnd('\r').Split('\t');
Check(spearRow[1] == "0" && spearRow[2] == "6" && spearRow[3] == "97" && spearRow[6] == "0" && spearRow[7] == "70" && spearRow[9] == "10;30" && spearRow[10] == "", "exact iron source row tuple and attack cells");
string profile = File.ReadAllText(Path.Combine(root, "server-business/Online/BusinessStore.MobilePracticeSkill.cs"));
Check(profile.Contains("Attack=100", StringComparison.Ordinal), "production fixed profile unchanged by source-only module");
string evidenceFile = Path.Combine(root, "docs/gs-foundation/equipment-attack-source/NATIVE_EVIDENCE.json");
using (JsonDocument evidence = JsonDocument.Parse(File.ReadAllText(evidenceFile)))
{
    Check(!evidence.RootElement.GetProperty("nativeExecuted").GetBoolean(), "static evidence is not native execution");
    foreach (JsonElement function in evidence.RootElement.GetProperty("functions").EnumerateArray())
    {
        byte[] bytes = Convert.FromHexString(function.GetProperty("hex").GetString()!);
        Check(bytes.Length == function.GetProperty("bytes").GetInt32() &&
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == function.GetProperty("sha256").GetString(),
            "native evidence range " + function.GetProperty("start").GetString());
    }
    foreach (JsonElement data in evidence.RootElement.GetProperty("rodata").EnumerateArray())
    {
        byte[] bytes = Convert.FromHexString(data.GetProperty("hex").GetString()!);
        Check(bytes.Length == data.GetProperty("bytes").GetInt32() &&
            Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == data.GetProperty("sha256").GetString(),
            "native readonly data " + data.GetProperty("address").GetString());
    }
}
Console.WriteLine($"PASS GsEquipmentAttackSource checks={checks}; source-only managed fixtures; nativeExecuted=false; onlineIntegration=false");
