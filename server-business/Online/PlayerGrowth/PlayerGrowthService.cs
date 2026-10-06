using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedCombat.Experience;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.WantedRecovery;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.PlayerGrowth;

// One shared snapshot owns the actual actor, combat profile and source prefixes.
// Native refresh parity is unknown. All refresh/effect/timer rules are explicit NEW policy.
internal sealed partial class PlayerGrowthService
{
    private readonly OnlineState _state;
    private readonly NpcLearningService _npc;
    private readonly WantedLifecycleService _lifecycle;
    private readonly WantedWorldService _world;
    private readonly Func<uint, BusinessActorState> _actorView;
    private readonly OrdinaryExperienceCatalog _catalog;
    private readonly TimeProvider _clock;
    private readonly byte[] _source;
    private bool _dirty, _executing;
    internal bool IsSaved => !_dirty;
    internal Action<string>? BeforePhaseForTest { get; set; }
    internal Action<WantedHostCall>? ObserveHostForTest { get; set; }
    internal PlayerGrowthService(OnlineState state, NpcLearningService npc, WantedLifecycleService lifecycle, WantedWorldService world,
        Func<uint, BusinessActorState> actorView, string sourceRoot, OrdinaryExperienceCatalog catalog, TimeProvider clock)
    {
        _state = state; _npc = npc; _lifecycle = lifecycle; _world = world; _actorView = actorView; _catalog = catalog; _clock = clock;
        PlayerGrowthLuaVm.RequireApi(); _source = VerifiedPlayerGrowthEntry.Read(sourceRoot); Validate(state);
        lifecycle.Growth = this;
        foreach (var p in state.PlayerGrowth.Values)
        {
            if (p.Receipt is { Phase: "CallbackDispatching" } r) { r.Phase = "Blocked"; r.Code = "player_growth_callback_interrupted"; p.Revision++; _dirty = true; }
            if (p.Timer is { Phase: "Dispatching" } timer) { timer.Phase = "Blocked"; p.Receipt!.Code = "player_growth_timer_interrupted"; p.Revision++; _dirty = true; }
        }
    }
    internal bool Checkpoint()
    {
        if (_executing) return false;
        List<StoredGrowthReceipt> cleared = []; bool committed = false;
        try
        {
            if (!_lifecycle.RetryCheckpoint() || !_world.IsSaved && !_world.RetrySave()) return false;
            foreach (var p in _state.PlayerGrowth.Values)
                if (p.Receipt is { Phase: "Completed", Code: "player_growth_save_failed" } r)
                { cleared.Add(r); r.Code = ""; _dirty = true; }
            if ((_dirty || !_npc.IsSaved) && !_npc.Checkpoint()) return false;
            _dirty = false; committed = true; return true;
        }
        catch (Exception ex) when (Expected(ex)) { return false; }
        finally
        {
            // Clear a transient completed-save error only with its successful
            // retry snapshot. A failed retry remains visibly unsaved; source and
            // timer interruption codes are never cleared here.
            if (!committed) foreach (var r in cleared) r.Code = "player_growth_save_failed";
        }
    }
    internal PlayerGrowthReply State(uint id) { Actor(id); Checkpoint(); return Reply(id, PlayerGrowthOp.StateRequest, false, ""); }
    internal PlayerGrowthReply Upgrade(uint id, PlayerGrowthRequest request)
    {
        var actor = Actor(id);
        if (_executing) throw new InvalidOperationException("player_growth_reentry");
        if (!Checkpoint()) return Reply(id, PlayerGrowthOp.Upgrade, false, "player_growth_save_failed");
        if (!_state.WantedLifecycles.TryGetValue(id, out var life)) return Reply(id, PlayerGrowthOp.Upgrade, false, "player_growth_profile_unknown");
        if (request is null || request.ProfileGeneration != life.ProfileGeneration || request.Revision < 1 || request.ActorRevision < 1 || request.CombatRevision < 1 || request.LifecycleRevision < 1)
            return Reply(id, PlayerGrowthOp.Upgrade, false, "player_growth_request_malformed");
        _state.PlayerGrowth.TryGetValue(id, out var p);
        if (p?.Receipt is { } prior && request.Revision == prior.AcceptedRevision && request.ActorRevision == prior.ActorRevision &&
            request.CombatRevision == prior.CombatRevision && request.LifecycleRevision == prior.LifecycleRevision)
        {
            Run(p); return Reply(id, PlayerGrowthOp.Upgrade, true, prior.Code);
        }
        var combat = _state.WantedCombat?.Players.GetValueOrDefault(id);
        if (request.Revision != (p?.Revision ?? 1) || request.ActorRevision != actor.Revision || request.LifecycleRevision != life.Revision || request.CombatRevision != combat?.Revision)
            return Reply(id, PlayerGrowthOp.Upgrade, false, "player_growth_revision_stale");
        string unavailable = Availability(id, p);
        if (unavailable.Length != 0) return Reply(id, PlayerGrowthOp.Upgrade, false, unavailable);
        p!.Receipt = new() { OperationId = Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant(), AcceptedRevision = p.Revision,
            ActorRevision = actor.Revision, LifecycleRevision = life.Revision, CombatRevision = combat!.Revision,
            ExperienceBefore = combat.Experience, PotentialBefore = actor.Potential!.Value, HpBefore = combat.Hp,
            Task3510Before = p.Context.Tasks[3510], Task1538Before = p.Context.Tasks[1538], Task2499Before = p.Context.Tasks[2499], ReadSpeedBefore = p.Context.ReadSpeed };
        p.Revision++; _lifecycle.Detach(id); _npc.Detach(new(id, actor.Generation)); _world.Detach(id);
        try { Save("Reserved"); } catch (Exception ex) when (Expected(ex)) { return Reply(id, PlayerGrowthOp.Upgrade, true, "player_growth_save_failed"); }
        Run(p); return Reply(id, PlayerGrowthOp.Upgrade, true, p.Receipt.Code);
    }
    internal IReadOnlyList<uint> ResumePending()
    {
        if (!Checkpoint()) return [];
        List<uint> changed = [];
        foreach (var p in _state.PlayerGrowth.Values.Where(p => p.Receipt is { Phase: "Reserved" or "ArithmeticApplied" }).ToArray())
        {
            long before = p.Revision; Run(p); if (p.Revision != before || _dirty) changed.Add(p.CharacterId);
            if (_dirty || !_npc.IsSaved || !_world.IsSaved || !_lifecycle.IsSaved) break;
        }
        return changed;
    }
    private void Run(StoredPlayerGrowth p)
    {
        if (p.Receipt is not { Phase: "Reserved" or "ArithmeticApplied" } r || _dirty || !_npc.IsSaved || !_world.IsSaved || !_lifecycle.IsSaved) return;
        if (_executing) throw new InvalidOperationException("player_growth_reentry");
        _executing = true;
        try
        {
            var actor = Actor(p.CharacterId); var combat = _state.WantedCombat!.Players[p.CharacterId];
            if (r.Phase == "Reserved")
            {
                if (actor.Level != 86 || actor.Potential != r.PotentialBefore || combat.Experience != r.ExperienceBefore ||
                    actor.Revision != r.ActorRevision || combat.Revision != r.CombatRevision || _state.WantedLifecycles[p.CharacterId].Revision != r.LifecycleRevision ||
                    combat.Hp <= 0 || p.Context.UpgradeForbidden || PendingWork(_state, p.CharacterId))
                { Block(p, "player_growth_reserved_context_changed"); return; }
                _npc.ApplyPlayerGrowth(new(p.CharacterId, p.CharacterGeneration), _catalog.Potential(87), () =>
                {
                    combat.ObservedLevel = 87; combat.Experience -= _catalog.Threshold(87); combat.NextLevelExperience = _catalog.Threshold(88);
                    combat.Profile = p.Policy.Derive(0, 0); combat.Revision++;
                    r.ArithmeticApplied = true; r.Phase = "ArithmeticApplied"; p.Revision++;
                });
                Save("ArithmeticApplied");
            }
            // A durable source-dispatch reservation is a replay boundary, even if a
            // crash happens immediately before the first Lua instruction.
            r.Phase = "CallbackDispatching"; p.Revision++; Save("CallbackDispatching");
            bool success = InvokeSource(p, timer: false);
            if (!success) { Block(p, _dirty ? "player_growth_save_failed" : "player_growth_callback_interrupted"); return; }
            r.CallbackCompleted = true; r.Phase = "Completed"; r.Code = ""; p.Revision++; Save("Completed");
        }
        catch (Exception ex) when (Expected(ex))
        {
            _dirty = true;
            if (r.Phase == "CallbackDispatching") { r.Phase = "Blocked"; r.Code = "player_growth_callback_interrupted"; p.Revision++; }
            else r.Code = "player_growth_save_failed";
        }
        finally { _executing = false; }
    }
    internal IReadOnlyList<uint> Tick(IReadOnlySet<uint> onlineOwners)
    {
        if (!Checkpoint()) return [];
        List<uint> changed = [];
        foreach (var p in _state.PlayerGrowth.Values.Where(p => p.Receipt is { Phase: "Completed", CallbackCompleted: true } &&
            p.Timer is { Phase: "Waiting", DueUtc: not null } t && t.DueUtc <= _clock.GetUtcNow() && onlineOwners.Contains(p.CharacterId)).ToArray())
        {
            if (PendingWork(_state, p.CharacterId) || WantedRecoveryService.IsIsolated(_state, p.CharacterId) || _state.WantedCombat!.Players[p.CharacterId].Hp <= 0) continue;
            var timer = p.Timer!; _executing = true;
            try
            {
                timer.Phase = "Dispatching"; p.Revision++; Save("TimerDispatching");
                bool success = InvokeSource(p, timer: true);
                timer.Phase = success ? "Completed" : "Blocked"; p.Receipt!.Code = success ? "" : "player_growth_timer_interrupted"; p.Revision++;
                Save(success ? "TimerCompleted" : "TimerBlocked");
            }
            catch (Exception ex) when (Expected(ex))
            {
                if (timer.Phase == "Dispatching") { timer.Phase = "Blocked"; p.Receipt!.Code = "player_growth_timer_interrupted"; p.Revision++; }
                _dirty = true;
            }
            finally { _executing = false; }
            changed.Add(p.CharacterId); if (_dirty || !_npc.IsSaved) break;
        }
        return changed;
    }
    private bool InvokeSource(StoredPlayerGrowth p, bool timer)
    {
        using var vm = new PlayerGrowthLuaVm(call => Host(p, call, timer));
        if (!vm.Load(_source).Success) return false;
        return (timer ? vm.InvokeTimer(p.CharacterId) : vm.InvokeLevelUp(p.CharacterId, 87)).Success;
    }
    private void Block(StoredPlayerGrowth p, string code) { p.Receipt!.Phase = "Blocked"; p.Receipt.Code = code; p.Revision++; Save("Blocked"); }
    private void Save(string phase)
    {
        _dirty = true; BeforePhaseForTest?.Invoke(phase); Validate(_state);
        if (!_npc.Checkpoint()) throw new IOException("player_growth_save_failed");
        _dirty = false;
    }
    private string Availability(uint id, StoredPlayerGrowth? p)
    {
        if (_dirty || !_npc.IsSaved || !_world.IsSaved || !_lifecycle.IsSaved) return "player_growth_save_failed";
        if (!_state.WantedLifecycles.ContainsKey(id)) return "player_growth_profile_unknown";
        if (_state.WantedCombat?.Players.TryGetValue(id, out var combat) != true || combat is null) return "player_growth_combat_unknown";
        if (p is null || Actor(id).Potential is null) return "player_growth_context_unknown";
        if (p.Receipt is { Phase: "Blocked" } || p.Timer is { Phase: "Blocked" }) return "player_growth_interrupted";
        if (p.Receipt is { Phase: not "Completed" }) return "player_growth_in_progress";
        var actor = Actor(id);
        if (actor.Level != 86 || combat.ObservedLevel != 86) return "player_growth_level_unsupported";
        if (combat.Hp <= 0 || combat.Status != "alive") return "player_growth_player_not_alive";
        if (p.Context.UpgradeForbidden) return "player_growth_forbidden";
        if (p.Context.PkEnmity > 0) return "player_growth_pk_unsupported";
        if (WantedRecoveryService.IsIsolated(_state, id) || PendingWork(_state, id)) return "player_growth_source_pending";
        if (actor.Travel is null || actor.Travel.PartyId is not null || actor.Travel.InteractionDomain != "owned-npc-only") return "player_growth_actor_context_unknown";
        if (combat.NextPlayerAttackUtc > _clock.GetUtcNow()) return "player_growth_combat_busy";
        if (combat.ExperienceFacts?.Selector != 0 || _state.WantedCombat.ExperiencePolicy is null) return "player_growth_experience_unknown";
        if (combat.Experience < _catalog.Threshold(87)) return "player_growth_insufficient_experience";
        if (actor.Potential > int.MaxValue - _catalog.Potential(87)) return "player_growth_potential_budget";
        if (actor.Revision > WantedLifecycleService.MaximumRevision - 32 || combat.Revision > WantedLifecycleService.MaximumRevision - 32 || p.Revision > WantedLifecycleService.MaximumRevision - 32)
            return "player_growth_revision_budget";
        if (ProtectedSectionBytes(_state) + 2 * SnapshotGrowthReserveBytes > MaximumBytes ||
            !OnlineSnapshotCapacity.CanAdmit(_state, 2 * SnapshotGrowthReserveBytes) || !OnlineSnapshotCapacity.CanAdmitActor(_state, 1024) ||
            JsonSerializer.SerializeToUtf8Bytes(_state.WantedCombat, BusinessStore.Json).Length + WantedWorldService.SnapshotReserveBytes(_state) + SnapshotGrowthReserveBytes > WantedWorldService.MaximumBytes)
            return "player_growth_capacity";
        try { _ = UnixTime(); } catch (InvalidOperationException) { return "player_growth_clock_unsupported"; }
        return "";
    }
    private PlayerGrowthReply Reply(uint id, ushort opcode, bool accepted, string code)
    {
        var actor = Actor(id); _state.WantedLifecycles.TryGetValue(id, out var life); _state.PlayerGrowth.TryGetValue(id, out var p);
        var combat = _world.Snapshot(id); var r = p?.Receipt; string unavailable = Availability(id, p);
        PlayerGrowthStateView? view = life is null ? null : new()
        {
            ProfileGeneration = life.ProfileGeneration, Revision = p?.Revision ?? 1, LifecycleRevision = life.Revision,
            CombatRevision = combat.CombatRevision, ActorRevision = actor.Revision, PolicyId = PlayerGrowthPolicy.Contract,
            Provenance = p?.Context.Observation ?? "Unknown growth context; no facts were inferred from this older actor", CanUpgrade = unavailable.Length == 0,
            AvailabilityCode = unavailable, Phase = r?.Phase ?? (p is null ? "Unknown" : "Idle"), Blocked = IsIsolated(_state, id),
            Level = actor.Level, Experience = combat.Player?.Experience ?? 0, NextLevelExperience = combat.Player?.NextLevelExperience ?? 0,
            Potential = actor.Potential, UpgradeForbidden = p?.Context.UpgradeForbidden,
            RefreshPolicy = PlayerGrowthPolicy.Refresh, EffectPolicy = PlayerGrowthPolicy.Effects, SetBytePolicy = PlayerGrowthPolicy.BytePolicy,
            ArithmeticApplied = r?.ArithmeticApplied ?? false, CallbackCompleted = r?.CallbackCompleted ?? false,
            Effects = p?.Effects.Select(e => new PlayerGrowthEffectView(e.Name, e.Amount, e.SourceId, PlayerGrowthPolicy.Effects)).ToArray() ?? [],
            Tasks = p is null ? new Dictionary<int, long>() : new Dictionary<int, long>(p.Context.Tasks), ReadSpeed = p?.Context.ReadSpeed,
            Timer = p?.Timer is { } t ? new(t.Handle, t.Phase, t.DueUtc, PlayerGrowthPolicy.TimerPolicy, t.ReadSpeedApplied, t.TaskApplied) : null,
            SourceReceipts = r?.SourceReceipts.ToArray() ?? []
        };
        var reply = new PlayerGrowthReply { CharacterId = id, Generation = actor.Generation, RequestOpcode = opcode, Accepted = accepted,
            Saved = !_dirty && _npc.IsSaved && _lifecycle.IsSaved && _world.IsSaved, Code = code.Length == 0 ? r?.Code ?? "" : code,
            State = view, Actor = _actorView(id), Lifecycle = _lifecycle.WarrantView(id), Combat = life is null ? null : combat };
        if (WireJson.Encode(reply with { RequestId = new string('a', 64) }).Length > FrameCodec.MaxPayload) throw new InvalidDataException("player_growth_wire_budget");
        return reply;
    }
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) ? actor : throw new InvalidOperationException("player_growth_actor_unowned");
    private long UnixTime()
    {
        var now = _clock.GetUtcNow();
        if (now.Offset != TimeSpan.Zero) throw new InvalidOperationException("player_growth_clock_unsupported");
        long value = now.ToUnixTimeSeconds();
        return value is >= 0 and <= int.MaxValue ? value : throw new InvalidOperationException("player_growth_clock_unsupported");
    }
    private static bool Expected(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException;
}
