using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;

namespace Jianxia2.BusinessHost.WantedQuest;

// NEW logical officer station, actual owned wallet/inventory/tasks, and fail-stop receipt.
// No original NPC radius, native inventory placement, mission engine or crash parity claimed.
internal sealed class WantedTurnInService : IDisposable
{
    internal const int MaximumProfiles = 1000, MaximumBytes = 512 * 1024, InvocationReserveBytes = 32 * 1024;
    internal const int MaximumInventoryCells = 64, MaximumEvents = 32, MaximumHostCalls = 96;
    internal const int MaximumText = 512, MaximumEventText = 2048;
    // Proven upper bounds for the only shared scalar growth: cash + actor revision
    // each <=19 decimal characters, five existing int32 task values <=11 each,
    // and one assignment revision <=10. Keys/collections in these sections never grow.
    internal const int ActorGrowthReserveBytes = 64, WantedGrowthReserveBytes = 128;
    // Includes the profile journal/item/receipt reservation above, both scalar sections,
    // and extra indentation when the three sections are nested in the whole snapshot.
    internal const int SnapshotGrowthReserveBytes = 64 * 1024, MaximumSnapshotBytes = 8 * 1024 * 1024;
    internal const long MaximumRevision = WantedDialogueService.MaximumRevision;
    internal const string ObserverMode = "new-host-no-external-listeners";
    private static readonly Encoding Gbk = CreateEncoding();
    private readonly OnlineState _state;
    private readonly Action _save;
    private readonly TimeProvider _clock;
    private readonly Func<int, int, int> _random;
    private readonly TurnInItemCatalog _catalog;
    private readonly WantedTaskAccess _taskAccess;
    private readonly byte[] _source;
    private readonly object _gate = new();
    private bool _dirty, _executing, _checkpointing, _disposed;
    private sealed class Invocation(StoredWantedTurnIn profile, StoredWantedAssignment assignment, LearningActor actor, TurnInInventory inventory)
    {
        internal readonly StoredWantedTurnIn Profile = profile;
        internal readonly StoredWantedAssignment Assignment = assignment;
        internal readonly LearningActor Actor = actor;
        internal readonly TurnInInventory Inventory = inventory;
        internal int HostCalls, RandomCalls;
    }

    internal WantedTurnInService(OnlineState state, string dataRoot, Action save, TimeProvider? clock = null,
        Func<int, int, int>? random = null)
    {
        _state = state; _save = save; _clock = clock ?? TimeProvider.System;
        _random = random ?? ((minimum, maximum) => RandomNumberGenerator.GetInt32(minimum, checked(maximum + 1)));
        _catalog = TurnInItemCatalog.LoadCanonical();
        _taskAccess = WantedTaskAccess.LoadVerified(Path.Combine(dataRoot, "TaskSources"));
        Validate(state.WantedTurnIns, state);
        foreach (var p in state.WantedTurnIns.Values) new TurnInInventory(p.Inventory, _catalog).Validate();
        _source = WantedTurnInSource.BuildBytes(Path.Combine(dataRoot, "TurnInSources"));
    }
    // Internal fixtures only: no protocol field can supply random output or host behavior.
    internal Func<int, int, int>? RandomForTest { get; set; }
    internal Action<WantedHostCall>? ObserveHostForTest { get; set; }
    internal bool IsSaved { get { lock (_gate) return !_dirty; } }
    // Save-only retry for the owning scheduler's shared dirty-state gate. Never
    // invokes Lua, creates dialogue, resolves an effect or repeats a source call.
    internal bool RetryCheckpoint()
    {
        lock (_gate) { Guard(); RetrySave(); return !_dirty; }
    }

