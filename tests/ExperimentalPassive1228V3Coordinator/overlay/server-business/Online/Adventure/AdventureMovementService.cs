using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.Adventure;

// The owning BusinessServer must serialize all calls with its existing gameplay gate.
// Position is only StoredAdventurePlayer.Position; path/session data is transient and
// is deliberately never persisted or resumed after disconnect, replacement or restart.
internal sealed partial class AdventureMovementService
{
    private readonly OnlineState _state;
    private readonly FactionTravel.AdventureMapCatalog _navigation;
    private readonly Action _save;
    private readonly Func<uint, string?> _admission;
    private readonly TimeProvider _time;
    private readonly Dictionary<uint, Session> _sessions = [];
    // Process-local startup witness. Even a rejected Bind attempt consumes it;
    // Unbind never recreates a new-process ownership condition.
    private bool capacityCoordinatorBindAttempted;
    internal bool CapacityCoordinatorStartupEmpty(OnlineState expected) =>
        ReferenceEquals(_state,expected) && !capacityCoordinatorBindAttempted && _sessions.Count==0 && IsSaved;
    internal IReadOnlyList<(uint CharacterId,long Owner,int Generation,string Session)> CapacityCoordinatorBindings(OnlineState expected)
    {
        if(!ReferenceEquals(_state,expected)||!IsSaved)throw new InvalidOperationException("capacity_coordinator_movement_snapshot");
        return Array.AsReadOnly(_sessions.OrderBy(x=>x.Key).Select(x=>(x.Key,x.Value.Owner,x.Value.Generation,x.Value.Token)).ToArray());
    }
    private bool _dirty;
    private readonly HashSet<uint> _dirtyActors = [];
    private long _lastScheduledTick, _lastAdmittedTick;
    // NEW bounded scheduling policy: fixed phase with 1ms admission tolerance.
    // Tolerance never grants movement time; only actual monotonic elapsed does.
    private const double ScheduleToleranceSeconds = .001;
    private const double MaximumMoveCreditSeconds = .2;
    private bool _checkpointFailed;
    private long? _lastCheckpointAttempt;
    internal bool IsSaved => !_dirty && _passivePending is null && !_passiveFaulted;
    internal string LastPersistenceError { get; private set; } = "";
    private sealed class Session(long owner, int generation, long now)
    {
        internal long Owner = owner;
        internal int Generation = generation;
        internal string Token = Guid.NewGuid().ToString("N");
        internal long LastSequence;
        internal long RouteGeneration;
        internal long LastTick = now, RateStarted = now;
        internal double PendingMoveSeconds;
        internal int RateCount;
        internal long ExpectedRevision;
        internal AdventurePosition ExpectedPosition;
        internal Queue<Vec3> Waypoints = [];
        internal Vec3 Destination;
        internal string Code = "";
    }

    internal AdventureMovementService(OnlineState state, AdventureNavigation navigation, Action save,
        Func<uint, string?> admission, TimeProvider? time = null, FactionTravel.AdventureMapCatalog? maps = null)
    {
        _state = state ?? throw new ArgumentNullException(nameof(state));
        _navigation = maps ?? new(navigation ?? throw new ArgumentNullException(nameof(navigation)), null);
        _save = save ?? throw new ArgumentNullException(nameof(save));
        _admission = admission ?? throw new ArgumentNullException(nameof(admission));
        _time = time ?? TimeProvider.System;
        _lastScheduledTick = _lastAdmittedTick = _time.GetTimestamp();
    }

