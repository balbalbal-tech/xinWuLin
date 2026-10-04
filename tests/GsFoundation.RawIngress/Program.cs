using System.Buffers.Binary;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using Jianxia2.Server.GS;

int checks = 0, scenarios = 0, socketPairs = 0;
void Check(bool ok, string why) { checks++; if (!ok) throw new Exception(why); }
void Equal<T>(T actual, T expected, string why) => Check(EqualityComparer<T>.Default.Equals(actual, expected), why + $": {actual} != {expected}");
void Scenario(string name) { scenarios++; Console.WriteLine("PASS " + name); }
byte[] Frame(int n, byte id = 0xa5, byte content = 0x73)
{
    var b = new byte[n]; BinaryPrimitives.WriteUInt32LittleEndian(b, (uint)n); b[4] = id;
    for (int i = 5; i < n; i++) b[i] = unchecked((byte)(content + i)); return b;
}
async Task<(Socket Client, Socket Server, int Port)> Pair()
{
    using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    listener.Bind(new IPEndPoint(IPAddress.Loopback, 0)); listener.Listen(32);
    int port = ((IPEndPoint)listener.LocalEndPoint!).Port;
    var client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp) { NoDelay = true };
    try
    {
        using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        await client.ConnectAsync(IPAddress.Loopback, port, deadline.Token);
        var server = await listener.AcceptAsync(deadline.Token); server.NoDelay = true; socketPairs++;
        Check(Equals(server.RemoteEndPoint,client.LocalEndPoint)&&Equals(server.LocalEndPoint,client.RemoteEndPoint),"actual accepted stream matches own peer");
        return (client, server, port);
    }
    catch { client.Dispose(); throw; }
}
async Task Send(Socket client, byte[] data)
{
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    int sent = 0;
    while (sent < data.Length) { int count = await client.SendAsync(data.AsMemory(sent), SocketFlags.None, deadline.Token); Check(count > 0, "send made progress"); sent += count; }
}
Recovered_RawIngressLease Take(Recovered_RawIngressOwner owner, Socket server, uint frame = 0)
{
    Equal(owner.Recovered_TakeAcceptedLoopbackStream(server, frame, out var lease), Recovered_RawIngressAcceptStatus.LocallyOwned, "local take");
    Check(lease is not null, "actual lease"); return lease!;
}
async Task<Recovered_RawIngressIoResult> Receive(Recovered_RawIngressOwner owner, Recovered_RawIngressLease lease, Socket server)
{
    using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5));
    return await owner.Recovered_ReceiveAsync(lease, server, deadline.Token);
}
async Task<List<Recovered_OriginatedRawEnvelope>> Collect(Recovered_RawIngressOwner owner, Recovered_RawIngressLease lease, Socket server, int count)
{
    var results = new List<Recovered_OriginatedRawEnvelope>();
    while (results.Count < count)
    {
        var result = await Receive(owner, lease, server);
        Check(result.Status is Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable or Recovered_RawIngressIoStatus.BytesBuffered or Recovered_RawIngressIoStatus.Backpressure, "collect result " + result.Status);
        while (owner.Recovered_TryDequeue(lease, server, out var item) == Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable)
        {
            Check(item is not null, "queue actual output"); results.Add(item!);
            Check(!item!.UnverifiedEnvelope.IsIdentifyVerified && !item.UnverifiedEnvelope.IsPayloadDecoded && !item.UnverifiedEnvelope.IsApplicationDispatchAllowed && !item.AuthenticationEstablished && !item.ServerReady, "all trust flags false");
        }
    }
    return results;
}
async Task BufferUntil(Recovered_RawIngressOwner owner, Recovered_RawIngressLease lease, Socket socket, int total)
{
    while (true)
    {
        Check(owner.Recovered_TryInspect(lease,socket,out _,out int n,out _,out _), "inspect partial count");
        if(n==total)return;
        Check(n<total,"partial count does not exceed sent bytes");
        Equal((await Receive(owner,lease,socket)).Status,Recovered_RawIngressIoStatus.BytesBuffered,"partial receive remains incomplete");
    }
}
async Task<Recovered_RawIngressIoResult> UntilResult(Recovered_RawIngressOwner owner, Recovered_RawIngressLease lease, Socket socket)
{
    Recovered_RawIngressIoResult result;
    do { result=await Receive(owner,lease,socket); } while(result.Status==Recovered_RawIngressIoStatus.BytesBuffered);
    return result;
}
Recovered_LinkSnapshot Inspect(Recovered_RawIngressOwner owner, Recovered_RawIngressLease lease, Socket stream)
{
    Check(owner.Recovered_TryInspect(lease, stream, out var s, out var buffered, out var count, out var bytes), "held inspection");
    Check(buffered >= 0 && buffered <= owner.Profile.EnvelopeCapacity, "parser budget");
    Check(count >= 0 && count <= owner.Profile.QueuedEnvelopeLimit, "queue count budget");
    Check(bytes >= 0 && bytes <= owner.Profile.MaximumQueuedBytesPerConnection, "queue byte budget"); return s;
}
async Task PeerClosed(Socket socket)
{
    try { using var deadline = new CancellationTokenSource(TimeSpan.FromSeconds(5)); var b = new byte[1]; Equal(await socket.ReceiveAsync(b, SocketFlags.None, deadline.Token), 0, "peer EOF"); }
    catch (SocketException) { Check(true, "peer observed reset"); }
}

