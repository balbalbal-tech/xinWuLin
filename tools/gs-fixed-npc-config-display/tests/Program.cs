using System.IO.Compression;
using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Jianxia2.Candidates.FixedNpcDisplay;
using Jianxia2.Server.GS.Files;
using Jianxia2.Server.GS.SourceSpawnCatalog;
using Jianxia2.Shared.SourceWorld.FixedNpcs;

if (args.Length != 3) throw new ArgumentException("Usage: FixedNpcDisplay.Tests <slice-root> <trusted-manifest-sha256> <trusted-profile-id>");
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

// One reviewed REAL body, not original worlddb recovery or runtime admission.
string evidenceRoot = Path.GetFullPath(Path.Combine(root, "../fixed-npc-real-evidence"));
byte[] reviewedManifestBytes = File.ReadAllBytes(Path.Combine(root,"configuration/selected-body-profiles.v1.json"));
var trustedManifestIdentity = new ReviewedManifestIdentity(args[1],args[2]);
var parsedProfile = ReviewedSelectedBodyProfile.Parse(trustedManifestIdentity,reviewedManifestBytes);
var realSources = parsedProfile.SourcePins.ToDictionary(p => p.Key,
    p => File.ReadAllBytes(Path.Combine(evidenceRoot, p.Repository.EndsWith("jianxia2", StringComparison.Ordinal) ? "unity-source" : "xin-source", p.Path)), StringComparer.Ordinal);
FixedNpcDisplayEvidenceCatalog VerifyRealSources(IReadOnlyDictionary<string,byte[]> inputs) => FixedNpcDisplayEvidenceCatalog.FromVerifiedSelectedBodySources(parsedProfile,inputs);
var realBodyCatalog = VerifyRealSources(realSources);
var realBodyVisual = realBodyCatalog.Descriptors.Single();
var realBodyFiles = realBodyVisual.BodyFiles.ToDictionary(p => p.Path,
    p => realSources["xin/client/" + p.Path["res://".Length..]].ToArray(), StringComparer.Ordinal);
var selectedSeed = source.Seeds.Single(x => x.OriginIdentitySha256 == parsedProfile.ConfiguredMappings.Single().OriginIdentitySha256);
var realMapping = realBodyCatalog.ConfiguredMappings.Single();
var realPlacement = realMapping.Placement!;
FixedNpcDisplayPlan RealBodyPlan(FixedNpcVisualMapping? mapping = null, Dictionary<string, byte[]>? files = null)
    => FixedNpcDisplayPlanner.Plan(source, realBodyCatalog, new([mapping ?? realMapping]), files ?? realBodyFiles);
