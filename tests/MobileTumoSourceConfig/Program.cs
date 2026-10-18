using Jianxia2.BusinessHost.ActiveSkills;
using System.Security.Cryptography;

int checks = 0;
void Check(bool valid, string name) { if (!valid) throw new Exception(name); Console.WriteLine($"OK {++checks}: {name}"); }
void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
string source = Path.Combine(AppContext.BaseDirectory, "Source");
byte[] functions = File.ReadAllBytes(Path.Combine(source, "skillfunctions.lua"));
byte[] rootBytes = File.ReadAllBytes(Path.Combine(source, "2359.lua"));
byte[] childBytes = File.ReadAllBytes(Path.Combine(source, "2363.lua"));
byte[] stateBytes = File.ReadAllBytes(Path.Combine(source, "2362.lua"));
string initial = Convert.ToHexString(SHA256.HashData(rootBytes));
TumoSourceConfiguration Read(int id, byte[] raw) => TumoSourceConfig.Read(id, 1, functions, raw);
bool Has(TumoSourceConfiguration config, string value) => config.Records.Any(r => r.Value == value);
var root = Read(2359, rootBytes);
Check(root.SkillId == 2359 && root.Level == 1 && root.ManaPointCost == 1 && root.Records.Count == 5 &&
    Has(root, "skill_sub_skill1_probability,30") && Has(root, "skill_sub_skill1_factor,20") &&
    Has(root, "damage_life_monster,400,400,400,400,400,0,0,0,0,0,0,20,0,100,100"), "GS2359 exact original read and MP1");
var child = Read(2363, childBytes);
Check(child.ManaPointCost is null && child.Records.Count == 2 &&
    Has(child, "damage_life_monster,500,500,500,500,500,0,0,0,0,0,0,0,0,100,100"), "GS2363 record only; absent cost is not zero");
var state = Read(2362, stateBytes);
Check(state.ManaPointCost is null && state.Records.Count == 3 && Has(state, "skill_effect_persist_time,8") &&
    Has(state, "skill_state_template_id,6") &&
    Has(state, "state_attack_add_spec,0,0,0,0,0,0,0,0,0,0,0,0,0,100,100"), "GS2362 state remains raw configuration");
Reject<NotSupportedException>(() => TumoSourceConfig.Read(24, 1, functions, rootBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(2359, 2, functions, rootBytes));
Check(true, "only exact three IDs and L1 admitted");
byte[] changed = rootBytes.ToArray(); changed[^1] ^= 1;
Reject<InvalidDataException>(() => Read(2359, changed));
Reject<InvalidDataException>(() => Read(2359, childBytes));
Check(true, "server-rule identity rejects changed and wrong script");
byte[] changedFunctions = functions.ToArray(); changedFunctions[^1] ^= 1;
Reject<InvalidDataException>(() => TumoSourceConfig.Read(2359, 1, changedFunctions, rootBytes));
Check(true, "original helper identity retained");
var again = Read(2359, rootBytes);
Check(again.ManaPointCost == 1 && again.Records.SequenceEqual(root.Records) && !again.Records.Any(r => r.Category == "SKILL_MAGIC_STATE_ATTRIB"), "private VM isolates prior state script");
Check(Convert.ToHexString(SHA256.HashData(rootBytes)) == initial && root.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord>, "input bytes and returned read-only records retained");
Console.WriteLine($"PASS {checks}; configuration only, no cast/damage/state execution");
