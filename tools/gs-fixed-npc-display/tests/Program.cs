using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Candidates.FixedNpcDisplay;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared.SourceWorld.FixedNpcs;

if (args.Length != 1) throw new ArgumentException("Usage: FixedNpcDisplay.Tests <recovered-slice-root>");
string root = Path.GetFullPath(args[0]); int checks = 0, rejections = 0, blockedChecks = 0;
void Check(bool value, string label) { if (!value) throw new Exception("FAIL " + label); checks++; Console.WriteLine("PASS " + label); }
void Reject(Action action, string label)
{
    try { action(); } catch (Exception e) when (e is ArgumentException or InvalidDataException or NotSupportedException)
    { checks++; rejections++; Console.WriteLine("PASS REJECT " + label + " : " + e.Message); return; }
    throw new Exception("FAIL accepted " + label);
}
byte[] ReadFixture(JsonElement pin)
{
    byte[] bytes = File.ReadAllBytes(Path.Combine(root, pin.GetProperty("file").GetString()!));
    if (!pin.TryGetProperty("gzip", out var gzip) || !gzip.GetBoolean()) return bytes;
    using var zip = new GZipStream(new MemoryStream(bytes), CompressionMode.Decompress); using var output = new MemoryStream(); zip.CopyTo(output); return output.ToArray();
}
using var manifest = JsonDocument.Parse(File.ReadAllBytes(Path.Combine(root, "fixtures/source-inputs.json")));
var files = manifest.RootElement.GetProperty("pins").EnumerateArray().ToDictionary(x => x.GetProperty("path").GetString()!, ReadFixture, StringComparer.Ordinal);
var mount = new Recovered_GsFileSource([], files.Select(x => new Recovered_LooseMemoryFile(SourceFixedNpcBytes.Gbk.GetBytes(x.Key), x.Value, "restored-original-fixed-npc-fixture")));
var catalog = New_GsSpawnCatalogReader.Read(mount, 100, SourceFixedNpcPlanner.PinnedRevisionSha1);
var source = SourceFixedNpcPlanner.Compile(catalog, files);
Check(source.IdentitySha256 == "0c19614f13832d91661d0608b4c7dc33a294e471e41ed3100d34d8ce35f11c4b", "actual restored source plan matches the reviewed seed identity");
Check(source.Seeds.Count == 38 && source.Templates.Count == 20, "actual restored 38 fixed records / 20 templates");
var unavailable = FixedNpcDisplayEvidenceCatalog.UnavailableAfterReset();
Check(unavailable.Kind == FixedNpcDisplayEvidenceKind.Unavailable && unavailable.Descriptors.Count == 0, "real resource evidence is unavailable, not guessed or filled with synthetic entries");
Check(typeof(FixedNpcDisplayEvidenceCatalog).GetConstructors().Length == 0 && typeof(FixedNpcVisualEvidence).GetConstructors().Length == 0, "no public arbitrary evidence constructor");
var noFiles = new Dictionary<string, byte[]>(StringComparer.Ordinal);
var real = FixedNpcDisplayPlanner.Plan(source, unavailable, new([]), noFiles);
Check(real.BlockedCount == 38 && real.RealDisplayReadyCount == 0 && real.SyntheticValidationCompleteCount == 0, "restored real plan reports 38 blocked, zero real-ready");
Check(real.EvidenceKind == FixedNpcDisplayEvidenceKind.Unavailable && !real.RuntimeAdmissionAllowed, "unavailable evidence cannot grant admission");
foreach (var item in real.Instances)
{
    Check(ReferenceEquals(item.Source, source.Seeds.Single(x => x.IdentitySha256 == item.Source.IdentitySha256)), "immutable original instance identity retained");
    Check(item.InstanceDisplayName == item.Source.InstanceDisplayName && item.SourceTemplateKey == item.Source.Template.SourceTemplateKey, "instance name and template key remain separate");
    Check(item.SourceKind == 6 && item.InitialLevelWordAssignment == 0, "Kind6 level0 never converted into Kind0/level1");
    Check(item.InitialBaseHpAssignment == 1 && item.InitialMaxHpSetterInput == 1 && item.InitialCurrentHpSetterInput == 1 && item.FutureVitalsKnowledge.StartsWith("Unknown", StringComparison.Ordinal), "initial HP1 evidence is not claimed live or future health");
    Check(item.NativeDirection is null && item.NativeX == item.Source.NativeX && item.NativeY == item.Source.NativeY, "native signed XY and unknown direction unchanged");
    Check(item.RequestedScript == item.Source.RequestedScript && !item.Capabilities.ScriptExecution, "script remains requested source text without execution");
    Check(!item.RealDisplayEvidenceComplete && !item.RuntimeAdmissionAllowed && item.RuntimeUid is null && item.SelectedClientEntry is null, "no selected client entry, runtime UID or real admission");
    Check(item.Status == FixedNpcDisplayStatus.Blocked && item.Blockers.Contains("real_visual_evidence_unavailable") && item.Blockers.Contains("explicit_new_mapping_missing"), "two explicit blockers instead of fake fallback");
}
var pawn = source.Seeds.Where(x => x.Template.SourceTemplateKey == "中原当铺老板").ToArray();
Check(pawn.Length == 5 && pawn.Select(x => x.InstanceDisplayName).Distinct().Count() == 5 && pawn.Select(x => x.RequestedScript).Distinct().Count() == 5, "five pawnshop names/scripts remain separate");
Check(pawn.Select(x => x.Template.IdentitySha256).Distinct().Count() == 1, "five instances keep one source template");

