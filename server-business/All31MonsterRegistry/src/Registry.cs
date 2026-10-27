using System.Collections.Immutable;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace XinWuLin.All31SourceMonsters;
/// <summary>Source identity registry only. Does not grant attack, kill, XP or original GS authority.</summary>
public sealed class All31Registry
{
    // Historical source/version identifiers retained for existing save/wire compatibility.
    // They are NOT assertions about the bytes currently loaded.
    public const string FileSha256="a679db3057e01b1f7927ac59f4712f12bf97bcaab2a77d73c2a124ed528fb990";
    public const string WorldSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    public const string PopulationSha256="0cc8f13dd07f5bd1923fb9e1c5cc66f4f0c826708b14b8110aab26b4933f9816";
    public const string MapConfigurationSha256="b4b755eb287ccedc0b648549fd6ba04abad8878fa23351e1b2d42169fbec64a8";
    public const int MaximumFileBytes=8*1024*1024;
    public static readonly ImmutableArray<uint> AllowedMaps=[1,2,3,4,5,7,8,9,12,14,22,25,27,29,33,34,35,36,37,38,39,41,67,71,86,93,105,107,134,168,170];
    // Observed digest is diagnostic provenance only; never an admission requirement.
    [System.Text.Json.Serialization.JsonIgnore]
    public string ActualFileSha256{get;}
    public ImmutableDictionary<uint,MonsterRow> Monsters{get;}
    public ImmutableDictionary<uint,MapBudget> Budgets{get;}
    private readonly ImmutableDictionary<uint,ImmutableArray<MonsterRow>> maps;
    private sealed record Document(uint Version,string Profile,string WorlddbSha256,string SchemaRevision,string PopulationDecodedSha256,string MapConfigurationSha256,string ScopeSha256,string Authority,bool CombatPolicyBound,ImmutableArray<MapBudget> Maps,ImmutableArray<MonsterRow> Monsters);
    private All31Registry(Document d,string actualFileSha256)
    {
        ActualFileSha256=actualFileSha256;
        Monsters=d.Monsters.ToImmutableDictionary(x=>x.EntityId);Budgets=d.Maps.ToImmutableDictionary(x=>x.MapId);
        maps=AllowedMaps.ToImmutableDictionary(x=>x,x=>d.Monsters.Where(r=>r.MapId==x).ToImmutableArray());
    }
    public ImmutableArray<MonsterRow> ForMap(uint mapId)=>maps.TryGetValue(mapId,out var rows)?rows:throw new InvalidDataException("all31_unknown_map");
    public ImmutableDictionary<uint,ImmutableArray<MonsterRow>> SelectMaps(IEnumerable<uint> configuredMapIds)
    {
        ArgumentNullException.ThrowIfNull(configuredMapIds);var selected=configuredMapIds.Take(32).ToArray();
        if(selected.Length is <1 or >31||selected.Distinct().Count()!=selected.Length||selected.Any(x=>!maps.ContainsKey(x)))throw new InvalidDataException("all31_selected_scope");
        return selected.ToImmutableDictionary(x=>x,x=>maps[x]);
    }
    public static All31Registry LoadFile(string path)
    {
        if(!Path.IsPathFullyQualified(path)||(File.GetAttributes(path)&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("all31_absolute_regular_file");
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length is <1 or >MaximumFileBytes)throw new InvalidDataException("all31_file_budget");
        var bytes=new byte[(int)file.Length];file.ReadExactly(bytes);if(file.ReadByte()!=-1)throw new InvalidDataException("all31_file_changed");return Load(bytes);
    }
    public static All31Registry Load(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1 or >MaximumFileBytes)throw new InvalidDataException("all31_file_budget");
        string actualFileSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        // UTF-8 BOM is transport text encoding, not part of the JSON document.
        if(bytes.StartsWith(new byte[]{0xef,0xbb,0xbf}))bytes=bytes[3..];
        using var json=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=8});int nodes=0;Unique(json.RootElement,ref nodes);
        var d=json.RootElement.Deserialize<Document>(new JsonSerializerOptions(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=8})??throw new InvalidDataException("all31_document");
        if(d.Version!=1||d.Profile!="NEW-all31-source-Monster-registry-v1"||!Hex(d.WorlddbSha256)||string.IsNullOrWhiteSpace(d.SchemaRevision)||!Hex(d.PopulationDecodedSha256)||!Hex(d.MapConfigurationSha256)||!Hex(d.ScopeSha256)||d.CombatPolicyBound||d.Authority!="NEW-one-retained-row-one-entity; not original GS dynamic spawn completeness")throw new InvalidDataException("all31_profile");
        if(d.Maps.IsDefault||d.Monsters.IsDefault||d.Maps.Any(x=>x is null)||d.Monsters.Any(x=>x is null)||d.Maps.Length!=31||!d.Maps.Select(x=>x.MapId).SequenceEqual(AllowedMaps)||d.Monsters.Length!=6097)throw new InvalidDataException("all31_denominator");
        uint previous=0;
        foreach(var r in d.Monsters)
        {
            if(r.EntityId<=previous||r.EntityId!=100_000_000UL+r.SpawnId||!AllowedMaps.Contains(r.MapId)||r.RuntimeMapId!=1_000_000UL+r.MapId||r.Role!="Monster"||r.SourceTable!="creature_spawn"||r.SourceCharRace==3||r.SourceCharElite is <2 or >7||!Finite(r.X)||!Finite(r.Y)||!Finite(r.Z)||!Finite(r.Heading)||!Hex(r.BinarySpawnRowSha256)||!Hex(r.CanonicalDecodedSpawnSha256)||r.BinarySpawnRowSha256==r.CanonicalDecodedSpawnSha256||!Hex(r.BinaryPrototypeRowSha256)||!Hex(r.CanonicalDecodedPrototypeSha256)||r.BinaryPrototypeRowSha256==r.CanonicalDecodedPrototypeSha256)throw new InvalidDataException("all31_identity");previous=r.EntityId;
        }
        foreach(var m in d.Maps)
        {
            var rows=d.Monsters.Where(x=>x.MapId==m.MapId).ToArray();
            if(m.RuntimeMapId!=1_000_000UL+m.MapId||m.MonsterCount!=rows.Length||m.MaximumRuntimeTargets!=rows.Length||m.MonsterCount>930||m.HealthPagesAt32!=(rows.Length+31)/32||m.SourceCreatureRows!=m.MonsterCount+m.NpcExcluded||m.PrototypeCount!=rows.Select(x=>x.PrototypeId).Distinct().Count()||m.RespawnFlagCount!=rows.Count(x=>x.Respawn)||m.PlaceholderFlagCount!=rows.Count(x=>x.Placeholder)||m.JoinCombatFalseCount!=rows.Count(x=>!x.SourceJoinCombat)||m.UndeadFlagCount!=rows.Count(x=>x.SourceUndead)||!m.SourceMapTypes.SequenceEqual(rows.Select(x=>x.SourceMapType).Distinct().Order()))throw new InvalidDataException("all31_map_budget");
        }
        if(d.Maps.Sum(x=>x.NpcExcluded)!=748||d.Maps.Sum(x=>x.PortalExcluded)!=78||d.Maps.Count(x=>x.MonsterCount==0)!=11)throw new InvalidDataException("all31_exclusions");
        return new(d,actualFileSha256);
    }
    private static bool Finite(double n)=>double.IsFinite(n)&&Math.Abs(n)<=1_000_000;
    private static bool Hex(string? s)=>s is{Length:64}&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static void Unique(JsonElement e,ref int count)
    {
        if(++count>500_000)throw new InvalidDataException("all31_json_budget");
        if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.Ordinal);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("all31_duplicate_key");Unique(p.Value,ref count);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v,ref count);
    }
}
