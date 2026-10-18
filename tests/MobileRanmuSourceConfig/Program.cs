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
// Retain the preceding 16 real27/25 checks. These eight add only original
// source28 and independent Next1910 configuration reads; neither is cast.
byte[] wuchangBytes = File.ReadAllBytes(Path.Combine(source, "28.lua"));
byte[] nextBytes = File.ReadAllBytes(Path.Combine(source, "1910.lua"));
string wuchangInitial = Convert.ToHexString(SHA256.HashData(wuchangBytes));
string nextInitial = Convert.ToHexString(SHA256.HashData(nextBytes));
TumoSourceConfiguration ReadWuchang(int id) => TumoSourceConfig.ReadWuchang(id, 1, functions, id == 28 ? wuchangBytes : nextBytes);
var wuchangConfig = ReadWuchang(28); var nextConfig = ReadWuchang(1910);
var wuchang = WuchangRootFactor.Parse(wuchangConfig); WuchangRootFactor.ValidateNextConfiguration(nextConfig);
Check(wuchangConfig.ManaPointCost == 6 && wuchangConfig.Records.Count == 7 && nextConfig.ManaPointCost is null &&
    nextConfig.Records.Count == 2 && wuchangConfig.Records[5].Value == WuchangRootFactor.DamageVector &&
    nextConfig.Records[0].Value == WuchangRootFactor.NextDamageVector &&
    wuchangConfig.Records[6].Value == WuchangRootFactor.KnockbackVector && nextConfig.Records[1].Value == WuchangRootFactor.KnockbackVector,
    "GS28 L1 seven records MP6; independent Next1910 two records and absent cost remains unknown");
var wa = wuchang.Evaluate(new(K(25), K(19), K(0)));
var wb = wuchang.Evaluate(new(K(51), K(41), K(0)));
Check(wa.RawFactor == 35 && wb.RawFactor == 71 && wa.FactorProbability == 100 && wb.FactorProbability == 100 &&
    wa.SourceSkillId == 28 && wa.DisplaySkillId == 11041, "GS28 X140 consumes caller-known attack with truncation, never fixed140");
Reject<NotSupportedException>(() => wuchang.Evaluate(new(default, K(19), K(0))));
Reject<NotSupportedException>(() => wuchang.Evaluate(new(K(25), default, K(0))));
Reject<NotSupportedException>(() => wuchang.Evaluate(new(K(25), K(19), default)));
Reject<NotSupportedException>(() => wuchang.Evaluate(new(K(1000001), K(19), K(0))));
Check(wuchang.Evaluate(new(K(0), K(0), K(-6))).FactorProbability == 0 &&
    wuchang.Evaluate(new(K(25), K(19), K(1))).FactorProbability == 120,
    "GS28 unknown inputs reject; original probability lower clamp and no upper100 clamp retained");
