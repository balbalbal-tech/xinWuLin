namespace Jianxia2.Client.World;
// Exactly one main-thread claimant or retirement cleanup owns the result.
internal sealed class NewMapPreparationAttempt
{
 private readonly CancellationTokenSource cancellation=new();
 private int cleanup;
 private int state; // 0 waiting, 1 claimed, 2 retired
 private readonly Task<NewPreparedNativeMap> task;
 internal NewOwnedMapPreparation Input{get;}
 internal long Started=>Input.CaptureStarted;
 internal bool Completed=>task.IsCompleted;
 internal NewMapPreparationAttempt(NewOwnedMapPreparation input)
 {
  Input=input;if(Environment.TickCount64-input.CaptureStarted>=100_000){input.Release();cancellation.Dispose();throw new InvalidDataException("map_capture_timeout");}
  try{task=Task.Run(()=>input.Prepare(cancellation.Token));}catch{input.Release();cancellation.Dispose();throw;}
  _=task.ContinueWith(t=>
  {
   if(Volatile.Read(ref state)==2)CleanupResult(t);
   _=t.Exception; // Observe retired failures without turning them into success.
  },CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
 }
 internal NewPreparedNativeMap Take()
 {
  if(!task.IsCompleted||Interlocked.CompareExchange(ref state,1,0)!=0)throw new InvalidOperationException("map_preparation_not_claimable");
  try{return task.GetAwaiter().GetResult();}finally{cancellation.Dispose();}
 }
 private void CleanupResult(Task<NewPreparedNativeMap> completed)
 {if(completed.IsCompletedSuccessfully&&Interlocked.Exchange(ref cleanup,1)==0)completed.Result.Dispose();}
 internal void Retire()
 {
  if(Interlocked.CompareExchange(ref state,2,0)!=0)return;
  cancellation.Cancel();
  CleanupResult(task);
  // Cancellation is cooperative; the inner parser may finish before cleanup.
  _=task.ContinueWith(_=>cancellation.Dispose(),CancellationToken.None,TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
 }
}
