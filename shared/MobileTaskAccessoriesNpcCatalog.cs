using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared;

// Explicit NEW noncombat contact for original GS task266, using a retained Unity
// display row. Not original GS spawn identity, AI, shop, collision or combat authority.
public static class MobileTaskAccessoriesNpcCatalog
{
    public const string Profile="NEW-mobile-task266-accessories-npc-v1";
    public const string Digest="4c0519e5882a29206b37e3f7566cefa298016ece4228b9b88b4b2bfdd28b30be";
    public const string NpcKey="accessories";
    public const string ModelResource="npc_10074";
    public const uint SpawnId=24855;
    private sealed record Configuration(string Schema,string Classification,string WorlddbSha256,string SourceRecordSha256,uint SourceSpawnId,uint PrototypeId,uint ModelId,string Model,string Name,uint MapId,int GsMapId,float X,float Y,float Z,int Heading,string Key);
    private static readonly Lazy<IReadOnlyList<MobileConfiguredSpawnDescriptor>> current=new(Read);
    public static IReadOnlyList<MobileConfiguredSpawnDescriptor> All=>current.Value;
    public static MobileConfiguredSpawnDescriptor? Find(uint uid)=>uid==SpawnId?All[0]:null;
    private static IReadOnlyList<MobileConfiguredSpawnDescriptor> Read()
    {
        using var stream=typeof(MobileTaskAccessoriesNpcCatalog).Assembly.GetManifestResourceStream("Jianxia2.MobileTaskAccessoriesNpc")??throw new InvalidDataException("task_accessories_resource");
        if(stream.Length is <1 or >4096)throw new InvalidDataException("task_accessories_budget");
        byte[] bytes=new byte[checked((int)stream.Length)];stream.ReadExactly(bytes);
        if(Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=Digest)throw new InvalidDataException("task_accessories_digest");
        var c=JsonSerializer.Deserialize<Configuration>(bytes,new JsonSerializerOptions(JsonSerializerDefaults.Web){PropertyNameCaseInsensitive=false,UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=2})??throw new InvalidDataException("task_accessories_missing");
        if(c.Schema!=Profile||c.Classification!="NEW-semantic-role-not-native-GS-template"||c.WorlddbSha256!="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7"||c.SourceRecordSha256!="404f3d1a6cfbb76880be956d38b977f67a92b1d7065dadadd024ceb7bde6e608"||c.SourceSpawnId!=SpawnId||c.PrototypeId!=1443||c.ModelId!=4120||c.Model!=ModelResource||c.Name!="饰品店老板"||c.MapId!=25||c.GsMapId!=100||c.X!=98.22570037841797f||c.Y!=0||c.Z!=60.675498962402344f||c.Heading!=180||c.Key!=NpcKey)throw new InvalidDataException("task_accessories_source_binding");
        var row=new MobileConfiguredSpawnCatalog.Row(Profile+"/accessories",SpawnId,"NonCombatNpc",c.MapId,10025,c.GsMapId,c.PrototypeId,c.ModelId,c.Name,"",c.X,c.Y,c.Z,c.Heading,0,0,0,0,0,c.WorlddbSha256,c.WorlddbSha256);
        return Array.AsReadOnly(new[]{new MobileConfiguredSpawnDescriptor(row,Profile,Digest)});
    }
}

