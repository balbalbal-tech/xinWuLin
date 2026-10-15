using System.Security.Cryptography;

namespace Jianxia2.BusinessScripts;

// Exact original dependencies of globalfunctions.lua. The owning Import loader
// must retain original order; this does not bypass missionfunctions/teamfunctions.
public static class VerifiedAutoexecLeafEntries
{
    public const string TimePath = @"\script\lib\time.lua";
    public const string LingshiPath = @"\script\lib\lingshi_head.lua";
    public const string TaskValuesPath = @"\script\online_activites\task_values.lua";
    public const string TongbanStringsPath = @"\script\online_activites\reborn\tongban\strings.lua";
    public const string StringPath = @"\script\lib\string.lua";

    // Original raw bytes, including CRLF and source encoding. No function body
    // is removed, stubbed or executed by this reader.
    public static byte[] Read(string resourceDirectory, string exactPath)
    {
        ArgumentException.ThrowIfNullOrEmpty(resourceDirectory);
        var (file, size, hash) = exactPath switch
        {
            TimePath => ("script__lib__time.lua", 11671, "a26eda3cee8a886b82809c06302f1585d49f85378340cb9c863c3875578ed06e"),
            StringPath => ("script__lib__string.lua", 7713, "5470f0fb11d0e629caabe12d87478957355e646209ba6e4c7e559ed95a05d19e"),
            LingshiPath => ("script__lib__lingshi_head.lua", 1926, "61bc1057293c4a83cd69fc64b1e54f18b1ff8247aee16846f1eaa69fca3af7b4"),
            TaskValuesPath => ("script__online_activites__task_values.lua", 17158, "08a3313fcfb4cedf2a94ec74e86b29c0204256fe93469ed4e169d635d15864f4"),
            TongbanStringsPath => ("script__online_activites__reborn__tongban__strings.lua", 11694, "e847f9f7cc5f98293d0c3e3f5e96bd4de7f3f375233908d4db5d1a2ce048028b"),
            _ => throw new NotSupportedException("autoexec_dependency_not_verified")
        };
        byte[] source = File.ReadAllBytes(Path.Combine(resourceDirectory, file));
        if (source.Length != size || !Convert.ToHexString(SHA256.HashData(source)).Equals(hash, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("autoexec_dependency_identity_mismatch");
        return source;
    }
}
