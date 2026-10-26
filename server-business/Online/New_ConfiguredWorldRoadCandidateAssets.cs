using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.BusinessHost.ConfiguredWorld;

// Separate from native map validation. No fallback, no renderer acceptance claim.
public static class NewConfiguredWorldRoadCandidateAssets
{
    public static NewConfiguredRoadBundleAudit Audit(NewConfiguredMap row,string revision,string projectRoot)
    {
        if(!Path.IsPathFullyQualified(projectRoot))throw new InvalidDataException("configured_world_road_asset_absolute");
        NewConfiguredWorldNavigationPolicy.ValidateSelection(row,NewConfiguredWorldContract.Profile,revision);
        string root=Path.GetFullPath(projectRoot),map=Path.Combine(root,"assets","maps",row.ResourceName);
        byte[] Read(string name)=>NewConfiguredWorldAssetBudget.Read(Path.Combine(map,name),row.ResourceDirectory+"/"+name);
        byte[] candidate;
        using(var input=File.OpenRead(Path.Combine(map,NewConfiguredRoadProfileRegistry.Require(row.ClientMapId).ArtifactFile)))
        {
            if(input.Length is <1 or >2*1024*1024)throw new InvalidDataException("configured_world_road_budget");
            candidate=new byte[(int)input.Length];input.ReadExactly(candidate);if(input.ReadByte()!=-1)throw new InvalidDataException("configured_world_road_changed");
        }
        return NewConfiguredWorldRoadBundleContract.Verify(row,NewConfiguredWorldContract.Profile,revision,Read("map.json"),candidate,Read("ground.json.gz"),Read("rendering.json.gz"),
            path=>NewConfiguredWorldAssetBudget.Read(Path.Combine(root,path[6..].Replace('/',Path.DirectorySeparatorChar)),path));
    }
    public static string? Missing(NewConfiguredMap row,string revision,string projectRoot)
    {
        try{_=Audit(row,revision,projectRoot);return null;}
        catch(Exception e)when(e is IOException or System.Text.Json.JsonException or InvalidOperationException or KeyNotFoundException or ArgumentException)
        {return "invalid_NEW_source_road_assets:"+e.GetType().Name+":"+e.Message;}
    }
}
