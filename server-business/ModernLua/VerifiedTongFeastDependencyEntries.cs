using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessScripts;

// Fixed original tong-feast construction closure; no business handlers executed.
public static class VerifiedTongFeastDependencyEntries
{
    public const string ModulePath = @"\script\online\tong_feast\tf_head.lua";
    public static byte[] Read(string directory, string exactPath)
    {
        var item = exactPath switch
        {
            @"\script\lib\bitlib.lua" => ("script__lib__bitlib.lua", 3572, "aeab4677200119f81ea5b2a2f9b00169119834da49cdf060351620b073bba75e"),
            @"\script\online\tong_feast\tf_define.lua" => ("script__online__tong_feast__tf_define.lua", 4831, "43431d40e022dafa5a6096f15a5ae2972401684b84724668648e390418725719"),
            @"\script\lib\date.lua" => ("script__lib__date.lua", 1756, "56b9c30f0eecf1b99b722a6325ea093293cd8c145be05c2c0df71b974c336fc0"),
            @"\script\online\tong_feast\tf_head.lua" => ("script__online__tong_feast__tf_head.lua", 25004, "92acacd7d39c7cf63ed87450b29782ac84c7d2c288e8586ae49b469618119fae"),
            _ => throw new NotSupportedException("tong_feast_source_not_fixed: " + exactPath)
        };
        byte[] raw = File.ReadAllBytes(Path.Combine(directory, item.Item1));
        if (raw.Length != item.Item2 || Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant() != item.Item3)
            throw new InvalidDataException("tong_feast_original_identity");
        if (exactPath != ModulePath) return raw;
        string text = Encoding.Latin1.GetString(raw);
        const string from = "for k, v in tTong do";
        int at = text.IndexOf(from, StringComparison.Ordinal);
        if (at < 0 || text.IndexOf(from, at + from.Length, StringComparison.Ordinal) >= 0)
            throw new InvalidDataException("tong_feast_fixed_transform");
        return Encoding.Latin1.GetBytes(text.Replace(from, "for k, v in pairs(tTong) do", StringComparison.Ordinal));
    }
}
