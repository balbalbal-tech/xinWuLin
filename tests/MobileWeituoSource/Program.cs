using System.Security.Cryptography;
using System.Text;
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
Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
var table = File.ReadAllBytes(Path.Combine(args[0], "server-business/Online/CombatSkills/Resources/native/skills.txt"));
Check(Convert.ToHexString(SHA256.HashData(table)).ToLowerInvariant() == "6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5", "exact original skills.txt bytes");
var lines = Encoding.GetEncoding(936).GetString(table).Split('\n');
var headers = lines[0].TrimEnd('\r').Split('\t');
string Cell(int id, string name) => lines.Select(l => l.TrimEnd('\r').Split('\t')).Single(r => r[0] == id.ToString())[Array.IndexOf(headers, name)];
Check(Cell(38, "LvlSetScript") == WeituoSource.RootScript && Cell(182, "LvlSetScript") == WeituoSource.ChildScript, "actual root and child LvlSetScript");
Check(Cell(183, "LvlSetScript") == WeituoSource.Unadmitted183Script, "183 table points root script, not same-name X150 formula");
Check(Cell(38, "NextSkillID") == "182" && Cell(38, "NextSkillWaitTime") == "15", "table next182 and raw default15 remain independently visible");
Check(Cell(38, "MissleID") == "46" && Cell(182, "MissleID") == "47" && Cell(38, "MissleWaitTime") == "3", "original prototype chain and raw wait3");
Check(Cell(38, "BurstSpeed") == "133" && Cell(38, "DefaultAttrib1") == "cost_gas_point" && Cell(38, "DefaultValue1") == "2", "original burst133 and gas2 metadata");
Check(Cell(38, "MissleGenerateOrder") == "2" && Cell(38, "MissleGenerateData") == "5" && Cell(182, "MissleGenerateData") == "6", "original generation order and spacing");
Check(WeituoSource.RootSkill == 38 && WeituoSource.NextSkill == 182 && WeituoSource.DisplaySkill == 11072, "GS and Unity namespaces remain distinct");
var main = WeituoSource.Row(38, 1); var child = WeituoSource.Row(182, 1);
Check(main.BurstRaw == 13 && main.NextWaitRaw == 10 && main.MissileCount == 2 && main.MissileWaitRaw == 3, "root L1 Lua overrides table burst/count/nextwait");
Check(child.BurstRaw == 0 && child.NextWaitRaw == 0 && child.MissileCount == 1 && child.MissileWaitRaw == 0, "child has one missile and no invented Next");
Check(new[] { main, child }.All(r => r.DamageX == 80 && r.DamageProbabilityB == 20 && r.DamageProbabilityX == 100 && r.StateZ == 1 && r.StateProbabilityX == 10 && r.PersistRaw == 1), "both actual Lua L1 damage/fetter/persist values");
Check(main.UseAr == 1 && child.UseAr == 1 && main.UseRange == 96 && child.UseRange == 96, "original AR and range96");
Reject(() => WeituoSource.Row(183, 1), "unadmitted183 fails closed");
Reject(() => WeituoSource.Row(38, 2), "unknown higher level fails closed");
Reject(() => WeituoSource.Row(39, 1), "other root cannot enter Weituo source");
Check(WeituoSource.GasCost(10) == 2 && WeituoSource.GasCost(0) == 2, "source gas cost2, separate from affordability admission");
Reject(() => WeituoSource.GasCost(-1), "invalid resource owner rejected");
var profile = MobilePracticeSkillPolicy.Profile;
foreach (uint seed in new uint[] { 0, 0x010203, 0xff7f80, 0xffffff })
{
    uint expected = seed;
    for (int i = 0; i < 3; i++) { uint c = expected >> 16; expected = (expected & 0xffff) | ((c == 255 ? 1 : c + 1) << 16); }
    var sub = WeituoSource.SelectNext(seed, profile);
    Check(sub.SeedBefore == seed && sub.SeedAfter == expected && sub.SecondDraw.HasValue && sub.Probability == 0 && sub.SelectedSkill == 182, "zero-probability next consumes all three byte draws " + seed);
}
Reject(() => WeituoSource.SelectNext(0x1000000, profile), "invalid byte RNG owner rejected");
Reject(() => WeituoSource.SelectNext(0, profile with { SubAdd105 = 1 }), "modifier that could reach183 rejected");
Reject(() => WeituoSource.Resolve(38, 1, profile with { Attack = 101 }, 144, 0), "unclosed combat profile rejected");
Reject(() => WeituoSource.Resolve(38, 1, profile, 0, 0), "dead target damage rejected");
Reject(() => WeituoSource.Resolve(38, 1, profile, 145, 0), "outside finite HP domain rejected");
uint? hitSeed = null, missSeed = null;
for (uint seed = 0; seed < 1024 && (hitSeed is null || missSeed is null); seed++)
{
    var result = WeituoSource.Resolve(38, 1, profile, 144, seed);
    if (result.Outcome == "hit") hitSeed ??= seed;
    if (result.Outcome == "miss") missSeed ??= seed;
}
Check(hitSeed.HasValue && missSeed.HasValue, "actual source arithmetic observes hit and miss without forced RNG");
var hit = WeituoSource.Resolve(38, 1, profile, 144, hitSeed!.Value);
Check(hit.Damage is { Factor: 80, Damage: 75, HpAfter: 69 } && hit.FetterDraw.HasValue, "finite Type1 defense and fetter draw: actual X80 gives75");
Check(WeituoSource.Resolve(182, 1, profile, 144, hitSeed.Value) == hit, "child uses its real X80, not X150 same-name shortcut");
Check(WeituoSource.Resolve(182, 1, profile, 69, hitSeed.Value).Damage is { Damage: 69, HpAfter: 0 }, "source damage clips to current living HP");
Check(WeituoSource.Resolve(38, 1, profile, 144, missSeed!.Value) is { Outcome: "miss", Damage: null, FactorDraw: null }, "miss does not invent damage or later draws");
var expectedAllocations = new[] { new WeituoMissileSource.Missile(46, 3, 2, 8), new(46, 3, 7, 13), new(47, 3, 0, 6) };
Check(WeituoMissileSource.Allocation(0, 0) == expectedAllocations[0] && WeituoMissileSource.Allocation(0, 1) == expectedAllocations[1] && WeituoMissileSource.Allocation(1, 0) == expectedAllocations[2], "source allocation within explicit NEW speed100 life0 domain");
Reject(() => WeituoMissileSource.Allocation(0, 2), "third root missile rejected");
Reject(() => WeituoMissileSource.Allocation(1, 1), "second child missile rejected");
Reject(() => WeituoMissileSource.Allocation(2, 0), "unknown stage rejected");
Check(WeituoMissileSource.NextDispatchFrame(50) == 60, "actual Lua nextwait10, no BurstSpeed133 substitution");
Reject(() => WeituoMissileSource.NextDispatchFrame(-1), "negative frame rejected");
Reject(() => WeituoMissileSource.NextDispatchFrame(long.MaxValue), "frame overflow rejected");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 51, null, null) == WeituoMissileSource.TickAction.Wait, "root delay waits");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 52, null, null) == WeituoMissileSource.TickAction.Activate, "root delay2 activates");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 52, 52, null) == WeituoMissileSource.TickAction.Wait, "activation cannot fall through to collision");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 53, 52, null) == WeituoMissileSource.TickAction.ProbeCollision, "later visit requires fresh collision proof");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 58, 52, null) == WeituoMissileSource.TickAction.Retire, "life expiry precedes collision");
Check(WeituoMissileSource.InspectTick(0, 0, 50, 53, 52, 53) == WeituoMissileSource.TickAction.Wait && WeituoMissileSource.InspectTick(0, 0, 50, 54, 52, 53) == WeituoMissileSource.TickAction.Retire, "collision retires only next visit");
Check(WeituoMissileSource.InspectTick(1, 0, 60, 60, null, null) == WeituoMissileSource.TickAction.Activate && WeituoMissileSource.InspectTick(1, 0, 60, 61, 60, null) == WeituoMissileSource.TickAction.ProbeCollision, "zero-delay child still separates activation and collision");
Reject(() => WeituoMissileSource.InspectTick(0, 0, 50, 49, null, null), "backward frame rejected");
Reject(() => WeituoMissileSource.InspectTick(0, 0, 50, 53, null, 53), "collision without activation rejected");
Reject(() => WeituoMissileSource.InspectTick(0, 0, 50, 52, 52, 52), "same-visit collision rejected");
Console.WriteLine($"FINALPASS {checks} Weituo source checks; mobile admission/wire/visual not exercised");
