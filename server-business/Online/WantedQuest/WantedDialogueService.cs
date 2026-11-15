using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessHost.MonsterConfiguration;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.WantedQuest;

// NEW logical dialogue context only. No world actor, proximity, movement, combat,
// death dispatch, kill attribution, inventory or reward behavior is claimed here.
internal sealed class WantedDialogueService : IDisposable
{
    internal const int MaximumAssignments = 1000, MaximumEvents = 128, MaximumBytes = 512 * 1024,
        MaximumSessions = 128, MaximumHostCalls = 64, MaximumInvocationEvents = 16, InvocationReserveBytes = 32 * 1024;
    internal const long MaximumRevision = 1_000_000_000;
    internal static readonly TimeSpan SessionLifetime = TimeSpan.FromMinutes(2);
    private static readonly Encoding Gbk = CreateEncoding();
    private readonly OnlineState _state;
    private readonly Action _save;
    private readonly TimeProvider _clock;
    private readonly Func<int, int, int> _random;
    private readonly byte[] _source;
    private readonly object _gate = new();
    private readonly Dictionary<uint, Session> _sessions = [];
    private bool _dirty, _disposed, _executing, _checkpointing;
    private sealed record Option(string Token, string Label, string Entry);
    private sealed class Session
    {
        internal required uint Owner;
        internal required int OwnerGeneration;
        internal required long ActorRevision;
        internal required string Assignment;
        internal required long AssignmentRevision;
        internal required long TargetGeneration;
        internal required string Token;
        internal required DateTimeOffset Expires;
        internal int DialogueRevision = 1;
        internal string Title = "";
        internal List<Option> Options = [];
    }
    private sealed class Invocation(StoredWantedAssignment assignment, Session session)
    {
        internal readonly StoredWantedAssignment Assignment = assignment;
        internal readonly Session Session = session;
        internal readonly List<WantedEventView> Events = [];
        internal int HostCalls, RandomCalls;
    }

    internal WantedDialogueService(OnlineState state, WantedKillerCatalog catalog, string originalSourceRoot,
        Action save, TimeProvider? clock = null, Func<int, int, int>? random = null)
    {
        _state = state; _save = save; _clock = clock ?? TimeProvider.System;
        _random = random ?? ((minimum, maximum) => RandomNumberGenerator.GetInt32(minimum, checked(maximum + 1)));
        Validate(state.Wanted, state);
        foreach (var assignment in state.Wanted.Values) ValidateSelection(assignment, catalog);
        _source = WantedQuestSource.BuildBytes(originalSourceRoot);
    }
    internal Func<int, int, int>? RandomForTest { get; set; }
    internal bool IsSaved { get { lock (_gate) return !_dirty; } }
    // Save-only retry for the owning scheduler's shared dirty-state gate. Never
    // invokes Lua, creates dialogue, resolves an effect or repeats a source call.
    internal bool RetryCheckpoint()
    {
        lock (_gate) { Guard(); RetrySave(); return !_dirty; }
    }

