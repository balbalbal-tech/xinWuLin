using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost;

internal sealed record MobileHpMedicineDefinition(int Genre,int Detail,int Particular,string Name,int Weight,int Price,
    int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect,int LifePercent,string SourceSha256);
internal static class MobileHpMedicineSource
{
    internal const string Sha256=MobileMedicineSource.Sha256;
    // 713F58: the <=10000 source branch multiplies then truncates signed /100.
    // Its >10000 branch divides first; this finite actual profile stays MaxHP100.
    // 713D2C checks attr9B==6 and reverses into damage. The runtime capability
    // explicitly refuses that branch; medicine must never revive a dead Player.
    internal static int RestoreLife(int before,int maximum)
    {
        if(maximum!=100||before<1||before>=maximum)throw new InvalidOperationException("mobile_hp_medicine_health_domain_or_full");
        return checked(before+Math.Min(checked(maximum*60)/100,maximum-before));
    }
    internal static MobileHpMedicineDefinition Load(string path)
    {
        using var f=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(f.Length is <1 or >1048576)throw new InvalidDataException("mobile_hp_medicine_source_length");
        byte[] bytes=new byte[checked((int)f.Length)];f.ReadExactly(bytes);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=Sha256)throw new InvalidDataException("mobile_hp_medicine_source_sha");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var rows=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes)
            .Replace("\r\n","\n",StringComparison.Ordinal).Split('\n');
        var c=rows[119].Split('\t');
        if(c.Length!=30||c[0]!="续命丹"||c[1]!="1"||c[2]!="0"||c[3]!="42"||c[4]!="0"||c[5]!="1"||c[6]!="99"||
            c[7]!="imme_life_percent_add"||c[8]!="60"||c[9]!=""||c[10]!=""||c[11]!=c[7]||c[12]!=c[8]||
            c[13]!=""||c[14]!=""||c[15]!=""||c[16]!="1"||c[17]!="-1"||c[23]!=""||c[24]!="7"||c[27]!="3240"||c[28]!="199")
            throw new InvalidDataException("mobile_hp_medicine_source_row");
        return new(1,0,42,c[0],0,1,99,7,3240,199,60,Sha256);
    }
}
