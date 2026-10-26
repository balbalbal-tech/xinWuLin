using System.Collections.ObjectModel;
namespace Jianxia2.Experimental.SourceRoad;

/// <summary>Only reviewed original scene identities. This registry does not grant runtime admission.</summary>
public sealed record SourceRoadPin(int ClientMapId, string ResourceName, string Revision, string SceneSha256, string MeshSha256, string MeshMetaSha256, string MeshGuid, int ColliderFileId, int GameObjectFileId, string AncestorTransformIds, string AncestorGameObjectIds, string OriginalMissingNativeGuid, int VertexCount, int TriangleCount, string GeometrySha256, string WorldMatrixSha256);
public static class SourceRoadRegistry
{
    private static readonly IReadOnlyDictionary<int,SourceRoadPin> Pins=new ReadOnlyDictionary<int,SourceRoadPin>(new Dictionary<int,SourceRoadPin>
    {
        [168]=new(168, "10168_yanzhixiaozhu", "10997606fbcb870f23762487239e6a5fa9f7db72", "10267ac22528406e66788ca58c9e114813aed4256596d5f03fbaf403f39d0b60", "956ac8a62cc7cdb4f6101cdf0b53e624628020a97dcd00d81ea60230e1d81671", "509e8a796935100feb4b97ed5cb424377aae545b3ea603d3d364db1faba810a0", "3c1d49b3895824d4dae9b880babcee19", 12245, 19, "6138,6125,6145", "19,6,26", "c3911e179bbfb6c439c9a1eb8e53590b", 252, 250, "144741d1502532c0e8a9375599c624b9b779946197ee1b20edc150e999f0a868", "ecaf526c14c6259f36a3f0f12a6e28c00597264fe8cdcee8fa270862697412ff"),
        [170]=new(170, "10170_dongfanghuazhu", "10997606fbcb870f23762487239e6a5fa9f7db72", "c5f3d65d811797ad78c0ebdd7fd0f6ffc8fb68ff7f9c6f503271b061654025a6", "9806f4c2f7e5889c62a298d92355295ad94192e1f31f916923109427044c7c11", "b1250494c17c8d6952029cb01108b20dd0607dcb08f06dbbdedaca81f999aded", "d5e6db28c1e7900438d7a8b7f47501c4", 18717, 3, "9358,9361,9379", "3,6,24", "e5e279d7d3326a04d9e38a5f129f9d35", 321, 319, "46f75deaa509c33c6ae9079e99034ee1ef02025693c99ad686a73a8f42190ba2", "9dfe938b641f6c8f331918530573f92f2ffd639fad6e53e00a26af79dd8da497"),
    });
    public static IReadOnlyCollection<int> RegisteredMapIds=>Pins.Keys.ToArray();
    public static SourceRoadPin Require(int clientMapId)=>Pins.TryGetValue(clientMapId,out var pin)?pin:throw new InvalidDataException("NEW-road:unregistered_map");
}
