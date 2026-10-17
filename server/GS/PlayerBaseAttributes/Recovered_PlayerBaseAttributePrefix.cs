using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace GsFoundation.PlayerBaseAttributes;

/// <summary>Explicit original scalar provenance. default is unknown, never original zero.</summary>
public readonly record struct KnownSourceInt
{
    public bool IsKnown { get; }
    private readonly int value;
    private KnownSourceInt(int raw) { value=raw; IsKnown=true; }
    public static KnownSourceInt FromOriginal(int raw)=>new(raw);
    internal int Require()=>IsKnown ? value : throw new InvalidDataException("original_base_attribute_unknown");
}

/// <summary>One original NPC base/cap and the source attribute-owner flat/percent scalars.</summary>
public sealed record OriginalBaseStat(KnownSourceInt NpcBase,KnownSourceInt NpcCapExtension,
    KnownSourceInt AttributeFlat,KnownSourceInt AttributePercent);

/// <summary>Snapshot, not live memory. Keys/offsets are the original GS namespace.</summary>
public sealed record OriginalPlayerBaseInputs(
    KnownSourceInt NpcKind15c,KnownSourceInt NpcLevelD6,KnownSourceInt NpcRouteD2,
    KnownSourceInt Attribute003,KnownSourceInt Attribute004,
    OriginalBaseStat Strength18,OriginalBaseStat Dexterity19,OriginalBaseStat Energy20,
    OriginalBaseStat Vitalty21,OriginalBaseStat Observe22);

public readonly record struct ProjectedFiveAttributes(int Strength18,int Dexterity19,int Energy20,
    int Vitalty21,int Observe22);

/// <summary>
/// Exact pinned faction_bounce loader slice: 4c7e5b..4c7f70 loads only99 rows,
/// 165 one-byte columns per explicit level key. Consumer60737e sign-extends.
/// This bounded managed reader rejects unknown/out-of-slice input, not a native bounds claim.
/// </summary>
public sealed class OriginalFactionBounce
{
    public const string TableSha256="9f4b0a154670fc08d3869c1f2a51730e182804bcacb5062b24354cd86d059223";
    public const int LoadedLevelMaximum=99;
    public const int RouteCount=33;
    private readonly sbyte[] cells;
    private OriginalFactionBounce(sbyte[] value)=>cells=value;
    public static OriginalFactionBounce LoadPinned(ReadOnlySpan<byte> bytes)
    {
        if(!Convert.ToHexString(SHA256.HashData(bytes)).Equals(TableSha256,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("faction_bounce_source_hash");
        // All numeric cells are ASCII. Latin1 preserves separators without needing
        // to reinterpret the pinned GBK headings or request a codepage provider.
        string[] rows=Encoding.Latin1.GetString(bytes).Split('\n');
        var cells=new sbyte[(LoadedLevelMaximum+1)*165];
        var seen=new HashSet<int>();
        for(int row=1;row<=LoadedLevelMaximum;row++)
        {
            string[] columns=rows[row].TrimEnd('\r').Split('\t');
            if(columns.Length!=166)throw new InvalidDataException("faction_bounce_columns");
            int level=int.Parse(columns[0],NumberStyles.Integer,CultureInfo.InvariantCulture);
            if(level<1||level>LoadedLevelMaximum||!seen.Add(level))throw new InvalidDataException("faction_bounce_level_key");
            for(int column=0;column<165;column++)
                cells[level*165+column]=unchecked((sbyte)int.Parse(columns[column+1],NumberStyles.Integer,CultureInfo.InvariantCulture));
        }
        return new(cells);
    }
    public int ReadKnown(int level,int route,int stat)
    {
        if(level<1||level>LoadedLevelMaximum||route<0||route>=RouteCount||stat<0||stat>=5)
            throw new ArgumentOutOfRangeException(nameof(level),"original_loaded_faction_domain");
        return cells[level*165+route*5+stat];
    }
}

/// <summary>
/// Only the kind5 five-stat prefix60746e..607f53 of function60737e.
/// Later HP/MP production and60877c Attack recomputation are deliberately separate.
/// Arithmetic wraps at the original 32-bit instructions; signed division truncates.
/// </summary>
public static class PlayerBaseAttributePrefix
{
    public static ProjectedFiveAttributes Project(OriginalPlayerBaseInputs input,OriginalFactionBounce table)
    {
        ArgumentNullException.ThrowIfNull(input);ArgumentNullException.ThrowIfNull(table);
        if(input.NpcKind15c.Require()!=5)throw new InvalidDataException("original_player_kind5_required");
        int level=input.NpcLevelD6.Require(),route=input.NpcRouteD2.Require();
        RequireSigned16(level);RequireSigned8(route);
        // These two source scalars are at owner+0x0c and+0x10. No inferred
        // current-host injury or resource field is substituted for either.
        int penalty004=unchecked(input.Attribute004.Require()+11999)/12000;
        int penalty003=unchecked(input.Attribute003.Require()+11999)/12000;
        int factor004=unchecked(100-10*penalty004),factor003=unchecked(100-10*penalty003);
        return new(
            One(input.Strength18,table.ReadKnown(level,route,0),factor004,false),
            One(input.Dexterity19,table.ReadKnown(level,route,1),factor004,true),
            One(input.Energy20,table.ReadKnown(level,route,2),factor003,false),
            One(input.Vitalty21,table.ReadKnown(level,route,3),factor004,true),
            One(input.Observe22,table.ReadKnown(level,route,4),null,true));
    }
    private static int One(OriginalBaseStat input,int growth,int? factor,bool signed16Base)
    {
        ArgumentNullException.ThrowIfNull(input);
        int raw=input.NpcBase.Require();if(signed16Base)RequireSigned16(raw);
        int cap=Math.Min(unchecked(input.NpcCapExtension.Require()+999),10000);
        int flat=input.AttributeFlat.Require(),percent=input.AttributePercent.Require();
        int value=factor is int f ? unchecked(raw*f)/100 : raw;
        value=unchecked(value+growth+flat);
        // Do not replace this with value*(100+percent)/100: truncation differs.
        value=unchecked(value+unchecked(value*percent)/100);
        if(unchecked(value-growth)>cap)value=unchecked(cap+growth);
        return Math.Max(value,0);
    }
    private static void RequireSigned16(int value)
    {
        if(value<short.MinValue||value>short.MaxValue)throw new ArgumentOutOfRangeException(nameof(value),"original_signed16_required");
    }
    private static void RequireSigned8(int value)
    {
        if(value<sbyte.MinValue||value>sbyte.MaxValue)throw new ArgumentOutOfRangeException(nameof(value),"original_signed8_required");
    }
}
