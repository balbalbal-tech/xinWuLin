using System.Collections.Concurrent;
using System.Diagnostics;
// Test owner dispatcher. It is neither a Godot loop nor a network receive queue.
internal sealed class FlowPump:SynchronizationContext,IDisposable
{
 private readonly ConcurrentQueue<(SendOrPostCallback Callback,object? State)> queue=new();
 private readonly AutoResetEvent wake=new(false);private readonly SynchronizationContext? prior=Current;
 private readonly int owner=Environment.CurrentManagedThreadId;private int outstanding;
 internal readonly List<Exception> Errors=[];internal int Started,Completed;
 internal FlowPump()=>SetSynchronizationContext(this);
 public override void OperationStarted(){Interlocked.Increment(ref outstanding);Started++;}
 public override void OperationCompleted(){Interlocked.Decrement(ref outstanding);Completed++;wake.Set();}
 public override void Post(SendOrPostCallback cb,object? state){queue.Enqueue((cb,state));wake.Set();}
 internal void DrainUntil(Func<bool> done)
 {
  var timer=Stopwatch.StartNew();
  while(!done()||!queue.IsEmpty)
  {
   if(Environment.CurrentManagedThreadId!=owner)throw new InvalidDataException("fixture_wrong_thread");
   if(queue.TryDequeue(out var item)){try{item.Callback(item.State);}catch(Exception e){Errors.Add(e);}}else wake.WaitOne(10);
   if(timer.ElapsedMilliseconds>=2000)throw new TimeoutException("fixture_flow_not_completed");
  }
 }
 internal void DrainAll(Jianxia2.Client.Business.NewConfiguredWorldMain c)=>DrainUntil(()=>c.Callbacks==0&&Volatile.Read(ref outstanding)==0);
 public void Dispose()
 {
  if(outstanding!=0||!queue.IsEmpty||Started!=Completed)throw new InvalidDataException("fixture_pending_async_void");
  SetSynchronizationContext(prior);wake.Dispose();
 }
}
