using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Text.Json;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using Jianxia2.Shared.SourceWorld;

internal static class Program
{
 private static int checks;
 private static readonly List<object> transportEvidence=new();
 private static void RecordTransport(string caseKey,GameConnection connection,string? exceptionType=null)=>transportEvidence.Add(new{caseKey,exceptionType,connected=connection.Connected,closeReason=connection.CloseReason,lastSent=connection.LastSentMs,notices=connection.Notices.ToArray(),incoming=connection.Incoming.Count});
 private static void Check(bool ok,string name){checks++;if(!ok)throw new InvalidOperationException(name);}
 private static SourceMovementDiagnosticEvent Entry(int number=1)=>new(){Side=SourceMovementDiagnosticSide.Client,Kind=SourceMovementDiagnosticKind.Queued,TransportOrdinal=1,CommandOrdinal=number,ScopeEpoch=3,MapId=8,Opcode=47,SpeedEpoch=1,PointCount=1,Reported=new(-1.234567,23.456789),Target=new(71.304,4.7065)};
 public static async Task<int> Main(string[] args)
 {
  bool enabled=args.Contains("on");Check(SourceMovementDiagnostics.Enabled(true)==enabled,"explicit env gate");Check(!SourceMovementDiagnostics.Enabled(false),"non-source gate");
  var lazy=typeof(SourceMovementDiagnostics).GetField("Buffer",BindingFlags.Static|BindingFlags.NonPublic)!.GetValue(null)!;
  Check(!(bool)lazy.GetType().GetProperty("IsValueCreated")!.GetValue(lazy)!,"no writer created by gate");
  SourceMovementDiagnostics.Emit(false,Entry());Check(!(bool)lazy.GetType().GetProperty("IsValueCreated")!.GetValue(lazy)!,"non-source no writer");
  if(!enabled){SourceMovementDiagnostics.Emit(true,Entry());Check(!(bool)lazy.GetType().GetProperty("IsValueCreated")!.GetValue(lazy)!,"disabled no sink/task");}
  Check(typeof(SourceMovementDiagnosticEvent).GetProperties().All(p=>p.PropertyType!=typeof(string)),"no arbitrary string fields");
  await BufferChecks();await TransportChecks();
#if CANDIDATE
  await FacadeBoundaryChecks(enabled);
#endif
  // These two well-known diagnostic lines exercise opt-in production dispatch;
  // the outer runner checks byte whitelist and disabled absence independently.
  if(enabled){SourceMovementDiagnostics.Emit(true,Entry() with{Kind=SourceMovementDiagnosticKind.MapBegin,Opcode=0});SourceMovementDiagnostics.Emit(true,Entry() with{Kind=SourceMovementDiagnosticKind.MapRetired,Opcode=0});var buffer=(SourceMovementDiagnosticBuffer)lazy.GetType().GetProperty("Value")!.GetValue(lazy)!;await buffer.CompleteForTestAsync();}
  Console.WriteLine(JsonSerializer.Serialize(new{status="PASS",checks,enabled,transportEvidence,coverage="real GameConnection TCP and source-linked bounded diagnostic buffer; not full Client/Host or normal gameplay"}));return 0;
 }
 private static async Task BufferChecks()
 {
  using var output=new MemoryStream();var b=new SourceMovementDiagnosticBuffer(output);
  Check(b.TryPublish(Entry()),"valid entry");
  foreach(var bad in new[]{Entry() with{Side=(SourceMovementDiagnosticSide)999},Entry() with{Kind=(SourceMovementDiagnosticKind)999},Entry() with{Reason=(SourceMovementDiagnosticReason)999},Entry() with{MapId=99},Entry() with{Opcode=82},Entry() with{TransportOrdinal=-1},Entry() with{CommandOrdinal=-1},Entry() with{ScopeEpoch=-1},Entry() with{Frame=-1},Entry() with{PointCount=4097},Entry() with{Reported=new(double.NaN,0)},Entry() with{Target=new(0,double.PositiveInfinity)},Entry() with{Authority=new(100001,0)}})Check(!b.TryPublish(bad),"domain fail closed");
  await b.CompleteForTestAsync();var bytes=output.ToArray();Check(b.Statistics.Events==1&&b.Statistics.Bytes==bytes.Length,"UTF8 bytes include prefix newline");Check(bytes[^1]==10,"newline accounted");
  using(var doc=JsonDocument.Parse(Encoding.UTF8.GetString(bytes)["SOURCE_MOVE_DIAG ".Length..]))
  {var root=doc.RootElement;Check(root.GetProperty("Reported").GetProperty("X").GetDouble()==-1.234,"negative truncation");Check(root.GetProperty("Reported").GetProperty("Z").GetDouble()==23.456,"positive truncation");Check(root.GetProperty("Target").GetProperty("Z").GetDouble()==4.706,"target precision");Check(root.GetProperty("Kind").GetString()=="Queued","fixed enum label");Check(root.GetProperty("UnixMilliseconds").GetInt64()>0,"UTC numeric");}
  Check(!b.TryPublish(Entry()),"closed queue rejects");
  using var limitedOut=new MemoryStream();var limited=new SourceMovementDiagnosticBuffer(limitedOut,maximumBytes:bytes.Length+32);
  Check(limited.TryPublish(Entry()),"bounded byte budget first fits");Check(!limited.TryPublish(Entry()),"one extra line exceeds bytes");await limited.CompleteForTestAsync();Check(limited.Statistics.Bytes==limitedOut.Length&&limitedOut.Length<=bytes.Length+32,"byte cap proof");
  using var concurrentOut=new CountingStream();var concurrent=new SourceMovementDiagnosticBuffer(concurrentOut);
  for(int round=0;round<8;round++)
  {
   Parallel.For(0,64,i=>CheckConcurrentPublish(concurrent,Entry(round*64+i)));
   await concurrentOut.WaitForCount((round+1)*64).WaitAsync(TimeSpan.FromSeconds(3));
  }
  Check(concurrent.Statistics.Events==512,"concurrent exact512 reached");
  Check(!concurrent.TryPublish(Entry(513)),"event513 refused");
  var rejections=new bool[64];Parallel.For(0,64,i=>rejections[i]=!concurrent.TryPublish(Entry(514+i)));Check(rejections.All(x=>x),"concurrent over-cap all refused");
  await concurrent.CompleteForTestAsync();
  Check(concurrent.Statistics.Events==512,"concurrent cap stays exactly512");Check(concurrent.Statistics.Bytes==concurrentOut.Length&&concurrentOut.Length<=1024*1024,"concurrent bytes closed");Check(Encoding.UTF8.GetString(concurrentOut.ToArray()).Count(c=>c=='\n')==concurrent.Statistics.Events,"whole lines concurrency");
  var blockedOut=new ControlledStream();var blocked=new SourceMovementDiagnosticBuffer(blockedOut);Check(blocked.TryPublish(Entry()),"blocked first accepted");await blockedOut.Started.Task.WaitAsync(TimeSpan.FromSeconds(3));
  var producer=Task.Run(()=>{for(int i=0;i<6000;i++)blocked.TryPublish(Entry(i));});await producer.WaitAsync(TimeSpan.FromSeconds(3));Check(blocked.Statistics.Events<=129,"bounded nonblocking backlog");blockedOut.Release.TrySetResult();await blocked.CompleteForTestAsync();
  var faulty=new SourceMovementDiagnosticBuffer(new ControlledStream(fail:true));Check(faulty.TryPublish(Entry()),"failure occurs in writer not producer");await faulty.CompleteForTestAsync();Check(faulty.Statistics.Failed,"sink failure recorded");Check(!faulty.TryPublish(Entry()),"failed sink drops");
 }
 private static void CheckConcurrentPublish(SourceMovementDiagnosticBuffer buffer,SourceMovementDiagnosticEvent value)
 {if(!buffer.TryPublish(value))throw new InvalidOperationException("bounded concurrent batch unexpectedly dropped");}
 private static async Task TransportChecks()
 {
  using(var absent=new GameConnection())
  {
#if CANDIDATE
   GameConnection.BinaryWriteOutcome? outcome=null;await absent.SendPacketObservedAsync(new(47,new byte[]{1}),default,o=>outcome=o);Check(outcome==GameConnection.BinaryWriteOutcome.NotConnected,"no socket not success");
#endif
   await absent.SendPacketAsync(new(47,new byte[]{1}));Check(!absent.Connected&&absent.LastSentMs==-1&&absent.CloseReason=="not_connected","absent unchanged");RecordTransport("absent",absent);
  }
  var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
  try
  {
   using var connection=new GameConnection(()=>1234);var accept=listener.AcceptTcpClientAsync();Check(await connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"TCP connected");using var remote=await accept;
   using(var cancelled=new CancellationTokenSource())
   {
    cancelled.Cancel();
#if CANDIDATE
    GameConnection.BinaryWriteOutcome? cancelledOutcome=null;await connection.SendPacketObservedAsync(new(47,new byte[]{255}),cancelled.Token,o=>cancelledOutcome=o);Check(cancelledOutcome==GameConnection.BinaryWriteOutcome.CancelledBeforeWrite,"cancel not success");
#else
    await connection.SendPacketAsync(new(47,new byte[]{255}),cancelled.Token);
#endif
    Check(connection.Connected&&connection.LastSentMs==-1,"cancel preserves connection and clock");Check(!remote.GetStream().DataAvailable,"cancel sends no bytes");RecordTransport("scope-cancel",connection);
   }
   for(byte i=0;i<12;i++)
   {
    byte[] payload={i,2,3};
#if CANDIDATE
    GameConnection.BinaryWriteOutcome? outcome=null;await connection.SendPacketObservedAsync(new(47,payload),default,o=>outcome=o);Check(outcome==GameConnection.BinaryWriteOutcome.SocketWriteCompleted,"write completed exact boundary");
#else
    await connection.SendPacketAsync(new(47,payload));
#endif
    using var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3));var packet=await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token);Check(packet is{Opcode:47}&&packet.Payload.SequenceEqual(payload),"exact ordered framed payload");
   }
   Check(connection.LastSentMs==1234&&connection.Connected,"successful writes original state");
