using System.Globalization;
using Jianxia2.BusinessHost.SourceItems;
using System.Security.Cryptography;
using System.Text;
using GsFoundation.EquipmentAttackSource;
using SourceAttack=GsFoundation.EquipmentAttackSource.EquipmentAttackSource;
namespace Jianxia2.BusinessHost;

// Full GS server table, not the Unity/worlddb projection. Raw fields are inert evidence.
internal sealed class GsWeaponSourceRow
{
    internal int PhysicalLine { get; }
    internal IReadOnlyList<string> Cells { get; }
    internal string RawRowSha256 { get; }
    internal GsWeaponSourceRow(int line,string[] cells,byte[] raw)
    {PhysicalLine=line;Cells=Array.AsReadOnly((string[])cells.Clone());RawRowSha256=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();}
    internal int Number(int column,int min=0,int max=int.MaxValue)
    {if(!int.TryParse(Cells[column],NumberStyles.AllowLeadingSign,CultureInfo.InvariantCulture,out int value)||value<min||value>max)throw new InvalidDataException("weapon_source_number");return value;}
    private int Pair(int column)
    {
        string cell=Cells[column];if(cell.Length==0)return 0;
        var parts=cell.Split(';');if(parts.Length is <1 or >2)throw new InvalidDataException("weapon_source_pair");
        int N(string s){if(!int.TryParse(s,NumberStyles.None,CultureInfo.InvariantCulture,out int v)||v>29700)throw new InvalidDataException("weapon_source_pair");return v;}
        return SourceAttack.PackPair(new(N(parts[0]),parts.Length==2?N(parts[1]):0));
    }
    internal WeaponTemplate Construction()
    {
        // No set bonus or attached script mechanism is implemented by this ordinary base-weapon path.
        if(Cells[13].Length!=0||Cells[23].Length!=0)throw new InvalidDataException("weapon_source_mechanism_unsupported");
        return new(Number(1,0,0),Number(2,0,14),Number(6,-1,5),Number(7,0,65535),Pair(9),Pair(10));
    }
    internal GsOrdinaryWeaponFields Ordinary()
    {
        if(string.IsNullOrEmpty(Cells[0]))throw new InvalidDataException("weapon_source_name");
        return new(Number(1,0,0),Number(2,0,14),Number(3,1),Cells[0],Number(4),Number(14,1,200),Construction());
    }
}
internal sealed record GsOrdinaryWeaponFields(int Genre,int Detail,int Particular,string Name,int Weight,int RequiredLevel,WeaponTemplate Template);
internal sealed class GsWeaponSourceCatalog
{
    internal const string ResourcePath="CombatTestItems/Resources/original/settings/item/weapon.txt";
    private static readonly Lazy<GsWeaponSourceCatalog> shipping=new(()=>Parse(CanonicalItemSourceBytes.ReadTable(
        SourceItemConfiguration.Current,"settings/item/weapon.txt",MobileWeaponSourceTemplates.SourceSha256,1_000_000)));
    internal static GsWeaponSourceCatalog Shipping=>shipping.Value;
    internal IReadOnlyList<string> Headers { get; }
    internal IReadOnlyList<GsWeaponSourceRow> Rows { get; }
    private readonly Dictionary<(int,int,int),GsWeaponSourceRow[]> byIdentity;
    private GsWeaponSourceCatalog(string[] headers,GsWeaponSourceRow[] rows)
    {
        Headers=Array.AsReadOnly(headers);Rows=Array.AsReadOnly(rows);
        var indexed=new List<((int,int,int) Key,GsWeaponSourceRow Row)>();
        foreach(var r in rows)if(int.TryParse(r.Cells[1],out int g)&&int.TryParse(r.Cells[2],out int d)&&int.TryParse(r.Cells[3],out int p))indexed.Add(((g,d,p),r));
        byIdentity=indexed.GroupBy(x=>x.Key).ToDictionary(g=>g.Key,g=>g.Select(x=>x.Row).ToArray());
    }
    internal GsWeaponSourceRow Require(int genre,int detail,int particular)
    {if(!byIdentity.TryGetValue((genre,detail,particular),out var rows)||rows.Length!=1)throw new InvalidDataException("weapon_source_identity_not_unique");return rows[0];}
    internal static GsWeaponSourceCatalog Load(string path,string expectedSha256)
    {
        using var stream=File.OpenRead(path);long length=stream.Length;
        if(length is <1 or >1_000_000)throw new InvalidDataException("weapon_source_budget");
        byte[] bytes=new byte[(int)length];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=expectedSha256)throw new InvalidDataException("weapon_source_sha");
        return Parse(bytes);
    }
    internal static GsWeaponSourceCatalog Parse(byte[] bytes)
    {
        if(bytes.Length is <1 or >1_000_000)throw new InvalidDataException("weapon_source_budget");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);var gbk=Encoding.GetEncoding(936,EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback);
        var rawRows=new List<byte[]>();int start=0;
        for(int i=0;i<bytes.Length;i++)if(bytes[i]==10){if(i==start||bytes[i-1]!=13)throw new InvalidDataException("weapon_source_line");rawRows.Add(bytes.AsSpan(start,i-start-1).ToArray());start=i+1;}
        if(start<bytes.Length)rawRows.Add(bytes.AsSpan(start).ToArray());
        if(rawRows.Count is <2 or >10000)throw new InvalidDataException("weapon_source_rows");
        string[] Decode(byte[] row){try{var s=gbk.GetString(row);if(s.Contains('\r')||s.Contains('\n')||s.Contains('\0'))throw new InvalidDataException("weapon_source_line");var c=s.Split('\t');if(c.Length!=30)throw new InvalidDataException("weapon_source_columns");return c;}catch(DecoderFallbackException e){throw new InvalidDataException("weapon_source_encoding",e);}}
        var header=Decode(rawRows[0]);
        if(Convert.ToHexString(SHA256.HashData(rawRows[0])).ToLowerInvariant()!=HeaderSha256)throw new InvalidDataException("weapon_source_header");
        return new(header,rawRows.Skip(1).Select((b,i)=>new GsWeaponSourceRow(i+2,Decode(b),b)).ToArray());
    }
    private const string HeaderSha256="4d064f28117d5cd827ca1b75e55c47f48a2ba3f6890a704274f14c1154c7a940";
}
