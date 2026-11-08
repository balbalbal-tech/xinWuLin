using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Native-only by default; explicit isolated NEW168 point-road tests never replace original navigation. Never opens a GS map or executes source scripts.</summary>
public sealed class NewConfiguredWorldCatalog
{
    public const int MaximumConfigurationBytes=4*1024*1024,MaximumNavigationBytes=64*1024*1024;
    private readonly IReadOnlyDictionary<uint,NewConfiguredMap> rows;
    private readonly IReadOnlyDictionary<uint,NavigationMesh> navigation;
    private readonly IReadOnlyDictionary<uint,NewConfiguredWorldRoadNavigationAdapter> experimental;
    public IReadOnlyList<NewConfiguredMap> ExperimentalNavigationCandidates{get;}
    private readonly IReadOnlySet<uint> experimentalRuntime;
    public NewConfiguredWorldNavigationUse NavigationUse{get;}
    public int NativeNavigationCount=>navigation.Count;
    public string IdentitySha256{get;}
    public string UnityRevision{get;}
    public string? MapSourceContractIdentity{get;}
    public bool RequiresTravelAdmission(uint id)=>MapSourceContractIdentity is not null&&NewConfiguredMapSourceContracts.RequiresTravelAdmission(id);
    public IReadOnlyList<NewConfiguredMap> Maps{get;}
    public IReadOnlyList<NewConfiguredMap> PlayableMaps{get;}
    public bool OriginalGsPairingRecovered=>false;
    private NewConfiguredWorldCatalog(string identity,string revision,NewConfiguredMap[] maps,Dictionary<uint,NavigationMesh> nav,Dictionary<uint,NewConfiguredWorldRoadNavigationAdapter>? road=null,NewConfiguredWorldNavigationUse use=NewConfiguredWorldNavigationUse.NativeOnly,HashSet<uint>? roadRuntime=null,string? sourceContractIdentity=null)
    {
        MapSourceContractIdentity=sourceContractIdentity;
        NavigationUse=use;experimentalRuntime=roadRuntime??new();
        IdentitySha256=identity;UnityRevision=revision;Maps=Array.AsReadOnly(maps);PlayableMaps=Array.AsReadOnly(maps.Where(m=>nav.ContainsKey(m.ClientMapId)||experimentalRuntime.Contains(m.ClientMapId)).ToArray());
        road??=new();experimental=new ReadOnlyDictionary<uint,NewConfiguredWorldRoadNavigationAdapter>(road);
        ExperimentalNavigationCandidates=Array.AsReadOnly(maps.Where(m=>road.ContainsKey(m.ClientMapId)).ToArray());
        rows=new ReadOnlyDictionary<uint,NewConfiguredMap>(maps.ToDictionary(m=>m.ClientMapId));navigation=new ReadOnlyDictionary<uint,NavigationMesh>(nav);
    }
    public static NewConfiguredWorldCatalog Load(string configurationPath,string mapsDirectory,NewConfiguredWorldNavigationUse use=NewConfiguredWorldNavigationUse.NativeOnly,bool semanticIdentity=false)
    {
        if(!Path.IsPathFullyQualified(configurationPath)||!Path.IsPathFullyQualified(mapsDirectory))throw Bad("absolute_paths_required");
        string root=Path.GetFullPath(mapsDirectory);
        return Compile(ReadBounded(configurationPath,MaximumConfigurationBytes),row=>ReadBounded(Path.Combine(root,row.ResourceName,"navigation.json.gz"),MaximumNavigationBytes),
            row=>ReadBounded(Path.Combine(root,row.ResourceName,NewConfiguredRoadProfileRegistry.Require(row.ClientMapId).ArtifactFile),2*1024*1024),use,semanticIdentity);
    }
    /// <summary>Explicit file-based opt-in. Existing Load never discovers this selection.</summary>
    public static NewConfiguredWorldCatalog LoadWithSourceContracts(string configurationPath,string mapsDirectory,string sourceContractsPath)
    {
        if(!Path.IsPathFullyQualified(configurationPath)||!Path.IsPathFullyQualified(mapsDirectory))throw Bad("absolute_paths_required");
        var contracts=NewConfiguredMapSourceContracts.Load(sourceContractsPath);
        string root=Path.GetFullPath(mapsDirectory);
        return CompileWithSourceContracts(ReadBounded(configurationPath,MaximumConfigurationBytes),
            row=>ReadBounded(Path.Combine(root,row.ResourceName,"navigation.json.gz"),MaximumNavigationBytes),contracts);
    }
    /// <summary>Snapshot callback permits a verified local cache without copying large asset bundles.</summary>
    public static NewConfiguredWorldCatalog Compile(ReadOnlyMemory<byte> configuration,Func<NewConfiguredMap,byte[]> readNavigation,Func<NewConfiguredMap,byte[]>? readExperimentalNavigation=null,NewConfiguredWorldNavigationUse use=NewConfiguredWorldNavigationUse.NativeOnly,bool semanticIdentity=false)
        =>CompileCore(configuration,readNavigation,readExperimentalNavigation,use,semanticIdentity,null);
    /// <summary>Explicit source-contract opt-in only. Does not promote unavailable rows or install resources.</summary>
    public static NewConfiguredWorldCatalog CompileWithSourceContracts(ReadOnlyMemory<byte> configuration,Func<NewConfiguredMap,byte[]> readNavigation,NewConfiguredMapSourceContracts sourceContracts)
    {
        ArgumentNullException.ThrowIfNull(sourceContracts);
        return CompileCore(configuration,readNavigation,null,NewConfiguredWorldNavigationUse.NativeOnly,true,sourceContracts);
    }
    private static NewConfiguredWorldCatalog CompileCore(ReadOnlyMemory<byte> configuration,Func<NewConfiguredMap,byte[]> readNavigation,Func<NewConfiguredMap,byte[]>? readExperimentalNavigation,NewConfiguredWorldNavigationUse use,bool semanticIdentity,NewConfiguredMapSourceContracts? sourceContracts)
    {
        ArgumentNullException.ThrowIfNull(readNavigation);
        if(!Enum.IsDefined(use))throw Bad("navigation_use");
        if(configuration.Length is <1 or >MaximumConfigurationBytes)throw Bad("configuration_budget");
        byte[] bytes=NewConfiguredJsonInput.Snapshot(configuration);NewConfiguredWorldConfiguration c;
        try
        {
            using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});Unique(document.RootElement);
            c=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)??throw Bad("configuration_null");
        }
        catch(JsonException e){throw new InvalidDataException("configured_world_json",e);}
        if(c.Version!=1||c.Profile!=NewConfiguredWorldContract.Profile||c.OriginalGsPairingRecovered||c.MapIdentityPolicy!="NEW-client-resource-namespace-not-original-GS")throw Bad("profile");
        Hex(c.UnityRevision,40);Hex(c.WorlddbSha256,64);
        if(c.Maps is not{Length:>0 and <=NewConfiguredWorldContract.MaximumMaps}||c.Maps.Any(m=>m is null))throw Bad("maps_budget");
        sourceContracts?.ValidateConfiguration(c);
        var navigationIdentities=new Dictionary<uint,string>();
        var ids=new HashSet<uint>();var runtime=new HashSet<int>();var nav=new Dictionary<uint,NavigationMesh>();var road=new Dictionary<uint,NewConfiguredWorldRoadNavigationAdapter>();var roadRuntime=new HashSet<uint>();
        foreach(var row in c.Maps)
        {
            if(row.RuntimeMapId!=NewConfiguredWorldContract.RuntimeMapId(row.ClientMapId)||!ids.Add(row.ClientMapId)||!runtime.Add(row.RuntimeMapId)||row.SceneId is 0 or >65535||
                !NewConfiguredWorldContract.ResourceNameValid(row.ResourceName)||row.DisplayName is not{Length:>0 and <=128}||row.DisplayName.Any(char.IsControl))throw Bad("map_identity");
            NewConfiguredWorldNavigationPolicy.ValidateSelection(row,c.Profile,c.UnityRevision);
            if(row.ExperimentalNavigation is not null)
            {
                if(readExperimentalNavigation is null)throw Bad("experimental_reader_required");
                byte[] candidate=readExperimentalNavigation(row)??throw Bad("experimental_candidate_missing");
                if(candidate.Length is <1 or >2*1024*1024)throw Bad("experimental_candidate_budget");candidate=(byte[])candidate.Clone();
                road.Add(row.ClientMapId,NewConfiguredWorldRoadNavigationAdapter.Compile(row,c.Profile,c.UnityRevision,candidate));
                if(semanticIdentity)navigationIdentities.Add(row.ClientMapId,NewConfiguredJsonInput.NavigationIdentity(candidate,false));
                if(NewConfiguredWorldNavigationUseParser.AllowsRoadMap(use,row.ClientMapId))
                {NewConfiguredWorldNavigationPolicy.RequireRuntimeAdmission(row,use);roadRuntime.Add(row.ClientMapId);}
            }
            if(row.Availability!=NewConfiguredWorldContract.NavigationReady)
            {
                if(row.Availability is not("NotConverted" or "SourceReferenceConversionFailed")||row.NavigationSha256 is not null||row.EntryX is not null||row.EntryZ is not null||row.EntryPolicy is not null)throw Bad("unavailable_map");
                continue;
            }
            Hex(row.NavigationSha256,64);
            if(row.EntryX is not double x||row.EntryZ is not double z||!NewConfiguredWorldContract.Finite(x)||!NewConfiguredWorldContract.Finite(z))throw Bad("entry_policy");
            if(sourceContracts?.AppliesTo(row.ClientMapId)==true)sourceContracts.ValidateEntry(row);
            else if(row.EntryPolicy!="NEW-largest-native-polygon-center-v1")throw Bad("entry_policy");
            byte[] supplied=readNavigation(row);
            if(supplied is null||supplied.Length is <1 or >MaximumNavigationBytes)throw Bad("navigation_budget");
            byte[] snapshot=(byte[])supplied.Clone();
            if(snapshot is null||snapshot.Length is <1 or >MaximumNavigationBytes)throw Bad("navigation_pin");
            byte[] decoded=NewConfiguredJsonInput.Snapshot(NavigationMesh.DecodePayload(snapshot,true));
            using var document=JsonDocument.Parse(decoded);var root=document.RootElement;Unique(root);
            var n=root.GetProperty("navigation");var source=n.GetProperty("source");
            if(root.GetProperty("schemaVersion").GetInt32()!=1||n.GetProperty("kind").GetString()!="unity-native-navmesh-v16"||source.GetProperty("scene").GetString()!=row.SceneIdentity||source.GetProperty("commit").GetString()!=(sourceContracts?.ResourceRevisionFor(row,c.UnityRevision)??c.UnityRevision))throw Bad("navigation_identity");
            sourceContracts?.ValidateNavigation(row,decoded,root);
            var mesh=NavigationMesh.FromJson(n);
            if(!mesh.IsNative||!mesh.Contains((float)x,(float)z))throw Bad("entry_not_walkable");
            nav.Add(row.ClientMapId,mesh);
            if(semanticIdentity)navigationIdentities.Add(row.ClientMapId,NewConfiguredJsonInput.NavigationIdentity(snapshot,true));
        }
        if(!roadRuntime.SetEquals(NewConfiguredWorldNavigationUseParser.RequiredRoadMapIds(use)))throw Bad("road_test_requires_exact_explicit_selection");
        if(nav.Count==0)throw Bad("no_playable_maps");
        string identity=semanticIdentity?NewConfiguredJsonInput.CatalogIdentity(bytes,use,navigationIdentities):Sha(configuration.ToArray());
        if(sourceContracts is not null)identity=sourceContracts.CatalogIdentity(bytes,navigationIdentities);
        return new(identity,c.UnityRevision,c.Maps.OrderBy(m=>m.ClientMapId).ToArray(),nav,road,use,roadRuntime,sourceContracts?.IdentitySha256);
    }
    /// <summary>Additional client bundle/texture closure can only restrict the explicitly selected navigation set, never add maps.</summary>
    public NewConfiguredWorldCatalog WithPlayableRestriction(IReadOnlySet<uint> allowed)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        if(allowed.Any(id=>!navigation.ContainsKey(id)&&!experimentalRuntime.Contains(id)))throw Bad("restriction_cannot_add_maps");
        return new(IdentitySha256,UnityRevision,Maps.ToArray(),navigation.Where(p=>allowed.Contains(p.Key)).ToDictionary(p=>p.Key,p=>p.Value),experimental.ToDictionary(p=>p.Key,p=>p.Value),NavigationUse,experimentalRuntime.Where(allowed.Contains).ToHashSet(),MapSourceContractIdentity);
    }
    public NewConfiguredNavigationStatus NavigationStatus(uint id)=>NewConfiguredWorldNavigationPolicy.Describe(rows.TryGetValue(id,out var row)?row:throw Bad("unknown_map"),navigation.ContainsKey(id),experimental.ContainsKey(id),experimentalRuntime.Contains(id));
    // Evaluation alone grants no runtime capability; runtime queries require the separate explicit isolated selection.
    public NewConfiguredWorldRoadNavigationAdapter? ExperimentalNavigationForEvaluation(uint id)=>experimental.GetValueOrDefault(id);
    public NewConfiguredMap? Find(uint clientMapId)=>rows.GetValueOrDefault(clientMapId);
    public NewConfiguredMap RequirePlayable(uint clientMapId)=>(navigation.ContainsKey(clientMapId)||experimentalRuntime.Contains(clientMapId))?rows[clientMapId]:throw Bad("map_unavailable");
    public bool Contains(uint map,double x,double z)=>NewConfiguredWorldContract.Finite(x)&&NewConfiguredWorldContract.Finite(z)&&(experimentalRuntime.Contains(map)?experimental[map].Contains(x,z):navigation.TryGetValue(map,out var nav)&&nav.Contains((float)x,(float)z));
    public bool ContainsSegment(uint map,double fromX,double fromZ,double toX,double toZ)=>Contains(map,fromX,fromZ)&&Contains(map,toX,toZ)&&(experimentalRuntime.Contains(map)?experimental[map].ContainsSegment(fromX,fromZ,toX,toZ):navigation[map].ContainsSegment(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ)));
    public IReadOnlyList<Vec3>? FindPath(uint map,double fromX,double fromZ,double toX,double toZ)
    {
        if(!Contains(map,fromX,fromZ)||!Contains(map,toX,toZ))return null;
        if(experimentalRuntime.Contains(map))
        {
            var exact=FindAuthoritativePath(map,fromX,fromZ,toX,toZ);if(exact is null)return null;
            var quantized=exact.Select(p=>new Vec3((float)p.X,(float)p.Y,(float)p.Z)).ToArray();
            double qx=fromX,qz=fromZ;foreach(var p in quantized){if(!ContainsSegment(map,qx,qz,p.X,p.Z))return null;qx=p.X;qz=p.Z;}
            return Array.AsReadOnly(quantized); // Float callers reject lossy boundary paths; authority uses doubles below.
        }
        var path=navigation[map].FindPath(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ));
        if(path is null||path.Count is <1 or >NewConfiguredWorldContract.MaximumPathPoints)return null;
        double length=0,x=fromX,z=fromZ;
        foreach(var p in path){if(!ContainsSegment(map,x,z,p.X,p.Z))return null;length+=Math.Sqrt((x-p.X)*(x-p.X)+(z-p.Z)*(z-p.Z));if(length>NewConfiguredWorldContract.MaximumPathLength)return null;x=p.X;z=p.Z;}
        return Array.AsReadOnly(path.ToArray());
    }
    public IReadOnlyList<NewConfiguredWorldPathPoint>? FindAuthoritativePath(uint map,double fromX,double fromZ,double toX,double toZ)
    {
        if(experimentalRuntime.Contains(map))
            return experimental[map].FindPath(fromX,fromZ,toX,toZ)?.Select(p=>new NewConfiguredWorldPathPoint(p.X,p.Y,p.Z)).ToArray();
        return FindPath(map,fromX,fromZ,toX,toZ)?.Select(p=>new NewConfiguredWorldPathPoint(p.X,p.Y,p.Z)).ToArray();
    }
    public bool TryResolveMovementStep(uint map,double fromX,double fromZ,double toX,double toZ,out NewConfiguredWorldPathPoint resolved)
    {
        resolved=default;
        if(experimentalRuntime.Contains(map))
        {if(!experimental[map].TryResolvePointStep(fromX,fromZ,toX,toZ,out var p))return false;resolved=new(p.X,p.Y,p.Z);return true;}
        if(!ContainsSegment(map,fromX,fromZ,toX,toZ))return false;resolved=new(toX,0,toZ);return true;
    }
    public NewConfiguredWorldPosition Entry(uint id,long epoch=1,long revision=1)
    {var m=RequirePlayable(id);var position=new NewConfiguredWorldPosition(id,m.RuntimeMapId,epoch,revision,NewConfiguredWorldNavigationPolicy.ConfiguredEntry(m).X,NewConfiguredWorldNavigationPolicy.ConfiguredEntry(m).Z);NewConfiguredWorldContract.Validate(position);return position;}
    private static byte[] ReadBounded(string path,int maximum)
    {
        using var input=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);long length=input.Length;
        if(length is <1||length>maximum)throw Bad("file_budget");byte[] bytes=new byte[(int)length];input.ReadExactly(bytes);if(input.ReadByte()!=-1)throw Bad("file_changed");return bytes;
    }
    private static string Sha(byte[] bytes)=>Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
    private static void Hex(string? value,int n){if(value?.Length!=n||value.Any(c=>!(c is >= '0' and <= '9' or >= 'a' and <= 'f')))throw Bad("digest");}
    private static void Unique(JsonElement value)
    {if(value.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in value.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_property");Unique(p.Value);}}else if(value.ValueKind==JsonValueKind.Array)foreach(var v in value.EnumerateArray())Unique(v);}
    private static InvalidDataException Bad(string reason)=>new("configured_world_"+reason);
}
