namespace Jianxia2.SourceComponents;
public readonly record struct FiniteWorldMessageBinding(MissileWorldMessageSlice Queue,MissileCreationSlice Missiles,Func<int,ReleaseTemplateObservation?> ObserveTemplate);
public enum FramePhase { Messages, UpdateBoundary, Completed, Blocked, Faulted }
public readonly record struct FramePhaseStep(FramePhase Phase,int WorldSlot,MessageDispatchResult? Dispatch);
/// <summary>NEW resumable finite control owner for the message-before-update boundary.
/// Stable supplied world order, no live registry or original update body simulation.</summary>
public sealed class MissileFramePhases
{
    private readonly FiniteWorldMessageBinding[] worlds;
    private int cursor;
    private bool running;
    public FramePhase Phase {get;private set;}=FramePhase.Messages;
    public MissileFramePhases(IEnumerable<FiniteWorldMessageBinding> bindings)
    {
        worlds=bindings.ToArray();
        if(worlds.Length>65536)throw new ArgumentOutOfRangeException(nameof(bindings));
        foreach(var w in worlds){ArgumentNullException.ThrowIfNull(w.Queue);ArgumentNullException.ThrowIfNull(w.Missiles);ArgumentNullException.ThrowIfNull(w.ObserveTemplate);}
        if(worlds.Select(w=>w.Queue).Distinct().Count()!=worlds.Length)throw new ArgumentException("Distinct held world queues required");
    }
    // At most one consumed message per call. Empty queues advance without snapshotting contents.
    public FramePhaseStep AdvanceMessages()
    {
        RequireIdle();if(Phase!=FramePhase.Messages)return new(Phase,cursor,null);
        running=true;
        try
        {
            while(cursor<worlds.Length)
            {
                var w=worlds[cursor];var result=w.Queue.DispatchOne(w.Missiles,w.ObserveTemplate);
                if(result.Boundary==MessageDispatchBoundary.Empty){cursor++;continue;}
                if(result.Boundary!=MessageDispatchBoundary.ReleaseDispatched||
                   result.Release is not (ReleaseBoundary.ReleasedFiniteObject or ReleaseBoundary.InvalidIndex or ReleaseBoundary.IdentityMismatch))
                    Phase=FramePhase.Blocked; // NEW stop: consumed operation cannot be replayed.
                return new(Phase,cursor,result);
            }
            Phase=FramePhase.UpdateBoundary;return new(Phase,cursor,null);
        }
        catch{Phase=FramePhase.Faulted;throw;}
        finally{running=false;}
    }
    // Callback is explicit NEW composition at the later update boundary, not recovered6e7f4e.
    public void RunObservedUpdate(Action observedUpdate)
    {
        RequireIdle();ArgumentNullException.ThrowIfNull(observedUpdate);
        if(Phase!=FramePhase.UpdateBoundary)throw new InvalidOperationException("Message phase must finish without unsupported operations");
        running=true;
        try{observedUpdate();Phase=FramePhase.Completed;}
        catch{Phase=FramePhase.Faulted;throw;}
        finally{running=false;}
    }
    private void RequireIdle(){if(running)throw new InvalidOperationException("Reentrant frame advancement is unsupported");}
}
