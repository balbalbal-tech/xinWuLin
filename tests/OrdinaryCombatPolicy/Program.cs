using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost.ActiveSkills;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.BusinessHost.OrdinaryCombat;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.BusinessHost.Training;

if (args.Length != 2) throw new ArgumentException("usage: OrdinaryCombatPolicy ROOT FRESH_REPORT.json");
string root = Path.GetFullPath(args[0]), report = Path.GetFullPath(args[1]);
if (File.Exists(report)) throw new InvalidOperationException("fresh report required");
int assertions = 0;
void Check(bool condition, string label)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("FAIL " + label);
}

// Bind the finite lesson to retained, hash-verified source evidence; never load
// original scripts or execute native GS to compute player attributes.
string evidence = Path.Combine(root, "docs/active-skill/gs35-source");
using (var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(evidence, "source-manifest.json"))))
{
    foreach (var row in manifest.RootElement.EnumerateArray())
    {
        var bytes = File.ReadAllBytes(Path.Combine(evidence, "original", row.GetProperty("path").GetString()!));
        Check(Convert.ToHexString(SHA256.HashData(bytes)).Equals(row.GetProperty("sha256").GetString(), StringComparison.OrdinalIgnoreCase), "original source hash");
    }
}
byte[] vectors = File.ReadAllBytes(Path.Combine(root, "tests/ActiveSkillHost/SourceEvidence/skill35-level-vectors.json"));
Check(Convert.ToHexString(SHA256.HashData(vectors)).Equals("7a937cc022599c5775c4b9c6fcf07fcc91ec8d6281ccf2f6e59c3ab44fb4c259", StringComparison.OrdinalIgnoreCase), "pinned source vectors");
using (var document = JsonDocument.Parse(vectors))
{
    foreach (int stage in new[] { 35, 177 })
    {
        var row = document.RootElement.EnumerateArray().Single(x => x.GetProperty("skill_id").GetInt32() == stage && x.GetProperty("level").GetInt32() == 1);
        var source = LuohanSource.Row(stage, OrdinaryCombatTrainingPolicy.SkillLevel);
        Check(source.DamageVector == row.GetProperty("damage")[0].GetProperty("serialized_source_result").GetString(), "runtime source damage vector");
        Check(source.StateVector == row.GetProperty("state")[0].GetProperty("serialized_source_result").GetString(), "runtime source state vector");
        var factors = row.GetProperty("damage")[0].GetProperty("factors");
        foreach (string name in new[] { "a", "b", "c", "d", "e", "f", "y" })
            Check(factors.GetProperty("damage_factor_" + name).GetInt32() == 0, "L1 does not require unknown birth/weapon contribution " + name);
        Check(source.DamageX == 95 && source.DamageProbabilityB == 20 && source.DamageProbabilityX == 100, "source attack and probability factors");
    }
}
byte[] contractBytes = File.ReadAllBytes(Path.Combine(evidence, "skill35-contract.json"));
Check(Convert.ToHexString(SHA256.HashData(contractBytes)).Equals("d083fed3d310b575bfcc8d74fe69e1e06dbcfa8fb893ce122eaf183996d68c71", StringComparison.OrdinalIgnoreCase), "pinned GS35 contract");
using (var contract = JsonDocument.Parse(contractBytes))
{
    var c = contract.RootElement;
    Check(c.GetProperty("authority").GetProperty("commit").GetString() == OrdinaryCombatTrainingPolicy.GsSourceCommit, "source namespace commit");
    var learning = c.GetProperty("learning");
    Check(learning.GetProperty("main_admission").GetProperty("GetPlayerFaction").GetInt32() == 1 && learning.GetProperty("main_admission").GetProperty("GetPlayerRoute").GetInt32() == 4, "original school remains separate");
    Check(learning.GetProperty("prerequisite").GetProperty("skill_id").GetInt32() == 34 && learning.GetProperty("prerequisite").GetProperty("minimum_level").GetInt32() == 1, "original34 prerequisite preserved");
    var first = learning.GetProperty("levels")[0];
    Check(first.GetProperty("player_level_threshold").GetInt32() == 12 && first.GetProperty("exp_cost_from_formula").GetInt32() == 1500 && first.GetProperty("cash_debit_floor").GetInt32() == 750, "original teacher threshold and prices distinct from local lesson");
}

