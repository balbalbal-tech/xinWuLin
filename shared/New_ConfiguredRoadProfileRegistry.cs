using Jianxia2.Experimental.SourceRoad;
namespace Jianxia2.Shared.ConfiguredWorld;

/// <summary>Explicit reviewed deployment identities, not discovery and not an automatic runtime allowlist.</summary>
public sealed record NewConfiguredRoadProfile(uint ClientMapId,uint SceneId,uint ResourceId,string ArtifactSha256,
    string MeshSourcePath,double EntryX,double EntryY,double EntryZ)
{
    public SourceRoadPin Source=>SourceRoadRegistry.Require(checked((int)ClientMapId));
    public string ResourceName=>Source.ResourceName;
    public string SceneIdentity=>"Assets/AssetUse/Scene/"+ResourceName+".unity";
    public string ArtifactFile=>"NEW-navigation"+ClientMapId+".json";
}
public static class NewConfiguredRoadProfileRegistry
{
    private static readonly NewConfiguredRoadProfile Map168=new(168,168,10168,
        "72967e5e054038c9014404e92edd84a25c587f261c948d411ad743b9784e0dc9","Assets/Mesh/pb_Mesh248494_0.asset",17.777938801303524,0,8.04623803528476);
    private static readonly NewConfiguredRoadProfile Map170=new(170,170,10170,
        "0c071e687c821ecfa1f5393ae0e43490e0e97ff26a0e8ba3afbdc1baf3004383","Assets/Mesh/pb_Mesh-277290_0.asset",30.81443920597059,0,15.549697909108614);
    // A future169 requires its own verified row AND a new explicit launch scope. Never derive it from adjacent ids.
    public static NewConfiguredRoadProfile Require(uint id)=>id switch
    {168=>Map168,170=>Map170,_=>throw new InvalidDataException("configured_world_road_unregistered_map")};
}