var realSelected = RealBodyPlan(); var selected = realSelected.Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256);
Check(realBodyCatalog.Kind == FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly && realBodyCatalog.VerifiedSourceWitnesses.Count == 31, "all 31 original source files produce a distinct verified body-only catalog");
Check(realSelected.RealSelectedBodyValidatedCount == 1 && realSelected.BlockedCount == 37 && realSelected.SyntheticValidationCompleteCount == 0 && realSelected.RealDisplayReadyCount == 0, "only one selected real origin passes body validation; other 37 stay blocked; zero runtime ready");
Check(selected.Status == FixedNpcDisplayStatus.RealSelectedBodyValidated && selected.SelectedBodyValidationComplete && !selected.RealDisplayEvidenceComplete && !selected.RuntimeAdmissionAllowed, "selected body success is distinct from complete historical NPC or runtime admission");
Check(!selected.OriginalWorldDbReverified && !selected.FullPrefabAnimationCollectionComplete && !selected.HistoricalAttachmentCompletenessKnown && !realBodyCatalog.OriginalWorldDbReverified && !realBodyCatalog.FullPrefabAnimationCollectionComplete, "two real evidence gaps and historical attachment uncertainty remain visible");
Check(selected.DiagnosticVisual!.AttachmentPolicyId == "NEW-selected-original-body-only-v1" && selected.DiagnosticVisual.RequiredAttachments.Count == 0, "empty attachment list is explicit NEW policy, not recovered worlddb absence");
Check(selected.SourceTemplateKey == "中原药店掌柜" && selected.InstanceDisplayName == "药店老板" && selected.NativeX == 46080 && selected.NativeY == 93959 && selected.NativeDirection is null, "real mapping preserves source template/instance separation and native position/Unknown direction");
Check(selected.SourceKind == 6 && selected.InitialLevelWordAssignment == 0 && selected.InitialBaseHpAssignment == 1 && selected.InitialMaxHpSetterInput == 1 && selected.InitialCurrentHpSetterInput == 1, "real body never imports mobile prototype level80 or Kind0 invariants");
Check(selected.ExplicitNewMapping!.Placement == realPlacement && selected.SelectedClientEntry is null && selected.RuntimeUid is null && !selected.Capabilities.ScriptExecution, "NEW fixture values never become source values, client entry, UID or script execution");
Check(realBodyVisual.PrototypeId == 1439 && realBodyVisual.ModelId == 4116 && realBodyVisual.Animations.SequenceEqual(["idle"]), "derived mobile IDs remain informational and only verified idle is exposed");
var sameTemplateOther = source.Seeds.Single(x => x.Template.IdentitySha256 == selectedSeed.Template.IdentitySha256 && x.OriginIdentitySha256 != selectedSeed.OriginIdentitySha256);
Check(realSelected.Instances.Single(x => x.Source.OriginIdentitySha256 == sameTemplateOther.OriginIdentitySha256).Status == FixedNpcDisplayStatus.Blocked, "same template's other instance remains blocked");
Reject(() => RealBodyPlan(realMapping with { OriginIdentitySha256 = sameTemplateOther.OriginIdentitySha256 }), "a different origin of the SAME template cannot inherit reviewed real selection");
Reject(() => RealBodyPlan(realMapping with { SourceTemplateIdentitySha256 = new string('0',64) }), "real mapping refuses mismatched template identity");
foreach (var pin in parsedProfile.SourcePins)
{
    var missing = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal); missing.Remove(pin.Key);
    Reject(() => VerifyRealSources(missing), "missing original source witness " + pin.Key);
    var changed = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal); changed[pin.Key] = changed[pin.Key].ToArray(); changed[pin.Key][0] ^= 1;
    Reject(() => VerifyRealSources(changed), "changed original source witness " + pin.Key);
}
var extraSource = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal) { ["xin/unreviewed.asset"] = [1] };
Reject(() => VerifyRealSources(extraSource), "extra source cannot widen the reviewed profile");
var replacedSource = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal); var sourceFirst = parsedProfile.SourcePins[0]; replacedSource.Remove(sourceFirst.Key); replacedSource["unity/../unreviewed"] = [1];
Reject(() => VerifyRealSources(replacedSource), "source path replacement cannot impersonate expected file set");
var nullSource = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal) { [sourceFirst.Key] = null! };
Reject(() => VerifyRealSources(nullSource), "null real source bytes");
var shortSource = new Dictionary<string, byte[]>(realSources, StringComparer.Ordinal) { [sourceFirst.Key] = [1] };
Reject(() => VerifyRealSources(shortSource), "wrong real source byte length");
Reject(() => VerifyRealSources(null!), "null real source dictionary");
foreach (var pin in realBodyVisual.BodyFiles)
{
    var missing = realBodyFiles.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal); missing.Remove(pin.Path);
    Block(RealBodyPlan(files:missing).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "resource_missing:" + pin.Path, "missing real glTF/bin/PNG cannot pass selected-body validation");
    var corrupt = realBodyFiles.ToDictionary(x => x.Key, x => x.Value.ToArray(), StringComparer.Ordinal); corrupt[pin.Path][0] ^= 1;
    Block(RealBodyPlan(files:corrupt).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "resource_pin_mismatch:" + pin.Path, "changed real glTF/bin/PNG cannot pass selected-body validation");
}
foreach (var replacement in new[] { realPlacement with { X = 1 }, realPlacement with { Y = 1 }, realPlacement with { Z = 1 },
    realPlacement with { HeadingDegrees = 180 }, realPlacement with { ModelScale = 2 }, realPlacement with { PolicyId = "NEW-unreviewed-placement" } })
    Block(RealBodyPlan(realMapping with { Placement = replacement }).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "real_selected_fixture_policy_mismatch", "real first slice stays within exact approved fixture policy");
