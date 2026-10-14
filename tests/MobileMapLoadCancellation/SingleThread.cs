using System.Collections.Concurrent;
// Match the production main-thread ownership of repeated movement state while
// allowing real socket tasks to complete asynchronously.
internal sealed class SingleThread : SynchronizationContext
{
 private readonly BlockingCollection<(SendOrPostCallback Callback,object? State)> _queue=new();
 public override void Post(SendOrPostCallback d,object? state)=>_queue.Add((d,state));
 internal static void Run(Func<Task> action)
 {
  var prior=Current;var context=new SingleThread();SetSynchronizationContext(context);
  try
  {
   Task task=action();
   while(!task.IsCompleted){if(context._queue.TryTake(out var item,100))item.Callback(item.State);}
   task.GetAwaiter().GetResult();
  }
  finally{SetSynchronizationContext(prior);context._queue.Dispose();}
 }
}
