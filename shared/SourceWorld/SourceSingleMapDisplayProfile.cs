using System.Security.Cryptography;
using Jianxia2.Shared.ConfiguredWorld;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.SourceWorld;

// A separate type, never an accepted SourceWorldIdentity or a runtime startup plan.
public sealed record SourceSingleMapPlanIdentity(string Domain,string ConfigurationSha256,string NavigationSha256,string PlanSha256);
public sealed class SourceSingleMapDisplayPlan
{
    public SourceSingleMapPlanIdentity Identity {get;}
    public MobileMapDefinition Definition {get;}
    public NewSourceSpawnDisplayProjection Projection {get;}
    public string SourceRevisionSha1 {get;}
    public string SourceDefinitionIdentitySha256 {get;}
    public string DefinitionPlanIdentitySha256 {get;}
    public bool RuntimeActivationSupported => false;
    public bool RuntimeReady => false;
    public bool EnablesTravel => false;
    public bool EnablesCombat => false;
    public bool EnablesTasks => false;
    public int PlayerCapacity => 1;
    public int RetainedFixtureCount => 0;
    public string SavePolicy => "NEW-single-map-fresh-only-v1";
    public string SourcePopulationReadiness => "RequiresSourceInventoryAndVisualPlan";
    internal SourceSingleMapDisplayPlan(SourceSingleMapPlanIdentity identity,MobileMapDefinition map,
        NewSourceSpawnDisplayProjection projection,string revision,string sourceIdentity,string definitionIdentity)
    {Identity=identity;Definition=map;Projection=projection;SourceRevisionSha1=revision;SourceDefinitionIdentitySha256=sourceIdentity;DefinitionPlanIdentitySha256=definitionIdentity;}
}