Block(RealBodyPlan(realMapping with { PolicyId = "NEW-undeclared-attachment-policy" }).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "real_selected_fixture_policy_mismatch", "NEW prefix alone is not the reviewed explicit body-only mapping");
Block(RealBodyPlan(realMapping with { DescriptorId = "other-original-model" }).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "evidence_descriptor_missing", "no unreviewed body substitution");
var realWithoutMappings = FixedNpcDisplayPlanner.Plan(source, realBodyCatalog, new([]), realBodyFiles);
var extraBodyResource = new Dictionary<string, byte[]>(realBodyFiles, StringComparer.Ordinal) { [assetRoot + "unreviewed_hand_prop.bin"] = [1] };
Block(RealBodyPlan(files:extraBodyResource).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "real_unselected_resource_present", "undeclared extra hand prop is not silently accepted as body-only");
Block(RealBodyPlan(realMapping with { Placement = null }).Instances.Single(x => x.Source.OriginIdentitySha256 == selectedSeed.OriginIdentitySha256), "explicit_new_placement_and_heading_missing", "real source direction Unknown never produces an implicit facing");
Check(realWithoutMappings.RealSelectedBodyValidatedCount == 0 && realWithoutMappings.BlockedCount == 38, "real source pack never auto-selects matching names or templates");
var realBytesAsSynthetic = FixedNpcDisplayPlanner.Plan(source, new([realBodyVisual]), new([realMapping]), realBodyFiles);
Check(realBytesAsSynthetic.EvidenceKind == FixedNpcDisplayEvidenceKind.SyntheticOnly && realBytesAsSynthetic.SyntheticValidationCompleteCount == 1 && realBytesAsSynthetic.RealSelectedBodyValidatedCount == 0, "even real body bytes through synthetic constructor cannot become real verified status");
Reject(() => ((IList<FixedNpcSourceWitnessPin>)realBodyCatalog.VerifiedSourceWitnesses)[0] = sourceFirst, "verified source pins are immutable");
Reject(() => ((IList<FixedNpcSourceWitnessPin>)parsedProfile.SourcePins)[0] = sourceFirst, "parsed source profile is immutable");
Reject(() => ((IList<string>)realBodyCatalog.AllowedSourceOrigins)[0] = sameTemplateOther.OriginIdentitySha256, "reviewed source origin allowlist is immutable");
var realOrder = VerifyRealSources(realSources.Reverse().ToDictionary(x=>x.Key,x=>x.Value,StringComparer.Ordinal));
var realOrderedPlan = FixedNpcDisplayPlanner.Plan(source,realOrder,new([realMapping]),realBodyFiles.Reverse().ToDictionary(x=>x.Key,x=>x.Value,StringComparer.Ordinal));
Check(realOrderedPlan.IdentitySha256 == realSelected.IdentitySha256, "real proof and plan identities are independent of source/resource dictionary order");
// Test-only deployment identities below are deliberately independent arguments. They are not release
// approval, do not alter the frozen deployment pin, and cannot grant runtime admission.
var manifestNode = JsonNode.Parse(reviewedManifestBytes)!;
JsonNode ProfileNode(JsonNode n) => n["profiles"]![0]!;
JsonNode DescriptorNode(JsonNode n) => ProfileNode(n)["descriptors"]![0]!;
JsonNode MappingNode(JsonNode n) => ProfileNode(n)["mappings"]![0]!;
byte[] TestManifestBytes(Action<JsonNode> change)
{
    var n = manifestNode.DeepClone(); change(n); return JsonSerializer.SerializeToUtf8Bytes(n);
}
ReviewedSelectedBodyProfile ParseTestBytes(byte[] bytes, string? id = null) => ReviewedSelectedBodyProfile.Parse(
    new(FixedNpcDisplayBytes.Sha(bytes),id ?? trustedManifestIdentity.ProfileId),bytes);
