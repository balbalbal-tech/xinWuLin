using System.Diagnostics;
using Jianxia2.Shared.ConfiguredWorld;
namespace Jianxia2.Client.Business;
// Explicit bounded approach only. No UI registration, client pose, clock injection,
// implicit target replacement, or recovery after an uncertain movement commit.
internal sealed partial class NewRebindQueuedSessionCoordinator
{
 int approaching;
 internal async Task<bool> ApproachNpcGuideAsync(NewRebindTaskTlsLobbyClient.QueuedUnifiedHandoff.NpcCandidatesSnapshot candidates,NewRebindNpcCandidate row,CancellationToken stop,Func<bool>? presentationCurrent=null)
 {
  stop.ThrowIfCancellationRequested();
  if(!IsCurrent(candidates,row)||Interlocked.CompareExchange(ref approaching,1,0)!=0)return false;
  bool Scope()=>IsCurrent(candidates,row);
  bool Current()=>!stop.IsCancellationRequested&&Scope()&&(presentationCurrent is null||presentationCurrent());
  async Task<bool> Prepare()
  {
   bool planned=false;
   try
   {
    if(!Current())return false;
    var reading=await handoff.ReadMovementAsync(handoff.CurrentObservation,CancellationToken.None);
    planned=reading.State.Moving; // Also stop an existing same-owner path before Begin.
    if(!Current())return false;
    if(!Near(reading.State))
    {
     reading=await handoff.MoveAsync(handoff.CurrentObservation,NewRebindMovementOperation.Destination,row.Entity.X,row.Entity.Z,CancellationToken.None);
     if(reading.Code!=NewRebindMovementCode.Planned)return false;
     planned=true;var timer=Stopwatch.StartNew();
     while(Current()&&!Near(reading.State)&&reading.State.Moving&&timer.Elapsed<TimeSpan.FromSeconds(6))
     {
      // Cancellation is presentation intent, not cancellation of an in-flight
      // durable command. Let its exact acknowledgement settle before Stop.
      await Task.Delay(100);
      if(!Current())break;
      reading=await handoff.MoveAsync(handoff.CurrentObservation,NewRebindMovementOperation.Advance,0,0,CancellationToken.None);
      if(reading.Code==NewRebindMovementCode.Rejected)return false;
     }
    }
    return Current()&&Near(reading.State);
   }
   finally
   {
    // Do not send to a replacement epoch/connection. Unknown failures retire
    // handoff before this gate, so they never cause an automatic retry.
    if(planned&&Scope())
    {
     var stopped=await handoff.MoveAsync(handoff.CurrentObservation,NewRebindMovementOperation.Stop,0,0,CancellationToken.None);
     if(stopped.Code!=NewRebindMovementCode.Stopped||stopped.State.Moving)throw new InvalidDataException("queued_approach_stop_not_confirmed");
    }
   }
  }
  bool Near(NewRebindMovementState state)=>Math.Pow(state.X-row.Entity.X,2)+Math.Pow(state.Y-row.Entity.Y,2)+Math.Pow(state.Z-row.Entity.Z,2)<=2.25;
  try
  {
   // One existing transition lease spans movement and Begin, not a second
   // reader or a competing semaphore. Server Begin owns final contact checks.
   return await GuideSession.BeginDialogueAsync(row.Quest,row.Entity.EntityId,CancellationToken.None,Current,Prepare);
  }
  finally{Volatile.Write(ref approaching,0);}
 }
}