var profile = OrdinaryCombatTrainingPolicy.Profile;
Check(OrdinaryCombatTrainingPolicy.Id == "new-ordinary-gs35-training-v1" && OrdinaryCombatTrainingPolicy.Version == 1, "versioned local rule");
Check(OrdinaryCombatTrainingPolicy.Namespace == "new-local-training/gs35-v1", "local ownership distinct from source combat namespace");
Check(OrdinaryCombatTrainingPolicy.SkillId == 35 && OrdinaryCombatTrainingPolicy.SkillLevel == 1 && OrdinaryCombatTrainingPolicy.PrerequisiteTaskId == 273 && OrdinaryCombatTrainingPolicy.MinimumPlayerLevel == 1, "finite lesson identifiers");
Check(OrdinaryCombatTrainingPolicy.InitialGas == 10 && OrdinaryCombatTrainingPolicy.MaxGas == 10 && OrdinaryCombatTrainingPolicy.TargetMaxHp == 120, "bounded lesson resources");
Check(OrdinaryCombatTrainingPolicy.IsProfileValid(profile) && OrdinaryCombatTrainingPolicy.IsProfileValid(profile with { Clock = profile.Clock with { } }), "exact structural profile accepted");
Check(!OrdinaryCombatTrainingPolicy.IsProfileValid(null) && !OrdinaryCombatTrainingPolicy.IsProfileValid(new()), "absent and QA defaults rejected");
string original = JsonSerializer.Serialize(profile);
foreach (var property in typeof(LuohanQaProfile).GetProperties())
{
    var json = JsonNode.Parse(original)!.AsObject();
    if (property.PropertyType == typeof(int)) json[property.Name] = (int)property.GetValue(profile)! + 1;
    else if (property.PropertyType == typeof(bool)) json[property.Name] = !(bool)property.GetValue(profile)!;
    else if (property.PropertyType == typeof(string)) json[property.Name] = (string)property.GetValue(profile)! + "-changed";
    else if (property.PropertyType == typeof(LuohanNewClock)) json[property.Name] = null;
    else throw new InvalidOperationException("uncovered profile field " + property.Name);
    Check(!OrdinaryCombatTrainingPolicy.IsProfileValid(JsonSerializer.Deserialize<LuohanQaProfile>(json)), "profile tamper rejected " + property.Name);
}
foreach (var property in typeof(LuohanNewClock).GetProperties())
{
    var json = JsonNode.Parse(original)!.AsObject();
    var clock = json["Clock"]!.AsObject();
    if (property.PropertyType == typeof(int)) clock[property.Name] = (int)property.GetValue(profile.Clock)! + 1;
    else if (property.PropertyType == typeof(bool)) clock[property.Name] = !(bool)property.GetValue(profile.Clock)!;
    else if (property.PropertyType == typeof(string)) clock[property.Name] = (string)property.GetValue(profile.Clock)! + "-changed";
    else throw new InvalidOperationException("uncovered clock field " + property.Name);
    Check(!OrdinaryCombatTrainingPolicy.IsProfileValid(JsonSerializer.Deserialize<LuohanQaProfile>(json)), "clock tamper rejected " + property.Name);
}
Check(JsonSerializer.Serialize(profile) == original, "profile gates do not mutate immutable owner inputs");
Check(!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(null), "missing resources remain unknown");
for (int gas = -1; gas <= 11; gas++)
{
    var resources = new StoredActiveResources { Policy = OrdinaryCombatTrainingPolicy.Id, Gas = gas, MaxGas = 10, GasReductionSlot10e = 0 };
    string before = JsonSerializer.Serialize(resources);
    Check(OrdinaryCombatTrainingPolicy.IsResourceShapeValid(resources) == (gas >= 0 && gas <= 10), "canonical gas shape " + gas);
    Check(JsonSerializer.Serialize(resources) == before, "resource gate never clamps or refills " + gas);
}
foreach (var resources in new[] {
    new StoredActiveResources { Policy = LuohanWholePolicy.Id, Gas = 10, MaxGas = 10 },
    new StoredActiveResources { Policy = OrdinaryCombatTrainingPolicy.Id, Gas = 10, MaxGas = 20 },
    new StoredActiveResources { Policy = OrdinaryCombatTrainingPolicy.Id, Gas = 10, MaxGas = 10, GasReductionSlot10e = 1 }
}) Check(!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(resources), "QA/foreign resource shape rejected");
foreach (int value in new[] { int.MinValue, -1, 11, int.MaxValue })
    Check(!OrdinaryCombatTrainingPolicy.IsResourceShapeValid(new() { Policy = OrdinaryCombatTrainingPolicy.Id, Gas = value, MaxGas = 10 }), "extreme resource rejected without overflow");

