using System.Security.Cryptography;
using System.Text;

namespace Jianxia2.BusinessHost;

// Parses the exact GS data before any real-current-role issuance. The runtime
// cooldown and immediate-effect arithmetic are supplied by the source policy,
// never inferred from the old CombatTest fixture's timing.
internal sealed record MobileMedicineDefinition(int Genre,int Detail,int Particular,string Name,
    int Weight,int Price,int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect,
    int ManaPercent,string SourceSha256);
internal static class MobileMedicineSource
{
    internal const string Sha256="3e69e01a82a0970a4b54761a9fa887b1876885cf7a00fb17a19f351bb06ec6e7";
    internal const string GitBlob="55597aab9f4d748a925bdc056cccb6c22c6d3dcb";
    // Original 714216 AddNeiLiPercent: signed32 multiplication/division, then
    // clamp the increment to the missing MP. The current profile is exactly100.
    internal static int RestoreMana(int before,int maximum)
    {
        if(maximum!=100||before<0||before>=maximum)
            throw new InvalidOperationException("mobile_medicine_mana_domain_or_full");
        int delta=checked(maximum*60)/100;
        return checked(before+Math.Min(delta,maximum-before));
    }
    internal static MobileMedicineDefinition Load(string path)
    {
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length is <1 or >1048576)throw new InvalidDataException("mobile_medicine_source_length");
        byte[] bytes=new byte[checked((int)file.Length)];file.ReadExactly(bytes);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=Sha256)
            throw new InvalidDataException("mobile_medicine_source_sha");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var rows=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback)
            .GetString(bytes).Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
        var c=rows[122].Split('\t');
        if(c.Length!=30||c[0]!="无常散"||c[1]!="1"||c[2]!="0"||c[3]!="45"||c[4]!="0"||c[5]!="1"||c[6]!="99"||
            c[7]!="imme_mana_percent_add"||c[8]!="60"||c[9]!=""||c[10]!=""||c[11]!=c[7]||c[12]!=c[8]||
            c[13]!=""||c[14]!=""||c[15]!=""||c[16]!="1"||c[17]!="-1"||c[23]!=""||c[24]!="7"||c[27]!="1080"||c[28]!="198")
            throw new InvalidDataException("mobile_medicine_source_row");
        return new(1,0,45,c[0],0,1,99,7,1080,198,60,Sha256);
    }
}