// Synthetic minimal parser fixtures only: no original art, historical mapping or actual renderer claim.
const string assetRoot = "res://assets/characters/";
var bytesByPath = new Dictionary<string, byte[]>(StringComparer.Ordinal);
FixedNpcResourcePin Pin(string path) => new(path, FixedNpcDisplayBytes.GitBlob(bytesByPath[path]), bytesByPath[path].Length);
FixedNpcVisualEvidence Visual(string id, bool prop = false, bool completeProp = true, bool completeBody = true, bool knownRequirements = true, int meshes = 1, int textures = 1)
{
    string resource = "SYNTHETIC_" + id, scene = assetRoot + resource + ".gltf", buffer = assetRoot + resource + ".bin";
    bytesByPath[buffer] = [1, 2, 3, 4]; var imageUris = Enumerable.Range(0, textures).Select(i => "textures/" + resource + "_" + i + ".png").ToArray();
    foreach (string uri in imageUris) bytesByPath[assetRoot + uri] = [5, 6, 7];
    bytesByPath[scene] = JsonSerializer.SerializeToUtf8Bytes(new { asset = new { version = "2.0" }, buffers = new[] { new { uri = resource + ".bin", byteLength = 4 } }, images = imageUris.Select(uri => new { uri }),
        meshes = Enumerable.Range(0, meshes).Select(i => new { synthetic = i }), materials = Enumerable.Range(0, textures).Select(i => new { synthetic = i }), skins = new[] { new { synthetic = true } }, animations = new[] { new { name = "idle" } } });
    FixedNpcAttachmentEvidence[] required = [];
    if (prop)
    {
        string path = assetRoot + "SYNTHETIC_prop.bin"; bytesByPath[path] = [8, 9];
        required = [completeProp ? new(1, "right", "SYNTHETIC_ROOT/hand", "SYNTHETIC identity transform only", new string('a', 64), [Pin(path)]) : new(1, "right")];
    }
    return new("SYNTHETIC-" + id, 1, 1, resource, scene, meshes, textures, 1,
        new[] { Pin(scene), Pin(buffer) }.Concat(imageUris.Select(uri => Pin(assetRoot + uri))).ToArray(), ["idle"], required, completeBody, knownRequirements);
}
var one = Visual("one"); var two = Visual("two", prop: true, meshes: 2, textures: 2);
var synthetic = new FixedNpcDisplayEvidenceCatalog([one, two]);
var placement = new NewFixedNpcPlacement("NEW-synthetic-placement", "Synthetic renderer-space values, not recovered native coordinates", -12, 3, 45, 90, 1);
FixedNpcVisualMapping Map(SourceFixedNpcSeed seed, string descriptor) => new(seed.OriginIdentitySha256, seed.Template.IdentitySha256, descriptor, "NEW-synthetic-test", "Explicit test selection only", placement);
var mappings = source.Seeds.Select(x => Map(x, one.DescriptorId)).ToArray();
var complete = FixedNpcDisplayPlanner.Plan(source, synthetic, new(mappings), bytesByPath);
Check(complete.EvidenceKind == FixedNpcDisplayEvidenceKind.SyntheticOnly && complete.SyntheticValidationCompleteCount == 38 && complete.RealDisplayReadyCount == 0, "synthetic complete path is labeled synthetic and never yields real-ready");
Check(complete.Instances.All(x => x.Status == FixedNpcDisplayStatus.SyntheticValidationComplete && !x.RealDisplayEvidenceComplete && !x.RuntimeAdmissionAllowed), "each synthetic result retains its non-real status");
Check(complete.Instances.All(x => x.NativeDirection is null && x.ExplicitNewMapping!.Placement!.HeadingDegrees == 90 && x.NativeX == x.Source.NativeX), "NEW heading/placement do not replace original direction or XY");
var variantMappings = pawn.Select((x, i) => Map(x, i % 2 == 0 ? one.DescriptorId : two.DescriptorId)).ToArray();
var variants = FixedNpcDisplayPlanner.Plan(source, synthetic, new(variantMappings), bytesByPath);
Check(variants.SyntheticValidationCompleteCount == 5 && variants.Templates.Count == 20 && variants.Instances.Where(x => x.DiagnosticVisual is not null).Select(x => x.DiagnosticVisual!.DescriptorId).Distinct().Count() == 2, "same source template supports independent explicit instance visual variants");
Check(variants.Instances.Where(x => x.DiagnosticVisual is not null).Select(x => x.InstanceDisplayName).Distinct().Count() == 5, "visual variants do not overwrite names");
Check(variants.Instances.Any(x => x.DiagnosticVisual?.BodyFiles.Count == 4 && x.DiagnosticVisual.RequiredAttachments.Count == 1), "multi-mesh and multi-texture plus external prop handled distinctly");
var first = mappings[0];
FixedNpcDisplayInstance Probe(FixedNpcVisualMapping map, Dictionary<string, byte[]>? resources = null, FixedNpcDisplayEvidenceCatalog? evidence = null) => FixedNpcDisplayPlanner.Plan(source, evidence ?? synthetic, new([map]), resources ?? bytesByPath).Instances.Single(x => x.Source.OriginIdentitySha256 == map.OriginIdentitySha256);
void Block(FixedNpcDisplayInstance item, string reason, string label)
{ Check(item.Status == FixedNpcDisplayStatus.Blocked && item.Blockers.Contains(reason) && !item.RealDisplayEvidenceComplete && !item.RuntimeAdmissionAllowed, label); blockedChecks++; }
Block(Probe(first, evidence: unavailable), "real_visual_evidence_unavailable", "real Unavailable cannot consume synthetic descriptor IDs and bytes");
Block(Probe(first with { Placement = null }), "explicit_new_placement_and_heading_missing", "missing NEW heading/placement has no fallback");
Block(Probe(first with { DescriptorId = "missing" }), "evidence_descriptor_missing", "unknown descriptor cannot choose another body");
foreach (var (p, code) in new[] { (placement with { HeadingDegrees = double.NaN }, "new_placement_nonfinite"), (placement with { X = double.PositiveInfinity }, "new_placement_nonfinite"),
    (placement with { ModelScale = 0 }, "new_scale_bounds"), (placement with { ModelScale = 101 }, "new_scale_bounds"),
    (placement with { HeadingDegrees = -1 }, "new_heading_bounds"), (placement with { HeadingDegrees = 360 }, "new_heading_bounds"),
    (placement with { X = 1000001 }, "new_placement_bounds"), (placement with { PolicyId = "historical" }, "new_placement_policy_invalid"),
    (placement with { Rationale = "" }, "new_placement_policy_invalid"), (placement with { Rationale = "\ud800" }, "new_placement_policy_invalid") })
    Block(Probe(first with { Placement = p }), code, "placement validation " + code);
