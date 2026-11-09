using System.Net;using System.Net.Sockets;using System.Net.Security;using System.Security.Authentication;
using System.Security.Cryptography;using System.Security.Cryptography.X509Certificates;
using Jianxia2.Shared;using Jianxia2.Shared.ConfiguredWorld;using Jianxia2.BusinessHost.ConfiguredWorld;
internal static class RebindTaskTlsChecks
{
 internal static async Task<int> Run(NewRebindCharacterWorldRootFactory factory,NewCombinedCharacterWorldRootFactory old16,string parent,NewConfiguredWorldCatalog catalog,NewConfiguredPopulationCatalog population,NewGuide1267SourceBinding binding,bool earnedLevelOnly=false)
 {
  if(Directory.Exists(parent))throw new IOException("fresh_tls_directory_parent");Directory.CreateDirectory(parent);
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"TASK TLS PASS {++checks} {n}");}
  async Task Reject(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  await Reject(()=>{NewRebindTaskSessionIntentProtocol.Encode(new(1,NewRebindTaskSessionIntentProtocol.Mode,factory.Identity,NewRebindTaskSessionIntentProtocol.Capability,true));return Task.CompletedTask;},"intent_cannot_grant_equipment");
  await Reject(()=>{NewRebindTaskSessionIntentProtocol.Encode(new(1,NewRebindTaskSessionIntentProtocol.Mode,factory.Identity,"all-actions",false));return Task.CompletedTask;},"intent_cannot_expand_task_scope");
  await Reject(()=>{var canonical=System.Text.Encoding.UTF8.GetString(NewRebindTaskMapJoinProtocol.Encode(new NewRebindTaskMapJoin(1,NewRebindTaskMapJoinProtocol.Mode,new string('a',64),new string('b',32))));NewRebindTaskMapJoinProtocol.DecodeRequest(System.Text.Encoding.UTF8.GetBytes(canonical[..^1]+",\"Position\":{\"X\":1}}"));return Task.CompletedTask;},"join_cannot_supply_client_pose");
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"clear"),factory,credential))
  using(var clear=new MemoryStream())await Reject(async()=>{using var selected=await NewRebindTaskTlsSelection.AcceptAsync(clear,directory,factory,CancellationToken.None);},"task_entry_rejects_cleartext");
  using(var directory=NewOrdinaryCharacterDirectory.CreateFresh(Path.Combine(parent,"old16"),old16,credential))
  using(var clear=new MemoryStream())await Reject(async()=>{using var selected=await NewRebindTaskTlsSelection.AcceptAsync(clear,directory,factory,CancellationToken.None);},"task_entry_rejects_old16_directory");
  using var rsa=RSA.Create(2048);var cr=new CertificateRequest("CN=localhost",rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
  using var certificate=cr.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1),DateTimeOffset.UtcNow.AddMinutes(5));byte[] pin=certificate.GetCertHash(HashAlgorithmName.SHA256);
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(40));
  foreach(string scenario in earnedLevelOnly?new[]{"level-earned"}:new[]{"unified-level","unified-level-bad-nonce","unified","movement-wire","movement-wire-replay","movement-service","normal","wrong-credential","wrong-intent","readonly-opcode","join","join-wrong-id","join-wrong-identity","join-channel","join-channel-bad-identity","join-channel-bad-nonce","join-channel-client","join-channel-old-v1"})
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
   if(scenario=="level-earned")
   {var result=await RebindLevelEarnedChecks.Run(stream,peer,selection,catalog,population,binding);checks+=result.Checks;using var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3));Check(cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(result.Bytes),"earned_level_exact_cold_root");cold.WorldSave.Aggregate.VerifyHistoryBytes();Check(cold.WorldSave.Aggregate.Read().DerivedLevel==3&&cold.WorldSave.Aggregate.Read().SpentExperience==30,"earned_level_cold_source_cost_history");continue;}
   if(scenario is "unified" or "unified-level" or "unified-level-bad-nonce")
   {var result=await RebindUnifiedChecks.Run(stream,peer,selection,catalog,population,binding,scenario!="unified",scenario=="unified-level-bad-nonce");checks+=result.Checks;using var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3));Check(cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(result.Bytes),"unified_retirement_preserves_exact_cold_root");continue;}
   if(scenario.StartsWith("movement-wire",StringComparison.Ordinal))
   {var result=await RebindMovementWireChecks.Run(stream,peer,selection,catalog,population,scenario.EndsWith("replay",StringComparison.Ordinal));checks+=result.Checks;using var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3));Check(cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(result.Bytes),"movement_wire_exit_or_replay_preserves_exact_cold_root");continue;}
   if(scenario=="movement-service")
   {checks+=await RebindMovementChecks.Run(stream,peer,selection,catalog,population);var movedBytes=world.Aggregate.ReadCommittedBytes();selection.Dispose();using var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3));Check(cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(movedBytes),"actual_mobile_world_cold_open_exact_bytes");continue;}
   if(scenario.StartsWith("join",StringComparison.Ordinal))
   {
    var before=world.Aggregate.Read();var stored=world.Position;
    var joining=Jianxia2.BusinessHost.SourceItems.RebindTaskSelectedMapJoin.AcceptAsync(stream,selection,catalog,population,stop.Token);
    var join=new NewRebindTaskMapJoin(1,NewRebindTaskMapJoinProtocol.Mode,scenario=="join-wrong-identity"?new string('a',64):Jianxia2.BusinessHost.SourceItems.RebindTaskSelectedMapJoin.IdentitySha256,scenario=="join-wrong-id"?new string('f',32):selectedReply.Selection!.SelectionId);
    await FrameCodec.WriteAsync(peer,NewRebindTaskMapJoinProtocol.Request,NewRebindTaskMapJoinProtocol.Encode(join),stop.Token);
    var joined=await joining;var frame=await FrameCodec.ReadAsync(peer,stop.Token);
    Check(frame?.Opcode==NewRebindTaskMapJoinProtocol.Reply,"actual_task_join_reply");var reply=NewRebindTaskMapJoinProtocol.DecodeReply(frame!.Payload);
    if(scenario is "join-wrong-id" or "join-wrong-identity"){
     Check(joined is null&&reply.Code==NewRebindTaskMapJoinCode.Rejected&&reply.State is null,"invalid_join_rejected_"+scenario);
     using var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3));
     Check(cold.WorldSave.Aggregate.ReadCommittedBytes().SequenceEqual(original),"rejected_join_cold_root_unchanged");continue;}
    Check(joined is not null&&reply.Code==NewRebindTaskMapJoinCode.Accepted,"actual_tls_task_map_entry");
    var now=joined!.ReadCurrent();
    Check(now.CharacterId==before.CharacterId&&now.ConnectionGeneration>before.ConnectionGeneration&&now.Position.MapEpoch==stored.MapEpoch+1&&now.Position.Revision==stored.Revision+1,"real_map_owner_epoch_revision_advance");
    Check(world.Position.X==stored.X&&world.Position.Z==stored.Z&&world.Position.ClientMapId==stored.ClientMapId,"entry_pose_only_from_server_saved_root");
    Check(reply.State!.StoreRevision==now.StoreRevision&&reply.State.RootSha256==now.AggregateSha256&&!reply.State.EquipmentEnabled&&!reply.State.TaskRouteEnabled,"reply_matches_actual_map_root_no_actions");
    Check(now.TotalExperience==before.TotalExperience&&now.MultiEquipment?.Instance is null,"map_entry_no_xp_or_equipment_grant");
    if(scenario.StartsWith("join-channel",StringComparison.Ordinal))checks+=await RebindTaskChannelChecks.Run(joined,peer,catalog,binding,now,scenario,stop.Token);
    joined.Dispose();await Reject(()=>{joined.ReadCurrent();return Task.CompletedTask;},"closed_map_lifecycle_revoked");
    using(var cold=factory.Open(Path.Combine(parent,scenario,"characters",listing.Listing.Rows[0].SlotId),factory.CreatePolicy("任务角色",3)))Check(cold.WorldSave.Aggregate.Read().AggregateSha256==now.AggregateSha256&&cold.WorldSave.Aggregate.Read().Position==now.Position,"accepted_join_cold_root_matches_wire");continue;
   }

   Check(!world.AuthorizeDirectorySelection(selection.Authorization,peer,selectedReply.Selection!.SelectionId,""),"foreign_transport_cannot_consume");
   Check(!world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,"unexpected-token"),"no_token_fallback");
   Check(world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,"")&&world.OwnerLease is not null,"actual_same_tls_one_use_owner_bound");
   Check(!world.AuthorizeDirectorySelection(selection.Authorization,stream,selectedReply.Selection.SelectionId,""),"selection_replay_rejected");
   Check(world.Aggregate.ReadCommittedBytes().SequenceEqual(original)&&world.Aggregate.Read().MultiEquipment?.Instance is null,"authorization_no_root_reward_equipment_mutation");
  }
  return checks;
 }
}
