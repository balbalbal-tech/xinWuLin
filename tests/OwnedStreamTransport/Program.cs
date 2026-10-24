using System.Text.Json;
using Jianxia2.BusinessHost;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
if(args.Length!=4)throw new ArgumentException("business source directory, maps package, fresh save output, original adventure navigation");
if(Directory.Exists(args[2])||File.Exists(args[2]))throw new IOException("fresh output required");
int checks=0;void Check(bool b,string name){if(!b)throw new Exception(name);checks++;Console.WriteLine("PASS "+name);}
async Task<Packet> Receive(GameConnection c,ushort opcode,string? request=null){long until=Environment.TickCount64+15000;while(Environment.TickCount64<until){while(c.TakeIncoming(out var packet)==ReceiveQueueStatus.Packet){if(packet!.Opcode==opcode&&(request is null||WireJson.Decode<Versioned>(packet.Payload).RequestId==request))return packet;}await Task.Delay(2);}throw new Exception("receive_timeout:"+opcode+":"+c.CloseReason);}
async Task<T> Call<T>(GameConnection c,ushort op,Versioned request,ushort response){string id=Guid.NewGuid().ToString("N");await c.SendAsync(op,request with{RequestId=id});return WireJson.Decode<T>((await Receive(c,response,id)).Payload);}
await using var host=new BusinessServer(new(args[0],args[2],args[1],0,AdventureNavigationPath:args[3]));
Check(host.Port==0,"no listener started");
var pair=BoundedDuplex.Pair();Task session=host.AttachOwnedStreamAsync(pair.A);using var client=new GameConnection();client.AttachOwnedStream(pair.B);
Check(client.Connected,"owned stream connected but unauthenticated");
try{_=host.AttachOwnedStreamAsync(pair.A);throw new Exception("duplicate host accepted");}catch(InvalidOperationException){checks++;}
try{client.AttachOwnedStream(pair.B);throw new Exception("duplicate client accepted");}catch(InvalidOperationException){checks++;}
Check(client.Connected&&!pair.A.Closed&&!pair.B.Closed,"duplicate ownership rejection preserves current transport");
var before=await Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=1},Op.Result);Check(!before.Success&&before.Error=="authentication_required","no authority from transport");
string username="seam"+Guid.NewGuid().ToString("N")[..12];var credentials=new AuthRequest{Username=username,Password=Guid.NewGuid().ToString("N")};
var registered=await Call<AuthResult>(client,Op.AuthRegister,credentials,Op.AuthResult);Check(registered.Success&&registered.Username==username,"real registration bytes");
var catalog=await Call<AdventureCreationCatalog>(client,AdventureOp.CreationCatalogRequest,new EmptyRequest(),AdventureOp.CreationCatalog);Check(catalog.Enabled&&catalog.CanCreate,"real creation catalog");
var choice=catalog.Choices.First();var created=await Call<AdventureCreateResult>(client,AdventureOp.Create,new AdventureCreateRequest{CreationId=Guid.NewGuid().ToString("N"),Name="接线测试",AppearanceId=choice.AppearanceId,Gender=choice.Gender,PolicyId=catalog.PolicyId,PolicyVersion=catalog.PolicyVersion},AdventureOp.CreateResult);Check(created.Accepted&&created.Saved&&created.CharacterId>0,"real fresh character created");
var selected=await Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId},Op.Result);Check(selected.Success,"real character selection");
var oldLease=client.CaptureReceiveLease();Check(oldLease.CanDrain,"real receive lease");
client.Disconnect();await session.WaitAsync(TimeSpan.FromSeconds(10));Check(pair.A.Closed&&pair.B.Closed&&!client.Connected,"disconnect closes both endpoints and Host task");
var second=BoundedDuplex.Pair();Task secondSession=host.AttachOwnedStreamAsync(second.A);client.AttachOwnedStream(second.B);
Check(client.TakeIncoming(out _,oldLease.Generation)==ReceiveQueueStatus.OwnerChanged,"old receive generation cannot drain new stream");
var login=await Call<AuthResult>(client,Op.AuthLogin,credentials,Op.AuthResult);Check(login.Success&&login.Characters.Any(c=>c.Id==created.CharacterId),"real login after disconnect");
Check((await Call<ActionResult>(client,Op.CharacterSelect,new CharacterSelectRequest{CharacterId=created.CharacterId},Op.Result)).Success,"real re-selection after old owner retired");
// Already cancelled scope must not write any binary frame or close the connection.
using var cancelled=new CancellationTokenSource();cancelled.Cancel();GameConnection.BinaryWriteOutcome? outcome=null;
await client.SendPacketObservedAsync(new(Op.Ping,WireJson.Encode(new EmptyRequest{RequestId="cancelled"})),cancelled.Token,o=>outcome=o);
Check(outcome==GameConnection.BinaryWriteOutcome.CancelledBeforeWrite&&client.Connected,"cancelled scope cannot start write");
var pong=await Call<Versioned>(client,Op.Ping,new EmptyRequest(),Op.Pong);Check(!string.IsNullOrEmpty(pong.RequestId),"new stream remains live after cancellation");
var oldGeneration=client.CaptureReceiveLease().Generation;client.Disconnect();await secondSession.WaitAsync(TimeSpan.FromSeconds(10));
Check(client.TakeIncoming(out _,oldGeneration)==ReceiveQueueStatus.OwnerChanged,"closed generation revoked");
// Host owns capacity and identifiers. The transport seam cannot exceed the original 16-peer limit.
var capacity=new List<(BoundedDuplex A,BoundedDuplex B,Task Run)>();
for(int i=0;i<16;i++){var pairN=BoundedDuplex.Pair();capacity.Add((pairN.A,pairN.B,host.AttachOwnedStreamAsync(pairN.A)));}
var overflow=BoundedDuplex.Pair();await host.AttachOwnedStreamAsync(overflow.A);Check(overflow.A.Closed,"Host capacity rejection closes transferred stream");overflow.B.Dispose();
foreach(var item in capacity)item.B.Dispose();await Task.WhenAll(capacity.Select(x=>x.Run)).WaitAsync(TimeSpan.FromSeconds(10));Check(capacity.All(x=>x.A.Closed),"all blocked Host readers retire without listener");
var blockedRead=BoundedDuplex.Pair();Task<int> reading=blockedRead.A.ReadAsync(new byte[1]).AsTask();Check(!reading.IsCompleted,"test read is genuinely blocked");blockedRead.A.Dispose();
try{await reading.WaitAsync(TimeSpan.FromSeconds(2));throw new Exception("read was not cancelled");}catch(OperationCanceledException){checks++;}blockedRead.B.Dispose();
var blockedWrite=BoundedDuplex.Pair();for(int i=0;i<16;i++)await blockedWrite.A.WriteAsync(new byte[1]);Task writing=blockedWrite.A.WriteAsync(new byte[1]).AsTask();Check(!writing.IsCompleted,"test write is genuinely backpressured");blockedWrite.A.Dispose();
try{await writing.WaitAsync(TimeSpan.FromSeconds(2));throw new Exception("write was not cancelled");}catch(OperationCanceledException){checks++;}blockedWrite.B.Dispose();
// A queued old-generation write must unwind without closing or writing to its replacement.
using(var raceClient=new GameConnection())
{
 var old=BoundedDuplex.Pair();raceClient.AttachOwnedStream(old.A);
 var packet=new Packet(Op.Ping,WireJson.Encode(new EmptyRequest{RequestId="old"}));
 for(int i=0;i<16;i++)await raceClient.SendPacketAsync(packet);
 Task blocked=raceClient.SendPacketAsync(packet);Check(!blocked.IsCompleted,"old writer genuinely backpressured");
 var replacement=BoundedDuplex.Pair();raceClient.AttachOwnedStream(replacement.A);
 await blocked.WaitAsync(TimeSpan.FromSeconds(2));
 Check(old.A.Closed&&raceClient.Connected&&!replacement.A.Closed,"old writer cancellation preserves replacement");
 await raceClient.SendPacketAsync(new Packet(Op.Ping,WireJson.Encode(new EmptyRequest{RequestId="new"})));
 using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(2));
 var received=await FrameCodec.ReadAsync(replacement.B,timeout.Token);
 Check(received is not null&&WireJson.Decode<Versioned>(received.Payload).RequestId=="new","replacement receives only its own real frame");
 raceClient.Disconnect();old.B.Dispose();replacement.B.Dispose();
}
var badHost=new ThrowingCapabilityStream();try{await host.AttachOwnedStreamAsync(badHost);throw new Exception("bad Host accepted");}catch(IOException){Check(badHost.Closed,"Host capability exception closes ownership");}
var badClient=new ThrowingCapabilityStream();try{client.AttachOwnedStream(badClient);throw new Exception("bad client accepted");}catch(IOException){Check(badClient.Closed,"client capability exception closes ownership");}
var disposalHost=new ThrowingDisposeStream();await host.AttachOwnedStreamAsync(disposalHost).WaitAsync(TimeSpan.FromSeconds(2));Check(disposalHost.Disposals==1,"Host transport disposal is idempotent even on IOException");
using(var disposalClient=new GameConnection()){var transport=new ThrowingDisposeStream();disposalClient.AttachOwnedStream(transport);Check(!disposalClient.Connected&&!disposalClient.Notices.IsEmpty,"client read retirement publishes closure despite disposal IOException");disposalClient.Disconnect();Check(transport.Disposals==1,"client transport disposal is idempotent");}
using(var cancellationClient=new GameConnection()){var transport=new ThrowingCancellationStream();cancellationClient.AttachOwnedStream(transport);try{cancellationClient.Disconnect();throw new Exception("callback did not fail");}catch(AggregateException){Check(transport.Closed&&!cancellationClient.Connected,"cancellation callback failure still closes and retires connection");}}
await host.DisposeAsync();var refused=BoundedDuplex.Pair();await host.AttachOwnedStreamAsync(refused.A);Check(refused.A.Closed,"disposed Host closes owned stream");refused.B.Dispose();
Console.WriteLine(JsonSerializer.Serialize(new{passed=true,checks,listenerOpened=false,realRegistration=true,realLogin=true,realCharacterSelection=true,identityInjected=false}));
