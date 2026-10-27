using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost;

// Definition data does not confer inventory ownership or grant authority.
internal enum ImmediateMedicineEffect { LifePercent, ManaPercent }
internal sealed record ImmediateMedicineDefinition(int Genre,int Detail,int Particular,string Name,
    int Weight,int Price,int MaximumStack,int SourceGrade,int SourceCooldown,int SourceEffect,
    ImmediateMedicineEffect Effect,int Percent,string SourceSha256)
{
    // Effect dispatch is definition-driven. Inventory/instance admission is not part of this pure mechanism.
    internal bool IsFull(int hp,int maxHp,int mp,int maxMp)=>Effect switch
    {
        ImmediateMedicineEffect.LifePercent=>hp>=maxHp,
        ImmediateMedicineEffect.ManaPercent=>mp>=maxMp,
        _=>throw new InvalidOperationException("immediate_medicine_effect_domain_or_full")
    };
    internal (int Hp,int Mp) Apply(int hp,int maxHp,int mp,int maxMp)
    {
        if(maxHp is <1 or >10000||maxMp is <1 or >10000||hp<1||hp>maxHp||mp<0||mp>maxMp)
            throw new InvalidOperationException("immediate_medicine_resource_domain");
        return Effect switch
        {
            ImmediateMedicineEffect.LifePercent=>(Restore(hp,maxHp),mp),
            ImmediateMedicineEffect.ManaPercent=>(hp,Restore(mp,maxMp)),
            _=>throw new InvalidOperationException("immediate_medicine_effect_domain_or_full")
        };
    }
    internal int Restore(int before,int maximum)
    {
        // Recovered <=10000 HP and MP branches multiply before signed division.
        if(maximum is <1 or >10000||before<(Effect==ImmediateMedicineEffect.LifePercent?1:0)||before>=maximum||
            Percent is <1 or >100||!Enum.IsDefined(Effect))throw new InvalidOperationException("immediate_medicine_effect_domain_or_full");
        return checked(before+Math.Min(checked(maximum*Percent)/100,maximum-before));
    }
}
internal sealed class MobileImmediateMedicineCatalog
{
    private readonly string[][] rows;
    private readonly string sha256;
    // sha256 is the selected historical deployment identity used in existing receipts.
    // Never replace it with a raw Windows-text digest; actual bytes are diagnostic only.
    [System.Text.Json.Serialization.JsonIgnore] internal string ActualFileSha256 {get;}
    private MobileImmediateMedicineCatalog(string[][] rows,string identity,string actual){this.rows=rows;sha256=identity;ActualFileSha256=actual;}
    internal static MobileImmediateMedicineCatalog Load(string path)
    {
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length is <1 or >1048576)throw new InvalidDataException("immediate_medicine_source_length");
        byte[] bytes=new byte[checked((int)file.Length)];file.ReadExactly(bytes);
        return ParseVerified(bytes,MobileMedicineSource.Sha256);
    }
    // Shipping consumers use schema-validated ITEM configuration, never implicit loose-file fallback.
    internal static MobileImmediateMedicineCatalog LoadOriginal()=>ParseVerified(
        CanonicalItemSourceBytes.ReadTable(SourceItemConfiguration.Current,"settings/item/usable.txt",MobileMedicineSource.Sha256,1048576),
        MobileMedicineSource.Sha256);
    // Legacy ParseVerified name denotes schema/domain validation; expectedSha256 is a historical deployment identity, never a verified actual digest.
    internal static MobileImmediateMedicineCatalog ParseVerified(byte[] bytes,string expectedSha256)
    {
        if(bytes.Length is <1 or >1048576)
            throw new InvalidDataException("immediate_medicine_source_sha");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var text=ResourceAssetBytes.Text(bytes,Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback));
        return new(text.Replace("\r\n","\n",StringComparison.Ordinal).Split('\n').Select(r=>r.Split('\t')).ToArray(),expectedSha256,Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant());
    }
    internal ImmediateMedicineDefinition Require(int genre,int detail,int particular,ImmediateMedicineEffect effect)
    {
        if(genre<0||detail<0||particular<0||!Enum.IsDefined(effect))throw new InvalidDataException("immediate_medicine_identity");
        string g=genre.ToString(CultureInfo.InvariantCulture),d=detail.ToString(CultureInfo.InvariantCulture),p=particular.ToString(CultureInfo.InvariantCulture);
        var matches=rows.Where(c=>c.Length>3&&c[1]==g&&c[2]==d&&c[3]==p).ToArray();
        if(matches.Length!=1)throw new InvalidDataException("immediate_medicine_identity_count");
        var c=matches[0];string symbol=effect==ImmediateMedicineEffect.LifePercent?"imme_life_percent_add":"imme_mana_percent_add";
        if(c.Length!=30||string.IsNullOrWhiteSpace(c[0])||c[7]!=symbol||c[11]!=symbol||c[8]!=c[12]||c[9]!=""||c[10]!=""||
            c[13]!=""||c[14]!=""||c[15]!=""||c[16]!="1"||c[17]!="-1"||c[23]!="")throw new InvalidDataException("immediate_medicine_unsupported_effect_domain");
        return new(genre,detail,particular,c[0],Number(c[4],0,int.MaxValue),Number(c[5],0,int.MaxValue),Number(c[6],1,int.MaxValue),
            Number(c[24],0,int.MaxValue),Number(c[27],0,int.MaxValue),Number(c[28],0,int.MaxValue),effect,Number(c[8],1,100),sha256);
    }
    private static int Number(string text,int minimum,int maximum)
    {
        if(!int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out int value)||value<minimum||value>maximum)
            throw new InvalidDataException("immediate_medicine_numeric_domain");return value;
    }
}
