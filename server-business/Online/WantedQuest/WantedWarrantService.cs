using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessHost.PlayerGrowth;
namespace Jianxia2.BusinessHost.WantedQuest;

// NEW finite authority around the pinned warrant source. All methods are called
// under the server gate; this additional gate protects direct trusted host callers.
internal sealed partial class WantedWarrantService : IDisposable
{
    private readonly OnlineState _state;
    private readonly NpcLearningService _npc;
    private readonly WantedLifecycleService _lifecycle;
    private readonly TimeProvider _clock;
    private readonly Func<uint, BusinessActorState> _actorView;
    private readonly byte[] _source;
    private readonly string _sourceIdentity;
    private readonly object _gate = new();
    private readonly Dictionary<uint, Session> _sessions = [];
    private bool _dirty, _executing, _checkpointing, _disposed, _persistenceFailed;
    private static readonly Encoding Gbk = MakeEncoding();
    private sealed record Option(string Token, string Label, bool Travel);
    private sealed class Session
    {
        internal required uint Owner;
        internal required int CharacterGeneration, ItemIndex;
        internal required long ProfileGeneration, LifecycleRevision, ActorRevision, WarrantRevision, ObservationRevision;
        internal required string Token, RegionRegistrationId;
        internal required long RegionHandle;
        internal required DateTimeOffset Expires;
        internal WantedLifecycleSelectionView? Selection;
        internal string Title = "";
        internal int DialogueRevision = 1;
        internal List<Option> Options = [];
        internal bool HasTravel;
    }
    internal Action<WantedHostCall>? ObserveHostForTest { get; set; }
    internal Action<string>? BeforePhaseForTest { get; set; }
    internal Func<int, bool>? WorldAvailableForTest { get; set; }
    internal bool IsSaved { get { lock (_gate) return !_dirty; } }
    internal WantedWarrantService(OnlineState state, NpcLearningService npc, WantedLifecycleService lifecycle,
        string sourceRoot, Func<uint, BusinessActorState> actorView, TimeProvider? clock = null)
    {
        _state = state; _npc = npc; _lifecycle = lifecycle; _clock = clock ?? TimeProvider.System; _actorView = actorView;
        WantedLuaVm.RequireWarrantApi(); _source = WantedWarrantSource.BuildBytes(sourceRoot);
        _sourceIdentity = Convert.ToHexString(SHA256.HashData(_source)).ToLowerInvariant(); Validate(state);
        foreach (var p in state.WantedWarrants.Values)
        {
            if (!Pending(p.Receipt)) continue;
            p.Receipt!.Phase = "Interrupted"; p.Receipt.ScriptSucceeded = false; p.Receipt.Code = "wanted_warrant_interrupted"; _dirty = true;
        }
        // No pending source tail is replayed. Arrival receipts remain separate.
        if (_dirty) Checkpoint();
    }
    internal WantedWarrantReply State(uint id)
    {
        lock (_gate) { Guard(); Actor(id); return Reply(id, WantedWarrantOp.StateRequest, null); }
    }
    internal WantedWarrantReply Refresh(WantedWarrantReply reply)
    {
        lock (_gate)
        {
            Guard(); var current = Reply(reply.CharacterId, reply.RequestOpcode, null);
            return reply with { State = current.State, Actor = current.Actor, Lifecycle = current.Lifecycle,
                Revision = current.Revision, ProfileGeneration = current.ProfileGeneration, Saved = current.Saved };
        }
    }
    internal WantedWarrantReply Use(uint id, WantedWarrantUseRequest request)
    {
        lock (_gate)
        {
            Guard(); var actor = Actor(id);
            if (!_state.WantedLifecycles.TryGetValue(id, out var lifecycle)) return Reply(id, WantedWarrantOp.Use, "wanted_lifecycle_state_unknown");
            _state.WantedWarrants.TryGetValue(id, out var old); long revision = old?.Revision ?? 1;
            if (request is null || request.ProfileGeneration != lifecycle.ProfileGeneration || request.Revision < 1 || request.ItemIndex <= 0)
                return Reply(id, WantedWarrantOp.Use, "wanted_warrant_request_malformed");
            if (old?.Receipt is { AcceptedOpcode: WantedWarrantOp.Use } replay && replay.AcceptedRevision == request.Revision &&
                replay.ItemIndex == request.ItemIndex && replay.LifecycleRevision == request.LifecycleRevision && replay.ActorRevision == request.ActorRevision)
                return Reply(id, WantedWarrantOp.Use, null, ExistingDialogue(id));
            if (request.Revision != revision || request.LifecycleRevision != lifecycle.Revision || request.ActorRevision != actor.Revision)
                return Reply(id, WantedWarrantOp.Use, "wanted_warrant_revision_stale");
            string unavailable = Availability(lifecycle, old);
            if (unavailable.Length != 0) return Reply(id, WantedWarrantOp.Use, unavailable);
            if (!Held(lifecycle, request.ItemIndex)) return Reply(id, WantedWarrantOp.Use, "wanted_warrant_item_not_held");
            string admission = Admission(old); if (admission.Length != 0) return Reply(id, WantedWarrantOp.Use, admission);
            ExpireSessions(); if (!_sessions.ContainsKey(id) && _sessions.Count >= 128) return Reply(id, WantedWarrantOp.Use, "wanted_warrant_session_budget");
            _sessions.Remove(id);
            var session = new Session
            {
                Owner = id, CharacterGeneration = actor.Generation, ItemIndex = request.ItemIndex,
                ProfileGeneration = lifecycle.ProfileGeneration, LifecycleRevision = lifecycle.Revision, ActorRevision = actor.Revision,
                WarrantRevision = checked(revision + 1), ObservationRevision = old?.Vip?.ObservationRevision ?? 0,
                Token = Token(), Expires = _clock.GetUtcNow().AddMinutes(2), Selection = lifecycle.Selection,
                RegionRegistrationId = lifecycle.Region600?.RegistrationId ?? "", RegionHandle = lifecycle.Region600?.Handle ?? 0
            };
            var p = old ?? CreateState(lifecycle);
            return Execute(p, lifecycle, session, WantedWarrantOp.Use, request.ItemIndex, false, null);
        }
    }
    internal WantedWarrantReply Choose(uint id, WantedWarrantChooseRequest request)
    {
        lock (_gate)
        {
            Guard(); Actor(id);
            if (!_state.WantedLifecycles.TryGetValue(id, out var lifecycle) || !_state.WantedWarrants.TryGetValue(id, out var p))
                return Reply(id, WantedWarrantOp.Choose, "wanted_warrant_state_unknown");
            if (request is null || request.ProfileGeneration != p.ProfileGeneration || request.Revision < 1 ||
                !TokenValid(request.Session) || !TokenValid(request.Option) || request.DialogueRevision < 1)
                return Reply(id, WantedWarrantOp.Choose, "wanted_warrant_request_malformed");
            if (p.Receipt is { AcceptedOpcode: WantedWarrantOp.Choose } replay && replay.AcceptedRevision == request.Revision &&
                replay.Session == request.Session && replay.Option == request.Option && replay.DialogueRevision == request.DialogueRevision)
                return Reply(id, WantedWarrantOp.Choose, null);
            if (request.Revision != p.Revision) return Reply(id, WantedWarrantOp.Choose, "wanted_warrant_revision_stale");
            if (!_sessions.TryGetValue(id, out var session) || session.Token != request.Session || session.DialogueRevision != request.DialogueRevision)
                return Reply(id, WantedWarrantOp.Choose, "wanted_warrant_session_stale");
            string context = SessionContext(session, lifecycle, p);
            if (context.Length != 0) { _sessions.Remove(id); return Reply(id, WantedWarrantOp.Choose, context); }
            var option = session.Options.SingleOrDefault(o => o.Token == request.Option);
            if (option is null) return Reply(id, WantedWarrantOp.Choose, "wanted_warrant_option_stale");
            string admission = Admission(p); if (admission.Length != 0) return Reply(id, WantedWarrantOp.Choose, admission);
            if (option.Travel)
            {
                admission = TravelAdmission(lifecycle, p, session);
                if (admission.Length != 0) { _sessions.Remove(id); return Reply(id, WantedWarrantOp.Choose, admission); }
            }
            _sessions.Remove(id); session.Options.Clear(); session.Title = "";
            return Execute(p, lifecycle, session, WantedWarrantOp.Choose, session.ItemIndex, option.Travel, request);
        }
    }
    internal WantedWarrantReply Close(uint id, WantedWarrantCloseRequest request)
    {
        lock (_gate)
        {
            Guard(); Actor(id);
            if (!_state.WantedLifecycles.TryGetValue(id, out var lifecycle)) return Reply(id, WantedWarrantOp.Close, "wanted_lifecycle_state_unknown");
            _state.WantedWarrants.TryGetValue(id, out var old);
            if (request is null || request.ProfileGeneration != lifecycle.ProfileGeneration || request.Revision < 1)
                return Reply(id, WantedWarrantOp.Close, "wanted_warrant_request_malformed");
            if (old?.Receipt is { AcceptedOpcode: WantedWarrantOp.Close } replay && replay.AcceptedRevision == request.Revision)
                return Reply(id, WantedWarrantOp.Close, null);
            if (request.Revision != (old?.Revision ?? 1)) return Reply(id, WantedWarrantOp.Close, "wanted_warrant_revision_stale");
            _sessions.Remove(id); string admission = Admission(old);
            if (admission.Length != 0) return Reply(id, WantedWarrantOp.Close, admission);
            return Execute(old ?? CreateState(lifecycle), lifecycle, null, WantedWarrantOp.Close, 0, false, null);
        }
    }
    private WantedWarrantReply Execute(StoredWantedWarrantState p, StoredWantedLifecycle lifecycle, Session? session,
        ushort opcode, int itemIndex, bool travel, WantedWarrantChooseRequest? choice)
    {
        var actor = Actor(p.CharacterId); var selection = travel ? session?.Selection : null;
        var receipt = new StoredWantedWarrantReceipt
        {
            OperationId = Token(), AcceptedOpcode = opcode, AcceptedRevision = p.Revision, ResultRevision = checked(p.Revision + 1),
            LifecycleRevision = lifecycle.Revision, ActorRevision = actor.Revision, ObservationRevision = p.Vip?.ObservationRevision ?? 0,
            Session = choice?.Session ?? "", DialogueRevision = choice?.DialogueRevision ?? 0, Option = choice?.Option ?? "",
            ItemIndex = itemIndex, SourceIdentity = _sourceIdentity, Map = selection?.Map ?? 0, BaseX = selection?.RawWorldX ?? 0,
            BaseY = selection?.RawWorldY ?? 0, DestinationX = selection is null ? 0 : checked(selection.RawWorldX + 3),
            DestinationY = selection is null ? 0 : checked(selection.RawWorldY + 3),
            RegionRegistrationId = travel ? session!.RegionRegistrationId : "", RegionHandle = travel ? session!.RegionHandle : 0
        };
        p.Receipt = receipt; p.Revision = receipt.ResultRevision; _persistenceFailed = false;
        bool reserved = false;
        try
        {
            Checkpoint("Reserved"); reserved = true; _executing = true;
            using var vm = new WantedLuaVm(call => Host(p, lifecycle, session, travel, call));
            var loaded = vm.Load(_source); if (!loaded.Success) throw new InvalidOperationException("wanted_warrant_source_load_failed");
            var result = travel ? vm.InvokeWarrantTravel(actor.Id, receipt.Map, receipt.BaseX, receipt.BaseY)
                : vm.Invoke(actor.Id, opcode == WantedWarrantOp.Use ? WantedWarrantSource.Entry : WantedWarrantSource.CloseEntry);
            if (!result.Success) throw new InvalidOperationException(HostErrorCode(vm.LastHostError));
            if (travel && (!receipt.NewWorldApplied || !receipt.FightApplied)) throw new InvalidOperationException("wanted_warrant_source_effect_order");
            receipt.Phase = "Finished"; receipt.ScriptSucceeded = true; receipt.Code = ""; Checkpoint("Finished");
            if (opcode == WantedWarrantOp.Use && session is { Title.Length: > 0 }) _sessions[p.CharacterId] = session;
        }
        catch (Exception ex) when (Expected(ex))
        {
            receipt.Phase = "Interrupted"; receipt.ScriptSucceeded = false;
            receipt.Code = _persistenceFailed ? "wanted_warrant_save_failed" : Code(ex.Message);
            _dirty = true; _sessions.Remove(p.CharacterId);
            if (!_persistenceFailed) try { Checkpoint("Interrupted"); } catch (Exception save) when (Expected(save)) { }
        }
        finally { _executing = false; }
        // The borrowed VM has unwound. The owner may now dispatch genuine arrivals.
        if (receipt.NewWorldApplied) _lifecycle.Detach(p.CharacterId);
        return Reply(p.CharacterId, opcode, null, ExistingDialogue(p.CharacterId)) with { Accepted = reserved };
    }
    private WantedValue[] Host(StoredWantedWarrantState p, StoredWantedLifecycle lifecycle, Session? session, bool travel, WantedHostCall call)
    {
        var actor = Actor(p.CharacterId); var receipt = p.Receipt!;
        if (!_executing || call.Player != p.CharacterId || actor.Generation != p.CharacterGeneration) throw new InvalidOperationException("wanted_warrant_host_owner");
        ObserveHostForTest?.Invoke(call);
        void Count(int n) { if (call.Arguments.Count != n) throw new InvalidDataException("wanted_warrant_host_arity"); }
        int Int(int n) => WantedTaskAccess.ToInt32(call.Arguments[n]);
        string Text(int n) => Gbk.GetString(call.Arguments[n].RequireBytes());
        if (travel)
        {
            if (call.Name == "NewWorld")
            {
                Count(3);
                if (receipt.Phase != "Reserved" || receipt.NewWorldApplied || Int(0) != receipt.Map || Int(1) != receipt.DestinationX || Int(2) != receipt.DestinationY)
                    throw new InvalidOperationException("wanted_warrant_source_effect_order");
                if (session is null || SessionContext(session, lifecycle, p, accepted: true).Length != 0 || !Held(lifecycle, receipt.ItemIndex))
                    throw new InvalidOperationException("wanted_warrant_context_stale");
                if (WorldAvailableForTest?.Invoke(receipt.Map) == false) throw new InvalidOperationException("world_resources_unavailable");
                receipt.Phase = "NewWorldPending"; Checkpoint("NewWorldPending");
                string admission = WantedMapEntryPersistence.Prepare(_state, p.CharacterId, receipt.Map, receipt.DestinationX, receipt.DestinationY, out var movement);
                if (admission.Length != 0) throw new InvalidOperationException(admission);
                _npc.ApplySourceWarrantWorld(new(actor.Id, actor.Generation), receipt.Map, receipt.DestinationX, receipt.DestinationY);
                receipt.NewWorldApplied = true; receipt.Phase = "NewWorldApplied"; movement?.Capture(_state);
                Event(receipt, "NewWorld", "", receipt.Map); Checkpoint("NewWorldApplied"); return [];
            }
            if (call.Name == "SetFightState")
            {
                Count(1);
                if (Int(0) != 1 || !receipt.NewWorldApplied || receipt.FightApplied || receipt.Phase != "NewWorldApplied")
                    throw new InvalidOperationException("wanted_warrant_source_effect_order");
                receipt.Phase = "FightPending"; Checkpoint("FightPending");
                _npc.ApplySourceWarrantFight(new(actor.Id, actor.Generation)); receipt.FightApplied = true; receipt.Phase = "FightApplied";
                Event(receipt, "SetFightState", "", 1); Checkpoint("FightApplied"); return [];
            }
            throw new InvalidOperationException("wanted_warrant_travel_host_unavailable");
        }
        if (receipt.AcceptedOpcode != WantedWarrantOp.Use) throw new InvalidOperationException("wanted_warrant_close_host_unavailable");
        switch (call.Name)
        {
            case "GetTask":
                Count(1); int task = Int(0);
                if (task is 1300 or 1301)
                {
                    var vip = p.Vip ?? throw new InvalidOperationException("wanted_warrant_vip_unknown");
                    if (vip.ClockPolicyId != ClockPolicyId) throw new InvalidOperationException("wanted_warrant_clock_policy");
                    return [WantedValue.Num(task == 1300 ? vip.Task1300 : vip.Task1301)];
                }
                if (task is not (1100 or 1101 or 1103 or 1104 or 1112) || !lifecycle.Tasks.TryGetValue(task, out long value))
                    throw new InvalidOperationException("wanted_warrant_task_unknown");
                return [WantedValue.Num(value)];
            case "GetTime": Count(0); return [WantedValue.Num(NowSeconds())];
            case "Talk":
                Count(3); if (Int(0) != 1 || Text(1) != "") throw new InvalidDataException("wanted_warrant_talk_shape");
                Event(receipt, "Talk", Text(2)); return [];
            case "Say":
                if (call.Arguments.Count < 2 || session is null) throw new InvalidDataException("wanted_warrant_say_shape");
                int count = Int(1); if (count is < 0 or > 2 || call.Arguments.Count != count + 2) throw new InvalidDataException("wanted_warrant_say_shape");
                session.Title = Text(0); if (session.Title.Length > 2048) throw new InvalidDataException("wanted_warrant_text_budget");
                for (int i = 0; i < count; i++)
                {
                    string text = Text(i + 2); int slash = text.LastIndexOf('/');
                    if (slash <= 0 || slash >= text.Length - 1) throw new InvalidDataException("wanted_warrant_option_shape");
                    string callback = text[(slash + 1)..]; bool isTravel = callback != "nothing";
                    if (isTravel)
                    {
                        var s = session.Selection ?? throw new InvalidOperationException("wanted_warrant_selection_unknown");
                        string expected = string.Create(CultureInfo.InvariantCulture, $"#go_to_kill_pos({s.Map}, {s.RawWorldX}, {s.RawWorldY})");
                        if (callback != expected || lifecycle.Tasks[1101] != s.PositionId || session.RegionHandle < 1 || !TokenValid(session.RegionRegistrationId))
                            throw new InvalidOperationException("wanted_warrant_source_destination_mismatch");
                    }
                    session.Options.Add(new(Token(), text[..slash], isTravel));
                    session.HasTravel |= isTravel;
                }
                if (session.Options.Count(o => o.Travel) > 1 || session.Options.Count(o => !o.Travel) > 1)
                    throw new InvalidDataException("wanted_warrant_option_duplicate");
                Event(receipt, "Say", session.Title, count); return [];
            default: throw new InvalidOperationException("wanted_warrant_host_unavailable");
        }
    }
    private string SessionContext(Session s, StoredWantedLifecycle lifecycle, StoredWantedWarrantState p, bool accepted = false)
    {
        var actor = Actor(lifecycle.CharacterId);
        if (_clock.GetUtcNow() >= s.Expires) return "wanted_warrant_session_expired";
        if (!accepted && s.HasTravel)
        {
            if (p.Vip is null) return "wanted_warrant_vip_unknown";
            try { if (NowSeconds() >= p.Vip.Task1301) return "wanted_warrant_vip_expired"; }
            catch (Exception ex) when (Expected(ex)) { return Code(ex.Message); }
        }
        if (s.Owner != lifecycle.CharacterId || s.CharacterGeneration != actor.Generation || s.ProfileGeneration != lifecycle.ProfileGeneration ||
            s.LifecycleRevision != lifecycle.Revision || s.ActorRevision != actor.Revision ||
            s.WarrantRevision != p.Revision - (accepted ? 1 : 0) || s.ObservationRevision != (p.Vip?.ObservationRevision ?? 0) ||
            s.Selection != lifecycle.Selection || s.RegionRegistrationId != (lifecycle.Region600?.RegistrationId ?? "") ||
            s.RegionHandle != (lifecycle.Region600?.Handle ?? 0) || !Held(lifecycle, s.ItemIndex)) return "wanted_warrant_context_stale";
        return accepted
            ? (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved ? "wanted_warrant_save_failed" : lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired || WantedRecoveryService.IsIsolated(_state, lifecycle.CharacterId) ? "wanted_lifecycle_recovery_blocked" : "")
            : Availability(lifecycle, p);
    }
    private string TravelAdmission(StoredWantedLifecycle lifecycle, StoredWantedWarrantState p, Session s)
    {
        try
        {
            if (lifecycle.Tasks[1100] != 1 || s.Selection is null || lifecycle.Timer500 is not { State: "running", DeadlineUtc: not null } timer ||
                lifecycle.Region600 is not { State: "registered" or "fired" }) return "wanted_warrant_task_inactive";
            if (_clock.GetUtcNow() >= timer.DeadlineUtc) return "wanted_warrant_task_expired";
            int now = NowSeconds(); if (p.Vip is null) return "wanted_warrant_vip_unknown";
            if (p.Vip.ClockPolicyId != ClockPolicyId) return "wanted_warrant_clock_policy";
            if (now >= p.Vip.Task1301) return "wanted_warrant_vip_expired";
            if ((long)now - lifecycle.Tasks[1112] >= 1800) return "wanted_warrant_task_expired";
            if (_state.WantedCombat is { } combat && (!combat.Players.TryGetValue(p.CharacterId, out var player) || player.CharacterGeneration != p.CharacterGeneration || player.Hp <= 0 || player.Status != "alive"))
                return "wanted_warrant_player_not_alive";
            var actor = Actor(p.CharacterId);
            if (actor.Map == s.Selection.Map && !MatchingEncounter(lifecycle)) return "same_map_without_encounter";
            if (WorldAvailableForTest?.Invoke(s.Selection.Map) == false) return "world_resources_unavailable";
            return _npc.PrepareSourceWarrantTravel(new(actor.Id, actor.Generation), s.Selection.Map);
        }
        catch (Exception ex) when (Expected(ex)) { return Code(ex.Message); }
    }
    private bool MatchingEncounter(StoredWantedLifecycle p) => p.Tasks[1105] is > 0 and <= int.MaxValue &&
        _state.WantedCombat?.Entities.TryGetValue((int)p.Tasks[1105], out var e) == true && e.OwnerCharacterId == p.CharacterId &&
        e.OwnerCharacterGeneration == p.CharacterGeneration && e.ProfileGeneration == p.ProfileGeneration && e.EncounterId == p.Region600?.RegistrationId &&
        e.Kind == "main" && e.Map == p.Selection?.Map && e.Hp > 0 && e.Status is "talk" or "fighting";
    private string Availability(StoredWantedLifecycle lifecycle, StoredWantedWarrantState? p)
    {
        if (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved || !_actorView(lifecycle.CharacterId).Saved) return "wanted_warrant_save_failed";
        if (PlayerGrowthService.IsIsolated(_state, lifecycle.CharacterId)) return "player_growth_in_progress";
        if (WantedRecoveryService.IsIsolated(_state, lifecycle.CharacterId)) return "wanted_recovery_in_progress";
        if (lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired) return "wanted_lifecycle_recovery_blocked";
        if (p?.Receipt is { } receipt && Pending(receipt)) return "wanted_warrant_recovery_blocked";
        return "";
    }
    private WantedWarrantReply Reply(uint id, ushort opcode, string? failure, BusinessDialogue? dialogue = null)
    {
        var actor = Actor(id); _state.WantedLifecycles.TryGetValue(id, out var lifecycle); _state.WantedWarrants.TryGetValue(id, out var p);
        var r = p?.Receipt; WantedWarrantStateView? view = null;
        if (lifecycle is not null)
        {
            string unavailable = Availability(lifecycle, p); int[] held = lifecycle.Inventory.Items.Where(i => Held(lifecycle, i.ItemIndex)).Select(i => i.ItemIndex).ToArray();
            if (unavailable.Length == 0 && held.Length == 0) unavailable = "wanted_warrant_item_not_held";
            string vip = "unknown";
            if (p?.Vip is { } observation) try { vip = NowSeconds() < observation.Task1301 ? "active" : "expired"; } catch (Exception ex) when (Expected(ex)) { }
            view = new(lifecycle.ProfileGeneration, p?.Revision ?? 1, lifecycle.Revision, actor.Revision,
                unavailable.Length == 0, unavailable, vip, _dirty || lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired || Pending(r), held,
                r?.Phase ?? "Idle", _state.WantedMapEntries.ContainsKey(id));
        }
        var result = new WantedWarrantReply
        {
            CharacterId = id, Generation = actor.Generation, ProfileGeneration = lifecycle?.ProfileGeneration ?? 0, Revision = lifecycle is null ? 0 : p?.Revision ?? 1,
            RequestOpcode = opcode, Accepted = failure is null && r is not null, ScriptSucceeded = failure is null && r?.ScriptSucceeded == true,
            NewWorldApplied = failure is null && r?.NewWorldApplied == true, FightApplied = failure is null && r?.FightApplied == true,
            Saved = !_dirty && _npc.IsSaved && _lifecycle.IsSaved, Code = failure ?? r?.Code ?? (lifecycle is null ? "wanted_lifecycle_state_unknown" : ""),
            State = view, Actor = _actorView(id), Lifecycle = _lifecycle.WarrantView(id), Dialogue = dialogue,
            Events = failure is null ? r?.Events.ToArray() ?? [] : []
        };
        if (WireJson.Encode(result with { RequestId = new string('a', 64) }).Length > FrameCodec.MaxPayload) throw new InvalidDataException("wanted_warrant_wire_budget");
        return result;
    }
    private StoredWantedWarrantState CreateState(StoredWantedLifecycle p)
    {
        var state = new StoredWantedWarrantState { CharacterId = p.CharacterId, CharacterGeneration = p.CharacterGeneration, ProfileGeneration = p.ProfileGeneration };
        _state.WantedWarrants.Add(p.CharacterId, state); return state;
    }
    private static bool Held(StoredWantedLifecycle p, int index) => index > 0 && p.Inventory.Grid.Contains(index) &&
        p.Inventory.Items.Any(i => i.ItemIndex == index && i.Genre == 2 && i.Detail == 0 && i.Particular == 338 && i.Quantity == 1);
    private static void Event(StoredWantedWarrantReceipt r, string kind, string text, long value = 0)
    {
        if (text.Length > 2048 || r.Events.Count >= 8 || r.Events.Sum(e => e.Text.Length) + text.Length > 4096) throw new InvalidDataException("wanted_warrant_event_budget");
        r.Events.Add(new(r.Events.Count + 1, kind, text, Value: value));
    }
    private int NowSeconds()
    {
        long seconds = _clock.GetUtcNow().ToUnixTimeSeconds();
        if (seconds is < int.MinValue or > int.MaxValue) throw new InvalidOperationException("wanted_warrant_clock_domain");
        return (int)seconds;
    }
    private BusinessDialogue? ExistingDialogue(uint id)
    {
        if (!_sessions.TryGetValue(id, out var session) || !_state.WantedLifecycles.TryGetValue(id, out var lifecycle) ||
            !_state.WantedWarrants.TryGetValue(id, out var p) || SessionContext(session, lifecycle, p).Length != 0) { _sessions.Remove(id); return null; }
        return new(session.Token, session.DialogueRevision, session.Title, session.Options.Select(o => new BusinessOption(o.Token, o.Label, true, null)).ToArray());
    }
    private void ExpireSessions() { foreach (uint id in _sessions.Where(pair => pair.Value.Expires <= _clock.GetUtcNow()).Select(pair => pair.Key).ToArray()) _sessions.Remove(id); }
    internal IReadOnlyList<uint> RetireStaleSessions()
    {
        lock (_gate) { Guard(); uint[] ids = _sessions.Keys.ToArray(); foreach (uint id in ids) _ = ExistingDialogue(id); return ids.Where(id => !_sessions.ContainsKey(id)).ToArray(); }
    }
    internal void Detach(uint id) { lock (_gate) { Guard(); _sessions.Remove(id); } }
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) ? actor : throw new InvalidOperationException("wanted_warrant_actor_unowned");
    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private static string HostErrorCode(string? error) => error is null ? "wanted_warrant_script_failed" : Code(error[(error.IndexOf(':') + 1)..].Trim());
    private static string Code(string message) => message.Length is > 0 and <= 96 && message.All(c => char.IsAsciiLetterOrDigit(c) || c == '_') ? message : "wanted_warrant_script_failed";
    private static Encoding MakeEncoding() { Encoding.RegisterProvider(CodePagesEncodingProvider.Instance); return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback); }
    private void Guard() { ObjectDisposedException.ThrowIf(_disposed, this); if (_executing || _checkpointing) throw new InvalidOperationException("wanted_warrant_reentry"); }
    public void Dispose() { lock (_gate) { if (_disposed) return; Guard(); _sessions.Clear(); _disposed = true; } }
}