    // Called only after the server establishes actual authenticated selected ownership.
    // Repeated State requests use State(), not Bind(). Even repeated Bind of the same
    // owner is stable so polling cannot invalidate an active path.
    internal AdventureMovementState Bind(uint characterId, long ownerToken)
    {
        capacityCoordinatorBindAttempted=true;
        if (ownerToken <= 0) throw new InvalidOperationException("movement_owner_invalid");
        if (!TryPlayer(characterId, out var player, out _, out string code))
            throw new InvalidOperationException(code);
        if (!_sessions.TryGetValue(characterId, out var session) ||
            session.Owner != ownerToken || session.Generation != player.CharacterGeneration)
        {
            session = new(ownerToken, player.CharacterGeneration, _time.GetTimestamp())
            {
                ExpectedRevision = player.Revision, ExpectedPosition = player.Position,
                Destination = FactionTravel.AdventureMapCatalog.Project(player.Position)
            };
            _sessions[characterId] = session;
        }
        return Snapshot(characterId, player, session);
    }
    internal AdventureMovementState? State(uint characterId, long ownerToken)
    {
        if (!TryContext(characterId, ownerToken, out var player, out _, out var session, out _)) return null;
        return Snapshot(characterId, player, session);
    }
    internal void Unbind(uint characterId, long ownerToken)
    {
        if (_sessions.TryGetValue(characterId, out var session) && session.Owner == ownerToken)
            _sessions.Remove(characterId); // Last committed position remains; no latent route survives.
    }

    // NEW read-only protocol seam. Caller MUST hold the host gameplay gate.
    // Copies are read-only and never expose the live session queue.
    internal AdventureRouteSnapshot? ReadRoute(uint id, long owner)
    {
        if (!TryContext(id, owner, out var player, out _, out var session, out _)) return null;
        return new(Snapshot(id, player, session), player.Hp > 0, session.ExpectedRevision == player.Revision && session.ExpectedPosition == player.Position, session.RouteGeneration,
            Array.AsReadOnly(session.Waypoints.ToArray()));
    }

    // NEW trusted lifecycle cancellation. Used only if a synthesized ordinary
    // Stop cannot consume another client sequence (e.g. legacy sequence exhaustion).
    // Never writes player position or asserts a failed checkpoint was saved.
    internal bool RevokeOwnedRoute(uint id,long owner)
    {
        if(!TryContext(id,owner,out var player,out _,out var session,out _))return false;
        Halt(session,player,_dirty?"movement_save_failed":"movement_session_retired");return true;
    }

    // NEW narrow handoff after an authoritative positive HP-only change under
    // the same host lock. Preserve a valid route's revision without accepting
    // an unrelated revision, moved position, replacement owner or generation.
    // No path, speed, sequence, destination or timing budget is rewritten.
    internal bool ObserveHpRevision(uint characterId,long ownerToken,int generation,long beforeRevision,long afterRevision,
        AdventurePosition position,int beforeHp,int afterHp)
    {
        if(!TryContext(characterId,ownerToken,out var player,out _,out var session,out _)||
            generation!=player.CharacterGeneration||generation!=session.Generation||
            beforeRevision<1||afterRevision!=beforeRevision+1||player.Revision!=afterRevision||
            session.ExpectedRevision!=beforeRevision||session.ExpectedPosition!=position||player.Position!=position||
            beforeHp<=0||afterHp<=beforeHp||player.Hp!=afterHp||afterHp>player.MaxHp)return false;
        session.ExpectedRevision=afterRevision;return true;
    }

    // A snapshot can say Moving=false after an unrelated revision even while a
    // stale route awaits Tick cleanup. Training requires an actually empty route.
    internal bool IsFullyStopped(uint id, long owner) => TryContext(id, owner, out _, out _, out var session, out _) && session.Waypoints.Count == 0;
    internal bool ObserveStoppedRevision(uint id, long owner, int generation, long beforeRevision, long afterRevision, AdventurePosition position)
    {
        if (!TryContext(id, owner, out var player, out _, out var session, out _) || session.Waypoints.Count != 0 ||
            session.Generation != generation || player.CharacterGeneration != generation || player.Revision != afterRevision ||
            afterRevision != beforeRevision + 1 || session.ExpectedRevision != beforeRevision || player.Position != position || session.ExpectedPosition != position) return false;
        session.ExpectedRevision = afterRevision; return true;
    }

