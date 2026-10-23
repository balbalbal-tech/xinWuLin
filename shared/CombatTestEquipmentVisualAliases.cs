using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
namespace Jianxia2.Shared;

// NEW presentation-only aliases. Never inventory admission, original item IDs, stats or skill authority.
public sealed record CombatTestEquipmentVisualAlias(string Key,uint PresentationType,string EvidenceMode,string Reason,
    int Genre,int Detail,int Particular,string Name,string SourcePath,int PhysicalLine,string SourceSha256,string RawRowSha256,
    uint DonorUnityItem,int DonorGenre,int DonorDetail,int DonorParticular,string DonorName,uint DonorModel,int DonorHandType,
    int DonorThirdClass,string DonorResource,IReadOnlyList<int> SupportedBodies);
public static class CombatTestEquipmentVisualAliases
{
    public const uint MinimumPresentationType=1000000,MaximumPresentationType=1099999;
    public const string NewEvidenceMode="NEW-visual-alias-not-historical-item-mapping";
    private static readonly Lazy<IReadOnlyList<CombatTestEquipmentVisualAlias>> snapshot=new(ReadEmbedded);
    public static IReadOnlyList<CombatTestEquipmentVisualAlias> Entries=>snapshot.Value;
    public static CombatTestEquipmentVisualAlias? FindSource(int genre,int detail,int particular)=>Entries.SingleOrDefault(x=>x.Genre==genre&&x.Detail==detail&&x.Particular==particular);
    public static CombatTestEquipmentVisualAlias? FindPresentationType(uint type)=>Entries.SingleOrDefault(x=>x.PresentationType==type);
    // Client passes its actual original registry (not an alias-capable fallback lookup).
    // This rejects current/future collisions instead of guessing a universal original-ID upper bound.
    public static void ValidateRegisteredTypes(IEnumerable<uint> originalTypes)
    {
        var original=originalTypes.ToHashSet();
        if(Entries.Any(x=>original.Contains(x.PresentationType)||ConfiguredWeaponDefinitions.FindType(x.PresentationType) is not null))
            throw new InvalidDataException("combat_test_visual_alias_type_collision");
    }
    private static IReadOnlyList<CombatTestEquipmentVisualAlias> ReadEmbedded()
    {
        using var stream=typeof(CombatTestEquipmentVisualAliases).Assembly.GetManifestResourceStream("CombatTestEquipment.VisualAliases")
            ??throw new InvalidDataException("combat_test_visual_alias_resource_missing");
        if(stream.Length is <1 or >65536)throw new InvalidDataException("combat_test_visual_alias_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(stream.ReadByte()!=-1)throw new InvalidDataException("combat_test_visual_alias_budget");
        return Parse(bytes);
    }
    public static IReadOnlyList<CombatTestEquipmentVisualAlias> Parse(byte[] bytes)
    {
        if(bytes is null||bytes.Length is <1 or >65536)throw new InvalidDataException("combat_test_visual_alias_budget");
        using(var doc=JsonDocument.Parse(bytes))Unique(doc.RootElement);
        var resolver=new DefaultJsonTypeInfoResolver();resolver.Modifiers.Add(t=>{if(t.Kind==JsonTypeInfoKind.Object)foreach(var p in t.Properties)p.IsRequired=true;});
        var parsed=JsonSerializer.Deserialize<Manifest>(bytes,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,TypeInfoResolver=resolver})
            ??throw new InvalidDataException("combat_test_visual_alias_json");
        if(parsed.SchemaVersion!=1||parsed.Authority!="new-explicit-cosmetic-alias-no-item-admission"||parsed.Aliases is null||parsed.Aliases.Length>128)
            throw new InvalidDataException("combat_test_visual_alias_schema");
        var aliases=new List<CombatTestEquipmentVisualAlias>();
        foreach(var a in parsed.Aliases)
        {
            if(a is null||!Token(a.Key)||a.PresentationType is <MinimumPresentationType or >MaximumPresentationType||
                a.EvidenceMode!=NewEvidenceMode||string.IsNullOrWhiteSpace(a.Reason)||a.Reason.Length>512||a.Reason.Any(char.IsControl)||
                a.Genre!=0||a.Detail is <0 or >14||a.Particular<0||string.IsNullOrWhiteSpace(a.Name)||a.Name.Length>128||a.Name.Any(char.IsControl)||
                a.SourcePath!="settings/item/weapon.txt"||a.PhysicalLine<2||!Hash(a.SourceSha256)||!Hash(a.RawRowSha256))
                throw new InvalidDataException("combat_test_visual_alias_source");
            if(a.DonorUnityItem==0||a.DonorUnityItem is >=MinimumPresentationType and <=MaximumPresentationType||
                a.DonorGenre!=a.Genre||a.DonorDetail!=a.Detail||a.DonorParticular<0||string.IsNullOrWhiteSpace(a.DonorName)||a.DonorName.Length>128||a.DonorName.Any(char.IsControl)||
                a.DonorModel==0||a.DonorHandType is <1 or >3||a.DonorThirdClass is <1 or >15||!Token(a.DonorResource)||
                a.SupportedBodies is not{Count:>0 and <=2}||a.SupportedBodies.Any(x=>x is not(1 or 2))||a.SupportedBodies.Distinct().Count()!=a.SupportedBodies.Count||
                a.DonorGenre==a.Genre&&a.DonorDetail==a.Detail&&a.DonorParticular==a.Particular)
                throw new InvalidDataException("combat_test_visual_alias_donor");
            if(aliases.Any(x=>x.Key==a.Key||x.PresentationType==a.PresentationType||x.Genre==a.Genre&&x.Detail==a.Detail&&x.Particular==a.Particular)||ConfiguredWeaponDefinitions.FindType(a.PresentationType) is not null)
                throw new InvalidDataException("combat_test_visual_alias_duplicate_or_collision");
            aliases.Add(a with{SupportedBodies=Array.AsReadOnly(a.SupportedBodies.ToArray())});
        }
        return new ReadOnlyCollection<CombatTestEquipmentVisualAlias>(aliases);
    }
    private static bool Hash(string? s)=>s is{Length:64}&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static bool Token(string? s)=>s is{Length:>0 and <=128}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_');
    private static void Unique(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("combat_test_visual_alias_duplicate_property");Unique(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var x in e.EnumerateArray())Unique(x);
    }
    private sealed record Manifest(int SchemaVersion,string Authority,CombatTestEquipmentVisualAlias[] Aliases);
}
