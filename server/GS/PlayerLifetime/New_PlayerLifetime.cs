using Jianxia2.Server.GS.PlayerCheckerTail;
namespace Jianxia2.Server.GS.PlayerLifetime;

// NEW explicit composition boundaries. Zero/default NEVER grants progress.
public enum New_PlayerBoundaryResult { Unavailable, ReachedEnd, Exited }
public enum New_PlayerSegment
{
    Prefix4dc0c2To4dc257,
    Work4dc288To4dc353,
    Work4dc368To4dc640,
    SpecialExit4dc69fTo4dcea0,
    OfflineExit4dc710To4dcea0,
    Call51ec10At4dc79b,
    OfflineLivePreludeTo4dd146
}
public interface INew_PlayerBoundaries
{
    New_PlayerBoundaryResult Execute(New_PlayerSegment segment, New_PlayerVisitContext context);
    // Separate non-visit lifecycle boundary: no invented Region timestamp or NPC.
    New_PlayerBoundaryResult ExecuteOfflineLivePrelude(ulong player);
    // null = unavailable, zero = source resolver returned null. No default pool.
    ulong? ResolveNpc4bb42eFromGlobalPool(int index);
    uint ReadGlobalFrame();
    uint ReadTargetFrameRate();
}
/// Exact caller-supplied Region time(NULL) sample and the NPC local saved by
/// 4dc274. No clock sampling, flags/counter snapshot, or proof of live qualification.
/// Provider borrows the same context for this synchronous visit; it cannot replace
/// its NPC. A new context is created per visit, even if time or Player is unchanged.
public sealed class New_PlayerVisitContext
{
    public ulong Player { get; }
    public long RegionTimeSeconds { get; }
    private ulong? savedNpc;
    public bool HasSavedNpcAt4dc274 => savedNpc is not null;
    public ulong SavedNpcAt4dc274 => savedNpc??throw new InvalidOperationException("NPC has not yet been resolved for this visit.");
    internal New_PlayerVisitContext(ulong player,long regionTimeSeconds)
        =>(Player,RegionTimeSeconds)=(player,regionTimeSeconds);
    internal void BindNpc(ulong npc)
    {
        if(npc==0||savedNpc is not null)throw new InvalidOperationException("NEW saved NPC must be bound once.");
        savedNpc=npc;
    }
}
public enum New_PlayerVisitResult { Unavailable, Exited, CounterRetiredLink, CheckerReturned }

