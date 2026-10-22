using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost;
internal sealed record ConfiguredWeaponTemplate(string Key,uint ClientType,int Genre,int Detail,int Particular,string RowSha256,string Mechanism,uint VisualAlias,bool CombatEnabled);
internal sealed record ConfiguredWeaponManifest(int Version,string SourceSha256,ConfiguredWeaponTemplate[] Templates);
internal sealed class ConfiguredWeaponCatalog
{
    internal static readonly ConfiguredWeaponCatalog Shipping=Parse(ConfiguredEquipmentManifest.Json,GsWeaponSourceCatalog.Shipping);
    private readonly Dictionary<string,ConfiguredWeaponTemplate> definitions;
    private readonly GsWeaponSourceCatalog source;
    internal string SourceSha256{get;}
    internal IEnumerable<string> Keys=>definitions.Keys;
    internal GsWeaponSourceCatalog FullSource=>source;
    private ConfiguredWeaponCatalog(ConfiguredWeaponTemplate[] rows,GsWeaponSourceCatalog source,string sha){definitions=rows.ToDictionary(r=>r.Key);this.source=source;SourceSha256=sha;}
    internal static string Hash(string text)=>Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    internal static ConfiguredWeaponCatalog Parse(string json,GsWeaponSourceCatalog source)=>ParseCore(json,source,MobileWeaponSourceTemplates.SourceSha256);
    internal static ConfiguredWeaponCatalog ParseRegistered(string json,GsWeaponSourceCatalog source,string sha)=>ParseCore(json,source,sha);
    private static ConfiguredWeaponCatalog ParseCore(string json,GsWeaponSourceCatalog source,string sha)
    {
        var m=JsonSerializer.Deserialize<ConfiguredWeaponManifest>(json,new JsonSerializerOptions{PropertyNameCaseInsensitive=false,PropertyNamingPolicy=JsonNamingPolicy.CamelCase,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow})??throw new InvalidDataException("configured_manifest_null");
        if(m.Version!=2||m.SourceSha256!=sha||m.Templates is not{Length:>0 and<=128}||m.Templates.Any(d=>d is null)||m.Templates.Select(d=>d.Key).Distinct().Count()!=m.Templates.Length||m.Templates.Select(d=>d.ClientType).Distinct().Count()!=m.Templates.Length)throw new InvalidDataException("configured_manifest_shape");
        foreach(var d in m.Templates)
        {
            if(d.Key is not{Length:>=1 and<=96}||d.Key.Any(c=>!char.IsAsciiLetterOrDigit(c)&&c is not '-' and not '.')||d.ClientType is<900000 or>999999||d.Genre!=0||d.Detail!=3||d.Particular<1||d.Mechanism!="ordinary-base-blade-v1"||d.VisualAlias!=1001||d.CombatEnabled)throw new InvalidDataException("configured_mechanism_unsupported");
            var row=source.Require(d.Genre,d.Detail,d.Particular);if(d.RowSha256!=row.RawRowSha256)throw new InvalidDataException("configured_row_sha");ValidateInventoryDomain(row.Ordinary());
            // Exact known resource alias, never guessed by name. Original GS paths must match both icon and held model evidence.
            var visual=GsWeaponSourceCatalog.Shipping.Require(0,3,53);foreach(int i in new[]{18,19,21,22})if(row.Cells[i]!=visual.Cells[i])throw new InvalidDataException("configured_visual_alias_unproven");
        }
        return new(m.Templates,source,sha);
    }
    internal static void ValidateInventoryDomain(GsOrdinaryWeaponFields d)
    {if(d.Name.Length is<1 or>128||d.Name.Any(char.IsControl)||d.Weight is<0 or>1_000_000||d.RequiredLevel is<1 or>99||d.Particular is<1 or>1_000_000)throw new InvalidDataException("configured_inventory_domain");}
    internal ConfiguredWeaponTemplate Require(string key)=>definitions.TryGetValue(key,out var d)?d:throw new InvalidDataException("configured_template_unknown");
    internal GsOrdinaryWeaponFields Source(string key){var d=Require(key);return source.Require(d.Genre,d.Detail,d.Particular).Ordinary();}
    internal string DefinitionHash(string key)=>Hash(SourceSha256+"|"+JsonSerializer.Serialize(Require(key)));
}
