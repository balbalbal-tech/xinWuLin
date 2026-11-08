using System.Text.Json;
using System.Text.Json.Serialization;
namespace Jianxia2.Shared.ConfiguredWorld;

public enum NewCombinedOperation:byte { Prepare,Confirm,Cancel }
public enum NewCombinedAction:byte { None,Equip,Unequip,Claim }
public sealed record NewCombinedEquipmentRequest(
 [property:JsonRequired]int Version,[property:JsonRequired]string Mode,
 [property:JsonRequired]long RequestId,[property:JsonRequired]NewCombinedOperation Operation,
 [property:JsonRequired]NewCombinedAction Action,[property:JsonRequired]long StoreRevision,
 [property:JsonRequired]string AggregateSha256,[property:JsonRequired]string InstanceId,
 [property:JsonRequired]int Generation,[property:JsonRequired]Guid Ticket);

// New unregistered schema16 request contract. No opcode reuse, client identity claims
// or reward issuance. Transport must bind it to the authenticated server-side session.
public static partial class NewCombinedEquipmentProtocol
{
 public const int Version=1,MaximumRequestBytes=768;
 public const string Mode="NEW-combined-owned-claim-movement-v2";
 static readonly JsonSerializerOptions Json=new(JsonSerializerDefaults.Web){UnmappedMemberHandling=JsonUnmappedMemberHandling.Disallow,NumberHandling=JsonNumberHandling.Strict,MaxDepth=4};
 static bool Hex(string? value)=>value is{Length:64}&&value.All(c=>c is >= '0' and <= '9' or >= 'a' and <= 'f');
 public static bool Shape(NewCombinedEquipmentRequest? r)
 {
  if(r is null||r.Version!=Version||r.Mode!=Mode||r.RequestId<1||!Enum.IsDefined(r.Operation)||!Enum.IsDefined(r.Action))return false;
  if(r.Operation==NewCombinedOperation.Prepare)return r.StoreRevision>=0&&Hex(r.AggregateSha256)&&r.Ticket==Guid.Empty&&(r.Action==NewCombinedAction.Claim?r.InstanceId==""&&r.Generation==0:r.Action is NewCombinedAction.Equip or NewCombinedAction.Unequip&&Hex(r.InstanceId)&&r.Generation==NewCombinedEquipmentSource.Generation);
  return r.Action==NewCombinedAction.None&&r.StoreRevision==-1&&r.AggregateSha256==""&&r.InstanceId==""&&r.Generation==0&&(r.Operation==NewCombinedOperation.Confirm?r.Ticket!=Guid.Empty:r.Ticket==Guid.Empty);
 }
 public static byte[] Encode(NewCombinedEquipmentRequest request)
 {
  if(!Shape(request))throw new InvalidDataException("combined_wire_shape");var bytes=JsonSerializer.SerializeToUtf8Bytes(request,Json);
  if(bytes.Length>MaximumRequestBytes)throw new InvalidDataException("combined_wire_size");return bytes;
 }
 // Canonical JSON is intentional: unknown/duplicate/missing fields, alternate number
 // forms, case aliases, property reordering and trailing data cannot be ambiguous.
 public static NewCombinedEquipmentRequest Decode(ReadOnlySpan<byte> bytes)
 {
  if(bytes.Length is 0 or >MaximumRequestBytes)throw new InvalidDataException("combined_wire_size");
  var request=JsonSerializer.Deserialize<NewCombinedEquipmentRequest>(bytes,Json);
  if(!Shape(request)||!bytes.SequenceEqual(Encode(request!)))throw new InvalidDataException("combined_wire_noncanonical");return request!;
 }
}