    // Read-only admission preflight used before staged spell cancellation. It
    // changes no route, sequence, rate budget, position or canonical object.
    internal string PrepareMoveCode(uint id,long owner,AdventureMoveRequest request,bool allowOwnedSpellCheckpoint=false)
    {
        if(!TryCommand(id,owner,request,out var player,out _,out var session,out string code))return code;
        if(!IsSaved)return "movement_save_failed";
        string? denial=CanMove(id,player);
        if(denial is not null&&!(allowOwnedSpellCheckpoint&&denial=="world_save_pending"))return denial;
        if(Passive1228Owns?.Invoke(id)==true&&PassiveRateDenial(id,session,_time.GetTimestamp()) is string rateDenial)return rateDenial;
        double window=_time.GetElapsedTime(session.RateStarted,_time.GetTimestamp()).TotalSeconds;
        if(Passive1228Owns?.Invoke(id)!=true&&window is >=0 and <1&&session.RateCount>=10)return "movement_rate_limited";
        if(session.Waypoints.Count==0&&_sessions.Values.Count(s=>s.Waypoints.Count>0)>=AdventureNavigation.MaximumMovingActors)return "movement_capacity";
        return _navigation.TryPlan(player.Position,request.TargetX,request.TargetZ,out _,out code)?"":code;
    }

