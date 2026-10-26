using System.Collections.ObjectModel;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.ConfiguredWorld;

namespace Jianxia2.BusinessHost.ConfiguredWorld;

/// <summary>Bounded data-only construction. This never executes old GS/Lua or invents a GS map pairing.</summary>
public sealed class NewConfiguredPopulationCatalog
{
    private sealed record Packed(string Format,int Version,string Encoding,int CompressedBytes,int DecodedBytes,
        string CompressedSha256,string DecodedSha256,string Data);
    private const int MaximumPackedBytes=8*1024*1024,MaximumCompressedBytes=4*1024*1024;
    private readonly IReadOnlyDictionary<uint,IReadOnlyList<NewConfiguredEntity>> maps;
    private readonly IReadOnlyDictionary<uint,NewConfiguredPopulationCoverage> coverage;
    public string IdentitySha256 {get;}
    public string DataAuthority {get;}
    public IReadOnlyList<NewConfiguredPopulationCoverage> Coverage {get;}
    public IReadOnlyList<NewConfiguredEntity> AllEntities {get;}
    private NewConfiguredPopulationCatalog(string identity,NewConfiguredPopulationConfiguration c)
    {
        IdentitySha256=identity;DataAuthority=c.DataAuthority;
        AllEntities=Array.AsReadOnly(c.Entities.OrderBy(x=>x.ClientMapId).ThenBy(x=>x.EntityId).ToArray());
        Coverage=Array.AsReadOnly(c.Coverage.OrderBy(x=>x.ClientMapId).ToArray());
        coverage=new ReadOnlyDictionary<uint,NewConfiguredPopulationCoverage>(Coverage.ToDictionary(x=>x.ClientMapId));
        maps=new ReadOnlyDictionary<uint,IReadOnlyList<NewConfiguredEntity>>(c.Entities.GroupBy(x=>x.ClientMapId)
            .ToDictionary(x=>x.Key,x=>(IReadOnlyList<NewConfiguredEntity>)Array.AsReadOnly(x.OrderBy(e=>e.EntityId).ToArray())));
    }
    public static NewConfiguredPopulationCatalog Load(string path)
    {
        if(!Path.IsPathFullyQualified(path))throw Bad("absolute_path_required");
        using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read);
        if(file.Length is <1 or >NewConfiguredPopulationContract.MaximumFileBytes)throw Bad("file_budget");
        byte[] bytes=new byte[checked((int)file.Length)];file.ReadExactly(bytes);
        if(file.ReadByte()!=-1)throw Bad("file_changed");
        return Compile(bytes);
    }
    public static NewConfiguredPopulationCatalog Compile(ReadOnlyMemory<byte> bytes)
        =>CompileCore(bytes,true);
    private static NewConfiguredPopulationCatalog CompileCore(ReadOnlyMemory<byte> bytes,bool allowPacked)
    {
        if(bytes.Length is <1 or >NewConfiguredPopulationContract.MaximumFileBytes)throw Bad("file_budget");
        NewConfiguredPopulationConfiguration c;
        try
        {
            using var document=JsonDocument.Parse(bytes,new JsonDocumentOptions{MaxDepth=10});Unique(document.RootElement);
            if(document.RootElement.ValueKind!=JsonValueKind.Object)throw Bad("object_required");
            if(document.RootElement.TryGetProperty("format",out _))
            {
                if(!allowPacked||bytes.Length>MaximumPackedBytes)throw Bad("packed_budget_or_nested");
                var p=document.RootElement.Deserialize<Packed>(new JsonSerializerOptions(JsonSerializerDefaults.Web)
                    {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,PropertyNameCaseInsensitive=false})??throw Bad("packed_missing");
                if(p.Format!="NEW-configured-population-packed-v1"||p.Version!=1||p.Encoding!="gzip-base64"||p.CompressedBytes is <1 or >MaximumCompressedBytes||
                    p.DecodedBytes is <1 or >NewConfiguredPopulationContract.MaximumFileBytes||!Hex(p.CompressedSha256,64)||!Hex(p.DecodedSha256,64)||
                    p.Data is null||p.Data.Length!=checked(((p.CompressedBytes+2)/3)*4))throw Bad("packed_header");
                byte[] compressed;
                try{compressed=Convert.FromBase64String(p.Data);}catch(FormatException error){throw new InvalidDataException("configured_population_packed_base64",error);}
                if(compressed.Length!=p.CompressedBytes||Convert.ToBase64String(compressed)!=p.Data||Convert.ToHexString(SHA256.HashData(compressed)).ToLowerInvariant()!=p.CompressedSha256)throw Bad("packed_pin");
                byte[] decoded=new byte[p.DecodedBytes];
                try
                {
                    using var source=new MemoryStream(compressed,false);using var gzip=new GZipStream(source,CompressionMode.Decompress);
                    gzip.ReadExactly(decoded);if(gzip.ReadByte()!=-1)throw Bad("packed_expansion_budget");
                }
                catch(IOException error){throw new InvalidDataException("configured_population_packed_stream",error);}
                if(Convert.ToHexString(SHA256.HashData(decoded)).ToLowerInvariant()!=p.DecodedSha256)throw Bad("packed_decoded_pin");
                return CompileCore(decoded,false);
            }
            c=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(bytes.Span,new JsonSerializerOptions(JsonSerializerDefaults.Web)
                {UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,PropertyNameCaseInsensitive=false,MaxDepth=10})??throw Bad("missing");
        }
        catch(JsonException error){throw new InvalidDataException("configured_population_json",error);}
        if(c.Version!=1||c.Profile!=NewConfiguredPopulationContract.Profile||c.DataAuthority!="NEW-retained-client-data-not-original-authority"||
            c.InputSha256!=NewConfiguredPopulationContract.RetainedInputSha256||c.SourceSchemaRevision!=NewConfiguredPopulationContract.SourceSchemaRevision||c.Entities is null||c.Entities.Length>NewConfiguredPopulationContract.MaximumEntities||
            c.Coverage is not{Length:>0 and <=4096})throw Bad("header");
        var byMap=new Dictionary<uint,NewConfiguredPopulationCoverage>();
        foreach(var row in c.Coverage)
        {
            if(row is null||row.ClientMapId is 0 or >65535||!byMap.TryAdd(row.ClientMapId,row)||row.ConfiguredNpcCount<0||row.ConfiguredMonsterCount<0||row.ConfiguredPortalCount<0||
                (long)row.ConfiguredNpcCount+row.ConfiguredMonsterCount+row.ConfiguredPortalCount>NewConfiguredPopulationContract.MaximumEntitiesPerMap||
                row.EvidenceStatus!="RetainedClientRowsNotOriginalVerified"||row.OriginalNpcCount is not null||row.OriginalMonsterCount is not null||
                row.Limitations is not{Length:>0 and <=16}||row.Limitations.Any(x=>!Text(x,1024)))throw Bad("coverage");
        }
        var ids=new HashSet<uint>();var sourceIds=new HashSet<(string,uint)>();
        var counts=new Dictionary<(uint,string),int>();
        foreach(var row in c.Entities)
        {
            if(row is null||row.EntityId==0||row.SourceId==0||row.PrototypeId==0||!ids.Add(row.EntityId)||!sourceIds.Add((row.SourceTable,row.SourceId))||
                !byMap.ContainsKey(row.ClientMapId)||!Text(row.Name,256)||row.Role is not("Npc" or "Monster" or "Portal")||
                !Finite(row.X)||!Finite(row.Y)||!Finite(row.Z)||!Finite(row.Heading)||!Text(row.Provenance,512)||!Hex(row.SourceRecordSha256,64)||
                row.SourceTable is not("creature_spawn" or "staticobject_spawn")||row.ModelSfx is null||row.ModelSfx.Length>512||row.ModelSfx.Any(char.IsControl)||
                row.PlacementPolicy!="NEW-retained-client-row-placement-v1"||row.SourceMapType==0)throw Bad("entity");
            ulong expectedId=(row.SourceTable=="creature_spawn"?100_000_000UL:200_000_000UL)+row.SourceId;
            if(expectedId!=row.EntityId||row.Provenance!=$"NEW-authoring:retained-worlddb:{c.InputSha256}:{row.SourceTable}:{row.SourceId}")throw Bad("entity_provenance");
            if(row.IsPortal)
            {
                if(row.SourceTable!="staticobject_spawn"||row.Respawn)throw Bad("portal");
                // Script-only portals remain visible, but no invented destination is admitted.
                bool unresolved=row.DestinationMapId is null&&row.ArrivalPointId is null&&row.ArrivalX is null&&row.ArrivalZ is null&&row.DestinationMapType is null;
                if(!unresolved&&(row.DestinationMapId is not uint target||!byMap.ContainsKey(target)||
                    row.ArrivalPointId is not >0||row.ArrivalX is not double x||row.ArrivalZ is not double z||!Finite(x)||!Finite(z)||row.DestinationMapType is not >0))throw Bad("portal");
            }
            else if(row.SourceTable!="creature_spawn"||row.DestinationMapId is not null||row.ArrivalPointId is not null||row.ArrivalX is not null||row.ArrivalZ is not null||row.DestinationMapType is not null)throw Bad("creature");
            var key=(row.ClientMapId,row.Role);counts[key]=checked(counts.GetValueOrDefault(key)+1);
        }
        foreach(var row in c.Coverage)
            if(counts.GetValueOrDefault((row.ClientMapId,"Npc"))!=row.ConfiguredNpcCount||counts.GetValueOrDefault((row.ClientMapId,"Monster"))!=row.ConfiguredMonsterCount||
                counts.GetValueOrDefault((row.ClientMapId,"Portal"))!=row.ConfiguredPortalCount)throw Bad("coverage_count");
        return new(Convert.ToHexString(SHA256.HashData(bytes.Span)).ToLowerInvariant(),c);
    }
    public NewConfiguredPopulationCoverage GetCoverage(uint map)=>coverage.TryGetValue(map,out var value)?value:throw Bad("unknown_map");
    public IReadOnlyList<NewConfiguredEntity> GetMap(uint map)
    {_=GetCoverage(map);return maps.GetValueOrDefault(map)??Array.Empty<NewConfiguredEntity>();}
    private static bool Text(string? value,int limit)=>value is{Length:>0}&&value.Length<=limit&&!value.Any(char.IsControl);
    private static bool Finite(double value)=>double.IsFinite(value)&&Math.Abs(value)<=1000000;
    private static bool Hex(string? value,int length)=>value?.Length==length&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
    private static void Unique(JsonElement node)
    {
        if(node.ValueKind==JsonValueKind.Object){var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in node.EnumerateObject()){if(!names.Add(p.Name))throw Bad("duplicate_field");Unique(p.Value);}}
        else if(node.ValueKind==JsonValueKind.Array)foreach(var v in node.EnumerateArray())Unique(v);
    }
    private static InvalidDataException Bad(string reason)=>new("configured_population_"+reason);
}