/// <summary>Strict, bounded shared domain compiler; no Host/source-parser dependency and no launch capability.
/// Original source-map witnesses are independently checked by the Host-side binding compiler.</summary>
public static class SourceSingleMapDisplayProfile
{
    public const string Profile="NEW-source-single-map-display-v1";
    public const string PlanDomain="NEW-source-single-map-domain-plan-v1";
    public const int MaximumConfigurationBytes=32768,MaximumNavigationBytes=64*1024*1024;
    private sealed record Configuration(int? Version,string? Profile,string? Stage,string? AssociationPolicy,string? HistoricalForeignKeyStatus,
        Source? Source,Client? Client,Navigation? Navigation,Projection? Projection,Entry? Entry,Capabilities? Capabilities,Budget? Budget,string? SavePolicy,string? PopulationState);
    private sealed record Source(int? GsMapId,string? RevisionSha1,string? DefinitionPlanIdentitySha256,string? DefinitionIdentitySha256);
    private sealed record Client(uint? MapId,uint? ResourceMapId,string? ResourceName,string? Scene,string? RevisionSha1,string? WorlddbSha256,string? SceneSha256);
    private sealed record Navigation(string? ExportSha256,string? NativeAsset,string? NativeSha256,string? NativeGuid);
    private sealed record Projection(string? PolicyId,string? Units,int? NativeAnchorX,int? NativeAnchorY,double? MetricAnchorX,double? MetricAnchorZ,double? MetricUnitsPerScriptX,double? MetricUnitsPerScriptY);
    private sealed record Entry(string? PolicyId,string? EvidenceKind,int? OriginalArrivalId,string? SourceScriptGitBlob,int? NativeX,int? NativeY,double? MetricX,double? MetricZ,int? ReferenceNpcSpawnId);
    private sealed record Capabilities(bool? Travel,bool? Combat,bool? Tasks,bool? EquipmentPreview,bool? SourceOwnerMotion);
    private sealed record Budget(int? Players,int? RetainedFixtures);
    public static SourceSingleMapDisplayPlan Compile(ReadOnlyMemory<byte> configuration,string expectedConfigurationSha256,ReadOnlyMemory<byte> navigation)
    {
        if(configuration.Length is <1 or >MaximumConfigurationBytes||navigation.Length is <1 or >MaximumNavigationBytes)throw Bad("input_budget");
        // Length is checked before copying caller-owned memory. All subsequent checks use these snapshots.
        byte[] rawConfig=configuration.ToArray(),navBytes=navigation.ToArray();
        byte[] config=NewConfiguredJsonInput.Snapshot(rawConfig);
        // expectedConfigurationSha256 remains only for source/API compatibility.
        string configurationSemantic=NewConfiguredJsonInput.SemanticIdentity(config,8);
        string rawConfigurationIdentity=RawIdentity(rawConfig);
        string compatibleConfiguration=CompatibleIdentity(configurationSemantic,false,rawConfigurationIdentity);
        // A known published compatibility ID is selected only with its full semantic witness.
        // A caller's actual matching legacy raw ID wins, preserving pre-existing custom formatting.
        bool knownProfile=expectedConfigurationSha256==compatibleConfiguration&&
            (configurationSemantic is "dcf037fcf5f63a9be0b091fc5f8827d0bfe23ebec66a004dd18a8988f243ea29" or "713fa4a295395d5fa52dbdff324f21c5edbb67e6a1f6312f90793c02ac6ce02f");
        string configSha=knownProfile?compatibleConfiguration:rawConfigurationIdentity;
        string navigationIdentity=knownProfile?NavigationIdentity(navBytes):RawIdentity(navBytes);
        Configuration c;
        try
        {
            using var document=JsonDocument.Parse(config,new JsonDocumentOptions{MaxDepth=8});Unique(document.RootElement);
            c=JsonSerializer.Deserialize<Configuration>(config,new JsonSerializerOptions(JsonSerializerDefaults.Web)
            {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8})??throw Bad("null");
        }
        catch(JsonException parseError){throw new InvalidDataException("single_map_json",parseError);}
        if(c.Version!=1||c.Profile!=Profile||c.Stage!="domain-plan-only"||c.AssociationPolicy is not ("NEW-manual-cross-version-semantic-arrival-pair" or "NEW-manual-cross-version-semantic-npc-anchor-pair")||
            c.HistoricalForeignKeyStatus!="UNKNOWN"||c.SavePolicy!="NEW-single-map-fresh-only-v1"||c.PopulationState!="RequiresSourceInventoryAndVisualPlan")throw Bad("policy");
        var s=c.Source??throw Bad("source_missing");var client=c.Client??throw Bad("client_missing");var n=c.Navigation??throw Bad("navigation_missing");
        var p=c.Projection??throw Bad("projection_missing");var e=c.Entry??throw Bad("entry_missing");var caps=c.Capabilities??throw Bad("capabilities_missing");var budget=c.Budget??throw Bad("budget_missing");
        if(s.GsMapId is not >0||client.MapId is not (>0 and <=65535)||client.ResourceMapId is not >0)throw Bad("map_ids");
        Hex(s.RevisionSha1,40);Hex(s.DefinitionPlanIdentitySha256,64);Hex(s.DefinitionIdentitySha256,64);Hex(client.RevisionSha1,40);Hex(client.WorlddbSha256,64);Hex(client.SceneSha256,64);
        if(client.ResourceName is not {Length:>0 and <=100} name||!name.All(ch=>char.IsAsciiLetterOrDigit(ch)||ch=='_')||
            client.Scene!=$"Assets/AssetUse/Scene/{client.ResourceMapId}_{name}.unity")throw Bad("resource_path");
        if(n.NativeAsset is not {Length:>0 and <=240} asset||!asset.StartsWith("Assets/NavMeshData/",StringComparison.Ordinal)||!asset.EndsWith(".asset",StringComparison.Ordinal)||
            asset.Contains("..",StringComparison.Ordinal)||asset.Contains('\\')||asset.Any(ch=>!(char.IsAsciiLetterOrDigit(ch)||ch is '/' or '_' or '.' or '-'))||asset.Contains("//",StringComparison.Ordinal))throw Bad("native_asset_path");
        Hex(n.ExportSha256,64);Hex(n.NativeSha256,64);Hex(n.NativeGuid,32);
        if(caps.Travel!=false||caps.Combat!=false||caps.Tasks!=false||caps.EquipmentPreview!=false||caps.SourceOwnerMotion!=false||budget.Players!=1||budget.RetainedFixtures!=0)throw Bad("capability_or_budget");
        NewPolicy(p.PolicyId);NewPolicy(e.PolicyId);
        if(p.Units!="native-int32-div32-to-unity-xz-metres"||p.NativeAnchorX is not int ax||p.NativeAnchorY is not int ay||
            !Metric(p.MetricAnchorX)||!Metric(p.MetricAnchorZ)||!Scale(p.MetricUnitsPerScriptX)||!Scale(p.MetricUnitsPerScriptY))throw Bad("projection");
        bool arrival=c.AssociationPolicy=="NEW-manual-cross-version-semantic-arrival-pair"&&e.EvidenceKind=="original-client-arrival-with-gs-script-semantic-pair"&&e.OriginalArrivalId is >0&&e.ReferenceNpcSpawnId is null;
        bool npcAnchor=c.AssociationPolicy=="NEW-manual-cross-version-semantic-npc-anchor-pair"&&e.EvidenceKind=="NEW-audited-npc-anchor-projected-fresh-entry"&&e.OriginalArrivalId is null&&e.ReferenceNpcSpawnId is >0;
        if((!arrival&&!npcAnchor)||e.NativeX is not int nx||e.NativeY is not int ny||
            nx%32!=0||ny%32!=0||!Metric(e.MetricX)||!Metric(e.MetricZ))throw Bad("entry");
        Hex(e.SourceScriptGitBlob,40);
        // Match Project's binary32 display semantics exactly, not an unbounded relative tolerance.
        // The arrival may differ from the projection anchor, but both descriptions must locate the same point.
        float entryX=(float)e.MetricX!.Value,entryZ=(float)e.MetricZ!.Value;
        float projectedEntryX=(float)(p.MetricAnchorX!.Value+((double)nx-ax)*p.MetricUnitsPerScriptX!.Value/32);
        float projectedEntryZ=(float)(p.MetricAnchorZ!.Value+((double)ny-ay)*p.MetricUnitsPerScriptY!.Value/32);
        if(!float.IsFinite(projectedEntryX)||!float.IsFinite(projectedEntryZ)||
            BitConverter.SingleToInt32Bits(projectedEntryX)!=BitConverter.SingleToInt32Bits(entryX)||
            BitConverter.SingleToInt32Bits(projectedEntryZ)!=BitConverter.SingleToInt32Bits(entryZ))throw Bad("entry_projection_mismatch");
        try
        {
            using var doc=JsonDocument.Parse(NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(navBytes,true)));var root=doc.RootElement;Unique(root);var nav=root.GetProperty("navigation");var original=nav.GetProperty("source");
            if(root.GetProperty("schemaVersion").GetInt32()!=1||nav.GetProperty("kind").GetString()!="unity-native-navmesh-v16"||
                original.GetProperty("scene").GetString()!=client.Scene||original.GetProperty("commit").GetString()!=client.RevisionSha1||
                original.GetProperty("asset").GetString()!=asset||original.GetProperty("guid").GetString()!=n.NativeGuid)
                throw Bad("navigation_source");
            var mesh=NavigationMesh.FromJson(nav);
            if(!mesh.IsNative||!mesh.Contains(entryX,entryZ))throw Bad("entry_not_walkable");
        }
        catch(Exception error) when(error is JsonException or KeyNotFoundException or InvalidOperationException or FormatException)
        {throw new InvalidDataException("single_map_navigation_decode",error);}
        var projection=NewSourceSpawnDisplayProjection.ExplicitAffine(p.PolicyId!,s.GsMapId.Value,checked((int)client.MapId.Value),new(ax,ay),p.MetricAnchorX!.Value,p.MetricAnchorZ!.Value,p.MetricUnitsPerScriptX!.Value,p.MetricUnitsPerScriptY!.Value);
        // Known published profiles have semantic compatibility aliases. Unknown legacy profiles
        // deliberately retain their original raw-content identity; no implicit save migration.
        string identity=SourceSpawnIdentity.Digest(w=>{w.Write(PlanDomain);w.Write(configSha);w.Write(navigationIdentity);w.Write(projection.IdentitySha256);});
        var map=MobileMapDefinition.CreateSingleMapDomain(client.MapId.Value,s.GsMapId.Value,client.ResourceMapId.Value,name,
            Profile+":"+identity,entryX,entryZ,nx/32,ny/32);
        return new(new(PlanDomain,configSha,navigationIdentity,identity),map,projection,s.RevisionSha1!,s.DefinitionIdentitySha256!,s.DefinitionPlanIdentitySha256!);
    }
    // Compare actual navigation content at later consumers; not an accepted-resource pin.
    public static string NavigationIdentity(ReadOnlyMemory<byte> navigation)
    {
        if(navigation.Length is <1 or >MaximumNavigationBytes)throw Bad("navigation_budget");
        byte[] snapshot=navigation.ToArray();
        return CompatibleIdentity(NewConfiguredJsonInput.SemanticIdentity(NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(snapshot,true)),32),true,RawIdentity(snapshot));
    }
    // Explicit compatibility aliases for the two published domain profiles. These are not
    // accepted-file pins: unrecognized profiles keep their original dynamic raw identity behavior.
    // No preset byte gate is restored: raw hashes identify actual snapshots, not accepted artifacts.
    // Aliases preserve known save/profile bytes; the caller-supplied old hash is never trusted.
    private static string RawIdentity(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static string CompatibleIdentity(string semantic,bool navigation,string legacyRaw)=> (navigation,semantic) switch
    {
        (false,"dcf037fcf5f63a9be0b091fc5f8827d0bfe23ebec66a004dd18a8988f243ea29")=>"d6bab4961d65c62e3fb4c436421907934a6673a3c924338fc826f5ddc877ce57", // gs100-map25-domain-v1.json
        (true,"9bc11d09d492e2758a2a43c308b77910f33e5f6392928a8b92086063115713e2")=>"ff2144f41bddeb2e9f55f1076893e7d0776a91b9bfab05b5f1fdf8866e6ad293",
        (false,"713fa4a295395d5fa52dbdff324f21c5edbb67e6a1f6312f90793c02ac6ce02f")=>"04b91e5f67629cf6521fef5fa6cef93d761a4a20525c27d9c323750ab7b01590", // gs108-map9-domain-v1.json
        (true,"1c8bfa23f9f28025c1d382d811fd97a9604bfcb405538848177842cc24e59f45")=>"ad89a2aecd60c3f48de0c43c233cdba54d5192210b003da5f468a97b30fdff9d",
        _=>legacyRaw
    };
    private static bool Metric(double? x)=>x is double v&&double.IsFinite(v)&&Math.Abs(v)<=100000;
    private static bool Scale(double? x)=>x is double v&&double.IsFinite(v)&&Math.Abs(v)>=.000001&&Math.Abs(v)<=100;
    private static void NewPolicy(string? x){if(x is not {Length:>4 and <=160}||!x.StartsWith("NEW-",StringComparison.Ordinal)||x.Any(char.IsControl))throw Bad("new_policy_required");}
    private static void Hex(string? s,int n){if(s?.Length!=n||s.Any(ch=>!(ch is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("hex_pin");}
    private static void Unique(JsonElement value)
    {
        if(value.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!seen.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}
        else if(value.ValueKind==JsonValueKind.Array)foreach(var item in value.EnumerateArray())Unique(item);
    }
    private static InvalidDataException Bad(string code)=>new("single_map_"+code);
}