/// NEW isolated, serialized lifetime/event adapter, NOT complete Player update,
/// constructor, cleanup or OfflineLive recovery. Opaque business segments are
/// mandatory explicit boundaries; missing/zero results stop. No Host registration,
/// scheduling, HP publication, timer, inferred no-op callback or delivery guarantee.
/// Memory is live/shared with the original tail and checker. No eager gate snapshot.
public sealed class New_PlayerLifetime
{
    private readonly ulong player;
    private readonly IRecovered_PlayerCheckerRawMemory memory;
    private readonly IExternal_PlayerCheckerCall checker;
    private readonly INew_PlayerBoundaries boundaries;
    private bool constructed, cleaned, running;
    public New_PlayerLifetime(ulong player, IRecovered_PlayerCheckerRawMemory memory,
        IExternal_PlayerCheckerCall checker, INew_PlayerBoundaries boundaries)
    {
        if(player==0)throw new ArgumentOutOfRangeException(nameof(player));
        this.player=player;this.memory=memory??throw new ArgumentNullException(nameof(memory));
        this.checker=checker??throw new ArgumentNullException(nameof(checker));
        this.boundaries=boundaries??throw new ArgumentNullException(nameof(boundaries));
    }
    // Caller explicitly supplies the reached constructor store event, not selection/login.
    public void ApplyConstructorStore4d964d()
    {
        if(constructed||running)throw new InvalidOperationException("NEW constructor event already consumed or reentrant.");
        memory.Write32(checked(player+0x8731c),uint.MaxValue);constructed=true;
    }
    // Exact reached cleanup store; no claim to implement other cleanup side effects.
    public void ApplyCleanupStore4db6e4()
    {
        RequireLive();if(running)throw new InvalidOperationException("NEW reentrant cleanup.");
        memory.Write32(checked(player+0x8731c),uint.MaxValue);cleaned=true;
    }
    public New_PlayerBoundaryResult TryOfflineLiveAssignment()
    {
        Enter();try
        {
            var result=ValidateOutcome(boundaries.ExecuteOfflineLivePrelude(player));
            if(result==New_PlayerBoundaryResult.ReachedEnd)
                memory.Write32(checked(player+0x8731c),unchecked(30u*boundaries.ReadTargetFrameRate()));
            return result;
        }finally{running=false;}
    }
    public New_PlayerVisitResult Visit(long regionTimeSeconds)
    {
        Enter();try
        {
            var context=new New_PlayerVisitContext(player,regionTimeSeconds);
            var s=Step(New_PlayerSegment.Prefix4dc0c2To4dc257,context);if(s!=New_PlayerBoundaryResult.ReachedEnd)return Stop(s);
            var npc=boundaries.ResolveNpc4bb42eFromGlobalPool(unchecked((int)Read(0x178)));
            if(npc is null)return New_PlayerVisitResult.Unavailable;
            if(npc==0)return New_PlayerVisitResult.Exited;
            context.BindNpc(npc.Value);
            s=Step(New_PlayerSegment.Work4dc288To4dc353,context);if(s!=New_PlayerBoundaryResult.ReachedEnd)return Stop(s);
            if((Read(0x8720c)&0x10)!=0)return New_PlayerVisitResult.Exited;
            s=Step(New_PlayerSegment.Work4dc368To4dc640,context);if(s!=New_PlayerBoundaryResult.ReachedEnd)return Stop(s);
            if((Read(0x8720c)&0x40000)!=0)
            {
                int frame=unchecked((int)boundaries.ReadGlobalFrame());
                int deadline=unchecked((int)Read(0x87208));
                if(frame>deadline&&(Read(0x8720c)&0x80000)==0)
                {
                    s=Step(New_PlayerSegment.SpecialExit4dc69fTo4dcea0,context);
                    return s==New_PlayerBoundaryResult.Unavailable?New_PlayerVisitResult.Unavailable:New_PlayerVisitResult.Exited;
                }
            }
            else
            {
                if(Read(0x2fc)==uint.MaxValue)
                {
                    s=Step(New_PlayerSegment.OfflineExit4dc710To4dcea0,context);
                    return s==New_PlayerBoundaryResult.Unavailable?New_PlayerVisitResult.Unavailable:New_PlayerVisitResult.Exited;
                }
                s=Step(New_PlayerSegment.Call51ec10At4dc79b,context);if(s!=New_PlayerBoundaryResult.ReachedEnd)return Stop(s);
            }
            return Recovered_PlayerCheckerTail.RunAt4dc7a0(player,memory,checker)==New_PlayerCheckerContinuation.AfterChecker4dc7f8
                ?New_PlayerVisitResult.CheckerReturned:New_PlayerVisitResult.CounterRetiredLink;
        }finally{running=false;}
    }
    private uint Read(ulong offset)=>memory.Read32(checked(player+offset));
    private New_PlayerBoundaryResult Step(New_PlayerSegment segment,New_PlayerVisitContext context)
        =>ValidateOutcome(boundaries.Execute(segment,context));
    private static New_PlayerBoundaryResult ValidateOutcome(New_PlayerBoundaryResult result)
    {
        if(!Enum.IsDefined(result))throw new InvalidOperationException("NEW invalid boundary outcome.");
        return result;
    }
    private static New_PlayerVisitResult Stop(New_PlayerBoundaryResult r)=>r==New_PlayerBoundaryResult.Unavailable?New_PlayerVisitResult.Unavailable:New_PlayerVisitResult.Exited;
    private void RequireLive(){if(!constructed||cleaned)throw new InvalidOperationException("NEW lifetime is not constructed/live.");}
    private void Enter(){RequireLive();if(running)throw new InvalidOperationException("NEW reentry forbidden.");running=true;}
}