foreach (var pin in one.BodyFiles)
{
    var absent = bytesByPath.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal); absent.Remove(pin.Path);
    Block(Probe(first, absent), "resource_missing:" + pin.Path, "missing body dependency");
    var corrupt = bytesByPath.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal); corrupt[pin.Path][0] ^= 1;
    Block(Probe(first, corrupt), "resource_pin_mismatch:" + pin.Path, "corrupt body dependency");
}
var missingAttachment = Visual("missing_attachment", prop: true, completeProp: false);
Block(Probe(first with { DescriptorId = missingAttachment.DescriptorId }, evidence: new([missingAttachment])), "attachment_binding_incomplete:right:1", "attachment presence is not socket/transform evidence");
var missingBody = Visual("missing_body", completeBody: false);
Block(Probe(first with { DescriptorId = missingBody.DescriptorId }, evidence: new([missingBody])), "body_evidence_incomplete", "matching bytes do not replace absent body evidence");
var unknownAttachments = Visual("unknown_attachments", knownRequirements: false);
Block(Probe(first with { DescriptorId = unknownAttachments.DescriptorId }, evidence: new([unknownAttachments])), "attachment_requirements_unknown", "unknown attachment requirements are not treated as none");
var missingPropBytes = bytesByPath.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal); missingPropBytes.Remove(assetRoot + "SYNTHETIC_prop.bin");
Block(Probe(first with { DescriptorId = two.DescriptorId }, missingPropBytes), "resource_missing:" + assetRoot + "SYNTHETIC_prop.bin", "complete attachment metadata still requires the matching bytes");

