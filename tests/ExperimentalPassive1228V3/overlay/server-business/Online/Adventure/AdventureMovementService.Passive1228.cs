using Jianxia2.Shared;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.CombatTestPassive;

namespace Jianxia2.BusinessHost.Adventure;
internal sealed partial class AdventureMovementService
{
    // Null hooks preserve the original v1 path. The coordinator must return an
    // Action closing over ONE fully prepared whole-state proposal, and call this
    // batch's Publish only from BusinessStore's post-replacement publication tail.
    internal Func<uint,bool>? Passive1228Owns { get; set; }
    internal bool HasPassive1228Pending => _passivePending is not null;
    internal Func<Passive1228MovementBatch,Action>? PreparePassive1228Commit { get; set; }
    private PreparedPassiveMovement? _passivePending;
    private bool _passiveFaulted;
    private readonly Dictionary<uint,PassiveMoveRate> _passiveRates = [];
    private sealed record PassiveMoveRate(string Session,long Started,int Count);
    private sealed class PreparedPassiveMovement(Passive1228MovementBatch batch,Action commit,
        uint[] changed,Func<int> publications)
    {
        internal readonly Passive1228MovementBatch Batch=batch;
        internal readonly Action Commit=commit;
        internal readonly uint[] Changed=changed;
        internal readonly Func<int> Publications=publications;
        internal long? LastAttempt;
    }
    private sealed class PreparedMovementChange(uint id,StoredAdventurePlayer player,LearningActor actor,Session session)
    {
        internal readonly uint Id=id;
        internal readonly StoredAdventurePlayer Player=player;
        internal readonly LearningActor Actor=actor;
        internal readonly Session Held=session;
        internal readonly Session Before=CopySession(session);
        internal readonly int Hp=player.Hp,MaxHp=player.MaxHp;
        internal readonly long PlayerRevision=player.Revision,ActorRevision=actor.Revision;
        internal readonly AdventurePosition Position=player.Position;
        internal Session After=CopySession(session);
        internal AdventurePosition AfterPosition=player.Position;
        internal long AfterPlayerRevision=player.Revision,AfterActorRevision=actor.Revision;
    }
    private static Session CopySession(Session s)=>new(s.Owner,s.Generation,s.LastTick)
    {
        Token=s.Token,LastSequence=s.LastSequence,RouteGeneration=s.RouteGeneration,
        LastTick=s.LastTick,RateStarted=s.RateStarted,PendingMoveSeconds=s.PendingMoveSeconds,
        RateCount=s.RateCount,ExpectedRevision=s.ExpectedRevision,ExpectedPosition=s.ExpectedPosition,
        Waypoints=new(s.Waypoints),Destination=s.Destination,Code=s.Code
    };
    private static bool SameSession(Session a,Session b)=>a.Owner==b.Owner&&a.Generation==b.Generation&&
        a.Token==b.Token&&a.LastSequence==b.LastSequence&&a.RouteGeneration==b.RouteGeneration&&
        a.LastTick==b.LastTick&&a.RateStarted==b.RateStarted&&a.PendingMoveSeconds==b.PendingMoveSeconds&&
        a.RateCount==b.RateCount&&a.ExpectedRevision==b.ExpectedRevision&&a.ExpectedPosition==b.ExpectedPosition&&
        a.Destination==b.Destination&&a.Code==b.Code&&a.Waypoints.SequenceEqual(b.Waypoints);
    private AdventureRouteSnapshot PassiveRoute(PreparedMovementChange c,bool after)
    {
        var s=after?c.After:c.Before;var position=after?c.AfterPosition:c.Position;
        long revision=after?c.AfterPlayerRevision:c.PlayerRevision;
        var projected=FactionTravel.AdventureMapCatalog.Project(position);
        bool authority=s.ExpectedRevision==revision&&s.ExpectedPosition==position;
        bool moving=s.Waypoints.Count>0&&c.Hp>0&&authority;
        var state=Snapshot(c.Id,c.Player,c.Held) with
        {
            PositionRevision=revision,Position=projected,XQ16=position.XQ16,YQ16=position.YQ16,
            Session=s.Token,LastSequence=s.LastSequence,Destination=moving?s.Destination:projected,
            Moving=moving,Saved=true,Code=s.Code
        };
        return new(state,c.Hp>0,authority,s.RouteGeneration,Array.AsReadOnly(s.Waypoints.ToArray()));
    }
    private PassiveMoveRate PassiveRate(uint id,Session session,long now)
    {
        var rate=_passiveRates.GetValueOrDefault(id);
        if(rate is null||rate.Session!=session.Token)rate=new(session.Token,session.RateStarted,session.RateCount);
        double elapsed=_time.GetElapsedTime(rate.Started,now).TotalSeconds;
        return elapsed<0||elapsed>=1?new(session.Token,now,0):rate;
    }
    private string? PassiveRateDenial(uint id,Session session,long now)=>
        PassiveRate(id,session,now).Count>=10?"movement_rate_limited":null;
    private AdventureMovementReply MovePassive1228(uint id,long owner,AdventureMoveRequest request)
    {
        if(!TryCommand(id,owner,request,out var player,out var actor,out var session,out string code))
            return Reply(id,owner,request,AdventureMovementOp.Move,false,code);
        if(!IsSaved)return Reply(id,owner,request,AdventureMovementOp.Move,false,"movement_save_failed");
        string? denied=CanMove(id,player);
        if(denied is not null)return Reply(id,owner,request,AdventureMovementOp.Move,false,denied);
        long now=_time.GetTimestamp();var rate=PassiveRate(id,session,now);
        if(rate.Count>=10)return Reply(id,owner,request,AdventureMovementOp.Move,false,"movement_rate_limited");
        // Rejected original navigation/capacity attempts still consume the same
        // ten-per-second admission budget. This ephemeral limiter never changes
        // the published route/session, and a retained commit does not recount it.
        rate=rate with {Count=rate.Count+1};_passiveRates[id]=rate;
        if(session.Waypoints.Count==0&&_sessions.Values.Count(s=>s.Waypoints.Count>0)>=AdventureNavigation.MaximumMovingActors)
            return Reply(id,owner,request,AdventureMovementOp.Move,false,"movement_capacity");
        if(!_navigation.TryPlan(player.Position,request.TargetX,request.TargetZ,out var plan,out code))
            return Reply(id,owner,request,AdventureMovementOp.Move,false,code);
        var change=new PreparedMovementChange(id,player,actor,session);var after=change.After;
        after.RouteGeneration=checked(after.RouteGeneration+1);after.LastSequence=request.Sequence;
        after.ExpectedRevision=player.Revision;after.ExpectedPosition=player.Position;
        after.Waypoints=new(plan!.Waypoints);after.Destination=plan.Destination;
        after.LastTick=now;after.PendingMoveSeconds=0;after.Code="";
        after.RateStarted=rate.Started;after.RateCount=rate.Count;
        var before=PassiveRoute(change,false);var future=PassiveRoute(change,true);
        var source=new Passive1228MovementAdmissionSource(AdventureMovementOp.Move,request,null,
            Passive1228HostSourceLedger.Digest(request),before.State.NavigationSha256,after.RouteGeneration,
            before.State.Position,plan.Destination,Array.AsReadOnly(plan.Waypoints.ToArray()),player.Position);
        bool saved=StagePassive1228([change],[new(id,owner,before,future,actor.Revision,plan,source)],[]);
        return Reply(id,owner,request,AdventureMovementOp.Move,saved,saved?"":"movement_save_failed");
    }
    private AdventureMovementReply StopPassive1228(uint id,long owner,AdventureStopRequest request)
    {
        if(!TryCommand(id,owner,request,out var player,out var actor,out var session,out string code))
            return Reply(id,owner,request,AdventureMovementOp.Stop,false,code);
        if(!IsSaved)return Reply(id,owner,request,AdventureMovementOp.Stop,false,"movement_save_failed");
        var change=new PreparedMovementChange(id,player,actor,session);
        change.After.LastSequence=request.Sequence;Halt(change.After,player,"");
        var before=PassiveRoute(change,false);var after=PassiveRoute(change,true);
        var source=new Passive1228MovementAdmissionSource(AdventureMovementOp.Stop,null,request,
            Passive1228HostSourceLedger.Digest(request),before.State.NavigationSha256,after.RouteGeneration,
            before.State.Position,before.State.Position,Array.Empty<Vec3>(),player.Position);
        bool saved=StagePassive1228([change],[new(id,owner,before,after,actor.Revision,null,source)],[]);
        return Reply(id,owner,request,AdventureMovementOp.Stop,saved,saved?"":"movement_save_failed");
    }
    internal bool StopForPassive1228Capacity(uint id,long owner)
    {
        if(!IsSaved||!TryPlayer(id,out var player,out var actor,out _)||!_sessions.TryGetValue(id,out var session)||
            session.Owner!=owner||session.Generation!=player.CharacterGeneration)return false;
        if(session.Waypoints.Count==0)return true;
        var change=new PreparedMovementChange(id,player,actor,session);
        Halt(change.After,player,"passive1228_journal_capacity");
        var before=PassiveRoute(change,false);var after=PassiveRoute(change,true);
        var source=new Passive1228CapacityStopSource("server-passive-journal-capacity",before.State.NavigationSha256,
            before.RouteGeneration,after.RouteGeneration,player.Position,Array.AsReadOnly(before.RemainingWaypoints.ToArray()));
        // This is an explicitly server-originated safety stop, not a fabricated
        // client Stop packet. Transport sequence stays unchanged.
        return StagePassive1228([change],[],[],[new(id,owner,before,after,source)]);
    }
    private bool StagePassive1228(IReadOnlyList<PreparedMovementChange> changes,
        IReadOnlyList<Passive1228MovementAdmission> admissions,IReadOnlyList<Passive1228MovementCheckpoint> checkpoints,
        IReadOnlyList<Passive1228CapacityStop>? capacityStops=null)
    {
        if(_dirty||_passivePending is not null||_passiveFaulted||PreparePassive1228Commit is null)
        {LastPersistenceError="passive1228_movement_coordinator_required";return false;}
        int published=0;
        void Validate()
        {
            if(_dirty||_passiveFaulted||published!=0)throw new InvalidOperationException("passive1228_movement_stale");
            foreach(var c in changes)
                if(!_sessions.TryGetValue(c.Id,out var current)||!ReferenceEquals(current,c.Held)||!SameSession(current,c.Before)||
                    !ReferenceEquals(_state.AdventurePlayers.GetValueOrDefault(c.Id),c.Player)||
                    !ReferenceEquals(_state.Gameplay.Actors.GetValueOrDefault(c.Id),c.Actor)||
                    c.Player.CharacterGeneration!=c.Before.Generation||c.Actor.Generation!=c.Before.Generation||
                    c.Player.Position!=c.Position||c.Player.Revision!=c.PlayerRevision||c.Player.Hp!=c.Hp||c.Player.MaxHp!=c.MaxHp||
                    c.Actor.Revision!=c.ActorRevision||c.Actor.Map!=c.Position.Map||c.Actor.X!=c.Position.ScriptX||c.Actor.Y!=c.Position.ScriptY)
                    throw new InvalidOperationException("passive1228_movement_stale");
        }
        void ApplyCandidate(OnlineState candidate)
        {
            Validate();if(ReferenceEquals(candidate,_state))throw new InvalidOperationException("passive1228_private_candidate_required");
            foreach(var c in changes)
            {
                var p=candidate.AdventurePlayers[c.Id];var a=candidate.Gameplay.Actors[c.Id];
                if(ReferenceEquals(p,c.Player)||ReferenceEquals(a,c.Actor)||p.CharacterGeneration!=c.Before.Generation||
                    p.Position!=c.Position||p.Revision!=c.PlayerRevision||a.Revision!=c.ActorRevision)
                    throw new InvalidOperationException("passive1228_movement_candidate_stale");
                p.Position=c.AfterPosition;p.Revision=c.AfterPlayerRevision;
                a.Map=c.AfterPosition.Map;a.X=c.AfterPosition.ScriptX;a.Y=c.AfterPosition.ScriptY;a.Revision=c.AfterActorRevision;
            }
        }
        void Publish()
        {
            // Every dictionary key and value was allocated before replacement.
            // Any unexpected second publication is a Store recovery fault.
            if(++published!=1){_passiveFaulted=true;throw new InvalidOperationException("passive1228_movement_duplicate_publication");}
            foreach(var c in changes)
            {
                c.Player.Position=c.AfterPosition;c.Player.Revision=c.AfterPlayerRevision;
                c.Actor.Map=c.AfterPosition.Map;c.Actor.X=c.AfterPosition.ScriptX;c.Actor.Y=c.AfterPosition.ScriptY;
                c.Actor.Revision=c.AfterActorRevision;_sessions[c.Id]=c.After;
            }
        }
        var batch=new Passive1228MovementBatch(Array.AsReadOnly(admissions.ToArray()),Array.AsReadOnly(checkpoints.ToArray()),ApplyCandidate,Validate,Publish,Array.AsReadOnly((capacityStops??Array.Empty<Passive1228CapacityStop>()).ToArray()));
        try
        {
            Validate();var commit=PreparePassive1228Commit(batch)??throw new InvalidOperationException("passive1228_movement_commit_required");
            if(published!=0){_passiveFaulted=true;throw new InvalidOperationException("passive1228_movement_early_publication");}
            _passivePending=new(batch,commit,changes.Select(c=>c.Id).Distinct().Order().ToArray(),()=>published);
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or OverflowException or System.Text.Json.JsonException)
        {
            _passiveFaulted|=published!=0;LastPersistenceError=e.GetType().Name;return false;
        }
        return CommitPassive1228Pending();
    }
    private bool CommitPassive1228Pending()
    {
        if(_passiveFaulted)return false;var pending=_passivePending;if(pending is null)return true;
        long now=_time.GetTimestamp();
        if(pending.LastAttempt is long prior&&_time.GetElapsedTime(prior,now).TotalSeconds<AdventureNavigation.TickSeconds-1e-9)return false;
        pending.LastAttempt=now;
        try
        {
            pending.Batch.Validate();pending.Commit();
            if(pending.Publications()!=1){_passiveFaulted=true;throw new InvalidOperationException("passive1228_movement_publication_missing");}
            _passivePending=null;LastPersistenceError="";return true;
        }
        catch(Exception e)when(e is IOException or UnauthorizedAccessException or InvalidOperationException or InvalidDataException or OverflowException or System.Text.Json.JsonException)
        {
            // The coordinator/Store owns ambiguous-replacement classification.
            // A definite failure retains exactly this proposal and Commit Action.
            _passiveFaulted|=pending.Publications()!=0;LastPersistenceError=e.GetType().Name;return false;
        }
    }

