using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed GS Lua4 root only. Keep the original resource bytes and all dependencies.
public static class VerifiedPlayerLoginRootEntry
{
    public const string ModulePath = @"\script\global\playerloginin.lua";
    public static byte[] Adapt(byte[] original)
    {
        ArgumentNullException.ThrowIfNull(original);
        if (original.Length != 53725 || Convert.ToHexString(SHA256.HashData(original)).ToLowerInvariant() != "332a18129b05a61ce8537882cddefffc6cb1d8341c29a6c99a98ac8ccb967349")
            throw new InvalidDataException("playerlogin_root_original_identity");
        string text = Encoding.Latin1.GetString(original);
        text = Change(text, "for index, value in tTongCityTitle do", "for index, value in pairs(tTongCityTitle) do");
        text = Change(text, "function GLB_BW_Return_Tb(...)", "function GLB_BW_Return_Tb(...) local arg = table.pack(...)");
        return Encoding.Latin1.GetBytes(text);
    }
    private static string Change(string text, string from, string to)
    {
        int at = text.IndexOf(from, StringComparison.Ordinal);
        if (at < 0 || text.IndexOf(from, at + from.Length, StringComparison.Ordinal) >= 0)
            throw new InvalidDataException("playerlogin_root_fixed_transform");
        return text.Replace(from, to, StringComparison.Ordinal);
    }
}
