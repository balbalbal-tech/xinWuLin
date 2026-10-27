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
    public static NewConfiguredWorldPopulationInfo Load(string absolutePath,bool semanticIdentity=false)
    {
        if(!Path.IsPathFullyQualified(absolutePath))throw new InvalidDataException("configured_world_population_absolute");
        using var input=File.OpenRead(absolutePath);if(input.Length is <1 or >8*1024*1024)throw new InvalidDataException("configured_world_population_info_budget");
        var bytes=new byte[(int)input.Length];input.ReadExactly(bytes);if(input.ReadByte()!=-1)throw new InvalidDataException("configured_world_population_info_changed");bytes=NewConfiguredJsonInput.Snapshot(bytes);NewConfiguredJsonInput.ValidateObject(bytes,16);
        var json=new JsonSerializerOptions(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,PropertyNameCaseInsensitive=false,MaxDepth=16};
        var packed=JsonSerializer.Deserialize<Packed>(bytes,json)??throw new InvalidDataException("configured_world_population_info_empty");
        if(packed.Format!="NEW-configured-population-packed-v1"||packed.Version!=1||packed.Encoding!="gzip-base64"||packed.Data is null||packed.Data.Length>checked((4*1024*1024+2)/3*4))throw new InvalidDataException("configured_world_population_info_header");
        byte[] compressed=Convert.FromBase64String(packed.Data);
        if(compressed.Length is <1 or >4*1024*1024||Convert.ToBase64String(compressed)!=packed.Data)throw new InvalidDataException("configured_world_population_info_encoding_or_budget");
        bytes=NewConfiguredJsonInput.DecodeGzip(compressed,64*1024*1024);
        string rawIdentity=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();bytes=NewConfiguredJsonInput.Snapshot(bytes);NewConfiguredJsonInput.ValidateObject(bytes,16);
        string identity=semanticIdentity?NewConfiguredJsonInput.SemanticIdentity(bytes,10):rawIdentity;
        var data=JsonSerializer.Deserialize<NewConfiguredPopulationConfiguration>(bytes,json)??throw new InvalidDataException("configured_world_population_info_null");
        if(data.Version!=1||data.Profile!=NewConfiguredPopulationContract.Profile||data.InputSha256 is not {Length:64}||!data.InputSha256.All(char.IsAsciiHexDigit)||data.SourceSchemaRevision!=NewConfiguredPopulationContract.SourceSchemaRevision||data.DataAuthority!="NEW-retained-client-data-not-original-authority"||data.Entities is null||data.Entities.Length>NewConfiguredPopulationContract.MaximumEntities||data.Coverage is null)throw new InvalidDataException("configured_world_population_info_identity");
        return new(identity,data);
    }
}
