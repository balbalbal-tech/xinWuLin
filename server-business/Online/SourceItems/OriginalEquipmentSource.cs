using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
namespace Jianxia2.BusinessHost.SourceItems;

// Evidence/configuration only. Families are source tables, NOT native or saved slot IDs.
public enum OriginalEquipmentFamily { Weapon, Cloth, Shoe, Cap, Ring }
public sealed record OriginalAttackRange(int Minimum,int Maximum);
public sealed record OriginalDefense(int Outer,int Inner);
public sealed record OriginalEquipmentRow(OriginalEquipmentFamily Family,int Line,string SourceSha256,
    int Genre,int Detail,int Particular,string Name,int Weight,int RequiredLevel,
    OriginalAttackRange? PhysicalDamage,OriginalAttackRange? MagicalDamage,OriginalDefense? Defense,
    ImmutableArray<string> Cells)
{
    public string RequiredGender=>Cells[15];
    public string RequiredBody=>Cells[16];
    public string RequiredFaction=>Cells[17];
    public string RequiredSchool=>Cells[27];
    public string TradeRule=>Cells[25];
    public string DiscardRule=>Cells[26];
    public string RepairRule=>Cells[28];
}
public static class OriginalEquipmentSource
{
    public const string SourceCommit="5988037fa7f800370581c30c23d3b12a37655a9c";
    public static string Sha256(OriginalEquipmentFamily family)=>family switch
    {
        OriginalEquipmentFamily.Weapon=>"6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e",
        OriginalEquipmentFamily.Cloth=>"250634074a3038d672782c4a73cacfa8c9276a2018e63a82203a3bbc001c48e6",
        OriginalEquipmentFamily.Shoe=>"f1bd4d219cf326435500f25c9c7a113adab293912f73457dc9dbd9b1cf75baea",
        OriginalEquipmentFamily.Cap=>"d9269305cd623071ce0852f6140d8c703a05f1a49e1c582278a80dfbec8de439",
        OriginalEquipmentFamily.Ring=>"a20dd1585d628da9c5a3eb7ac571a4231221d71338df3e8c821790bba33fd448",
        _=>throw new ArgumentOutOfRangeException(nameof(family))
    };
    // One-based physical line, including the header. Identity must be explicitly supplied.
    // No grants, instances, slot admission, formula, script or mutable Store is exposed.
    public static OriginalEquipmentRow Read(OriginalEquipmentFamily family,ReadOnlySpan<byte> bytes,int line,int detail,int particular)
    {
        string hash=Sha256(family);
        if(bytes.Length is <1 or >4*1024*1024||!Convert.ToHexString(SHA256.HashData(bytes)).Equals(hash,StringComparison.OrdinalIgnoreCase))throw Bad("source_hash");
        if(line<2)throw Bad("line");
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        string text=Encoding.GetEncoding("gb18030",EncoderFallback.ExceptionFallback,DecoderFallback.ExceptionFallback).GetString(bytes);
        using var reader=new StringReader(text);string? row=null;
        for(int index=1;index<=line;index++){row=reader.ReadLine();if(row is null)throw Bad("line");}
        var cells=row!.Split('\t').ToImmutableArray();
        if(cells.Length!=30||string.IsNullOrWhiteSpace(cells[0]))throw Bad("row_shape");
        int genre=Number(cells[1]),actualDetail=Number(cells[2]),actualParticular=Number(cells[3]);
        if(genre!=0||detail!=actualDetail||particular!=actualParticular)throw Bad("row_identity");
        bool weapon=family==OriginalEquipmentFamily.Weapon;
        int expected=family switch{OriginalEquipmentFamily.Cloth=>100,OriginalEquipmentFamily.Shoe=>101,OriginalEquipmentFamily.Cap=>103,OriginalEquipmentFamily.Ring=>102,_=>actualDetail};
        if(actualDetail!=expected)throw Bad("family_identity");
        OriginalAttackRange? Attack(string cell)
        {var pair=Pair(cell);if(pair is null)return null;if(pair.Value.First>pair.Value.Second)throw Bad("attack_range");return new(pair.Value.First,pair.Value.Second);}
        var defense=weapon?null:Pair(cells[8]);
        return new(family,line,hash,genre,actualDetail,actualParticular,cells[0],Number(cells[4]),Number(cells[14]),
            weapon?Attack(cells[9]):null,weapon?Attack(cells[10]):null,
            defense is{} d?new(d.First,d.Second):null,cells);
    }
    private static (int First,int Second)? Pair(string value)
    {if(value.Length==0)return null;var parts=value.Split(';');if(parts.Length!=2)throw Bad("stat_pair");return(Number(parts[0]),Number(parts[1]));}
    private static int Number(string value)=>int.TryParse(value,NumberStyles.None,CultureInfo.InvariantCulture,out int n)&&n>=0?n:throw Bad("number");
    private static InvalidDataException Bad(string code)=>new("original_equipment_"+code);
}
