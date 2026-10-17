using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.ActiveSkills;

if (args.Length != 1) throw new ArgumentException("source checkout root");
int checks = 0;
void Check(bool value, string label) { if (!value) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label)
{
    try { action(); } catch (Exception e) when (e is NotSupportedException or InvalidDataException or OverflowException or ArgumentOutOfRangeException)
    { Check(true, label); return; }
    throw new Exception("accepted: " + label);
}
string Sha(byte[] bytes) => Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var gbk = Encoding.GetEncoding(936);
var native = Path.Combine(args[0], "server-business/Online/CombatSkills/Resources/native");
var table = File.ReadAllBytes(Path.Combine(native, "skills.txt"));
Check(Sha(table) == "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5", "exact original skills.txt bytes");
var lines = gbk.GetString(table).Split('\n');
var headers = lines[0].TrimEnd('\r').Split('\t');
string Cell(int id, string name) => lines.Select(l => l.TrimEnd('\r').Split('\t')).Single(r => r[0] == id.ToString())[Array.IndexOf(headers, name)];
Check(Cell(41, "LvlSetScript") == DaxumiSource.RootScript && Cell(41, "FormerSkillID") == "38", "actual41 script and former38 metadata");
Check(Cell(41, "NextSkillID") == "" && Cell(41, "SubSkill1ID") == "186" && Cell(41, "SubSkill2ID") == "187", "no invented182 child; actual186 and187 substitution IDs");
Check(Cell(186, "LvlSetScript").EndsWith("大须弥掌(招1).lua") && Cell(187, "LvlSetScript").EndsWith("大须弥掌(招2).lua"), "derived scripts remain separate and unadmitted");
Check(Cell(41, "MissleID") == "48" && Cell(41, "MissleWaitTime") == "10" && Cell(41, "MissleNum") == "1", "single original48 wait10");
Check(Cell(41, "UseAR") == "1" && Cell(41, "UseRange") == "96" && Cell(41, "DamageType") == "1", "source AR/range/Type1");
Check(Cell(41, "BurstTime") == "11" && Cell(41, "BurstSpeed") == "100" && Cell(41, "DefaultValue1") == "2", "raw burst11 speed100 gas2");
Check(DaxumiSource.RootSkill == 41 && DaxumiSource.DisplaySkill == 11075, "separate GS and Unity IDs");
using var evidence = JsonDocument.Parse(File.ReadAllText(Path.Combine(args[0], "docs/mobile-bootstrap-godot/mobile-daxumi-source-evidence.json")));
var source = evidence.RootElement;
string script = source.GetProperty("scriptText").GetString()!;
Check(Sha(gbk.GetBytes(script)) == "231591b8ebd6cde87892da169e00f15a26aebb38f2108a27e9aa8471e3131054", "embedded original script reencodes to exact GBK SHA");
Check(script.Contains("damage_factor_x={{1,200},{7,350}}") && script.Contains("damage_factor_z={{1,2},{4,3},{6,4},{7,5}}"), "actual L1 X200 and amplifierZ2");
Check(script.Contains("skill_sub_skill1_probability\",{{1,0}") && script.Contains("skill_sub_skill2_probability\",{{1,0}"), "actual L1 both sub probabilities zero");
var functions = File.ReadAllBytes(Path.Combine(native, "skillfunctions.lua"));
Check(Sha(functions) == source.GetProperty("skillFunctionsSha256").GetString(), "exact original default function bytes");
string defaults = gbk.GetString(functions);
Check(defaults.Contains("{\"probability_factor_d\",\t100}") && defaults.Contains("{\"probability_factor_x\",\t100}"), "actual omitted operator probability defaults100");
var row = DaxumiSource.Row(41, 1);
Check(row is { DamageX: 200, DefenseAmplifierZ: 2, BurstRaw: 11, UseRange: 96 }, "source row matches actual L1");
Check(row.DamageVector == "damage_life,0,0,0,0,0,0,0,200,0,0,0,20,0,100,100" && row.AmplifierVector == "damage_attack_enemy_def_add,0,0,0,0,0,0,0,0,0,2,0,0,0,100,100", "M-inclusive independent full magic vectors");
Reject(() => DaxumiSource.Row(186, 1), "unknown186 rejected");
Reject(() => DaxumiSource.Row(187, 1), "unknown187 rejected");
Reject(() => DaxumiSource.Row(41, 2), "higher level rejected");
Check(DaxumiSource.GasCost(0) == 2 && DaxumiSource.GasCost(10) == 2, "gas2 independent of affordability");
Reject(() => DaxumiSource.GasCost(-1), "negative resource rejected");
Check(DaxumiSource.AddEnemyDefensePercent(0, 2, 17, 3) == 34, "positiveZ uses external9e rather than internal9d");
Check(DaxumiSource.AddEnemyDefensePercent(7, -2, 17, 3) == 13, "negativeZ selects internal9d and accumulates");
Check(DaxumiSource.AddEnemyDefensePercent(-5, 0, 17, 3) == -5, "zeroZ preserves accumulator");
Check(DaxumiSource.AddEnemyDefensePercent(0, 2, -3, 17) == -6, "operator preserves signed defense before later bounded policy");
Reject(() => DaxumiSource.AddEnemyDefensePercent(int.MaxValue, 2, 1, 1), "accumulator overflow outside recovered finite domain rejected");
Reject(() => DaxumiSource.AddEnemyDefensePercent(0, int.MinValue, 1, 1), "signed32 negate overflow rejected");
var p = MobilePracticeSkillPolicy.Profile;
foreach (uint seed in new uint[] { 0, 0x010203, 0xff7f80, 0xffffff })
{
    uint expected = seed;
    for (int i = 0; i < 3; i++) { uint c = expected >> 16; expected = (expected & 0xffff) | ((c == 255 ? 1 : c + 1) << 16); }
    var sub = DaxumiSource.SelectStage(seed, p);
    Check(sub.SeedAfter == expected && sub.SecondDraw.HasValue && sub.SelectedSkill == 41 && sub.Probability == 0, "zero sub probabilities retain41 after all three draws " + seed);
}
Reject(() => DaxumiSource.SelectStage(0x1000000, p), "invalid byte RNG state rejected");
Reject(() => DaxumiSource.SelectStage(0, p with { SubAdd105 = 1 }), "first sub modifier rejected");
Reject(() => DaxumiSource.SelectStage(0, p, 1), "separate slot106 second sub modifier rejected");
Reject(() => DaxumiSource.SelectStage(0, p, 0, 1), "separate second signed16 record rejected");
Reject(() => DaxumiSource.Resolve(41, 1, p with { Attack = 101 }, 3, 144, 0), "unclosed base profile rejected");
Reject(() => DaxumiSource.Resolve(41, 1, p, -1, 144, 0), "negative external defense outside NEW practice domain rejected");
Reject(() => DaxumiSource.Resolve(41, 1, p, 101, 144, 0), "unbounded external defense rejected");
Reject(() => DaxumiSource.Resolve(41, 1, p, 3, 0, 0), "dead target rejected");
Reject(() => DaxumiSource.Resolve(41, 1, p, 3, 145, 0), "out of scope HP rejected");
uint? hitSeed = null, missSeed = null;
for (uint seed = 0; seed < 1024 && (hitSeed is null || missSeed is null); seed++)
{
    var result = DaxumiSource.Resolve(41, 1, p, 3, 144, seed);
    if (result.Outcome == "hit") hitSeed ??= seed;
    if (result.Outcome == "miss") missSeed ??= seed;
}
Check(hitSeed.HasValue && missSeed.HasValue, "real arithmetic provides both hit and miss");
var hit = DaxumiSource.Resolve(41, 1, p, 3, 144, hitSeed!.Value);
uint expectedSeed = hitSeed.Value; var draws = new int[4];
for (int i = 0; i < 4; i++) { expectedSeed = unchecked(expectedSeed * 3877u + 29573u); draws[i] = (int)(expectedSeed % 100u); }
Check(hit.HitDraw == draws[0] && hit.AmplifierDraw == draws[1] && hit.FactorDraw == draws[2] && hit.Damage!.CriticalDraw == draws[3] && hit.SeedAfter == expectedSeed, "exact hit/operator/damage/critical RNG order and no extra fetter draw");
Check(hit.GroupPercent == 6 && hit.Damage is { Factor: 200, PreDefense: 212, Defense: { Fixed: 3, Percent: 6, Residual: 203 }, Damage: 144, HpAfter: 0 }, "NEW external3 yields preDefense212/residual203 clipped to actual144");
var zero = DaxumiSource.Resolve(41, 1, p, 0, 144, hitSeed.Value);
Check(zero.GroupPercent == 0 && zero.Damage is { PreDefense: 200, Defense: { Residual: 191 } } && zero.SeedAfter == hit.SeedAfter, "external0 independently gives191 and still consumes operator draw");
Check(DaxumiSource.Resolve(41, 1, p, 10, 144, hitSeed.Value).Damage is { PreDefense: 240, Defense: { Residual: 230 } }, "changing external defense does not replace Type1 internal defense3");
var miss = DaxumiSource.Resolve(41, 1, p, 3, 144, missSeed!.Value);
Check(miss is { Outcome: "miss", AmplifierDraw: null, FactorDraw: null, Damage: null } && miss.SeedAfter == unchecked(missSeed.Value * 3877u + 29573u), "AR miss consumes one draw only");
Check(DaxumiSource.Resolve(41, 1, p, 3, 69, hitSeed.Value).Damage is { Damage: 69, HpAfter: 0 }, "living currentHP clipping");
Check(DaxumiMissileSource.Allocation(0, 0) == new DaxumiMissileSource.Missile(48, 3, 9, 15), "actual48 allocation at explicit speed100 life0");
Reject(() => DaxumiMissileSource.Allocation(0, 1), "second missile rejected");
Reject(() => DaxumiMissileSource.Allocation(1, 0), "invented next stage rejected");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 58, null, null) == DaxumiMissileSource.TickAction.Wait, "delay9 waits");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 59, null, null) == DaxumiMissileSource.TickAction.Activate, "delay9 activation");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 59, 59, null) == DaxumiMissileSource.TickAction.Wait, "activation does not collide same visit");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 60, 59, null) == DaxumiMissileSource.TickAction.ProbeCollision, "later collision demands fresh target proof");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 65, 59, null) == DaxumiMissileSource.TickAction.Retire, "expiry precedes collision");
Check(DaxumiMissileSource.InspectTick(0, 0, 50, 60, 59, 60) == DaxumiMissileSource.TickAction.Wait && DaxumiMissileSource.InspectTick(0, 0, 50, 61, 59, 60) == DaxumiMissileSource.TickAction.Retire, "collision then later retirement");
Reject(() => DaxumiMissileSource.InspectTick(0, 0, 50, 49, null, null), "backward frame rejected");
Reject(() => DaxumiMissileSource.InspectTick(0, 0, 50, 60, null, 60), "collision without activation rejected");
Reject(() => DaxumiMissileSource.InspectTick(0, 0, 50, 59, 59, 59), "same visit collision rejected");
Console.WriteLine($"FINALPASS {checks} Daxumi source checks; mobile admission/wire/visual not exercised");
