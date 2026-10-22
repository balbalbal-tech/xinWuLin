using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.BusinessHost;
using Jianxia2.SourceMapDefinitions;

if (args.Length != 4) throw new ArgumentException("schema2-config maps-package navigation fresh-output");
string config = Path.GetFullPath(args[0]), pak = Path.GetFullPath(args[1]), navigation = Path.GetFullPath(args[2]), output = Path.GetFullPath(args[3]);
if (Directory.Exists(output)) throw new IOException("fresh output required");
Directory.CreateDirectory(output);
int checks = 0, rejected = 0;
void Check(bool valid, string label) { if (!valid) throw new Exception(label); checks++; Console.WriteLine("PASS " + label); }
var original = JsonNode.Parse(File.ReadAllText(config))!.AsObject();
string absentPak = Path.Combine(output, "not-created", "maps_s.pak"), absentNavigation = Path.Combine(output, "not-created", "navigation.json.gz");
void Reject(string name, Action<JsonObject> mutate, string expected)
{
    var variant = original.DeepClone().AsObject(); mutate(variant);
    string path = Path.Combine(output, name + ".json"); File.WriteAllText(path, variant.ToJsonString());
    try { _ = SourceWorldStartup.Load(path, absentPak, absentNavigation); throw new Exception(name + " accepted"); }
    catch (InvalidDataException error) when (error.Message == expected) { rejected++; Check(true, name + " rejects before missing PAK/navigation read"); }
    Check(!Directory.Exists(Path.GetDirectoryName(absentPak)), name + " no payload or save created");
}
Reject("old-schema", value => { value.Remove("launchSchemaVersion"); value.Remove("runtimeMapBinding"); }, "source_world_launch_schema2_binding_required");
Reject("schema-downgrade", value => value["launchSchemaVersion"] = 1, "source_world_launch_schema2_binding_required");
Reject("binding-omitted", value => value.Remove("runtimeMapBinding"), "source_world_launch_schema2_binding_required");
Reject("binding-null", value => value["runtimeMapBinding"] = null, "source_world_launch_schema2_binding_required");
Reject("relative-config", value => value["runtimeMapBinding"]!["configurationPath"] = "binding.json", "source_binding_absolute_input_required");
Reject("relative-definition-root", value => value["runtimeMapBinding"]!["definitionInputsRoot"] = "inputs", "source_binding_absolute_input_required");
Reject("wrong-binding-hash", value => value["runtimeMapBinding"]!["configurationSha256"] = new string('0', 64), "source_binding_configuration_sha256");
void MutatedBinding(JsonObject launch, string name, Action<JsonObject> mutate)
{
    var reference = launch["runtimeMapBinding"]!.AsObject();
    var binding = JsonNode.Parse(File.ReadAllText(reference["configurationPath"]!.GetValue<string>()))!.AsObject();
    mutate(binding);
    byte[] bytes = JsonSerializer.SerializeToUtf8Bytes(binding);
    string path = Path.Combine(output, name + "-binding.json"); File.WriteAllBytes(path, bytes);
    reference["configurationPath"] = path;
    reference["configurationSha256"] = Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
}
Reject("city-cannot-activate", value => MutatedBinding(value, "city", binding => binding["sourceDisplayBindingKey"] = "gs100-map25-identity"), "source_binding_projection_unknown");
Reject("other-map-rejected", value => MutatedBinding(value, "other", binding => binding["bindings"]![0]!["mobileMapId"] = 26), "source_binding_mobile_map_not_whitelisted");

var startup = SourceWorldStartup.Load(config, pak, navigation);
Check(startup.RuntimeMapBindings.Bindings.Count == 2, "exact two explicit bindings");
Check(startup.RuntimeMapBinding.SourceGsMapId == 105 && startup.RuntimeMapBinding.MobileMapId == 8 && startup.RuntimeMapBinding.ResourceMapId == 10008, "active source identity unchanged");
Check(startup.RuntimeMapBindings.IdentitySha256 == "c6a71b677747830c6283193cc914eadf2d5c61d67782840526e636014c887a82", "binding plan identity matches standalone compiler evidence");
Check(startup.RuntimeMapBindings.DefinitionPlanIdentitySha256 == "f2495470ad8562181f91a73e151835ddf6d5c55a4e37509405dc586b4d5768e0", "four definition input plan identity unchanged");
Check(startup.Plan.IdentitySha256 == "9744563b74c9ad6b32cca53c539eca9129119b029035dc76eaea6de49e05b5d0", "original source display plan unchanged");
Check(startup.Plan.Attempts.Count == 351 && startup.Plan.Anchors.Count == 138 && startup.Plan.FixedRecords.Count == 10, "original parsed inventory counts unchanged");
Check(startup.PublicContract.Templates.Length == 5, "original public template count unchanged");
Check(!startup.RuntimeMapBindings.ActivatesMaps && startup.RuntimeMapBindings.Bindings.All(binding => !binding.ActivatesMap && binding.ClientResourceClosure == SourceMapKnowledge.Unknown && binding.OriginalCoordinateProjection == SourceMapKnowledge.Unknown), "binding data does not promote unknown capabilities or activate maps");
var city = startup.RuntimeMapBindings.Bindings.Single(binding => binding.MobileMapId == 25);
Check(city.Admission == SourceRuntimeMapAdmission.IdentityOnly && city.SourceGsMapId == 100 && city.ResourceMapId == 10025, "city remains identity only");
try { _ = city.RequireDisplayProjection(); throw new Exception("city projection accepted"); }
catch (InvalidDataException error) when (error.Message == "source_binding_projection_unknown") { Check(true, "city projection remains unavailable"); }
Check(startup.Revalidate(pak, navigation).RuntimeMapBindings.IdentitySha256 == startup.RuntimeMapBindings.IdentitySha256, "actual startup revalidation retains binding identity");
File.WriteAllText(Path.Combine(output, "summary.json"), JsonSerializer.Serialize(new { status = "PASS", checks, rejected, openedHostListener = false, originalGsExecuted = false, clientRendering = "UNRUN" }, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS source runtime binding startup: {checks} checks, {rejected} rejection cases");