void RejectManifest(Action<JsonNode> change,string label) => Reject(() => ParseTestBytes(TestManifestBytes(change)),"strict manifest: "+label);
Reject(() => ReviewedSelectedBodyProfile.Parse(null!,reviewedManifestBytes),"null trusted deployment identity");
Reject(() => ReviewedSelectedBodyProfile.Parse(trustedManifestIdentity with { ManifestSha256 = new string('0',64) },reviewedManifestBytes),"external release pin mismatch");
Reject(() => ReviewedSelectedBodyProfile.Parse(trustedManifestIdentity with { ProfileId = "NEW-not-present" },reviewedManifestBytes),"external selected profile absent");
Reject(() => ReviewedSelectedBodyProfile.Parse(trustedManifestIdentity with { ManifestSha256 = "self-certified" },reviewedManifestBytes),"malformed external pin");
Reject(() => ParseTestBytes([]),"empty manifest");
Reject(() => ParseTestBytes(new byte[ReviewedSelectedBodyProfile.MaximumManifestBytes+1]),"manifest byte budget");
Reject(() => ParseTestBytes(Encoding.UTF8.GetBytes("{")),"truncated JSON");
Reject(() => ParseTestBytes(Encoding.UTF8.GetBytes("/* comment */"+Encoding.UTF8.GetString(reviewedManifestBytes))),"JSON comments disabled");
Reject(() => ParseTestBytes(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(reviewedManifestBytes).Insert(1,"\"scope\":\"SelectedBodyOnlyOffline\","))),"duplicate root key");
Reject(() => ParseTestBytes(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(reviewedManifestBytes).Replace("\"SelectedBodyOnlyOffline\"","\"SelectedBodyOnlyOffline\",",StringComparison.Ordinal))),"trailing comma disabled");
Reject(() => ParseTestBytes(Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(reviewedManifestBytes).Replace("\"id\":", "\"id\":\"NEW-duplicate\",\"id\":", StringComparison.Ordinal))),"duplicate nested keys");
RejectManifest(n=>n["selfSha256"]=trustedManifestIdentity.ManifestSha256,"self-certifying field is not trusted");
RejectManifest(n=>n["schemaVersion"]="v0","unsupported schema");
RejectManifest(n=>n["scope"]="RuntimeReady","unsupported scope");
RejectManifest(n=>n.AsObject().Remove("scope"),"missing root property");
RejectManifest(n=>n["profiles"]=new JsonArray(),"empty profile set");
RejectManifest(n=>n["profiles"]!.AsArray().Add(ProfileNode(n).DeepClone()),"duplicate profile id");
RejectManifest(n=>n["profiles"]=new JsonArray(Enumerable.Range(0,33).Select(_=>ProfileNode(n).DeepClone()).ToArray()),"profile count budget");
RejectManifest(n=>ProfileNode(n)["id"]="historical-auto","profile must explicitly be NEW");
RejectManifest(n=>ProfileNode(n)["unknown"]=true,"unknown nested key");
foreach(string property in new[]{"originalWorldDbReverified","fullPrefabAnimationCollectionComplete","historicalAttachmentsKnown"})
    RejectManifest(n=>ProfileNode(n)["sourceCompleteness"]![property]=true,"unsupported completeness claim "+property);
