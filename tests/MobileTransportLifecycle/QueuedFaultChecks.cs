using System.Net.Sockets;
using System.Reflection;
using System.Threading.Tasks.Sources;
using Jianxia2.Client.Networking;
using Jianxia2.Shared;
using static Test;

internal static class QueuedFaultChecks
{
 internal static void Run(bool expectReleaseRace=false)
 {
  foreach(string firstKind in new[]{"binary","json","path"})
  foreach(string nextKind in new[]{"binary","json","path"})
  {
   if(firstKind=="path"&&nextKind=="path")continue; // path tail itself orders this pair
   using var pair=new Pair();using var scope=new CancellationTokenSource();using var fault=QueuedFaultStream.Install(pair.Connection);
   var first=Send(pair.Connection,firstKind,scope.Token);fault.Source.Registered.Wait(TimeSpan.FromSeconds(5));
   var pending=Send(pair.Connection,nextKind,CancellationToken.None);
   var sendGate=SendGate(pair.Connection);
   // Pin the actual .NET8 waiter before faulting. Its grant state is the decisive
   // invariant, not absence of bytes during an arbitrary sleep window.
   var waiter=(Task?)typeof(SemaphoreSlim).GetField("m_asyncHead",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(sendGate);
   Check(waiter is not null&&!waiter.IsCompleted,"second shared writer is actually queued "+firstKind+"/"+nextKind);
   object lifecycle=typeof(GameConnection).GetField("_lifecycleGate",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(pair.Connection)!;
   bool grantedBeforeClose=false;Exception? completionError=null;
   var completionThread=new Thread(()=>{try{fault.Source.CompleteFault();}catch(Exception error){completionError=error;}});
   Monitor.Enter(lifecycle);
   try
   {
    scope.Cancel();completionThread.Start();
    Check(fault.Source.Throwing.Wait(TimeSpan.FromSeconds(5)),"fault continuation reaches synchronous writer failure");
    // The controlled ValueTask invokes the writer continuation on this exact
    // dedicated thread. After Throwing, its only blocking operation is the
    // deliberately held lifecycle monitor in CloseGeneration.
    Until(()=>(completionThread.ThreadState&ThreadState.WaitSleepJoin)!=0);
    grantedBeforeClose=waiter!.IsCompleted;
    if(grantedBeforeClose)Check(fault.SecondWritten.Wait(TimeSpan.FromSeconds(5)),"old code actually writes queued frame before close");
   }
   finally{Monitor.Exit(lifecycle);}
   Check(completionThread.Join(TimeSpan.FromSeconds(5))&&completionError is null,"fault continuation completes after close fence");
   Task.WhenAll(first,pending).GetAwaiter().GetResult();
   byte[] bytes=pair.ReadToClose();
   if(expectReleaseRace)
   {
    Check(grantedBeforeClose&&bytes.Length>2,"release-before-close reproduced with prequeued "+firstKind+"/"+nextKind);
   }
   else
   {
    Check(!grantedBeforeClose,"failed writer closes before granting queued "+firstKind+"/"+nextKind);
    Check(bytes.Length==2&&!pair.Connection.Connected,"no queued binary/JSON/path bytes follow failed frame prefix");
   }
  }
 }
 private static Task Send(GameConnection c,string kind,CancellationToken scope)=>kind switch
 {
  "binary"=>c.SendPacketAsync(new(47,[1,2,3]),scope),
  "json"=>c.SendAsync(Op.Ping,new EmptyRequest{RequestId=new string('a',32)}),
  "path"=>c.SendPathAsync(new PathHeartbeat{Version=1,RequestId=new string('b',32),Binding=new(){CharacterId=1,Generation=1,Session=new string('c',32),WorldEpoch=new string('d',32),GsMap=100,ClientMap=10025,Coordinates=PathMovementLimits.Coordinates,NavigationSemantics=new string('e',64)},LastAcknowledgedServerSequence=0,LastInputSequence=0}),
  _=>throw new ArgumentException(kind)
 };
 private sealed class QueuedFaultStream:NetworkStream
 {
  internal readonly ControlledFault Source=new();internal readonly ManualResetEventSlim SecondWritten=new();private int calls;
  private QueuedFaultStream(Socket socket):base(socket,ownsSocket:true){}
  internal static QueuedFaultStream Install(GameConnection connection)
  {
   var tcp=(TcpClient)typeof(GameConnection).GetField("_client",BindingFlags.NonPublic|BindingFlags.Instance)!.GetValue(connection)!;
   var field=typeof(TcpClient).GetFields(BindingFlags.NonPublic|BindingFlags.Instance).Single(x=>x.FieldType==typeof(NetworkStream));
   var replacement=new QueuedFaultStream(tcp.Client);field.SetValue(tcp,replacement);return replacement;
  }
  public override ValueTask WriteAsync(ReadOnlyMemory<byte> bytes,CancellationToken token=default)
  {
   if(Interlocked.Increment(ref calls)==1){base.Write(bytes.Span[..2]);return new ValueTask(Source,0);}
   base.Write(bytes.Span);SecondWritten.Set();return ValueTask.CompletedTask;
  }
 }
 // No production injection surface. This test-only ValueTask source makes the
 // failing writer continuation synchronous and observable on a dedicated thread.
 private sealed class ControlledFault:IValueTaskSource
 {
  private Action<object?>? continuation;private object? state;private bool faulted;
  internal readonly ManualResetEventSlim Registered=new(),Throwing=new();
  public ValueTaskSourceStatus GetStatus(short token)=>faulted?ValueTaskSourceStatus.Faulted:ValueTaskSourceStatus.Pending;
  public void OnCompleted(Action<object?> callback,object? value,short token,ValueTaskSourceOnCompletedFlags flags){continuation=callback;state=value;Registered.Set();}
  public void GetResult(short token){Throwing.Set();throw new IOException("deterministic_queued_writer_fault");}
  internal void CompleteFault(){if(!Registered.Wait(TimeSpan.FromSeconds(5)))throw new TimeoutException("not registered");faulted=true;continuation!(state);}
 }
}
