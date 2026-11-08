using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed partial class NewNamedLobbyWireClient
{
 // Explicit alternative to the normal world Join, not an automatic capability fallback.
 // Caller retains the existing transport's sole reader and must disconnect on ambiguous IO.
 public NewCombinedSelectionJoin? ConsumeCombinedJoin(object transportLease,NewNamedLobbyHandoff value,string expectedSessionIdentity)
 {
  if(!ReferenceEquals(lease,transportLease)||!ReferenceEquals(handoff,value)||!ReferenceEquals(value.Lease,transportLease)||value.Consumed)return null;
  var request=new NewCombinedSelectionJoin(1,NewCombinedEquipmentProtocol.Mode,expectedSessionIdentity,value.SelectionId);
  _=NewCombinedEquipmentProtocol.EncodeJoin(request); // Validate before consuming the one-shot handoff.
  value.CombinedJoin=true;value.MultiPartIdentity=expectedSessionIdentity;value.Consumed=true;return request;
 }
 // The exact strict reply payload, on the same reader/lease that sent the Join.
 // This admits only the independent equipment session, not ordinary gameplay capabilities.
 public bool ObserveCombinedJoin(object transportLease,NewNamedLobbyHandoff value,ReadOnlyMemory<byte> payload)
 {
  if(!ReferenceEquals(lease,transportLease)||!ReferenceEquals(handoff,value)||!value.Consumed||value.MultiPartIdentity is null||!value.CombinedJoin||entered)return false;
  try
  {
   var reply=NewCombinedEquipmentProtocol.DecodeJoinReply(payload.Span);
   if(reply.SessionIdentity!=value.MultiPartIdentity)throw new InvalidDataException("lobby_combined_join_identity");
   if(reply.Code!=NewCombinedJoinCode.Accepted){Disconnect(transportLease);return false;}
   if(reply.State?.CharacterId!=value.Character.CharacterId)throw new InvalidDataException("lobby_combined_join_character");
   if(!State.AdmitSelectedGameplay(value.Request))return false;
   selectionRecovery=null;enteredCombined=true;entered=true;authenticated=false;flights.Clear();retiredReadonly.Clear();retiredReadonlyTimeouts.Clear();handoff=null;return true;
  }
  catch{Disconnect(transportLease);throw;}
 }
}
