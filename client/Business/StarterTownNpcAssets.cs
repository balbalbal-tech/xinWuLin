using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original Unity display resources at converted7345471, GS semantic mapping is NEW.
// Verified source blobs/PNG closure are retained in the city resource manifest.
internal static class StarterTownNpcAssets
{
    private static readonly (string Path, int Bytes, string Sha256)[] Files =
    [
        ("assets/characters/npc_10076.gltf", 51298, "59db66e3f1b96d794633006efa751eac350d23b186347d51231fe86a44cecc19"),
        ("assets/characters/npc_10076.bin", 155628, "e4080e589f2ff08488c7bcb1f0f997d44d1d7c8a5ddca4de642c0bf0b071e6ec"),
        ("assets/characters/textures/6440fd582250b7ea.png", 57146, "6440fd582250b7ea961ef22ef9ea8fb9f76931e49f6607e142899d72f54c8282"),
        ("assets/characters/npc_10104.gltf", 47812, "8b393cbb20361cab792d96bce523e73750fd2e6410790abdf46899a8b7837ab8"),
        ("assets/characters/npc_10104.bin", 132120, "cd75f9cb0e27ea90b44b5f62f9e7c75dad4fe0052b270e35ea06e49ee21b077d"),
        ("assets/characters/textures/5c86cf7486b2f528.png", 2661, "5c86cf7486b2f5285b34bf77876374cdeee81fc058b6ea2bbe3530ea5fded87a"),
        ("assets/characters/textures/95e50529e95a5bc4.png", 75564, "95e50529e95a5bc4738b43885ef5a5a24e20b66ba29c1b9f5228646526691241"),
        ("assets/characters/npc_10115.gltf", 54154, "0cf1d684101f7e3fc4db5e45ae0bca1edba65c76ba6ad5f456e7b6e7da1f4c31"),
        ("assets/characters/npc_10115.bin", 120112, "33670db7c0d9f84e48105054b62d1fcccf48da4199747a141045c2f960096c20"),
        ("assets/characters/textures/b9d3af2a7a5a1293.png", 20708, "b9d3af2a7a5a1293b7e5e183b6be39c1e452c40932dfb6db36a5243f5da7b2a5"),
        ("assets/characters/npc_10132.gltf", 54288, "0d07497a1cb075269c57d2f459dc6fbd90c0646af622ff65e8793035863ef6a0"),
        ("assets/characters/npc_10132.bin", 120112, "ffbe3a9f3c81b9a9c243d379b46ba8c7b03e581690e7fd202e1afb5206a27f5f"),
        ("assets/characters/textures/7b4121586c93018f.png", 20822, "7b4121586c93018f84b77d674660801eab6dcc5e999edda047713278121df6ea"),
    ];
    internal static void Verify(string root, CancellationToken stop)
    {
        string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        foreach (var f in Files)
        {
            stop.ThrowIfCancellationRequested(); string path = Path.Combine(fullRoot, f.Path);
            _ = AssetFile.Read(fullRoot, f.Path, stop);
        }
    }
    internal static IReadOnlyList<(string Name, int Bytes, string Hash)> Closure(string model)
    {
        (int Offset, int Count) range = model switch { "npc_10076" => (0,3), "npc_10104" => (3,4), "npc_10115" => (7,3), "npc_10132" => (10,3), _ => throw new InvalidDataException("town_source_model_unknown") };
        return Files.Skip(range.Offset).Take(range.Count).Select(f => (f.Path["assets/characters/".Length..], f.Bytes, f.Sha256)).ToArray();
    }
    internal static bool IsTownModel(string model) => model is "npc_10076" or "npc_10104" or "npc_10115" or "npc_10132";
    internal static uint SourceSpawnId(AdventureVisibleNpc npc) => npc.Key == OrdinaryStorageNpcIdentity.EastKey
        ? OrdinaryStorageNpcIdentity.IsEastDisplay(npc) ? OrdinaryStorageNpcIdentity.EastSpawnId : throw new InvalidDataException("east_storage_npc_identity")
        : npc.Key == OrdinaryStorageNpcIdentity.NorthKey
        ? OrdinaryStorageNpcIdentity.IsNorthDisplay(npc) ? OrdinaryStorageNpcIdentity.NorthSpawnId : throw new InvalidDataException("north_storage_npc_identity")
        : SourceSpawnId(npc.ModelResource);
    internal static uint SourceSpawnId(string model) => model switch
    { "npc_10076" => 24881u, "npc_10104" => 24873u, "npc_10115" => 24869u, "npc_10132"=>24870u, _ => throw new InvalidDataException("town_npc_model") };
    internal static bool NpcValid(AdventureVisibleNpc npc)
    {
        if (npc.Key == OrdinaryStorageNpcIdentity.EastKey) return OrdinaryStorageNpcIdentity.IsEastDisplay(npc);
        if (npc.Key == OrdinaryStorageNpcIdentity.NorthKey) return OrdinaryStorageNpcIdentity.IsNorthDisplay(npc);
        var expected = npc.ModelResource switch
        {
            "npc_10132" => ("baixiaosheng","百晓生",new Vec3(64.1633f,0,39.2458f)),
            "npc_10115" => ("restaurant", "酒楼老板", new Vec3(79.02950286865234f,0,22.489999771118164f)),
            "npc_10104" => ("escort", "镖师", new Vec3(112.8489990234375f,0,41.68009948730469f)),
            "npc_10076" => ("storage", "物品保管人", new Vec3(54.630001068115234f,0,63.75510025024414f)),
            _ => ("", "", new Vec3(float.NaN,0,0))
        };
        return npc.Key == expected.Item1 && npc.Name == expected.Item2 && npc.Position == expected.Item3 && npc.HeadingDegrees == 180;
    }
}
