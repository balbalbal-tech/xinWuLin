using Godot;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.Client.QA;

// QA-only readiness for the known recovery closure, pinned to repository commit
// bab31f21e19f84fff887ca24a2725df02c8ebb85. These are original bytes, not substitutes.
internal static class WantedOriginalUiPrerequisites
{
    private static readonly (string Path, int Size, string GitBlob)[] Required =
    [
        ("res://assets/ui/source/UI_BG_2_75b384c0e0.png", 1605098, "57e75fb7d933ca0088869e916221fbd05a03d5ac"),
        ("res://assets/ui/source/UI_BG_5_18edb99587.png", 2331191, "117f987ecd4df2951a6ab35063543a88c010e10c"),
        ("res://assets/ui/source/UI_BG_9edae7ec1a.png", 2741649, "ab9e173a7d5b898b86e373e6e1fb0b98f00e07f8"),
        ("res://assets/ui/source/UI_Icon_0329f7e3ca.png", 2308429, "f54bd6888bccea7d97e6c0ad06a0d4adf03b897e"),
        ("res://assets/ui/source/bgcuiyan_5399afd2f2.png", 2324378, "9cd2b66ff277b61d4a6b98c4711393c28724e825"),
        ("res://assets/ui/source/bgcuiyan_xj_4402ecb596.png", 1084421, "34a68791749eceb37ac5c3551b8ad9c9630f8fa3"),
        ("res://assets/ui/source/loginbg_56e1d41520.png", 1586996, "987ca2f4fb4f48f31d07de18379f83b404776080"),
        ("res://assets/ui/source/simhei_aa4560dd8f.ttf", 9753388, "5bd4687e7212775e23bea569f08fdd1cd7395dc3"),
        ("res://assets/fonts/simhei.ttf", 9753388, "5bd4687e7212775e23bea569f08fdd1cd7395dc3"),
        ("res://assets/ui/loginbg.png", 1586996, "987ca2f4fb4f48f31d07de18379f83b404776080"),
    ];
    internal static void Verify()
    {
        string[] missing = Required.Where(entry => !Godot.FileAccess.FileExists(entry.Path)).Select(entry => entry.Path).ToArray();
        if (missing.Length > 0) throw new InvalidDataException("wanted_original_ui_resources_missing:" + string.Join(",", missing));
        foreach (var entry in Required)
        {
            byte[] bytes = Godot.FileAccess.GetFileAsBytes(entry.Path);
            if (bytes.Length != entry.Size) throw new InvalidDataException("wanted_original_ui_size_mismatch:" + entry.Path);
            using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA1);
            hash.AppendData(Encoding.ASCII.GetBytes("blob " + bytes.Length + "\0")); hash.AppendData(bytes);
            if (Convert.ToHexString(hash.GetHashAndReset()).ToLowerInvariant() != entry.GitBlob)
                throw new InvalidDataException("wanted_original_ui_blob_mismatch:" + entry.Path);
        }
    }
}