RejectManifest(n=>ProfileNode(n)["sourceCompleteness"]!["originalWorldDbReverified"]=null,"null completeness claim");
RejectManifest(n=>ProfileNode(n)["sourcePins"]=new JsonArray(),"no source pins");
RejectManifest(n=>ProfileNode(n)["sourcePins"]!.AsArray().Add(ProfileNode(n)["sourcePins"]![0]!.DeepClone()),"duplicate source key");
RejectManifest(n=>{var p=ProfileNode(n)["sourcePins"]![0]!.DeepClone();p["key"]="other/key";ProfileNode(n)["sourcePins"]!.AsArray().Add(p);},"duplicate source provenance under different key");
RejectManifest(n=>ProfileNode(n)["sourcePins"]=new JsonArray(Enumerable.Range(0,257).Select(_=>ProfileNode(n)["sourcePins"]![0]!.DeepClone()).ToArray()),"source count budget");
foreach(string field in new[]{"commit","gitBlob","sha256"})
    RejectManifest(n=>ProfileNode(n)["sourcePins"]![0]![field]="bad","malformed "+field);
foreach(string path in new[]{"/absolute","../escape","a/../escape","a//b","a\\b","a%2fb","a:b","a?b","a#b","."})
    RejectManifest(n=>ProfileNode(n)["sourcePins"]![0]!["path"]=path,"unsafe source path "+path);
foreach(string repo in new[]{"/repo","owner/","../repo","owner/repo/extra","owner\\repo"})
    RejectManifest(n=>ProfileNode(n)["sourcePins"]![0]!["repository"]=repo,"invalid repository "+repo);
RejectManifest(n=>ProfileNode(n)["sourcePins"]![0]!["byteCount"]=0,"zero source byte count");
RejectManifest(n=>ProfileNode(n)["sourcePins"]![0]!["byteCount"]=FixedNpcDisplayPlanner.MaximumFileBytes+1,"source file byte budget");
RejectManifest(n=>{foreach(var p in ProfileNode(n)["sourcePins"]!.AsArray())p!["byteCount"]=FixedNpcDisplayPlanner.MaximumFileBytes;},"aggregate source byte budget");
RejectManifest(n=>ProfileNode(n)["descriptors"]=new JsonArray(),"empty descriptors");
RejectManifest(n=>ProfileNode(n)["descriptors"]!.AsArray().Add(DescriptorNode(n).DeepClone()),"duplicate descriptor");
RejectManifest(n=>DescriptorNode(n)["prototypeId"]=0,"zero informational prototype");
RejectManifest(n=>DescriptorNode(n)["modelId"]=-1,"negative informational model");
RejectManifest(n=>DescriptorNode(n)["meshCount"]=33,"mesh count budget");
RejectManifest(n=>DescriptorNode(n)["animations"]=new JsonArray(JsonValue.Create("walk")),"idle is not implied");
RejectManifest(n=>DescriptorNode(n)["animations"]!.AsArray().Add("idle"),"duplicate animation");
RejectManifest(n=>DescriptorNode(n)["attachmentPolicy"]!["mode"]="HistoricalNone","historical attachment claim not allowed");
RejectManifest(n=>DescriptorNode(n)["attachmentPolicy"]!["id"]="unrecorded","attachment policy must be NEW");
RejectManifest(n=>DescriptorNode(n)["bodyFiles"]=new JsonArray(),"missing body file closure");
RejectManifest(n=>DescriptorNode(n)["bodyFiles"]!.AsArray().Add(DescriptorNode(n)["bodyFiles"]![0]!.DeepClone()),"duplicate body resource path");
RejectManifest(n=>DescriptorNode(n)["bodyFiles"]![0]!["sourceKey"]="missing/source","body reference must resolve");
RejectManifest(n=>DescriptorNode(n)["scene"]="res://assets/characters/missing.gltf","scene must be explicitly pinned");
foreach(string path in new[]{"file:///etc/passwd","res://assets/characters/../x","res://assets/characters/a%2fb","res://assets/maps/x.gltf"})
    RejectManifest(n=>DescriptorNode(n)["bodyFiles"]![0]!["path"]=path,"unsafe body URI "+path);
