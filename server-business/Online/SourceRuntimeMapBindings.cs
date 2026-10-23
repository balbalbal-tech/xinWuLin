using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.SourceMapDefinitions;

namespace Jianxia2.BusinessHost;

/// <summary>NEW launch schema 2 references. Four definition witnesses retain their own fixed byte pins.</summary>
public sealed record SourceRuntimeMapBindingReference(string ConfigurationPath, string ConfigurationSha256,
    string DefinitionInputsRoot);

public enum SourceRuntimeMapAdmission { IdentityOnly, ValidatedDisplayPlan }

/// <summary>A NEW cross-version binding, not recovered GS identity and not evidence of resource closure.</summary>
public sealed class SourceRuntimeMapBinding
{
    public string Key { get; }
    public SourceMapDefinition SourceDefinition { get; }
    public MobileMapDefinition MobileMap { get; }
    public int SourceGsMapId => SourceDefinition.SourceGsMapId;
    public uint MobileMapId => MobileMap.MobileMapId;
    public uint ResourceMapId => MobileMap.ResourceMapId;
    public SourceRuntimeMapAdmission Admission { get; }
    public string IdentitySha256 { get; }
    public SourceMapKnowledge ClientResourceClosure => SourceMapKnowledge.Unknown;
    public SourceMapKnowledge OriginalCoordinateProjection => SourceMapKnowledge.Unknown;
    public bool ActivatesMap => false;
    private readonly NewSourceSpawnDisplayProjection? projection;

    internal SourceRuntimeMapBinding(string key, SourceMapDefinition source, MobileMapDefinition mobile,
        NewSourceSpawnDisplayProjection? approvedProjection, string planIdentity, string configurationSha)
    {
        Key = key; SourceDefinition = source; MobileMap = mobile; projection = approvedProjection;
        Admission = projection is null ? SourceRuntimeMapAdmission.IdentityOnly : SourceRuntimeMapAdmission.ValidatedDisplayPlan;
        IdentitySha256 = SourceRuntimeMapBindingCompiler.Digest("NEW-source-runtime-map-row-v1", planIdentity,
            configurationSha, key, source.IdentitySha256, mobile.MobileMapId.ToString(System.Globalization.CultureInfo.InvariantCulture),
            mobile.ResourceMapId.ToString(System.Globalization.CultureInfo.InvariantCulture), projection?.IdentitySha256 ?? "Unknown");
    }

    public NewSourceSpawnDisplayProjection RequireDisplayProjection() => projection
        ?? throw new InvalidDataException("source_binding_projection_unknown");

    /// <summary>Cross-domain identity check only. The existing complete source-inventory/payload pins still apply.</summary>
    public void RequireSourceInventory(SourceSpawnMapIdentity inventory)
    {
        ArgumentNullException.ThrowIfNull(inventory);
        _ = RequireDisplayProjection();
        if (inventory.SourceGsMapId != SourceGsMapId || inventory.RevisionSha1 != SourceDefinition.SourceRevisionSha1 ||
            inventory.MapStem != SourceDefinition.SourceStem) throw new InvalidDataException("source_binding_inventory_identity");
    }
}

