using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking.MobileBootstrap;
using Jianxia2.Shared;

int checks=0;
void Check(bool value,string label){if(!value)throw new Exception("ASSERT:"+label);checks++;}
await Probe("timely");
if(args.Contains("repro")){Console.WriteLine("unexpected old-baseline success");return;}
foreach(string mode in new[]{"last-timely","boundary","late","missing","old-id","prefix","prefix-only","late-world","fragment","untrusted","malformed"})await Probe(mode);
await ReceiptChecks.Run(Check);
Console.WriteLine($"PASS {checks} receive-time keepalive actual TCP assertions");
async Task Probe(string mode)
{
 long now=0;
 using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
 using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(10));
 using var client=new MobileBootstrapClient(requireGodotPresentation:true,monotonicMilliseconds:()=>Interlocked.Read(ref now));
 var accepting=listener.AcceptTcpClientAsync(stop.Token).AsTask();
 Check(await client.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),mode+" connect");
 using var peer=await accepting;var stream=peer.GetStream();
 Interlocked.Exchange(ref now,1000);client.Pump();
 var ping=await FrameCodec.ReadAsync(stream,stop.Token)??throw new Exception("missing probe");
 Check(ping.Opcode==Op.Ping,mode+" actual probe");
 var request=WireJson.Decode<EmptyRequest>(ping.Payload);
 Check(client.KeepalivePendingRequestId==request.RequestId,mode+" exact pending");
 async Task Arrived(int count)
 {
  while(client.Connection.Incoming.Count<count){stop.Token.ThrowIfCancellationRequested();await Task.Delay(1,stop.Token);}
 }
 ActionResult Pong(string? id=null)=>new(){RequestId=id??request.RequestId,RequestOpcode=Op.Ping,Success=true};
 long arrival=mode=="last-timely"?10999:mode=="boundary"?11000:mode=="late"?11001:2000;
 Interlocked.Exchange(ref now,arrival);
 if(mode is "prefix" or "prefix-only")
 {
  // Unmatched but well-formed control frames exercise FIFO without affecting any
  // business/auth scope. They cannot acknowledge the current keepalive.
  for(int i=0;i<3;i++)await FrameCodec.WriteJsonAsync(stream,Op.AuthResult,new AuthResult{RequestId="unknown"+i,Success=false},stop.Token);
  await Arrived(3);
 }
 if(mode=="fragment")
 {
  var payload=WireJson.Encode(Pong());var frame=FrameCodec.Encode(Op.Pong,payload);
  await stream.WriteAsync(frame.AsMemory(0,frame.Length-1),stop.Token);
  await Task.Delay(20,stop.Token);Check(client.Connection.Incoming.IsEmpty,"partial frame has no receive receipt");
  Interlocked.Exchange(ref now,11000);await stream.WriteAsync(frame.AsMemory(frame.Length-1),stop.Token);await Arrived(1);
 }
 else if(mode=="late-world")
 {
  await FrameCodec.WriteJsonAsync(stream,Op.Pong,Pong("aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa"),stop.Token);await Arrived(1);
  Interlocked.Exchange(ref now,11000);
  await FrameCodec.WriteAsync(stream,44,Array.Empty<byte>(),stop.Token);await Arrived(2);
 }
 else if(mode=="untrusted")
 {
  client.Connection.Incoming.Enqueue(new Packet(Op.Pong,WireJson.Encode(Pong())));
 }
 else if(mode=="malformed")
 {
  await FrameCodec.WriteAsync(stream,Op.Pong,System.Text.Encoding.UTF8.GetBytes("{}"),stop.Token);await Arrived(1);
 }
 else if(mode is not ("missing" or "prefix-only"))
 {
  await FrameCodec.WriteJsonAsync(stream,Op.Pong,Pong(mode=="old-id"?"aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa":null),stop.Token);
  await Arrived(mode=="prefix"?4:1);
 }
 // Simulate a long UI/map-load stall without delaying background TCP receipt.
 Interlocked.Exchange(ref now,12000);client.Pump();
 bool success=mode is "timely" or "last-timely" or "prefix";
 if(success)
 {
  Check(client.Phase==MobileBootstrapPhase.Connected,mode+" timely queued Pong survives delayed Pump: "+client.Failure);
  Check(client.KeepaliveAckCount==1,mode+" exactly one ack");
  Check(client.KeepaliveSentCount==2,mode+" next probe once, no old retry burst");
  if(mode=="prefix")Check(client.ObservedOpcodes.Take(4).SequenceEqual(new ushort[]{Op.AuthResult,Op.AuthResult,Op.AuthResult,Op.Pong}),"FIFO prefix not skipped");
 }
 else
 {
  Check(client.Phase==MobileBootstrapPhase.Failed,mode+" fails closed");
  Check(client.Failure==(mode=="malformed"?"mobile_control_metadata_invalid":"keepalive_ack_timeout"),mode+" expected failure: "+client.Failure);
  Check(client.KeepaliveAckCount==0,mode+" no forged/late acknowledgment");
  if(mode=="late-world")Check(!client.ObservedOpcodes.Contains((ushort)44),"expired later map packet never dispatched");
 }
}