    internal AdventureMovementReply Move(uint selectedCharacter, long ownerToken, AdventureMoveRequest request)
    {
        if (_passivePending is not null || _passiveFaulted)
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, "movement_save_failed");
        if (Passive1228Owns?.Invoke(selectedCharacter) == true)
            return MovePassive1228(selectedCharacter, ownerToken, request);
        if (!TryCommand(selectedCharacter, ownerToken, request, out var player, out _, out var session, out string code))
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, code);
        if (_dirty) return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, "movement_save_failed");
        string? denied = CanMove(selectedCharacter, player);
        if (denied is not null) return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, denied);
        long now = _time.GetTimestamp();
        double window = _time.GetElapsedTime(session.RateStarted, now).TotalSeconds;
        if (window < 0 || window >= 1) { session.RateStarted = now; session.RateCount = 0; }
        if (session.RateCount >= 10) return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, "movement_rate_limited");
        session.RateCount++;
        if (session.Waypoints.Count == 0 && _sessions.Values.Count(s => s.Waypoints.Count > 0) >= AdventureNavigation.MaximumMovingActors)
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, "movement_capacity");
        if (!_navigation.TryPlan(player.Position, request.TargetX, request.TargetZ, out var plan, out code))
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, false, code);
        // Admission never changes canonical position; only Tick() can advance it.
        session.RouteGeneration = checked(session.RouteGeneration + 1);
        session.LastSequence = request.Sequence;
        session.ExpectedRevision = player.Revision; session.ExpectedPosition = player.Position;
        session.Waypoints = new(plan!.Waypoints); session.Destination = plan.Destination;
        // A newly accepted destination retires the previous elapsed budget.
        session.LastTick = now; session.PendingMoveSeconds = 0;
        session.Code = "";
        return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Move, true, "");
    }
    internal AdventureMovementReply Stop(uint selectedCharacter, long ownerToken, AdventureStopRequest request)
    {
        if (_passivePending is not null || _passiveFaulted)
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Stop, false, "movement_save_failed");
        if (Passive1228Owns?.Invoke(selectedCharacter) == true)
            return StopPassive1228(selectedCharacter, ownerToken, request);
        if (!TryCommand(selectedCharacter, ownerToken, request, out var player, out _, out var session, out string code))
            return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Stop, false, code);
        session.LastSequence = request.Sequence;
        Halt(session, player, _dirty ? "movement_save_failed" : "");
        // Stop always clears a route, including while a disk failure freezes the world.
        return Reply(selectedCharacter, ownerToken, request, AdventureMovementOp.Stop, true, session.Code);
    }

    // NEW fixed-phase scheduler. At most one 100ms step per admitted call, with
    // at most 200ms real elapsed credit. No client timestamps or tolerance create
    // movement time. Long stalls re-anchor; repeated same-clock calls never catch up.
    internal IReadOnlyList<uint> Tick(IReadOnlySet<uint> authenticatedSelectedCharacters)
    {
        ArgumentNullException.ThrowIfNull(authenticatedSelectedCharacters);
        if (_passivePending is not null || _passiveFaulted ||
            Passive1228Owns is not null && _sessions.Keys.Any(Passive1228Owns))
            return TickPassive1228(authenticatedSelectedCharacters);
        var changed = new HashSet<uint>();
        long now = _time.GetTimestamp();
        double scheduledElapsed = _time.GetElapsedTime(_lastScheduledTick, now).TotalSeconds;
        if (now < _lastAdmittedTick)
        {
            _lastScheduledTick = _lastAdmittedTick = now;
            foreach (var pair in _sessions)
                if (_state.AdventurePlayers.TryGetValue(pair.Key, out var held))
                { Halt(pair.Value, held, "movement_clock_invalid"); changed.Add(pair.Key); }
            return changed.Order().ToArray();
        }
        if (now <= _lastAdmittedTick || scheduledElapsed + ScheduleToleranceSeconds < AdventureNavigation.TickSeconds)
            return Array.Empty<uint>();
        // Advance the existing phase, not the callback arrival time. A late tick
        // cannot shift every following deadline and make a 99.9ms callback vanish.
        long period = checked((long)Math.Round(AdventureNavigation.TickSeconds * _time.TimestampFrequency));
        _lastScheduledTick = scheduledElapsed >= MaximumMoveCreditSeconds
            ? now : checked(_lastScheduledTick + period);
        _lastAdmittedTick = now;
        if (_dirty)
        {
            uint[] actors = _dirtyActors.ToArray();
            if (!Checkpoint()) return Array.Empty<uint>();
            changed.UnionWith(actors);
        }
        foreach (var pair in _sessions.ToArray())
        {
            uint id = pair.Key; var session = pair.Value;
            if (!authenticatedSelectedCharacters.Contains(id)) { _sessions.Remove(id); continue; }
            if (!TryPlayer(id, out var player, out var actor, out string code) ||
                session.Generation != player.CharacterGeneration)
            { _sessions.Remove(id); changed.Add(id); continue; }
            if (session.Waypoints.Count == 0) { session.LastTick = now; session.PendingMoveSeconds = 0; continue; }
            string? denied = CanMove(id, player);
            if (denied is not null) { Halt(session, player, denied); changed.Add(id); continue; }
            if (session.ExpectedRevision != player.Revision || session.ExpectedPosition != player.Position)
            { Halt(session, player, "movement_authority_changed"); changed.Add(id); continue; }
            double elapsed = _time.GetElapsedTime(session.LastTick, now).TotalSeconds;
            session.LastTick = now;
            if (!double.IsFinite(elapsed) || elapsed < 0)
            { Halt(session, player, "movement_clock_invalid"); changed.Add(id); continue; }
            session.PendingMoveSeconds = Math.Min(MaximumMoveCreditSeconds, session.PendingMoveSeconds + elapsed);
            double consumedSeconds = Math.Min(session.PendingMoveSeconds, AdventureNavigation.TickSeconds);
            session.PendingMoveSeconds -= consumedSeconds;
            double budget = consumedSeconds * AdventureNavigation.Speed;
            AdventurePosition position = player.Position;
            bool stopped = false;
            int transitions = 0;
            while (session.Waypoints.Count > 0 && budget > .0001 && transitions++ < AdventureNavigation.MaximumTickWaypoints)
            {
                var step = _navigation.TryAdvance(position, session.Waypoints.Peek(), budget);
                if (step.Code.Length != 0) { code = step.Code; stopped = true; break; }
                double used = AdventureNavigation.Distance(FactionTravel.AdventureMapCatalog.Project(position), FactionTravel.AdventureMapCatalog.Project(step.Position));
                position = step.Position; budget = Math.Max(0, budget - used);
                if (step.Reached) session.Waypoints.Dequeue();
                else if (!step.Changed) break;
            }
            if (position != player.Position)
            {
                int reserved = OrdinaryStorage.OrdinaryStoragePolicy.ReservedRevisions(player) + FactionTravel.FactionTravelPolicy.ReservedRevisions(player);
                bool combatTestOwner=_state.CombatTestWorld?.Players.ContainsKey(id)==true;
                long playerLimit=combatTestOwner?AdventureInitialPolicy.MaximumRevision-2:AdventureInitialPolicy.MaximumRevision-reserved;
                long actorLimit=combatTestOwner?AdventureInitialPolicy.MaximumRevision-2:long.MaxValue-reserved;
                if (player.Revision >= playerLimit || actor.Revision >= actorLimit)
                { Halt(session, player, "movement_revision_exhausted"); changed.Add(id); continue; }
                // Single same-map authority commit, never a NewWorld/arrival receipt.
                // No source callback runs between these writes and the whole-state save.
                player.Position = position; player.Revision = checked(player.Revision + 1);
                actor.Map = position.Map; actor.X = position.ScriptX; actor.Y = position.ScriptY;
                actor.Revision = checked(actor.Revision + 1);
                session.ExpectedRevision = player.Revision; session.ExpectedPosition = position;
                _dirty = true; _dirtyActors.Add(id); changed.Add(id);
            }
            if (stopped) { Halt(session, player, code); changed.Add(id); }
            else if (session.Waypoints.Count == 0)
            { Halt(session, player, "", retireRoute: false); changed.Add(id); }
        }
        // The complete movement batch shares ONE whole-state save, regardless of
        // actor count. Nominal 10Hz fixed-phase batches (1ms tolerance), 32 concurrently
        // moving actors: no players-times-ticks snapshot-write amplification.
        if (_dirty && !Checkpoint())
        {
            foreach (var pair in _sessions)
                if (_state.AdventurePlayers.TryGetValue(pair.Key, out var held))
                { Halt(pair.Value, held, "movement_save_failed"); changed.Add(pair.Key); }
        }
        return changed.Order().ToArray();
    }

    internal bool Checkpoint()
    {
        if (_passiveFaulted) return false;
        if (_passivePending is not null) return CommitPassive1228Pending();
        if (!_dirty) return true;
        long now = _time.GetTimestamp();
        // Healthy commits belong to the movement phase above. Only retries of
        // failed persistence are throttled by the previous I/O attempt timestamp.
        if (_checkpointFailed && _lastCheckpointAttempt is long prior &&
            _time.GetElapsedTime(prior, now).TotalSeconds < AdventureNavigation.TickSeconds - 1e-9)
            return false;
        _lastCheckpointAttempt = now;
        try
        {
            _save();
            foreach(uint id in _dirtyActors)
                if(_sessions.TryGetValue(id,out var session)&&session.Code=="movement_save_failed")session.Code="";
            _dirty = false; _dirtyActors.Clear(); _checkpointFailed = false; LastPersistenceError = ""; return true;
        }
        catch (Exception error)
        {
            _checkpointFailed = true; LastPersistenceError = error.GetType().Name; return false;
        }
    }
    private string? CanMove(uint id, StoredAdventurePlayer player)
    {
        if (player.Hp <= 0) return "dead";
        if (player.MaxHp <= 0 || player.Hp > player.MaxHp) return "movement_player_health_invalid";
        return _admission(id);
    }
    private bool TryPlayer(uint id, out StoredAdventurePlayer player, out LearningActor actor, out string code)
    {
        player = null!; actor = null!; code = "adventure_character_required";
        if (!_state.Characters.ContainsKey(id) || !_state.AdventurePlayers.TryGetValue(id, out var held) ||
            !_state.Gameplay.Actors.TryGetValue(id, out var existing)) return false;
        if (held.CharacterId != id || held.CharacterGeneration != existing.Generation || held.Revision < 1 ||
            held.Revision > AdventureInitialPolicy.MaximumRevision || existing.Revision < 1 ||
            !_navigation.BindingMatches(held) || !_navigation.Contains(held.Position) ||
            existing.Map != held.Position.Map || existing.X != held.Position.ScriptX || existing.Y != held.Position.ScriptY)
        { code = "movement_authority_invalid"; return false; }
        player = held; actor = existing; code = ""; return true;
    }
    private bool TryContext(uint id, long owner, out StoredAdventurePlayer player, out LearningActor actor, out Session session, out string code)
    {
        session = null!;
        if (!TryPlayer(id, out player, out actor, out code)) return false;
        if (!_sessions.TryGetValue(id, out var held) || held.Owner != owner || held.Generation != player.CharacterGeneration)
        { code = "movement_session_required"; return false; }
        session = held; code = ""; return true;
    }
    private bool TryCommand(uint id, long owner, AdventureMovementCommand request,
        out StoredAdventurePlayer player, out LearningActor actor, out Session session, out string code)
    {
        if (!TryContext(id, owner, out player, out actor, out session, out code)) return false;
        if (request.Version != 1 || request.CharacterId != id || request.CharacterGeneration != player.CharacterGeneration ||
            request.PolicyId != player.MovementProfileId || request.PolicyVersion != player.MovementProfileRevision ||
            request.Session != session.Token)
        { code = "movement_context_mismatch"; return false; }
        if (request.Sequence <= session.LastSequence || request.Sequence <= 0 || request.Sequence == long.MaxValue)
        { code = "movement_sequence_stale"; return false; }
        code = ""; return true;
    }
    private void Halt(Session session, StoredAdventurePlayer player, string code, bool retireRoute = true)
    {
        if (retireRoute) session.RouteGeneration = checked(session.RouteGeneration + 1);
        session.Waypoints.Clear(); session.Destination = FactionTravel.AdventureMapCatalog.Project(player.Position);
        session.ExpectedRevision = player.Revision; session.ExpectedPosition = player.Position;
        session.LastTick = _time.GetTimestamp(); session.PendingMoveSeconds = 0; session.Code = code;
    }
    private AdventureMovementState Snapshot(uint id, StoredAdventurePlayer player, Session session)
    {
        Vec3 position = FactionTravel.AdventureMapCatalog.Project(player.Position);
        bool moving = session.Waypoints.Count > 0 && IsSaved && player.Hp > 0 &&
            session.ExpectedRevision == player.Revision && session.ExpectedPosition == player.Position;
        var descriptor = _navigation.Descriptor(player.Position.Map);
        return new()
        {
            CharacterId = id, CharacterGeneration = player.CharacterGeneration, PositionRevision = player.Revision,
            Session = session.Token, LastSequence = session.LastSequence, PolicyId = descriptor.PolicyId,
            PolicyVersion = descriptor.PolicyRevision, NavigationSha256 = descriptor.NavigationSha256,
            GsMap = player.Position.Map, ClientMap = descriptor.ClientMap, XQ16 = player.Position.XQ16,
            YQ16 = player.Position.YQ16, Position = position, Destination = moving ? session.Destination : position,
            Moving = moving, Saved = IsSaved, Speed = AdventureNavigation.Speed,
            Code = !IsSaved ? "movement_save_failed" : session.Code
        };
    }
    private AdventureMovementReply Reply(uint id, long owner, AdventureMovementCommand request, ushort op, bool accepted, string code) =>
        new() { RequestId = request.RequestId, RequestOpcode = op, Accepted = accepted, Code = code, State = State(id, owner) };
}

internal sealed record AdventureRouteSnapshot(AdventureMovementState State, bool Alive, bool AuthorityMatches, long RouteGeneration, IReadOnlyList<Vec3> RemainingWaypoints);
