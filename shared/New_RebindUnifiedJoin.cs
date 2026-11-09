using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewRebindUnifiedJoin(int Version,string Mode,string Identity,string SelectionId,[property:JsonIgnore(Condition=JsonIgnoreCondition.WhenWritingNull)] string? NpcIdentity=null);
public static class NewRebindUnifiedProtocol
{
 public const ushort Join=63153,LevelJoin=63156;
 public const string LevelMode="NEW-rebind-task-movement-level-quote-dispatch-v3";
 public const string Mode="NEW-rebind-task-movement-dispatch-v1";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=3};
 public static byte[] Encode(NewRebindUnifiedJoin r){if(r is null||r.Version!=1||(r.Mode!=Mode&&r.Mode!=LevelMode)||!Hex(r.Identity,64)||!Hex(r.SelectionId,32)||r.NpcIdentity is not null&&(!Hex(r.NpcIdentity,64)||r.Mode==LevelMode))throw new InvalidDataException("unified_join");return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindUnifiedJoin Decode(ReadOnlySpan<byte>b){if(b.IsEmpty||b.Length>512)throw new InvalidDataException("unified_join_budget");var r=JsonSerializer.Deserialize<NewRebindUnifiedJoin>(b,Json)??throw new InvalidDataException("unified_join");if(!b.SequenceEqual(Encode(r)))throw new InvalidDataException("unified_join_canonical");return r;}
 static bool Hex(string? s,int n)=>s is not null&&s.Length==n&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
}
