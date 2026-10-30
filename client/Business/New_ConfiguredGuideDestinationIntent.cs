using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;
internal sealed record NewConfiguredGuideDestinationOwner(object Transport,long ReceiveGeneration,int MainGeneration,long ServerGeneration,object World,string CharacterId,long LifeSequence,object DisplayOwner,NewOrdinaryPlayerLifeScope LifeScope);
internal enum NewConfiguredGuideDestinationEnd{None,Cancelled,InvalidStart,Scope,Unavailable,ForeignRevision,Rejected,Clock,Timeout,Arrived}
internal sealed record NewConfiguredGuideDestinationStart(long IntentId,NewConfiguredWorldMoveRequest Request);
// Cancels only this local intent, never claims to Stop a Move already accepted by the server.
// No dialogue/quest/network callback: successful terminal observation is informational only.
internal sealed class NewConfiguredGuideDestinationIntent
{
 internal const int TimeoutSeconds=45;
 private readonly TimeProvider clock;private long serial,last;private bool observed,faulted;
 private sealed record Pending(long Id,NewConfiguredGuideDestinationOwner Owner,NewConfiguredGuideDestinationPlan Plan,long Started);
 private Pending? pending;
 internal bool HasPending=>pending is not null;
 internal long? CurrentId=>pending?.Id;
 internal NewConfiguredGuideDestinationEnd LastEnd{get;private set;}
 internal NewConfiguredGuideDestinationIntent(TimeProvider? clock=null){this.clock=clock??TimeProvider.System;}
 internal void Cancel(NewConfiguredGuideDestinationEnd reason=NewConfiguredGuideDestinationEnd.Cancelled){pending=null;LastEnd=reason;}
 internal NewConfiguredGuideDestinationStart? Begin(NewConfiguredGuideDestinationOwner owner,NewConfiguredWorldPosition position,NewConfiguredGuideDestinationPlan? plan,bool activeCurrentAdmitted)
 {
  Cancel();if(!activeCurrentAdmitted||!ValidOwner(owner)||plan is null||position!=plan.Start||position.Revision==long.MaxValue||serial==long.MaxValue){LastEnd=NewConfiguredGuideDestinationEnd.InvalidStart;return null;}
  if(!Now(out long now))return null;long id=++serial;pending=new(id,owner,plan,now);LastEnd=NewConfiguredGuideDestinationEnd.None;
  return new(id,new(position.MapEpoch,position.Revision,plan.Target.X,plan.Target.Z));
 }
 internal bool Observe(NewConfiguredGuideDestinationOwner owner,NewGuide1206BindingInput? binding,NewConfiguredWorldPosition position,bool currentReadyAliveNoModalOrUnknown,bool ownMovePending,bool currentOwnedMotionArrived)
 {
  if(pending is not{} p||!Now(out long now))return false;
  if(clock.GetElapsedTime(p.Started,now).TotalSeconds>=TimeoutSeconds){Cancel(NewConfiguredGuideDestinationEnd.Timeout);return false;}
  var start=p.Plan.Start;
  if(!SameOwner(p.Owner,owner)||!ReferenceEquals(binding,p.Plan.Binding)||!NewConfiguredGuideDestinationPlan.ValidPosition(position)||position.ClientMapId!=start.ClientMapId||position.RuntimeMapId!=start.RuntimeMapId||position.MapEpoch!=start.MapEpoch){Cancel(NewConfiguredGuideDestinationEnd.Scope);return false;}
  if(!currentReadyAliveNoModalOrUnknown){Cancel(NewConfiguredGuideDestinationEnd.Unavailable);return false;}
  if(position.Revision<start.Revision||position.Revision>start.Revision+1){Cancel(NewConfiguredGuideDestinationEnd.ForeignRevision);return false;}
  if(position.Revision!=start.Revision+1||ownMovePending||!currentOwnedMotionArrived||position.X!=p.Plan.Target.X||position.Z!=p.Plan.Target.Z)return false;
  Cancel(NewConfiguredGuideDestinationEnd.Arrived);return true;
 }
 internal bool ObserveRejected(NewConfiguredWorldRejected rejected)
 {if(pending is not{} p||rejected.NpcRequestId is not null||rejected.MapEpoch!=p.Plan.Start.MapEpoch||rejected.Revision<p.Plan.Start.Revision)return false;Cancel(NewConfiguredGuideDestinationEnd.Rejected);return true;}
 private bool Now(out long now){now=clock.GetTimestamp();if(faulted||observed&&now<last){faulted=true;Cancel(NewConfiguredGuideDestinationEnd.Clock);return false;}observed=true;last=now;return true;}
 internal static bool ValidOwner(NewConfiguredGuideDestinationOwner? o)=>o is not null&&o.Transport is not null&&o.World is not null&&o.DisplayOwner is not null&&!string.IsNullOrWhiteSpace(o.CharacterId)&&o.ReceiveGeneration>0&&o.MainGeneration>0&&o.ServerGeneration>=0&&o.LifeSequence>0&&o.LifeScope is not null&&o.LifeScope.CharacterId==o.CharacterId&&o.LifeScope.ConnectionGeneration==o.ServerGeneration;
 internal static bool SameOwner(NewConfiguredGuideDestinationOwner a,NewConfiguredGuideDestinationOwner b)=>ValidOwner(b)&&ReferenceEquals(a.Transport,b.Transport)&&ReferenceEquals(a.World,b.World)&&ReferenceEquals(a.DisplayOwner,b.DisplayOwner)&&a.ReceiveGeneration==b.ReceiveGeneration&&a.MainGeneration==b.MainGeneration&&a.ServerGeneration==b.ServerGeneration&&a.CharacterId==b.CharacterId&&a.LifeSequence==b.LifeSequence&&a.LifeScope==b.LifeScope;
}

// At most one background ledger read per complete owned settled world scope.
// A failed read does not automatically retry; existing explicit UI read paths remain available.
internal sealed class NewConfiguredGuideDestinationReadGate
{
 private NewConfiguredGuideDestinationOwner? owner;private NewGuide1206BindingInput? binding;
 private uint map;private int runtime;private long epoch,lastReadRevision;
 internal void Retire(){owner=null;binding=null;map=0;runtime=0;epoch=0;lastReadRevision=0;}
 internal bool TryRequest(NewConfiguredGuideDestinationOwner? current,NewGuide1206BindingInput? source,NewConfiguredWorldPosition? position,bool eligible,bool movementSettled,bool ledgerMissing)
 {
  if(!NewConfiguredGuideDestinationIntent.ValidOwner(current)||source is null||!NewConfiguredGuideDestinationPlan.ValidPosition(position)){Retire();return false;}
  var p=position!;
  if(owner is null||!NewConfiguredGuideDestinationIntent.SameOwner(owner,current!)||!ReferenceEquals(binding,source)||map!=p.ClientMapId||runtime!=p.RuntimeMapId||epoch!=p.MapEpoch)
  {Retire();owner=current;binding=source;map=p.ClientMapId;runtime=p.RuntimeMapId;epoch=p.MapEpoch;}
  if(!eligible||!movementSettled||!ledgerMissing||lastReadRevision==p.Revision)return false;
  lastReadRevision=p.Revision;return true;
 }
}