StoredAdventureInventory Bracer() => new()
{
    Equipment = new() { [2] = 1 }, BagSlots = [0], Items = new()
    {
        [1] = new() { InstanceId = 1, Generation = 1, Genre = StarterStoryCatalog.RewardGenre,
            Detail = StarterStoryCatalog.RewardDetail, Particular = StarterStoryCatalog.RewardParticular,
            Name = StarterStoryCatalog.RewardName, Quantity = 1, Weight = StarterStoryCatalog.RewardWeight,
            RequiredLevel = StarterStoryCatalog.RewardRequiredLevel, EquipmentSlot = StarterStoryCatalog.RewardEquipmentSlot,
            SourceCatalogSha256 = StarterStoryCatalog.SourceSha256 }
    }
};
Check(!OrdinaryCombatTrainingPolicy.IsEquipmentSupported(null), "absent inventory not inferred empty");
Check(OrdinaryCombatTrainingPolicy.IsEquipmentSupported(new()) && OrdinaryCombatTrainingPolicy.IsEquipmentSupported(Bracer()), "empty and source262-bracer equipment admitted");
var actualBracer = Bracer();
string beforeBracer = JsonSerializer.Serialize(actualBracer);
Check(OrdinaryCombatTrainingPolicy.IsEquipmentSupported(actualBracer) && JsonSerializer.Serialize(actualBracer) == beforeBracer, "bracer admission neither removes item nor consumes bonuses");
foreach (Action<StoredAdventureInventory> mutate in new Action<StoredAdventureInventory>[] {
    i => i.Items.Clear(), i => i.Equipment[2] = long.MaxValue, i => i.Equipment[2] = -1,
    i => { i.Equipment.Clear(); i.Equipment[1] = 1; }, i => i.Equipment[0] = 2,
    i => i.BagSlots[0] = 1, i => i.StorageSlots = [1],
    i => i.Items[1].InstanceId = 2, i => i.Items[1].Generation = 0,
    i => i.Items[1].Genre = 1, i => i.Items[1].Detail = 1, i => i.Items[1].Particular = 10016,
    i => i.Items[1].Name = "unverified", i => i.Items[1].Quantity = 2, i => i.Items[1].Weight = 0,
    i => i.Items[1].RequiredLevel = 0, i => i.Items[1].EquipmentSlot = 1,
    i => i.Items[1].SourceCatalogSha256 = "unverified"
})
{
    var inventory = Bracer(); mutate(inventory); string before = JsonSerializer.Serialize(inventory);
    Check(!OrdinaryCombatTrainingPolicy.IsEquipmentSupported(inventory), "malformed/unsupported equipped item rejected");
    Check(JsonSerializer.Serialize(inventory) == before, "equipment gate never repairs invalid inventory");
}