public sealed class SourceRuntimeMapBindingPlan
{
    public string ConfigurationSha256 { get; }
    public bool UsesExplicitAffineConfiguration { get; }
    public string DefinitionPlanIdentitySha256 { get; }
    public string IdentitySha256 { get; }
    public IReadOnlyList<SourceRuntimeMapBinding> Bindings { get; }
    public SourceRuntimeMapBinding ActiveSourceDisplayBinding { get; }
    public bool ActivatesMaps => false;
    private readonly IReadOnlyDictionary<string, SourceRuntimeMapBinding> byKey;
    internal SourceRuntimeMapBindingPlan(string configurationSha, string definitionPlanIdentity,
        IEnumerable<SourceRuntimeMapBinding> bindings, string activeKey,bool usesExplicitAffineConfiguration=false)
    {
        UsesExplicitAffineConfiguration=usesExplicitAffineConfiguration;
        ConfigurationSha256 = configurationSha; DefinitionPlanIdentitySha256 = definitionPlanIdentity;
        Bindings = Array.AsReadOnly(bindings.OrderBy(b => b.MobileMapId).ToArray());
        byKey = new ReadOnlyDictionary<string, SourceRuntimeMapBinding>(Bindings.ToDictionary(b => b.Key, StringComparer.Ordinal));
        ActiveSourceDisplayBinding = RequireDisplayBinding(activeKey);
        IdentitySha256 = SourceRuntimeMapBindingCompiler.Digest("NEW-source-runtime-map-plan-v1", configurationSha,
            definitionPlanIdentity, activeKey, string.Join(";", Bindings.Select(b => b.IdentitySha256)));
    }
    public SourceRuntimeMapBinding? Find(string key) => byKey.GetValueOrDefault(key);
    public SourceRuntimeMapBinding RequireDisplayBinding(string key)
    {
        var value = Find(key) ?? throw new InvalidDataException("source_binding_key_unknown");
        _ = value.RequireDisplayProjection();
        return value;
    }
}

/// <summary>Compiles explicit NEW data against immutable GS definitions and the existing two-map client whitelist.
/// No arbitrary affine coordinates, paths, world selection override, or implicit GS-to-mobile ID conversion.</summary>
public static class SourceRuntimeMapBindingCompiler
{
    public const int MaximumConfigurationBytes = 32768;
    public const string PolicyId = "NEW-explicit-source-runtime-map-binding-v1";
    public const string ExplicitAffinePolicyId = "NEW-explicit-source-runtime-affine-binding-v2";
    private sealed record ExplicitAffine(int? NativeAnchorX,int? NativeAnchorY,double? MetricAnchorX,double? MetricAnchorZ,
        double? MetricUnitsPerScriptX,double? MetricUnitsPerScriptY);
    private sealed record Configuration(int Version, string? PolicyId, string? DefinitionPlanIdentitySha256,
        string? SourceDisplayBindingKey, BindingRow[]? Bindings);
    private sealed record BindingRow(string? Key, int SourceGsMapId, uint MobileMapId, uint ResourceMapId,
        string? SourceDefinitionIdentitySha256, string? Admission, string? ProjectionState,
        string? ProjectionPolicyId, string? ProjectionIdentitySha256,ExplicitAffine? Affine=null);

