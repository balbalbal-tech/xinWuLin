using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;
public enum NewMultiPartReplyCode:byte { Prepared,Committed,Cancelled,Rejected,OutcomeUnknown }
public sealed record NewMultiPartEquipmentView(
 [property:JsonRequired]long StoreRevision,[property:JsonRequired]string AggregateSha256,
 [property:JsonRequired]string InstanceId,[property:JsonRequired]int Generation,
 [property:JsonRequired]string Location,[property:JsonRequired]string ReceiptSha256);
public sealed record NewMultiPartEquipmentReply(
 [property:JsonRequired]int Version,[property:JsonRequired]string Mode,[property:JsonRequired]long RequestId,
 [property:JsonRequired]NewMultiPartReplyCode Code,[property:JsonRequired]Guid Ticket,
 [property:JsonRequired]int LifetimeMilliseconds,[property:JsonRequired]NewMultiPartEquipmentView? State);
public static partial class NewMultiPartEquipmentProtocol
{
 public const int MaximumReplyBytes=1024,CapabilityLifetimeMilliseconds=10000;
 public static bool ReplyShape(NewMultiPartEquipmentReply? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||r.RequestId<1||!Enum.IsDefined(r.Code))return false;
  bool prepared=r.Code==NewMultiPartReplyCode.Prepared;
  if(prepared?r.Ticket==Guid.Empty||r.LifetimeMilliseconds!=CapabilityLifetimeMilliseconds:r.Ticket!=Guid.Empty||r.LifetimeMilliseconds!=0)return false;
  if(r.Code is not(NewMultiPartReplyCode.Prepared or NewMultiPartReplyCode.Committed))return r.State is null;
  var s=r.State;return s is not null&&s.StoreRevision>0&&Hex(s.AggregateSha256)&&Hex(s.InstanceId)&&s.Generation>0&&s.Location is "bag:0" or "worn:2"&&Hex(s.ReceiptSha256);
 }
 public static byte[] EncodeReply(NewMultiPartEquipmentReply reply)
 {
  if(!ReplyShape(reply))throw new InvalidDataException("multipart_reply_shape");var bytes=JsonSerializer.SerializeToUtf8Bytes(reply,Json);
  if(bytes.Length>MaximumReplyBytes)throw new InvalidDataException("multipart_reply_size");return bytes;
 }
 public static NewMultiPartEquipmentReply DecodeReply(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is 0 or >MaximumReplyBytes)throw new InvalidDataException("multipart_reply_size");var reply=JsonSerializer.Deserialize<NewMultiPartEquipmentReply>(bytes,Json);
  if(!ReplyShape(reply)||!bytes.SequenceEqual(EncodeReply(reply!)))throw new InvalidDataException("multipart_reply_noncanonical");return reply!;
 }
}