    internal WantedTurnInReply State(uint actorId)
    {
        lock (_gate) { Guard(); Actor(actorId); RetrySave(); return Reply(actorId, WantedTurnInOp.StateRequest, !_dirty, _dirty ? "wanted_turnin_save_failed" : ""); }
    }
    internal WantedTurnInReply Finish(uint actorId, WantedTurnInFinishRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(actorId); RetrySave();
            if (_dirty) return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_save_failed");
            if (request is null || !TokenValid(request.AssignmentId) || request.AssignmentRevision < 1 || request.Revision < 1)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_request_malformed");
            if (!_state.WantedTurnIns.TryGetValue(actorId, out var p) || !_state.Wanted.TryGetValue(actorId, out var a))
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_state_unknown");
            if (p.CharacterGeneration != actor.Generation || a.CharacterGeneration != actor.Generation || p.AssignmentId != a.AssignmentId)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_context_stale");
            // Only the exact accepted identity retrieves the same receipt. Never execute it.
            if (p.OperationId.Length != 0 && request.AssignmentId == p.AssignmentId &&
                request.AssignmentRevision == p.AcceptedAssignmentRevision && request.Revision == p.AcceptedRevision)
                return Reply(actorId, WantedTurnInOp.Finish, p.ScriptSucceeded, p.ResultCode);
            if (request.AssignmentId != a.AssignmentId || request.AssignmentId != p.AssignmentId ||
                request.AssignmentRevision != a.Revision || request.Revision != p.Revision)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_assignment_stale");
            string unavailable = Availability(p, a, actor);
            if (unavailable.Length != 0) return Reply(actorId, WantedTurnInOp.Finish, false, unavailable);
            if (!OnlineSnapshotCapacity.CanAdmitActor(_state, ActorGrowthReserveBytes))
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_actor_data_budget");
            if (JsonSerializer.SerializeToUtf8Bytes(_state.Wanted, BusinessStore.Json).Length > WantedDialogueService.MaximumBytes - WantedGrowthReserveBytes)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_assignment_data_budget");
            if (JsonSerializer.SerializeToUtf8Bytes(_state.WantedTurnIns, BusinessStore.Json).Length > MaximumBytes - InvocationReserveBytes)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_metadata_budget");
            if (!OnlineSnapshotCapacity.CanAdmit(_state, SnapshotGrowthReserveBytes))
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_snapshot_budget");
            if (JsonSerializer.SerializeToUtf8Bytes(Reply(actorId, WantedTurnInOp.Finish, false, ""), WireJson.Options).Length > FrameCodec.MaxPayload - InvocationReserveBytes - 256)
                return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_wire_budget");
            // NEW complete admission reservation. Actor revision invalidates existing cash menus.
            p.OperationId = Token(); p.AcceptedRevision = p.Revision; p.AcceptedAssignmentRevision = a.Revision;
            p.Revision++; a.Revision++; actor.Revision++;
            p.PendingEntry = WantedTurnInSource.Entry; p.ResultCode = "wanted_turnin_interrupted_call";
            _dirty = true;
            try { Checkpoint(); }
            catch (Exception ex) when (PersistenceError(ex)) { return Reply(actorId, WantedTurnInOp.Finish, false, "wanted_turnin_save_failed"); }
            var invocation = new Invocation(p, a, actor, new TurnInInventory(p.Inventory, _catalog));
            bool success = false; string code = ""; _executing = true;
            try
            {
                using var vm = new WantedLuaVm(call => Host(invocation, call));
                var load = vm.Load(_source);
                if (!load.Success) code = "wanted_turnin_source_load_failed";
                else
                {
                    var result = vm.Invoke(actorId, WantedTurnInSource.Entry); success = result.Success;
                    if (!success) code = _dirty ? "wanted_turnin_save_failed" : "wanted_turnin_script_failed";
                }
            }
            catch (Exception ex) when (ex is InvalidOperationException or InvalidDataException or IOException or UnauthorizedAccessException or OverflowException)
            { code = _dirty ? "wanted_turnin_save_failed" : "wanted_turnin_script_failed"; }
            finally { _executing = false; }
            p.ScriptSucceeded = success; p.ResultCode = code;
            if (success) { p.PendingEntry = ""; p.PendingEffect = ""; }
            _dirty = true;
            try { Checkpoint(); } catch (Exception ex) when (PersistenceError(ex)) { code = "wanted_turnin_save_failed"; }
            return Reply(actorId, WantedTurnInOp.Finish, success, code);
        }
    }
    internal void Detach(uint actorId) { lock (_gate) { Guard(); } }
    public void Dispose()
    {
        lock (_gate) { if (_disposed) return; Guard(); _disposed = true; }
    }

    private WantedValue[] Host(Invocation i, WantedHostCall call)
    {
        var p = i.Profile; var a = i.Assignment;
        if (++i.HostCalls > MaximumHostCalls || call.Player != p.CharacterId || Actor(p.CharacterId).Generation != p.CharacterGeneration)
            throw new InvalidOperationException("wanted_turnin_host_context");
        ObserveHostForTest?.Invoke(call);
        void Count(int count) { if (call.Arguments.Count != count) throw new InvalidDataException("wanted_turnin_host_arity:" + call.Name); }
        int Int(int index) => WantedTaskAccess.ToInt32(call.Arguments[index]);
        string Text(int index) => Decode(call.Arguments[index].RequireBytes());
        WantedValue[] Number(long value) => [WantedValue.Num(value)];
        switch (call.Name)
        {
            case "GetTask":
                Count(1); int task = Int(0);
                if (!_taskAccess.Allows(task) || !a.Tasks.TryGetValue(task, out long value)) throw new InvalidOperationException("wanted_turnin_task_unknown");
                return Number(value);
            case "SetTask":
                Count(2); int id = WantedTaskAccess.ToInt32(call.Arguments[0], true); int next = WantedTaskAccess.ToInt32(call.Arguments[1]);
                if (!_taskAccess.Allows(id) || !p.TaskAccessCodes.TryGetValue(id, out int access) || access != 0 || !a.Tasks.TryGetValue(id, out long old))
                    throw new InvalidOperationException("wanted_turnin_task_unknown");
                if (p.MissionSlots.Count != 36 || p.MissionSlots.Any(slot => slot > 0) || p.TaskObserverMode != ObserverMode || (id == 0 && old != 0))
                    throw new InvalidOperationException("wanted_turnin_task_observer_unsupported");
                // All 36 explicit nonpositive mission slots are scanned with no callback.
                // Changed values produce only this NEW host event/client state, not old GS listeners.
                Reserve(p, call.Name);
                a.Tasks[id] = next;
                Effect(p, "SetTask", "old=" + old.ToString(CultureInfo.InvariantCulture) +
                    (old == next ? "; unchanged; NEW client state" : "; NEW changed event and client state"), id, next);
                return [];
            case "Say":
                Count(2); if (Int(1) != 0) throw new InvalidDataException("wanted_turnin_say_options");
                string say = Text(0); Reserve(p, call.Name); Effect(p, "Say", say); return [];
            case "Talk":
                Count(3); if (Int(0) != 1 || Text(1) != "") throw new InvalidDataException("wanted_turnin_talk_shape");
                string talk = Text(2); Reserve(p, call.Name); Effect(p, "Talk", talk); return [];
            case "GetFreeItemRoom": Count(0); return Number(i.Inventory.FreeCells);
            case "GetMaxItemWeight": Count(0); return Number(i.Inventory.MaximumWeight);
            case "GetCurItemWeight": Count(0); return Number(i.Inventory.CurrentWeight);
            case "Earn":
                Count(1); if (Int(0) != 20000 || i.Actor.Economy?.Cash is not long cash || cash < 0 || cash > long.MaxValue - 20000)
                    throw new InvalidOperationException("wanted_turnin_cash_domain");
                Reserve(p, call.Name); i.Actor.Economy.Cash = cash + 20000;
                Effect(p, "Earn", "NEW actual shared wallet", value: 20000); return [];
            case "ModifyReputation":
                Count(2); if (Int(0) != 10 || Int(1) != 0 || p.Reputation > long.MaxValue - 10)
                    throw new InvalidOperationException("wanted_turnin_reputation_domain");
                Reserve(p, call.Name); p.Reputation += 10; Effect(p, "ModifyReputation", "NEW actual profile reputation", value: 10); return [];
            case "random":
                Count(2); if (Int(0) != 1 || Int(1) != 10000 || ++i.RandomCalls != 1 || p.RewardDraw is not null)
                    throw new InvalidDataException("wanted_turnin_random_bounds");
                Reserve(p, call.Name);
                int draw = (RandomForTest ?? _random)(1, 10000);
                if (draw is < 1 or > 10000) throw new InvalidDataException("wanted_turnin_random_result");
                p.RewardDraw = draw; Effect(p, "Random", "NEW server draw at original source call", value: draw); return Number(draw);
            case "AddItem":
                var args = call.Arguments.Select(v => v.Kind == 0 ? (double?)null : v.Kind == 1 ? v.Integer :
                    v.Kind == 2 ? v.Number : throw new InvalidDataException("wanted_turnin_item_argument")).ToArray();
                Reserve(p, call.Name); var result = i.Inventory.AddItem(args);
                Effect(p, "AddItem", "args=" + string.Join(",", args.Select(v => v?.ToString("R", CultureInfo.InvariantCulture) ?? "nil")) +
                    "; NEW result=" + result.ReturnCode + "; index=" + result.ItemIndex, value: result.ItemIndex);
                return [WantedValue.Num(result.ReturnCode), WantedValue.Num(result.ItemIndex)];
            case "GetName": Count(0); return [WantedValue.String(Gbk.GetBytes(_state.Characters[p.CharacterId].Name))];
            case "GetWantedVerificationBinding":
                Count(0);
                if (p.VerificationBinding.Kind == "unknown") throw new InvalidOperationException("wanted_turnin_binding_unknown");
                Reserve(p, call.Name); Effect(p, "VerificationBinding", p.VerificationBinding.Kind, value: p.VerificationBinding.TaskId ?? 0);
                return p.VerificationBinding.Kind == "known-nil" ? [WantedValue.Nil] : Number(p.VerificationBinding.TaskId!.Value);
            case "date":
                Count(1); if (Text(0) != "%y%m%d") throw new InvalidDataException("wanted_turnin_calendar_format");
                Reserve(p, call.Name);
                string day = _clock.GetUtcNow().ToOffset(TimeSpan.FromMinutes(p.Calendar.OffsetMinutes)).ToString("yyMMdd", CultureInfo.InvariantCulture);
                Effect(p, "Calendar", day + "; explicit offset minutes=" + p.Calendar.OffsetMinutes, value: int.Parse(day, CultureInfo.InvariantCulture));
                return [WantedValue.String(Encoding.ASCII.GetBytes(day))];
            case "GetItemCount":
                Count(3); if (Int(0) != 2 || Int(1) != 0 || Int(2) != 338) throw new InvalidDataException("wanted_turnin_item_count_shape");
                return Number(i.Inventory.Count(2, 0, 338));
            case "DelItem":
                Count(5); if (Int(0) != 2 || Int(1) != 0 || Int(2) != 338 || Int(3) != 1 || Int(4) != 1)
                    throw new InvalidDataException("wanted_turnin_item_delete_shape");
                Reserve(p, call.Name); int removed = i.Inventory.Remove(2, 0, 338, 1, 1);
                Effect(p, "DelItem", "2,0,338,1,1; NEW held-instance deletion", value: removed); return Number(removed);
            default: throw new InvalidOperationException("wanted_turnin_host_api_unsupported:" + call.Name);
        }
    }
    private void Reserve(StoredWantedTurnIn p, string effect)
    {
        if (p.PendingEffect.Length != 0 || p.Events.Count >= MaximumEvents || p.NextEventSequence > long.MaxValue - MaximumEvents)
            throw new InvalidOperationException("wanted_turnin_effect_budget");
        p.PendingEffect = effect; _dirty = true; Checkpoint();
    }
    private void Effect(StoredWantedTurnIn p, string kind, string text, int taskId = 0, long value = 0)
    {
        if (text.Length > MaximumText || p.Events.Sum(e => e.Text.Length) + text.Length > MaximumEventText)
            throw new InvalidOperationException("wanted_turnin_event_budget");
        p.Events.Add(new(p.NextEventSequence++, kind, text, taskId, value)); p.PendingEffect = "";
        _dirty = true; Checkpoint();
    }
    private void Checkpoint()
    {
        if (_checkpointing) throw new InvalidOperationException("wanted_turnin_service_reentry");
        _checkpointing = true;
        try { Validate(_state.WantedTurnIns, _state); _save(); _dirty = false; }
        finally { _checkpointing = false; }
    }
    private void RetrySave() { if (!_dirty) return; try { Checkpoint(); } catch (Exception ex) when (PersistenceError(ex)) { } }
    private static bool PersistenceError(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException;
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) && actor.Id == id
        ? actor : throw new InvalidOperationException("wanted_turnin_actor_unowned");
    private string Availability(StoredWantedTurnIn p, StoredWantedAssignment a, LearningActor actor)
    {
        if (_dirty) return "wanted_turnin_save_failed";
        if (p.CharacterGeneration != actor.Generation || a.CharacterGeneration != actor.Generation || p.AssignmentId != a.AssignmentId)
            return "wanted_turnin_context_stale";
        if (p.PendingEntry.Length != 0 || a.PendingEntry.Length != 0) return "wanted_turnin_interrupted_call";
        if (p.OperationId.Length != 0) return "wanted_turnin_already_processed";
        if (!p.OfficerAuthorized) return "wanted_turnin_officer_unauthorized";
        if (p.VerificationBinding.Kind == "unknown") return "wanted_turnin_binding_unknown";
        if (a.Tasks[0] != 0) return "wanted_turnin_task0_observer_unsupported";
        if (a.Tasks[1100] != 2) return "wanted_turnin_not_ready";
        if (p.Revision >= MaximumRevision || a.Revision >= MaximumRevision || actor.Revision == long.MaxValue)
            return "wanted_turnin_revision_budget";
        if (p.NextEventSequence > long.MaxValue - MaximumEvents || p.Events.Count != 0) return "wanted_turnin_event_budget";
        if (actor.Economy?.Cash is null) return "wanted_turnin_cash_unknown";
        return "";
    }
    private WantedTurnInReply Reply(uint actorId, ushort opcode, bool success, string code)
    {
        var actor = Actor(actorId); WantedTurnInStateView? view = null; WantedEventView[] events = [];
        if (_state.WantedTurnIns.TryGetValue(actorId, out var p) && _state.Wanted.TryGetValue(actorId, out var a))
        {
            var inventory = new TurnInInventory(p.Inventory, _catalog); string availability = Availability(p, a, actor);
            var items = p.Inventory.Items.Select(item =>
            {
                var template = _catalog.Get(item.Genre, item.Detail, item.Particular);
                return new WantedTurnInItemView(item.ItemIndex.ToString(CultureInfo.InvariantCulture), item.Genre, item.Detail, item.Particular,
                    item.Quantity, item.RawStatus, template.Name, template.Weight);
            }).ToArray();
            view = new(a.AssignmentId, a.Revision, p.Revision, p.ProvenanceKind + ": " + p.ProvenanceDescription,
                availability.Length == 0, availability, actor.Economy!.Cash!.Value, p.Reputation, new Dictionary<int, long>(a.Tasks),
                items, inventory.FreeCells, inventory.CurrentWeight, inventory.MaximumWeight, p.PendingEntry);
            events = p.Events.ToArray();
        }
        return new() { CharacterId = actorId, Generation = actor.Generation, RequestOpcode = opcode,
            ScriptSucceeded = success && view is not null, Saved = !_dirty, Code = code.Length == 0 && view is null ? "wanted_turnin_state_unknown" : code,
            State = view, Events = events };
    }
    private void Guard()
    {
        if (_disposed) throw new ObjectDisposedException(nameof(WantedTurnInService));
        if (_executing || _checkpointing) throw new InvalidOperationException("wanted_turnin_service_reentry");
    }
    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private static bool TokenValid(string? text) => text is { Length: 64 } && text.All(char.IsAsciiHexDigit);
    private static bool Metadata(string? text, int maximum) => text is { Length: > 0 } && text.Length <= maximum && !text.Any(char.IsControl);
    private static Encoding CreateEncoding() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    private static string Decode(byte[] bytes) => bytes.Length <= MaximumText * 2 ? Gbk.GetString(bytes) : throw new InvalidDataException("wanted_turnin_string_budget");

    internal static IReadOnlyList<uint> Import(OnlineState state, TrustedWantedTurnInImport input, string dataRoot)
    {
        if (input is null || input.Version != 1 || input.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") ||
            !Metadata(input.ProvenanceDescription, 512) || input.Profiles is not { Count: >= 1 and <= 100 })
            throw new InvalidDataException("wanted_turnin_import_schema");
        var catalog = TurnInItemCatalog.LoadCanonical();
        var access = WantedTaskAccess.LoadVerified(Path.Combine(dataRoot, "TaskSources"));
        // Build and validate a completely detached proposal. Invalid imports change nothing.
        var proposal = JsonSerializer.Deserialize<OnlineState>(JsonSerializer.SerializeToUtf8Bytes(state, BusinessStore.Json), BusinessStore.Json)!;
        var added = new List<uint>();
        foreach (var source in input.Profiles)
        {
            if (source is null || !proposal.Characters.ContainsKey(source.CharacterId) ||
                !proposal.Gameplay.Actors.TryGetValue(source.CharacterId, out var actor) || source.CharacterGeneration != actor.Generation ||
                !proposal.Wanted.TryGetValue(source.CharacterId, out var a) || source.AssignmentId != a.AssignmentId ||
                source.AssignmentRevision != a.Revision || proposal.WantedTurnIns.ContainsKey(source.CharacterId) || source.InitialTasks is null)
                throw new InvalidDataException("wanted_turnin_import_owner");
            var item = JsonSerializer.Deserialize<ImportedWantedTurnIn>(JsonSerializer.SerializeToUtf8Bytes(source, BusinessStore.Json), BusinessStore.Json)!;
            foreach (var (task, value) in item.InitialTasks)
            {
                if (!access.Allows(task) || value is < int.MinValue or > int.MaxValue || !a.Tasks.TryAdd(task, value))
                    throw new InvalidDataException("wanted_turnin_import_task_overwrite");
            }
            var profile = new StoredWantedTurnIn
            {
                CharacterId = item.CharacterId, CharacterGeneration = item.CharacterGeneration, AssignmentId = item.AssignmentId,
                ProvenanceKind = input.ProvenanceKind, ProvenanceDescription = input.ProvenanceDescription,
                OfficerAuthorized = item.OfficerAuthorized, Reputation = item.Reputation, VerificationBinding = item.VerificationBinding,
                Calendar = item.Calendar, MissionSlots = item.MissionSlots, TaskAccessCodes = item.TaskAccessCodes,
                TaskObserverMode = item.TaskObserverMode, Inventory = item.Inventory
            };
            new TurnInInventory(profile.Inventory, catalog).Validate();
            proposal.WantedTurnIns.Add(item.CharacterId, profile); added.Add(item.CharacterId);
        }
        Validate(proposal.WantedTurnIns, proposal);
        if (JsonSerializer.SerializeToUtf8Bytes(proposal.WantedTurnIns, BusinessStore.Json).Length > MaximumBytes - InvocationReserveBytes)
            throw new InvalidDataException("wanted_turnin_import_budget");
        foreach (uint id in added) state.Wanted[id].Tasks = proposal.Wanted[id].Tasks;
        state.WantedTurnIns = proposal.WantedTurnIns; return added;
    }
    internal static void Validate(Dictionary<uint, StoredWantedTurnIn>? profiles, OnlineState state)
    {
        if (profiles is null || profiles.Count > MaximumProfiles) throw new InvalidDataException("wanted_turnin_store_schema");
        foreach (var (id, p) in profiles)
        {
            // The finite ordinary35 upgrade has a closed cash-owner domain.
            // Import validates detached proposals before publishing these profiles.
            if(state.AdventurePlayers.TryGetValue(id,out var ordinary)&&ordinary.Ordinary35Upgrade is not null)
                throw new InvalidDataException("wanted_ordinary35_upgrade_owner_unsupported");
            if (p is null || id == 0 || p.CharacterId != id || !state.Characters.TryGetValue(id, out var character) ||
                !state.Gameplay.Actors.TryGetValue(id, out var actor) || p.CharacterGeneration != actor.Generation ||
                !state.Wanted.TryGetValue(id, out var a) || !TokenValid(p.AssignmentId) || p.AssignmentId != a.AssignmentId ||
                p.Revision is < 1 or > MaximumRevision || p.ProvenanceKind is not ("trusted-existing-state" or "new-test-fixture") ||
                !Metadata(p.ProvenanceDescription, 512) || p.Reputation < 0 || actor.Economy?.Cash is null or < 0 ||
                p.VerificationBinding is null || p.VerificationBinding.Kind is not ("known-value" or "known-nil" or "unknown") ||
                !Metadata(p.VerificationBinding.Observation, 512) ||
                (p.VerificationBinding.Kind == "known-value" ? p.VerificationBinding.TaskId is not int binding || !WantedTaskAccess.SupportedIds.Contains(binding) : p.VerificationBinding.TaskId is not null) ||
                p.Calendar is null || p.Calendar.OffsetMinutes is < -840 or > 840 || !Metadata(p.Calendar.TimeZoneObservation, 512) ||
                p.MissionSlots is not { Count: 36 } || p.MissionSlots.Any(slot => slot > 0) || p.TaskObserverMode != ObserverMode ||
                p.TaskAccessCodes is null || p.TaskAccessCodes.Count != WantedTaskAccess.SupportedIds.Count ||
                WantedTaskAccess.SupportedIds.Any(task => !p.TaskAccessCodes.TryGetValue(task, out int code) || code != 0 || !a.Tasks.ContainsKey(task)) ||
                p.Inventory is null || p.Inventory.Grid is null || p.Inventory.Grid.Count > MaximumInventoryCells ||
                p.Inventory.Items is null || p.Inventory.Items.Count > MaximumInventoryCells ||
                p.PendingEntry is not ("" or WantedTurnInSource.Entry) || p.PendingEffect is null || p.PendingEffect.Length > 64 ||
                p.PendingEffect.Any(c => !char.IsAsciiLetter(c)) ||
                p.ResultCode is null || p.ResultCode.Length > 80 || p.ResultCode.Any(c => !char.IsAsciiLetter(c) && c != '_') ||
                p.RewardDraw is < 1 or > 10000 || p.NextEventSequence < 1 || p.Events is null || p.Events.Count > MaximumEvents)
                throw new InvalidDataException("wanted_turnin_profile_schema");
            try { Gbk.GetBytes(character.Name); } catch (EncoderFallbackException) { throw new InvalidDataException("wanted_turnin_name_encoding"); }
            TurnInInventory.ValidateStored(p.Inventory);
            if (a.Tasks.Values.Any(value => value is < int.MinValue or > int.MaxValue)) throw new InvalidDataException("wanted_turnin_task_domain");
            if (p.OperationId == "")
            {
                if (p.AcceptedRevision != 0 || p.AcceptedAssignmentRevision != 0 || p.PendingEntry != "" || p.PendingEffect != "" ||
                    p.ScriptSucceeded || p.ResultCode != "" || p.RewardDraw is not null || p.Events.Count != 0 || p.NextEventSequence != 1)
                    throw new InvalidDataException("wanted_turnin_unused_receipt");
            }
            else if (!TokenValid(p.OperationId) || p.AcceptedRevision != p.Revision - 1 || p.AcceptedAssignmentRevision < 1 ||
                p.AcceptedAssignmentRevision >= a.Revision || (p.ScriptSucceeded && (p.PendingEntry != "" || p.PendingEffect != "")) ||
                (!p.ScriptSucceeded && p.PendingEntry != WantedTurnInSource.Entry))
                throw new InvalidDataException("wanted_turnin_operation_schema");
            long expected = 1; int textLength = 0;
            foreach (var e in p.Events)
            {
                if (e is null || e.Sequence != expected++ || e.Text is null || e.Text.Length > MaximumText ||
                    e.Kind is not ("Say" or "Talk" or "Earn" or "ModifyReputation" or "Random" or "AddItem" or "SetTask" or "VerificationBinding" or "Calendar" or "DelItem") ||
                    (e.Kind == "SetTask" ? !WantedTaskAccess.SupportedIds.Contains(e.TaskId) || e.Value is < int.MinValue or > int.MaxValue : e.TaskId != 0))
                    throw new InvalidDataException("wanted_turnin_event_schema");
                textLength += e.Text.Length;
            }
            if (expected != p.NextEventSequence || textLength > MaximumEventText) throw new InvalidDataException("wanted_turnin_event_budget");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(profiles, BusinessStore.Json).Length > MaximumBytes)
            throw new InvalidDataException("wanted_turnin_store_budget");
    }
}