// Design checks on the actual provider consumed by the production whole-cast
// engine, not a replacement implementation of the inherited math.
Check(TrainingArithmetic.HitRate(new(profile.Hit, profile.Dodge, 0, 0, 10, 10, 5, 95)) == 95, "lesson finite hit rate");
Check(ActiveSkillArithmetic.GasCost(1, profile.GasReduction, profile.GasPercent, 10) == 1, "one gas debit per accepted root");
Check(ActiveSkillArithmetic.GasCost(1, profile.GasReduction, profile.GasPercent, 0) == 1, "depleted gas does not create a free cast");
Check(LuohanSource.Resolve(LuohanSource.Row(35, 1), profile, 120, 12) is { Outcome: "miss", Damage: null, HitDraw: 97 }, "source miss has no damage or death result");
Check(ActiveSkillArithmetic.ResolveFactor(profile.Attack, 120, 1, LuohanSource.Row(35, 1).DamageX,
    profile.FixedDefense, profile.PercentDefense, profile.Penetration).Damage == 49, "lesson source-input damage49");
Check(ActiveSkillArithmetic.ResolveFactor(profile.Attack, 22, 1, LuohanSource.Row(35, 1).DamageX,
    profile.FixedDefense, profile.PercentDefense, profile.Penetration) is { Damage: 22, HpAfter: 0 }, "final strike capped to remaining22HP");
foreach (int invalidHp in new[] { int.MinValue, -1, 0 })
{
    bool rejected = false;
    try { _ = LuohanSource.Resolve(LuohanSource.Row(35, 1), profile, invalidHp, 1); }
    catch (ArgumentOutOfRangeException) { rejected = true; }
    Check(rejected, "invalid target HP rejected before settlement");
}
var rounds = new List<int>();
for (uint initial = 1; initial <= 32; initial++)
{
    int hp = 120, gas = 10, casts = 0; uint seed = initial, bytes = 0x010d07;
    while (hp > 0 && gas > 0)
    {
        casts++; gas -= ActiveSkillArithmetic.GasCost(1, profile.GasReduction, profile.GasPercent, gas);
        foreach (int requestedStage in new[] { 35, 177 })
        {
            if (hp == 0) break;
            int stage = requestedStage;
            if (stage == 177)
            {
                var selected = LuohanSubSelection.Resolve(LuohanSource.Row(177, 1), profile, bytes);
                bytes = selected.SeedAfter; stage = selected.SelectedSkill;
                Check(stage == 177, "L1 zero local submodifiers never pretend178 ownership");
            }
            var result = LuohanSource.Resolve(LuohanSource.Row(stage, 1), profile, hp, seed);
            seed = result.SeedAfter;
            if (result.Damage is { } damage) hp = damage.HpAfter;
        }
    }
    Check(hp == 0 && gas == 10 - casts && casts >= 2 && casts <= 10, "bounded local lesson finishes within its initial gas sample " + initial);
    rounds.Add(casts);
}
Directory.CreateDirectory(Path.GetDirectoryName(report)!);
File.WriteAllText(report, JsonSerializer.Serialize(new {
    passed = true, assertions, policy = OrdinaryCombatTrainingPolicy.Id,
    scenarios = new[] { "source-byte-identities-and-L1-zero-attribute-dependencies", "original-teacher-distinction", "all-profile-and-clock-field-tamper-rejection", "canonical-resource-shape-no-refill", "source262-bracer-equipment-gate", "32-seed-finite-lesson-design" },
    sampledCastRange = new[] { rounds.Min(), rounds.Max() }, hostOrGodotStarted = false,
    originalGsExecuted = false, originalNativeEquivalenceClaimed = false,
    scope = "production policy/provider tests; host learn/replay/cold-load/end-to-end acceptance remains a separate suite"
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, report }));
