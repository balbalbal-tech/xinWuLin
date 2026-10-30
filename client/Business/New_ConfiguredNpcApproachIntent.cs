using Jianxia2.Shared.ConfiguredWorld;
using Jianxia2.Client.World;
namespace Jianxia2.Client.Business;

// A local UX owner, not network authentication or proof of persistence. The Main adapter
// must supply its current admitted transport/world and only real accepted State/roster values.
internal sealed record NewConfiguredNpcApproachOwner(object Transport,long ReceiveGeneration,int MainGeneration,long ServerConnectionGeneration,object World);
internal enum NewConfiguredNpcApproachEnd { None,Superseded,InvalidStart,Scope,Target,Unavailable,ForeignRevision,Rejected,Clock,Timeout,Consumed }
internal sealed record NewConfiguredNpcApproachStart(long IntentId,NewConfiguredWorldMoveRequest Request);
internal sealed record NewConfiguredNpcApproachOpen(long IntentId,NewConfiguredEntityState Target);

internal sealed class NewConfiguredNpcApproachIntent
{
    internal const int TimeoutSeconds=45;
    private readonly TimeProvider clock;private long serial,lastTimestamp;private bool clockObserved,clockFaulted;
    private sealed record Pending(long Id,NewConfiguredNpcApproachOwner Owner,NewConfiguredWorldPosition Start,NewConfiguredNpcApproachPlan Plan,long StartedAt,long ExpectedRevision);
    private Pending? pending;
    internal bool HasPending=>pending is not null;
    internal long? CurrentId=>pending?.Id;
    // Exact endpoint of this owned native plan, not the ordinary .08 proximity tolerance.
    internal bool HasExactDestination(NewConfiguredWorldPosition position)
    =>pending is{} p&&position.ClientMapId==p.Start.ClientMapId&&position.RuntimeMapId==p.Start.RuntimeMapId&&
      position.MapEpoch==p.Start.MapEpoch&&position.Revision==p.ExpectedRevision&&position.X==p.Plan.X&&position.Z==p.Plan.Z;
    internal NewConfiguredNpcApproachEnd LastEnd {get;private set;}
    internal NewConfiguredNpcApproachIntent(TimeProvider? clock=null){this.clock=clock??TimeProvider.System;}
    internal void Cancel(NewConfiguredNpcApproachEnd reason=NewConfiguredNpcApproachEnd.Superseded){pending=null;LastEnd=reason;}
    internal bool CancelIfCurrent(long id,NewConfiguredNpcApproachEnd reason)
    {if(pending?.Id!=id)return false;Cancel(reason);return true;}
    internal NewConfiguredNpcApproachStart? Begin(NewConfiguredNpcApproachOwner owner,NewConfiguredWorldPosition position,NewConfiguredEntityState target,NewConfiguredNpcApproachPlan? plan)
    {
        Cancel();
        if(!OwnerShape(owner)||!PositionShape(position)||!NewConfiguredNpcApproachPlan.ValidTarget(target)||plan is null||!plan.MatchesStart(position,target)||position.Revision==long.MaxValue||serial==long.MaxValue)
        {LastEnd=NewConfiguredNpcApproachEnd.InvalidStart;return null;}
        if(!ReadClock(out long now))return null;
        long id=++serial;pending=new(id,owner,position,plan,now,position.Revision+1);LastEnd=NewConfiguredNpcApproachEnd.None;
        return new(id,new(position.MapEpoch,position.Revision,plan.X,plan.Z));
    }
    // Call after the receive drain / current pose application, never from an unowned packet callback.
    // ownMovePending is only a local write/ACK gate; a cleared gate alone never proves arrival.
    internal bool TryTakeOpen(NewConfiguredNpcApproachOwner owner,NewConfiguredWorldPosition position,NewConfiguredEntityState? target,bool currentReadyConnectedAlive,bool foreignInputOrModal,bool ownMovePending,out NewConfiguredNpcApproachOpen? open)
    {
        open=null;if(pending is not{} value)return false;
        if(!ReadClock(out long now))return false;
        if(clock.GetElapsedTime(value.StartedAt,now).TotalSeconds>=TimeoutSeconds){Cancel(NewConfiguredNpcApproachEnd.Timeout);return false;}
        if(!OwnerSame(value.Owner,owner)||!PositionShape(position)||position.ClientMapId!=value.Start.ClientMapId||position.RuntimeMapId!=value.Start.RuntimeMapId||position.MapEpoch!=value.Start.MapEpoch)
        {Cancel(NewConfiguredNpcApproachEnd.Scope);return false;}
        if(!currentReadyConnectedAlive||foreignInputOrModal){Cancel(NewConfiguredNpcApproachEnd.Unavailable);return false;}
        if(!NewConfiguredNpcApproachPlan.ValidTarget(target)||target!=value.Plan.Target){Cancel(NewConfiguredNpcApproachEnd.Target);return false;}
        if(position.Revision<value.Start.Revision||position.Revision>value.ExpectedRevision){Cancel(NewConfiguredNpcApproachEnd.ForeignRevision);return false;}
        if(position.Revision!=value.ExpectedRevision||ownMovePending||!value.Plan.HasNativeArrival(position))return false;
        // Retire BEFORE handing the identity back. The adapter synchronously calls existing OpenNpc once.
        pending=null;LastEnd=NewConfiguredNpcApproachEnd.Consumed;open=new(value.Id,target!);return true;
    }
    internal bool ObserveRejected(NewConfiguredWorldRejected rejected)
    {
        if(pending is not{} value||rejected.NpcRequestId is not null||rejected.MapEpoch!=value.Start.MapEpoch||rejected.Revision<value.Start.Revision)return false;
        // The current wire has no Move request ID. Conservatively revoke; never invent exact correlation.
        Cancel(NewConfiguredNpcApproachEnd.Rejected);return true;
    }
    private bool ReadClock(out long now)
    {
        now=clock.GetTimestamp();if(clockFaulted||clockObserved&&now<lastTimestamp){clockFaulted=true;Cancel(NewConfiguredNpcApproachEnd.Clock);return false;}
        lastTimestamp=now;clockObserved=true;return true;
    }
    private static bool OwnerShape(NewConfiguredNpcApproachOwner owner)=>owner is not null&&owner.Transport is not null&&owner.World is not null&&owner.ReceiveGeneration>0&&owner.MainGeneration>0&&owner.ServerConnectionGeneration>=0;
    private static bool OwnerSame(NewConfiguredNpcApproachOwner a,NewConfiguredNpcApproachOwner b)=>OwnerShape(b)&&ReferenceEquals(a.Transport,b.Transport)&&ReferenceEquals(a.World,b.World)&&a.ReceiveGeneration==b.ReceiveGeneration&&a.MainGeneration==b.MainGeneration&&a.ServerConnectionGeneration==b.ServerConnectionGeneration;
    private static bool PositionShape(NewConfiguredWorldPosition position)=>position is not null&&position.ClientMapId>0&&position.RuntimeMapId==(long)position.ClientMapId+1_000_000&&position.MapEpoch>0&&position.Revision>0&&double.IsFinite(position.X)&&double.IsFinite(position.Z);
}
