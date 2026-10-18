using Jianxia2.BusinessHost.ActiveSkills;
using System.Security.Cryptography;

int checks = 0;
void Check(bool valid, string name) { if (!valid) throw new Exception(name); Console.WriteLine($"OK {++checks}: {name}"); }
void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
string source = Path.Combine(AppContext.BaseDirectory, "Source");
byte[] functions = File.ReadAllBytes(Path.Combine(source, "skillfunctions.lua"));
byte[] bytes = File.ReadAllBytes(Path.Combine(source, "27.lua"));
string initial = Convert.ToHexString(SHA256.HashData(bytes));
TumoSourceConfiguration Read() => TumoSourceConfig.ReadRanmu(27, 1, functions, bytes);
var config = Read();
Check(config.SkillId == 27 && config.Level == 1 && config.ManaPointCost == 5 && config.Records.Count == 5 &&
    config.Records[3].Value == RanmuRootFactor.DamageVector && config.Records[4].Value == RanmuRootFactor.EnmityVector,
    "original GS27 L1 MP5 and both magic records read without dispatch");
var factor = RanmuRootFactor.Parse(config);
KnownBladeFactorInt K(int value) => KnownBladeFactorInt.FromKnown(value);
var a = factor.Evaluate(new(K(25), K(19), K(0)));
var b = factor.Evaluate(new(K(51), K(41), K(0)));
Check(a.RawFactor == 50 && b.RawFactor == 102 && a.FactorProbability == 100 && b.FactorProbability == 100 &&
    a.SourceSkillId == 27 && a.DisplaySkillId == 11037, "X200 consumes caller-known attack with source truncation; not fixed200");
Reject<NotSupportedException>(() => factor.Evaluate(new(default, K(19), K(0))));
Reject<NotSupportedException>(() => factor.Evaluate(new(K(25), default, K(0))));
Reject<NotSupportedException>(() => factor.Evaluate(new(K(25), K(19), default)));
Reject<NotSupportedException>(() => factor.Evaluate(new(K(1000001), K(19), K(0))));
Check(factor.Evaluate(new(K(0), K(0), K(-6))).FactorProbability == 0 && factor.Evaluate(new(K(25), K(19), K(1))).FactorProbability == 120,
    "unknown inputs reject and original probability lower clamp has no upper100 clamp");
