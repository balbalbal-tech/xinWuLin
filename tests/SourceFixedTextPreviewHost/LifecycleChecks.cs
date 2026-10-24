using Jianxia2.BusinessHost;using Jianxia2.Client.Networking.MobileBootstrap;
static class LifecycleChecks
{
 internal static void Facade(Action<bool,string> check)
 {
  using(var facade=new MobileBootstrapClient())
  {
   var pair=BoundedDuplex.Pair();facade.AttachOwnedStream(pair.A);long generation=facade.ConnectionGeneration;
   try{facade.AttachOwnedStream(pair.A);throw new Exception("duplicate facade accepted");}catch(InvalidOperationException){check(facade.ConnectionGeneration==generation&&facade.Connection.Connected,"duplicate facade preserves current lifecycle");}
   facade.Dispose();var refused=BoundedDuplex.Pair();try{facade.AttachOwnedStream(refused.A);throw new Exception("disposed facade accepted");}catch(ObjectDisposedException){check(refused.A.Closed&&!facade.Connection.Connected,"disposed facade rejects and closes transferred transport");}pair.B.Dispose();refused.B.Dispose();
  }
  MobileBootstrapClient? reentrant=null;bool armed=false;
  reentrant=new MobileBootstrapClient(monotonicMilliseconds:()=>{if(armed){armed=false;reentrant!.Dispose();}return Environment.TickCount64;});
  var closing=BoundedDuplex.Pair();armed=true;
  try{reentrant.AttachOwnedStream(closing.A);throw new Exception("reentrant disposed completion accepted");}catch(ObjectDisposedException){check(!reentrant.Connection.Connected&&closing.A.Closed,"clock callback disposal cannot publish successful connection");}finally{reentrant.Dispose();closing.B.Dispose();}
  using(var facade=new MobileBootstrapClient())
  {
   var pair=BoundedDuplex.Pair();var replacement=BoundedDuplex.Pair();bool rejected=false;
   var wrapped=new ClosingActionStream(pair.A,()=>{try{facade.AttachOwnedStream(replacement.A);}catch(ObjectDisposedException){rejected=true;}});
   facade.AttachOwnedStream(wrapped);facade.Dispose();check(rejected&&replacement.A.Closed&&!facade.Connection.Connected,"Dispose callback cannot attach a new facade owner");pair.B.Dispose();replacement.B.Dispose();
  }
 }
 internal static void LateRead(Action<bool,string> check)
 {
  var prior=SynchronizationContext.Current;var held=new HeldContext();SynchronizationContext.SetSynchronizationContext(held);
  var facade=new MobileBootstrapClient();var old=BoundedDuplex.Pair();var replacement=BoundedDuplex.Pair();
  try
  {
   facade.AttachOwnedStream(old.A);
   old.B.WriteAsync(Jianxia2.Shared.FrameCodec.Encode(Jianxia2.Shared.Op.Pong,Jianxia2.Shared.WireJson.Encode(new Jianxia2.Shared.EmptyRequest{RequestId="retired-packet"}))).AsTask().GetAwaiter().GetResult();
   long until=Environment.TickCount64+2000;while(held.Pending==0&&Environment.TickCount64<until)Thread.Sleep(1);
   check(held.Pending>0,"old real read completion is deliberately held");
   long oldGeneration=facade.Connection.CaptureReceiveLease().Generation;facade.AttachOwnedStream(replacement.A);
   for(int i=0;i<30;i++){held.Drain();Thread.Sleep(1);}
   check(facade.Connection.Connected&&!replacement.A.Closed&&facade.Connection.Incoming.IsEmpty,"late old framed packet cannot contaminate replacement");
   check(facade.Connection.TakeIncoming(out _,(int)oldGeneration)==Jianxia2.Client.Networking.ReceiveQueueStatus.OwnerChanged,"late old lease remains revoked");
  }
  finally{facade.Dispose();old.B.Dispose();replacement.B.Dispose();held.Drain();SynchronizationContext.SetSynchronizationContext(prior);}
 }
 internal static void LateConnect(Action<bool,string> check)
 {
  var prior=SynchronizationContext.Current;var held=new HeldContext();SynchronizationContext.SetSynchronizationContext(held);
  using var facade=new MobileBootstrapClient();var replacement=BoundedDuplex.Pair();
  try
  {
   // Root-approved one bounded localhost:0 failure probe; no listener, credentials or port scan.
   Task<bool> old=facade.ConnectAsync("127.0.0.1",0);bool wasPending=!old.IsCompleted;
   facade.AttachOwnedStream(replacement.A);long generation=facade.ConnectionGeneration;
   long until=Environment.TickCount64+3000;while(!old.IsCompleted&&Environment.TickCount64<until){held.Drain();Thread.Sleep(1);}held.Drain();
   check(old.IsCompleted&&!old.GetAwaiter().GetResult()&&facade.Connection.Connected&&facade.ConnectionGeneration==generation,"old TCP failure cannot close replacement Stream owner");
   Console.WriteLine("LATE_CONNECT_COVERED "+wasPending);
  }
  finally{facade.Dispose();replacement.B.Dispose();held.Drain();SynchronizationContext.SetSynchronizationContext(prior);}
 }
 internal static void CoreFailure(BusinessServerOptions options,Action<bool,string> check)
 {
  var clock=new TestClock();using var scope=BusinessServer.CreateUninitialized(options,clock);var host=scope.Initialize();
  try
  {
   clock.FailTimestamp=true;
   try{host.InitializeMobileCoreForOfflineTransportTest();throw new Exception("fault injection missed");}catch(InvalidOperationException error)when(error.Message=="test_clock_init_fault"){check(true,"actual Core.Init clock failure surfaces");}
   clock.FailTimestamp=false;
   try{host.PollMobileBootstrapOnce();throw new Exception("faulted poll accepted");}catch(InvalidOperationException error)when(error.Message=="offline_mobile_core_faulted"){check(true,"faulted Core cannot consume queued messages");}
   try{host.InitializeMobileCoreForOfflineTransportTest();throw new Exception("faulted reinit accepted");}catch(InvalidOperationException error)when(error.Message=="offline_mobile_core_scope"){check(true,"faulted Core cannot retry Init");}
   try{host.StartAsync().GetAwaiter().GetResult();throw new Exception("faulted listener accepted");}catch(InvalidOperationException error)when(error.Message=="business_initialization_incomplete"){check(host.Port==0,"faulted Core cannot start listener");}
   var refused=BoundedDuplex.Pair();host.AttachOwnedStreamAsync(refused.A).GetAwaiter().GetResult();check(refused.A.Closed,"faulted Core refuses new transport ownership");refused.B.Dispose();
  }
  finally{clock.FailTimestamp=false;host.DisposeAsync().AsTask().GetAwaiter().GetResult();}
  check(true,"faulted Core resource cleanup completes");
 }
}
sealed class ClosingActionStream(Stream inner,Action closing) : Stream
{
 int closed;
 public override bool CanRead=>inner.CanRead;public override bool CanWrite=>inner.CanWrite;public override bool CanSeek=>false;
 public override long Length=>throw new NotSupportedException();public override long Position{get=>throw new NotSupportedException();set=>throw new NotSupportedException();}
 public override ValueTask<int> ReadAsync(Memory<byte> buffer,CancellationToken token=default)=>inner.ReadAsync(buffer,token);
 public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer,CancellationToken token=default)=>inner.WriteAsync(buffer,token);
 protected override void Dispose(bool disposing){if(Interlocked.Exchange(ref closed,1)==0)try{closing();}finally{inner.Dispose();}base.Dispose(disposing);}
 public override int Read(byte[] buffer,int offset,int count)=>inner.Read(buffer,offset,count);public override void Write(byte[] buffer,int offset,int count)=>inner.Write(buffer,offset,count);public override void Flush()=>inner.Flush();public override long Seek(long offset,SeekOrigin origin)=>throw new NotSupportedException();public override void SetLength(long value)=>throw new NotSupportedException();
}

sealed class HeldContext : SynchronizationContext
{
 readonly System.Collections.Concurrent.ConcurrentQueue<(SendOrPostCallback Callback,object? State)> queue=new();
 public int Pending=>queue.Count;
 public override void Post(SendOrPostCallback callback,object? state)=>queue.Enqueue((callback,state));
 public void Drain(){while(queue.TryDequeue(out var item))item.Callback(item.State);}
}