RejectManifest(n=>ProfileNode(n)["mappings"]=new JsonArray(),"no implicit mappings");
RejectManifest(n=>ProfileNode(n)["mappings"]!.AsArray().Add(MappingNode(n).DeepClone()),"duplicate origin mapping");
RejectManifest(n=>MappingNode(n)["descriptorId"]="NEW-missing","mapping descriptor must resolve");
RejectManifest(n=>MappingNode(n)["originIdentitySha256"]="name-match","origin must be explicit hash");
RejectManifest(n=>MappingNode(n)["policyId"]="recovered-historical","mapping policy must be NEW");
RejectManifest(n=>MappingNode(n)["rationale"]="","missing explicit mapping rationale");
RejectManifest(n=>MappingNode(n)["placement"]=null,"placement is never inferred");
foreach(var test in new (string field,double value)[]{("x",1000001.0),("y",-1000001.0),("z",1000001.0),("headingDegrees",-1.0),("headingDegrees",360.0),("modelScale",0.0),("modelScale",101.0)})
    RejectManifest(n=>MappingNode(n)["placement"]![test.field]=test.value,"placement bound "+test.field+"="+test.value);
RejectManifest(n=>MappingNode(n)["placement"]!["x"]="NaN","non-number placement");
RejectManifest(n=>MappingNode(n)["rationale"]="bad\ntext","control characters rejected");
RejectManifest(n=>MappingNode(n)["rationale"]=new string('a',1025),"rationale byte/text budget");
byte[] invalidSurrogate=Encoding.UTF8.GetBytes(Encoding.UTF8.GetString(reviewedManifestBytes).Replace("SelectedBodyOnlyOffline","\\ud800",StringComparison.Ordinal));
Reject(()=>ParseTestBytes(invalidSurrogate),"unpaired JSON surrogate rejected");
byte[] hostileDeep=Encoding.UTF8.GetBytes(new string('[',33)+"0"+new string(']',33));
Reject(()=>ParseTestBytes(hostileDeep),"maximum JSON depth");
var wrongSourcePin = ParseTestBytes(TestManifestBytes(n=>ProfileNode(n)["sourcePins"]![0]!["sha256"]=new string('0',64)));
Reject(()=>FixedNpcDisplayEvidenceCatalog.FromVerifiedSelectedBodySources(wrongSourcePin,realSources),"independently pinned JSON cannot waive actual source byte verification");
var selfCertification = TestManifestBytes(n=>MappingNode(n)["rationale"]="changed payload with old release receipt");
Reject(()=>ReviewedSelectedBodyProfile.Parse(trustedManifestIdentity,selfCertification),"modified configuration cannot retain original deployment identity");

// A data-only alternative naming/configuration proves generic behavior. Same reviewed source bytes and
// same origin, no second real NPC admitted, and this in-memory TEST receipt is never a deployment file.
byte[] genericBytes=TestManifestBytes(n=>{
    ProfileNode(n)["id"]="NEW-TEST-DATA-ONLY-PROFILE";
    DescriptorNode(n)["id"]="NEW-TEST-DATA-ONLY-DESCRIPTOR";
    DescriptorNode(n)["attachmentPolicy"]!["id"]="NEW-TEST-DATA-ONLY-BODY";
    MappingNode(n)["descriptorId"]="NEW-TEST-DATA-ONLY-DESCRIPTOR";
    MappingNode(n)["policyId"]="NEW-TEST-DATA-ONLY-MAPPING";
});
var genericProfile=ParseTestBytes(genericBytes,"NEW-TEST-DATA-ONLY-PROFILE");
var genericCatalog=FixedNpcDisplayEvidenceCatalog.FromVerifiedSelectedBodySources(genericProfile,realSources);
var genericPlan=FixedNpcDisplayPlanner.Plan(source,genericCatalog,new(genericCatalog.ConfiguredMappings),realBodyFiles);
Check(genericPlan.RealSelectedBodyValidatedCount==1 && genericPlan.BlockedCount==37 && !genericPlan.RuntimeAdmissionAllowed,
    "TEST-only data renamed profile, descriptor and policies work without C# changes and without second origin/runtime admission");
