using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewRebindLevelOperation{Prepare,Confirm,Cancel}
public enum NewRebindLevelCode{Ready,Prepared,Confirmed,Cancelled,Rejected,OutcomeUnknown}
public sealed record NewRebindLevelRequest(int Version,string Mode,string Identity,string Nonce,long RequestId,NewRebindLevelOperation Operation,long StoreRevision,string RootSha256,string Intent);
public sealed record NewRebindLevelReply(int Version,string Mode,string Identity,string Nonce,long RequestId,NewRebindLevelCode Code,long StoreRevision,string RootSha256,string Intent,int Level,string Receipt,long ExperienceCost=0,long AvailableExperience=0);
public static class NewRebindLevelProtocol
{
 public const ushort Request=63154,Reply=63155;
 public const string Mode="NEW-rebind-manual-level-source-cas-quote-v2";
 static readonly JsonSerializerOptions Json=new(){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,MaxDepth=3};
 public static byte[] Encode(NewRebindLevelRequest r){if(r is null||r.Version!=2||r.Mode!=Mode||!Hex(r.Identity)||!Hex(r.Nonce)||r.RequestId<1||!Enum.IsDefined(r.Operation)||r.StoreRevision<1||!Hex(r.RootSha256)||(r.Operation==NewRebindLevelOperation.Confirm?!Hex(r.Intent):r.Intent!=""))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static byte[] Encode(NewRebindLevelReply r){if(r is null||r.Version!=2||r.Mode!=Mode||!Hex(r.Identity)||!Hex(r.Nonce)||r.RequestId<0||!Enum.IsDefined(r.Code)||(r.Code==NewRebindLevelCode.Ready)!=(r.RequestId==0))throw Bad();if(r.Code==NewRebindLevelCode.Prepared?r.ExperienceCost<1||r.AvailableExperience<r.ExperienceCost:r.ExperienceCost!=0||r.AvailableExperience!=0)throw Bad();if(r.Code==NewRebindLevelCode.OutcomeUnknown){if(r.StoreRevision!=-1||r.RootSha256!=""||r.Level!=0||r.Intent!=""||r.Receipt!="")throw Bad();}else if(r.StoreRevision<1||!Hex(r.RootSha256)||r.Level is <1 or >120||(r.Code==NewRebindLevelCode.Prepared?!Hex(r.Intent):r.Intent!="")||(r.Code==NewRebindLevelCode.Confirmed?!Hex(r.Receipt):r.Receipt!=""))throw Bad();return JsonSerializer.SerializeToUtf8Bytes(r,Json);}
 public static NewRebindLevelRequest DecodeRequest(ReadOnlySpan<byte> b){var r=Decode<NewRebindLevelRequest>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 public static NewRebindLevelReply DecodeReply(ReadOnlySpan<byte> b){var r=Decode<NewRebindLevelReply>(b);if(!b.SequenceEqual(Encode(r)))throw Bad();return r;}
 static T Decode<T>(ReadOnlySpan<byte>b){if(b.IsEmpty||b.Length>2048)throw Bad();return JsonSerializer.Deserialize<T>(b,Json)??throw Bad();}
 static bool Hex(string? s)=>s is not null&&s.Length==64&&s.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static InvalidDataException Bad()=>new("rebind_level_wire");
}