void SceneCase(string label, Func<byte[], byte[]> mutate, string blocker)
{
    var visual = Visual("scene_" + label); bytesByPath[visual.Scene] = mutate(bytesByPath[visual.Scene]);
    var pins = visual.BodyFiles.Select(x => x.Path == visual.Scene ? Pin(x.Path) : x).ToArray();
    var repinned = new FixedNpcVisualEvidence(visual.DescriptorId, 1, 1, visual.ResourceName, visual.Scene, 1, 1, 1, pins, ["idle"], []);
    Block(Probe(first with { DescriptorId = visual.DescriptorId }, evidence: new([repinned])), blocker, "repinned SYNTHETIC scene structural validation " + label);
}
byte[] Edit(byte[] bytes, Action<JsonObject> action) { var node = JsonNode.Parse(bytes)!.AsObject(); action(node); return Encoding.UTF8.GetBytes(node.ToJsonString()); }
SceneCase("length", b => Edit(b, j => j["buffers"]![0]!["byteLength"] = 5), "scene_buffer_length");
SceneCase("traversal", b => Edit(b, j => j["buffers"]![0]!["uri"] = "../escape.bin"), "scene_structure_invalid");
SceneCase("remote", b => Edit(b, j => j["buffers"]![0]!["uri"] = "https://invalid.example/model.bin"), "scene_structure_invalid");
SceneCase("texture_extra", b => Edit(b, j => j["images"]!.AsArray().Add(new JsonObject { ["uri"] = "textures/unpinned.png" })), "scene_dependency_closure");
SceneCase("empty_meshes", b => Edit(b, j => j["meshes"] = new JsonArray()), "scene_shape");
SceneCase("wrong_animation", b => Edit(b, j => j["animations"]![0]!["name"] = "attack"), "scene_animation_set");
SceneCase("duplicate_animation", b => Edit(b, j => j["animations"]!.AsArray().Add(new JsonObject { ["name"] = "idle" })), "scene_animation_set");
SceneCase("no_animation", b => Edit(b, j => j.Remove("animations")), "scene_structure_invalid");
SceneCase("duplicate_member", b => Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(b).Replace("\"asset\":", "\"asset\":{},\"asset\":", StringComparison.Ordinal)), "scene_structure_invalid");
SceneCase("not_json", _ => Encoding.UTF8.GetBytes("SYNTHETIC malformed JSON"), "scene_structure_invalid");
Reject(() => FixedNpcDisplayPlanner.Plan(source, synthetic, new([first, first]), bytesByPath), "duplicate source mapping");
Reject(() => Probe(first with { OriginIdentitySha256 = new string('0', 64) }), "unknown source origin");
Reject(() => Probe(first with { SourceTemplateIdentitySha256 = new string('0', 64) }), "cross-template identity");
Reject(() => Probe(first with { PolicyId = "recovered-historical" }), "mapping must explicitly be NEW");
Reject(() => Probe(first with { Rationale = "" }), "mapping rationale required");
Reject(() => Probe(first with { Rationale = "\ud800" }), "invalid Unicode rationale");
Reject(() => FixedNpcDisplayPlanner.Plan(source, synthetic, new(Enumerable.Repeat(first, 65).ToArray()), bytesByPath), "mapping bound");
Reject(() => Probe(first, new() { [assetRoot + "../escape.bin"] = [1] }), "input path traversal");
Reject(() => Probe(first, new() { ["https://invalid.example/model.bin"] = [1] }), "input remote path");
Reject(() => Probe(first, new() { [assetRoot + "oversize.bin"] = new byte[FixedNpcDisplayPlanner.MaximumFileBytes + 1] }), "per-file byte bound");
Reject(() => new FixedNpcDisplayEvidenceCatalog([one, one]), "duplicate evidence descriptor");
FixedNpcVisualEvidence VisualWith(FixedNpcResourcePin[] pins, string[] animations, FixedNpcAttachmentEvidence[] attachments) =>
    new(one.DescriptorId, 1, 1, one.ResourceName, one.Scene, 1, 1, 1, pins, animations, attachments);
