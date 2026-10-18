using Jianxia2.BusinessHost.ActiveSkills;

int checks = 0;
void Check(bool value, string name) { if (!value) throw new Exception(name); Console.WriteLine($"OK {++checks}: {name}"); }
void Reject<T>(Action action) where T : Exception { try { action(); } catch (T) { return; } throw new Exception("expected " + typeof(T).Name); }
KnownBladeFactorInt K(int v) => KnownBladeFactorInt.FromKnown(v);
BladeRootFactorInput Known(int difference = 0) => new(K(11), K(13), K(17), K(19), K(23), K(difference));
string path = Path.Combine(AppContext.BaseDirectory, "Source");
byte[] functions = File.ReadAllBytes(Path.Combine(path, "skillfunctions.lua"));
var tumoConfig = TumoSourceConfig.Read(2359, 1, functions, File.ReadAllBytes(Path.Combine(path, "2359.lua")));
var wubuConfig = TumoSourceConfig.ReadWubu(2360, 1, functions, File.ReadAllBytes(Path.Combine(path, "2360.lua")));
var tumo = BladeRootFactor.Parse(tumoConfig); var wubu = BladeRootFactor.Parse(wubuConfig);
Check(tumo.SourceSkillId == 2359 && tumo.DisplaySkillId == 1038 && tumo.MagicIndex == 12 && tumo.OriginalM == 0 &&
    wubu.SourceSkillId == 2360 && wubu.DisplaySkillId == 11027 && wubu.Coefficients.A == 320 && wubu.Coefficients.X == 0 &&
    tumo.Coefficients.F == 0, "actual original Lua outputs parsed as exact two roots and fifteen fields");
Check(tumo.Evaluate(Known()).RawFactor == 332 && wubu.Evaluate(Known()).RawFactor == 263,
    "asymmetric known stats preserve each original integer truncation; Wubu is not lump-sum265");
Check(wubu.Evaluate(Known(-4)).FactorProbability == 20 && tumo.Evaluate(Known(-6)).FactorProbability == 0 &&
    tumo.Evaluate(Known()).FactorProbability == 100 && wubu.Evaluate(Known(2)).FactorProbability == 140,
    "actual PB20 effective-level input with lower clamp and no invented upper100 clamp");
var known = Known();
foreach (var unknown in new[] { known with { Strength = default }, known with { Vitality = default },
    known with { Dexterity = default }, known with { Energy = default }, known with { Observe = default },
    known with { EffectiveLevelDifference = default } }) Reject<NotSupportedException>(() => tumo.Evaluate(unknown));
Check(true, "each unknown stat and effective-level input stops without zero fallback");
Reject<NotSupportedException>(() => BladeRootFactor.Parse(tumoConfig with { SkillId = 2363 }));
Reject<NotSupportedException>(() => BladeRootFactor.Parse(tumoConfig with { Level = 2 }));
Reject<NotSupportedException>(() => BladeRootFactor.Parse(tumoConfig with { ManaPointCost = null }));
Check(true, "child, other level and absent source-cost configurations are not admitted");
var damage = tumoConfig.Records.Single(r => r.Category == "SKILL_MAGIC_DAMAGE_ATTRIB");
TumoSourceConfiguration Changed(string value) => tumoConfig with { Records = tumoConfig.Records.Select(r => r == damage ? r with { Value = value } : r).ToArray() };
foreach (string bad in new[] { damage.Value.Replace("damage_life_monster", "damage_life"), damage.Value + ",0",
    damage.Value.Replace(",400", ",+400"), damage.Value.Replace(",400", ",0400"), damage.Value.Replace(",400", ",2147483648") })
    Reject<InvalidDataException>(() => BladeRootFactor.Parse(Changed(bad)));
Reject<NotSupportedException>(() => BladeRootFactor.Parse(Changed(damage.Value.Replace(",400", ",401"))));
Reject<InvalidDataException>(() => BladeRootFactor.Parse(tumoConfig with { Records = tumoConfig.Records.Append(damage).ToArray() }));
Check(true, "exact magic name, field count, canonical int32, proven coefficients and single row retained");
Reject<NotSupportedException>(() => tumo.Evaluate(known with { Strength = K(-1) }));
Reject<NotSupportedException>(() => wubu.Evaluate(known with { Energy = K(10051) }));
Reject<NotSupportedException>(() => tumo.Evaluate(Known(65536)));
Check(tumo.Evaluate(new(K(0), K(0), K(0), K(0), K(0), K(0))).RawFactor == 0,
    "bounded known inputs reject excess; raw zero is not changed to settlement minimum-one");
Check(tumo.Evaluate(Known()) == tumo.Evaluate(Known()) &&
    BladeRootFactorResult.Boundary == "before-adjustment-magic12-dispatch-Series0-settlement" &&
    tumoConfig.Records.Single(r => r.Category == damage.Category) == damage,
    "immutable repeated arithmetic only; no adjustment, hit draw, HP, child or packet result");
Console.WriteLine($"PASS {checks}; typed raw factors only; no hit/HP settlement or native GS execution");
