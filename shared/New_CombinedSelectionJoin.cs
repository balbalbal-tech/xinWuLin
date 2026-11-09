using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public sealed record NewCombinedSelectionJoin([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]string SessionIdentity,[property:JsonRequired]string SelectionId);
public enum NewCombinedJoinCode:byte { Accepted,Rejected,OutcomeUnknown }
public sealed record NewCombinedJoinState([property:JsonRequired]string CharacterId,[property:JsonRequired]long Connection,[property:JsonRequired]uint Map,[property:JsonRequired]long Epoch,[property:JsonRequired]long WorldRevision,[property:JsonRequired]long StoreRevision,[property:JsonRequired]string AggregateSha256,[property:JsonRequired]NewCombinedEquipmentView? Equipment);
public sealed record NewCombinedSelectionJoinReply([property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]NewCombinedJoinCode Code,[property:JsonRequired]string SessionIdentity,[property:JsonRequired]NewCombinedJoinState? State);
public static partial class NewCombinedEquipmentProtocol
{
 public const int MaximumJoinBytes=384,MaximumJoinReplyBytes=1536;
 static bool JoinShape(NewCombinedSelectionJoin? r)=>r is not null&&r.Version==Version&&r.Mode==Mode&&Hex(r.SessionIdentity)&&r.SelectionId is{Length:32}&&r.SelectionId.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 static bool JoinReplyShape(NewCombinedSelectionJoinReply? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||!Enum.IsDefined(r.Code)||!Hex(r.SessionIdentity))return false;
  if(r.Code!=NewCombinedJoinCode.Accepted)return r.State is null;
  var s=r.State;if(s is null||s.CharacterId is not{Length:>0 and <=128}||s.CharacterId.Any(char.IsControl)||string.IsNullOrWhiteSpace(s.CharacterId)||s.Connection<1||s.Map<1||s.Epoch<1||s.WorldRevision<1||s.StoreRevision<1||!Hex(s.AggregateSha256))return false;
  return s.Equipment is null||s.Equipment.StoreRevision==s.StoreRevision&&s.Equipment.AggregateSha256==s.AggregateSha256&&ReplyShape(new(Version,Mode,1,NewCombinedReplyCode.Committed,Guid.Empty,0,s.Equipment));
 }
 public static byte[] EncodeJoin(NewCombinedSelectionJoin request)
 {if(!JoinShape(request))throw new InvalidDataException("combined_join_shape");var b=JsonSerializer.SerializeToUtf8Bytes(request,Json);if(b.Length>MaximumJoinBytes)throw new InvalidDataException("combined_join_size");return b;}
 public static NewCombinedSelectionJoin DecodeJoin(ReadOnlySpan<byte> bytes)
 {if(bytes.Length is 0 or >MaximumJoinBytes)throw new InvalidDataException("combined_join_size");var r=JsonSerializer.Deserialize<NewCombinedSelectionJoin>(bytes,Json);if(!JoinShape(r)||!bytes.SequenceEqual(EncodeJoin(r!)))throw new InvalidDataException("combined_join_noncanonical");return r!;}
 public static byte[] EncodeJoinReply(NewCombinedSelectionJoinReply reply)
 {if(!JoinReplyShape(reply))throw new InvalidDataException("combined_join_reply_shape");var b=JsonSerializer.SerializeToUtf8Bytes(reply,Json);if(b.Length>MaximumJoinReplyBytes)throw new InvalidDataException("combined_join_reply_size");return b;}
 public static NewCombinedSelectionJoinReply DecodeJoinReply(ReadOnlySpan<byte> bytes)
 {if(bytes.Length is 0 or >MaximumJoinReplyBytes)throw new InvalidDataException("combined_join_reply_size");var r=JsonSerializer.Deserialize<NewCombinedSelectionJoinReply>(bytes,Json);if(!JoinReplyShape(r)||!bytes.SequenceEqual(EncodeJoinReply(r!)))throw new InvalidDataException("combined_join_reply_noncanonical");return r!;}
}
