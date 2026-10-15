using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Exact original leaves of playerlogout's exchange-server dependency graph.
// This catalog does not imply that the complete logout target can be prepared.
public static class VerifiedLogoutDependencyEntries
{
    public const string GlobalDataSyncPath = @"\script\misc\globaldatasync.lua";
    public const string ValueToStringPath = @"\script\lib\val2str.lua";
    public const string DataManagerPath = @"\script\missions\nvn\data_mgr.lua";
    public static byte[] Read(string directory, string exactPath)
    {
        var item = exactPath switch
        {
            GlobalDataSyncPath => ("script__misc__globaldatasync.lua", 4782, "0e2f235904831fec06611f9d48a3709d9b8bcf89f136856f157288cec0c4a1a7"),
            ValueToStringPath => ("script__lib__val2str.lua", 3212, "a19cb444c83e31d897d8905219918d730f80e62d40baa6dc228179fb673f8a2d"),
            DataManagerPath => ("script__missions__nvn__data_mgr.lua", 2361, "895126f2baccd0b6e7c162cb586fbe6156ea9a4a27aa275b0c4ca055c7022377"),
            _ => throw new NotSupportedException("logout_dependency_source_not_fixed: " + exactPath)
        };
        byte[] bytes = File.ReadAllBytes(Path.Combine(directory, item.Item1));
        if (bytes.Length != item.Item2 || Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant() != item.Item3)
            throw new InvalidDataException("logout_dependency_original_identity");
        string text = Encoding.Latin1.GetString(bytes);
        if (exactPath == GlobalDataSyncPath)
            text = Change(text, "for k,v in g_tGushiTask do", "for k,v in pairs(g_tGushiTask) do");
        if (exactPath == ValueToStringPath)
            text = Change(text, "for k,v in t do", "for k,v in pairs(t) do");
        return Encoding.Latin1.GetBytes(text);
    }
    private static string Change(string text, string from, string to)
    {
        int index = text.IndexOf(from, StringComparison.Ordinal);
        if (index < 0 || text.IndexOf(from, index + from.Length, StringComparison.Ordinal) >= 0)
            throw new InvalidDataException("logout_dependency_fixed_transform");
        return text.Replace(from, to, StringComparison.Ordinal);
    }
}