    public static SourceRuntimeMapBindingPlan Compile(ReadOnlyMemory<byte> json, SourceMapDefinitionPlan definitions)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        if (json.Length is < 1 or > MaximumConfigurationBytes) throw Bad("configuration_budget");
        byte[] snapshot = json.ToArray();
        Configuration c;
        try
        {
            using var document = JsonDocument.Parse(snapshot, new JsonDocumentOptions { MaxDepth = 8 });
            RequireUnique(document.RootElement);
            c = JsonSerializer.Deserialize<Configuration>(snapshot, new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {
                UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow,
                NumberHandling = JsonNumberHandling.Strict, MaxDepth = 8
            }) ?? throw Bad("configuration_null");
        }
        catch (JsonException ex) { throw new InvalidDataException("source_binding_json", ex); }
        if (!(c.Version==1&&c.PolicyId==PolicyId)&&!(c.Version==2&&c.PolicyId==ExplicitAffinePolicyId)) throw Bad("configuration_version");
        if (c.DefinitionPlanIdentitySha256 != definitions.IdentitySha256) throw Bad("definition_plan_identity");
        if (c.Bindings is not { Length: 2 } || c.Bindings.Any(b => b is null)) throw Bad("exact_two_bindings_required");
        string activeKey = Key(c.SourceDisplayBindingKey);
        string configurationSha = Convert.ToHexString(SHA256.HashData(snapshot)).ToLowerInvariant();
        var approvedProjection = NewSourceSpawnDisplayProjection.CreateFiniteMap8Diagnostic();
        var supportedIds = new HashSet<uint> { MobileMapDefinition.Default.MobileMapId, checked((uint)approvedProjection.MobileMapId) };
        var seenKeys = new HashSet<string>(StringComparer.Ordinal);
        var seenMobile = new HashSet<uint>();
        var seenSource = new HashSet<int>();
        var bindings = new List<SourceRuntimeMapBinding>();
        foreach (var row in c.Bindings)
        {
            if(c.Version==1&&row.Affine is not null)throw Bad("v1_affine_not_allowed");
            string key = Key(row.Key);
            if (!seenKeys.Add(key) || !seenMobile.Add(row.MobileMapId) || !seenSource.Add(row.SourceGsMapId)) throw Bad("duplicate_binding");
            if (!supportedIds.Contains(row.MobileMapId)) throw Bad("mobile_map_not_whitelisted");
            var mobile = MobileMapDefinition.Resolve(row.MobileMapId, true);
            if (mobile.SourceGsMapId != row.SourceGsMapId || mobile.ResourceMapId != row.ResourceMapId) throw Bad("mobile_source_resource_mismatch");
            var source = definitions.Find(row.SourceGsMapId) ?? throw Bad("source_definition_missing");
            if (row.SourceDefinitionIdentitySha256 != source.IdentitySha256) throw Bad("source_definition_identity");
            if (!source.WorldsetSelection.SelectedCandidate) throw Bad("source_worldset_not_selected");
            NewSourceSpawnDisplayProjection? projection;
            if(c.Version==2)
            {
                if(row.Admission=="IdentityOnly"&&row.ProjectionState=="Unknown")
                {
                    if(row.Affine is not null||row.ProjectionPolicyId is not null||row.ProjectionIdentitySha256 is not null)
                        throw Bad("identity_only_projection_unknown");
                    projection=null;
                }
                else
                {
                    var a=row.Affine;
                    if(row.Admission!="ValidatedDisplayPlan"||row.ProjectionState!="ApprovedNewPolicy"||a is null||
                        a.NativeAnchorX is not int nx||a.NativeAnchorY is not int ny||nx<0||ny<0||
                        a.MetricAnchorX is not double x||a.MetricAnchorZ is not double z||
                        a.MetricUnitsPerScriptX is not double sx||a.MetricUnitsPerScriptY is not double sy||
                        !double.IsFinite(x)||!double.IsFinite(z)||!double.IsFinite(sx)||!double.IsFinite(sy)||
                        Math.Abs(x)>100000||Math.Abs(z)>100000||Math.Abs(sx)<0.000001||Math.Abs(sy)<0.000001||Math.Abs(sx)>100||Math.Abs(sy)>100||
                        row.ProjectionPolicyId is null||row.ProjectionPolicyId.Length>160)
                        throw Bad("explicit_affine_fields");
                    projection=NewSourceSpawnDisplayProjection.ExplicitAffine(row.ProjectionPolicyId,row.SourceGsMapId,
                        checked((int)row.MobileMapId),new(nx,ny),x,z,sx,sy);
                    if(row.ProjectionIdentitySha256!=projection.IdentitySha256)throw Bad("explicit_affine_identity");
                }
            }
            else if (row.MobileMapId == checked((uint)approvedProjection.MobileMapId))
            {
                if (row.Admission != "ValidatedDisplayPlan" || row.ProjectionState != "ApprovedNewPolicy" ||
                    row.SourceGsMapId != approvedProjection.SourceGsMapId || row.ProjectionPolicyId != approvedProjection.PolicyId ||
                    row.ProjectionIdentitySha256 != approvedProjection.IdentitySha256) throw Bad("approved_projection_identity");
                projection = approvedProjection;
            }
            else
            {
                if (row.Admission != "IdentityOnly" || row.ProjectionState != "Unknown" ||
                    row.ProjectionPolicyId is not null || row.ProjectionIdentitySha256 is not null) throw Bad("identity_only_projection_unknown");
                projection = null;
            }
            bindings.Add(new(key, source, mobile, projection, definitions.IdentitySha256, configurationSha));
        }
        if (!seenMobile.SetEquals(supportedIds)) throw Bad("exact_mobile_whitelist_required");
        return new(configurationSha, definitions.IdentitySha256, bindings, activeKey,c.Version==2);
    }

    private static string Key(string? key)
    {
        if (string.IsNullOrEmpty(key) || key.Length > 80 || key.Any(c => !(c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-')))
            throw Bad("key_format");
        return key;
    }
    private static void RequireUnique(JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.Object)
        {
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var property in value.EnumerateObject())
            {
                if (!names.Add(property.Name)) throw Bad("duplicate_property");
                RequireUnique(property.Value);
            }
        }
        else if (value.ValueKind == JsonValueKind.Array) foreach (var item in value.EnumerateArray()) RequireUnique(item);
    }
    internal static string Digest(params string[] parts)
    {
        using var output = new MemoryStream();
        using (var writer = new BinaryWriter(output, new UTF8Encoding(false, true), leaveOpen: true))
            foreach (string part in parts) writer.Write(part);
        return Convert.ToHexString(SHA256.HashData(output.ToArray())).ToLowerInvariant();
    }
    private static InvalidDataException Bad(string code) => new("source_binding_" + code);
}

