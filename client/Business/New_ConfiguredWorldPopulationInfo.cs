using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;

// Read-only world-map information, never entity admission or a gameplay command source.
public sealed record NewConfiguredWorldPopulationInfo(string IdentitySha256,NewConfiguredPopulationConfiguration Configuration)
{
    private sealed record Packed(string Format,int Version,string Encoding,int CompressedBytes,int DecodedBytes,string CompressedSha256,string DecodedSha256,string Data);
    public static NewConfiguredWorldPopulationInfo Load(string absolutePath)
    {
        if(!Path.IsPathFullyQualified(absolutePath))throw new InvalidDataException("configured_world_population_absolute");
        using var input=File.OpenRead(absolutePath);if(input.Length is <1 or >8*1024*1024)throw new InvalidDataException("configured_world_population_info_budget");
        var bytes=new byte[(int)input.Length];input.ReadExactly(bytes);
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,MaxDepth=16};
        var packed=JsonSerializer.Deserialize<Packed>(bytes,json)??throw new InvalidDataException("configured_world_population_info_empty");
        if(packed.Format!="NEW-configured-population-packed-v1"||packed.Version!=1||packed.Encoding!="gzip-base64"||packed.CompressedBytes is <1 or >6*1024*1024||packed.DecodedBytes is <1 or >64*1024*1024||packed.Data is null||packed.Data.Length!=checked((packed.CompressedBytes+2)/3*4))throw new InvalidDataException("configured_world_population_info_header");
        byte[] compressed=Convert.FromBase64String(packed.Data);
        static string Sha(byte[] data)=>Convert.ToHexString(SHA256.HashData(data)).ToLowerInvariant();
        if(compressed.Length!=packed.CompressedBytes||Sha(compressed)!=packed.CompressedSha256)throw new InvalidDataException("configured_world_population_info_pin");
        bytes=new byte[packed.DecodedBytes];using(var memory=new MemoryStream(compressed,false))using(var gzip=new GZipStream(memory,CompressionMode.Decompress)){gzip.ReadExactly(bytes);if(gzip.ReadByte()!=-1)throw new InvalidDataException("configured_world_population_info_expansion");}
        string identity=Sha(bytes);if(identity!=packed.DecodedSha256)throw new InvalidDataException("configured_world_population_info_decoded_pin");
        var data=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(bytes,json)??throw new InvalidDataException("configured_world_population_info_null");
        if(data.Version!=1||data.Profile!=NewConfiguredPopulationContract.Profile||data.InputSha256!=NewConfiguredPopulationContract.RetainedInputSha256||data.SourceSchemaRevision!=NewConfiguredPopulationContract.SourceSchemaRevision||data.DataAuthority!="NEW-retained-client-data-not-original-authority"||data.Entities is null||data.Entities.Length>NewConfiguredPopulationContract.MaximumEntities||data.Coverage is null)throw new InvalidDataException("configured_world_population_info_identity");
        return new(identity,data);
    }
}
