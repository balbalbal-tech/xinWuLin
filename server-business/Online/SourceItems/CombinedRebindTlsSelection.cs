using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.SourceItems;

// Explicit single-root read-only login composition. Caller must authenticate TLS
// with a trusted server certificate first. No cleartext fallback, account creation,
// credential persistence, root-path request or executable session is supported.
internal static class CombinedRebindTlsSelection
{
 static readonly ConditionalWeakTable<Stream,object> claimed=new();
 internal static async Task<CombinedRebindSelectedReadFrameRoute> AcceptAsync(Stream stream,CombinedRebindAuthenticatedReadGate gate,CancellationToken stop)
 {
  CombinedRebindSelectedReadFrameRoute? route=null;
  try
  {
   if(stream is not SslStream tls||!tls.IsAuthenticated||!tls.IsEncrypted||!tls.IsServer)throw new InvalidDataException("rebind_tls_required");
   lock(claimed){if(claimed.TryGetValue(stream,out _))throw new InvalidOperationException("rebind_tls_login_consumed");claimed.Add(stream,new());}
   using var deadline=CancellationTokenSource.CreateLinkedTokenSource(stop);deadline.CancelAfter(TimeSpan.FromSeconds(15));
   var packet=await FrameCodec.ReadAsync(stream,deadline.Token);
   if(packet is null||packet.Opcode!=NewCombinedRebindLoginProtocol.Request)throw new InvalidDataException("rebind_tls_login_required");
   try
   {
    var request=NewCombinedRebindLoginProtocol.Decode(packet.Payload);
    if(request.Identity!=CombinedRebindReadSessionFactory.IdentitySha256)throw new InvalidDataException("rebind_tls_identity");
    var owner=gate.Authenticate(request.Credential,stream);
    var selection=gate.Select(owner,stream,request.CharacterId,request.RootSha256);
    var d=gate.Read(selection,stream);
    route=new(stream,gate,selection);
    var reply=NewCombinedRebindReadProtocol.Encode(new NewCombinedRebindReadReply(1,NewCombinedRebindReadProtocol.Mode,d.SessionIdentity,1,d.CharacterId,d.StoreRevision,d.RootSha256,d.Name,d.Career,d.TotalExperience,false,false));
    await FrameCodec.WriteAsync(stream,NewCombinedRebindLoginProtocol.Reply,reply,deadline.Token);
    return route;
   }
   finally{CryptographicOperations.ZeroMemory(packet.Payload);}
  }
  catch
  {
   if(route is not null)route.Dispose();else{try{stream.Dispose();}finally{gate.Dispose();}}
   throw;
  }
 }
}