    internal WantedReply State(uint actorId)
    {
        lock (_gate) { Guard(); Actor(actorId); RetrySave(); return Reply(actorId, WantedOp.StateRequest, !_dirty, _dirty ? "wanted_save_failed" : ""); }
    }
    internal WantedReply Open(uint actorId, WantedOpenRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave(); ExpireSessions();
            if (_dirty) return Reply(actorId, WantedOp.Open, false, "wanted_save_failed");
            if (!TokenValid(request.AssignmentId) || request.TargetGeneration <= 0 || request.Revision < 1)
                return Reply(actorId, WantedOp.Open, false, "wanted_open_malformed");
            if (!_state.Wanted.TryGetValue(actorId, out var assignment)) return Reply(actorId, WantedOp.Open, false, "wanted_state_unknown");
            if (assignment.AssignmentId != request.AssignmentId || assignment.Revision != request.Revision || assignment.TargetGeneration != request.TargetGeneration)
                return Reply(actorId, WantedOp.Open, false, "wanted_assignment_stale");
            string unavailable = Availability(assignment, actor);
            if (unavailable.Length != 0) return Reply(actorId, WantedOp.Open, false, unavailable);
            if (!_sessions.ContainsKey(actorId) && _sessions.Count >= MaximumSessions) return Reply(actorId, WantedOp.Open, false, "wanted_session_budget");
            _sessions.Remove(actorId);
            var session = new Session { Owner = actorId, OwnerGeneration = actor.Generation, ActorRevision = actor.Revision,
                Assignment = assignment.AssignmentId, AssignmentRevision = assignment.Revision, TargetGeneration = assignment.TargetGeneration,
                Token = Token(), Expires = _clock.GetUtcNow() + SessionLifetime };
            return Execute(actorId, assignment, session, "WantedTargetMain", WantedOp.Open);
        }
    }
    internal WantedReply Choose(uint actorId, WantedChooseRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave();
            if (_dirty) return Reply(actorId, WantedOp.Choose, false, "wanted_save_failed");
            if (!TokenValid(request.AssignmentId) || !TokenValid(request.Session) || !TokenValid(request.Option) || request.DialogueRevision < 1)
                return Reply(actorId, WantedOp.Choose, false, "wanted_choice_malformed");
            if (!_sessions.TryGetValue(actorId, out var session)) return Reply(actorId, WantedOp.Choose, false, "wanted_session_stale");
            // Invalid foreign tokens cannot retire somebody else's valid session.
            if (request.Session != session.Token || request.AssignmentId != session.Assignment || request.DialogueRevision != session.DialogueRevision)
                return Reply(actorId, WantedOp.Choose, false, "wanted_session_stale");
            if (_clock.GetUtcNow() >= session.Expires) { _sessions.Remove(actorId); return Reply(actorId, WantedOp.Choose, false, "wanted_session_expired"); }
            if (!_state.Wanted.TryGetValue(actorId, out var assignment) || session.Owner != actorId || session.OwnerGeneration != actor.Generation ||
                session.ActorRevision != actor.Revision || session.Assignment != assignment.AssignmentId || session.AssignmentRevision != assignment.Revision ||
                session.TargetGeneration != assignment.TargetGeneration || assignment.CharacterGeneration != actor.Generation)
            { _sessions.Remove(actorId); return Reply(actorId, WantedOp.Choose, false, "wanted_context_stale"); }
            var option = session.Options.SingleOrDefault(x => x.Token == request.Option);
            if (option is null) return Reply(actorId, WantedOp.Choose, false, "wanted_option_stale");
            string unavailable = Availability(assignment, actor);
            if (unavailable.Length != 0) { _sessions.Remove(actorId); return Reply(actorId, WantedOp.Choose, false, unavailable); }
            // Consume before any callback or RNG. Session never survives an accepted choice.
            _sessions.Remove(actorId); session.Options.Clear(); session.Title = "";
            return Execute(actorId, assignment, session, option.Entry, WantedOp.Choose);
        }
    }
    internal WantedReply Close(uint actorId)
    {
        lock (_gate) { Guard(); Actor(actorId); _sessions.Remove(actorId); RetrySave(); return Reply(actorId, WantedOp.Close, !_dirty, _dirty ? "wanted_save_failed" : ""); }
    }
    internal void Detach(uint actorId) { lock (_gate) { Guard(); _sessions.Remove(actorId); } }
    internal void CloseAll() { lock (_gate) { Guard(); _sessions.Clear(); } }
    public void Dispose() { lock (_gate) { if (_disposed) return; if (_executing || _checkpointing) throw new InvalidOperationException("wanted_service_reentry"); _sessions.Clear(); _disposed = true; } }

    private WantedReply Execute(uint actorId, StoredWantedAssignment assignment, Session session, string entry, ushort opcode)
    {
        if (assignment.Revision >= MaximumRevision || assignment.NextEventSequence > long.MaxValue - MaximumInvocationEvents)
            return Reply(actorId, opcode, false, "wanted_revision_budget");
        // Validate/reserve the complete event and metadata budget before running Lua.
        if (JsonSerializer.SerializeToUtf8Bytes(_state.Wanted, BusinessStore.Json).Length > MaximumBytes - InvocationReserveBytes)
            return Reply(actorId, opcode, false, "wanted_metadata_budget");
        if (!OnlineSnapshotCapacity.CanAdmit(_state, OnlineSnapshotCapacity.WantedEntryGrowthBytes))
            return Reply(actorId, opcode, false, "online_snapshot_budget");
        assignment.Revision++; assignment.PendingEntry = entry; _dirty = true;
        try { Checkpoint(); }
        catch (Exception ex) when (PersistenceError(ex)) { return Reply(actorId, opcode, false, "wanted_save_failed"); }
        var invocation = new Invocation(assignment, session);
        bool success = false; string code = ""; _executing = true;
        try
        {
            using var vm = new WantedLuaVm(call => Host(invocation, call));
            var load = vm.Load(_source);
            if (!load.Success) code = "wanted_source_load_failed";
            else
            {
                var result = vm.Invoke(actorId, entry); success = result.Success;
                if (!success) code = vm.LastHostError?.Contains("wanted_combat_unsupported", StringComparison.Ordinal) == true ? "wanted_combat_unsupported" :
                    _dirty ? "wanted_save_failed" : "wanted_script_failed";
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException or IOException or UnauthorizedAccessException)
        { code = _dirty ? "wanted_save_failed" : "wanted_script_failed"; }
        finally { _executing = false; }
        // Completed calls can be saved/retried but never executed again. A disk snapshot
        // left at the reservation remains blocked after process restart.
        if (success) assignment.PendingEntry = "";
        _dirty = true;
        try { Checkpoint(); } catch (Exception ex) when (PersistenceError(ex)) { code = "wanted_save_failed"; }
        if (success && !_dirty && session.Options.Count > 0)
        {
            session.AssignmentRevision = assignment.Revision;
            _sessions[actorId] = session;
        }
        return Reply(actorId, opcode, success, code, success && !_dirty && session.Title.Length > 0 ? View(session) : null, invocation.Events);
    }
    private WantedValue[] Host(Invocation invocation, WantedHostCall call)
    {
        var a = invocation.Assignment;
        if (++invocation.HostCalls > MaximumHostCalls || call.Player != a.CharacterId || Actor(a.CharacterId).Generation != a.CharacterGeneration)
            throw new InvalidOperationException("wanted_host_context");
        long Number(int index) => call.Arguments[index].RequireInteger();
        string Text(int index) => Decode(call.Arguments[index].RequireBytes());
        void Count(int count) { if (call.Arguments.Count != count) throw new InvalidDataException("wanted_host_arity:" + call.Name); }
        void Target(int index) { if (Number(index) != a.TargetIdentity) throw new InvalidDataException("wanted_host_target"); }
        switch (call.Name)
        {
            case "GetTargetNpcName": Count(0); return [WantedValue.String(Gbk.GetBytes(a.TargetName))];
            case "GetTargetNpc": Count(0); return [WantedValue.Int(a.TargetIdentity)];
            case "GetPlayerSex": Count(0); return [WantedValue.String(Gbk.GetBytes(a.PlayerSex))];
            case "GetTask":
                Count(1); int task = checked((int)Number(0));
                if (task is not (1100 or 1105) || !a.Tasks.TryGetValue(task, out long value)) throw new InvalidOperationException("wanted_task_initialization_unverified");
                return [WantedValue.Int(value)];
            case "random":
                Count(2); if (Number(0) != 1 || Number(1) != 100 || ++invocation.RandomCalls != 1) throw new InvalidDataException("wanted_random_bounds");
                int draw = (RandomForTest ?? _random)(1, 100); if (draw is <1 or >100) throw new InvalidDataException("wanted_random_result");
                Event(invocation, "Random", "NEW server draw at original source call", value: draw); return [WantedValue.Int(draw)];
            case "Say":
                if (call.Arguments.Count is <2 or >4) throw new InvalidDataException("wanted_say_arity");
                int count = checked((int)Number(1)); if (count is <0 or >2 || call.Arguments.Count != count + 2) throw new InvalidDataException("wanted_say_choices");
                string title = Text(0); var options = new List<Option>();
                for (int i = 0; i < count; i++)
                {
                    string text = Text(i + 2); int separator = text.LastIndexOf('/');
                    if (separator <= 0) throw new InvalidDataException("wanted_option_binding");
                    string optionEntry = text[(separator + 1)..];
                    if (optionEntry is not ("Killer_Fight" or "Killer_Exit")) throw new InvalidDataException("wanted_option_entry");
                    options.Add(new(Token(), text[..separator], optionEntry));
                }
                invocation.Session.Title = title; invocation.Session.Options = options;
                Event(invocation, "Say", title, value: count); return [];
            case "SetTask":
                Count(2); if (Number(0) != 1100 || Number(1) != 2 || !a.Tasks.ContainsKey(1100)) throw new InvalidDataException("wanted_task_write");
                a.Tasks[1100] = 2; Event(invocation, "SetTask", "", 1100, 2); return [];
            case "TaskTip": Count(1); Event(invocation, "TaskTip", Text(0)); return [];
            case "GetTrigger":
                Count(1); if (Number(0) != 500 || !a.Timer500Active) throw new InvalidOperationException("wanted_timer500_unavailable");
                Event(invocation, "GetTrigger", "500", value: a.Timer500Handle); return [WantedValue.Int(a.Timer500Handle)];
            case "RemoveTrigger":
                Count(1); if (Number(0) != a.Timer500Handle || !a.Timer500Active) throw new InvalidDataException("wanted_timer500_identity");
                a.Timer500Active = false; Event(invocation, "RemoveTrigger", "500", value: a.Timer500Handle); return [];
            case "SetNpcScript":
                Count(2); Target(0); string binding = Text(1);
                if (binding is not ("" or WantedQuestContext.FightScript)) throw new InvalidDataException("wanted_script_binding");
                a.ScriptBinding = binding; Event(invocation, "SetNpcScript", binding, value: a.TargetIdentity); return [];
            case "SetNpcLifeTime":
                Count(2); Target(0); if (Number(1) != 0) throw new InvalidDataException("wanted_lifetime");
                a.LifetimeSeconds = 0; a.Active = false; Event(invocation, "SetNpcLifeTime", "", value: 0); return [];
            case "ChangeNpcToFight":
                Count(1); Target(0); throw new InvalidOperationException("wanted_combat_unsupported");
            default: throw new InvalidOperationException("wanted_host_api_unsupported:" + call.Name);
        }
    }
    private void Event(Invocation invocation, string kind, string text, int taskId = 0, long value = 0)
    {
        if (invocation.Events.Count >= MaximumInvocationEvents || text.Length > 4096) throw new InvalidOperationException("wanted_event_budget");
        var a = invocation.Assignment; var item = new WantedEventView(a.NextEventSequence++, kind, text, taskId, value);
        a.Events.Add(item); if (a.Events.Count > MaximumEvents) a.Events.RemoveAt(0);
        invocation.Events.Add(item); _dirty = true; Checkpoint();
    }
    private void Checkpoint()
    {
        if (_checkpointing) throw new InvalidOperationException("wanted_service_reentry");
        // The callback can run before/after the VM or during a persistence retry.
        // Monitor locks are reentrant, so every phase needs its own explicit fence.
        _checkpointing = true;
        try { Validate(_state.Wanted, _state); _save(); _dirty = false; }
        finally { _checkpointing = false; }
    }
    private void RetrySave() { if (!_dirty) return; try { Checkpoint(); } catch (Exception ex) when (PersistenceError(ex)) { } }
    private static bool PersistenceError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException;
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) && actor.Id == id
        ? actor : throw new InvalidOperationException("wanted_actor_unowned");
    private string Availability(StoredWantedAssignment a, LearningActor actor)
    {
        if (_dirty) return "wanted_save_failed";
        if (a.CharacterId != actor.Id || a.CharacterGeneration != actor.Generation) return "wanted_context_stale";
        if (a.PendingEntry.Length != 0) return "wanted_interrupted_call";
        if (!a.Active || a.LifetimeSeconds == 0) return "wanted_target_inactive";
        if (a.ScriptBinding != WantedQuestContext.TalkScript) return "wanted_target_not_dialogue";
        if (a.Revision >= MaximumRevision) return "wanted_revision_budget";
        return "";
    }
    private WantedReply Reply(uint actorId, ushort opcode, bool success, string code, BusinessDialogue? dialogue = null, IReadOnlyList<WantedEventView>? events = null)
    {
        var actor = Actor(actorId); WantedStateView? state = null;
        if (_state.Wanted.TryGetValue(actorId, out var a))
        {
            string availability = Availability(a, actor);
            state = new(a.AssignmentId, a.Revision, a.ProvenanceKind + ": " + a.ProvenanceDescription,
                new Dictionary<int, long>(a.Tasks), new(a.TargetIdentity, a.TargetGeneration, a.TargetName, a.Map, a.RawWorldX, a.RawWorldY,
                    a.ScriptBinding, a.LifetimeSeconds, a.Active), a.Timer500Active, availability.Length == 0, availability);
        }
        return new() { CharacterId = actorId, Generation = actor.Generation, RequestOpcode = opcode, ScriptSucceeded = success, Saved = !_dirty,
            Code = code.Length == 0 && state is null ? "wanted_state_unknown" : code, State = state, Dialogue = dialogue,
            Events = events?.ToArray() ?? (_state.Wanted.TryGetValue(actorId, out var a2) ? a2.Events.ToArray() : []) };
    }
    private static BusinessDialogue View(Session session) => new(session.Token, session.DialogueRevision, session.Title,
        session.Options.Select(x => new BusinessOption(x.Token, x.Label, true, null)).ToArray());
    private void ExpireSessions() { foreach (uint key in _sessions.Where(x => x.Value.Expires <= _clock.GetUtcNow()).Select(x => x.Key).ToArray()) _sessions.Remove(key); }
    private void Guard() { if (_disposed) throw new ObjectDisposedException(nameof(WantedDialogueService)); if (_executing || _checkpointing) throw new InvalidOperationException("wanted_service_reentry"); }
    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private static bool TokenValid(string? text) => text is { Length: 64 } && text.All(char.IsAsciiHexDigit);
    private static Encoding CreateEncoding() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    private static string Decode(byte[] bytes) => bytes.Length <= 4096 ? Gbk.GetString(bytes) : throw new InvalidDataException("wanted_string_budget");

    internal static IReadOnlyList<uint> Import(OnlineState state, TrustedWantedImport input, WantedKillerCatalog catalog)
    {
        if (input is null || input.Version != 1 || input.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") ||
            !MetadataText(input.ProvenanceDescription, 512) || input.Assignments is not { Count: >=1 and <=100 })
            throw new InvalidDataException("wanted_import_schema");
        var next = new Dictionary<uint, StoredWantedAssignment>(state.Wanted); var added = new List<uint>();
        foreach (var item in input.Assignments)
        {
            if (item is null || !state.Characters.ContainsKey(item.CharacterId) || !state.Gameplay.Actors.TryGetValue(item.CharacterId, out var actor) ||
                item.CharacterGeneration != actor.Generation || next.ContainsKey(item.CharacterId) || item.ScriptBinding != WantedQuestContext.TalkScript ||
                item.LifetimeSeconds <= 0 || item.RawSpawnArguments is null || item.Tasks is null)
                throw new InvalidDataException("wanted_import_owner_or_target");
            var assignment = new StoredWantedAssignment
            {
                CharacterId = item.CharacterId, CharacterGeneration = item.CharacterGeneration, AssignmentId = Token(), Revision = 1,
                ProvenanceKind = input.ProvenanceKind, ProvenanceDescription = input.ProvenanceDescription, SourceCommit = item.SourceCommit,
                ImportedLevel = actor.Level, KillerId = item.KillerId, PositionId = item.PositionId, TemplateName = item.TemplateName,
                TargetIdentity = item.TargetIdentity, TargetGeneration = item.TargetGeneration, TargetName = item.TargetName, PlayerSex = item.PlayerSex,
                Map = item.Map, RawWorldX = item.RawWorldX, RawWorldY = item.RawWorldY, RawSpawnArguments = item.RawSpawnArguments.ToArray(),
                ScriptBinding = item.ScriptBinding, LifetimeSeconds = item.LifetimeSeconds, Active = true, Timer500Handle = item.Timer500Handle,
                Timer500Active = item.Timer500Active, Tasks = new(item.Tasks), PendingEntry = "", NextEventSequence = 1, Events = []
            };
            ValidateSelection(assignment, catalog); next.Add(item.CharacterId, assignment); added.Add(item.CharacterId);
        }
        Validate(next, state);
        if (JsonSerializer.SerializeToUtf8Bytes(next, BusinessStore.Json).Length > MaximumBytes - InvocationReserveBytes)
            throw new InvalidDataException("wanted_import_metadata_budget");
        state.Wanted = next; return added;
    }
    internal static void Validate(Dictionary<uint, StoredWantedAssignment>? assignments, OnlineState state)
    {
        if (assignments is null || assignments.Count > MaximumAssignments) throw new InvalidDataException("wanted_store_schema");
        var identities = new HashSet<long>(); var ids = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (id, a) in assignments)
        {
            // The finite ordinary35 upgrade has a closed cash-owner domain.
            // Import validates detached proposals before publishing these profiles.
            if(state.AdventurePlayers.TryGetValue(id,out var ordinary)&&ordinary.Ordinary35Upgrade is not null)
                throw new InvalidDataException("wanted_ordinary35_upgrade_owner_unsupported");
            if (a is null || id == 0 || a.CharacterId != id || !state.Characters.ContainsKey(id) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                a.CharacterGeneration != actor.Generation || !TokenValid(a.AssignmentId) || !ids.Add(a.AssignmentId) || a.Revision is <1 or >MaximumRevision ||
                a.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") || !MetadataText(a.ProvenanceDescription, 512) ||
                a.SourceCommit != WantedQuestSource.Commit || a.ImportedLevel is <1 or >10000 || a.KillerId <= 0 || a.PositionId <= 0 ||
                !MetadataText(a.TemplateName, 256) || a.TargetIdentity is <=0 or >int.MaxValue || !identities.Add(a.TargetIdentity) || a.TargetGeneration <= 0 ||
                !MetadataText(a.TargetName, 128) || a.PlayerSex is not ("少侠" or "女侠") || a.Map <= 0 || a.RawWorldX <= 0 || a.RawWorldY <= 0 ||
                a.RawSpawnArguments is not { Length: 7 } || !a.RawSpawnArguments.SequenceEqual(new long[] { a.Map, a.RawWorldX, a.RawWorldY, -1, 1, 1, 450 }) ||
                a.ScriptBinding is not (WantedQuestContext.TalkScript or WantedQuestContext.FightScript or "") || a.LifetimeSeconds is <0 or >1800 ||
                a.Active != (a.LifetimeSeconds > 0) || a.Timer500Handle is <=0 or >int.MaxValue || a.Tasks is null || a.Tasks.Count is <2 or >17 ||
                a.Tasks.Keys.Any(x => x != 0 && (x is <1100 or >1115)) || a.Tasks.Values.Any(x => x is <int.MinValue or >int.MaxValue) || !a.Tasks.TryGetValue(1100, out long taskState) || taskState is <0 or >2 ||
                !a.Tasks.ContainsKey(1105) ||
                a.PendingEntry is not ("" or "WantedTargetMain" or "Killer_Fight" or "Killer_Exit") ||
                a.NextEventSequence <1 || a.Events is null || a.Events.Count > MaximumEvents)
                throw new InvalidDataException("wanted_assignment_schema");
            try { Gbk.GetBytes(a.TargetName); Gbk.GetBytes(a.PlayerSex); Gbk.GetBytes(a.TemplateName); }
            catch (EncoderFallbackException) { throw new InvalidDataException("wanted_gbk_metadata"); }
            long expected = a.NextEventSequence - a.Events.Count;
            if (expected <1) throw new InvalidDataException("wanted_event_sequence");
            foreach (var item in a.Events)
            {
                if (item is null || item.Sequence != expected++ || item.Text is null || item.Text.Length >4096 ||
                    item.Kind is not ("Say" or "Random" or "SetTask" or "TaskTip" or "GetTrigger" or "RemoveTrigger" or "SetNpcScript" or "SetNpcLifeTime") ||
                    (item.TaskId != 0 && (item.Kind != "SetTask" || item.TaskId != 1100)) ||
                    (item.Kind == "SetTask" && (item.TaskId != 1100 || item.Value != 2)) ||
                    (item.Kind == "Random" && item.Value is <1 or >100) ||
                    (item.Kind == "Say" && item.Value is <0 or >2))
                    throw new InvalidDataException("wanted_event_schema");
            }
        }
        if (JsonSerializer.SerializeToUtf8Bytes(assignments, BusinessStore.Json).Length > MaximumBytes)
            throw new InvalidDataException("wanted_store_budget");
    }
    private static bool MetadataText(string? text, int maximum) => text is not null && text.Length >0 && text.Length <= maximum && !text.Any(char.IsControl);
    private static void ValidateSelection(StoredWantedAssignment a, WantedKillerCatalog catalog)
    {
        var selected = catalog.ResolveSelection(a.ImportedLevel, a.KillerId, a.PositionId);
        if (a.SourceCommit != WantedQuestSource.Commit || a.TemplateName != selected.Template.TemplateName || a.Map != selected.Position.MapId ||
            a.RawWorldX != selected.Position.RawWorldX || a.RawWorldY != selected.Position.RawWorldY || a.RawSpawnArguments is null ||
            !a.RawSpawnArguments.SequenceEqual(new long[] { selected.Position.MapId, selected.Position.RawWorldX, selected.Position.RawWorldY,
                selected.RawArgument6, selected.RawArgument7, selected.RawArgument8, selected.RawArgument9 }))
            throw new InvalidDataException("wanted_import_source_binding");
    }
}