Check(genericPlan.IdentitySha256!=realSelected.IdentitySha256 && genericCatalog.IdentitySha256!=realBodyCatalog.IdentitySha256,
    "external manifest identity and data affect immutable evidence/plan identity");
Array.Fill(genericBytes,(byte)0);
Check(genericProfile.ConfiguredMappings.Single().DescriptorId=="NEW-TEST-DATA-ONLY-DESCRIPTOR","parser owns immutable snapshot, not caller manifest bytes");
Reject(()=>((IList<FixedNpcVisualMapping>)parsedProfile.ConfiguredMappings)[0]=realMapping with{PolicyId="NEW-change"},"configured mapping list is immutable");
Check(FixedNpcDisplayBytes.Sha(File.ReadAllBytes(Path.Combine(root,"configuration/selected-body-profiles.v1.json")))==trustedManifestIdentity.ManifestSha256,
    "parser mutations did not change frozen release configuration");

foreach (var raw in realSources.Values) Array.Fill(raw,(byte)0);
Check(realSelected.RealSelectedBodyValidatedCount == 1 && realBodyCatalog.VerifiedSourceWitnesses.Count == 31 && realSelected.IdentitySha256 == realOrderedPlan.IdentitySha256, "post-verification caller mutations do not rewrite immutable evidence or returned plan");
Check(typeof(SourceFixedNpcCapabilities).GetProperties().All(p => (bool)p.GetValue(realSelected.Capabilities)! == false) && realSelected.RealDisplayReadyCount == 0 && !realSelected.RuntimeAdmissionAllowed, "real selected body leaves all eleven source capabilities and runtime admission closed");
// H1: Count is not trusted as an enumeration bound. Enumerators expose the exact stop point.
var lyingMappings = new LyingReadOnlyList<FixedNpcVisualMapping>(0,realMapping,FixedNpcDisplayPlanner.MaximumInstances+10);
Reject(()=>FixedNpcDisplayPlanner.Plan(source,realBodyCatalog,new(lyingMappings),realBodyFiles),"lying mapping Count cannot allocate past 64 elements");
Check(lyingMappings.Yielded==FixedNpcDisplayPlanner.MaximumInstances+1,"mapping enumeration stops on 65th element before retaining it");
var lyingResources = new LyingResourceDictionary(0,FixedNpcDisplayPlanner.MaximumResourceFiles+10);
Reject(()=>FixedNpcDisplayPlanner.Plan(source,unavailable,new([]),lyingResources),"lying resource Count cannot enumerate past 256 elements");
Check(lyingResources.Yielded==FixedNpcDisplayPlanner.MaximumResourceFiles+1,"resource enumeration stops on 257th element before snapshot allocation");
var misleadingMappingCount = new LyingReadOnlyList<FixedNpcVisualMapping>(0,realMapping,1);
Check(FixedNpcDisplayPlanner.Plan(source,realBodyCatalog,new(misleadingMappingCount),realBodyFiles).RealSelectedBodyValidatedCount==1,
    "actual bounded mapping snapshot, not false low Count, determines work");
var misleadingResourceCount = new LyingResourceDictionary(0,3);
Check(FixedNpcDisplayPlanner.Plan(source,unavailable,new([]),misleadingResourceCount).BlockedCount==38 && misleadingResourceCount.Yielded==3,
    "bounded resources do not grant evidence or runtime admission");
