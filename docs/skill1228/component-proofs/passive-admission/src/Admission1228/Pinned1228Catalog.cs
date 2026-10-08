using System.Security.Cryptography;
using System.Text;
using Jianxia2.Server.GS.PassiveRegeneration1228;
namespace Jianxia2.Server.GS.PassiveAdmission1228;

public sealed class Pinned1228Catalog
{
    private static readonly (string Name, int Bytes, string Sha)[] Files =
    [
        ("gs1228.lua",1064,"42941014c7df51ea1dd876fae8cf114875cb291d5c618cf2c6ca45f5bfc6a621"),
        ("skills.txt",470245,"6a1d93f19643f4f67956b0e5a94b7710e56919d8c3efa3478aa3060dcfbec6c5"),
        ("skillfunctions.lua",7016,"1b5be8b9f99494dbe1fbba469f5eee8f0773ab1202b855e78a767fdda82dc818"),
        ("magic_attenuation.txt",455,"9024823eb1a87e65056641c008ca037f458c1a46331316f348287efdf9873eea"),
        ("skill_process_callback_s.lua",24358,"903117c75ae86b487ff776bee01e434a85a8980bc3bf6b0c60628d2e0ecb683a")
    ];
    public string Binding { get; }
    private Pinned1228Catalog() => Binding = Convert.ToHexString(SHA256.HashData(
        Encoding.UTF8.GetBytes(string.Join('\n', Files.Select(f => f.Name + ":" + f.Sha))))).ToLowerInvariant();

    public static Pinned1228Catalog Load(string directory)
    {
        foreach (var file in Files)
        {
            using var stream = File.OpenRead(Path.Combine(directory, file.Name));
            if (stream.Length != file.Bytes || Convert.ToHexString(SHA256.HashData(stream)).ToLowerInvariant() != file.Sha)
                throw new Unsupported1228Input("source_catalog_mismatch_" + file.Name);
        }
        return new();
    }
}
