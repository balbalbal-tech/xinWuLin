using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
public sealed partial class NewMultiPartSelectedClient
{
 // Consumes the real, already-admitted lobby handoff. The caller's sole Drain
 // must keep forwarding equipment replies while awaiting this method.
 public static async Task<NewMultiPartSelectedClient> JoinLobbyDispatchedAsync(NewNamedLobbyWireClient lobby,object transportLease,NewNamedLobbyHandoff handoff,NewMultiPartConnectionDispatch dispatch,string expectedSessionIdentity,CancellationToken cancellation,Func<long>? milliseconds=null)
 {
  ArgumentNullException.ThrowIfNull(lobby);ArgumentNullException.ThrowIfNull(transportLease);ArgumentNullException.ThrowIfNull(handoff);ArgumentNullException.ThrowIfNull(dispatch);
  if(!dispatch.IsBoundToLobby(transportLease))throw new InvalidOperationException("multipart_lobby_dispatch_owner");
  // Failure to acquire is non-consuming and must not retire a previously joined client.
  var request=lobby.ConsumeMultiPartJoin(transportLease,handoff,expectedSessionIdentity)??throw new InvalidOperationException("multipart_lobby_handoff_not_current");
  try
  {
   var bytes=await dispatch.JoinAsync(request,cancellation);
   var selected=new NewCharacterLobbySelectionResult(handoff.SelectionId,handoff.Request.DirectoryId,handoff.Request.DirectoryRevision,handoff.Character);
   var state=AdmitJoin(bytes,selected,expectedSessionIdentity);
   cancellation.ThrowIfCancellationRequested();
   if(!dispatch.IsCurrentSession||!lobby.ObserveMultiPartJoin(transportLease,handoff,bytes))throw new InvalidDataException("multipart_lobby_join_retired");
   return new(state,milliseconds??(()=>Environment.TickCount64),dispatch.RequestAsync,dispatch.Dispose,()=>!dispatch.IsCurrentSession);
  }
  catch{lobby.Disconnect(transportLease);dispatch.Dispose();throw;}
 }
}
