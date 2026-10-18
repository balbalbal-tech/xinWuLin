using Jianxia2.BusinessHost.ActiveSkills;
using System.Security.Cryptography;

int checks = 0;
void Check(bool valid, string name) { if (!valid) throw new Exception(name); Console.WriteLine($"OK {++checks}: {name}"); }
void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
string source = Path.Combine(AppContext.BaseDirectory, "Source");
byte[] functions = File.ReadAllBytes(Path.Combine(source, "skillfunctions.lua"));
byte[] rootBytes = File.ReadAllBytes(Path.Combine(source, "2360.lua"));
byte[] childBytes = File.ReadAllBytes(Path.Combine(source, "2364.lua"));
string initial = Convert.ToHexString(SHA256.HashData(rootBytes));
TumoSourceConfiguration Read(int id, byte[] raw) => TumoSourceConfig.ReadWubu(id, 1, functions, raw);
bool Has(TumoSourceConfiguration config, string value) => config.Records.Any(r => r.Value == value);
var root = Read(2360, rootBytes);
Check(root.SkillId == 2360 && root.Level == 1 && root.ManaPointCost == 1 && root.Records.Count == 5 &&
    Has(root, "skill_sub_skill1_probability,30") && Has(root, "skill_sub_skill1_factor,20") &&
    Has(root, "damage_life_monster,320,320,320,320,320,0,0,0,0,0,0,20,0,100,100"), "GS2360 exact original configuration and MP1");
var child = Read(2364, childBytes);
Check(child.SkillId == 2364 && child.ManaPointCost is null && child.Records.Count == 2 &&
    Has(child, "damage_life_monster,400,400,400,400,400,0,0,0,0,0,0,0,0,100,100"), "GS2364 raw data; absent cost is not zero");
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWubu(2359, 1, functions, rootBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWubu(2360, 2, functions, rootBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(2360, 1, functions, rootBytes));
Check(true, "separate two-ID L1 entry; old Tumo domain unchanged");
byte[] changed = rootBytes.ToArray(); changed[^1] ^= 1;
Reject<InvalidDataException>(() => Read(2360, changed));
Reject<InvalidDataException>(() => Read(2360, childBytes));
Check(true, "changed and mismatched server-rule bytes rejected");
byte[] changedFunctions = functions.ToArray(); changedFunctions[^1] ^= 1;
Reject<InvalidDataException>(() => TumoSourceConfig.ReadWubu(2360, 1, changedFunctions, rootBytes));
Check(true, "original helper still pinned");
var tumo = TumoSourceConfig.Read(2359, 1, functions, File.ReadAllBytes(Path.Combine(source, "2359.lua")));
var tumoChild = TumoSourceConfig.Read(2363, 1, functions, File.ReadAllBytes(Path.Combine(source, "2363.lua")));
var tumoState = TumoSourceConfig.Read(2362, 1, functions, File.ReadAllBytes(Path.Combine(source, "2362.lua")));
Check(tumo.ManaPointCost == 1 && tumo.Records.Count == 5 &&
    Has(tumo, "damage_life_monster,400,400,400,400,400,0,0,0,0,0,0,20,0,100,100") &&
    tumoChild.ManaPointCost is null && Has(tumoChild, "damage_life_monster,500,500,500,500,500,0,0,0,0,0,0,0,0,100,100") &&
    tumoState.ManaPointCost is null && Has(tumoState, "skill_effect_persist_time,8"), "shared reader retains all three original Tumo outputs");
var again = Read(2360, rootBytes);
Check(again.Records.SequenceEqual(root.Records) && !again.Records.Any(r => r.Category == "SKILL_MAGIC_STATE_ATTRIB"), "private VM does not retain prior state script");
Check(Convert.ToHexString(SHA256.HashData(rootBytes)) == initial && root.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord>, "input bytes and read-only output retained; no gameplay entry");
Console.WriteLine($"PASS {checks}; configuration only, no cast, damage, child execution, cooldown conversion or hit effect");