Reject<NotSupportedException>(() => WuchangRootFactor.Parse(wuchangConfig with { ManaPointCost = 0 }));
foreach (int index in Enumerable.Range(0, 7))
{
    var rows = wuchangConfig.Records.ToArray(); rows[index] = rows[index] with { Value = rows[index].Value + "0" };
    Reject<NotSupportedException>(() => WuchangRootFactor.Parse(wuchangConfig with { Records = rows }));
}
Reject<InvalidDataException>(() => WuchangRootFactor.Parse(wuchangConfig with { Records = wuchangConfig.Records.Take(6).ToArray() }));
Check(true, "GS28 exact MP6, primary factor and child/missile/knockback source rows required without dispatch");
Reject<NotSupportedException>(() => WuchangRootFactor.Parse(nextConfig));
Reject<NotSupportedException>(() => WuchangRootFactor.ValidateNextConfiguration(wuchangConfig));
Reject<NotSupportedException>(() => WuchangRootFactor.ValidateNextConfiguration(nextConfig with { ManaPointCost = 0 }));
foreach (int index in Enumerable.Range(0, 2))
{
    var rows = nextConfig.Records.ToArray(); rows[index] = rows[index] with { Value = rows[index].Value + "0" };
    Reject<NotSupportedException>(() => WuchangRootFactor.ValidateNextConfiguration(nextConfig with { Records = rows }));
}
Reject<InvalidDataException>(() => WuchangRootFactor.ValidateNextConfiguration(nextConfig with { Records = nextConfig.Records.Take(1).ToArray() }));
Check(true, "Next1910 cannot become main28 or implicit free cast; both data records stay exact");
foreach (var pair in new[] { (Id: 28, Bytes: wuchangBytes), (Id: 1910, Bytes: nextBytes) })
{
    var altered = pair.Bytes.ToArray(); altered[^1] ^= 1;
    Reject<InvalidDataException>(() => TumoSourceConfig.ReadWuchang(pair.Id, 1, functions, altered));
    Reject<InvalidDataException>(() => TumoSourceConfig.ReadWuchang(pair.Id, 1, changedFunctions, pair.Bytes));
}
Reject<InvalidDataException>(() => TumoSourceConfig.ReadWuchang(28, 1, functions, nextBytes));
Check(true, "both original server Lua identities and helper are checked independently");
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWuchang(168, 1, functions, wuchangBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWuchang(28, 2, functions, wuchangBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWuchang(1910, 2, functions, nextBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(28, 1, functions, wuchangBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadFengmo(28, 1, functions, wuchangBytes));
Check(true, "named L1 reader admits only28 and1910, not child168 or prior domains");
Check(ReadWuchang(28).Records.SequenceEqual(wuchangConfig.Records) && ReadWuchang(1910).Records.SequenceEqual(nextConfig.Records) &&
    wuchangConfig.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    nextConfig.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    Convert.ToHexString(SHA256.HashData(wuchangBytes)) == wuchangInitial && Convert.ToHexString(SHA256.HashData(nextBytes)) == nextInitial &&
    ReadFengmo().Records.SequenceEqual(fengmoConfig.Records) && Read().Records.SequenceEqual(config.Records),
    "two isolated source VMs/read-only inputs retain old25/27 results and never schedule Next1910");
// Retain all preceding24 source checks. Only pinned31/172 L1 are added.
byte[] damoBytes = File.ReadAllBytes(Path.Combine(source, "31.lua"));
byte[] damoNextBytes = File.ReadAllBytes(Path.Combine(source, "172.lua"));
string damoInitial = Convert.ToHexString(SHA256.HashData(damoBytes));
string damoNextInitial = Convert.ToHexString(SHA256.HashData(damoNextBytes));
TumoSourceConfiguration ReadDamo(int id) => TumoSourceConfig.ReadDamo(id, 1, functions, id == 31 ? damoBytes : damoNextBytes);
var damoConfig = ReadDamo(31); var damoNextConfig = ReadDamo(172);
var damo = DamoRootFactor.Parse(damoConfig); DamoRootFactor.ValidateNextConfiguration(damoNextConfig);
Check(damoConfig.ManaPointCost == 14 && damoConfig.Records.Count == 2 &&
    damoConfig.Records[1].Value == DamoRootFactor.DamageVector && damoNextConfig.ManaPointCost is null &&
    damoNextConfig.Records.Count == 7 && damoNextConfig.Records.Take(5).All(r => r.Category == "SKILL_LEVEL_BASE_ATTRIB") &&
    damoNextConfig.Records[4] == new TumoSourceRecord("SKILL_LEVEL_BASE_ATTRIB", 5, "skill_effect_persist_time,2") &&
    damoNextConfig.Records[5].Value == DamoRootFactor.NextDamageVector && damoNextConfig.Records[6].Value == DamoRootFactor.NextVertigoVector,
    "GS31 MP14/X120; Next172 all five BASE plus damage and vertigo, cost remains absent");
var da = damo.Evaluate(new(K(25), K(19), K(0)));
var db = damo.Evaluate(new(K(51), K(41), K(0)));
Check(da.RawFactor == 30 && db.RawFactor == 61 && da.FactorProbability == 100 && db.FactorProbability == 100 &&
    da.SourceSkillId == 31 && da.DisplaySkillId == 11038, "GS31 X120 uses known sampled attack with original truncation, not fixed120");
Reject<NotSupportedException>(() => damo.Evaluate(new(default, K(19), K(0))));
Reject<NotSupportedException>(() => damo.Evaluate(new(K(25), default, K(0))));
Reject<NotSupportedException>(() => damo.Evaluate(new(K(25), K(19), default)));
Reject<NotSupportedException>(() => damo.Evaluate(new(K(1000001), K(19), K(0))));
Check(damo.Evaluate(new(K(0), K(0), K(-6))).FactorProbability == 0 &&
    damo.Evaluate(new(K(25), K(19), K(1))).FactorProbability == 120, "GS31 unknown inputs fail closed, original probability bounds retained");
Reject<NotSupportedException>(() => DamoRootFactor.Parse(damoConfig with { ManaPointCost = 0 }));
foreach (int index in Enumerable.Range(0, 2))
{
    var rows = damoConfig.Records.ToArray(); rows[index] = rows[index] with { Value = rows[index].Value + "0" };
    Reject<NotSupportedException>(() => DamoRootFactor.Parse(damoConfig with { Records = rows }));
}
Reject<InvalidDataException>(() => DamoRootFactor.Parse(damoConfig with { Records = damoConfig.Records.Take(1).ToArray() }));
Check(true, "GS31 exact two records and cost required, no added auxiliary operation");
Reject<NotSupportedException>(() => DamoRootFactor.Parse(damoNextConfig));
Reject<NotSupportedException>(() => DamoRootFactor.ValidateNextConfiguration(damoConfig));
Reject<NotSupportedException>(() => DamoRootFactor.ValidateNextConfiguration(damoNextConfig with { ManaPointCost = 0 }));
foreach (int index in Enumerable.Range(0, 7))
{
    var rows = damoNextConfig.Records.ToArray(); rows[index] = rows[index] with { Value = rows[index].Value + "0" };
    Reject<NotSupportedException>(() => DamoRootFactor.ValidateNextConfiguration(damoNextConfig with { Records = rows }));
}
Reject<InvalidDataException>(() => DamoRootFactor.ValidateNextConfiguration(damoNextConfig with { Records = damoNextConfig.Records.Take(6).ToArray() }));
Check(true, "172 all five BASE and both magic records exact; child has no root factor or implicit free cast");
foreach (var pair in new[] { (Id: 31, Bytes: damoBytes), (Id: 172, Bytes: damoNextBytes) })
{
    var altered = pair.Bytes.ToArray(); altered[^1] ^= 1;
    Reject<InvalidDataException>(() => TumoSourceConfig.ReadDamo(pair.Id, 1, functions, altered));
    Reject<InvalidDataException>(() => TumoSourceConfig.ReadDamo(pair.Id, 1, changedFunctions, pair.Bytes));
}
Reject<InvalidDataException>(() => TumoSourceConfig.ReadDamo(31, 1, functions, damoNextBytes));
Check(true, "root and child server originals plus helper identities remain mandatory");
foreach (int id in new[] { 29, 30, 173, 174 })
    Reject<NotSupportedException>(() => TumoSourceConfig.ReadDamo(id, 1, functions, damoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadDamo(31, 2, functions, damoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadDamo(172, 2, functions, damoNextBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.Read(31, 1, functions, damoBytes));
Reject<NotSupportedException>(() => TumoSourceConfig.ReadWuchang(172, 1, functions, damoNextBytes));
Check(true, "only named31/172 L1 domain; no implicit29/30/173/174 or earlier reader widening");
Check(ReadDamo(31).Records.SequenceEqual(damoConfig.Records) && ReadDamo(172).Records.SequenceEqual(damoNextConfig.Records) &&
    damoConfig.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    damoNextConfig.Records is System.Collections.ObjectModel.ReadOnlyCollection<TumoSourceRecord> &&
    Convert.ToHexString(SHA256.HashData(damoBytes)) == damoInitial && Convert.ToHexString(SHA256.HashData(damoNextBytes)) == damoNextInitial &&
    ReadWuchang(28).Records.SequenceEqual(wuchangConfig.Records) && ReadWuchang(1910).Records.SequenceEqual(nextConfig.Records) &&
    ReadFengmo().Records.SequenceEqual(fengmoConfig.Records) && Read().Records.SequenceEqual(config.Records),
    "isolated VMs retain all24 previous checks and source bytes; Next172 and vertigo never executed");
Console.WriteLine($"PASS {checks}; original31/172 configuration and first-root typed factor only; no RNG, damage, Next172, vertigo, missile or HP write");