foreach (int n in new[] { int.MinValue, -1, 0, 33, 999999, 1000000, int.MaxValue })
{
    bool threw = false; try { _ = new Recovered_LoopbackIngressProfile(n, 64, 2); } catch (ArgumentOutOfRangeException) { threw = true; } Check(threw, "profile connection boundary " + n);
}
foreach (int cap in new[] { -1, 0, 5, 65537, int.MaxValue })
{ bool threw = false; try { _ = new Recovered_LoopbackIngressProfile(1, cap, 1); } catch (ArgumentOutOfRangeException) { threw = true; } Check(threw, "profile parser boundary"); }
foreach (int queue in new[] { -1, 0, 9, int.MaxValue })
{ bool threw = false; try { _ = new Recovered_LoopbackIngressProfile(1, 6, queue); } catch (ArgumentOutOfRangeException) { threw = true; } Check(threw, "profile queue boundary"); }
Equal(new Recovered_LoopbackIngressProfile(32, 65536, 8).MaximumOwnedByteArrayPayload, 20971520, "explicit max byte payload bound");
Scenario("profile refusals precede pool allocation; sentinel excluded by small profile");

using (var owner = new Recovered_RawIngressOwner(new(32, 64, 2)))
{
    var pairs = new List<(Socket Client, Socket Server, Recovered_RawIngressLease Lease)>();
    try
    {
        for (int i = 0; i < 32; i++)
        {
            var pair = await Pair(); var lease = Take(owner, pair.Server, uint.MaxValue - 40);
            pairs.Add((pair.Client, pair.Server, lease)); var s = Inspect(owner, lease, pair.Server);
            Equal(s.Handle.RawLinkId, i, "actual allocated order"); Equal(s.RawStateAt0x60, 0, "no login transition"); Equal(s.RawPlayerIndexAt0x5c, 0, "no player"); Equal(s.RawValueAt0x48, 49u, "source frame modular add"); Equal(s.RawValueAt0x4c, 5, "source raw five");
        }
        Equal(owner.ActiveConnectionCount, 32, "32 real live connections");
        var rejected = await Pair(); using (rejected.Client)
        { Equal(owner.Recovered_TakeAcceptedLoopbackStream(rejected.Server, 0, out var noLease), Recovered_RawIngressAcceptStatus.PoolFull, "actual full pool"); Check(noLease is null, "no fake full handle"); await PeerClosed(rejected.Client); }
        Equal(owner.Recovered_TakeAcceptedLoopbackStream(pairs[2].Server, 0, out _), Recovered_RawIngressAcceptStatus.DuplicateStream, "duplicate refuses without close");
        var old0 = Inspect(owner, pairs[0].Lease, pairs[0].Server).Handle;
        Equal(owner.Recovered_CloseLocal(pairs[1].Lease, pairs[1].Server), Recovered_RawIngressIoStatus.LocallyClosed, "remove1");
        Equal(owner.Recovered_CloseLocal(pairs[0].Lease, pairs[0].Server), Recovered_RawIngressIoStatus.LocallyClosed, "remove0");
        for (int i = 0; i < 2; i++)
        {
            var p = await Pair(); var lease = Take(owner, p.Server); pairs.Add((p.Client,p.Server,lease));
            var s = Inspect(owner,lease,p.Server); Equal(s.Handle.RawLinkId,i,"dense exact reuse order"); Check(s.Handle.NewGeneration>old0.NewGeneration,"generation advanced");
            Equal((await owner.Recovered_ReceiveAsync(pairs[0].Lease,p.Server)).Status,Recovered_RawIngressIoStatus.InvalidLease,"old generation before socket read");
        }
        foreach (var p in pairs.Skip(2)) { await Send(p.Client, Frame(6)); var frames = await Collect(owner,p.Lease,p.Server,1); Equal(frames.Count,1,"all held connections actually receive"); }
        owner.Dispose(); owner.Dispose(); Equal(owner.ActiveConnectionCount,0,"dispose all32"); foreach (var p in pairs) await PeerClosed(p.Client);
    }
    finally { foreach(var p in pairs) { p.Client.Dispose(); p.Server.Dispose(); } }
}
Scenario("32 actual loopback connections, full refusal, dense reuse, receive and cleanup");

