using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace Jianxia2.Server.GS.Actors;

public readonly record struct OriginalTable5SkillSlot(short SkillId,short Level,sbyte Weight);

public enum OriginalTable5Human { Dipi=47,Hunhun=49,Eba=107 }

/// <summary>NEW bounded capability produced only from three pinned original GBK rows.
/// It is not a client model, a mobile template ID or a completed native NPC template.</summary>
public sealed class NewSourceTable5TemplateCapability
{
    private NewSourceTable5TemplateCapability(int row,string name,uint key,int regen,int searchD6,string rowSha,OriginalTable5SkillSlot[] skills)
    { PhysicalRow=row;OriginalName=name;OriginalTemplateKey1380=key;HpRecoveryFlag14D0=regen;OriginalSearchD6=checked((short)searchD6);OriginalGbkRowSha256=rowSha; originalSkills=skills; }
    private readonly OriginalTable5SkillSlot[] originalSkills;
    public OriginalTable5SkillSlot[] CopyOriginalSkillSlots()=>(OriginalTable5SkillSlot[])originalSkills.Clone();
    public int PhysicalRow { get; }
    public string OriginalName { get; }
    public uint OriginalTemplateKey1380 { get; }
    public int HpRecoveryFlag14D0 { get; }
    public short OriginalSearchD6 { get; }
    public string OriginalGbkRowSha256 { get; }
    public short TableAi=>5;
    public int RegistryId=>3;
    public short Vision=>300;
    public short Interval=>9;
    private static readonly Lazy<IReadOnlyDictionary<int,NewSourceTable5TemplateCapability>> originals=new(LoadPinned);
    public static NewSourceTable5TemplateCapability FromOriginal(OriginalTable5Human human) =>
        originals.Value.TryGetValue((int)human,out var result)?result:throw new ArgumentOutOfRangeException(nameof(human));
    internal static bool IsCanonical(NewSourceTable5TemplateCapability value) =>
        originals.Value.TryGetValue(value.PhysicalRow,out var actual) && ReferenceEquals(actual,value);
    private sealed record PinnedRow(int PhysicalRow,string RawGbkBase64,string RawSha256);
    private static IReadOnlyDictionary<int,NewSourceTable5TemplateCapability> LoadPinned()
    {
        using var stream=typeof(NewSourceTable5TemplateCapability).Assembly.GetManifestResourceStream("Table5HumanRows.json")
            ??throw new InvalidOperationException("Pinned original table5 rows missing.");
        using var buffer=new MemoryStream();stream.CopyTo(buffer);var bytes=buffer.ToArray();
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!="190f5e913f10beb6ac19db6564c27d4f1fc4c48d17f4e84aff9906332cbe8b9c")
            throw new InvalidOperationException("Pinned original table5 resource hash differs.");
        var rows=JsonSerializer.Deserialize<PinnedRow[]>(bytes)??throw new InvalidOperationException("Pinned table5 rows invalid.");
        if(rows.Length!=3)throw new InvalidOperationException("Exact three-row finite domain required.");
        var result=new Dictionary<int,NewSourceTable5TemplateCapability>();
        foreach(var row in rows)
        {
            var raw=Convert.FromBase64String(row.RawGbkBase64);
            var hash=Convert.ToHexString(SHA256.HashData(raw)).ToLowerInvariant();
            if(hash!=row.RawSha256)throw new InvalidOperationException("Original GBK row hash differs.");
            var fields=new List<byte[]>();int begin=0;
            for(int i=0;i<=raw.Length;i++)if(i==raw.Length||raw[i]==9){fields.Add(raw.AsSpan(begin,i-begin).ToArray());begin=i+1;}
            var expected=row.PhysicalRow switch
            {
                47=>(Name:"地痞",Gbk:"B5D8C6A6",Key:0xedacd627u),
                49=>(Name:"混混",Gbk:"BBECBBEC",Key:0xeda8b81cu),
                107=>(Name:"恶霸",Gbk:"B6F1B0D4",Key:0xeda1e62cu),
                _=>throw new InvalidOperationException("Unsupported original physical row.")
            };
            int Integer(int column,int fallback=0)=>fields[column-1].Length==0?fallback:
                int.Parse(Encoding.ASCII.GetString(fields[column-1]),System.Globalization.CultureInfo.InvariantCulture);
            if(fields.Count!=54||Convert.ToHexString(fields[0])!=expected.Gbk || Integer(2)!=0 ||
                Integer(23)!=300||Integer(24)!=5||Integer(25)!=9||Integer(40)!=20||Integer(46,1)!=1)
                throw new InvalidOperationException("Original finite table5 fields differ.");
            uint key=HashNameAt4B306A(fields[0]);
            if(key!=expected.Key)throw new InvalidOperationException("Original computed template hash differs.");
            //5f76f3/5f774d/5f77a7: four triples, default0, then source short/byte stores.
            var skills=Enumerable.Range(0,4).Select(i=>new OriginalTable5SkillSlot(unchecked((short)Integer(26+3*i)),unchecked((short)Integer(27+3*i)),unchecked((sbyte)Integer(28+3*i)))).ToArray();
            if(skills[0]!=new OriginalTable5SkillSlot(701,2,100)||skills.Skip(1).Any(x=>x!=default))
                throw new InvalidOperationException("Pinned finite template skill domain differs.");
            result.Add(row.PhysicalRow,new(row.PhysicalRow,expected.Name,key,Integer(46,1),Integer(40),hash,skills));
        }
        return result;
    }
    // 5f70cd calls4b306a(name,0): lower ASCII, signed-byte weighting, uint32 wrap,
    // one unsigned modulus subtraction, multiply -17, final XOR. No Unicode hash.
    private static uint HashNameAt4B306A(byte[] name)
    {
        if(name.Length is <1 or >63 || name.Contains((byte)0))throw new InvalidOperationException("Pinned name outside loader's finite source domain.");
        unchecked
        {
            uint hash=0;int index=0;
            foreach(byte raw in name)
            {
                byte lower=raw is >=65 and <=90?(byte)(raw+32):raw;
                uint sum=hash+(uint)((sbyte)lower*++index);
                if(sum>=0x8000000bu)sum-=0x8000000bu;
                hash=0u-sum*17u;
            }
            return hash^0x12345678u;
        }
    }
}