Reject<NotSupportedException>(() => RanmuRootFactor.Parse(config with { ManaPointCost = 1 }));
var changedRows = config.Records.ToArray(); changedRows[3] = changedRows[3] with { Value = RanmuRootFactor.DamageVector.Replace(",200,", ",201,") };
Reject<NotSupportedException>(() => RanmuRootFactor.Parse(config with { Records = changedRows }));
Reject<InvalidDataException>(() => RanmuRootFactor.Parse(config with { Records = config.Records.Take(4).ToArray() }));
Check(true, "exact source vector/cost/second data record required");
byte[] changed = bytes.ToArray(); changed[^1] ^= 1;
Reject<InvalidDataException>(() => TumoSourceConfig.ReadRanmu(27, 1, functions, changed));
byte[] changedFunctions = functions.ToArray(); changedFunctions[^1] ^= 1;
Reject<InvalidDataException>(() => TumoSourceConfig.ReadRanmu(27, 1, changedFunctions, bytes));
Check(true, "server-rule source identities retain exact script and helper bytes");
Reject<NotSupportedException>(() => TumoSourceConfig.ReadRanmu(24, 1, functions, bytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadRanmu(27, 2, functions, bytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(27, 1, functions, bytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWubu(27, 1, functions, bytes));
Check(true, "new entry admits only27 L1 and preserves prior reader domains");
Reject<NotSupportedException>(() => TumoSourceConfig.ReadZhanmo(27, 1, functions, bytes));
var zhanmo = TumoSourceConfig.ReadZhanmo(24, 1, functions, File.ReadAllBytes(Path.Combine(source, "24.lua")));
var oldFactor = ZhanmoRootFactor.Parse(zhanmo).Evaluate(new(K(51), K(41), K(0)));
Check(zhanmo.ManaPointCost == 2 && oldFactor.SourceSkillId == 24 && oldFactor.DisplaySkillId == 11036 &&
    oldFactor.RawFactor == 91 && oldFactor.FactorProbability == 100, "prior exact24 reader and X180 factor remain unchanged");
Check(Read().Records.SequenceEqual(config.Records) && config.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    Convert.ToHexString(SHA256.HashData(bytes)) == initial, "private source VM and input/read-only output remain isolated");
// Additional bounded source25 checks. The preceding original eight checks
// and their actual27/24 source files remain unchanged in this same tiny project.
byte[] fengmoBytes = File.ReadAllBytes(Path.Combine(source, "25.lua"));
string fengmoInitial = Convert.ToHexString(SHA256.HashData(fengmoBytes));
TumoSourceConfiguration ReadFengmo() => TumoSourceConfig.ReadFengmo(25, 1, functions, fengmoBytes);
var fengmoConfig = ReadFengmo();
var fengmo = FengmoRootFactor.Parse(fengmoConfig);
Check(fengmoConfig.SkillId == 25 && fengmoConfig.Level == 1 && fengmoConfig.ManaPointCost == 3 && fengmoConfig.Records.Count == 7 &&
    fengmoConfig.Records[3].Value == "missle_vanish_after_collide,1" && fengmoConfig.Records[4].Value == "missle_damage_interval,-1" &&
    fengmoConfig.Records[5].Value == FengmoRootFactor.DamageVector && fengmoConfig.Records[6].Value == FengmoRootFactor.EnmityVector,
    "original GS25 L1 seven records, MP3, child probability0 and missile/enmity data only");
var fengmoA = fengmo.Evaluate(new(K(25), K(19), K(0)));
var fengmoB = fengmo.Evaluate(new(K(51), K(41), K(0)));
Check(fengmoA.RawFactor == 45 && fengmoB.RawFactor == 91 && fengmoA.FactorProbability == 100 &&
    fengmoA.SourceSkillId == 25 && fengmoA.DisplaySkillId == 11040 && fengmoB.RawFactor == oldFactor.RawFactor,
    "GS25 X180 uses caller-known attack and source truncation, never fixed180 or another skill configuration");
Reject<NotSupportedException>(() => fengmo.Evaluate(new(default, K(19), K(0))));
Reject<NotSupportedException>(() => fengmo.Evaluate(new(K(25), default, K(0))));
Reject<NotSupportedException>(() => fengmo.Evaluate(new(K(25), K(19), default)));
Reject<NotSupportedException>(() => fengmo.Evaluate(new(K(25), K(1000001), K(0))));
Check(fengmo.Evaluate(new(K(0), K(0), K(-6))).FactorProbability == 0 &&
    fengmo.Evaluate(new(K(25), K(19), K(1))).FactorProbability == 120,
    "GS25 unknown inputs fail closed and probability preserves lower clamp without upper100 clamp");
Reject<NotSupportedException>(() => FengmoRootFactor.Parse(fengmoConfig with { ManaPointCost = 2 }));
var fengmoChangedRows = fengmoConfig.Records.ToArray();
fengmoChangedRows[5] = fengmoChangedRows[5] with { Value = FengmoRootFactor.DamageVector.Replace(",180,", ",181,") };
Reject<NotSupportedException>(() => FengmoRootFactor.Parse(fengmoConfig with { Records = fengmoChangedRows }));
Reject<InvalidDataException>(() => FengmoRootFactor.Parse(fengmoConfig with { Records = fengmoConfig.Records.Take(5).ToArray() }));
Check(true, "GS25 exact seven-row shape, MP3 and primary vector required");
foreach (int index in new[] { 0, 3, 4, 6 })
{
    var rows = fengmoConfig.Records.ToArray(); rows[index] = rows[index] with { Value = rows[index].Value + "0" };
    Reject<NotSupportedException>(() => FengmoRootFactor.Parse(fengmoConfig with { Records = rows }));
}
Check(true, "GS25 exact child, missile and enmity records retained without side-effect execution");
byte[] fengmoChanged = fengmoBytes.ToArray(); fengmoChanged[^1] ^= 1;
Reject<InvalidDataException>(() => TumoSourceConfig.ReadFengmo(25, 1, functions, fengmoChanged));
Reject<InvalidDataException>(() => TumoSourceConfig.ReadFengmo(25, 1, changedFunctions, fengmoBytes));
Check(true, "GS25 exact original server script and helper identities required");
Reject<NotSupportedException>(() => TumoSourceConfig.ReadFengmo(24, 1, functions, fengmoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadFengmo(25, 2, functions, fengmoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(25, 1, functions, fengmoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadZhanmo(25, 1, functions, fengmoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadRanmu(25, 1, functions, fengmoBytes));
Check(true, "GS25 named L1 entry and previous source reader domains remain disjoint");
Check(ReadFengmo().Records.SequenceEqual(fengmoConfig.Records) &&
    fengmoConfig.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    Convert.ToHexString(SHA256.HashData(fengmoBytes)) == fengmoInitial && Read().Records.SequenceEqual(config.Records),
    "GS25 private VM/read-only input isolation and actual GS27 source results retained");
Console.WriteLine($"PASS {checks}; configuration/typed factor only; no random draw, damage, enmity, child, cooldown conversion or HP write");
