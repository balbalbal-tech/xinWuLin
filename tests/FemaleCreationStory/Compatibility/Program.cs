using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.Adventure;
using Jianxia2.Client.Business;
using Jianxia2.Compatibility;
using Jianxia2.Shared;

if (args.Length != 3) throw new ArgumentException("usage: Compatibility.Tests root verified-maps fresh-report-directory");
string root = Path.GetFullPath(args[0]), maps = Path.GetFullPath(args[1]), report = Path.GetFullPath(args[2]);
if (Directory.Exists(report)) throw new InvalidOperationException("fresh_compatibility_report_required");
Directory.CreateDirectory(report);
string temporary = Path.Combine(Path.GetTempPath(), "female-wire-compatibility-" + Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(temporary);
int assertions = 0; List<string> checks = [];
void Check(bool value, string label) { assertions++; if (!value) throw new InvalidOperationException("compatibility_assertion:" + label); }
Packet Changed(Packet packet, Action<JsonObject> change)
{
    var value = JsonNode.Parse(packet.Payload)!.AsObject(); change(value);
    return new(packet.Opcode, Encoding.UTF8.GetBytes(value.ToJsonString()));
}
void Shape(JsonElement choice, params string[] expected) => Check(choice.EnumerateObject().Select(p => p.Name).Order().SequenceEqual(expected.Order()), "exact choice property set:" + choice.GetProperty("gender").GetString());
try
{
    string baseline = Path.Combine(root, "tests/FemaleCreationStory/Compatibility/BaselineReader");
    var pinned = new Dictionary<string, string>
    {
        ["AdventureEnvelope.cs"] = "690c55829f49076f6144577000a2dae2ed9a3a03546b96162406f30aedf2ad3f",
        ["AdventureNpcAssets.cs"] = "b15752a4132d592a8cf819eee28dae4201886ca17175dd6af04a9746418c8cde",
        ["CityTourNpcAssets.cs"] = "e751bdd14ca92a5be1ae151439283b40d90fbaa5ce2a2b4d8c9e9f28cac9e5cd"
    };
    foreach (var (file, hash) in pinned)
        Check(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(baseline, file)))).ToLowerInvariant() == hash, "compiled original baseline reader byte pin:" + file);
    foreach (bool starterEnabled in new[] { false, true })
    {
        await using var fixture = new CityHostFixture(root, maps, Path.Combine(temporary, "default-" + starterEnabled), enabled: starterEnabled, city: false);
        await fixture.Host.StartAsync(); await using var client = await fixture.Register(CityHostFixture.Credentials());
        var packet = await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest());
        Check(packet.Opcode == AdventureOp.CreationCatalog, "actual host catalog opcode");
        File.WriteAllBytes(Path.Combine(report, "default-" + starterEnabled + "-catalog.json"), packet.Payload);
        using var raw = JsonDocument.Parse(packet.Payload);
        Shape(raw.RootElement.GetProperty("choices")[0], "appearanceId", "gender", "name");
        Check(PinnedBaselineReader.TryCatalog(packet, out var old) && old.Choices.Count == 1 && old.PolicyId == AdventureInitialPolicy.Id && old.PolicyVersion == 1,
            "actual current host response is accepted by unchanged original client reader");
        Check(AdventureEnvelope.TryCatalog(packet, out _), "current reader also accepts actual legacy-shape host response");
        var preFix = Changed(packet, catalog =>
        {
            var choice = catalog["choices"]![0]!.AsObject();
            choice["policyId"] = ""; choice["policyVersion"] = 0; choice["policySha256"] = "";
        });
        Check(!PinnedBaselineReader.TryCatalog(preFix, out _), "pinned original reader reproduces real pre-fix six-field defect");
        Check(!PinnedBaselineReader.TryCatalog(Changed(packet, c => c["choices"]![0]!["body"] = 1), out _) &&
            !AdventureEnvelope.TryCatalog(Changed(packet, c => c["choices"]![0]!["body"] = 1), out _), "both readers still reject unknown choice input");
        var created = await CityHostFixture.Create(client, CityHostFixture.Intent("原版兼容男客"));
        Check(created.Accepted && fixture.Host.Store.State.AdventurePlayers[created.CharacterId].PolicySha256 == AdventureInitialPolicy.Sha256,
            "legacy-shape catalog still creates unchanged v1 male policy and receipt");
        checks.Add("actual-host-default-" + starterEnabled + "-to-exact-pinned-original-reader");
    }
    await using (var fixture = new CityHostFixture(root, maps, Path.Combine(temporary, "mixed")))
    {
        await fixture.Host.StartAsync(); await using var client = await fixture.Register(CityHostFixture.Credentials());
        var packet = await client.Call(AdventureOp.CreationCatalogRequest, new EmptyRequest());
        File.WriteAllBytes(Path.Combine(report, "mixed-catalog.json"), packet.Payload);
        using var raw = JsonDocument.Parse(packet.Payload);
        Shape(raw.RootElement.GetProperty("choices")[0], "appearanceId", "gender", "name");
        Shape(raw.RootElement.GetProperty("choices")[1], "appearanceId", "gender", "name", "policyId", "policyVersion", "policySha256");
        Check(AdventureEnvelope.TryCatalog(packet, out var current) && current.Choices.Count == 2, "current reader accepts actual mixed3-field/6-field catalog");
        Check(!PinnedBaselineReader.TryCatalog(packet, out _), "old reader is not falsely claimed female-capable");
        var female = current.Choices.Single(c => c.Gender == "female");
        Check(female is { AppearanceId: 10212, PolicyVersion: 2 } && female.PolicyId == AdventureInitialPolicy.FemaleId &&
            female.PolicySha256 == AdventureInitialPolicy.FemaleSha256, "female policy metadata stays explicit and source-bound");
        foreach (string member in new[] { "policyId", "policyVersion", "policySha256" })
            Check(!AdventureEnvelope.TryCatalog(Changed(packet, c => c["choices"]![1]!.AsObject().Remove(member)), out _), "partial female metadata still rejected:" + member);
        Check(!AdventureEnvelope.TryCatalog(Changed(packet, c => c["choices"]![1]!["policyVersion"] = 1), out _), "female version downgrade rejected");
        Check(!AdventureEnvelope.TryCatalog(Changed(packet, c => c["choices"]![0]!["policyId"] = "unexpected"), out _), "malformed male optional metadata remains rejected");
        var malformed = current with { Choices = [current.Choices[0], female with { PolicyId = "", PolicyVersion = 0, PolicySha256 = "" }] };
        byte[] malformedBytes = WireJson.Encode(malformed);
        using var malformedRaw = JsonDocument.Parse(malformedBytes);
        Shape(malformedRaw.RootElement.GetProperty("choices")[1], "appearanceId", "gender", "name", "policyId", "policyVersion", "policySha256");
        Check(!AdventureEnvelope.TryCatalog(new(AdventureOp.CreationCatalog, malformedBytes), out _), "output modifier never hides invalid female metadata as a legacy choice");
        var intent = CityHostFixture.Intent("目录兼容女侠") with { Gender = female.Gender, AppearanceId = female.AppearanceId, PolicyId = female.PolicyId, PolicyVersion = female.PolicyVersion };
        var created = await CityHostFixture.Create(client, intent);
        Check(created.Accepted && fixture.Host.Store.State.AdventurePlayers[created.CharacterId].PolicySha256 == AdventureInitialPolicy.FemaleSha256,
            "actual mixed catalog supplies valid normal female creation intent");
        var injected = JsonNode.Parse(JsonSerializer.Serialize(intent with { RequestId = Guid.NewGuid().ToString("N") }, WireJson.Options))!.AsObject();
        injected["body"] = 2;
        Check(!(await client.Raw(AdventureOp.Create, injected.ToJsonString())).Json<ActionResult>().Success, "server strict creation input remains unchanged");
        checks.Add("actual-mixed-host-catalog-female-policy-and-strict-input-validation");
    }
    var previous = Console.Out; var help = new StringWriter();
    try { Console.SetOut(help); Check(await BusinessEntry.RunAsync(["--help"]) == 0, "actual CLI help exits successfully"); }
    finally { Console.SetOut(previous); }
    Check(help.ToString().Contains("male264/266 and female265/267", StringComparison.Ordinal) &&
        help.ToString().Contains("converging at268-272", StringComparison.Ordinal) && !help.ToString().Contains("finite male264/266/268-272 continuation", StringComparison.Ordinal),
        "actual help explains both branches and removes stale male-only scope");
    File.WriteAllText(Path.Combine(report, "report.json"), JsonSerializer.Serialize(new { passed = true, assertions, checks,
        baselineReaderSha256 = pinned["AdventureEnvelope.cs"], scope = "actual real TCP host responses consumed by unchanged original reader and current reader; no input-parser relaxation" }, new JsonSerializerOptions { WriteIndented = true }));
    Console.WriteLine(JsonSerializer.Serialize(new { passed = true, assertions, checks }));
}
finally { Directory.Delete(temporary, true); }
