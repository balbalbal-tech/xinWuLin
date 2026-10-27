using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
namespace XinWuLin.NewWorldCombat;
public sealed class VerifiedMonsterRegistry
{
    public const string FileSha256="9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073";
    public const string WorlddbSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    public IReadOnlyDictionary<uint,MonsterIdentity> Monsters{get;}
    private VerifiedMonsterRegistry(Dictionary<uint,MonsterIdentity> rows){Monsters=new ReadOnlyDictionary<uint,MonsterIdentity>(rows);}
    public static VerifiedMonsterRegistry Load(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1 or >256*1024||Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant()!=FileSha256)
            throw new InvalidDataException("combat_registry_exact_source_pin");
        using var doc=JsonDocument.Parse(bytes.ToArray());var root=doc.RootElement;
        if(root.GetProperty("version").GetInt32()!=1||root.GetProperty("policyId").GetString()!=NewCombatPolicy.Id||root.GetProperty("worlddbSha256").GetString()!=WorlddbSha256)throw new InvalidDataException("combat_registry_scope");
        var rows=JsonSerializer.Deserialize<MonsterIdentity[]>(root.GetProperty("monsters").GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("combat_registry_rows");
        if(rows.Length!=210||rows.Any(x=>x.MapId!=1||x.PrototypeId!=1087||x.Role!="Monster"||x.SourceTable!="creature_spawn"||x.EntityId!=100_000_000UL+x.SpawnId||!Finite(x.X)||!Finite(x.Y)||!Finite(x.Z)||!Hex(x.BinarySpawnRowSha256)||!Hex(x.CanonicalDecodedSpawnSha256)||x.BinarySpawnRowSha256==x.CanonicalDecodedSpawnSha256))throw new InvalidDataException("combat_registry_identity");
        return new(rows.ToDictionary(x=>x.EntityId));
    }
    internal static bool Finite(double x)=>double.IsFinite(x)&&Math.Abs(x)<=1_000_000;
    private static bool Hex(string? x)=>x is not null&&x.Length==64&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
