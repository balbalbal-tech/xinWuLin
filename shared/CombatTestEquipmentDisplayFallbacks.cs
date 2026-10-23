using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
namespace Jianxia2.Shared;

// Presentation-only NEW fallback profiles. No GS tuple mapping, item admission, stats or skill authority.
public sealed record EquipmentFallbackDisplay(string Key,int SourceWeaponType,uint ResourceEvidenceUnityItem,uint Model,int HandType,string Resource,IReadOnlyList<int> SupportedBodies);
public sealed record EquipmentFallbackMotion(int SourceWeaponType,int Body,uint ActionEvidenceUnityItem,int ThirdClass);
public sealed record EquipmentFallbackCatalog(string Sha256,string SourceSha256,IReadOnlyList<EquipmentFallbackDisplay> Displays,IReadOnlyList<EquipmentFallbackMotion> Motions);
public static class CombatTestEquipmentDisplayFallbacks
{
    public const string Authority="NEW-type-scoped-display-and-motion-not-original-item-mapping";
    public const string WeaponSourceSha256="6938f4d9574da3e1dd0b3a3a6c9efd5eadb59b1da270b18c36077f2a2e46442e";
    private static readonly Lazy<EquipmentFallbackCatalog> snapshot=new(ReadEmbedded);
    public static EquipmentFallbackCatalog Catalog=>snapshot.Value;
    private static EquipmentFallbackCatalog ReadEmbedded()
    {
        using var stream=typeof(CombatTestEquipmentDisplayFallbacks).Assembly.GetManifestResourceStream("CombatTestEquipment.DisplayFallbacks")
            ??throw new InvalidDataException("equipment_fallback_resource_missing");
        return Read(stream);
    }
    public static EquipmentFallbackCatalog Read(Stream stream)
    {
        using var memory=new MemoryStream();var buffer=new byte[4096];int count;
        while((count=stream.Read(buffer,0,buffer.Length))>0){if(memory.Length+count>65536)throw new InvalidDataException("equipment_fallback_budget");memory.Write(buffer,0,count);}
        return Parse(memory.ToArray());
    }
    public static EquipmentFallbackCatalog Parse(byte[] bytes,string? expectedSha256=null)
    {
        if(bytes is null||bytes.Length is <1 or >65536)throw new InvalidDataException("equipment_fallback_budget");
        bytes=(byte[])bytes.Clone();string hash=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(expectedSha256 is not null&&expectedSha256!=hash)throw new InvalidDataException("equipment_fallback_hash");
        using(var doc=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=8}))Unique(doc.RootElement);
        var resolver=new DefaultJsonTypeInfoResolver();resolver.Modifiers.Add(t=>{if(t.Kind==JsonTypeInfoKind.Object)foreach(var p in t.Properties)p.IsRequired=true;});
        var m=JsonSerializer.Deserialize<Manifest>(bytes,new JsonSerializerOptions{PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,TypeInfoResolver=resolver})??throw new InvalidDataException("equipment_fallback_json");
        if(m.SchemaVersion!=1||m.Authority!=Authority||m.SourceVisualMapping is not null||m.SourceSha256!=WeaponSourceSha256||
            m.Displays is not{Length:>0 and <=32}||m.Motions is not{Length:>0 and <=64})throw new InvalidDataException("equipment_fallback_schema");
        var displays=new List<EquipmentFallbackDisplay>();var motions=new List<EquipmentFallbackMotion>();
        foreach(var d in m.Displays)
        {
            if(d is null||!Token(d.Key)||d.SourceWeaponType is <0 or >14||d.ResourceEvidenceUnityItem==0||d.Model==0||d.HandType is <1 or >3||
                !System.Text.RegularExpressions.Regex.IsMatch(d.Resource??"",@"\Awea_[a-z0-9_]+\z")||d.SupportedBodies is not{Count:>0 and <=2}||
                d.SupportedBodies.Any(b=>b is not(1 or 2))||d.SupportedBodies.Distinct().Count()!=d.SupportedBodies.Count||
                displays.Any(x=>x.Key==d.Key||x.SourceWeaponType==d.SourceWeaponType))throw new InvalidDataException("equipment_fallback_display");
            displays.Add(d with{SupportedBodies=Array.AsReadOnly(d.SupportedBodies.ToArray())});
        }
        foreach(var mtn in m.Motions)
        {
            if(mtn is null||mtn.SourceWeaponType is <0 or >14||mtn.Body is not(1 or 2)||mtn.ActionEvidenceUnityItem==0||mtn.ThirdClass is <1 or >15||
                !displays.Any(d=>d.SourceWeaponType==mtn.SourceWeaponType&&d.SupportedBodies.Contains(mtn.Body))||
                motions.Any(x=>x.SourceWeaponType==mtn.SourceWeaponType&&x.Body==mtn.Body))throw new InvalidDataException("equipment_fallback_motion");
            motions.Add(mtn);
        }
        if(displays.Any(d=>d.SupportedBodies.Any(b=>!motions.Any(mtn=>mtn.SourceWeaponType==d.SourceWeaponType&&mtn.Body==b))))throw new InvalidDataException("equipment_fallback_motion_missing");
        return new(hash,m.SourceSha256,new ReadOnlyCollection<EquipmentFallbackDisplay>(displays),new ReadOnlyCollection<EquipmentFallbackMotion>(motions));
    }
    private static bool Token(string? s)=>s is{Length:>0 and <=96}&&s.All(c=>char.IsAsciiLetterOrDigit(c)||c is '-' or '_');
    private static void Unique(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!names.Add(p.Name))throw new InvalidDataException("equipment_fallback_duplicate_property");Unique(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var child in e.EnumerateArray())Unique(child);
    }
    private sealed record Manifest(int SchemaVersion,string Authority,JsonElement? SourceVisualMapping,string SourceSha256,EquipmentFallbackDisplay[] Displays,EquipmentFallbackMotion[] Motions);
}
