namespace Jianxia2.BusinessHost;

internal static partial class MobilePracticeSkillPolicy
{
    // Read the actual receipt graph, including the existing Wenshu prefix/hash
    // validator. No secondary learned store, writes, publication or LifeSkill use.
    internal static bool ReadValidatedAvailability39(OnlineState state, uint character, int generation)
    {
        RequireOwner(state, character, generation);
        var metric = state.MobileMetricRecords[character];
        if (metric.PracticeSkill is not { } skill) return false;
        ValidateSkill(state, character, metric, skill);
        return skill.WenshuLearning is not null;
    }
}

public sealed partial class BusinessServer
{
    private string AppendMobilePracticeAvailability(Peer peer, string session, string legacy)
        => CaptureMobilePracticeAvailability(peer, session).AppendToProvenance(legacy);

    private MobilePracticeAvailabilityView CaptureMobilePracticeAvailability(Peer peer, string session)
    {
        if (!Monitor.IsEntered(_gate)) throw new InvalidOperationException("mobile_practice_availability_gate_required");
        if (!AllBusinessSaved || _store.WholeTransitionUnpublished ||
            peer.MobileWorld is not { Ready: true, SpeedReady: true, PlayerConnection: { } lease } scope ||
            !_mobilePracticeSessions.TryGetValue(peer.Id, out var currentSession) ||
            !ReferenceEquals(currentSession.Scope, scope) || currentSession.Token != session)
            return MobilePracticeAvailabilityView.Unavailable();
        try
        {
            // Real registered Player backing and exact current Peer/selection.
            // Neither copied revision numbers nor a negotiated capability replace it.
            if (!ReferenceEquals(ValidateMobilePlayerSender(lease), peer) ||
                peer.Character is not uint id || id != lease.Character ||
                !_store.State.AdventurePlayers.TryGetValue(id, out var player) ||
                !_store.State.Gameplay.Actors.TryGetValue(id, out var actor) ||
                !_store.State.MobileMetricRecords.TryGetValue(id, out var metric) || metric is null ||
                player.CharacterGeneration != lease.CharacterGeneration || actor.Generation != lease.CharacterGeneration ||
                metric.CharacterGeneration != lease.CharacterGeneration)
                return MobilePracticeAvailabilityView.Unavailable();
            // Do not silently reinterpret equipment/legacy/other progression owners.
            if (_store.State.MobileEquipmentCombatWorld is not null || metric.GrowthPolicy != MobileMetricGrowthPolicy.Id ||
                actor.Level != 2 || player.Sect != 0 || player.Route != 0)
                return MobilePracticeAvailabilityView.Unsupported();
            bool learned39 = MobilePracticeSkillPolicy.ReadValidatedAvailability39(_store.State, id, player.CharacterGeneration);
            var owner = new MobilePracticeAvailabilityOwner(id, player.CharacterGeneration, lease.SelectionEpoch,
                actor.Revision, player.Revision, metric.Revision);
            bool negotiated39 = MobileCombatWenshuEnabled && peer.CombatWenshuAccepted && !MobileEquipmentCombatEnabled;
            var last = metric.PracticeSkill?.Casts.LastOrDefault();
            bool current = MobilePracticeAdmission(peer, false) is null &&
                last?.Status != "pending" && (last is null || Now >= last.CooldownUntilMs);
            // No target-specific CanCast/CanLearn is synthesized by this snapshot.
            return MobilePracticeAvailabilityView.FromValidatedFacts(owner, learned39, negotiated39, current);
        }
        catch (InvalidOperationException error) when (error.Message is
            "mobile_player_sender_stale_registration" or "mobile_player_sender_stale_player" or "mobile_player_sender_closing")
        {
            return MobilePracticeAvailabilityView.Unavailable();
        }
        catch (InvalidDataException)
        {
            // Validation failure is unknown evidence, never a successful negative
            // learning result. These validators are in-memory; do not catch I/O.
            return MobilePracticeAvailabilityView.Unavailable();
        }
    }
}
