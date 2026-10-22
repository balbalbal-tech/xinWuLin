using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.Shared.SourceWorld.FixedNpcs;

namespace Jianxia2.Candidates.FixedNpcDisplay;

public static class FixedNpcDisplayPlanner
{
    public const int MaximumTemplates = 32, MaximumInstances = 64, MaximumDescriptors = 32;
    public const int MaximumResourceFiles = 256, MaximumFileBytes = 4 * 1024 * 1024, MaximumResourceBytes = 32 * 1024 * 1024;

    public static FixedNpcDisplayPlan Plan(SourceFixedNpcPlan source, FixedNpcDisplayEvidenceCatalog evidence,
        FixedNpcDisplayConfiguration configuration, IReadOnlyDictionary<string, byte[]> resourceFiles)
    {
        ArgumentNullException.ThrowIfNull(source); ArgumentNullException.ThrowIfNull(evidence);
        ArgumentNullException.ThrowIfNull(configuration); ArgumentNullException.ThrowIfNull(resourceFiles);
        if (source.Templates.Count > MaximumTemplates || source.Seeds.Count > MaximumInstances || configuration.Mappings is null ||
            configuration.Mappings.Count is < 0 or > MaximumInstances || resourceFiles.Count is < 0 or > MaximumResourceFiles) throw Bad("budget");
        // Count is only a fast rejection. Arbitrary producers may lie or change during iteration.
        var mappings = new List<FixedNpcVisualMapping>();
        foreach (var mapping in configuration.Mappings)
        {
            if (mappings.Count >= MaximumInstances) throw Bad("mapping_enumeration_budget");
            mappings.Add(mapping);
        }
        var origins = source.Seeds.ToDictionary(x => x.OriginIdentitySha256, StringComparer.Ordinal);
        var byOrigin = new Dictionary<string, FixedNpcVisualMapping>(StringComparer.Ordinal);
        foreach (var mapping in mappings)
        {
            if (mapping is null || !FixedNpcDisplayBytes.IsHash(mapping.OriginIdentitySha256, 64) ||
                !origins.TryGetValue(mapping.OriginIdentitySha256, out var seed)) throw Bad("unknown_origin");
            if (mapping.SourceTemplateIdentitySha256 != seed.Template.IdentitySha256) throw Bad("template_identity");
            if (evidence.Kind == FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly &&
                !evidence.AllowedSourceOrigins.Contains(mapping.OriginIdentitySha256, StringComparer.Ordinal)) throw Bad("real_selected_origin_not_reviewed");
            if (!byOrigin.TryAdd(mapping.OriginIdentitySha256, mapping)) throw Bad("duplicate_origin_mapping");
            Text(mapping.DescriptorId, 160, "descriptor_id"); Text(mapping.PolicyId, 160, "mapping_policy"); Text(mapping.Rationale, 1024, "mapping_rationale");
            if (!mapping.PolicyId.StartsWith("NEW-", StringComparison.Ordinal)) throw Bad("mapping_not_new");
        }
        var files = new Dictionary<string, byte[]>(StringComparer.Ordinal); long total = 0; int resourceCount = 0;
        foreach (var (path, input) in resourceFiles)
        {
            if (++resourceCount > MaximumResourceFiles) throw Bad("resource_enumeration_budget");
            ResourcePath(path);
            if (input is null || input.Length is < 1 or > MaximumFileBytes || (total += input.Length) > MaximumResourceBytes) throw Bad("resource_budget");
            files.Add(path, input.ToArray());
        }
        var descriptors = evidence.Descriptors.ToDictionary(x => x.DescriptorId, StringComparer.Ordinal);
        var cache = new Dictionary<string, string[]>(StringComparer.Ordinal); var result = new List<FixedNpcDisplayInstance>();
        foreach (var seed in source.Seeds)
        {
            if (seed.Template.SourceKind != 6 || seed.NativeDirection is not null || seed.SelectedClientEntry is not null ||
                seed.Capabilities.Display || seed.Capabilities.ScriptExecution || seed.Capabilities.Runtime) throw Bad("source_domain");
            var blockers = new List<string>();
            if (evidence.Kind == FixedNpcDisplayEvidenceKind.Unavailable) blockers.Add("real_visual_evidence_unavailable");
            byOrigin.TryGetValue(seed.OriginIdentitySha256, out var mapping); FixedNpcVisualEvidence? visual = null;
            if (mapping is null) blockers.Add("explicit_new_mapping_missing");
            else
            {
                if (!descriptors.TryGetValue(mapping.DescriptorId, out visual)) blockers.Add("evidence_descriptor_missing");
                if (mapping.Placement is not { } placement) blockers.Add("explicit_new_placement_and_heading_missing");
                else Placement(placement, blockers);
                if (evidence.Kind == FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly &&
                    !evidence.MatchesConfiguredMapping(mapping)) blockers.Add("real_selected_fixture_policy_mismatch");
                if (visual is not null)
                {
                    if (!cache.TryGetValue(visual.DescriptorId, out var closure)) { closure = CheckClosure(visual, files).ToArray(); cache.Add(visual.DescriptorId, closure); }
                    blockers.AddRange(closure);
                    if (evidence.Kind == FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly)
                        blockers.AddRange(evidence.CheckSelectedBodyBytes(files));
                    if (evidence.Kind == FixedNpcDisplayEvidenceKind.VerifiedSelectedBodyOnly &&
                        (!visual.AttachmentPolicyId.StartsWith("NEW-", StringComparison.Ordinal) || visual.RequiredAttachments.Count != 0))
                        blockers.Add("real_selected_body_only_policy_missing");
                }
            }
            result.Add(new(seed, mapping, visual, evidence.Kind, blockers));
        }
        return new(source, evidence, result.ToArray(), Digest(source, evidence, result));
    }
    private static void Placement(NewFixedNpcPlacement p, List<string> blockers)
    {
        if (!ValidText(p.PolicyId, 160) || !p.PolicyId.StartsWith("NEW-", StringComparison.Ordinal) || !ValidText(p.Rationale, 1024)) blockers.Add("new_placement_policy_invalid");
        if (!new[] { p.X, p.Y, p.Z, p.HeadingDegrees, p.ModelScale }.All(double.IsFinite)) blockers.Add("new_placement_nonfinite");
        if (Math.Abs(p.X) > 1000000 || Math.Abs(p.Y) > 1000000 || Math.Abs(p.Z) > 1000000) blockers.Add("new_placement_bounds");
        if (p.HeadingDegrees is < 0 or >= 360) blockers.Add("new_heading_bounds");
        if (p.ModelScale is <= 0 or > 100) blockers.Add("new_scale_bounds");
    }
    private static IEnumerable<string> CheckClosure(FixedNpcVisualEvidence visual, IReadOnlyDictionary<string, byte[]> files)
    {
        var blockers = new List<string>();
        // Defensive budget gate must stop work, not merely annotate an unbounded traversal.
        if (visual.BodyFiles.Count > 32 || visual.Animations.Count > 32 || visual.RequiredAttachments.Count > 2 ||
            visual.RequiredAttachments.Any(x => x.Files.Count > 32)) return ["visual_evidence_budget"];
        if (!visual.BodyEvidenceComplete) blockers.Add("body_evidence_incomplete");
        if (!visual.RequiredAttachmentListKnown) blockers.Add("attachment_requirements_unknown");
        if (visual.PrototypeId == 0 || visual.ModelId == 0 || !ValidText(visual.DescriptorId, 160)) blockers.Add("visual_identity_invalid");
        if (visual.MeshCount is < 1 or > 32 || visual.MaterialCount is < 1 or > 32 || visual.SkinCount is < 1 or > 32) blockers.Add("body_shape_evidence_invalid");
        if (!visual.Animations.Contains("idle", StringComparer.Ordinal)) blockers.Add("idle_animation_missing");
        if (visual.Animations.Count is < 1 or > 32 || visual.Animations.Any(x => !ValidText(x, 160)) ||
            visual.Animations.Distinct(StringComparer.Ordinal).Count() != visual.Animations.Count) blockers.Add("animation_evidence_invalid");
        if (visual.BodyFiles.Count is < 3 or > 32 || visual.BodyFiles.Select(x => x.Path).Distinct(StringComparer.Ordinal).Count() != visual.BodyFiles.Count ||
            visual.BodyFiles.Count(x => x.Path == visual.Scene) != 1) blockers.Add("body_resource_closure_incomplete");
        foreach (var file in visual.BodyFiles) CheckFile(file, files, blockers);
        if (files.TryGetValue(visual.Scene, out var scene) && visual.BodyFiles.Any(x => x.Path == visual.Scene && FixedNpcDisplayBytes.GitBlob(scene) == x.GitBlob)) CheckScene(scene, visual, blockers);
        if (visual.RequiredAttachments.Count > 2 || visual.RequiredAttachments.Select(x => x.Side).Distinct(StringComparer.Ordinal).Count() != visual.RequiredAttachments.Count) blockers.Add("attachment_list_invalid");
        foreach (var attachment in visual.RequiredAttachments)
        {
            if (attachment.ModelId == 0 || attachment.Side is not ("left" or "right")) blockers.Add("attachment_identity_invalid");
            if (!attachment.HasCompleteBinding) blockers.Add("attachment_binding_incomplete:" + attachment.Side + ":" + attachment.ModelId);
            foreach (var file in attachment.Files) CheckFile(file, files, blockers);
        }
        return blockers;
    }
    private static void CheckFile(FixedNpcResourcePin pin, IReadOnlyDictionary<string, byte[]> files, List<string> blockers)
    {
        ResourcePath(pin.Path);
        if (!FixedNpcDisplayBytes.IsHash(pin.GitBlob, 40) || pin.ByteCount is <= 0 or > MaximumFileBytes) { blockers.Add("resource_evidence_invalid:" + pin.Path); return; }
        if (!files.TryGetValue(pin.Path, out var bytes)) { blockers.Add("resource_missing:" + pin.Path); return; }
        if (pin.ByteCount is { } count && bytes.Length != count || FixedNpcDisplayBytes.GitBlob(bytes) != pin.GitBlob) blockers.Add("resource_pin_mismatch:" + pin.Path);
    }
    private static void CheckScene(byte[] scene, FixedNpcVisualEvidence visual, List<string> blockers)
    {
        try
        {
            using var document = JsonDocument.Parse(scene, new JsonDocumentOptions { MaxDepth = 64 }); var root = document.RootElement;
            UniqueJsonMembers(root);
            string directory = visual.Scene[..(visual.Scene.LastIndexOf('/') + 1)];
            var expected = visual.BodyFiles.Select(x => x.Path).ToHashSet(StringComparer.Ordinal); var actual = new HashSet<string>(StringComparer.Ordinal) { visual.Scene };
            var buffers = root.GetProperty("buffers").EnumerateArray().ToArray();
            if (buffers.Length != 1) blockers.Add("scene_buffer_count");
            foreach (var buffer in buffers)
            {
                string path = directory + RelativeUri(buffer.GetProperty("uri").GetString()); actual.Add(path);
                var pin = visual.BodyFiles.SingleOrDefault(x => x.Path == path);
                if (pin?.ByteCount is not { } bytes || buffer.GetProperty("byteLength").GetInt32() != bytes) blockers.Add("scene_buffer_length");
            }
            foreach (var image in root.GetProperty("images").EnumerateArray()) actual.Add(directory + RelativeUri(image.GetProperty("uri").GetString()));
            if (!actual.SetEquals(expected)) blockers.Add("scene_dependency_closure");
            if (root.GetProperty("meshes").GetArrayLength() != visual.MeshCount || root.GetProperty("materials").GetArrayLength() != visual.MaterialCount || root.GetProperty("skins").GetArrayLength() != visual.SkinCount) blockers.Add("scene_shape");
            string[] animations = root.GetProperty("animations").EnumerateArray().Select(x => x.GetProperty("name").GetString() ?? "").ToArray();
            if (animations.Distinct(StringComparer.Ordinal).Count() != animations.Length || !animations.ToHashSet(StringComparer.Ordinal).SetEquals(visual.Animations)) blockers.Add("scene_animation_set");
        }
        catch (Exception error) when (error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException or ArgumentException or OverflowException or InvalidDataException)
        { blockers.Add("scene_structure_invalid"); }
    }
    private static void UniqueJsonMembers(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        { var seen = new HashSet<string>(StringComparer.Ordinal); foreach (var p in value.EnumerateObject()) { if (!seen.Add(p.Name)) throw Bad("duplicate_json_member"); UniqueJsonMembers(p.Value); } }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var child in value.EnumerateArray()) UniqueJsonMembers(child);
    }
    private static string RelativeUri(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > 240 || value[0] == '/' || value.Split('/').Any(x => x.Length == 0 || x is "." or "..") ||
            value.Any(c => !(char.IsAsciiLetterOrDigit(c) || c is '_' or '-' or '.' or '/'))) throw Bad("resource_uri");
        return value;
    }
    internal static void ResourcePath(string? value)
    {
        const string prefix = "res://assets/characters/";
        if (value is null || !value.StartsWith(prefix, StringComparison.Ordinal)) throw Bad("resource_root");
        _ = RelativeUri(value[prefix.Length..]);
    }
    internal static bool ValidText(string? value, int maximum)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length > maximum || value.Any(char.IsControl)) return false;
        for (int i = 0; i < value.Length; i++)
        { if (char.IsHighSurrogate(value[i])) { if (++i >= value.Length || !char.IsLowSurrogate(value[i])) return false; } else if (char.IsLowSurrogate(value[i])) return false; }
        return true;
    }
    private static void Text(string value, int maximum, string code) { if (!ValidText(value, maximum)) throw Bad(code); }
    private static string Digest(SourceFixedNpcPlan source, FixedNpcDisplayEvidenceCatalog evidence, List<FixedNpcDisplayInstance> instances)
    {
        using var stream = new MemoryStream(); using var writer = new BinaryWriter(stream, new UTF8Encoding(false, true), true);
        writer.Write("NEW-fixed-npc-configured-selected-body-v3"); writer.Write(source.IdentitySha256); writer.Write((int)evidence.Kind); writer.Write(evidence.Profile); writer.Write(evidence.IdentitySha256); writer.Write(instances.Count);
        foreach (var item in instances)
        {
            writer.Write(item.Source.IdentitySha256); writer.Write(item.ExplicitNewMapping is not null);
            if (item.ExplicitNewMapping is { } mapping)
            {
                writer.Write(mapping.OriginIdentitySha256); writer.Write(mapping.SourceTemplateIdentitySha256); writer.Write(mapping.DescriptorId); writer.Write(mapping.PolicyId); writer.Write(mapping.Rationale);
                writer.Write(mapping.Placement is not null);
                if (mapping.Placement is { } p)
                {
                    // Invalid placement text is a blocker, not a UTF-8 encoder exception.
                    writer.Write(ValidText(p.PolicyId, 160) ? p.PolicyId : "<invalid-policy>"); writer.Write(ValidText(p.Rationale, 1024) ? p.Rationale : "<invalid-rationale>");
                    writer.Write(p.X); writer.Write(p.Y); writer.Write(p.Z); writer.Write(p.HeadingDegrees); writer.Write(p.ModelScale);
                }
            }
            writer.Write(item.Blockers.Count); foreach (string blocker in item.Blockers) writer.Write(blocker);
        }
        writer.Flush(); return FixedNpcDisplayBytes.Sha(stream.ToArray());
    }
    internal static InvalidDataException Bad(string code) => new("fixed_npc_display_" + code);
}

internal static class FixedNpcDisplayBytes
{
    internal static bool IsHash(string? value, int digits) => value is not null && value.Length == digits && value.All(c => c is >= '0' and <= '9' or >= 'a' and <= 'f');
    internal static string Sha(byte[] value) => Convert.ToHexString(SHA256.HashData(value)).ToLowerInvariant();
    internal static string GitBlob(byte[] value)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
        hash.AppendData(Encoding.ASCII.GetBytes("blob " + value.Length.ToString(System.Globalization.CultureInfo.InvariantCulture) + "\0")); hash.AppendData(value);
        return Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant();
    }
}