using (var owner = new Recovered_RawIngressOwner(new(2, 64, 2)))
using (var foreign = new Recovered_RawIngressOwner(new(1,64,1)))
{
    var a=await Pair(); var b=await Pair(); using var ca=a.Client; using var cb=b.Client;
    var la=Take(owner,a.Server); var lb=Take(owner,b.Server);
    await Send(ca,Frame(12));
    Equal((await owner.Recovered_ReceiveAsync(lb,a.Server)).Status,Recovered_RawIngressIoStatus.CrossStreamLease,"cross stream refused");
    Equal((await foreign.Recovered_ReceiveAsync(la,a.Server)).Status,Recovered_RawIngressIoStatus.InvalidLease,"foreign owner refused");
    Equal(owner.Recovered_CloseLocal(lb,a.Server),Recovered_RawIngressIoStatus.CrossStreamLease,"cross close refused");
    Equal(owner.Recovered_TryDequeue(lb,a.Server,out _),Recovered_RawIngressIoStatus.CrossStreamLease,"cross dequeue refused");
    var actual=await Collect(owner,la,a.Server,1); Check(actual[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(Frame(12)),"invalid calls consumed no bytes");
    Check(!ca.Poll(1000,SelectMode.SelectRead),"no fabricated outbound response");
    using var cts=new CancellationTokenSource(); var pending=owner.Recovered_ReceiveAsync(lb,b.Server,cts.Token).AsTask();
    Equal((await owner.Recovered_ReceiveAsync(lb,b.Server)).Status,Recovered_RawIngressIoStatus.ReadAlreadyInProgress,"parallel read blocked");
    cts.Cancel(); Equal((await pending).Status,Recovered_RawIngressIoStatus.CancelledClosed,"pending receive cancelled"); await PeerClosed(cb);
}
Scenario("identity/generation ownership gates precede reads; cancellation and no fabricated response");

using(var owner=new Recovered_RawIngressOwner(new(1,64,1)))
{
    var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);var original=Inspect(owner,l,p.Server).Handle;
    var f=typeof(Recovered_RawIngressLease).GetField("<Handle>k__BackingField",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance)!;
    await Send(c,Frame(8));
    f.SetValue(l,original with { NewGeneration=original.NewGeneration+1 });
    Equal((await owner.Recovered_ReceiveAsync(l,p.Server)).Status,Recovered_RawIngressIoStatus.InvalidLease,"actual pool generation checked before read");
    f.SetValue(l,original with { NewPoolIdentity=Guid.NewGuid() });
    Equal((await owner.Recovered_ReceiveAsync(l,p.Server)).Status,Recovered_RawIngressIoStatus.InvalidLease,"actual pool identity checked before read");
    f.SetValue(l,original);var result=await Collect(owner,l,p.Server,1);Check(result[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(Frame(8)),"failed pool guards consumed no bytes");
}
Scenario("private-generation/pool-identity corruption fails closed before receive; no public mutation API");

for(int split=1;split<17;split++)
{
    using var owner=new Recovered_RawIngressOwner(new(2,64,2));var a=await Pair();var b=await Pair();using var ca=a.Client;using var cb=b.Client;
    var la=Take(owner,a.Server);var lb=Take(owner,b.Server);var fa=Frame(17,0x12,0x00);var fb=Frame(9,0xff,0xe0);
    await Send(ca,fa[..split]);await BufferUntil(owner,la,a.Server,split);
    await Send(cb,fb);var ob=await Collect(owner,lb,b.Server,1);Check(ob[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(fb),"other stream independent");
    await Send(ca,fa[split..]);var oa=await Collect(owner,la,a.Server,1);Check(oa[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(fa),"split raw bytes exact");
    Check(oa[0].LocalOrigin!=ob[0].LocalOrigin,"different local origins");owner.Dispose();Check(oa[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(fa),"output survives disposal");
}
Scenario("all16 split positions, every header boundary, interleaved peers, copied output lifetime");

using(var owner=new Recovered_RawIngressOwner(new(1,64,2)))
{
    var p=await Pair();using var client=p.Client;var l=Take(owner,p.Server);
    var frames=Enumerable.Range(0,20).Select(i=>Frame(6+i%5,unchecked((byte)i),unchecked((byte)(200+i)))).ToArray();
    await Send(client,frames.SelectMany(x=>x).ToArray());
    var received=await UntilResult(owner,l,p.Server);Equal(received.Status,Recovered_RawIngressIoStatus.UnverifiedEnvelopesAvailable,"coalesced output");
    Inspect(owner,l,p.Server);
    for(int i=0;i<20;i++)Equal((await Receive(owner,l,p.Server)).Status,Recovered_RawIngressIoStatus.Backpressure,"queue blocks subsequent reads");
    var result=await Collect(owner,l,p.Server,20);Equal(result.Count,20,"all concatenated frames retained");
    for(int i=0;i<frames.Length;i++)Check(result[i].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(frames[i]),"coalesced source order");
    client.Shutdown(SocketShutdown.Send);Equal((await Receive(owner,l,p.Server)).Status,Recovered_RawIngressIoStatus.EndOfStreamClosed,"clean EOF");Equal(owner.ActiveConnectionCount,0,"EOF released slot");
}
Scenario("coalesced stream exceeds parser capacity; count/byte backpressure and exact retention");

foreach(uint total in new uint[]{0,1,4,5,65,65536,0x80000000,uint.MaxValue})
{
    using var owner=new Recovered_RawIngressOwner(new(1,64,2));var p=await Pair();using var client=p.Client;var l=Take(owner,p.Server);
    var bad=new byte[5];BinaryPrimitives.WriteUInt32LittleEndian(bad,total);bad[4]=0x7f;await Send(client,bad);
    var r=await UntilResult(owner,l,p.Server);Equal(r.Status,Recovered_RawIngressIoStatus.MalformedClosed,"bad total rejected");
    Equal(r.Fault,total<=5?Recovered_EnvelopeFault.TotalNotGreaterThanHeader:Recovered_EnvelopeFault.TotalExceedsCapacity,"fault exact");Equal(owner.ActiveConnectionCount,0,"malformed released");await PeerClosed(client);
    var good=await Pair();using var gc=good.Client;var gl=Take(owner,good.Server);await Send(gc,Frame(6));Equal((await Collect(owner,gl,good.Server,1)).Count,1,"full capacity recovered after malformed");
}
Scenario("malformed unsigned totals, oversize rejection and full-pool recovery");

foreach(int partial in new[]{1,4,5,6,16})
{
    using var owner=new Recovered_RawIngressOwner(new(1,64,1));var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);await Send(c,Frame(17)[..partial]);
    await BufferUntil(owner,l,p.Server,partial);c.Shutdown(SocketShutdown.Send);
    var eof=await Receive(owner,l,p.Server);Equal(eof.Status,Recovered_RawIngressIoStatus.EndOfStreamClosed,"partial EOF closes");Equal(eof.DiscardedBufferedBytes,partial,"partial discard explicit");
    Equal((await owner.Recovered_ReceiveAsync(l,p.Server)).Status,Recovered_RawIngressIoStatus.InvalidLease,"stale EOF lease");
}
Scenario("partial-header/payload EOF drops only locally buffered bytes and retires lease");

using(var owner=new Recovered_RawIngressOwner(new(1,64,1)))
{
    var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);var task=owner.Recovered_ReceiveAsync(l,p.Server).AsTask();owner.Dispose();
    Equal((await task.WaitAsync(TimeSpan.FromSeconds(5))).Status,Recovered_RawIngressIoStatus.LocallyClosed,"dispose wakes pending receive");await PeerClosed(c);
    var p2=await Pair();using var c2=p2.Client;Equal(owner.Recovered_TakeAcceptedLoopbackStream(p2.Server,0,out _),Recovered_RawIngressAcceptStatus.OwnerDisposed,"disposed owner consumes and rejects");await PeerClosed(c2);
}
Scenario("dispose during pending read and post-dispose accepted-stream rejection");

using(var owner=new Recovered_RawIngressOwner(new(1,64,1)))
{
    var disconnected=new Socket(AddressFamily.InterNetwork,SocketType.Stream,ProtocolType.Tcp);
    Equal(owner.Recovered_TakeAcceptedLoopbackStream(disconnected,0,out _),Recovered_RawIngressAcceptStatus.InvalidLoopbackStream,"unconnected refused");
    var udp=new Socket(AddressFamily.InterNetwork,SocketType.Dgram,ProtocolType.Udp);
    Equal(owner.Recovered_TakeAcceptedLoopbackStream(udp,0,out _),Recovered_RawIngressAcceptStatus.InvalidLoopbackStream,"UDP refused");
    Equal(owner.ActiveConnectionCount,0,"invalid sockets allocate nothing");
}
Scenario("invalid stream kind/state refusal consumes no slots");

foreach(int capacity in new[]{6,65536})
{
    using var owner=new Recovered_RawIngressOwner(new(1,capacity,8));var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);
    var exact=Frame(capacity,0xff,0x7f);await Send(c,exact);var result=await Collect(owner,l,p.Server,1);
    Check(result[0].UnverifiedEnvelope.UnverifiedEnvelopeBytes.SequenceEqual(exact),"actual capacity boundary exact envelope");
}
Scenario("actual minimum and maximum supported envelope capacities");

// Check clear/drop behavior directly without adding a test mutation API to maintained code.
using(var owner=new Recovered_RawIngressOwner(new(1,64,2)))
{
    var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);await Send(c,Frame(17)[..8]);await BufferUntil(owner,l,p.Server,8);
    var flags=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
    var map=(System.Collections.IDictionary)typeof(Recovered_RawIngressOwner).GetField("_connections",flags)!.GetValue(owner)!;
    var connection=map[l]!;var parser=connection.GetType().GetField("Parser",flags)!.GetValue(connection)!;
    var storage=(byte[])typeof(Recovered_EnvelopeBuffer).GetField("_storage",flags)!.GetValue(parser)!;
    var scratch=(byte[])connection.GetType().GetField("ReceiveScratch",flags)!.GetValue(connection)!;
    Check(storage.Any(b=>b!=0),"actual parser owns received bytes");owner.Dispose();
    Check(storage.All(b=>b==0)&&scratch.All(b=>b==0),"held parser/scratch arrays cleared on local disposal");Equal(map.Count,0,"private connection references dropped");
}
Scenario("retained actual parser/scratch views clear and private owner map drops references");

// Deterministic varied stream composition, with an independently concatenated byte oracle.
var rng=new Random(17031);
for(int batch=0;batch<12;batch++)
{
    using var owner=new Recovered_RawIngressOwner(new(1,256,1+batch%8));var p=await Pair();using var c=p.Client;var l=Take(owner,p.Server);
    var expected=Enumerable.Range(0,35).Select(_=>Frame(rng.Next(6,80),unchecked((byte)rng.Next(256)),unchecked((byte)rng.Next(256)))).ToArray();
    byte[] bytes=expected.SelectMany(x=>x).ToArray();await Send(c,bytes);var output=await Collect(owner,l,p.Server,35);
    Check(output.SelectMany(x=>x.UnverifiedEnvelope.Recovered_CopyUnverifiedEnvelopeBytes()).SequenceEqual(bytes),"independent stream oracle");Inspect(owner,l,p.Server);
}
Scenario("420 randomized envelopes and all queue limits against independent concatenated-byte oracle");

Console.WriteLine(JsonSerializer.Serialize(new { scenarios, checks, actualSocketPairs=socketPairs, maximumSimultaneousOwnedConnections=32, NativeExecuted=false, AuthenticationEstablished=false, NativeDisconnectCompleted=false, ServerReady=false }));
