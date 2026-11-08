using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
namespace Jianxia2.BusinessHost.SourceItems;

// Source query only. A native position does not grant ownership or equip permission.
public sealed class OriginalEquipmentPositions
{
    public const string SourceSha256="22bdd3cccf442975c54b964f19de52d6c42774f1ed6007342c076fbd814bb195";
    private readonly ImmutableDictionary<int,int> positions;
    private OriginalEquipmentPositions(ImmutableDictionary<int,int> positions)=>this.positions=positions;
    public static OriginalEquipmentPositions Read(ReadOnlySpan<byte> source)
    {
        if(source.Length!=30936||!Convert.ToHexString(SHA256.HashData(source)).Equals(SourceSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("original_equipment_position_source_identity");
        // Exact hashed module, no Lua execution or arbitrary configuration accepted.
        string text=Encoding.Latin1.GetString(source);
        var table=Regex.Match(text,@"g_tItemDetail2EquipPos\s*=\s*\{(?<body>.*?)\};",RegexOptions.Singleline);
        if(!table.Success)throw new InvalidDataException("original_equipment_position_table");
        var values=ImmutableDictionary.CreateBuilder<int,int>();
        foreach(string line in table.Groups["body"].Value.Split('\n'))
        {
            string active=line.Split("--",2,StringSplitOptions.None)[0].Trim();
            if(active.Length==0)continue;
            var pair=Regex.Match(active,@"^\[(\d+)\]\s*=\s*(\d+),$");
            if(!pair.Success)throw new InvalidDataException("original_equipment_position_entry");
            values.Add(int.Parse(pair.Groups[1].Value,CultureInfo.InvariantCulture),int.Parse(pair.Groups[2].Value,CultureInfo.InvariantCulture));
        }
        return new(values.ToImmutable());
    }
    // Exact get_equip_pos numeric/absent contract at lines 201–205.
    // Null is missing; zero is the real hat slot. Commented entries remain absent.
    public int? Find(int? detail)=>detail is null?null:detail is >=0 and <=15?2:
        positions.TryGetValue(detail.Value,out int position)?position:null;
}
