using System.Net;using System.Net.Sockets;using System.Net.Security;using System.Security.Authentication;
using System.Security.Cryptography;using System.Security.Cryptography.X509Certificates;using System.Text;
using Jianxia2.Shared;using Jianxia2.BusinessHost.SourceItems;using XinWuLin.All31ManualLevel.Persistence;
internal static class RebindTlsChecks
{
 internal static async Task<int> Run(CombinedRebindReadSessionFactory factory,string root,OrdinaryGenericFreshCreationPolicy creation)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"TLS PASS {++checks} {n}");}
  async Task Reject(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException or AuthenticationException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  CombinedRebindReadDescriptor d;using(var first=factory.Open(root,creation))d=first.Read();
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
  string digest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(credential))).ToLowerInvariant();
  using(var gate=new CombinedRebindAuthenticatedReadGate(factory.Open(root,creation),digest))
  using(var clear=new MemoryStream())await Reject(async()=>{using var unused=await CombinedRebindTlsSelection.AcceptAsync(clear,gate,CancellationToken.None);},"cleartext_stream_rejected_before_read");
  using var rsa=RSA.Create(2048);
  var req=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
  using var certificate=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddMinutes(5));
  byte[] pinned=certificate.GetCertHash(HashAlgorithmName.SHA256);
  using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(40));
  foreach(string scenario in new[]{"normal","wrong-credential","wrong-root","wrong-profile","wrong-opcode"})
  {
   using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();using var client=new TcpClient();
   var accepting=listener.AcceptTcpClientAsync(timeout.Token);await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);
   using var server=await accepting;listener.Stop();
   using var tls=new SslStream(server.GetStream(),false);
   // Exact ephemeral certificate pin, never blanket acceptance of arbitrary certs.
   using var peer=new SslStream(client.GetStream(),false,(_,cert,_,_)=>cert is not null&&CryptographicOperations.FixedTimeEquals(cert.GetCertHash(HashAlgorithmName.SHA256),pinned));
   await Task.WhenAll(tls.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=certificate,EnabledSslProtocols=SslProtocols.Tls12|SslProtocols.Tls13},timeout.Token),peer.AuthenticateAsClientAsync(new SslClientAuthenticationOptions{TargetHost="localhost",EnabledSslProtocols=SslProtocols.Tls12|SslProtocols.Tls13},timeout.Token));
   Check(tls.IsAuthenticated&&tls.IsEncrypted&&tls.IsServer&&peer.IsAuthenticated&&peer.IsEncrypted,"real_loopback_authenticated_tls_"+scenario);
   var session=factory.Open(root,creation);using var gate=new CombinedRebindAuthenticatedReadGate(session,digest);
   var handshake=CombinedRebindTlsSelection.AcceptAsync(tls,gate,timeout.Token);
   string wrong=credential[0]=='0'?'1'+credential[1..]:'0'+credential[1..];
   var request=new NewCombinedRebindLoginRequest(1,NewCombinedRebindLoginProtocol.Mode,scenario=="wrong-profile"?new string('a',64):d.SessionIdentity,scenario=="wrong-credential"?wrong:credential,scenario=="wrong-root"?new string('f',32):d.CharacterId,d.RootSha256);
   byte[] payload=NewCombinedRebindLoginProtocol.Encode(request);
   try{await FrameCodec.WriteAsync(peer,scenario=="wrong-opcode"?(ushort)63134:NewCombinedRebindLoginProtocol.Request,payload,timeout.Token);}finally{CryptographicOperations.ZeroMemory(payload);}
   if(scenario=="normal")
   {
    using var route=await handshake;var ack=await FrameCodec.ReadAsync(peer,timeout.Token);
    Check(ack?.Opcode==NewCombinedRebindLoginProtocol.Reply,"tls_login_selection_ack");
    var selected=NewCombinedRebindReadProtocol.DecodeReply(ack!.Payload);
    Check(selected.CharacterId==d.CharacterId&&selected.RootSha256==d.RootSha256&&!selected.EquipmentEnabled&&!selected.TaskExecutionEnabled,"tls_selected_actual_root_no_action_grant");
    var running=route.ProcessNextAsync(timeout.Token);
    var read=new NewCombinedRebindReadRequest(1,NewCombinedRebindReadProtocol.Mode,d.SessionIdentity,1,d.CharacterId,d.StoreRevision,d.RootSha256);
    await FrameCodec.WriteAsync(peer,NewCombinedRebindReadProtocol.Request,NewCombinedRebindReadProtocol.Encode(read),timeout.Token);
    Check(await running,"same_tls_stream_read_route_handoff");var reply=await FrameCodec.ReadAsync(peer,timeout.Token);
    Check(reply?.Opcode==NewCombinedRebindReadProtocol.Reply&&NewCombinedRebindReadProtocol.DecodeReply(reply!.Payload).Name==d.Name,"real_tls_descriptor_reply");
    await Reject(async()=>{using var duplicate=await CombinedRebindTlsSelection.AcceptAsync(tls,gate,timeout.Token);},"tls_login_cannot_reclaim_stream");
   }
   else await Reject(async()=>{using var unexpected=await handshake;},"tls_rejects_"+scenario);
   await Reject(()=>{session.Read();return Task.CompletedTask;},"tls_failure_or_close_releases_root");
   using var cold=factory.Open(root,creation);Check(cold.Read()==d,"tls_root_unchanged_"+scenario);
  }
  return checks;
 }
}