    private IReadOnlyList<uint> TickPassive1228(IReadOnlySet<uint> authenticated)
    {
        if(_passiveFaulted)return Array.Empty<uint>();
        long now=_time.GetTimestamp();double scheduledElapsed=_time.GetElapsedTime(_lastScheduledTick,now).TotalSeconds;
        if(now<_lastAdmittedTick)
        {
            _passiveFaulted=true;LastPersistenceError="passive1228_movement_clock_invalid";
            return Array.Empty<uint>();
        }
        if(now<=_lastAdmittedTick||scheduledElapsed+ScheduleToleranceSeconds<AdventureNavigation.TickSeconds)
            return Array.Empty<uint>();
        long period=checked((long)Math.Round(AdventureNavigation.TickSeconds*_time.TimestampFrequency));
        _lastScheduledTick=scheduledElapsed>=MaximumMoveCreditSeconds?now:checked(_lastScheduledTick+period);
        _lastAdmittedTick=now;
        // A retry occupies this complete physical movement phase. Never combine
        // its fixed candidate with a freshly calculated second 10Hz position save.
        if(_passivePending is not null)
        {
            var retained=_passivePending;
            return CommitPassive1228Pending()?retained.Changed:Array.Empty<uint>();
        }
        if(_dirty)
        {
            uint[] dirty=_dirtyActors.Order().ToArray();
            return Checkpoint()?dirty:Array.Empty<uint>();
        }
        List<PreparedMovementChange> changes=[];List<Passive1228MovementCheckpoint> checkpoints=[];
        HashSet<uint> transientChanged=[];
        foreach(var pair in _sessions.ToArray())
        {
            uint id=pair.Key;var session=pair.Value;bool passive=Passive1228Owns?.Invoke(id)==true;
            if(!authenticated.Contains(id))
            {
                if(passive)return PassiveMovementNeedsSource("lifecycle");
                _sessions.Remove(id);continue;
            }
            if(!TryPlayer(id,out var player,out var actor,out string code)||session.Generation!=player.CharacterGeneration)
            {
                if(passive)return PassiveMovementNeedsSource("authority");
                _sessions.Remove(id);transientChanged.Add(id);continue;
            }
            if(session.Waypoints.Count==0)
            {
                // Move resets both clocks. No publish/save is needed merely to
                // keep an already stopped session at its existing canonical state.
                continue;
            }
            string? denied=CanMove(id,player);
            if(denied is not null)
            {
                if(passive)return PassiveMovementNeedsSource(denied);
                Halt(session,player,denied);transientChanged.Add(id);continue;
            }
            if(session.ExpectedRevision!=player.Revision||session.ExpectedPosition!=player.Position)
            {
                if(passive)return PassiveMovementNeedsSource("authority");
                Halt(session,player,"movement_authority_changed");transientChanged.Add(id);continue;
            }
            var c=new PreparedMovementChange(id,player,actor,session);var next=c.After;
            double elapsed=_time.GetElapsedTime(next.LastTick,now).TotalSeconds;next.LastTick=now;
            if(!double.IsFinite(elapsed)||elapsed<0)
            {
                if(passive)return PassiveMovementNeedsSource("clock");
                Halt(session,player,"movement_clock_invalid");transientChanged.Add(id);continue;
            }
            next.PendingMoveSeconds=Math.Min(MaximumMoveCreditSeconds,next.PendingMoveSeconds+elapsed);
            double consumed=Math.Min(next.PendingMoveSeconds,AdventureNavigation.TickSeconds);
            next.PendingMoveSeconds-=consumed;
            double budget=consumed*AdventureNavigation.Speed;AdventurePosition position=player.Position;
            bool stopped=false;int transitions=0;
            List<Passive1228MoveSegment> segments=[];List<Passive1228MovementAdvance> steps=[];
            while(next.Waypoints.Count>0&&budget>.0001&&transitions++<AdventureNavigation.MaximumTickWaypoints)
            {
                Vec3 waypoint=next.Waypoints.Peek();AdventurePosition from=position;double beforeBudget=budget;
                var step=_navigation.TryAdvance(position,waypoint,budget);
                if(step.Code.Length!=0)
                {steps.Add(new(waypoint,from,step,beforeBudget,0));code=step.Code;stopped=true;break;}
                double used=AdventureNavigation.Distance(FactionTravel.AdventureMapCatalog.Project(position),FactionTravel.AdventureMapCatalog.Project(step.Position));
                segments.Add(new(FactionTravel.AdventureMapCatalog.Project(from),FactionTravel.AdventureMapCatalog.Project(step.Position),beforeBudget,used,from,step.Position,waypoint,step.Reached,step.Code));
                steps.Add(new(waypoint,from,step,beforeBudget,used));
                position=step.Position;budget=Math.Max(0,budget-used);
                if(step.Reached)next.Waypoints.Dequeue();else if(!step.Changed)break;
            }
            bool moved=position!=player.Position;
            if(moved)
            {
                int reserved=OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(player)+FactionTravel.FactionTravelPolicy.ReservedRevisions(player);
                bool combatTestOwner=_state.CombatTestWorld?.Players.ContainsKey(id)==true;
                long playerLimit=combatTestOwner?AdventureInitialPolicy.MaximumRevision-2:AdventureInitialPolicy.MaximumRevision-reserved;
                long actorLimit=combatTestOwner?AdventureInitialPolicy.MaximumRevision-2:long.MaxValue-reserved;
                if(player.Revision>=playerLimit||actor.Revision>=actorLimit)
                {
                    if(passive)return PassiveMovementNeedsSource("revision_exhausted");
                    Halt(session,player,"movement_revision_exhausted");transientChanged.Add(id);continue;
                }
                c.AfterPosition=position;c.AfterPlayerRevision=checked(player.Revision+1);c.AfterActorRevision=checked(actor.Revision+1);
                next.ExpectedRevision=c.AfterPlayerRevision;next.ExpectedPosition=position;
            }
            if(stopped||next.Waypoints.Count==0)
            {
                if(stopped)next.RouteGeneration=checked(next.RouteGeneration+1);
                next.Waypoints.Clear();next.Destination=FactionTravel.AdventureMapCatalog.Project(position);
                next.ExpectedRevision=c.AfterPlayerRevision;next.ExpectedPosition=position;
                next.LastTick=now;next.PendingMoveSeconds=0;next.Code=stopped?code:"";
            }
            bool routeFinished=passive&&!moved&&!stopped&&session.Waypoints.Count>0&&next.Waypoints.Count==0&&
                segments.Count>0&&segments.All(x=>x.FromPosition==x.ToPosition&&x.Reached&&x.Code.Length==0);
            if(!moved&&!routeFinished)
            {
                if(passive&&(next.Waypoints.Count!=session.Waypoints.Count||stopped))
                    return PassiveMovementNeedsSource("zero_displacement_route_completion");
                if(!passive)
                { _sessions[id]=next;if(stopped||next.Waypoints.Count==0)transientChanged.Add(id); }
                // For a passive owner no discarded candidate consumes timing or
                // waypoints. The next real interval is still bounded by 100ms.
                continue;
            }
            var before=PassiveRoute(c,false);var after=PassiveRoute(c,true);
            var source=new Passive1228MovementSource(session.Token,session.LastSequence,session.RouteGeneration,
                before.State.NavigationSha256,c.PlayerRevision,c.AfterPlayerRevision,c.ActorRevision,c.AfterActorRevision,
                consumed,AdventureNavigation.Speed,Array.AsReadOnly(segments.ToArray()));
            changes.Add(c);checkpoints.Add(new(id,session.Owner,before,after,c.Position,c.AfterPosition,source,Array.AsReadOnly(steps.ToArray())));
        }
        if(changes.Count==0)return transientChanged.Order().ToArray();
        if(!StagePassive1228(changes,Array.Empty<Passive1228MovementAdmission>(),checkpoints))
            return transientChanged.Order().ToArray();
        transientChanged.UnionWith(changes.Select(c=>c.Id));return transientChanged.Order().ToArray();
    }
    private IReadOnlyList<uint> PassiveMovementNeedsSource(string reason)
    {
        // No fabricated Move/Stop or zero-distance +1 revision is emitted. The
        // Host must supply an actual lifecycle/source transition before recovery.
        _passiveFaulted=true;LastPersistenceError="passive1228_movement_source_required:"+reason;
        return Array.Empty<uint>();
    }

