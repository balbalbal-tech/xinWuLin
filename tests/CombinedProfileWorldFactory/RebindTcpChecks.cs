using System.Net;using System.Net.Sockets;using System.Security.Cryptography;using System.Text;
using Jianxia2.Shared;using Jianxia2.BusinessHost.SourceItems;using XinWuLin.All31ManualLevel.Persistence;
internal static class RebindTcpChecks
{
 internal static async Task<int> Run(CombinedRebindReadSessionFactory factory,string root,OrdinaryGenericFreshCreationPolicy creation)
 {
  int checks=0;void Check(bool b,string n){if(!b)throw new Exception(n);Console.WriteLine($"TCP PASS {++checks} {n}");}
  void Reject(Action a,string n){try{a();}catch(Exception e)when(e is InvalidDataException or InvalidOperationException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  async Task RejectAsync(Func<Task> a,string n){try{await a();}catch(Exception e)when(e is InvalidDataException or IOException or InvalidOperationException){Check(true,n);return;}throw new Exception("accepted_"+n);}
  CombinedRebindReadDescriptor d;using(var first=factory.Open(root,creation))d=first.Read();
  string credential=Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
  string digest=Convert.ToHexString(SHA256.HashData(Encoding.ASCII.GetBytes(credential))).ToLowerInvariant();
  using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(40));
  foreach(string scenario in new[]{"normal","wrong-opcode","replay","retired","foreign-root","wrong-identity","revision","malformed"})
  {
   using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
   using var client=new TcpClient();var accepting=listener.AcceptTcpClientAsync(timeout.Token);
   await client.ConnectAsync(IPAddress.Loopback,((IPEndPoint)listener.LocalEndpoint).Port,timeout.Token);
   using var server=await accepting;listener.Stop();var stream=server.GetStream();using var peer=client.GetStream();
   var session=factory.Open(root,creation);using var gate=new CombinedRebindAuthenticatedReadGate(session,digest);
   // Authentication is verified locally, not transmitted over plaintext TCP.
   var auth=gate.Authenticate(credential,stream);var proof=gate.Select(auth,stream,d.CharacterId,d.RootSha256);
   Reject(()=>new CombinedRebindSelectedReadFrameRoute(peer,gate,proof),"foreign_stream_not_claimed");
   using var route=new CombinedRebindSelectedReadFrameRoute(stream,gate,proof);
   Reject(()=>new CombinedRebindSelectedReadFrameRoute(stream,gate,proof),"second_reader_owner_rejected");
   NewCombinedRebindReadRequest Req(long id)=>new(1,NewCombinedRebindReadProtocol.Mode,d.SessionIdentity,id,d.CharacterId,d.StoreRevision,d.RootSha256);
   var running=route.ProcessNextAsync(timeout.Token);
   await RejectAsync(async()=>{await route.ProcessNextAsync(timeout.Token);},"concurrent_reader_rejected");
   if(scenario=="retired")gate.Authenticate(credential,stream);
   var request=scenario switch{
    "foreign-root"=>Req(1) with{CharacterId=new string('f',32)},
    "wrong-identity"=>Req(1) with{Identity=new string('a',64)},
    "revision"=>Req(1) with{RootRevision=d.StoreRevision+1},_=>Req(1)};
   var payload=scenario=="malformed"?Encoding.UTF8.GetBytes("{}"):NewCombinedRebindReadProtocol.Encode(request);
   await FrameCodec.WriteAsync(peer,scenario=="wrong-opcode"?(ushort)63134:NewCombinedRebindReadProtocol.Request,payload,timeout.Token);
   if(scenario is "normal" or "replay")
   {
    Check(await running,"actual_tcp_frame_processed");var packet=await FrameCodec.ReadAsync(peer,timeout.Token);
    Check(packet?.Opcode==NewCombinedRebindReadProtocol.Reply,"actual_tcp_reply_opcode");
    var reply=NewCombinedRebindReadProtocol.DecodeReply(packet!.Payload);
    Check(reply.CharacterId==d.CharacterId&&reply.RootSha256==d.RootSha256&&reply.Name==d.Name&&reply.Career==d.Career&&reply.TotalExperience==d.TotalExperience&&!reply.EquipmentEnabled&&!reply.TaskExecutionEnabled,"actual_root_descriptor_never_grants_actions");
    Reject(()=>NewCombinedRebindReadProtocol.Encode(reply with{EquipmentEnabled=true}),"codec_rejects_equipment_grant");
    Reject(()=>NewCombinedRebindReadProtocol.Encode(reply with{TaskExecutionEnabled=true}),"codec_rejects_task_grant");
    running=route.ProcessNextAsync(timeout.Token);
    if(scenario=="normal"){
     await FrameCodec.WriteAsync(peer,NewCombinedRebindReadProtocol.Request,NewCombinedRebindReadProtocol.Encode(Req(2)),timeout.Token);
     Check(await running,"increasing_request_same_reader");var next=await FrameCodec.ReadAsync(peer,timeout.Token);
     Check(next?.Opcode==NewCombinedRebindReadProtocol.Reply&&NewCombinedRebindReadProtocol.DecodeReply(next!.Payload).RequestId==2,"next_reply_matches_request");
     running=route.ProcessNextAsync(timeout.Token);client.Client.Shutdown(SocketShutdown.Send);Check(!await running,"eof_closes_route");}
    else{await FrameCodec.WriteAsync(peer,NewCombinedRebindReadProtocol.Request,NewCombinedRebindReadProtocol.Encode(Req(1)),timeout.Token);await RejectAsync(async()=>{await running;},"replay_closes_route");}
   }
   else await RejectAsync(async()=>{await running;},"invalid_frame_closes_"+scenario);
   Reject(()=>session.Read(),"route_disposes_actual_root_session");
   using var cold=factory.Open(root,creation);Check(cold.Read()==d,"actual_root_unchanged_"+scenario);
  }
  return checks;
 }
}
