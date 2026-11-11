using System.Collections.Concurrent;
using System.Diagnostics;
// Single-owner test dispatcher, not Godot. Tracks the exact async-void contract.
internal sealed class VoidPump:SynchronizationContext,IDisposable
{
 private readonly ConcurrentQueue<(SendOrPostCallback Callback,object? State)> queue=new();
 private readonly AutoResetEvent wake=new(false);private readonly SynchronizationContext? prior=Current;
 private readonly int owner=Environment.CurrentManagedThreadId;private int outstanding;
 internal readonly List<Exception> Errors=[];internal int Started,Completed,Posts;
 internal int Outstanding=>Volatile.Read(ref outstanding);
 internal VoidPump()=>SetSynchronizationContext(this);
 public override void OperationStarted(){Interlocked.Increment(ref outstanding);Started++;}
 public override void OperationCompleted(){Interlocked.Decrement(ref outstanding);Completed++;wake.Set();}
 public override void Post(SendOrPostCallback callback,object? state){Interlocked.Increment(ref Posts);queue.Enqueue((callback,state));wake.Set();}
 internal void DrainTo(int expected=0)
 {
  var timer=Stopwatch.StartNew();
  while(Outstanding>expected||!queue.IsEmpty)
  {
   if(Environment.CurrentManagedThreadId!=owner)throw new InvalidDataException("fixture_wrong_owner_thread");
   if(queue.TryDequeue(out var item)){try{item.Callback(item.State);}catch(Exception e){Errors.Add(e);}}else wake.WaitOne(10);
   if(timer.ElapsedMilliseconds>=2000)throw new TimeoutException("fixture_async_void_not_completed");
  }
  if(Outstanding!=expected)throw new InvalidDataException("fixture_async_void_count");
 }
 public void Dispose()
 {
  if(Outstanding!=0||!queue.IsEmpty||Started!=Completed)throw new InvalidDataException("fixture_leftover_async_void");
  SetSynchronizationContext(prior);wake.Dispose();
 }
}