var highCountMappings = new LyingReadOnlyList<FixedNpcVisualMapping>(FixedNpcDisplayPlanner.MaximumInstances+1,realMapping,1);
Reject(()=>FixedNpcDisplayPlanner.Plan(source,unavailable,new(highCountMappings),noFiles),"excess declared mapping Count rejects early");
Check(highCountMappings.Yielded==0,"rejected high Count does not start iterator");
var highCountResources = new LyingResourceDictionary(FixedNpcDisplayPlanner.MaximumResourceFiles+1,1);
Reject(()=>FixedNpcDisplayPlanner.Plan(source,unavailable,new([]),highCountResources),"excess declared resource Count rejects early");
Check(highCountResources.Yielded==0,"rejected resource Count does not start iterator");
Directory.CreateDirectory(Path.Combine(root,"evidence"));
File.WriteAllText(Path.Combine(root,"evidence/selected-real-plan-summary.json"),JsonSerializer.Serialize(new {
    realSelected.ContractVersion, realSelected.Scope, realSelected.IdentitySha256, evidenceKind=realSelected.EvidenceKind.ToString(),
    realSelected.RealSelectedBodyValidatedCount,realSelected.BlockedCount,realSelected.RealDisplayReadyCount,
    selected.Source.OriginIdentitySha256,selected.SourceTemplateKey,selected.InstanceDisplayName,selected.NativeX,selected.NativeY,selected.NativeDirection,
    selected.InitialLevelWordAssignment,selected.InitialBaseHpAssignment,selected.InitialMaxHpSetterInput,selected.InitialCurrentHpSetterInput,
    selected.OriginalWorldDbReverified,selected.FullPrefabAnimationCollectionComplete,selected.HistoricalAttachmentCompletenessKnown,
    selected.ExplicitNewMapping,selected.RuntimeUid,selected.SelectedClientEntry,selected.RuntimeAdmissionAllowed
},new JsonSerializerOptions{WriteIndented=true}));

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
    status = "PASS_CONFIGURED_REAL_BODY_NO_RUNTIME_ADMISSION", checks, rejections, blockedChecks,
    actualSeedInstances = 38, actualSeedTemplates = 20, realEvidence = "VerifiedSelectedBodyOnly", realBodyValidated = 1, realReady = 0, realBlocked = 37, originalWorldDbReverified = false, fullPrefabAnimationCollectionComplete = false,
    syntheticValidationComplete = 38, syntheticNeverGrantsRealAdmission = true, sourcePlanIdentity = source.IdentitySha256,
    runtimeActivated = false, scriptsExecuted = false, originalModelsReusedByReadOnlyPath = true, configurationDriven = true, manifestSha256 = trustedManifestIdentity.ManifestSha256, profileId = trustedManifestIdentity.ProfileId, gitRun = false, godotRun = false
}, new JsonSerializerOptions { WriteIndented = true }));
Console.WriteLine($"PASS TOTAL {checks} checks / {rejections} exception rejections / {blockedChecks} blocker assertions; selected real body=1; runtime-ready=0; other real-blocked=37; synthetic-only=38.");


// Deliberately adversarial adapters. No source/runtime mutation or infinite loop is needed.
internal sealed class LyingReadOnlyList<T>(int reportedCount,T value,int actualCount) : IReadOnlyList<T>
{
    public int Count => reportedCount;
    public int Yielded { get; private set; }
    public T this[int index] => index>=0 && index<actualCount ? value : throw new IndexOutOfRangeException();
    public IEnumerator<T> GetEnumerator() { for(int i=0;i<actualCount;i++) { Yielded++;yield return value; } }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
}
internal sealed class LyingResourceDictionary(int reportedCount,int actualCount) : IReadOnlyDictionary<string,byte[]>
{
    public int Count => reportedCount;
    public int Yielded { get; private set; }
    public IEnumerable<string> Keys => Enumerable.Range(0,actualCount).Select(Key);
    public IEnumerable<byte[]> Values => Enumerable.Range(0,actualCount).Select(_=>new byte[]{1});
    private static string Key(int i)=>"res://assets/characters/TEST-COUNT-"+i+".bin";
    public byte[] this[string key]=>ContainsKey(key)?new byte[]{1}:throw new KeyNotFoundException();
    public bool ContainsKey(string key)=>Keys.Contains(key,StringComparer.Ordinal);
    public bool TryGetValue(string key,out byte[] value) { if(ContainsKey(key)){value=[1];return true;}value=null!;return false; }
    public IEnumerator<KeyValuePair<string,byte[]>> GetEnumerator()
    { for(int i=0;i<actualCount;i++) { Yielded++;yield return new(Key(i),[1]); } }
    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()=>GetEnumerator();
}
