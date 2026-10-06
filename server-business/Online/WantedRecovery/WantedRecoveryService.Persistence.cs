using System.Text.Json;
using Jianxia2.BusinessHost.WantedQuest;
using Jianxia2.BusinessScripts;
namespace Jianxia2.BusinessHost.WantedRecovery;
internal sealed partial class WantedRecoveryService
{
    internal string AcceptanceAdmission(uint id)
    {
        _state.WantedRecoveries.TryGetValue(id, out var p);
        if (IsIsolated(_state, id)) return "wanted_recovery_in_progress";
        if (p?.Revision > WantedLifecycleService.MaximumRevision - 2) return "wanted_recovery_revision_budget";
        if (p is null && _state.WantedRecoveries.Count >= WantedRecoveryPolicy.MaximumProfiles) return "wanted_recovery_profile_budget";
        if (JsonSerializer.SerializeToUtf8Bytes(_state.WantedRecoveries, BusinessStore.Json).Length + WantedRecoveryPolicy.AdmissionGrowthBytes > WantedRecoveryPolicy.MaximumBytes ||
            !OnlineSnapshotCapacity.CanAdmit(_state, WantedRecoveryPolicy.AdmissionGrowthBytes + WantedLifecycleService.SnapshotGrowthReserveBytes))
            return "wanted_recovery_capacity";
        return "";
    }
    internal bool AcceptanceCandidate(StoredWantedLifecycle p)
    {
        var actor = Actor(p.CharacterId);
        return p.OfficerAuthorized && _state.WantedCombat?.Players.TryGetValue(p.CharacterId, out var player) == true && player.CharacterGeneration == actor.Generation &&
            player.Hp > 0 && player.Status == "alive" && !HasPendingWork(p.CharacterId) && !_dirty && _world.IsSaved && _npc.IsSaved &&
            _npc.IsAtRecoveryStation(new(p.CharacterId, actor.Generation));
    }
    // Called inside the acceptance reservation save. Even unsafe/failed acceptance
    // destroys the prior checkpoint and operation receipt before source can mutate tasks.
    internal void BeginAcceptance(StoredWantedLifecycle lifecycle)
    {
        if (!_state.WantedRecoveries.TryGetValue(lifecycle.CharacterId, out var p))
            _state.WantedRecoveries.Add(lifecycle.CharacterId, p = new() { CharacterId = lifecycle.CharacterId,
                CharacterGeneration = lifecycle.CharacterGeneration, ProfileGeneration = lifecycle.ProfileGeneration });
        p.ReturnPoint = null; p.Receipt = null; p.Revision++;
    }
    internal void CompleteAcceptance(StoredWantedLifecycle lifecycle, bool candidate)
    {
        if (!candidate || lifecycle.Tasks[1100] != 1 || lifecycle.Timer500 is not { State: "running" } || lifecycle.Region600 is not { State: "registered" } region ||
            !AcceptanceCandidate(lifecycle)) return;
        var actor = Actor(lifecycle.CharacterId); var p = _state.WantedRecoveries[lifecycle.CharacterId];
        p.ReturnPoint = new() { Map = WantedRecoveryPolicy.SafeMap, X = WantedRecoveryPolicy.SafeX, Y = WantedRecoveryPolicy.SafeY,
            AcceptanceOperationId = lifecycle.OperationId, AcceptanceRevision = lifecycle.Revision,
            RegionRegistrationId = region.RegistrationId, ActorRevision = actor.Revision };
    }
    internal static void Validate(OnlineState state)
    {
        if (state.WantedRecoveries is null || state.WantedRecoveries.Count > WantedRecoveryPolicy.MaximumProfiles) throw new InvalidDataException("wanted_recovery_store_schema");
        foreach (var (id, p) in state.WantedRecoveries)
        {
            if (p is null || p.CharacterId != id || !state.Characters.ContainsKey(id) || !state.Gameplay.Actors.TryGetValue(id, out var actor) ||
                p.CharacterGeneration != actor.Generation || !state.WantedLifecycles.TryGetValue(id, out var lifecycle) || p.ProfileGeneration != lifecycle.ProfileGeneration ||
                p.Revision is < 1 or > WantedLifecycleService.MaximumRevision) throw new InvalidDataException("wanted_recovery_owner_schema");
            if (p.ReturnPoint is { } point && (point.Map != WantedRecoveryPolicy.SafeMap || point.X != WantedRecoveryPolicy.SafeX || point.Y != WantedRecoveryPolicy.SafeY ||
                !ValidToken(point.AcceptanceOperationId) || !ValidToken(point.RegionRegistrationId) || point.RegionRegistrationId != lifecycle.Region600?.RegistrationId ||
                point.AcceptanceRevision is < 2 || point.AcceptanceRevision > lifecycle.Revision || point.ActorRevision < 2 || point.ActorRevision > actor.Revision))
                throw new InvalidDataException("wanted_recovery_return_point_schema");
            if (p.Receipt is not { } r) continue;
            if (p.ReturnPoint is null || !ValidToken(r.OperationId) || r.AcceptedRevision < 1 || r.AcceptedRevision >= p.Revision ||
                r.LifecycleRevision < p.ReturnPoint.AcceptanceRevision || r.LifecycleRevision > lifecycle.Revision || r.ActorRevision < p.ReturnPoint.ActorRevision || r.ActorRevision > actor.Revision ||
                state.WantedCombat?.Players.TryGetValue(id, out var combat) != true || combat is null || r.CombatRevision < 1 || r.CombatRevision > combat.Revision ||
                r.Phase is not ("Reserved" or "Cancelling" or "Cancelled" or "Cleaned" or "Returned" or "Completed" or "Blocked") ||
                r.CancelOperationId is null || r.CancelOperationId.Length != 0 && (!r.CancelRequired || !ValidToken(r.CancelOperationId)) ||
                r.Code is null || r.Code.Length > 96 || r.Code.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '_') ||
                r.CleanupApplied && !r.CancelApplied || r.ReturnApplied && !r.CleanupApplied || r.HpRestored && !r.ReturnApplied ||
                r.CancelRequired && r.CancelApplied && r.CancelOperationId.Length == 0 ||
                (r.Phase is "Cancelled" or "Cleaned" or "Returned" or "Completed") && !r.CancelApplied ||
                (r.Phase is "Cleaned" or "Returned" or "Completed") && !r.CleanupApplied ||
                (r.Phase is "Returned" or "Completed") && !r.ReturnApplied || (r.Phase == "Completed") != r.HpRestored)
                throw new InvalidDataException("wanted_recovery_receipt_schema");
        }
        if (JsonSerializer.SerializeToUtf8Bytes(state.WantedRecoveries, BusinessStore.Json).Length > WantedRecoveryPolicy.MaximumBytes)
            throw new InvalidDataException("wanted_recovery_store_budget");
    }
    private static bool ValidToken(string? value) => value is { Length: 64 } && value.All(char.IsAsciiHexDigit);
}
