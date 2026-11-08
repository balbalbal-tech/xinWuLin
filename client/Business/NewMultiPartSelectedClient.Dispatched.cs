using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed partial class NewMultiPartSelectedClient
{
 // The caller pumps the existing GameConnection Drain while this awaits. No
 // second reader is started. Disposal retires the adapter, not the connection.
 public static async Task<NewMultiPartSelectedClient> JoinDispatchedAsync(NewMultiPartConnectionDispatch dispatch,NewCharacterLobbySelectionResult selection,string sessionIdentity,CancellationToken cancellation,Func<long>? milliseconds=null)
 {
  ArgumentNullException.ThrowIfNull(dispatch);ArgumentNullException.ThrowIfNull(selection);
  try
  {
   var bytes=await dispatch.JoinAsync(new(1,NewMultiPartEquipmentProtocol.Mode,sessionIdentity,selection.SelectionId),cancellation);
   var state=AdmitJoin(bytes,selection,sessionIdentity);
   if(!dispatch.IsCurrentSession)throw new IOException("multipart_client_dispatch_retired");
   return new(state,milliseconds??(()=>Environment.TickCount64),dispatch.RequestAsync,dispatch.Dispose,()=>!dispatch.IsCurrentSession);
  }
  catch{dispatch.Dispose();throw;}
 }
}
