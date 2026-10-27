using Jianxia2.Shared.ConfiguredWorld;
using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
using Jianxia2.SourceMapDefinitions;

namespace Jianxia2.BusinessHost;

/// <summary>NEW launch schema 2 references. Definition inputs are bounded and structurally cross-checked.</summary>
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

    internal static SourceRuntimeMapBindingPlan FromSingleMap(Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayPlan domain,SourceMapDefinitionPlan definitions)
    {
        var source=definitions.Find(domain.Definition.SourceGsMapId)??throw Bad("single_map_definition_missing");
        if(definitions.IdentitySha256!=domain.DefinitionPlanIdentitySha256||source.IdentitySha256!=domain.SourceDefinitionIdentitySha256||source.SourceRevisionSha1!=domain.SourceRevisionSha1)
            throw Bad("single_map_definition_identity");
        const string key="NEW-prepared-single-map-source-binding";
        var binding=new SourceRuntimeMapBinding(key,source,domain.Definition,domain.Projection,definitions.IdentitySha256,domain.Identity.ConfigurationSha256);
        return new(domain.Identity.ConfigurationSha256,definitions.IdentitySha256,[binding],key,true);
    }
    public static SourceRuntimeMapBindingPlan Compile(ReadOnlyMemory<byte> json, SourceMapDefinitionPlan definitions)
        =>Compile(json,definitions,null);
    // Explicit historical compatibility selection, not an expected-resource admission gate.
    public static SourceRuntimeMapBindingPlan Compile(ReadOnlyMemory<byte> json, SourceMapDefinitionPlan definitions,string? expectedConfigurationIdentity)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        if (json.Length is < 1 or > MaximumConfigurationBytes) throw Bad("configuration_budget");
        byte[] rawSnapshot=json.ToArray();
        byte[] snapshot = NewConfiguredJsonInput.Snapshot(rawSnapshot);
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
        string configurationSha = ConfigurationIdentity(snapshot,rawSnapshot,expectedConfigurationIdentity);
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

    public const string CandidatePolicyId = "NEW-offline-source-map-candidate-v3";
    public const string NorthProjectionPolicyId = "NEW-gs108-map9-portal119-selected-arrival-display-v1";
    private sealed record CandidateConfiguration(int Version,string? PolicyId,bool? OfflineOnly,
        string? AssociationPolicy,string? HistoricalForeignKeyStatus,string? DefinitionPlanIdentitySha256,
        BindingRow? Binding,string? NavigationSha256,string? NativeNavigationSha256,string? SceneSha256,
        string? WorlddbSha256,string? GsArrivalScriptGitBlob,int? TeleportPointId);

    /// <summary>Explicit diagnostic consumer. The distinct result cannot be passed to runtime startup.
    /// Actual bounded configuration and navigation semantics are validated before use. No file is reopened.</summary>
    public static SourceMapCandidateDiagnostic CompileCandidateDiagnostic(ReadOnlyMemory<byte> json,string expectedConfigurationSha256,
        SourceMapDefinitionPlan definitions,ReadOnlyMemory<byte> navigation)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        if(json.Length is <1 or >MaximumConfigurationBytes || navigation.Length is <1 or >64*1024*1024)
            throw Bad("candidate_budget");
        byte[] rawSnapshot=json.ToArray(),navSnapshot=navigation.ToArray();
        byte[] snapshot=NewConfiguredJsonInput.Snapshot(rawSnapshot);
        string configSha=Convert.ToHexString(SHA256.HashData(rawSnapshot)).ToLowerInvariant();
        CandidateConfiguration c;
        try
        {
            using var doc=JsonDocument.Parse(snapshot,new JsonDocumentOptions{MaxDepth=8});RequireUnique(doc.RootElement);
            c=JsonSerializer.Deserialize<CandidateConfiguration>(snapshot,new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8})??throw Bad("candidate_null");
        }
        catch(JsonException e){throw new InvalidDataException("source_binding_candidate_json",e);}
        if(c.Version!=3||c.PolicyId!=CandidatePolicyId||c.OfflineOnly!=true||
            c.AssociationPolicy!="NEW-manual-cross-version-semantic-arrival-pair"||c.HistoricalForeignKeyStatus!="UNKNOWN")throw Bad("candidate_policy");
        if(c.DefinitionPlanIdentitySha256!=definitions.IdentitySha256)throw Bad("candidate_definition_plan");
        // Historical file hashes remain provenance metadata, not resource admission pins.
        foreach(var value in new[]{c.NavigationSha256,c.NativeNavigationSha256,c.SceneSha256,c.WorlddbSha256})
            if(value is not {Length:64}||value.Any(x=>!(x is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("candidate_metadata");
        if(c.GsArrivalScriptGitBlob is not {Length:40}||c.GsArrivalScriptGitBlob.Any(x=>!(x is >= '0' and <= '9' or >= 'a' and <= 'f'))||c.TeleportPointId!=119)
            throw Bad("candidate_evidence");
        var row=c.Binding??throw Bad("candidate_binding_missing");
        var map=MobileMapDefinition.ResolveOfflineCandidate(9);
        var source=definitions.Find(108)??throw Bad("candidate_source_missing");
        if(row.Key!="gs108-map9-manual-arrival-candidate"||row.SourceGsMapId!=108||row.MobileMapId!=9||row.ResourceMapId!=10009||
            row.SourceDefinitionIdentitySha256!=source.IdentitySha256||!source.WorldsetSelection.SelectedCandidate||
            row.Admission!="DiagnosticOnly"||row.ProjectionState!="ApprovedNewPolicy"||row.ProjectionPolicyId!=NorthProjectionPolicyId)
            throw Bad("candidate_binding_identity");
        var a=row.Affine;
        if(a is null||a.NativeAnchorX!=44672||a.NativeAnchorY!=102464||a.MetricAnchorX!=map.BusinessAnchorX||
            a.MetricAnchorZ!=map.BusinessAnchorZ||a.MetricUnitsPerScriptX!=.32||a.MetricUnitsPerScriptY!=-.16)
            throw Bad("candidate_projection_policy");
        var projection=NewSourceSpawnDisplayProjection.ExplicitAffine(NorthProjectionPolicyId,108,9,new(44672,102464),
            map.BusinessAnchorX,map.BusinessAnchorZ,.32,-.16);
        if(row.ProjectionIdentitySha256!=projection.IdentitySha256)throw Bad("candidate_projection_identity");
        using var navDocument=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(navSnapshot,true)));
        RequireUnique(navDocument.RootElement);var nav=navDocument.RootElement.GetProperty("navigation");
        var navSource=nav.GetProperty("source");
        if(navDocument.RootElement.GetProperty("schemaVersion").GetInt32()!=1||navSource.GetProperty("scene").GetString()!=map.SceneIdentity||
            navSource.GetProperty("commit").GetString()!=NewConfiguredWorldNavigationPolicy.SourceRevision)throw Bad("candidate_navigation_source");
        var mesh=NavigationMesh.FromJson(nav);
        if(!mesh.IsNative||!mesh.Contains((float)map.BusinessAnchorX,(float)map.BusinessAnchorZ))throw Bad("candidate_entry_not_walkable");
        return new(configSha,source,map,projection,Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayProfile.NavigationIdentity(navSnapshot));
    }

    /// <summary>Phase-A domain plan only. Legacy Compile/Load still cannot launch this profile.</summary>
    public static Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayPlan CompileSingleMapPlan(
        ReadOnlyMemory<byte> configuration,string expectedConfigurationSha256,SourceMapDefinitionPlan definitions,
        ReadOnlyMemory<byte> navigation)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        var plan=Jianxia2.Shared.SourceWorld.SourceSingleMapDisplayProfile.Compile(configuration,expectedConfigurationSha256,navigation);
        var source=definitions.Find(plan.Definition.SourceGsMapId)??throw Bad("single_map_source_missing");
        if(plan.DefinitionPlanIdentitySha256!=definitions.IdentitySha256||plan.SourceDefinitionIdentitySha256!=source.IdentitySha256||
            plan.SourceRevisionSha1!=source.SourceRevisionSha1||!source.WorldsetSelection.SelectedCandidate)
            throw Bad("single_map_source_identity");
        return plan;
    }

    // Explicit alias only for the complete published v1 configuration semantics.
    // Unknown legacy profiles retain their actual raw identity; expected hashes are never aliases.
    private static string ConfigurationIdentity(byte[] snapshot,byte[] rawSnapshot,string? expectedIdentity)
    {
        string semantic=NewConfiguredJsonInput.SemanticIdentity(snapshot,8);
        return expectedIdentity=="b552c642cb3c46e07643f4a7e45aea117c491ff8a63f1b9616f5872abe1ea107"&&semantic=="c089e222271af5092f08522cc3d59716dd07cd0cc56ffff8b5cbae8b6999a88a"
            ?"b552c642cb3c46e07643f4a7e45aea117c491ff8a63f1b9616f5872abe1ea107":Convert.ToHexString(SHA256.HashData(rawSnapshot)).ToLowerInvariant();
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
        // reference.ConfigurationSha256 is retained deployment metadata, not a file gate.
        string root = reference.DefinitionInputsRoot;
        // Existing locator layout; byte ceilings are budgets, not historical artifact lengths.
        var definitions = SourceMapDefinitionCompiler.Compile(new(
            ReadBounded(Path.Combine(root, "raw", "maps__map_list.ini"), SourceMapDefinitionCompiler.MaximumIniBytes),
            ReadBounded(Path.Combine(root, "raw", "servercfg.ini"), SourceMapDefinitionCompiler.MaximumServerConfigBytes),
            ReadBounded(Path.Combine(root, "raw", "maps__worldset_1.ini"), SourceMapDefinitionCompiler.MaximumIniBytes),
            ReadBounded(Path.Combine(root, "effective-map-catalog.json"), SourceMapDefinitionCompiler.MaximumCatalogBytes)));
        return SourceRuntimeMapBindingCompiler.Compile(configuration, definitions,reference.ConfigurationSha256);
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

/// <summary>Offline candidate only: deliberately not a SourceRuntimeMapBindingPlan and not launch-loadable.</summary>
public sealed class SourceMapCandidateDiagnostic
{
    public string ConfigurationSha256 { get; }
    public SourceMapDefinition SourceDefinition { get; }
    public MobileMapDefinition MobileMap { get; }
    public NewSourceSpawnDisplayProjection Projection { get; }
    public string NavigationSha256 { get; }
    public bool ActivatesMaps => false;
    public bool RuntimeReady => false;
    public SourceMapKnowledge HistoricalForeignKey => SourceMapKnowledge.Unknown;
    public SourceMapKnowledge OriginalCoordinateProjection => SourceMapKnowledge.Unknown;
    internal SourceMapCandidateDiagnostic(string hash,SourceMapDefinition source,MobileMapDefinition map,
        NewSourceSpawnDisplayProjection projection,string navigationHash)
    {ConfigurationSha256=hash;SourceDefinition=source;MobileMap=map;Projection=projection;NavigationSha256=navigationHash;}
}

