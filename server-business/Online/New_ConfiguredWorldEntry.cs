using System.Globalization;
using System.Text.Json;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

public sealed record NewConfiguredWorldLaunch(string Configuration,string Assets,string Population,string Save,int Port,uint? StartMap,NewConfiguredWorldNavigationUse NavigationUse=NewConfiguredWorldNavigationUse.NativeOnly,string? NpcSource=null);
public static class NewConfiguredWorldEntry
{
    public const string Flag="--configured-world-profile";
    public static bool Requested(string[] args)=>args.Any(a=>a.StartsWith("--configured-world",StringComparison.Ordinal));
    public static NewConfiguredWorldLaunch Parse(string[] args)
    {
        var allowed=new HashSet<string>(StringComparer.Ordinal){Flag,NewConfiguredWorldNavigationUseParser.Option,NewConfiguredNpcReadProtocol.SourceOption,"--configured-world-config","--configured-world-assets","--configured-world-population","--configured-world-start-map","--data-dir","--port"};
        var options=new Dictionary<string,string>(StringComparer.Ordinal);
        for(int i=0;i<args.Length;i+=2)
        {
            if(!allowed.Contains(args[i])||i+1>=args.Length||string.IsNullOrWhiteSpace(args[i+1])||args[i+1].StartsWith("--",StringComparison.Ordinal)||!options.TryAdd(args[i],args[i+1]))throw new ArgumentException("configured_world_launch_option");
        }
        string Required(string key)=>options.GetValueOrDefault(key)??throw new ArgumentException("configured_world_required:"+key);
        if(Required(Flag)!=NewConfiguredWorldContract.Profile)throw new ArgumentException("configured_world_profile");
        string Absolute(string key){var v=Required(key);if(!Path.IsPathFullyQualified(v))throw new ArgumentException("configured_world_absolute:"+key);return Path.GetFullPath(v);}
        if(!int.TryParse(options.GetValueOrDefault("--port","9007"),NumberStyles.None,CultureInfo.InvariantCulture,out int port)||port is <1024 or >65535)throw new ArgumentException("configured_world_port");
        uint? map=null;if(options.TryGetValue("--configured-world-start-map",out var t)){if(!uint.TryParse(t,NumberStyles.None,CultureInfo.InvariantCulture,out uint m)||m==0)throw new ArgumentException("configured_world_start_map");map=m;}
        return new(Absolute("--configured-world-config"),Absolute("--configured-world-assets"),Absolute("--configured-world-population"),Absolute("--data-dir"),port,map,NewConfiguredWorldNavigationUseParser.Parse(options.GetValueOrDefault(NewConfiguredWorldNavigationUseParser.Option)),options.ContainsKey(NewConfiguredNpcReadProtocol.SourceOption)?Absolute(NewConfiguredNpcReadProtocol.SourceOption):null);
    }
    public static async Task<int> RunAsync(string[] args)
    {
        var options=Parse(args); // Entire new profile admitted before touching any legacy store or GS initializer.
        if(NewConfiguredWorldAssets.RequiredPresentation(options.Assets) is string missingPresentation)throw new InvalidDataException(missingPresentation);
        var all=NewConfiguredWorldCatalog.Load(options.Configuration,Path.Combine(options.Assets,"assets","maps"),options.NavigationUse);
        var availability=all.PlayableMaps.ToDictionary(m=>m.ClientMapId,m=>m.ExperimentalNavigation is null?NewConfiguredWorldAssets.Missing(m,options.Assets):NewConfiguredWorldRoadCandidateAssets.Missing(m,all.UnityRevision,options.Assets));
        var catalog=all.WithPlayableRestriction(availability.Where(p=>p.Value is null).Select(p=>p.Key).ToHashSet());
        if(catalog.PlayableMaps.Count==0)throw new InvalidDataException("configured_world_no_complete_map_assets");
        uint start=options.StartMap??(catalog.PlayableMaps.Any(m=>m.ClientMapId==25)?25u:catalog.PlayableMaps[0].ClientMapId);
        _=catalog.RequirePlayable(start);
        var population=NewConfiguredPopulationCatalog.Load(options.Population);
        var npcSource=options.NpcSource is null?null:NewConfiguredNpcSourceCatalog.Load(options.NpcSource);
        if(npcSource is not null)foreach(var entity in population.AllEntities.Where(e=>e.IsNpc))npcSource.RequireEntity(entity);
        var originals=population.AllEntities.Where(e=>e.IsPortal)
            .Select(e=>new NewConfiguredPortal("NEW-source-portal:"+e.ClientMapId+":"+e.SourceId,e.ClientMapId,e.SourceId,e.PrototypeId,e.Name,e.X,e.Z,e.DestinationMapId??0,e.ArrivalPointId??0,e.ArrivalX??0,e.ArrivalZ??0,"NEW-worlddb-retained-portal-link-v1",e.SourceMapType,e.DestinationMapType??1));
        var travel=new NewConfiguredWorldTravel(catalog,originals,includeNewWorldGuides:true);
        using var stop=new CancellationTokenSource();Console.CancelKeyPress+=(_,e)=>{e.Cancel=true;stop.Cancel();};
        using var signal=OperatingSystem.IsWindows()?null:System.Runtime.InteropServices.PosixSignalRegistration.Create(System.Runtime.InteropServices.PosixSignal.SIGTERM,c=>{c.Cancel=true;stop.Cancel();});
        if(options.NavigationUse!=NewConfiguredWorldNavigationUse.NativeOnly)
        {
            if(NewConfiguredWorldNavigationUseParser.RequiredRoadMapIds(options.NavigationUse).Any(id=>!catalog.PlayableMaps.Any(m=>m.ClientMapId==id)))throw new InvalidDataException("configured_world_road_test_assets_incomplete");
            Console.WriteLine("NEW SOURCE ROAD ISOLATED TEST: radius=0 point agent; NOT original NavMesh/radius/height/dynamic-obstacle recovery. Use a separate NEW save directory. Existing native29/ordinary/Blade saves are not migrated, deleted or reset.");
        }
        using var save=new NewConfiguredWorldSave(options.Save,catalog,start);
        Console.WriteLine($"NEW configured world: {all.Maps.Count} configured, {all.NativeNavigationCount} native-navigation, {catalog.PlayableMaps.Count} complete local asset bundles; start {save.Position.ClientMapId}. NOT original GS pairing. Old saves are never imported.");
        foreach(var missing in availability.Where(x=>x.Value is not null))Console.WriteLine($"MAP_UNAVAILABLE id={missing.Key} reason={missing.Value}");
        await NewConfiguredWorldHost.RunAsync(options.Port,catalog,population,travel,save,stop.Token,npcSource);return save.IsFaulted ? 1 : 0;
    }
}
