using System.Globalization;
using System.Text;
using Jianxia2.Client.Business;

var lines = Encoding.ASCII.GetString(File.ReadAllBytes(Path.Combine(AppContext.BaseDirectory, "skills.txt")))
    .Split('\n', StringSplitOptions.RemoveEmptyEntries);
var header = lines[0].TrimEnd('\r').Split('\t');
var column = header.Select((name, index) => (name, index)).Where(x => x.name.Length > 0)
    .ToDictionary(x => x.name, x => x.index);
int assertions = 0;

foreach (int id in new[] { 35, 36, 38, 39, 41, 46 })
{
    var row = lines.Skip(1).Select(line => line.TrimEnd('\r').Split('\t'))
        .Single(fields => fields[0] == id.ToString(CultureInfo.InvariantCulture));
    var sourceAttributes = new Dictionary<string, string>(StringComparer.Ordinal);
    for (int slot = 1; slot <= 4; slot++)
    {
        string key = row[column[$"DefaultAttrib{slot}"]];
        string value = row[column[$"DefaultValue{slot}"]];
        if (key.Length > 0) sourceAttributes.Add(key, value);
    }

    var facts = MobileCombatGsSkillReference.For(id) ?? throw new InvalidOperationException($"facts missing for {id}");
    Check(facts.SkillId == id, $"skill ID {id}");
    Check(facts.MaxLevel.ToString(CultureInfo.InvariantCulture) == row[column["MaxLevel"]], $"level cap {id}");
    Check(facts.GasCost == sourceAttributes.GetValueOrDefault("cost_gas_point"), $"gas field {id}");
    Check(facts.CastEffectTime == sourceAttributes.GetValueOrDefault("skill_cast_effect_time"), $"effect-time field {id}");
    Check(facts.InterruptRate == sourceAttributes.GetValueOrDefault("skill_interrupt_rate"), $"interrupt field {id}");
}

Check(MobileCombatGsSkillReference.For(999) is null, "unknown skill remains unavailable");
Check(MobileCombatGsSkillReference.Format(46).Contains("缺失字段不按0处理"), "missing row fields are not treated as zero");
Check(MobileCombatGsSkillReference.Format(46).Contains("不据此推断施放时长、冷却或伤害"), "raw fields do not imply runtime behavior");
Console.WriteLine($"GS mobile combat skill reference: {assertions} assertions passed");

void Check(bool condition, string label)
{
    assertions++;
    if (!condition) throw new InvalidOperationException("assertion failed: " + label);
}
