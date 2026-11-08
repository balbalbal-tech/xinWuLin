using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

public enum NewMultiPartOperation:byte { Prepare,Confirm,Cancel }
public enum NewMultiPartAction:byte { None,Equip,Unequip }
public sealed record NewMultiPartEquipmentRequest(
 [property:JsonRequired]int Version,[property:JsonRequired]string Mode,
 [property:JsonRequired]long RequestId,[property:JsonRequired]NewMultiPartOperation Operation,
 [property:JsonRequired]NewMultiPartAction Action,[property:JsonRequired]long StoreRevision,
 [property:JsonRequired]string AggregateSha256,[property:JsonRequired]string InstanceId,
 [property:JsonRequired]int Generation,[property:JsonRequired]Guid Ticket);

// New unregistered schema15 request contract. No opcode reuse, client identity claims
// or reward issuance. Transport must bind it to the authenticated server-side session.
public static partial class NewMultiPartEquipmentProtocol
{
 public const int Version=1,MaximumRequestBytes=768;
 public const string Mode="NEW-multipart-owned-movement-v1";
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=4};
 static bool Hex(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool Shape(NewMultiPartEquipmentRequest? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||r.RequestId<1||!Enum.IsDefined(r.Operation)||!Enum.IsDefined(r.Action))return false;
  if(r.Operation==NewMultiPartOperation.Prepare)return r.Action is NewMultiPartAction.Equip or NewMultiPartAction.Unequip&&r.StoreRevision>=0&&Hex(r.AggregateSha256)&&Hex(r.InstanceId)&&r.Generation>0&&r.Ticket==Guid.Empty;
  return r.Action==NewMultiPartAction.None&&r.StoreRevision==-1&&r.AggregateSha256==""&&r.InstanceId==""&&r.Generation==0&&(r.Operation==NewMultiPartOperation.Confirm?r.Ticket!=Guid.Empty:r.Ticket==Guid.Empty);
 }
 public static byte[] Encode(NewMultiPartEquipmentRequest request)
 {
  if(!Shape(request))throw new InvalidDataException("multipart_wire_shape");var bytes=JsonSerializer.SerializeToUtf8Bytes(request,Json);
  if(bytes.Length>MaximumRequestBytes)throw new InvalidDataException("multipart_wire_size");return bytes;
 }
 // Canonical JSON is intentional: unknown/duplicate/missing fields, alternate number
 // forms, case aliases, property reordering and trailing data cannot be ambiguous.
 public static NewMultiPartEquipmentRequest Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is 0 or >MaximumRequestBytes)throw new InvalidDataException("multipart_wire_size");
  var request=JsonSerializer.Deserialize<NewMultiPartEquipmentRequest>(bytes,Json);
  if(!Shape(request)||!bytes.SequenceEqual(Encode(request!)))throw new InvalidDataException("multipart_wire_noncanonical");return request!;
 }
}
