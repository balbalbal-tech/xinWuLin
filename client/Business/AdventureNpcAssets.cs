using Jianxia2.Client.World;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Exact original display assets and positions from Unity source 10997606.
// This whitelist does not establish GS NPC identity or interaction authority.
internal static class AdventureNpcAssets
{
    private static readonly (string Path, int Bytes, string Hash)[] Files =
    [
        ("assets/characters/npc_10045.bin", 150888, "698649c9e02dcc98d3522c598d43b23213eb5fae3fe9a29c2163a294048631bc"),
        ("assets/characters/npc_10045.gltf", 56328, "cf35a15e3ea0e33d7f9f5125a7bd946a241762e90e483596dfce92377f96e38a"),
        ("assets/characters/npc_10069.bin", 102628, "c9cb82a5866472b40f8dbbd01e42ab08b3136dfc67adcb56ccce46d9bf599be1"),
        ("assets/characters/npc_10069.gltf", 42119, "7f0ffd529a391df6c418cfbaf153007eaed36d4d5345793280d0096541547355"),
        ("assets/characters/npc_10075.bin", 115200, "bb511c66de4d3460209e692dd3fc55e7d56486f93817725adb7683ae8c3e852a"),
        ("assets/characters/npc_10075.gltf", 52977, "b85075a434f5e481f194055996ec2d21a44e266768604c292c7d7313d1074e93"),
        ("assets/characters/npc_10124.bin", 382624, "81b4eb6ca00e8291f2eb130e962aeb1a63f3b3b6ff4f50cb798f598d2ff6f90b"),
        ("assets/characters/npc_10124.gltf", 226361, "db371b2e7b5d71e6b45e86efd2bf7a9ba7b372138abde48f7c91a0f7c9ab4782"),
        ("assets/characters/textures/25d9d52de7956283.png", 22175, "25d9d52de7956283ffc384d0ffede08a6848e380c84783963966ef0b837c9edb"),
        ("assets/characters/textures/3af2c76b941cd9e6.png", 7055, "3af2c76b941cd9e675bbc291a7889dc42b83e0ede679d20e0b67f2a21fee6425"),
        ("assets/characters/textures/7a130eb0545b4ee4.png", 17626, "7a130eb0545b4ee4ade67823c18004e9907a992e4144c08367af82da7c77f5bd"),
        ("assets/characters/textures/7c8e2ebbd1176079.png", 21621, "7c8e2ebbd1176079676b170186feda9e59c2535b139ee52fec0f8b6b0d4ad2a0"),
        ("assets/characters/textures/91f1889ccecd73bf.png", 18765, "91f1889ccecd73bf055a0ed10f4cd3568668944a9c7db779249a98a91d5d0113"),
        ("assets/characters/wea_npc_10040_spear.bin", 2972, "1f023f71f8538ef8ac5d26ec7d85e965a158150cfb8118e871e5a10291a949b0"),
        ("assets/characters/wea_npc_10040_spear.gltf", 1828, "317697ea13d3fa16bee8594fc63a3edd532b5fa2f620e5c8ed5aee33bc4aa582"),
    ];
    internal static void Verify(string project, CancellationToken stop)
    {
        string root = Path.GetFullPath(project).TrimEnd(Path.DirectorySeparatorChar);
        CityTourNpcAssets.Verify(project, stop);
        StarterTownNpcAssets.Verify(project, stop);
        foreach (var file in Files)
        {
            stop.ThrowIfCancellationRequested(); string path = Path.Combine(root, file.Path);
            _ = AssetFile.Read(root, Path.GetRelativePath(root, path).Replace(Path.DirectorySeparatorChar, '/'), stop);
        }
    }
    internal static bool NpcValid(AdventureVisibleNpc npc, int gsMap = 100, bool combatTest = false)
    {
        if (npc.Key == CombatTestContract.NpcKey) return CombatTestWorldContract.IsTestNpc(npc, gsMap, combatTest);
        if (!npc.Position.IsFinite || !float.IsFinite(npc.HeadingDegrees)) return false;
        if (FactionTravelAssets.SourceSpawnId(npc) != 0) return FactionTravelAssets.NpcValid(npc, gsMap);
        if (gsMap != 100) return false;
        if (StarterTownNpcAssets.IsTownModel(npc.ModelResource)) return StarterTownNpcAssets.NpcValid(npc);
        if (CityTourNpcAssets.IsCityModel(npc.ModelResource)) return CityTourNpcAssets.NpcValid(npc);
        // Complete finite identity, not just a model positioned at an allowed point.
        // The server AdventureNavigation.Npcs keys/names bind these display actors.
        var expected = npc.ModelResource switch
        {
            "npc_10069" => ("weapons", "武器店老板", new Vec3(54.6072998046875f, 0.0f, 47.74769973754883f)),
            "npc_10124" => ("xia-jie", "夏杰", new Vec3(38.144798278808594f, 0.0f, 59.57590103149414f)),
            "npc_10045" => ("yesou", "野叟", new Vec3(74.41600036621094f, 0.0f, 79.4822998046875f)),
            "npc_10075" => ("wang-ye-wei", "王业伟", new Vec3(113.73699951171875f, 0.0f, 52.42610168457031f)),
            "npc_10088" => ("li-feng-shou", "李丰收", new Vec3(125.55599975585938f, 0.0f, 52.40060043334961f)),
            _ => ("", "", new Vec3(float.NaN, 0, 0))
        };
        float heading = npc.ModelResource is "npc_10045" or "npc_10088" ? 270 : 180;
        return npc.Key == expected.Item1 && npc.Name == expected.Item2 && npc.Position == expected.Item3 && npc.HeadingDegrees == heading;
    }
}