Reject(() => VisualWith(Enumerable.Repeat(one.BodyFiles[0], 33).ToArray(), ["idle"], []), "body pin bound before snapshot and catalog serialization");
Reject(() => new FixedNpcAttachmentEvidence(1, "right", files: Enumerable.Repeat(one.BodyFiles[0], 33).ToArray()), "attachment pin bound before snapshot and serialization");
Reject(() => new FixedNpcAttachmentEvidence(1, "right", files: [one.BodyFiles[0], one.BodyFiles[0]]), "duplicate attachment pins cannot multiply hash work");
Reject(() => VisualWith([one.BodyFiles[0], one.BodyFiles[0]], ["idle"], []), "duplicate body pins rejected before work");
Reject(() => VisualWith(one.BodyFiles.ToArray(), Enumerable.Repeat("idle", 33).ToArray(), []), "animation collection bound before serialization");
Reject(() => VisualWith(one.BodyFiles.ToArray(), ["idle"], Enumerable.Repeat(two.RequiredAttachments[0], 3).ToArray()), "attachment collection bound before serialization");
Reject(() => new FixedNpcAttachmentEvidence(1, "right", new string('s', 161)), "socket text budget before serialization");
Reject(() => new FixedNpcAttachmentEvidence(1, "right", transformEvidence: new string('t', 2049)), "transform evidence text budget before serialization");
foreach (string invalid in new[] { " ", "\0", "\ud800" })
{
    foreach (bool badSocket in new[] { true, false })
    {
        var attachment = new FixedNpcAttachmentEvidence(1, "right", badSocket ? invalid : "SYNTHETIC_hand",
            badSocket ? "SYNTHETIC_transform" : invalid, new string('a', 64), two.RequiredAttachments[0].Files.ToArray());
        var visual = VisualWith(one.BodyFiles.ToArray(), ["idle"], [attachment]);
        Block(Probe(first, evidence: new([visual])), "attachment_binding_incomplete:right:1", "invalid binding text cannot be synthetic-complete");
    }
}
Reject(() => ((IList<FixedNpcDisplayInstance>)complete.Instances)[0] = complete.Instances[1], "immutable output instances");
Reject(() => ((IList<string>)real.Instances[0].Blockers)[0] = "", "immutable blocker list");
Reject(() => ((IList<FixedNpcResourcePin>)one.BodyFiles)[0] = new("bad", "bad", null), "immutable evidence file pins");
Reject(() => ((IList<FixedNpcVisualEvidence>)synthetic.Descriptors)[0] = two, "immutable evidence descriptors");
var reordered = FixedNpcDisplayPlanner.Plan(source, new([two, one]), new(mappings.Reverse().ToArray()), bytesByPath.Reverse().ToDictionary(x => x.Key, x => x.Value, StringComparer.Ordinal));
Check(reordered.IdentitySha256 == complete.IdentitySha256, "determinism across mapping/resource/evidence order");
string before = complete.IdentitySha256; mappings[0] = first with { DescriptorId = "changed" }; foreach (var b in bytesByPath.Values) Array.Fill(b, (byte)0);
Check(complete.IdentitySha256 == before && complete.Instances[0].ExplicitNewMapping!.DescriptorId == first.DescriptorId && complete.SyntheticValidationCompleteCount == 38, "post-plan input mutation cannot alter immutable result");
Check(source.SelectedClientEntry is null && source.Seeds.All(x => x.SelectedClientEntry is null) && source.Templates.All(x => x.SelectedClientEntry is null), "source selections never mutated");
Check(typeof(FixedNpcDisplayPlanner).Assembly.GetReferencedAssemblies().All(x => x.Name is not "Jianxia2.Shared" and not "Jianxia2.Client" and not "GodotSharp" and not "Jianxia2.BusinessHost"), "no live Shared, wire, Godot or host assembly dependency");
foreach (var plan in new[] { real, complete, variants })
    Check(typeof(SourceFixedNpcCapabilities).GetProperties().All(p => (bool)p.GetValue(plan.Capabilities)! == false) && plan.RealDisplayReadyCount == 0 && !plan.RuntimeAdmissionAllowed, "all eleven capabilities and real admission closed for " + plan.EvidenceKind);

