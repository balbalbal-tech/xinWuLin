using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.Shared;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Loads only exact configured native navigation. Never opens a GS map or executes source scripts.</summary>
public sealed class NewConfiguredWorldCatalog
{
    public const int MaximumConfigurationBytes=4*1024*1024,MaximumNavigationBytes=64*1024*1024;
    private readonly IReadOnlyDictionary<uint,NewConfiguredMap> rows;
    private readonly IReadOnlyDictionary<uint,NavigationMesh> navigation;
    public string IdentitySha256{get;}
    public string UnityRevision{get;}
    public IReadOnlyList<NewConfiguredMap> Maps{get;}
    public IReadOnlyList<NewConfiguredMap> PlayableMaps{get;}
    public bool OriginalGsPairingRecovered=>false;
    private NewConfiguredWorldCatalog(string identity,string revision,NewConfiguredMap[] maps,Dictionary<uint,NavigationMesh> nav)
    {
        IdentitySha256=identity;UnityRevision=revision;Maps=Array.AsReadOnly(maps);PlayableMaps=Array.AsReadOnly(maps.Where(m=>nav.ContainsKey(m.ClientMapId)).ToArray());
        rows=new ReadOnlyDictionary<uint,NewConfiguredMap>(maps.ToDictionary(m=>m.ClientMapId));navigation=new ReadOnlyDictionary<uint,NavigationMesh>(nav);
    }
    public static NewConfiguredWorldCatalog Load(string configurationPath,string mapsDirectory)
    {
        if(!Path.IsPathFullyQualified(configurationPath)||!Path.IsPathFullyQualified(mapsDirectory))throw Bad("absolute_paths_required");
        string root=Path.GetFullPath(mapsDirectory);
        return Compile(ReadBounded(configurationPath,MaximumConfigurationBytes),row=>ReadBounded(Path.Combine(root,row.ResourceName,"navigation.json.gz"),MaximumNavigationBytes));
    }
    /// <summary>Snapshot callback permits a verified local cache without copying large asset bundles.</summary>
    public static NewConfiguredWorldCatalog Compile(ReadOnlyMemory<byte> configuration,Func<NewConfiguredMap,byte[]> readNavigation)
    {
        ArgumentNullException.ThrowIfNull(readNavigation);
        if(configuration.Length is <1 or >MaximumConfigurationBytes)throw Bad("configuration_budget");
        byte[] bytes=configuration.ToArray();NewConfiguredWorldConfiguration c;
        try
        {
            using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=16});Unique(document.RootElement);
            c=JsonSerializer.Deserialize<NewConfiguredWorldConfiguration>(bytes,NewConfiguredWorldContract.Json)??throw Bad("configuration_null");
        }
        catch(JsonException e){throw new InvalidDataException("configured_world_json",e);}
        if(c.Version!=1||c.Profile!=NewConfiguredWorldContract.Profile||c.OriginalGsPairingRecovered||c.MapIdentityPolicy!="NEW-client-resource-namespace-not-original-GS")throw Bad("profile");
        Hex(c.UnityRevision,40);Hex(c.WorlddbSha256,64);
        if(c.Maps is not{Length:>0 and <=NewConfiguredWorldContract.MaximumMaps}||c.Maps.Any(m=>m is null))throw Bad("maps_budget");
        var ids=new HashSet<uint>();var runtime=new HashSet<int>();var nav=new Dictionary<uint,NavigationMesh>();
        foreach(var row in c.Maps)
        {
            if(row.RuntimeMapId!=NewConfiguredWorldContract.RuntimeMapId(row.ClientMapId)||!ids.Add(row.ClientMapId)||!runtime.Add(row.RuntimeMapId)||row.SceneId is 0 or >65535||
                !NewConfiguredWorldContract.ResourceNameValid(row.ResourceName)||row.DisplayName is not{Length:>0 and <=128}||row.DisplayName.Any(char.IsControl))throw Bad("map_identity");
            if(row.Availability!=NewConfiguredWorldContract.NavigationReady)
            {
                if(row.Availability is not("NotConverted" or "SourceReferenceConversionFailed")||row.NavigationSha256 is not null||row.EntryX is not null||row.EntryZ is not null||row.EntryPolicy is not null)throw Bad("unavailable_map");
                continue;
            }
            Hex(row.NavigationSha256,64);
            if(row.EntryX is not double x||row.EntryZ is not double z||!NewConfiguredWorldContract.Finite(x)||!NewConfiguredWorldContract.Finite(z)||
                row.EntryPolicy!="NEW-largest-native-polygon-center-v1")throw Bad("entry_policy");
            byte[] supplied=readNavigation(row);
            if(supplied is null||supplied.Length is <1 or >MaximumNavigationBytes)throw Bad("navigation_budget");
            byte[] snapshot=(byte[])supplied.Clone();
            if(snapshot is null||snapshot.Length is <1 or >MaximumNavigationBytes||Sha(snapshot)!=row.NavigationSha256)throw Bad("navigation_pin");
            using var document=JsonDocument.Parse(NavigationMesh.DecodePayload(snapshot,true));var root=document.RootElement;Unique(root);
            var n=root.GetProperty("navigation");var source=n.GetProperty("source");
            if(root.GetProperty("schemaVersion").GetInt32()!=1||n.GetProperty("kind").GetString()!="unity-native-navmesh-v16"||source.GetProperty("scene").GetString()!=row.SceneIdentity||source.GetProperty("commit").GetString()!=c.UnityRevision)throw Bad("navigation_identity");
            var mesh=NavigationMesh.FromJson(n);
            if(!mesh.IsNative||!mesh.Contains((float)x,(float)z))throw Bad("entry_not_walkable");
            nav.Add(row.ClientMapId,mesh);
        }
        if(nav.Count==0)throw Bad("no_playable_maps");
        return new(Sha(bytes),c.UnityRevision,c.Maps.OrderBy(m=>m.ClientMapId).ToArray(),nav);
    }
    /// <summary>Additional client bundle/texture closure can only restrict native-nav admission, never add it.</summary>
    public NewConfiguredWorldCatalog WithPlayableRestriction(IReadOnlySet<uint> allowed)
    {
        ArgumentNullException.ThrowIfNull(allowed);
        if(allowed.Any(id=>!navigation.ContainsKey(id)))throw Bad("restriction_cannot_add_maps");
        return new(IdentitySha256,UnityRevision,Maps.ToArray(),navigation.Where(p=>allowed.Contains(p.Key)).ToDictionary(p=>p.Key,p=>p.Value));
    }
    public NewConfiguredMap? Find(uint clientMapId)=>rows.GetValueOrDefault(clientMapId);
    public NewConfiguredMap RequirePlayable(uint clientMapId)=>navigation.ContainsKey(clientMapId)?rows[clientMapId]:throw Bad("map_unavailable");
    public bool Contains(uint map,double x,double z)=>NewConfiguredWorldContract.Finite(x)&&NewConfiguredWorldContract.Finite(z)&&navigation.TryGetValue(map,out var nav)&&nav.Contains((float)x,(float)z);
    public bool ContainsSegment(uint map,double fromX,double fromZ,double toX,double toZ)=>Contains(map,fromX,fromZ)&&Contains(map,toX,toZ)&&navigation[map].ContainsSegment(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ));
    public IReadOnlyList<Vec3>? FindPath(uint map,double fromX,double fromZ,double toX,double toZ)
    {
        if(!Contains(map,fromX,fromZ)||!Contains(map,toX,toZ))return null;
        var path=navigation[map].FindPath(new((float)fromX,0,(float)fromZ),new((float)toX,0,(float)toZ));
        if(path is null||path.Count is <1 or >NewConfiguredWorldContract.MaximumPathPoints)return null;
        double length=0,x=fromX,z=fromZ;
        foreach(var p in path){if(!ContainsSegment(map,x,z,p.X,p.Z))return null;length+=Math.Sqrt((x-p.X)*(x-p.X)+(z-p.Z)*(z-p.Z));if(length>NewConfiguredWorldContract.MaximumPathLength)return null;x=p.X;z=p.Z;}
        return Array.AsReadOnly(path.ToArray());
    }
    public NewConfiguredWorldPosition Entry(uint id,long epoch=1,long revision=1)
    {var m=RequirePlayable(id);var position=new NewConfiguredWorldPosition(id,m.RuntimeMapId,epoch,revision,m.EntryX!.Value,m.EntryZ!.Value);NewConfiguredWorldContract.Validate(position);return position;}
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
