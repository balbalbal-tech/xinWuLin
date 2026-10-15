using System.Net;
using System.Net.Sockets;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;

internal static class ReceiptChecks
{
 internal static async Task Run(Action<bool,string> check)
 {
  long now=100;
  using var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
  using var stop=new CancellationTokenSource(TimeSpan.FromSeconds(10));
  using var connection=new GameConnection(()=>Interlocked.Read(ref now));
  async Task<TcpClient> Connect()
  {
   var accept=listener.AcceptTcpClientAsync(stop.Token).AsTask();
   check(await connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"receipt connect");
   return await accept;
  }
  async Task Queue(TcpClient peer,int count)
  {
   await FrameCodec.WriteAsync(peer.GetStream(),200,Array.Empty<byte>(),stop.Token);
   while(connection.Incoming.Count<count)await Task.Delay(1,stop.Token);
  }
  using var first=await Connect();var oldLease=connection.CaptureReceiveLease();
  await Queue(first,1);
  check(connection.Incoming.TryDequeue(out var oldPacket),"retain actual old packet for generation test");
  using var second=await Connect();var currentLease=connection.CaptureReceiveLease();
  connection.Incoming.Enqueue(oldPacket!);
  check(connection.TakeIncoming(out _,out var at,currentLease.Generation)==ReceiveQueueStatus.Packet&&at is null,"old generation receipt denied");
  Interlocked.Exchange(ref now,200);await Queue(second,1);
  check(connection.TakeIncoming(out _,out _,oldLease.Generation)==ReceiveQueueStatus.OwnerChanged,"old reader cannot steal current packet");
  check(connection.Incoming.Count==1,"old reader leaves current queue untouched");
  check(connection.TakeIncoming(out var actual,out at,currentLease.Generation)==ReceiveQueueStatus.Packet&&at==200,"complete current packet timestamp exact clock domain");
  connection.Incoming.Enqueue(actual!);
  check(connection.TakeIncoming(out _,out at,currentLease.Generation)==ReceiveQueueStatus.Packet&&at is null,"consumed receipt cannot be replayed");
  var keepalive=new ConnectionKeepalive();keepalive.Update(0,3,4,true);
  var pending=keepalive.Update(1000,3,4,true)!;
  check(keepalive.CanDrainTimelyPrefix(2000,3,4),"first budget prefix boundary");
  check(keepalive.CanDrainTimelyPrefix(2000,3,4)&&keepalive.Pending==pending&&keepalive.Attempts==1&&keepalive.AckCount==0,"resumed budget prefix does not ack or extend");
  check(!keepalive.CanDrainTimelyPrefix(2000,2,4)&&!keepalive.CanDrainTimelyPrefix(2000,3,5),"prefix exact connection and authentication");
  check(!keepalive.CanDrainTimelyPrefix(null,3,4)&&!keepalive.CanDrainTimelyPrefix(999,3,4)&&!keepalive.CanDrainTimelyPrefix(11000,3,4),"prefix absent preprobe and exact cutoff refused");
  keepalive.Update(11000,3,4,true);
  check(keepalive.Failure=="keepalive_ack_timeout"&&!keepalive.CanDrainTimelyPrefix(2000,3,4),"timely traffic cannot indefinitely extend pending");
  keepalive.HandleDecoded(Op.Pong,new(){RequestId=pending.RequestId,RequestOpcode=Op.Ping,Success=true},2000,3,4);
  check(keepalive.Failure=="keepalive_ack_timeout"&&keepalive.AckCount==0,"expired owner cannot be revived even by old timely receipt");
 }
}
