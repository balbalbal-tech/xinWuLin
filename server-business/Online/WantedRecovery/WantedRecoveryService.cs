using System.Security.Cryptography;
using System.Text.Json;
using Jianxia2.BusinessHost.WantedCombat;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessHost.PlayerGrowth;
using Jianxia2.BusinessScripts;
using Jianxia2.Shared;
namespace Jianxia2.BusinessHost.WantedRecovery;

// NEW manual policy. Source cancellation keeps its original durable effect prefix;
// only later NEW phases resume. It is never treated as one rollback transaction.
internal sealed partial class WantedRecoveryService
{
    private readonly OnlineState _state;
    private readonly NpcLearningService _npc;
    private readonly WantedLifecycleService _lifecycle;
    private readonly WantedWorldService _world;
    private readonly Func<uint, BusinessActorState> _actorView;
    private bool _dirty, _executing;
    internal bool IsSaved => !_dirty;
    internal Action<string>? BeforePhaseForTest { get; set; }
    internal WantedRecoveryService(OnlineState state, NpcLearningService npc, WantedLifecycleService lifecycle,
        WantedWorldService world, Func<uint, BusinessActorState> actorView)
    {
        _state = state; _npc = npc; _lifecycle = lifecycle; _world = world; _actorView = actorView;
        Validate(state); lifecycle.Recovery = this;
    }
    internal static bool Pending(StoredWantedRecoveryReceipt? r) => r is not null && r.Phase is not ("Completed" or "Blocked");
    internal static bool IsIsolated(OnlineState state, uint id) => state.WantedRecoveries.TryGetValue(id, out var p) && p.Receipt is { Phase: not "Completed" };
    internal bool Checkpoint()
    {
        if (_executing) return false;
        try
        {
            if (!_lifecycle.RetryCheckpoint()) return false;
            if (!_world.IsSaved && !_world.RetrySave()) return false;
            if (_dirty) foreach (var p in _state.WantedRecoveries.Values) if (p.Receipt is { Code: "wanted_recovery_save_failed" } r) r.Code = "";
            if ((_dirty || !_npc.IsSaved) && !_npc.Checkpoint()) return false;
            _dirty = false; return true;
        }
        catch (Exception ex) when (Expected(ex)) { return false; }
    }
    internal WantedRecoveryReply State(uint id)
    {
        Actor(id); Checkpoint(); return Reply(id, WantedRecoveryOp.StateRequest, false, "");
    }
    internal WantedRecoveryReply Recover(uint id, WantedRecoveryRequest request)
    {
        Actor(id);
        if (_executing) throw new InvalidOperationException("wanted_recovery_reentry");
        if (!Checkpoint()) return Reply(id, WantedRecoveryOp.Recover, false, "wanted_recovery_save_failed");
        if (!_state.WantedLifecycles.TryGetValue(id, out var lifecycle)) return Reply(id, WantedRecoveryOp.Recover, false, "wanted_recovery_profile_unknown");
        _state.WantedRecoveries.TryGetValue(id, out var p);
        if (request is null || request.ProfileGeneration != lifecycle.ProfileGeneration || request.Revision < 1 ||
            request.LifecycleRevision < 1 || request.CombatRevision < 1 || request.ActorRevision < 1)
            return Reply(id, WantedRecoveryOp.Recover, false, "wanted_recovery_request_malformed");
        if (p?.Receipt is { } prior && request.Revision == prior.AcceptedRevision && request.LifecycleRevision == prior.LifecycleRevision &&
            request.CombatRevision == prior.CombatRevision && request.ActorRevision == prior.ActorRevision)
        {
            if (Pending(prior)) Run(p!);
            return Reply(id, WantedRecoveryOp.Recover, true, prior.Code);
        }
        var actor = Actor(id); var combat = _state.WantedCombat?.Players.GetValueOrDefault(id);
        if (request.Revision != (p?.Revision ?? 1) || request.LifecycleRevision != lifecycle.Revision ||
            request.ActorRevision != actor.Revision || request.CombatRevision != combat?.Revision)
            return Reply(id, WantedRecoveryOp.Recover, false, "wanted_recovery_revision_stale");
        string unavailable = Availability(id, p);
        if (unavailable.Length != 0) return Reply(id, WantedRecoveryOp.Recover, false, unavailable);
        var receipt = new StoredWantedRecoveryReceipt
        {
            OperationId = Token(), AcceptedRevision = p!.Revision, LifecycleRevision = lifecycle.Revision,
            CombatRevision = combat!.Revision, ActorRevision = actor.Revision, CancelRequired = lifecycle.Tasks[1100] is 1 or 2
        };
        p.Receipt = receipt; p.Revision++;
        // Persist isolation before any source or NEW effect. Sessions are invalidated now.
        _lifecycle.Detach(id); _npc.Detach(new(id, actor.Generation)); _world.Detach(id);
        try { SavePhase("Reserved"); } catch (Exception ex) when (Expected(ex)) { return Reply(id, WantedRecoveryOp.Recover, true, "wanted_recovery_save_failed"); }
        Run(p); return Reply(id, WantedRecoveryOp.Recover, true, receipt.Code);
    }
    internal IReadOnlyList<uint> ResumePending()
    {
        if (!Checkpoint()) return [];
        List<uint> changed = [];
        foreach (var p in _state.WantedRecoveries.Values.Where(p => Pending(p.Receipt)).ToArray())
        {
            long before = p.Revision; Run(p); if (before != p.Revision || _dirty) changed.Add(p.CharacterId);
            if (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved || !_world.IsSaved) break;
        }
        return changed;
    }
    private void Run(StoredWantedRecovery p)
    {
        if (_executing) throw new InvalidOperationException("wanted_recovery_reentry");
        _executing = true;
        try
        {
            var r = p.Receipt!; var actor = Actor(p.CharacterId); var lifecycle = _state.WantedLifecycles[p.CharacterId];
            if (!Pending(r)) return;
            if (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved || !_world.IsSaved) return;
            if (p.ReturnPoint is null || p.ReturnPoint.RegionRegistrationId != lifecycle.Region600?.RegistrationId ||
                p.ProfileGeneration != lifecycle.ProfileGeneration || actor.Generation != p.CharacterGeneration)
            { Block(p, "wanted_recovery_context_changed"); return; }
            if (r.Phase == "Reserved") { Advance(p, "Cancelling"); }
            if (r.Phase == "Cancelling")
            {
                if (r.CancelRequired)
                {
                    if (r.CancelOperationId.Length == 0)
                    {
                        if (lifecycle.Revision != r.LifecycleRevision || lifecycle.Tasks[1100] is not (1 or 2))
                        { Block(p, "wanted_recovery_cancel_context_changed"); return; }
                        var cancelled = _lifecycle.CancelForRecovery(p.CharacterId, r);
                        if (!cancelled.Saved) { _dirty = true; return; }
                        if (r.CancelOperationId.Length == 0) { r.Code = cancelled.Code; SavePhase("Cancelling"); return; }
                    }
                    // Any reserved or partial source call is terminally blocked. Its exact
                    // prefix remains durable and is never blindly executed a second time.
                    if (lifecycle.OperationId != r.CancelOperationId || !lifecycle.ScriptSucceeded || lifecycle.PendingEntry.Length != 0 ||
                        lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired || lifecycle.Tasks[1100] != 0)
                    { Block(p, "wanted_recovery_cancel_interrupted"); return; }
                }
                else if (lifecycle.Tasks[1100] != 0) { Block(p, "wanted_recovery_cancel_context_changed"); return; }
                r.CancelApplied = true; Advance(p, "Cancelled");
            }
            if (r.Phase == "Cancelled")
            {
                _world.RetireForRecovery(p.CharacterId, () => { r.CleanupApplied = true; r.Phase = "Cleaned"; p.Revision++; _dirty = true; BeforePhaseForTest?.Invoke("Cleaned"); });
                _dirty = false;
            }
            if (r.Phase == "Cleaned")
            {
                string ready = _npc.PrepareRecoveryReturn(new(p.CharacterId, actor.Generation));
                if (ready.Length != 0) { r.Code = ready; _dirty = true; return; }
                _npc.ApplyRecoveryReturn(new(p.CharacterId, actor.Generation), () => { r.ReturnApplied = true; r.Phase = "Returned"; p.Revision++; _dirty = true; });
                SavePhase("Returned");
            }
            if (r.Phase == "Returned")
            {
                if (!_npc.IsAtRecoveryStation(new(p.CharacterId, actor.Generation))) { Block(p, "wanted_recovery_return_context_changed"); return; }
                _world.RestoreRecoveryHp(p.CharacterId, () => { r.HpRestored = true; r.Phase = "Completed"; r.Code = ""; p.Revision++; _dirty = true; BeforePhaseForTest?.Invoke("Completed"); });
                _dirty = false;
            }
        }
        catch (Exception ex) when (Expected(ex))
        {
            _dirty = true;
            if (p.Receipt is { } r) r.Code = "wanted_recovery_save_failed";
        }
        finally { _executing = false; }
    }
    private void Advance(StoredWantedRecovery p, string phase) { p.Receipt!.Phase = phase; p.Receipt.Code = ""; p.Revision++; SavePhase(phase); }
    private void Block(StoredWantedRecovery p, string code) { p.Receipt!.Phase = "Blocked"; p.Receipt.Code = code; p.Revision++; SavePhase("Blocked"); }
    private void SavePhase(string phase)
    {
        _dirty = true; BeforePhaseForTest?.Invoke(phase); Validate(_state);
        if (!_npc.Checkpoint()) throw new IOException("wanted_recovery_save_failed");
        _dirty = false;
    }
    private string Availability(uint id, StoredWantedRecovery? p)
    {
        if (PlayerGrowthService.IsIsolated(_state, id)) return "player_growth_in_progress";
        if (_dirty || !_npc.IsSaved || !_lifecycle.IsSaved || !_world.IsSaved) return "wanted_recovery_save_failed";
        if (!_state.WantedLifecycles.TryGetValue(id, out var lifecycle)) return "wanted_recovery_profile_unknown";
        if (p?.Receipt is { Phase: "Blocked" }) return "wanted_recovery_interrupted";
        if (Pending(p?.Receipt)) return "wanted_recovery_in_progress";
        if (_state.WantedCombat?.Players.TryGetValue(id, out var combat) != true || combat is null) return "wanted_recovery_combat_unknown";
        if (combat.Hp != 0 || combat.Status != "downed") return "wanted_recovery_player_not_downed";
        if (p?.ReturnPoint is not { } point) return "wanted_recovery_return_point_unknown";
        if (p.ProfileGeneration != lifecycle.ProfileGeneration || point.RegionRegistrationId != lifecycle.Region600?.RegistrationId)
            return "wanted_recovery_return_point_stale";
        if (lifecycle.RecoveryBlocked || lifecycle.RecoveryRequired || lifecycle.PendingEntry.Length != 0) return "wanted_recovery_source_interrupted";
        if (HasPendingWork(id)) return "wanted_recovery_combat_busy";
        string cancellation = _lifecycle.RecoveryCancellationAdmission(id); if (cancellation.Length != 0) return cancellation;
        var actor = Actor(id);
        if (actor.Revision > long.MaxValue - 4 || lifecycle.Revision >= WantedLifecycleService.MaximumRevision - 2 ||
            combat.Revision > WantedLifecycleService.MaximumRevision - 4 || p.Revision > WantedLifecycleService.MaximumRevision - 12)
            return "wanted_recovery_revision_budget";
        if (JsonSerializer.SerializeToUtf8Bytes(_state.WantedRecoveries, BusinessStore.Json).Length + WantedRecoveryPolicy.AdmissionGrowthBytes > WantedRecoveryPolicy.MaximumBytes) return "wanted_recovery_store_budget";
        if (!OnlineSnapshotCapacity.CanAdmit(_state, WantedRecoveryPolicy.AdmissionGrowthBytes + WantedRecoveryPolicy.SnapshotGrowthReserveBytes + WantedLifecycleService.SnapshotGrowthReserveBytes) ||
            !OnlineSnapshotCapacity.CanAdmitActor(_state, 1024)) return "wanted_recovery_capacity";
        return _npc.RecoveryReturnAvailability(new(id, actor.Generation));
    }
    private bool HasPendingWork(uint id) => _state.WantedMapEntries.ContainsKey(id) || _state.WantedCombat?.Entities.Values.Any(e => e.OwnerCharacterId == id && e.Death is { State: "pending" or "dispatching" }) == true ||
        _state.WantedWarrants.TryGetValue(id, out var w) && (WantedWarrantService.Pending(w.Receipt) || w.Receipt is { Phase: "Interrupted" });
    private WantedRecoveryReply Reply(uint id, ushort opcode, bool accepted, string code)
    {
        var actor = Actor(id); _state.WantedLifecycles.TryGetValue(id, out var lifecycle); _state.WantedRecoveries.TryGetValue(id, out var p);
        var combat = _world.Snapshot(id); var r = p?.Receipt; string unavailable = Availability(id, p);
        WantedRecoveryStateView? view = lifecycle is null ? null : new(lifecycle.ProfileGeneration, p?.Revision ?? 1, lifecycle.Revision,
            combat.CombatRevision, actor.Revision, WantedRecoveryPolicy.Id, unavailable.Length == 0, unavailable,
            r?.Phase ?? (p is null ? "Unknown" : "Idle"), IsIsolated(_state, id),
            p?.ReturnPoint is { } point ? new(point.Map, point.X, point.Y, "NEW captured successful source acceptance at held safe station") : null,
            r?.CancelApplied ?? false, r?.CleanupApplied ?? false, r?.ReturnApplied ?? false, r?.HpRestored ?? false);
        var reply = new WantedRecoveryReply { CharacterId = id, Generation = actor.Generation, RequestOpcode = opcode, Accepted = accepted,
            Saved = !_dirty && _npc.IsSaved && _lifecycle.IsSaved && _world.IsSaved, Code = code.Length == 0 ? r?.Code ?? "" : code, State = view,
            Actor = _actorView(id), Lifecycle = _lifecycle.WarrantView(id), Combat = lifecycle is null ? null : combat };
        if (WireJson.Encode(reply with { RequestId = new string('a', 64) }).Length > FrameCodec.MaxPayload) throw new InvalidDataException("wanted_recovery_wire_budget");
        return reply;
    }
    private LearningActor Actor(uint id) => _state.Characters.ContainsKey(id) && _state.Gameplay.Actors.TryGetValue(id, out var actor) ? actor : throw new InvalidOperationException("wanted_recovery_actor_unowned");
    private static string Token() => Convert.ToHexString(RandomNumberGenerator.GetBytes(32)).ToLowerInvariant();
    private static bool Expected(Exception ex) => ex is IOException or UnauthorizedAccessException or InvalidDataException or InvalidOperationException or OverflowException;
}
