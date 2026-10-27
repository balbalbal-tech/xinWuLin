using System.Collections.ObjectModel;
using System.Security.Cryptography;
using System.Text.Json;
namespace XinWuLin.NewWorldCombat;
// Legacy name: validates registry schema/domain; does not authenticate original source bytes.
public sealed class VerifiedMonsterRegistry
{
    // Historical resource/version IDs retained for existing save and wire compatibility only.
    public const string FileSha256="9cce02369e903265a499a791a8ca6454b3f4058590aa92fea0a758788c1c8073";
    public const string WorlddbSha256="53a80b382ae11147130cb787240edfa9523c657e5130a0c4285ec6edb10c4bb7";
    [System.Text.Json.Serialization.JsonIgnore]
    public string ActualFileSha256 {get;}
    public IReadOnlyDictionary<uint,MonsterIdentity> Monsters{get;}
    private VerifiedMonsterRegistry(Dictionary<uint,MonsterIdentity> rows,string actualFileSha256){ActualFileSha256=actualFileSha256;Monsters=new ReadOnlyDictionary<uint,MonsterIdentity>(rows);}
    public static VerifiedMonsterRegistry Load(ReadOnlySpan<byte> bytes)
    {
        if(bytes.Length is <1 or >256*1024)
            throw new InvalidDataException("combat_registry_exact_source_pin");
        var actualFileSha256=Convert.ToHexString(SHA256.HashData(bytes)).ToLowerInvariant();
        if(bytes.StartsWith(new byte[]{0xef,0xbb,0xbf}))bytes=bytes[3..];
        using var doc=JsonDocument.Parse(bytes.ToArray(),new JsonDocumentOptions{MaxDepth=16});var root=doc.RootElement;
        Unique(root);
        if(root.GetProperty("version").GetInt32()!=1||root.GetProperty("policyId").GetString()!=NewCombatPolicy.Id||!Hex(root.GetProperty("worlddbSha256").GetString()))throw new InvalidDataException("combat_registry_scope");
        var rows=JsonSerializer.Deserialize<MonsterIdentity[]>(root.GetProperty("monsters").GetRawText(),new JsonSerializerOptions{PropertyNameCaseInsensitive=true})??throw new InvalidDataException("combat_registry_rows");
        if(rows.Length!=210||rows.Any(x=>x is null||x.MapId!=1||x.PrototypeId!=1087||x.Role!="Monster"||x.SourceTable!="creature_spawn"||x.EntityId!=100_000_000UL+x.SpawnId||!Finite(x.X)||!Finite(x.Y)||!Finite(x.Z)||!Hex(x.BinarySpawnRowSha256)||!Hex(x.CanonicalDecodedSpawnSha256)||x.BinarySpawnRowSha256==x.CanonicalDecodedSpawnSha256))throw new InvalidDataException("combat_registry_identity");
        return new(rows.ToDictionary(x=>x.EntityId),actualFileSha256);
    }
    private static void Unique(JsonElement e)
    {
        if(e.ValueKind==JsonValueKind.Object){var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);foreach(var p in e.EnumerateObject()){if(!seen.Add(p.Name))throw new InvalidDataException("combat_registry_duplicate_key");Unique(p.Value);}}
        else if(e.ValueKind==JsonValueKind.Array)foreach(var v in e.EnumerateArray())Unique(v);
    }
    internal static bool Finite(double x)=>double.IsFinite(x)&&Math.Abs(x)<=1_000_000;
    private static bool Hex(string? x)=>x is not null&&x.Length==64&&x.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
