using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.BusinessHost.StarterStory;
using Jianxia2.Shared;

if (args.Length != 2) throw new ArgumentException("source-root fresh-output");
string root = Path.GetFullPath(args[0]), output = Path.GetFullPath(args[1]);
if (Directory.Exists(output)) throw new IOException("fresh_output_required");
Directory.CreateDirectory(output);
int checks = 0;
void Check(bool ok, string label) { if (!ok) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
void Denied(Action action, string code, string label)
{
    try { action(); throw new Exception("expected rejection: " + label); }
    catch (InvalidDataException e) { Check(e.Message == code, label + ":" + e.Message); }
}
void CopyTree(string source, string target)
{
    Directory.CreateDirectory(target);
    foreach (string file in Directory.GetFiles(source)) File.Copy(file, Path.Combine(target, Path.GetFileName(file)));
    foreach (string dir in Directory.GetDirectories(source)) CopyTree(dir, Path.Combine(target, Path.GetFileName(dir)));
}
string resources = Path.Combine(root, "server-business/Online/StarterStory/Resources");
var ordinary = StarterStoryCatalog.LoadOrdinaryMobileProfile(resources);
var full = StarterStoryCatalog.Load(resources);
var schema3 = StarterStoryMobileV2Catalog.Load(resources, 2);
Check(MobileTaskFlowContract.Version == 3, "only current task schema3");
Check(ordinary.SourceAdmission is null, "ordinary profile does not consume configurable full catalog");
Check(ordinary.Definitions.Keys.Order().SequenceEqual(new[] { 261, 262, 263 }), "ordinary pinned first-slice server definitions only");
Check(ordinary.Definitions.Values.All(x => x.SourceRuleIdentity == StarterStoryCatalog.SourceSha256), "ordinary definitions retain strict first-slice source pin");
Check(ordinary.SourceItems.Identity == full.SourceItems.Identity, "shared verified source-item policy preserved");
Check(StarterStoryMobileCapability.Compile(ordinary.Definitions[261], out var cap) == "" && cap is { TaskId: 261, FinishExperience: 10 }, "current ordinary261 capability admitted");
Check(StarterStoryMobileCapability.Compile(ordinary.Definitions[262], out _) == "mobile_starter_legacy_task_domain", "ordinary262 still excluded from Mobile wire capability");
Check(StarterStoryMobileCapability.Compile(ordinary.Definitions[261] with { SourceRuleIdentity = null }, out _) == "mobile_starter_source_identity", "ordinary source pin not optional");
Check(StarterStoryMobileCapability.Compile(ordinary.Definitions[261] with { Id = 262 }, out _) == "mobile_starter_legacy_task_domain", "same-shape arbitrary task not admitted");
Check(full.SourceAdmission is not null && full.Definitions[261].SourceRuleIdentity == full.SourceAdmission.Identity && full.SourceAdmission.Identity != StarterStoryCatalog.SourceSha256, "full compiled identity remains distinct");
Check(StarterStoryMobileCapability.Compile(full.Definitions[261], out _) == "mobile_starter_source_identity", "compiled catalog never globally accepted as ordinary source pin");
Check(schema3.Capability(261) == "" && schema3.Story.SourceAdmission!.Identity == full.SourceAdmission!.Identity, "schema3 consumes full admitted source unchanged");
Check(ordinary.Definitions[261].AcceptDialogue.SequenceEqual(full.Definitions[261].AcceptDialogue) && ordinary.Definitions[261].FinishDialogue.SequenceEqual(full.Definitions[261].FinishDialogue), "original261 dialogue interpretation identical");

string configured = Path.Combine(output, "new-overlay"); CopyTree(resources, configured);
var row = full.SourceAdmission!.Tables["main"].Single(x => x.Id == 261).Cells.ToArray();
row[0] = "TEST ONLY NEW profile isolation250"; row[1] = "250"; row[5] = ""; row[6] = ""; row[7] = ""; row[8] = "90001";
var prize = full.SourceAdmission.Tables["prize"].Single(x => x.Id == 243).Cells.ToArray(); prize[0] = "90001"; prize[2] = "23";
File.WriteAllText(Path.Combine(configured, "task-content-overrides.json"), JsonSerializer.Serialize(new { schemaVersion = 1, classification = "NEW-reconstruction-content-not-original-GS", tables = new { main = new[] { row }, prize = new[] { prize } } }));
Denied(() => StarterStoryCatalog.LoadOrdinaryMobileProfile(configured), "mobile_starter_original_profile_overlay_unsupported", "ordinary explicitly refuses NEW overlay");
var configuredSchema3 = StarterStoryMobileV2Catalog.Load(configured, 2);
Check(configuredSchema3.Capability(250) == "" && configuredSchema3.Capability(261) == "", "schema3 accepts bounded NEW task and original261 together");
Check(configuredSchema3.Story.Definitions[250].SourceOrigin == "NEW-reconstruction-content-not-original-GS" && configuredSchema3.Story.Definitions[261].SourceOrigin == "original-gs-pinned", "NEW and original provenance stay distinct");
Check(configuredSchema3.Identity != schema3.Identity && configuredSchema3.Story.Definitions[250].Actions!.Finish.Single(x => x.Kind == StarterStoryActionKind.Experience).Amount == 23, "schema3 authenticates and consumes configured reward23");
Check(StarterStoryMobileCapability.Compile(configuredSchema3.Story.Definitions[261], out _) == "mobile_starter_source_identity", "overlay full source cannot be relabelled ordinary");

string corruptContract = Path.Combine(output, "corrupt-contract"); CopyTree(resources, corruptContract);
string contractFile = Path.Combine(corruptContract, "first-slice-source-contract.json"); byte[] bytes = File.ReadAllBytes(contractFile); bytes[0] ^= 1; File.WriteAllBytes(contractFile, bytes);
Denied(() => StarterStoryCatalog.LoadOrdinaryMobileProfile(corruptContract), "starter_source_hash", "ordinary corrupt contract pin rejected");
Denied(() => StarterStoryCatalog.Load(corruptContract), "starter_source_hash", "full corrupt contract pin rejected");
string corruptRaw = Path.Combine(output, "corrupt-original"); CopyTree(resources, corruptRaw);
string rawFile = Path.Combine(corruptRaw, "original/settings/gtask/gtask_main.txt"); bytes = File.ReadAllBytes(rawFile); bytes[0] ^= 1; File.WriteAllBytes(rawFile, bytes);
Denied(() => StarterStoryCatalog.LoadOrdinaryMobileProfile(corruptRaw), "starter_source_hash", "ordinary corrupt raw source pin rejected");
Denied(() => StarterStoryCatalog.Load(corruptRaw), "starter_source_hash", "full corrupt raw source pin rejected");
var assemblies = new[] { typeof(BusinessServer).Assembly, typeof(MobileTaskFlowContract).Assembly }.Select(a => new { name = a.GetName().Name, path = a.Location, sha256 = Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(a.Location))).ToLowerInvariant() }).ToArray();
File.WriteAllText(Path.Combine(output, "result.json"), JsonSerializer.Serialize(new { passed = true, assertions = checks, profileIsolationOnly = true, runtimeTcpNotInferred = true, assemblies }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"FINALPASS {checks}");