/// <summary>Read-only, bounded launch loader. Missing schema-2 references fail before opening a world or listener.</summary>
public static class SourceRuntimeMapBindingLoader
{
    public const int LaunchSchemaVersion = 2;
    public static SourceRuntimeMapBindingPlan Load(int? launchSchemaVersion, SourceRuntimeMapBindingReference? reference)
    {
        if (launchSchemaVersion != LaunchSchemaVersion || reference is null)
            throw new InvalidDataException("source_world_launch_schema2_binding_required");
        if (string.IsNullOrEmpty(reference.ConfigurationPath) || !Path.IsPathFullyQualified(reference.ConfigurationPath) ||
            string.IsNullOrEmpty(reference.DefinitionInputsRoot) || !Path.IsPathFullyQualified(reference.DefinitionInputsRoot))
            throw new InvalidDataException("source_binding_absolute_input_required");
        byte[] configuration = ReadBounded(reference.ConfigurationPath, SourceRuntimeMapBindingCompiler.MaximumConfigurationBytes);
        if (reference.ConfigurationSha256 is not { Length: 64 } ||
            Convert.ToHexString(SHA256.HashData(configuration)).ToLowerInvariant() != reference.ConfigurationSha256)
            throw new InvalidDataException("source_binding_configuration_sha256");
        string root = reference.DefinitionInputsRoot;
        var pins = SourceMapDefinitionCompiler.RequiredInputs;
        // Exact existing checkpoint layout; three original GS witnesses, one derived directory. No copies or generated replacement.
        var definitions = SourceMapDefinitionCompiler.Compile(new(
            ReadBounded(Path.Combine(root, "raw", "maps__map_list.ini"), pins[0].ByteCount),
            ReadBounded(Path.Combine(root, "raw", "servercfg.ini"), pins[1].ByteCount),
            ReadBounded(Path.Combine(root, "raw", "maps__worldset_1.ini"), pins[2].ByteCount),
            ReadBounded(Path.Combine(root, "effective-map-catalog.json"), pins[3].ByteCount)));
        return SourceRuntimeMapBindingCompiler.Compile(configuration, definitions);
    }
    private static byte[] ReadBounded(string path, int limit)
    {
        using var input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        long length = input.Length;
        if (length < 1 || length > limit) throw new InvalidDataException("source_binding_file_budget");
        byte[] bytes = new byte[checked((int)length)]; input.ReadExactly(bytes);
        if (input.ReadByte() != -1 || input.Length != length) throw new InvalidDataException("source_binding_file_changed");
        return bytes;
    }
}