Directory.CreateDirectory(Path.Combine(root, "evidence"));
File.WriteAllText(Path.Combine(root, "evidence/real-plan-summary.json"), JsonSerializer.Serialize(new {
    real.ContractVersion, real.Scope, real.IdentitySha256, evidenceKind = real.EvidenceKind.ToString(), real.EvidenceProfile,
    templates = real.Templates.Count, instances = real.Instances.Count, real.BlockedCount, real.SyntheticValidationCompleteCount, real.RealDisplayReadyCount,
    real.RealEvidenceBlocker, real.RuntimeGate,
    records = real.Instances.Select(x => new { x.Source.OriginIdentitySha256, x.SourceTemplateKey, x.InstanceDisplayName, x.SourceKind,
        x.InitialLevelWordAssignment, x.InitialBaseHpAssignment, x.InitialMaxHpSetterInput, x.InitialCurrentHpSetterInput, x.NativeX, x.NativeY, x.NativeDirection,
        x.SelectedClientEntry, x.RuntimeUid, x.RealDisplayEvidenceComplete, x.RuntimeAdmissionAllowed, status = x.Status.ToString(), x.Blockers })
}, new JsonSerializerOptions { WriteIndented = true }));
File.WriteAllText(Path.Combine(root, "evidence/test-result.json"), JsonSerializer.Serialize(new {
    status = "PASS_RECOVERED_PURE_PLANNER_REAL_EVIDENCE_UNAVAILABLE", checks, rejections, blockedChecks,
    actualSeedInstances = 38, actualSeedTemplates = 20, realEvidence = "Unavailable", realReady = 0, realBlocked = 38,
    syntheticValidationComplete = 38, syntheticNeverGrantsRealAdmission = true, sourcePlanIdentity = source.IdentitySha256,
    runtimeActivated = false, scriptsExecuted = false, originalModelsCopied = false, gitRun = false, godotRun = false
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS TOTAL {checks} checks / {rejections} exception rejections / {blockedChecks} blocker assertions; real evidence unavailable; real-ready=0; real-blocked=38; synthetic-only=38.");