    // Prepared inside the same Host gate as a v2 map command. The exact future
    // session is put into that private snapshot's source record, but is not
    // visible to input until durable replacement and actor publication succeed.
    internal (AdventureMovementState State,Action Validate,Action Publish) PreparePassive1228MapRebind(
        uint id,long owner,StoredAdventurePlayer candidate)
    {
        if(!IsSaved||!TryContext(id,owner,out var held,out _,out var before,out var code))
            throw new InvalidOperationException("passive1228_transfer_movement_not_saved");
        if(candidate.CharacterId!=id||candidate.CharacterGeneration!=held.CharacterGeneration||
            candidate.Position.Map==held.Position.Map||candidate.Revision!=held.Revision+1||
            !_navigation.BindingMatches(candidate)||!_navigation.Contains(candidate.Position)||before.Waypoints.Count!=0)
            throw new InvalidOperationException("passive1228_transfer_movement_context");
        long oldRevision=held.Revision;var oldPosition=held.Position;
        var prepared=new Session(owner,candidate.CharacterGeneration,_time.GetTimestamp())
        {
            ExpectedRevision=candidate.Revision,ExpectedPosition=candidate.Position,
            Destination=FactionTravel.AdventureMapCatalog.Project(candidate.Position)
        };
        var state=Snapshot(id,candidate,prepared);
        void Validate()
        {
            if(!IsSaved||!_sessions.TryGetValue(id,out var current)||!ReferenceEquals(current,before)||
                !ReferenceEquals(_state.AdventurePlayers.GetValueOrDefault(id),held)||
                held.Revision!=oldRevision||held.Position!=oldPosition||before.Waypoints.Count!=0)
                throw new InvalidOperationException("passive1228_transfer_movement_stale");
        }
        // id already exists; this replaces one preallocated value under the gate.
        void Publish()=>_sessions[id]=prepared;
        Validate();return(state,Validate,Publish);
    }
}
