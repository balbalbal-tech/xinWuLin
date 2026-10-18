using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Client.UI;

if (args.Length != 2) throw new ArgumentException("complete root and exact MainWindow.json required");
string root = Path.GetFullPath(args[0]); int checks = 0;
void Check(bool result, string name) { if (!result) throw new Exception(name); Console.WriteLine($"PASS {++checks}: {name}"); }
MobileExperienceDisplay View(int? level = 1, long? exp = 0, bool known = true, bool accepted = true, long? cost = 10) =>
    MobileExperienceDisplay.Project(known, level, exp, accepted, cost);
Check(View().Fraction == 0 && View().Text.Contains("0 / 10"), "known zero experience is valid zero progress");
Check(View(exp: 5).Fraction == .5, "known finite halfway fraction");
Check(View(exp: 10).Fraction == 1 && View(exp: 10).Detail.Contains("不会自动升级"), "exact threshold does not imply automatic upgrade");
Check(View(known: false, exp: 10).Fraction is null && !View(known: false, exp: 10).Text.Contains("10"), "absent current Hero cannot leak previous values");
Check(View(level: null).Fraction is null && View(level: null).Detail.Contains("等级或经验未知"), "unknown level has no percentage");
Check(View(exp: null).Fraction is null && View(exp: null).Text.Contains("—"), "unknown experience is not zero");
Check(View(accepted: false, exp: 5).Fraction is null && View(accepted: false, exp: 5).Text.Contains("经验 5"), "unnegotiated capability keeps only actual experience");
Check(View(cost: null).Fraction is null && View(cost: null).Text.Contains("阈值未知"), "missing cost never guessed");
Check(View(exp: -1).Fraction is null && View(exp: -1).Text.Contains("-1") && View(exp: -1).Detail.Contains("负经验"), "negative experience remains diagnostic, never clamped");
Check(View(exp: 11).Fraction is null && View(exp: 11).Text.Contains("11") && View(exp: 11).Detail.Contains("0至10"), "over-threshold experience remains diagnostic, never clamped");
Check(View(exp: long.MaxValue).Fraction is null && View(exp: long.MaxValue).Detail.Contains(long.MaxValue.ToString()), "large actual value is retained safely in diagnostic");
Check(View(level: 0).Fraction is null && View(level: 0).Detail.Contains("等级 0"), "illegal level no fraction");
Check(View(level: 60).Fraction is null && View(level: 60).Detail.Contains("等级 60"), "unsupported level never fabricates60 progression");
Check(View(level: 2, cost: null).Fraction is null && View(level: 2, cost: null).Text.Contains("测试2级上限"), "accepted level2 explicit current-test cap");
Check(View(level: 2, accepted: false).Fraction is null && !View(level: 2, accepted: false).Text.Contains("上限"), "unconfirmed profile cannot claim negotiated cap");
Check(View(level: 2, exp: 11).Fraction is null && View(level: 2, exp: 11).Text.Contains("范围异常"), "level2 invalid experience still diagnosed");
Check(new long[] { -1, 0, 20 }.All(c => View(cost: c).Fraction is null && View(cost: c).Text.Contains("范围异常")), "invalid or unsupported cost never generates a fraction");
string ui = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileExperience.cs"));
Check(ui.Contains("snapshot.Entered && snapshot.Hero is not null") && ui.Contains("snapshot.CurrentLevel, snapshot.CurrentExperience") &&
    ui.Contains("view.Fraction is not null") && ui.Contains("if (view.Fraction is { } fraction)"), "actual current snapshot with nullable fraction gates original bar");
string client = File.ReadAllText(Path.Combine(root, "client/Networking/MobileBootstrap/MobileBootstrapClient.ManualLevelUp.cs"));
Check(client.Contains("ManualLevelUpAccepted => EnableManualLevelUp && _manualLevelUpAccepted &&") &&
    client.Contains("WorldOwnerCurrent && Connection.Connected && Phase == MobileBootstrapPhase.InMap"), "existing real authentication and current-owner admission exposed read-only");
string business = File.ReadAllText(Path.Combine(root, "client/Business/BusinessMain.MobileBootstrap.cs"));
Check(business.Contains("owner.ReadMapTravelGuide, owner.NextLevelExperienceCost, owner.ManualLevelUpAccepted)"), "HUD receives exact existing cost and actual accepted capability");
string hud = File.ReadAllText(Path.Combine(root, "client/UI/GameUi.MobileBootstrap.cs"));
Check(hud.Contains("Move(\"$expSlider\", regions, new(100, 235), new(304, 18))") &&
    hud.Contains("experienceBar.Visible = false") && hud.Contains("$expSlider/Background1"), "retained bar arranged and hidden before known update");
byte[] bytes = File.ReadAllBytes(args[1]); using var source = JsonDocument.Parse(bytes);
Check(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() == "67cbeab7c693046de47eb08d4f896038bc4723b7e340a430aae8d6959bfff8a8" &&
    new[] { "$expSlider", "$lblexp", "Foreground", "Background1" }.All(name => source.RootElement.GetProperty("nodes").EnumerateArray().Any(n => n.GetProperty("name").GetString() == name)),
    "exact actual MainWindow source contains experience nodes");
Console.WriteLine($"MobileExperienceDisplay checks={checks}; pure projection and source binding; no packets or rendered UI.");
