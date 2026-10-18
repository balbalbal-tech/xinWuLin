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
Console.WriteLine($"PASS {checks}; configuration/typed factor only; no random draw, damage, enmity, child, cooldown conversion or HP write");
