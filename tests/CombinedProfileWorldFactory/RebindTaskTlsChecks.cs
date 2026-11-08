using System.Net;using System.Net.Sockets;using System.Net.Security;using System.Security.Authentication;
using System.Security.Cryptography;using System.Security.Cryptography.X509Certificates;
using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.ConfiguredWorld;
internal static class RebindTaskTlsChecks
{
 internal static async Task<int> Run(NewRebindCharacterWorldRootFactory factory,NewCombinedCharacterWorldRootFactory old16,string parent)
 {
  if(Directory.Exists(parent))throw new IOException("fresh_tls_directory_parent");Directory.CreateDirectory(parent);
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"TASK TLS PASS {++checks} {n}");}
  async Task Reject(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  await Reject(()=>{NewRebindTaskSessionIntentProtocol.Encode(new(1,NewRebindTaskSessionIntentProtocol.Mode,factory.Identity,NewRebindTaskSessionIntentProtocol.Capability,true));return Task.CompletedTask;},"intent_cannot_grant_equipment");
  await Reject(()=>{NewRebindTaskSessionIntentProtocol.Encode(new(1,NewRebindTaskSessionIntentProtocol.Mode,factory.Identity,"all-actions",false));return Task.CompletedTask;},"intent_cannot_expand_task_scope");
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"clear"),factory,credential))
  using(var clear=new MemoryStream())await Reject(async()=>{using var selected=await NewRebindTaskTlsSelection.AcceptAsync(clear,directory,factory,CancellationToken.None);},"task_entry_rejects_cleartext");
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"old16"),old16,credential))
  using(var clear=new MemoryStream())await Reject(async()=>{using var selected=await NewRebindTaskTlsSelection.AcceptAsync(clear,directory,factory,CancellationToken.None);},"task_entry_rejects_old16_directory");
  using var rsa=RSA.Create(2048);var cr=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
  using var certificate=cr.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddMinutes(5));byte[] pin=certificate.GetCertHash(HashAlgorithmName.SHA256);
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(40));
  foreach(string scenario in new[]{"normal","wrong-credential","wrong-intent","readonly-opcode"})
  {
   using var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,scenario),factory,credential);
   using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();using var client=new TcpClient();var accepting=listener.AcceptTcpClientAsync(stop.Token);
   await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,stop.Token);using var server=await accepting;listener.Stop();
   using var stream=new SslStream(server.GetStream(),false);using var peer=new SslStream(client.GetStream(),false,(_,cert,_,_)=>cert is not null&&CryptographicOperations.FixedTimeEquals(cert.GetCertHash(HashAlgorithmName.SHA256),pin));
   await Task.WhenAll(stream.AuthenticateAsServerAsync(new SslServerAuthenticationOptions{ServerCertificate=certificate,EnabledSslProtocols=SslProtocols.Tls12|SslProtocols.Tls13},stop.Token),peer.AuthenticateAsClientAsync(new SslClientAuthenticationOptions{TargetHost="localhost",EnabledSslProtocols=SslProtocols.Tls12|SslProtocols.Tls13},stop.Token));
   var serving=NewRebindTaskTlsSelection.AcceptAsync(stream,directory,factory,stop.Token);
   var intent=new NewRebindTaskSessionIntent(1,NewRebindTaskSessionIntentProtocol.Mode,scenario=="wrong-intent"?old16.Identity:factory.Identity,NewRebindTaskSessionIntentProtocol.Capability,false);
   await FrameCodec.WriteAsync(peer,scenario=="readonly-opcode"?NewCombinedRebindLoginProtocol.Request:NewRebindTaskSessionIntentProtocol.Request,NewRebindTaskSessionIntentProtocol.Encode(intent),stop.Token);
   if(scenario is "wrong-intent" or "readonly-opcode")
   {await Reject(async()=>{using var selected=await serving;},"no_implicit_upgrade_"+scenario);continue;}
   var ack=await FrameCodec.ReadAsync(peer,stop.Token);Check(ack?.Opcode==NewRebindTaskSessionIntentProtocol.Acknowledgement&&NewRebindTaskSessionIntentProtocol.Decode(ack!.Payload)==intent,"explicit_task_intent_ack");
   long sequence=0;string? session=null,id=null;long revision=0;
   async Task<NewCharacterLobbyResult> Round(NewCharacterLobbyOperation op,string? slot=null)
   {
    string wrong=credential[0]=='0'?'1'+credential[1..]:'0'+credential[1..];
    var request=new NewCharacterLobbyRequest(1,NewOrdinaryCharacterLobbyProtocol.Mode,++sequence,op,
     Credential:op==NewCharacterLobbyOperation.Authenticate?(scenario=="wrong-credential"?wrong:credential):null,
     SessionId:op==NewCharacterLobbyOperation.Authenticate?null:session,DirectoryId:op==NewCharacterLobbyOperation.Authenticate?null:id,
     DirectoryRevision:op is NewCharacterLobbyOperation.ConfirmCreate or NewCharacterLobbyOperation.Select?revision:null,
     OperationId:op==NewCharacterLobbyOperation.ConfirmCreate?Guid.NewGuid():null,Name:op==NewCharacterLobbyOperation.ConfirmCreate?"任务角色":null,Career:op==NewCharacterLobbyOperation.ConfirmCreate?3:null,SlotId:slot);
    await FrameCodec.WriteJsonAsync(peer,NewOrdinaryCharacterLobbyProtocol.Request,request,stop.Token);var p=await FrameCodec.ReadAsync(peer,stop.Token);
    if(p?.Opcode!=NewOrdinaryCharacterLobbyProtocol.Result)throw new Exception("task_lobby_reply");return NewOrdinaryCharacterLobbyProtocol.DecodeResult(p.Payload);
   }
   var auth=await Round(NewCharacterLobbyOperation.Authenticate);
   if(scenario=="wrong-credential"){Check(!auth.Accepted&&await serving is null,"actual_directory_rejects_wrong_credential");continue;}
   Check(auth.Accepted&&auth.Listing?.Rows.Length==0,"actual18_directory_authenticated");session=auth.SessionId;id=auth.Listing!.DirectoryId;revision=auth.Listing.Revision;
   var created=await Round(NewCharacterLobbyOperation.ConfirmCreate);Check(created.Accepted&&created.Creation?.State=="Committed","actual18_fresh_character_created_over_tls");
   var listing=await Round(NewCharacterLobbyOperation.List);Check(listing.Accepted&&listing.Listing!.Rows.Length==1,"actual18_character_listed");revision=listing.Listing!.Revision;
   var selectedReply=await Round(NewCharacterLobbyOperation.Select,listing.Listing.Rows[0].SlotId);using var selection=await serving;
   Check(selectedReply.Accepted&&selection is not null&&selection.Game.WorldSave.Aggregate.IsCombinedGuideRebindProfile,"actual18_selected_independent_factory");
   var world=selection!.Game.WorldSave;var original=world.Aggregate.ReadCommittedBytes();
   Check(world.OwnerLease is null,"selection_alone_not_store_authorization");
   Check(!world.AuthorizeDirectorySelection(selection.Authorization,peer,selectedReply.Selection!.SelectionId,""),"foreign_transport_cannot_consume");
   Check(!world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,"unexpected-token"),"no_token_fallback");
   Check(world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,"")&&world.OwnerLease is not null,"actual_same_tls_one_use_owner_bound");
   Check(!world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,""),"selection_replay_rejected");
   Check(world.Aggregate.ReadCommittedBytes().SequenceEqual(original)&&world.Aggregate.Read().MultiEquipment?.Instance is null,"authorization_no_root_reward_equipment_mutation");
  }
  return checks;
 }
}
