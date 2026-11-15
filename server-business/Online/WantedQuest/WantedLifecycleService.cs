using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;

namespace Jianxia2.BusinessHost.WantedQuest;

// NEW coordinator: one actual player-state authority and serialized source invocations.
// 1800 wall seconds continue offline. Fired callbacks are reserved once before execution.
// Native trigger ticks and native inventory removal remain unproved. Optional NEW world
// capability executes actual source creation/dialogue/death against owned entities.
internal sealed partial class WantedLifecycleService : IDisposable
{
    internal const int MaximumProfiles = 1000, MaximumBytes = 2 * 1024 * 1024;
    internal const int InvocationReserveBytes = 32 * 1024, SnapshotGrowthReserveBytes = 64 * 1024;
    internal const int MaximumSnapshotBytes = 8 * 1024 * 1024, MaximumInventoryCells = 64;
    internal const int MaximumEvents = 64, MaximumText = 2048, MaximumEventText = 4096, MaximumHostCalls = 256;
    internal const long MaximumRevision = WantedDialogueService.MaximumRevision;
    internal const string ObserverMode = WantedTurnInService.ObserverMode;
    private static readonly Encoding Gbk = CreateEncoding();
    private static readonly HashSet<string> Entries = ["WantedOfficerMain", "Task_Confirm", "Task_Finish", "Task_Cancel", "Task_CancelConfirm", "Task_Show", "Task_Backdrop", "Taks_Exit", "Task_Exit", "TimeOut", "CreateKiller", "WantedTargetMain", "Killer_Fight", "Killer_Exit", "OnDeath"];
    private static readonly HashSet<string> RecoverableIdleEntries = ["WantedOfficerMain", "Task_Confirm", "Task_Show", "Task_Backdrop", "Taks_Exit", "Task_Exit"];
    private static readonly HashSet<string> EffectNames = ["SetTask", "date", "random", "Say", "Talk", "TaskTip", "Msg2Player", "CreateTrigger", "ContinueTimer", "RemoveTrigger", "ModifyReputation", "AddItem", "DelItem", "Earn", "CreateNpc", "SetNpcLifeTime", "SetNpcScript", "ChangeNpcToFight", "ModifyExp"];
    private static readonly HashSet<string> Stages = ["idle", "ready", "accepting", "waiting-arrival", "spawn-unsupported", "cancelled", "expired", "completed", "interrupted", "world-active"];
    internal WantedRecoveryService? Recovery { get; set; }
    internal PlayerGrowthService? Growth { get; set; }
    private readonly OnlineState _state;
    private readonly Action _save;
    private readonly TimeProvider _clock;
    private readonly Func<int, int, int> _random;
    private readonly TurnInItemCatalog _items;
    private readonly WantedTaskAccess _access;
    private readonly WantedLifecycleCatalog _catalog;
    private readonly Dictionary<int, int> _switches;
    private readonly byte[] _source;
    private readonly object _gate = new();
    private readonly Dictionary<uint, Session> _sessions = [];
    private bool _dirty, _executing, _checkpointing, _disposed;
    private sealed record Option(string Token, string Label, string Entry);
    private sealed class Session
    {
        internal required uint Owner;
        internal required int CharacterGeneration;
        internal required long ProfileGeneration;
        internal required long ActorRevision;
        internal required long Revision;
        internal required string Token;
        internal required DateTimeOffset Expires;
        internal int EntityId;
        internal long EntityGeneration, CombatRevision;
        internal string EncounterId = "";
        internal int DialogueRevision = 1;
        internal string Title = "";
        internal List<Option> Options = [];
    }
    private sealed class Invocation(StoredWantedLifecycle profile, LearningActor actor, TurnInInventory inventory, Session? session, string entry)
    {
        internal readonly StoredWantedLifecycle Profile = profile;
        internal readonly LearningActor Actor = actor;
        internal readonly TurnInInventory Inventory = inventory;
        internal readonly Session? Session = session;
        internal readonly string Entry = entry;
        internal int HostCalls;
        internal readonly HashSet<int> CreatedCompanions = [];
    }
    internal WantedLifecycleService(OnlineState state, string dataRoot, Action save, TimeProvider? clock = null, Func<int, int, int>? random = null, WantedWorldService? world = null, string? deathSourceRoot = null)
    {
        _state = state; _save = save; _clock = clock ?? TimeProvider.System;
        _random = random ?? ((min, max) => RandomNumberGenerator.GetInt32(min, checked(max + 1)));
        _items = TurnInItemCatalog.LoadCanonical();
        _access = WantedTaskAccess.LoadLifecycleVerified(Path.Combine(dataRoot, "TaskSources"));
        _catalog = WantedLifecycleSource.LoadCatalog(Path.Combine(dataRoot, "LifecycleSources"));
        _switches = new() { [_catalog.SwitchId] = _catalog.SwitchEnabled ? 1 : 0 };
        _source = WantedLifecycleSource.BuildBytes(Path.Combine(dataRoot, "LifecycleSources"));
        InitializeWorld(world, dataRoot, deathSourceRoot);
        Validate(state.WantedLifecycles, state);
        foreach (var p in state.WantedLifecycles.Values) { new TurnInInventory(p.Inventory, _items).Validate(); ValidateSelection(p); }
    }
    internal Func<int, int, int>? RandomForTest { get; set; }
    internal Action<WantedHostCall>? ObserveHostForTest { get; set; }
    internal void SetSwitchForTest(int value) { lock (_gate) { Guard(); if (value is not (0 or 1)) throw new ArgumentOutOfRangeException(nameof(value)); _switches[26] = value; } }
    internal bool IsSaved { get { lock (_gate) return !_dirty; } }
    internal bool RetryCheckpoint() { lock (_gate) { Guard(); RetrySave(); return !_dirty; } }
    internal string RecoveryCancellationAdmission(uint id) { lock (_gate) { Guard(); var p = _state.WantedLifecycles[id]; return p.Tasks[1100] is 1 or 2 ? Budget(p, Actor(id), "Task_CancelConfirm") : ""; } }
    internal WantedLifecycleReply CancelForRecovery(uint id, StoredWantedRecoveryReceipt receipt)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(id); var p = _state.WantedLifecycles[id];
            if (_dirty || !WantedRecoveryService.IsIsolated(_state, id) || p.RecoveryBlocked || p.RecoveryRequired || p.Tasks[1100] is not (1 or 2) ||
                !_state.WantedRecoveries.TryGetValue(id, out var recovery) || !ReferenceEquals(recovery.Receipt, receipt) || receipt.Phase != "Cancelling" || receipt.CancelOperationId.Length != 0)
                return Reply(id, WantedRecoveryOp.Recover, false, "wanted_recovery_cancel_unavailable");
            _sessions.Remove(id); return Execute(p, actor, null, "Task_CancelConfirm", WantedRecoveryOp.Recover);
        }
    }
    // Read-only view for the independent item journal, without retrying a shared
    // failed write or dispatching lifecycle source while a warrant VM is borrowed.
    internal WantedLifecycleStateView? WarrantView(uint actorId)
    {
        lock (_gate) { Guard(); return Reply(actorId, WantedLifecycleOp.StateRequest, false, "").State; }
    }
    internal WantedLifecycleReply State(uint actorId)
    {
        lock (_gate)
        {
            Guard(); Actor(actorId); RetrySave(); _state.WantedLifecycles.TryGetValue(actorId, out var p);
            return Reply(actorId, WantedLifecycleOp.StateRequest, p?.ScriptSucceeded == true, _dirty ? "wanted_lifecycle_save_failed" : p?.ResultCode ?? "");
        }
    }
    internal WantedLifecycleReply Open(uint actorId, WantedLifecycleOpenRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave(); ExpireSessions();
            if (_dirty) return Reply(actorId, WantedLifecycleOp.Open, false, "wanted_lifecycle_save_failed");
            if (!_state.WantedLifecycles.TryGetValue(actorId, out var p)) return Reply(actorId, WantedLifecycleOp.Open, false, "wanted_lifecycle_state_unknown");
            if (request is null || request.ProfileGeneration != p.ProfileGeneration || request.Revision < 1)
                return Reply(actorId, WantedLifecycleOp.Open, false, "wanted_lifecycle_request_malformed");
            if (IsReplay(p, WantedLifecycleOp.Open, request.Revision)) return Reply(actorId, WantedLifecycleOp.Open, p.ScriptSucceeded, p.ResultCode, ExistingDialogue(actorId));
            if (request.Revision != p.Revision) return Reply(actorId, WantedLifecycleOp.Open, false, "wanted_lifecycle_revision_stale");
            string unavailable = Availability(p, actor);
            if (unavailable.Length != 0) return Reply(actorId, WantedLifecycleOp.Open, false, unavailable);
            if (!_sessions.ContainsKey(actorId) && _sessions.Count >= 128) return Reply(actorId, WantedLifecycleOp.Open, false, "wanted_lifecycle_session_budget");
            _sessions.Remove(actorId);
            var session = NewSession(p, actor);
            return Execute(p, actor, session, "WantedOfficerMain", WantedLifecycleOp.Open);
        }
    }
    internal WantedLifecycleReply Choose(uint actorId, WantedLifecycleChooseRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave();
            if (_dirty) return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_save_failed");
            if (!_state.WantedLifecycles.TryGetValue(actorId, out var p)) return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_state_unknown");
            if (request is null || request.ProfileGeneration != p.ProfileGeneration || request.Revision < 1 || !TokenValid(request.Session) || !TokenValid(request.Option) || request.DialogueRevision < 1)
                return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_request_malformed");
            if (IsReplay(p, WantedLifecycleOp.Choose, request.Revision) && p.AcceptedSession == request.Session && p.AcceptedOption == request.Option && p.AcceptedDialogueRevision == request.DialogueRevision)
                return Reply(actorId, WantedLifecycleOp.Choose, p.ScriptSucceeded, p.ResultCode, ExistingDialogue(actorId));
            if (p.Revision != request.Revision) return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_revision_stale");
            if (!_sessions.TryGetValue(actorId, out var session) || session.EntityId != 0 || session.Token != request.Session || session.DialogueRevision != request.DialogueRevision)
                return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_session_stale");
            if (_clock.GetUtcNow() >= session.Expires) { _sessions.Remove(actorId); return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_session_expired"); }
            if (session.Owner != actorId || session.CharacterGeneration != actor.Generation || session.ProfileGeneration != p.ProfileGeneration || session.ActorRevision != actor.Revision || session.Revision != p.Revision)
            { _sessions.Remove(actorId); return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_context_stale"); }
            var option = session.Options.SingleOrDefault(x => x.Token == request.Option);
            if (option is null) return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_option_stale");
            string unavailable = Availability(p, actor);
            if (unavailable.Length != 0) return Reply(actorId, WantedLifecycleOp.Choose, false, unavailable);
            if (option.Entry == "Task_Confirm" && ((p.RecoveryRequired && !CanRetryAcceptance(p)) || p.Tasks[1100] != 0 || Live(p.Timer500) || Live(p.Region600)))
                return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_recovery_required");
            if (option.Entry == "Task_Finish" && p.VerificationBinding.Kind == "unknown")
                return Reply(actorId, WantedLifecycleOp.Choose, false, "wanted_lifecycle_binding_unknown");
            _sessions.Remove(actorId); session.Options.Clear(); session.Title = "";
            return Execute(p, actor, session, option.Entry, WantedLifecycleOp.Choose, request);
        }
    }
    internal WantedLifecycleReply Close(uint actorId, WantedLifecycleCloseRequest request)
    {
        lock (_gate)
        {
            Guard(); Actor(actorId); RetrySave();
            if (!_state.WantedLifecycles.TryGetValue(actorId, out var p)) return Reply(actorId, WantedLifecycleOp.Close, false, "wanted_lifecycle_state_unknown");
            if (request is null || request.ProfileGeneration != p.ProfileGeneration || request.Revision != p.Revision)
                return Reply(actorId, WantedLifecycleOp.Close, false, "wanted_lifecycle_revision_stale");
            if (_sessions.TryGetValue(actorId, out var session) && session.EntityId == 0) _sessions.Remove(actorId);
            return Reply(actorId, WantedLifecycleOp.Close, !_dirty, _dirty ? "wanted_lifecycle_save_failed" : "");
        }
    }
    // Called from the server's serialized clock poll, including while an owner is offline.
    // No client opcode accepts a deadline or timeout dispatch.
    internal IReadOnlyList<uint> TickDue()
    {
        lock (_gate)
        {
            Guard(); if (Recovery?.IsSaved == false || Growth?.IsSaved == false) return []; RetrySave(); if (_dirty) return [];
            var changed = new List<uint>(); var now = _clock.GetUtcNow();
            foreach (var p in _state.WantedLifecycles.Values.Where(p => p.Timer500 is { State: "running", DeadlineUtc: not null } t && t.DeadlineUtc <= now).ToArray())
            {
                if (p.RecoveryBlocked || WantedRecoveryService.IsIsolated(_state, p.CharacterId) || PlayerGrowthService.IsIsolated(_state, p.CharacterId)) continue;
                long before = p.Revision; _sessions.Remove(p.CharacterId);
                Execute(p, Actor(p.CharacterId), null, "TimeOut", WantedLifecycleOp.Changed, trigger: p.Timer500);
                if (p.Revision != before) changed.Add(p.CharacterId);
                if (_dirty) break;
            }
            return changed;
        }
    }
    // NEW authoritative map-entry policy, only after server actor.Map actually changed.
    // A client-provided destination is never passed here or treated as arrival.
    internal bool ObserveAuthoritativeMap(uint actorId, int previousMap)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave();
            if (_dirty || actor.Map == previousMap || !_state.WantedLifecycles.TryGetValue(actorId, out var p) || p.RecoveryBlocked ||
                (WantedRecoveryService.IsIsolated(_state, actorId) || PlayerGrowthService.IsIsolated(_state, actorId)) || p.Region600 is not { State: "registered" } region || actor.Map != region.TargetMap) return false;
            if (p.Timer500 is { State: "running", DeadlineUtc: not null } t && t.DeadlineUtc <= _clock.GetUtcNow())
            { long before = p.Revision; Execute(p, actor, null, "TimeOut", WantedLifecycleOp.Changed, trigger: t); return p.Revision != before; }
            _sessions.Remove(actorId); long revision = p.Revision;
            Execute(p, actor, null, "CreateKiller", WantedLifecycleOp.Changed, trigger: region);
            return p.Revision != revision;
        }
    }
    // Replay only the persisted receipt of an actual authoritative map transition.
    // Later movement cannot erase that earlier arrival; it never substitutes a client map.
    internal bool ObserveAuthoritativeMapEntry(StoredWantedMapEntry receipt)
    {
        lock (_gate)
        {
            Guard(); RetrySave();
            if (_dirty || receipt is null || !_state.WantedMapEntries.TryGetValue(receipt.CharacterId, out var stored) || !ReferenceEquals(stored, receipt) ||
                !_state.Gameplay.Actors.TryGetValue(receipt.CharacterId, out var actor) || !_state.Characters.ContainsKey(receipt.CharacterId) ||
                actor.Id != receipt.CharacterId || actor.Generation != receipt.CharacterGeneration || receipt.ActorRevision < 2 || actor.Revision < receipt.ActorRevision ||
                (actor.Revision == receipt.ActorRevision && actor.Map != receipt.EnteredMap) ||
                receipt.PreviousMap == receipt.EnteredMap || !WantedLifecycleWorlds.All.Contains(receipt.PreviousMap) ||
                !WantedLifecycleWorlds.Source.Contains(receipt.EnteredMap) || !_state.WantedLifecycles.TryGetValue(receipt.CharacterId, out var p) ||
                p.CharacterId != receipt.CharacterId || p.CharacterGeneration != receipt.CharacterGeneration || p.ProfileGeneration != receipt.ProfileGeneration ||
                receipt.ProfileRevision < 2 || p.Revision < receipt.ProfileRevision || p.RecoveryBlocked || WantedRecoveryService.IsIsolated(_state, receipt.CharacterId) || PlayerGrowthService.IsIsolated(_state, receipt.CharacterId) ||
                p.Region600 is not { State: "registered" } region || region.Handle != receipt.RegionHandle ||
                region.RegistrationId != receipt.RegionRegistrationId || region.TargetMap != receipt.EnteredMap)
                return false;
            _sessions.Remove(receipt.CharacterId); long revision = p.Revision;
            if (p.Timer500 is { State: "running", DeadlineUtc: not null } timer && timer.DeadlineUtc <= _clock.GetUtcNow())
                Execute(p, actor, null, "TimeOut", WantedLifecycleOp.Changed, trigger: timer);
            else
                Execute(p, actor, null, "CreateKiller", WantedLifecycleOp.Changed, trigger: region);
            return p.Revision != revision;
        }
    }
    internal void Detach(uint actorId) { lock (_gate) { Guard(); _sessions.Remove(actorId); } }
    internal void CloseAll() { lock (_gate) { Guard(); _sessions.Clear(); } }
    public void Dispose() { lock (_gate) { if (_disposed) return; Guard(); _sessions.Clear(); _disposed = true; } }

    private WantedLifecycleReply Execute(StoredWantedLifecycle p, LearningActor actor, Session? session, string entry, ushort opcode,
        WantedLifecycleChooseRequest? choice = null, StoredWantedTrigger? trigger = null,
        StoredWantedWorldOperation? worldOperation = null, WantedCombatChooseRequest? targetChoice = null, StoredWantedDeathReceipt? death = null)
    {
        if (entry == "CreateKiller" && _world is not null)
        {
            string admission = SpawnAdmission(p);
            if (admission.Length != 0) return Reply(p.CharacterId, opcode, false, admission);
            worldOperation = new() { Kind = "spawn", EncounterId = p.Region600!.RegistrationId };
        }
        string budget = Budget(p, actor, entry);
        if (budget.Length != 0) return Reply(p.CharacterId, opcode, false, budget);
        bool captureRecovery = entry == "Task_Confirm" && Recovery?.AcceptanceCandidate(p) == true;
        var recovery = RecoveryProof(p);
        if (recovery is not null) p.PreActiveFailure = recovery;
        p.OperationId = Token();
        if (opcode == WantedRecoveryOp.Recover) _state.WantedRecoveries[p.CharacterId].Receipt!.CancelOperationId = p.OperationId;
        p.AcceptedOpcode = opcode; p.AcceptedRevision = p.Revision; p.Revision++; actor.Revision++;
        p.AcceptedSession = choice?.Session ?? targetChoice?.Session ?? ""; p.AcceptedOption = choice?.Option ?? targetChoice?.Option ?? ""; p.AcceptedDialogueRevision = choice?.DialogueRevision ?? targetChoice?.DialogueRevision ?? 0;
        p.WorldOperation = worldOperation;
        p.PendingEntry = entry; p.PendingEffect = ""; p.ScriptSucceeded = false; p.ResultCode = "wanted_lifecycle_interrupted_call";
        p.Events.Clear(); p.NextEventSequence = 1; p.Draws.Clear();
        // The dispatch reservation survives a crash before any source instruction.
        if (trigger is not null) { trigger.State = "fired"; trigger.DispatchOperationId = p.OperationId; }
        if (entry == "Task_Confirm") { Recovery?.BeginAcceptance(p); p.Stage = "accepting"; p.Selection = null; p.RecoveryRequired = true; }
        if (entry == "Task_Finish" || worldOperation is not null) p.RecoveryBlocked = true;
        if (entry is "TimeOut" or "Task_CancelConfirm") p.RecoveryBlocked = true;
        _dirty = true;
        try { Checkpoint(); }
        catch (Exception ex) when (PersistenceError(ex)) { return Reply(p.CharacterId, opcode, false, "wanted_lifecycle_save_failed"); }
        bool success = false; string code = ""; _executing = true;
        try
        {
            if (death is not null) _world!.BeginDeath(p.CharacterId, death.EntityId, death.EntityGeneration, p.OperationId);
            var invocation = new Invocation(p, actor, new TurnInInventory(p.Inventory, _items), session, entry);
            using var vm = new WantedLuaVm(call => Host(invocation, call));
            var load = vm.Load(SourceFor(worldOperation));
            if (!load.Success) code = "wanted_lifecycle_source_load_failed";
            else
            {
                success = death is null ? vm.Invoke(p.CharacterId, entry).Success : vm.InvokeDeath(p.CharacterId, death.EntityId).Success;
                if (!success) code = _dirty ? "wanted_lifecycle_save_failed" :
                    vm.LastHostError?.Contains("wanted_lifecycle_world_creation_unsupported", StringComparison.Ordinal) == true ? "wanted_lifecycle_world_creation_unsupported" : "wanted_lifecycle_script_failed";
            }
        }
        catch (Exception ex) when (ex is InvalidDataException or InvalidOperationException or IOException or UnauthorizedAccessException or OverflowException)
        { code = _dirty ? "wanted_lifecycle_save_failed" : "wanted_lifecycle_script_failed"; }
        finally { _executing = false; }
        p.ScriptSucceeded = success; p.ResultCode = code;
        if (success)
        {
            p.PendingEntry = ""; p.PendingEffect = "";
            if (worldOperation is not null)
            {
                p.RecoveryBlocked = false; p.RecoveryRequired = false; p.PreActiveFailure = null;
                p.Stage = WorldStage(p);
            }
            if (entry == "Task_Confirm") { p.Stage = p.Tasks[1100] == 1 ? "waiting-arrival" : "idle"; p.RecoveryRequired = false; p.PreActiveFailure = null; Recovery?.CompleteAcceptance(p, captureRecovery); }
            if (entry is "TimeOut" or "Task_CancelConfirm") { p.Stage = entry == "TimeOut" ? "expired" : "cancelled"; p.RecoveryRequired = false; p.RecoveryBlocked = false; p.PreActiveFailure = null; }
            if (entry == "Task_Finish") { if (p.Tasks[1100] == 0) p.Stage = "completed"; p.RecoveryBlocked = false; p.PreActiveFailure = null; }
        }
        else
        {
            p.RecoveryRequired = true;
            p.PreActiveFailure = RecoveryProof(p);
            p.Stage = code == "wanted_lifecycle_world_creation_unsupported" ? "spawn-unsupported" : "interrupted";
        }
        _dirty = true;
        try
        {
            if (death is not null && _world!.IsSaved && death.State == "dispatching")
                _world.CompleteDeath(p.CharacterId, death.EntityId, death.EntityGeneration, success, code);
            Checkpoint();
        } catch (Exception ex) when (PersistenceError(ex)) { code = "wanted_lifecycle_save_failed"; }
        if (success && !_dirty && session is not null && session.Options.Count > 0)
        {
            session.ActorRevision = actor.Revision; session.Revision = p.Revision;
            if (session.EntityId != 0) session.CombatRevision = _world!.Snapshot(p.CharacterId).CombatRevision;
            // Every callback menu gets a fresh ownership token; old menu receipt cannot select it.
            session.Token = Token(); session.DialogueRevision++; _sessions[p.CharacterId] = session;
        }
        return Reply(p.CharacterId, opcode, success, code, success && !_dirty && session is { Title.Length: > 0 } ? View(session) : null);
    }

    private WantedValue[] Host(Invocation i, WantedHostCall call)
    {
        var p = i.Profile;
        if (++i.HostCalls > MaximumHostCalls || call.Player != p.CharacterId || Actor(p.CharacterId).Generation != p.CharacterGeneration)
            throw new InvalidOperationException("wanted_lifecycle_host_context");
        ObserveHostForTest?.Invoke(call);
        if (p.WorldOperation is not null && WorldHost(i, call) is { } worldResult) return worldResult;
        void Count(int n) { if (call.Arguments.Count != n) throw new InvalidDataException("wanted_lifecycle_host_arity:" + call.Name); }
        int Int(int n) => WantedTaskAccess.ToInt32(call.Arguments[n]);
        string Text(int n) => Decode(call.Arguments[n].RequireBytes());
        WantedValue[] Number(long n) => [WantedValue.Num(n)];
        switch (call.Name)
        {
            case "GetTask":
                Count(1); int task = Int(0);
                if (!_access.Allows(task) || !p.Tasks.TryGetValue(task, out long value)) throw new InvalidOperationException("wanted_lifecycle_task_unknown");
                return Number(value);
            case "SetTask":
                Count(2); int id = WantedTaskAccess.ToInt32(call.Arguments[0], true); int next = Int(1);
                if (!_access.Allows(id) || !p.Tasks.TryGetValue(id, out long old) || !p.TaskAccessCodes.TryGetValue(id, out int access) || access != 0)
                    throw new InvalidOperationException("wanted_lifecycle_task_unknown");
                if (p.MissionSlots.Count != 36 || p.MissionSlots.Any(x => x > 0) || p.TaskObserverMode != ObserverMode || (id == 0 && old != 0))
                    throw new InvalidOperationException("wanted_lifecycle_task_observer_unsupported");
                if (id == 1100 && next is < 0 or > 2) throw new InvalidDataException("wanted_lifecycle_state_domain");
                Reserve(p, call.Name); p.Tasks[id] = next;
                if (i.Entry == "Task_Confirm" && id == 1101) p.Selection = Selection(p);
                Effect(p, "SetTask", "old=" + old.ToString(CultureInfo.InvariantCulture) + "; NEW owned task state", id, next); return [];
            case "GetWorldPos": Count(0); return [WantedValue.Num(i.Actor.Map), WantedValue.Num(i.Actor.X), WantedValue.Num(i.Actor.Y)];
            case "GetLevel": Count(0); return Number(i.Actor.Level);
            case "IsSubSystemOpen":
                Count(1); if (!_switches.TryGetValue(Int(0), out int enabled)) throw new InvalidOperationException("wanted_lifecycle_switch_unknown"); return Number(enabled);
            case "GetTime":
                Count(0); long epoch = _clock.GetUtcNow().ToUnixTimeSeconds();
                if (epoch is < int.MinValue or > int.MaxValue) throw new InvalidOperationException("wanted_lifecycle_clock_domain");
                return Number(epoch);
            case "date":
                Count(1); string format = Text(0); var now = _clock.GetUtcNow().ToOffset(TimeSpan.FromMinutes(p.Calendar.OffsetMinutes));
                string formatted = format switch
                {
                    "%w" => ((int)now.DayOfWeek).ToString(CultureInfo.InvariantCulture), "%H" => now.ToString("HH", CultureInfo.InvariantCulture),
                    "%M" => now.ToString("mm", CultureInfo.InvariantCulture), "%y%m%d" => now.ToString("yyMMdd", CultureInfo.InvariantCulture),
                    "%y" => now.ToString("yy", CultureInfo.InvariantCulture), "%m" => now.ToString("MM", CultureInfo.InvariantCulture),
                    "%d" => now.ToString("dd", CultureInfo.InvariantCulture), _ => throw new InvalidDataException("wanted_lifecycle_calendar_format")
                };
                Reserve(p, call.Name); Effect(p, "Calendar", format + "=" + formatted); return [WantedValue.String(Encoding.ASCII.GetBytes(formatted))];
            case "random":
                Count(2); int min = Int(0), max = Int(1); int index = p.Draws.Count;
                (int Minimum, int Maximum) expected = i.Entry == "Task_Confirm" ? index switch
                {
                    0 => (3, _catalog.Surnames.Count + 2), 1 => (3, _catalog.Firstnames.Count + 2),
                    2 => (1, _catalog.Templates.Count(t => t.Level == LevelBucket(i.Actor.Level))),
                    3 => (1, _catalog.Positions.Count(x => x.Level <= LevelBucket(i.Actor.Level))),
                    _ => throw new InvalidDataException("wanted_lifecycle_draw_count")
                } : i.Entry == "Task_Finish" && index == 0 ? (1, 10000) : throw new InvalidDataException("wanted_lifecycle_draw_entry");
                if ((min, max) != expected) throw new InvalidDataException("wanted_lifecycle_draw_bounds");
                Reserve(p, call.Name); int draw = (RandomForTest ?? _random)(min, max);
                if (draw < min || draw > max) throw new InvalidDataException("wanted_lifecycle_draw_result");
                p.Draws.Add(new(min, max, draw)); Effect(p, "Random", min + ".." + max, value: draw); return Number(draw);
            case "Say":
                if (call.Arguments.Count < 2) throw new InvalidDataException("wanted_lifecycle_say_shape");
                int choices = Int(1); if (choices is < 0 or > 6 || call.Arguments.Count != choices + 2) throw new InvalidDataException("wanted_lifecycle_say_choices");
                string title = Text(0); var options = new List<Option>();
                for (int n = 0; n < choices; n++)
                {
                    string raw = Text(n + 2); int slash = raw.LastIndexOf('/');
                    if (slash < 1 || !MenuEntryAllowed(i, raw[(slash + 1)..]))
                        throw new InvalidDataException("wanted_lifecycle_menu_callback");
                    options.Add(new(Token(), raw[..slash], raw[(slash + 1)..]));
                }
                if (choices > 0 && i.Session is null) throw new InvalidOperationException("wanted_lifecycle_session_required");
                Reserve(p, call.Name); if (i.Session is not null) { i.Session.Title = title; i.Session.Options = options; }
                Effect(p, "Say", title, value: choices); return [];
            case "Talk":
                if (call.Arguments.Count < 3 || Int(0) is < 1 or > 4 || call.Arguments.Count != Int(0) + 2 || Text(1) != "") throw new InvalidDataException("wanted_lifecycle_talk_shape");
                string talk = string.Join("\n", Enumerable.Range(2, call.Arguments.Count - 2).Select(Text));
                Reserve(p, call.Name); Effect(p, "Talk", talk); return [];
            case "TaskTip": case "Msg2Player":
                Count(1); string message = Text(0); Reserve(p, call.Name); Effect(p, call.Name, message); return [];
            case "CreateTrigger":
                Count(3); int kind = Int(0), triggerId = Int(1), custom = Int(2);
                if (p.NextTriggerHandle > int.MaxValue) throw new InvalidOperationException("wanted_lifecycle_handle_exhausted");
                int map = 0; string callback;
                if (kind == 1 && triggerId == _catalog.TimerTriggerId && custom == 500 && !Live(p.Timer500)) callback = "TimeOut";
                else if (kind == 2 && custom == 600 && !Live(p.Region600) && p.Selection is not null &&
                    _catalog.Triggers.Any(t => t.TriggerId == triggerId && t.MapId == p.Selection.Map)) { callback = "CreateKiller"; map = p.Selection.Map; }
                else throw new InvalidDataException("wanted_lifecycle_trigger_binding");
                Reserve(p, call.Name);
                var registration = new StoredWantedTrigger { Handle = p.NextTriggerHandle++, CustomId = custom, TriggerId = triggerId,
                    TargetMap = map, Callback = callback, RegistrationId = Token() };
                if (custom == 500) p.Timer500 = registration; else p.Region600 = registration;
                Effect(p, "CreateTrigger", "NEW registry custom=" + custom + "; source=" + triggerId, value: registration.Handle); return Number(registration.Handle);
            case "GetTrigger":
                Count(1); int key = Int(0); if (key is not (500 or 600)) throw new InvalidDataException("wanted_lifecycle_trigger_custom");
                // NEW registry lookup: absent/cancelled resources return 0, and removal of 0 is a no-op.
                var found = key == 500 ? p.Timer500 : p.Region600;
                return Number(found is null || found.State == "cancelled" ? 0 : found.Handle);
            case "ContinueTimer":
                Count(1); if (p.Timer500 is not { State: "registered" } timer || timer.Handle != Int(0)) throw new InvalidDataException("wanted_lifecycle_timer_identity");
                var start = _clock.GetUtcNow(); var deadline = start.AddSeconds(_catalog.TimerSeconds);
                Reserve(p, call.Name); timer.StartedAtUtc = start; timer.DeadlineUtc = deadline; timer.State = "running";
                Effect(p, "ContinueTimer", "NEW wall-clock seconds=1800; offline continues", value: timer.Handle); return [];
            case "RemoveTrigger":
                Count(1); long handle = Int(0); var removed = new[] { p.Timer500, p.Region600 }.SingleOrDefault(t => t is not null && t.Handle == handle);
                if (handle != 0 && removed is null) throw new InvalidDataException("wanted_lifecycle_trigger_identity");
                Reserve(p, call.Name); if (removed is not null && removed.State != "fired") removed.State = "cancelled";
                Effect(p, "RemoveTrigger", removed is null ? "NEW absent resource no-op" : "custom=" + removed.CustomId, value: handle); return [];
            case "GetReputation": Count(0); return Number(p.Reputation);
            case "ModifyReputation":
                Count(2); int delta = Int(0); if (Int(1) != 0 || delta is not (-2 or -1 or 0 or 10) || p.Reputation + delta is < int.MinValue or > int.MaxValue)
                    throw new InvalidDataException("wanted_lifecycle_reputation_domain");
                Reserve(p, call.Name); p.Reputation += delta; Effect(p, call.Name, "NEW owned reputation", value: delta); return [];
            case "GetFreeItemRoom": Count(0); return Number(i.Inventory.FreeCells);
            case "GetMaxItemWeight": Count(0); return Number(i.Inventory.MaximumWeight);
            case "GetCurItemWeight": Count(0); return Number(i.Inventory.CurrentWeight);
            case "GetItemCount":
                Count(3); if (Int(0) != 2 || Int(1) != 0 || Int(2) != 338) throw new InvalidDataException("wanted_lifecycle_item_count_shape");
                return Number(i.Inventory.Count(2, 0, 338));
            case "AddItem":
                var args = call.Arguments.Select(v => v.Kind == 0 ? (double?)null : v.Kind == 1 ? v.Integer : v.Kind == 2 ? v.Number : throw new InvalidDataException("wanted_lifecycle_item_argument")).ToArray();
                Reserve(p, call.Name); var added = args.Length == 5 && args[0] == 2 && args[1] == 0 && args[2] == 338 ? i.Inventory.AddWarrant(args) : i.Inventory.AddItem(args);
                Effect(p, "AddItem", "NEW actual inventory; return=" + added.ReturnCode, value: added.ItemIndex);
                return [WantedValue.Num(added.ReturnCode), WantedValue.Num(added.ItemIndex)];
            case "DelItem":
                Count(5); if (Int(0) != 2 || Int(1) != 0 || Int(2) != 338 || Int(3) != 1 || Int(4) != 1) throw new InvalidDataException("wanted_lifecycle_item_delete_shape");
                Reserve(p, call.Name); int deleted = i.Inventory.Remove(2, 0, 338, 1, 1);
                Effect(p, "DelItem", "NEW held-instance removal; native raw74 mapping unknown", value: deleted); return Number(deleted);
            case "Earn":
                Count(1); if (Int(0) != 20000 || i.Actor.Economy?.Cash is not long cash || cash > long.MaxValue - 20000) throw new InvalidDataException("wanted_lifecycle_cash_domain");
                Reserve(p, call.Name); i.Actor.Economy.Cash = cash + 20000; Effect(p, call.Name, "NEW actual shared wallet", value: 20000); return [];
            case "GetName": Count(0); return [WantedValue.String(Gbk.GetBytes(_state.Characters[p.CharacterId].Name))];
            case "GetWantedVerificationBinding":
                Count(0); if (p.VerificationBinding.Kind == "unknown") throw new InvalidOperationException("wanted_lifecycle_binding_unknown");
                return p.VerificationBinding.Kind == "known-nil" ? [WantedValue.Nil] : Number(p.VerificationBinding.TaskId!.Value);
            case "CreateNpc":
                Count(9); throw new InvalidOperationException("wanted_lifecycle_world_creation_unsupported");
            case "SetNpcLifeTime": case "SetNpcScript":
                throw new InvalidOperationException("wanted_lifecycle_world_creation_unsupported");
            default: throw new InvalidOperationException("wanted_lifecycle_host_api_unsupported:" + call.Name);
        }
    }

    private WantedLifecycleSelectionView Selection(StoredWantedLifecycle p)
    {
        int surname = checked((int)p.Tasks[1103]), firstname = checked((int)p.Tasks[1104]);
        int killer = checked((int)p.Tasks[1102]), position = checked((int)p.Tasks[1101]);
        var template = _catalog.Templates.Single(x => x.Id == killer);
        var where = _catalog.Positions.Single(x => x.Id == position);
        return new(surname, firstname, killer, position, _catalog.ResolveName(surname, firstname), template.Name, where.MapId, where.WorldX, where.WorldY);
    }
    private void ValidateSelection(StoredWantedLifecycle p)
    {
        if (p.Selection is null) return;
        // Selected data is retained across cancellation and completion, as source task fields are.
        if (p.Selection != Selection(p)) throw new InvalidDataException("wanted_lifecycle_selection_binding");
        if (p.Region600 is not null && !_catalog.Triggers.Any(x => x.TriggerId == p.Region600.TriggerId && x.MapId == p.Region600.TargetMap))
            throw new InvalidDataException("wanted_lifecycle_region_binding");
    }
    private void Reserve(StoredWantedLifecycle p, string effect)
    {
        if (p.PendingEffect.Length != 0 || p.Events.Count >= MaximumEvents) throw new InvalidOperationException("wanted_lifecycle_effect_budget");
        p.PendingEffect = effect; _dirty = true; Checkpoint();
    }
    private void Effect(StoredWantedLifecycle p, string kind, string text, int taskId = 0, long value = 0)
    {
        if (text.Length > MaximumText || p.Events.Sum(x => x.Text.Length) + text.Length > MaximumEventText) throw new InvalidOperationException("wanted_lifecycle_event_budget");
        p.Events.Add(new(p.NextEventSequence++, kind, text, taskId, value)); p.PendingEffect = ""; _dirty = true;
        if (p.WorldOperation is { } world && kind is "Msg2Player" or "TaskTip" or "Talk" or "Say")
            _world!.RecordSourceEffect(p.CharacterId, kind, text, world.EntityId);
        Checkpoint();
    }
    private string Budget(StoredWantedLifecycle p, LearningActor actor, string entry)
    {
        if (p.Revision >= MaximumRevision || actor.Revision == long.MaxValue) return "wanted_lifecycle_revision_budget";
        if (entry == "Task_Confirm" && Recovery?.AcceptanceAdmission(p.CharacterId) is { Length: > 0 } admission) return admission;
        uint? spending = entry is "TimeOut" or "Task_CancelConfirm" or "OnDeath" or "Killer_Fight" ? p.CharacterId : null;
        bool adds = entry == "Task_Confirm" && !OnlineSnapshotCapacity.HasLifecycleReservation(p);
        if (!OnlineSnapshotCapacity.CanAdmitActor(_state, 64, spending, adds)) return "wanted_lifecycle_actor_data_budget";
        var retired = ProjectedReceiptRetirement(p);
        long section = JsonSerializer.SerializeToUtf8Bytes(_state.WantedLifecycles, BusinessStore.Json).Length - retired.LifecycleBytes;
        long future = OnlineSnapshotCapacity.LifecycleReserveBytes(_state, InvocationReserveBytes, spending, adds) + OnlineSnapshotCapacity.RecoverySourceReserveBytes(_state, InvocationReserveBytes, spending);
        if (section + InvocationReserveBytes + future > MaximumBytes) return "wanted_lifecycle_metadata_budget";
        if (!OnlineSnapshotCapacity.CanAdmit(_state, SnapshotGrowthReserveBytes, retired.SnapshotBytes, spending, adds))
            return "wanted_lifecycle_snapshot_budget";
        return "";
    }
    private static (int LifecycleBytes, int SnapshotBytes) ProjectedReceiptRetirement(StoredWantedLifecycle p)
    {
        // Project exactly the journal replacement performed at admission, without touching
        // authoritative state. A retained failure proof may add bytes rather than retire them.
        byte[] before = JsonSerializer.SerializeToUtf8Bytes(p, BusinessStore.Json);
        var projected = JsonSerializer.Deserialize<StoredWantedLifecycle>(before, BusinessStore.Json)!;
        var recovery = RecoveryProof(p);
        if (recovery is not null) projected.PreActiveFailure = recovery;
        projected.Events.Clear(); projected.Draws.Clear(); projected.NextEventSequence = 1;
        byte[] after = JsonSerializer.SerializeToUtf8Bytes(projected, BusinessStore.Json);
        int lineDifference = before.Count(value => value == (byte)'\n') - after.Count(value => value == (byte)'\n');
        int difference = before.Length - after.Length;
        // The profile is one nesting level down in its dictionary, two in OnlineState.
        // BusinessStore.Json writes two spaces per level; strings escape embedded newlines.
        return (checked(difference + 2 * lineDifference), checked(difference + 4 * lineDifference));
    }
    private string Availability(StoredWantedLifecycle p, LearningActor actor)
    {
        if (_dirty || Recovery?.IsSaved == false || Growth?.IsSaved == false) return "wanted_lifecycle_save_failed";
        if (PlayerGrowthService.IsIsolated(_state, p.CharacterId)) return "player_growth_in_progress";
        if (WantedRecoveryService.IsIsolated(_state, p.CharacterId)) return "wanted_recovery_in_progress";
        if (p.CharacterId != actor.Id || p.CharacterGeneration != actor.Generation) return "wanted_lifecycle_context_stale";
        if (!p.OfficerAuthorized) return "wanted_lifecycle_officer_unauthorized";
        if (p.RecoveryBlocked) return "wanted_lifecycle_interrupted_call";
        if (p.Revision >= MaximumRevision || actor.Revision == long.MaxValue) return "wanted_lifecycle_revision_budget";
        return "";
    }
    private WantedLifecycleReply Reply(uint actorId, ushort opcode, bool success, string code, BusinessDialogue? dialogue = null)
    {
        var actor = Actor(actorId); WantedLifecycleStateView? view = null; StoredWantedLifecycle? p = null;
        if (_state.WantedLifecycles.TryGetValue(actorId, out p))
        {
            var inventory = new TurnInInventory(p.Inventory, _items); string availability = Availability(p, actor);
            var items = p.Inventory.Items.Select(item =>
            {
                var template = _items.Get(item.Genre, item.Detail, item.Particular);
                return new WantedTurnInItemView(item.ItemIndex.ToString(CultureInfo.InvariantCulture), item.Genre, item.Detail, item.Particular,
                    item.Quantity, item.RawStatus, template.Name, template.Weight);
            }).ToArray();
            view = new(p.ProfileGeneration, p.Revision, p.ProvenanceKind + ": " + p.ProvenanceDescription, availability.Length == 0, availability,
                actor.Economy!.Cash!.Value, p.Reputation, new Dictionary<int, long>(p.Tasks), items,
                inventory.FreeCells, inventory.CurrentWeight, inventory.MaximumWeight, p.PendingEntry, p.Stage, p.Selection, TriggerView(p.Timer500), TriggerView(p.Region600));
        }
        var result = new WantedLifecycleReply { CharacterId = actorId, Generation = actor.Generation,
            ProfileGeneration = p?.ProfileGeneration ?? 0, Revision = p?.Revision ?? 0, RequestOpcode = opcode,
            ScriptSucceeded = success && p is not null, Saved = !_dirty, Code = code.Length == 0 && p is null ? "wanted_lifecycle_state_unknown" : code,
            State = view, Dialogue = dialogue, Events = p?.Events.ToArray() ?? [] };
        // Keep the fully populated typed state within the actual frame, including request ID.
        if (WireJson.Encode(result with { RequestId = new string('a', 64) }).Length > FrameCodec.MaxPayload)
            throw new InvalidDataException("wanted_lifecycle_wire_budget");
        return result;
    }
    private static WantedLifecycleTriggerView? TriggerView(StoredWantedTrigger? t) => t is null ? null : new(t.Handle, t.CustomId, t.TriggerId, t.State, t.StartedAtUtc, t.DeadlineUtc, t.Callback);
    private Session NewSession(StoredWantedLifecycle p, LearningActor actor) => new() { Owner = p.CharacterId, CharacterGeneration = actor.Generation,
        ProfileGeneration = p.ProfileGeneration, ActorRevision = actor.Revision, Revision = p.Revision, Token = Token(), Expires = _clock.GetUtcNow().AddMinutes(2) };
    private BusinessDialogue? ExistingDialogue(uint id) => _sessions.TryGetValue(id, out var s) && s.EntityId == 0 && s.Expires > _clock.GetUtcNow() ? View(s) : null;
    private static BusinessDialogue View(Session s) => new(s.Token, s.DialogueRevision, s.Title, s.Options.Select(x => new BusinessOption(x.Token, x.Label, true, null)).ToArray());
    private static bool IsReplay(StoredWantedLifecycle p, ushort opcode, long revision) => p.OperationId.Length != 0 && p.AcceptedOpcode == opcode && p.AcceptedRevision == revision;
    private static bool CanRetryAcceptance(StoredWantedLifecycle p) => p.PreActiveFailure is not null && !p.RecoveryBlocked &&
        p.Tasks[1100] == 0 && !Live(p.Timer500) && !Live(p.Region600);
    private static StoredWantedAcceptanceRecovery? RecoveryProof(StoredWantedLifecycle p)
    {
        if (!RecoverableIdleEntries.Contains(p.PendingEntry) || p.ScriptSucceeded || p.RecoveryBlocked || p.Tasks[1100] != 0 ||
            Live(p.Timer500) || Live(p.Region600) || !SafePrefix(p.PendingEntry, p.PendingEffect, p.Events, p.Draws)) return null;
        return new() { Entry = p.PendingEntry, OperationId = p.OperationId, AcceptedRevision = p.AcceptedRevision, PendingEffect = p.PendingEffect,
            Draws = p.Draws.ToList(), Events = p.Events.ToList() };
    }
    private static bool SafePrefix(string? entry, string? pending, List<WantedEventView>? events, List<StoredWantedDraw>? draws)
    {
        if (entry is null || !RecoverableIdleEntries.Contains(entry) || pending is null || events is null || events.Count > 20 || draws is null || draws.Count > 4) return false;
        bool main = entry == "WantedOfficerMain", accept = entry == "Task_Confirm";
        bool talk = main || accept || entry is "Task_Show" or "Task_Backdrop";
        bool Allows(string effect) => effect switch
        {
            "SetTask" or "date" or "Say" => main || accept,
            "random" => accept,
            "Talk" => talk,
            _ => false
        };
        if ((pending.Length > 0 && !Allows(pending)) || (!accept && draws.Count != 0)) return false;
        long expected = 1; int text = 0;
        foreach (var e in events)
        {
            if (e is null || e.Sequence != expected++ || e.Text is null || e.Text.Length > MaximumText) return false;
            if (e.Kind == "SetTask")
            {
                bool permitted = accept ? e.TaskId is 1101 or 1102 or 1103 or 1104 or 1108 or 1109 : main && e.TaskId is 1108 or 1115;
                if (!permitted || e.Value is < int.MinValue or > int.MaxValue) return false;
            }
            else
            {
                string effect = e.Kind switch { "Calendar" => "date", "Random" => "random", "Say" => "Say", "Talk" => "Talk", _ => "" };
                if (!Allows(effect) || e.TaskId != 0 || (e.Kind == "Say" && e.Value is < 0 or > 6)) return false;
            }
            text += e.Text.Length;
        }
        return text <= MaximumEventText && draws.All(d => d is not null && d.Minimum >= 1 && d.Maximum >= d.Minimum && d.Value >= d.Minimum && d.Value <= d.Maximum);
    }
    private static bool Live(StoredWantedTrigger? t) => t is { State: "registered" or "running" };
    private static int LevelBucket(int level) => level < 10 ? 10 : level > 70 ? 70 : level / 10 * 10;
    private void ExpireSessions() { foreach (var id in _sessions.Where(x => x.Value.Expires <= _clock.GetUtcNow()).Select(x => x.Key).ToArray()) _sessions.Remove(id); }
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) && actor.Id == id ? actor : throw new InvalidOperationException("wanted_lifecycle_actor_unowned");
    private void Checkpoint()
    {
        if (_checkpointing) throw new InvalidOperationException("wanted_lifecycle_service_reentry");
        _checkpointing = true;
        try { Validate(_state.WantedLifecycles, _state); _save(); _dirty = false; }
        finally { _checkpointing = false; }
    }
    private void RetrySave() { if (_dirty) try { Checkpoint(); } catch (Exception ex) when (PersistenceError(ex)) { } }
    private static bool PersistenceError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException;
    private void Guard() { if (_disposed) throw new ObjectDisposedException(nameof(WantedLifecycleService)); if (_executing || _checkpointing) throw new InvalidOperationException("wanted_lifecycle_service_reentry"); }
    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private static bool TokenValid(string? text) => text is { Length: 64 } && text.All(char.IsAsciiHexDigit);
    private static bool Metadata(string? text, int maximum) => text is { Length: > 0 } && text.Length <= maximum && !text.Any(char.IsControl);
    private static Encoding CreateEncoding() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    private static string Decode(byte[] bytes) => bytes.Length <= MaximumText * 2 ? Gbk.GetString(bytes) : throw new InvalidDataException("wanted_lifecycle_string_budget");

    internal static IReadOnlyList<uint> Import(OnlineState state, TrustedWantedLifecycleImport input, string dataRoot)
    {
        if (input is null || input.Version != 1 || input.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture" or "explicit-new-player-state") ||
            !Metadata(input.ProvenanceDescription, 512) || input.Profiles is not { Count: >= 1 and <= 100 }) throw new InvalidDataException("wanted_lifecycle_import_schema");
        var catalog = TurnInItemCatalog.LoadCanonical();
        _ = WantedTaskAccess.LoadLifecycleVerified(Path.Combine(dataRoot, "TaskSources"));
        _ = WantedLifecycleSource.LoadCatalog(Path.Combine(dataRoot, "LifecycleSources"));
        var proposal = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
        var added = new List<uint>();
        foreach (var source in input.Profiles)
        {
            if (source is null || !proposal.Characters.ContainsKey(source.CharacterId) || !proposal.Gameplay.Actors.TryGetValue(source.CharacterId, out var actor) ||
                source.CharacterGeneration != actor.Generation || proposal.WantedLifecycles.ContainsKey(source.CharacterId) || proposal.Wanted.ContainsKey(source.CharacterId) ||
                proposal.WantedTurnIns.ContainsKey(source.CharacterId) || source.Tasks is null || !source.Tasks.TryGetValue(1100, out long taskState) || taskState is not (0 or 2) ||
                (taskState == 2 && input.ProvenanceKind == "explicit-new-player-state")) throw new InvalidDataException("wanted_lifecycle_import_owner_or_state");
            var item = JsonSerializer.Deserialize<ImportedWantedLifecycle>(JsonSerializer.SerializeToUtf8Bytes(source, BusinessStore.Json), BusinessStore.Json)!;
            var profile = new StoredWantedLifecycle
            {
                CharacterId = item.CharacterId, CharacterGeneration = item.CharacterGeneration, ProfileGeneration = RandomNumberGenerator.GetInt32(1, int.MaxValue),
                ProvenanceKind = input.ProvenanceKind, ProvenanceDescription = input.ProvenanceDescription, OfficerAuthorized = item.OfficerAuthorized,
                Reputation = item.Reputation, PlayerSex = item.PlayerSex, Tasks = item.Tasks, VerificationBinding = item.VerificationBinding, Calendar = item.Calendar,
                MissionSlots = item.MissionSlots, TaskAccessCodes = item.TaskAccessCodes, TaskObserverMode = item.TaskObserverMode, Inventory = item.Inventory,
                Stage = taskState == 0 ? "idle" : "ready"
            };
            new TurnInInventory(profile.Inventory, catalog).Validate(); proposal.WantedLifecycles.Add(item.CharacterId, profile); added.Add(item.CharacterId);
        }
        Validate(proposal.WantedLifecycles, proposal);
        // Leave a worst-case invocation slot for every imported profile, so a newly admitted
        // actor cannot consume another owner's cancellation/timeout capacity.
        long reserve = checked((long)proposal.WantedLifecycles.Count * InvocationReserveBytes);
        if (JsonSerializer.SerializeToUtf8Bytes(proposal.WantedLifecycles, BusinessStore.Json).Length + reserve > MaximumBytes ||
            JsonSerializer.SerializeToUtf8Bytes(proposal, BusinessStore.Json).Length + reserve + SnapshotGrowthReserveBytes > MaximumSnapshotBytes ||
            NpcLearningService.ActorDataBytes(proposal.Gameplay) > NpcLearningService.MaximumActorDataBytes - 64)
            throw new InvalidDataException("wanted_lifecycle_import_budget");
        state.WantedLifecycles = proposal.WantedLifecycles; return added;
    }
    internal static void Validate(Dictionary<uint, StoredWantedLifecycle>? profiles, OnlineState state)
    {
        if (profiles is null || profiles.Count > MaximumProfiles) throw new InvalidDataException("wanted_lifecycle_store_schema");
        foreach (var (id, p) in profiles)
        {
            // The finite ordinary35 upgrade has a closed cash-owner domain.
            // Import validates detached proposals before publishing these profiles.
            if(state.AdventurePlayers.TryGetValue(id,out var ordinary)&&ordinary.Ordinary35Upgrade is not null)
                throw new InvalidDataException("wanted_ordinary35_upgrade_owner_unsupported");
            if (p is null || id == 0 || p.CharacterId != id || !state.Characters.TryGetValue(id, out var character) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                p.CharacterGeneration != actor.Generation || p.ProfileGeneration is < 1 or > int.MaxValue || p.Revision is < 1 or > MaximumRevision ||
                state.Wanted.ContainsKey(id) || state.WantedTurnIns.ContainsKey(id) ||
                p.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture" or "explicit-new-player-state") || !Metadata(p.ProvenanceDescription, 512) ||
                p.PlayerSex is not ("少侠" or "女侠") || p.Reputation is < int.MinValue or > int.MaxValue || actor.Economy?.Cash is null or < 0 ||
                p.Tasks is null || p.Tasks.Count != WantedTaskAccess.LifecycleIds.Count || WantedTaskAccess.LifecycleIds.Any(x => !p.Tasks.ContainsKey(x)) ||
                p.Tasks.Values.Any(x => x is < int.MinValue or > int.MaxValue) || p.Tasks[1100] is < 0 or > 2 ||
                p.VerificationBinding is null || p.VerificationBinding.Kind is not ("known-value" or "known-nil" or "unknown") || !Metadata(p.VerificationBinding.Observation, 512) ||
                (p.VerificationBinding.Kind == "known-value" ? p.VerificationBinding.TaskId is not int binding || !WantedTaskAccess.LifecycleIds.Contains(binding) : p.VerificationBinding.TaskId is not null) ||
                p.Calendar is null || p.Calendar.OffsetMinutes is < -840 or > 840 || !Metadata(p.Calendar.TimeZoneObservation, 512) ||
                p.MissionSlots is not { Count: 36 } || p.MissionSlots.Any(x => x > 0) || p.TaskObserverMode != ObserverMode ||
                p.TaskAccessCodes is null || p.TaskAccessCodes.Count != WantedTaskAccess.LifecycleIds.Count || WantedTaskAccess.LifecycleIds.Any(x => !p.TaskAccessCodes.TryGetValue(x, out int code) || code != 0) ||
                p.Inventory is null || p.Inventory.Grid is null || p.Inventory.Grid.Count > MaximumInventoryCells || p.Inventory.Items is null || p.Inventory.Items.Count > MaximumInventoryCells ||
                !Stages.Contains(p.Stage) || p.OperationId is null || p.AcceptedSession is null || p.AcceptedOption is null || p.PendingEntry is null || (p.PendingEntry.Length > 0 && !Entries.Contains(p.PendingEntry)) ||
                p.PendingEffect is null || p.PendingEffect.Length > 64 || (p.PendingEffect.Length > 0 && !EffectNames.Contains(p.PendingEffect)) ||
                p.ResultCode is null || p.ResultCode.Length > 80 || p.ResultCode.Any(c => !char.IsAsciiLetter(c) && c != '_') ||
                p.NextTriggerHandle is < 1 or > (long)int.MaxValue + 1 || p.Draws is null || p.Draws.Count > (p.WorldOperation?.Kind == "death" ? 6 : 4) || p.Draws.Any(x => x is null || x.Minimum < 1 || x.Maximum < x.Minimum || x.Value < x.Minimum || x.Value > x.Maximum) ||
                p.Events is null || p.Events.Count > MaximumEvents || p.NextEventSequence != p.Events.Count + 1)
                throw new InvalidDataException("wanted_lifecycle_profile_schema");
            try { Gbk.GetBytes(character.Name); } catch (EncoderFallbackException) { throw new InvalidDataException("wanted_lifecycle_name_encoding"); }
            ValidateWorldReceipt(p, state);
            TurnInInventory.ValidateStored(p.Inventory);
            ValidateTrigger(p.Timer500, p, 500); ValidateTrigger(p.Region600, p, 600);
            if (p.PreActiveFailure is { } recovery && (!TokenValid(recovery.OperationId) || recovery.AcceptedRevision < 1 || recovery.AcceptedRevision >= p.Revision ||
                !SafePrefix(recovery.Entry, recovery.PendingEffect, recovery.Events, recovery.Draws))) throw new InvalidDataException("wanted_lifecycle_recovery_schema");
            if (p.Timer500 is not null && p.Region600 is not null && p.Timer500.Handle == p.Region600.Handle) throw new InvalidDataException("wanted_lifecycle_trigger_duplicate");
            if (p.Selection is { } s && (s.SurnameId is < 1 or > 100 || s.FirstnameId is < 1 or > 100 || s.KillerId <= 0 || s.PositionId <= 0 || s.Map <= 0 || s.RawWorldX <= 0 || s.RawWorldY <= 0 || !Metadata(s.TargetName, 128) || !Metadata(s.TemplateName, 128)))
                throw new InvalidDataException("wanted_lifecycle_selection_schema");
            if (p.OperationId.Length == 0)
            {
                if (p.Revision != 1 || p.AcceptedRevision != 0 || p.AcceptedOpcode != 0 || p.AcceptedSession != "" || p.AcceptedOption != "" || p.AcceptedDialogueRevision != 0 || p.PendingEntry != "" || p.PendingEffect != "" ||
                    p.WorldOperation is not null || p.PreActiveFailure is not null || p.RecoveryBlocked || p.RecoveryRequired || p.ScriptSucceeded || p.ResultCode != "" || p.Draws.Count != 0 || p.Events.Count != 0 || p.Timer500 is not null || p.Region600 is not null || p.Selection is not null)
                    throw new InvalidDataException("wanted_lifecycle_unused_receipt");
            }
            else if (!TokenValid(p.OperationId) || p.AcceptedRevision != p.Revision - 1 || p.AcceptedOpcode is not (WantedLifecycleOp.Open or WantedLifecycleOp.Choose or WantedLifecycleOp.Changed or WantedCombatOp.OpenTarget or WantedCombatOp.ChooseTarget or WantedRecoveryOp.Recover) ||
                (p.AcceptedOpcode is WantedLifecycleOp.Choose or WantedCombatOp.ChooseTarget ? !TokenValid(p.AcceptedSession) || !TokenValid(p.AcceptedOption) || p.AcceptedDialogueRevision < 1 : p.AcceptedSession != "" || p.AcceptedOption != "" || p.AcceptedDialogueRevision != 0) ||
                (p.ScriptSucceeded && (p.PendingEntry != "" || p.PendingEffect != "")) || (!p.ScriptSucceeded && p.PendingEntry == ""))
                throw new InvalidDataException("wanted_lifecycle_operation_schema");
            int total = 0; long sequence = 1;
            foreach (var e in p.Events)
            {
                if (e is null || e.Sequence != sequence++ || e.Text is null || e.Text.Length > MaximumText ||
                    e.Kind is not ("SetTask" or "Calendar" or "Random" or "Say" or "Talk" or "TaskTip" or "Msg2Player" or "CreateTrigger" or "ContinueTimer" or "RemoveTrigger" or "ModifyReputation" or "AddItem" or "DelItem" or "Earn" or "CreateNpc" or "SetNpcLifeTime" or "SetNpcScript" or "ChangeNpcToFight" or "ModifyExp") ||
                    (e.Kind == "SetTask" ? !(WantedTaskAccess.LifecycleIds.Contains(e.TaskId) || p.WorldOperation?.Kind == "death" && WantedTaskAccess.CombatIds.Contains(e.TaskId)) || e.Value is < int.MinValue or > int.MaxValue : e.TaskId != 0)) throw new InvalidDataException("wanted_lifecycle_event_schema");
                total += e.Text.Length;
            }
            if (total > MaximumEventText) throw new InvalidDataException("wanted_lifecycle_event_budget");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(profiles, BusinessStore.Json).Length > MaximumBytes) throw new InvalidDataException("wanted_lifecycle_store_budget");
    }
    private static void ValidateTrigger(StoredWantedTrigger? t, StoredWantedLifecycle p, int custom)
    {
        if (t is null) return;
        if (t.Handle < 1 || t.Handle >= p.NextTriggerHandle || t.CustomId != custom || !TokenValid(t.RegistrationId) ||
            t.State is not ("registered" or "running" or "cancelled" or "fired") ||
            (custom == 500 ? t.TriggerId != 400 || t.TargetMap != 0 || t.Callback != "TimeOut" : t.TriggerId is < 1600 or > 1621 || t.TargetMap <= 0 || t.Callback != "CreateKiller" || t.State == "running") ||
            (custom == 600 && (t.StartedAtUtc is not null || t.DeadlineUtc is not null)) ||
            ((t.StartedAtUtc is null) != (t.DeadlineUtc is null)) ||
            (t.StartedAtUtc is DateTimeOffset start && (start.Offset != TimeSpan.Zero || t.DeadlineUtc!.Value.Offset != TimeSpan.Zero || t.DeadlineUtc.Value - start != TimeSpan.FromSeconds(1800))) ||
            (t.State == "running" && t.StartedAtUtc is null) ||
            (t.DispatchOperationId is null || (t.DispatchOperationId.Length > 0 && !TokenValid(t.DispatchOperationId))) || (t.State == "fired" && !TokenValid(t.DispatchOperationId)))
            throw new InvalidDataException("wanted_lifecycle_trigger_schema");
    }
}