#if CANDIDATE
   await connection.SendPacketObservedAsync(new(49,new byte[]{7}),default,_=>throw new Exception("observer-private-sentinel"));
#else
   await connection.SendPacketAsync(new(49,new byte[]{7}));
#endif
   using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3)))Check((await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token)) is{Opcode:49},"observer failure does not suppress send");Check(connection.Connected&&connection.CloseReason=="connected","observer failure preserves lifecycle");RecordTransport("ordered-writes-and-observer-failure",connection);
   var gate=(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(connection)!;
   await gate.WaitAsync();using var waiting=new CancellationTokenSource();
#if CANDIDATE
   GameConnection.BinaryWriteOutcome? waitingOutcome=null;var pending=connection.SendPacketObservedAsync(new(47,new byte[]{99}),waiting.Token,o=>waitingOutcome=o);
#else
   var pending=connection.SendPacketAsync(new(47,new byte[]{99}),waiting.Token);
#endif
   waiting.Cancel();await pending.WaitAsync(TimeSpan.FromSeconds(3));gate.Release();Check(connection.Connected&&!remote.GetStream().DataAvailable,"waiting cancel no lifecycle mutation");RecordTransport("writer-wait-cancel",connection);
#if CANDIDATE
   Check(waitingOutcome==GameConnection.BinaryWriteOutcome.CancelledBeforeWrite,"waiting observed cancelled");
#endif
   var socket=(TcpClient)typeof(GameConnection).GetField("_client",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(connection)!;
   // Explicit IO fault seam: real connected TCP and the real production writer,
   // but this replacement NetworkStream deterministically throws from WriteAsync.
   // This is NOT a claim that a real peer RST was exercised.
   var streamField=typeof(TcpClient).GetFields(BindingFlags.Instance|BindingFlags.NonPublic).Single(f=>f.FieldType==typeof(NetworkStream));
   var originalStream=(NetworkStream)streamField.GetValue(socket)!;
   using var faultStream=new WriteFailureStream(socket.Client);streamField.SetValue(socket,faultStream);
#if CANDIDATE
   GameConnection.BinaryWriteOutcome? failedOutcome=null;await connection.SendPacketObservedAsync(new(47,new byte[]{9}),default,o=>{failedOutcome=o;throw new Exception("observer-private-sentinel");});Check(failedOutcome==GameConnection.BinaryWriteOutcome.WriteFailed,"IO failure never success");
#else
   await connection.SendPacketAsync(new(47,new byte[]{9}));
#endif
   Check(!connection.Connected&&connection.CloseReason=="binary_send_io_error","IO failure preserves original close code");Check(connection.Notices.Count==1,"one original failure notice");RecordTransport("explicit-stream-io-fault",connection);originalStream.Dispose();
   // Preserve the run1 observation, do not change the production catch domain:
   // Shutdown(Send) can fail in TcpClient.GetStream BEFORE WriteAsync is reached.
   using var disconnected=new GameConnection(()=>1234);var acceptAgain=listener.AcceptTcpClientAsync();Check(await disconnected.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"nonconnected-case setup");using var remoteAgain=await acceptAgain;
   var rawClient=(TcpClient)typeof(GameConnection).GetField("_client",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(disconnected)!;rawClient.Client.Shutdown(SocketShutdown.Send);
   string? originalFailureType=null;
#if CANDIDATE
   GameConnection.BinaryWriteOutcome? unexpectedOutcome=null;
#endif
   try
   {
#if CANDIDATE
    await disconnected.SendPacketObservedAsync(new(47,new byte[]{9}),default,o=>unexpectedOutcome=o);
#else
    await disconnected.SendPacketAsync(new(47,new byte[]{9}));
#endif
   }
   catch(InvalidOperationException error){originalFailureType=error.GetType().FullName;}
   Check(originalFailureType==typeof(InvalidOperationException).FullName,"original nonconnected GetStream InvalidOperationException preserved");
   Check(!disconnected.Connected&&disconnected.CloseReason=="connected"&&disconnected.Notices.Count==0&&disconnected.LastSentMs==-1,"original uncaught-failure state unchanged");RecordTransport("artificial-shutdown-getstream",disconnected,originalFailureType);
#if CANDIDATE
   Check(unexpectedOutcome is null,"uncaught pre-write exception never marked complete");
#endif
  }
  finally{listener.Stop();}
 }
#if CANDIDATE
 private static async Task FacadeBoundaryChecks(bool enabled)
 {
  var listener=new TcpListener(IPAddress.Loopback,0);listener.Start();
  try
  {
   using var connection=new GameConnection();var accepting=listener.AcceptTcpClientAsync();Check(await connection.ConnectAsync("127.0.0.1",((IPEndPoint)listener.LocalEndpoint).Port),"facade boundary TCP");using var remote=await accepting;
   var facade=new Jianxia2.Client.Networking.MobileBootstrap.MobileBootstrapClient(connection);
   var gate=(SemaphoreSlim)typeof(GameConnection).GetField("_sendLock",BindingFlags.Instance|BindingFlags.NonPublic)!.GetValue(connection)!;
   var walk=Jianxia2.MobileWorldProtocol.MobileWorldCodec.EncodeWalkRequest(new(1,new(43.047935f,0,50.666992f),new(0,0,1),new(71.304f,0,4.7065f),0,0,Array.Empty<Jianxia2.MobileWorldProtocol.Vector3f>()));
   await gate.WaitAsync();var old=facade.QueueForTest(walk);
   facade.ScopeEpoch=12;facade.EnteredMap=new(default,Jianxia2.MobileWorldProtocol.InstGuid.Create(0,25,0),default,default);gate.Release();await old;
   using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3)))Check((await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token)) is{Opcode:47},"captured scope send survives current scope property change");
   // Only the real production movement cancellation token controls the queued
   // transport. This fixture does not claim a real map lifecycle transition.
   await gate.WaitAsync();var stop=Jianxia2.MobileWorldProtocol.MobileWorldCodec.EncodeStopRequest(new(1,new(43,0,50),new(0,0,1),false));var cancelled=facade.QueueForTest(stop);facade.RetireForTest();await cancelled.WaitAsync(TimeSpan.FromSeconds(3));gate.Release();
   Check(connection.Connected&&!remote.GetStream().DataAvailable,"facade queued old token sends nothing");
   var next1=facade.QueueForTest(walk);var next2=facade.QueueForTest(stop);await Task.WhenAll(next1,next2);
   using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3))){Check((await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token)) is{Opcode:47},"facade actual FIFO first");Check((await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token)) is{Opcode:49},"facade actual FIFO second");}
   Check(facade.DiagnosticCounterForTest==(enabled?4:0),"disabled facade has zero diagnostic state increments");
   var chained=new Jianxia2.Client.Networking.MobileBootstrap.MobileBootstrapClient(connection);
   long lastSent=connection.LastSentMs;int notices=connection.Notices.Count,incoming=connection.Incoming.Count;
   await gate.WaitAsync();var first=chained.QueueForTest(walk);Check(!first.IsCompleted,"writer latch keeps first movementTail unfinished");
   var second=chained.QueueForTest(stop);Check(!second.IsCompleted,"second awaits unfinished prior movementTail");
   chained.RetireForTest();await Task.WhenAll(first,second).WaitAsync(TimeSpan.FromSeconds(3));
   Check(first.IsCompletedSuccessfully&&second.IsCompletedSuccessfully,"retired FIFO tasks complete harmlessly");
   Check(!remote.GetStream().DataAvailable&&connection.LastSentMs==lastSent,"two retired FIFO commands wrote zero bytes");
   Check(connection.Connected&&connection.CloseReason=="connected"&&connection.Notices.Count==notices&&connection.Incoming.Count==incoming,"retired FIFO leaves connection close queues unchanged");
   gate.Release();Check(gate.CurrentCount==1,"writer lock not leaked by retirement");
   Check(chained.DiagnosticCounterForTest==(enabled?2:0),"retired FIFO disabled diagnostic state stays zero");
   await chained.QueueForTest(walk);
   using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(3)))Check((await FrameCodec.ReadAsync(remote.GetStream(),timeout.Token)) is{Opcode:47},"same live connection sends fresh command after retirement");
  }
  finally{listener.Stop();}
 }
