using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Explicit NEW noncombat contact for original GS task264, using a retained Unity
// display row. Not original GS spawn identity, AI, shop, collision or combat authority.
public static class MobileTaskClothingNpcCatalog
{
    public const string Profile="NEW-mobile-task264-clothing-npc-v1";
    public const string Digest="059425a66fa4f1c2f04e63e255d8cc4f959138e468e50846a84b2689582a612b";
    public const string NpcKey="mens-clothing";
    public const string ModelResource="npc_10072";
    public const uint SpawnId=24831;
    private sealed record Configuration(string Schema,string Classification,string WorlddbSha256,string SourceRecordSha256,uint SourceSpawnId,uint PrototypeId,uint ModelId,string Model,string Name,uint MapId,int GsMapId,float X,float Y,float Z,int Heading,string Key);
    private static readonly Lazy<IReadOnlyList<MobileConfiguredSpawnDescriptor>> current=new(Read);
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> All=>current.Value;
    public static MobileConfiguredSpawnDescriptor? Find(uint uid)=>uid==SpawnId?All[0]:null;
    private static IReadOnlyList<MobileConfiguredSpawnDescriptor> Read()
    {
        using var stream=typeof(MobileTaskClothingNpcCatalog).Assembly.GetManifestResourceStream("Jianxia2.MobileTaskClothingNpc")??throw new InvalidDataException("task_clothing_resource");
        if(stream.Length is <1 or >4096)throw new InvalidDataException("task_clothing_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=Digest)throw new InvalidDataException("task_clothing_digest");
        var c=JsonSerializer.Deserialize<Configuration>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=2})??throw new InvalidDataException("task_clothing_missing");
        if(c.Schema!=Profile||c.Classification!="NEW-semantic-role-not-native-GS-template"||c.WorlddbSha256!="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7"||c.SourceRecordSha256!="b8fc78ce81a4e609cc0d898f1ebaaf08b5140c0c0d5cc590725fec46f54a4a86"||c.SourceSpawnId!=SpawnId||c.PrototypeId!=1441||c.ModelId!=4118||c.Model!=ModelResource||c.Name!="男装店老板"||c.MapId!=25||c.GsMapId!=100||c.X!=40.494300842285156f||c.Y!=0||c.Z!=45.32830047607422f||c.Heading!=180||c.Key!=NpcKey)throw new InvalidDataException("task_clothing_source_binding");
        var row=new MobileConfiguredSpawnCatalog.Row(Profile+"/mens-clothing",SpawnId,"NonCombatNpc",c.MapId,10025,c.GsMapId,c.PrototypeId,c.ModelId,c.Name,"",c.X,c.Y,c.Z,c.Heading,0,0,0,0,0,c.WorlddbSha256,c.WorlddbSha256);
        return Array.AsReadOnly(new[]{new MobileConfiguredSpawnDescriptor(row,Profile,Digest)});
    }
}
