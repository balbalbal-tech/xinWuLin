using System.Security.Cryptography;
using Jianxia2.Shared;
namespace Jianxia2.Client.Business;

// Original Unity display resources at converted7345471, GS semantic mapping is NEW.
// Verified source blobs/PNG closure are retained in the city resource manifest.
internal static class CityTourNpcAssets
{
    private static readonly (string Path, int Bytes, string Sha256)[] Files =
    [
        ("assets/characters/npc_10070.gltf", 42169, "ee5e927a59ce44dcfeaafbf51d83c69e347414ffcc84fcc78bbe45c612dea182"),
        ("assets/characters/npc_10070.bin", 88016, "6fc7e8d028f1b7ecc6aeabf5393b3d6f13aa720d2d7df6085f5dcfbe4e069d31"),
        ("assets/characters/textures/158eccdb9efa506b.png", 19891, "158eccdb9efa506bcd34fc6c773f4051e0b88143fa7ec797ec73e1eefcbaf3d8"),
        ("assets/characters/npc_10071.gltf", 42141, "b8b634c68668e6908ffc24579dfe97d167418bd58269ba496ca49f76b705ec6e"),
        ("assets/characters/npc_10071.bin", 88016, "3fc7c5e8543d9b62a48cddfa19782f6fc7e1ecbdfceab9a20d5df4d81d849a16"),
        ("assets/characters/textures/58e5751b46625f65.png", 19334, "58e5751b46625f6539d1fb5ae3eea80f66be1148bf27b452cc5a671bbfe3d092"),
        ("assets/characters/npc_10072.gltf", 42120, "5111f381ad5d1fbb6cdaabd5e937640fb61d502f2395aed78ebc8aab913db72d"),
        ("assets/characters/npc_10072.bin", 102628, "c9cb82a5866472b40f8dbbd01e42ab08b3136dfc67adcb56ccce46d9bf599be1"),
        ("assets/characters/textures/08b0605fd80929c3.png", 20019, "08b0605fd80929c35b8166557e9603eb89a003587573827402e8899487a53052"),
        ("assets/characters/npc_10074.gltf", 42198, "0f8160952ef68c224b477c1a9395385b5f2bcaf72f42fb0faa21f8ecea0dc616"),
        ("assets/characters/npc_10074.bin", 95952, "593c1047cde86ae42368b5ac184c4ad15654c45530de1c92595c1f85a50a60d8"),
        ("assets/characters/textures/fd1a434126ea9ba4.png", 23715, "fd1a434126ea9ba43ac0855b2884b464fd3c1d4ba6f87448a35c04bf65561e78"),
        ("assets/characters/npc_10093.gltf", 96754, "b22f2bd91c28c5d35d9185481e16b0e9f73a4483de6ccdabbaabdeab904510d1"),
        ("assets/characters/npc_10093.bin", 221608, "6dd02225fe97dfb05b398b1265a893772ced84d73efc2173f0ee5e809c50dbde"),
        ("assets/characters/textures/aca849472eac1d55.png", 20510, "aca849472eac1d558e68b03c0ca7ebed61dc5239b7a5480f3bb36a80b9b522b8"),
        ("assets/characters/npc_10094.gltf", 52943, "5d8fa4c36efc7e7d153269dc69aa2d9a95a3760412c5a8fde2041ad12745eb9d"),
        ("assets/characters/npc_10094.bin", 175432, "0e2fc931809e38e422f39d6c047f2972d324215815a89d67ae0e128758a44fc2"),
        ("assets/characters/textures/d89da3de78c5b617.png", 19450, "d89da3de78c5b617ea09bec3efda6bc5190153af680cff148c58fd26979eea05"),
        ("assets/characters/wea_npc_10093_spear.gltf", 1831, "4f3a69d80bbdc3eab8106f6f9ba7519d308a0a13d3a69de850f8cc516e1fd1ca"),
        ("assets/characters/wea_npc_10093_spear.bin", 2068, "465e4aca9104f9249e23161c95c619fb165009aa38b078448e9d0da4cb1ebdea"),
        ("assets/characters/textures/16a7ac6d9e21a35d.png", 1150, "16a7ac6d9e21a35d4101d18dfd621bafafb6761133fa40c2074df1d254b0bd52"),
        ("assets/characters/npc_10073.gltf", 54648, "f8fabb3b3dd3e5ad31ca3aeaa44436cd92558d036d9c2c13d7b57b9295718339"),
        ("assets/characters/npc_10073.bin", 131480, "a234b10a403a50081055583f59255586004200f9785e118ab90d039578e91135"),
        ("assets/characters/textures/897ddad79d923f36.png", 21792, "897ddad79d923f368166f201dd042c078cc3f8eb08745f272e27dcf95233f5e5"),
    ];
    internal static void Verify(string root, CancellationToken stop)
    {
        string fullRoot = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar);
        foreach (var f in Files)
        {
            stop.ThrowIfCancellationRequested(); string path = Path.Combine(fullRoot, f.Path);
            for (string? at = path; at is not null && at.Length >= fullRoot.Length; at = Path.GetDirectoryName(at))
                if ((File.GetAttributes(at) & FileAttributes.ReparsePoint) != 0) throw new InvalidDataException("city_npc_symlink_refused");
            using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            if (stream.Length != f.Bytes || Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant() != f.Sha256)
                throw new InvalidDataException("city_npc_resource_hash");
        }
    }
    internal static IReadOnlyList<(string Name, int Bytes, string Hash)> Closure(string model)
    {
        int offset = model switch { "npc_10070" => 0, "npc_10071" => 3, "npc_10072" => 6, "npc_10074" => 9,
            "npc_10093" => 12, "npc_10094" => 15, "wea_npc_10093_spear" => 18, "npc_10073" => 21, _ => throw new InvalidDataException("city_source_model_unknown") };
        return Files.Skip(offset).Take(3).Select(f => (f.Path["assets/characters/".Length..], f.Bytes, f.Sha256)).ToArray();
    }
    internal static bool IsCityModel(string model) => model is "npc_10073" or "npc_10072" or "npc_10074" or "npc_10070" or "npc_10071" or "npc_10093" or "npc_10094";
    internal static uint SourceSpawnId(string model) => model switch
    { "npc_10073" => 24878u, "npc_10072" => 24831u, "npc_10074" => 24855u, "npc_10070" => 24884u, "npc_10071" => 24879u, "npc_10093" => 24854u, "npc_10094" => 24843u, _ => throw new InvalidDataException("city_npc_model") };
    internal static bool NpcValid(AdventureVisibleNpc npc)
    {
        var expected = npc.ModelResource switch
        {
            "npc_10073" => ("womens-clothing", "女装店老板", new Vec3(82.06739807128906f,0,52.75979995727539f)),
            "npc_10072" => ("mens-clothing", "男装店老板", new Vec3(40.494300842285156f,0,45.32830047607422f)),
            "npc_10074" => ("accessories", "饰品店老板", new Vec3(98.22570037841797f,0,60.675498962402344f)),
            "npc_10070" => ("medicine", "药店老板", new Vec3(71.91259765625f,0,58.49720001220703f)),
            "npc_10071" => ("general-store", "杂货店老板", new Vec3(84.7780990600586f,0,48.216400146484375f)),
            "npc_10093" => ("city-guard", "城门卫兵", new Vec3(101.875f,0,68.70130157470703f)),
            "npc_10094" => ("martial-teacher", "武师", new Vec3(66.97689819335938f,0,79.5916976928711f)),
            _ => ("", "", new Vec3(float.NaN,0,0))
        };
        return npc.Key == expected.Item1 && npc.Name == expected.Item2 && npc.Position == expected.Item3 && npc.HeadingDegrees == 180;
    }
}