#endif
 private sealed class WriteFailureStream(Socket socket):NetworkStream(socket,ownsSocket:true)
 {
  public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default)
      =>ValueTask.FromException(new IOException("stream-private-sentinel"));
 }
 private sealed class CountingStream:MemoryStream
 {
  private readonly object _gate=new();private int _written;
  private readonly Dictionary<int,TaskCompletionSource> _waiters=new();
  internal Task WaitForCount(int count)
  {lock(_gate){if(_written>=count)return Task.CompletedTask;if(!_waiters.TryGetValue(count,out var waiter))_waiters[count]=waiter=new(TaskCreationOptions.RunContinuationsAsynchronously);return waiter.Task;}}
  public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default)
  {
   await base.WriteAsync(buffer,cancellationToken);
   lock(_gate){_written++;foreach(var count in _waiters.Keys.Where(x=>x<=_written).ToArray()){_waiters[count].TrySetResult();_waiters.Remove(count);}}
  }
 }
 private sealed class ControlledStream(bool fail=false):Stream
 {
  internal readonly TaskCompletionSource Started=new(TaskCreationOptions.RunContinuationsAsynchronously),Release=new(TaskCreationOptions.RunContinuationsAsynchronously);
  public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken cancellationToken=default){Started.TrySetResult();if(fail)throw new IOException("sink-private-sentinel");await Release.Task;}
  public override bool CanRead=>false;public override bool CanSeek=>false;public override bool CanWrite=>true;public override long Length=>0;public override long Position{get=>0;set=>throw new NotSupportedException();}
  public override void Flush(){}public override Task FlushAsync(CancellationToken cancellationToken)=>Task.CompletedTask;
  public override int Read(byte[] buffer,int offset,int count)=>throw new NotSupportedException();public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();public override void SetLength(long value)=>throw new NotSupportedException();public override void Write(byte[] buffer,int offset,int count)=>throw new NotSupportedException();
 }
}
